using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Text;
using System.Collections.Generic;

namespace IPP
{
    public class IppResolution
    {
        public int ResolutionForCrossFeedDir { get; set; }
        public int ResolutionForFeedDir { get; set; }
        public byte Unit { get; set; }

        public override string ToString()
        {
            return $"X:{ResolutionForCrossFeedDir}/Y:{ResolutionForFeedDir} ({Unit:X})";
        }
    }
    public class IppRangeOfInteger
    {
        public int lowerBound { get; set; }
        public int upperBound { get; set; }
        public override string ToString()
        {
            return $"{lowerBound} ~ {upperBound}";
        }
    }

    public class IPPUtil
    {
        public static byte MajorVersion = 0x01;
        public static byte MinorVersion = 0x01;
        static int MessageId { get; set; } = 1;
        static CHARSET_TYPE CharsetId { get; set; } = CHARSET_TYPE.UTF8;
        private static readonly HttpClient client = new HttpClient();

        public static Dictionary<string, short> OpTable = new Dictionary<string, short>()
        {
            ["print-job"] = OPERATION_TAG.PRINT_JOP_OP,
            ["print-uri"] = OPERATION_TAG.PRINT_URI_OP,
            ["validate-job"] = OPERATION_TAG.VALIDATE_JOB_OP,
            ["create-job"] = OPERATION_TAG.CREATE_JOB_OP,
            ["get-printer-attributes"] = OPERATION_TAG.GET_PRINTER_ATTR_OP,
            ["get-jobs"] = OPERATION_TAG.GET_JOBS_OP,
            ["pause-printer"] = OPERATION_TAG.PAUSE_PRINTER_OP,
            ["resume-printer"] = OPERATION_TAG.RESUME_PRINTER_OP,
            ["purge-jobs"] = OPERATION_TAG.PURGE_JOBS_OP,
            ["send-document"] = OPERATION_TAG.SEND_DOCUMENT_OP,
            ["send-uri"] = OPERATION_TAG.SEND_URI_OP,
            ["cancel-job"] = OPERATION_TAG.CANCEL_JOB_OP,
            ["get-job-attributes"] = OPERATION_TAG.GET_JOB_ATTR_OP,
            ["hold-job"] = OPERATION_TAG.HOLD_JOB_OP,
            ["release-job"] = OPERATION_TAG.RELEASE_JOB_OP,
            ["restart-job"] = OPERATION_TAG.RESTART_JOB_OP
        };

        public static Dictionary<short, string> StatusMessageTable = new Dictionary<short, string>
        {
            [STATUS_CODE.SUCCESSFUL_OK] = "successful-ok",
            [STATUS_CODE.SUCCESSFUL_OK_IGNORED_OR_SUBSTITUTED] = "successful-ok-ignored-or-substituted-attributes",
            [STATUS_CODE.SUCCESSFUL_OK_CONFLICTING] = "successful-ok-conflicting-attributes",
            [STATUS_CODE.CLIENT_ERROR_BAD_REQUEST] = "client-error-bad-request",
            [STATUS_CODE.CLIENT_ERROR_FORBIDDEN] = "client-error-forbidden",
            [STATUS_CODE.CLIENT_ERROR_NOT_AUTHENTICATED] = "client-error-not-authenticated",
            [STATUS_CODE.CLIENT_ERROR_NOT_AUTHORIZEd] = "client-error-not-authorized",
            [STATUS_CODE.CLIENT_ERROR_NOT_POSSIBLE] = "client-error-not-possible",
            [STATUS_CODE.CLIENT_ERROR_TIMEOUT] = "client-error-timeout",
            [STATUS_CODE.CLIENT_ERROR_NOT_FOUND] = "client-error-not-found",
            [STATUS_CODE.CLIENT_ERROR_GONE] = "client-error-gone",
            [STATUS_CODE.CLIENT_ERROR_REQUEST_ENTITY_TOO_LARGE] = "client-error-request-entity-too-large",
            [STATUS_CODE.CLIENT_ERROR_REQUEST_VALUE_TOO_LONG] = "client-error-request-value-too-long",
            [STATUS_CODE.CLIENT_ERROR_DOC_FORMAT_NOT_SUPPORTED] = "client-error-document-format-not-supported",
            [STATUS_CODE.CLIENT_ERROR_ATTR_OR_VALUE_NOT_SUPPORTED] = "client-error-attributes-or-values-not-supported",
            [STATUS_CODE.CLIENT_ERROR_URI_SCHEME_NOT_SUPPORTED] = "client-error-uri-scheme-not-supported",
            [STATUS_CODE.CLIENT_ERROR_CHARSET_NOT_SUPPORTED] = "client-error-charset-not-supported",
            [STATUS_CODE.CLIENT_ERROR_CONFLICTING_ATTR] = "client-error-conflicting-attributes",
            [STATUS_CODE.CLIENT_ERROR_COMPRESSION_NOT_SUPPORTED] = "client-error-compression-not-supported",
            [STATUS_CODE.CLIENT_ERROR_COMPRESSION_ERROR] = "client-error-compression-error",
            [STATUS_CODE.CLIENT_ERROR_DOC_FORMAT_ERROR] = "client-error-document-format-error",
            [STATUS_CODE.CLIENT_ERROR_DOC_ACCESS_ERROR] = "client-error-document-access-error",
            [STATUS_CODE.SERVER_ERROR_INTERNAL_ERROR] = "server-error-internal-error",
            [STATUS_CODE.SERVER_ERROR_OP_NOT_SUPPORTED] = "server-error-operation-not-supported",
            [STATUS_CODE.SERVER_ERROR_SERVICE_UNAVAILABLE] = "server-error-service-unavailable",
            [STATUS_CODE.SERVER_ERROR_VERSION_NOT_SUPPORTED] = "server-error-version-not-supported",
            [STATUS_CODE.SERVER_ERROR_DEVICE_ERROR] = "server-error-device-error",
            [STATUS_CODE.SERVER_ERROR_TEMPORARY_ERROR] = "server-error-temporary-error",
            [STATUS_CODE.SERVER_ERROR_NOT_ACCEPTING_JOBS] = "server-error-not-accepting-jobs",
            [STATUS_CODE.SERVER_ERROR_BUSY] = "server-error-busy",
            [STATUS_CODE.SERVER_ERROR_JOB_CANCELED] = "server-error-job-canceled",
            [STATUS_CODE.SERVER_ERROR_MULTI_DOC_JOBS_NOT_SUPPORTED] = "server-error-multiple-document-jobs-not-supported",
        };

        public static int GetMessageId()
        {
            return MessageId++;
        }

        public async static Task Send(IppRequest msg)
        {
            string url = $"http://{msg.IpAddr}/ipp/print";

            try
            {
                using (var content = new ByteArrayContent(msg.GetBytes()))
                {
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/ipp");

                    Console.WriteLine($"요청을 보냅니다.");
                    HttpResponseMessage response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("성공적으로 응답을 받았습니다.");
                        byte[] responseBytes = await response.Content.ReadAsByteArrayAsync();

                        Receive(responseBytes);
                    }
                    else
                    {
                        Console.WriteLine($"응답에 문제가 있습니다. : {response.StatusCode}");
                    }
                }
            }
            catch(Exception e)
            {
                Console.WriteLine($"오류 발생 : {e.Message}");
            }
        }

        public static void Receive(byte[] data)
        {
            IppResponse resp = new IppResponse();
            resp.Parse(data);
            
        }

        // IPP는 Big-Endian(네트워크 바이트 순서)을 사용하므로 변환 함수가 필요합니다.
        public static short ReadInt16BigEndian(BinaryReader reader)
        {
            byte[] bytes = reader.ReadBytes(2);
            // 들어온 순서: [High Byte, Low Byte] -> 리틀 엔디안 시스템에선 뒤집어야 함
            if (BitConverter.IsLittleEndian) Array.Reverse(bytes);
            return BitConverter.ToInt16(bytes, 0);
        }

        public static int ReadInt32BigEndian(BinaryReader reader)
        {
            byte[] bytes = reader.ReadBytes(4);
            if (BitConverter.IsLittleEndian) Array.Reverse(bytes);
            return BitConverter.ToInt32(bytes, 0);
        }

        public static object ParseValue(byte tag, byte[] data)
        {
            switch (tag)
            {
                case VALUE_TAG.UINT:
                    if (BitConverter.IsLittleEndian) Array.Reverse(data);
                    return (object)BitConverter.ToUInt16(data);
                case VALUE_TAG.NAME_WITH_LANG:
                case VALUE_TAG.TEXT_WITH_LANG:
                    int pos = 0;
                    short tempLen = BitConverter.ToInt16(data, pos);
                    byte[] temp = new byte[tempLen];

                    pos += 2;
                    Array.Copy(data, pos, temp, 0, tempLen);
                    string localLag = Encoding.UTF8.GetString(temp);    // en-US, ko-KR, ...

                    pos += tempLen;
                    tempLen = BitConverter.ToInt16(data, pos);
                    temp = new byte[tempLen];

                    pos += 2;
                    Array.Copy(data, pos, temp, 0, tempLen);
                    return (object)Encoding.UTF8.GetString(temp);    // value
                case VALUE_TAG.BOOL:
                    return (object)(data[0] != 0);
                case VALUE_TAG.INT:
                case VALUE_TAG.ENUM:
                    if (BitConverter.IsLittleEndian) Array.Reverse(data);
                    return (object)BitConverter.ToInt16(data);
                case VALUE_TAG.DATETIME:
                    int year, month, day, hour, min, sec, msec, offsetHour, offsetMin;
                    char direction;
                    temp = new byte[2];
                    Array.Copy(data, 0, temp, 0, 2);
                    if (BitConverter.IsLittleEndian)
                        Array.Reverse(temp);
                    
                    year = (temp[1] << 8) | temp[0];
                    month = data[2];
                    day = data[3];
                    hour = data[4];
                    min = data[5];
                    sec = data[6] > 59 ? 59 : data[6];
                    msec = data[7] * 100;
                    direction = (char)data[8];
                    offsetHour = data[9];
                    offsetMin = data[10];
                    // Console.WriteLine($"[Check]{year}-{month}-{day}T{hour}:{min}:{sec}Z{msec}{direction}{offsetHour}:{offsetMin}");

                    TimeSpan offset = new (offsetHour, offsetMin, 0);
                    if (direction == '-')
                        offset.Negate();

                    DateTimeOffset tempDTO = new DateTimeOffset(new DateTime(year, month, day, hour, min, sec, msec), offset);
                    Console.WriteLine(tempDTO);

                    return tempDTO;
                case VALUE_TAG.RANGE_OF_INT:
                    IppRangeOfInteger retVal = new IppRangeOfInteger();
                    if (BitConverter.IsLittleEndian)
                    {
                        Array.Reverse(data);
                        retVal.lowerBound = BitConverter.ToInt32(data, 4);  // lower
                        retVal.upperBound = BitConverter.ToInt32(data, 0);  // upper
                    }
                    else
                    {
                        retVal.lowerBound = BitConverter.ToInt32(data, 0);  // lower
                        retVal.upperBound = BitConverter.ToInt32(data, 4);  // upper
                    }
                    return (object)retVal;
                case VALUE_TAG.RESOLUTION:
                    if (BitConverter.IsLittleEndian)
                    {
                        Array.Reverse(data);
                        return (object)(new IppResolution()
                        {
                            Unit = data[0],
                            ResolutionForFeedDir = BitConverter.ToInt32(data, 1),
                            ResolutionForCrossFeedDir = BitConverter.ToInt32(data, 5)
                        });
                    }
                    else
                    {
                        return (object)(new IppResolution()
                        {
                            ResolutionForCrossFeedDir = BitConverter.ToInt32(data, 0),
                            ResolutionForFeedDir = BitConverter.ToInt32(data, 4),
                            Unit = data[8]
                        });
                    }
                default:
                    return (object)Encoding.UTF8.GetString(data);
            }

        }

        public static int GetValueSize(byte tag, object value)
        {
            return tag switch
            {
                VALUE_TAG.UINT => 2,
                VALUE_TAG.NAME_WITH_LANG => 4 + Encoding.UTF8.GetBytes("en-us").Length + Encoding.UTF8.GetBytes((string)value).Length,
                VALUE_TAG.TEXT_WITH_LANG => 4 + Encoding.UTF8.GetBytes("en-us").Length + Encoding.UTF8.GetBytes((string)value).Length,
                VALUE_TAG.BOOL => sizeof(bool),
                VALUE_TAG.INT => 2,
                VALUE_TAG.ENUM => 2,
                VALUE_TAG.DATETIME => 11,
                VALUE_TAG.RANGE_OF_INT => 8,
                VALUE_TAG.RESOLUTION => 9,
                _ => Encoding.UTF8.GetBytes((string)value).Length
            };
        }

        public static byte[] GetValueBytes(byte tag, object value)
        {
            switch (tag)
            {
                case VALUE_TAG.UINT:
                    byte[] tempNum = BitConverter.GetBytes((ushort)value);
                    if (BitConverter.IsLittleEndian) Array.Reverse(tempNum);
                    return tempNum;
                case VALUE_TAG.NAME_WITH_LANG:
                case VALUE_TAG.TEXT_WITH_LANG:
                    byte[] tempLang = Encoding.UTF8.GetBytes("en-us");
                    byte[] tempVal = Encoding.UTF8.GetBytes((string)value);
                    byte[] retVal = new byte[4 + tempLang.Length + tempVal.Length];
                    int pos = 0;
                    tempNum = BitConverter.GetBytes((short)tempLang.Length);
                    if (BitConverter.IsLittleEndian) Array.Reverse(tempNum);
                    Array.Copy(tempNum, 0, retVal, pos, tempNum.Length);

                    pos += tempNum.Length;
                    Array.Copy(tempLang, 0, retVal, pos, tempLang.Length);

                    pos += tempLang.Length;
                    tempNum = BitConverter.GetBytes((short)tempVal.Length);
                    if (BitConverter.IsLittleEndian) Array.Reverse(tempNum);
                    Array.Copy(tempNum, 0, retVal, pos, tempNum.Length);

                    pos += tempNum.Length;
                    Array.Copy(tempVal, 0, retVal, pos, tempVal.Length);

                    return retVal;
                case VALUE_TAG.BOOL:
                    tempVal = BitConverter.GetBytes((bool)value);
                    if (BitConverter.IsLittleEndian) Array.Reverse(tempVal);
                    return tempVal;
                case VALUE_TAG.INT:
                case VALUE_TAG.ENUM:
                    tempVal = BitConverter.GetBytes((short)value);
                    if (BitConverter.IsLittleEndian) Array.Reverse(tempVal);
                    return tempVal;
                case VALUE_TAG.DATETIME:
                    var realVal = (DateTimeOffset)value;
                    int year = realVal.Year;
                    int month = realVal.Month;
                    int day = realVal.Day;
                    int hour = realVal.Hour;
                    int min = realVal.Minute;
                    int sec = realVal.Second;
                    int msec = realVal.Millisecond;
                    TimeSpan offset = realVal.Offset;
                    char direction = '+';
                    int offsetHour = offset.Hours;
                    int offsetMin = offset.Minutes;
                    if (offset.Ticks < 0)
                    {
                        direction = '-';
                        offsetHour *= -1;
                        offsetMin *= -1;
                    }
                    byte[] retTime = new byte[11];
                    if (BitConverter.IsLittleEndian)
                    {
                        tempVal = BitConverter.GetBytes((short)year);
                        retTime[0] = tempVal[1];
                        retTime[1] = tempVal[0];
                    }
                    else
                    {
                        tempVal = BitConverter.GetBytes((short)year);
                        retTime[0] = tempVal[0];
                        retTime[1] = tempVal[1];
                    }
                    tempVal = BitConverter.GetBytes((short)month);
                    retTime[2] = tempVal[0];
                    tempVal = BitConverter.GetBytes((short)day);
                    retTime[3] = tempVal[0];
                    tempVal = BitConverter.GetBytes((short)hour);
                    retTime[4] = tempVal[0];
                    tempVal = BitConverter.GetBytes((short)min);
                    retTime[5] = tempVal[0];
                    tempVal = BitConverter.GetBytes((short)sec);
                    retTime[6] = tempVal[0];
                    tempVal = BitConverter.GetBytes((short)(msec / 100));
                    retTime[7] = tempVal[0];
                    tempVal = BitConverter.GetBytes(direction);
                    retTime[8] = tempVal[0];
                    tempVal = BitConverter.GetBytes((short)(offsetHour));
                    retTime[9] = tempVal[0];
                    tempVal = BitConverter.GetBytes((short)(offsetMin));
                    retTime[10] = tempVal[0];

                    return retTime;
                case VALUE_TAG.RANGE_OF_INT:
                    retVal = new byte[8];
                    IppRangeOfInteger tempArr = (IppRangeOfInteger)(value);
                    if (BitConverter.IsLittleEndian)
                    {
                        tempVal = BitConverter.GetBytes(tempArr.lowerBound);
                        Array.Reverse(tempVal);
                        Array.Copy(tempVal, 0, retVal, 0, 4);

                        tempVal = BitConverter.GetBytes(tempArr.upperBound);
                        Array.Reverse(tempVal);
                        Array.Copy(tempVal, 0, retVal, 4, 4);
                    }
                    else
                    {
                        tempVal = BitConverter.GetBytes(tempArr.lowerBound);
                        Array.Copy(tempVal, 0, retVal, 0, 4);

                        tempVal = BitConverter.GetBytes(tempArr.upperBound);
                        Array.Copy(tempVal, 0, retVal, 4, 4);
                    }
                    return retVal;
                case VALUE_TAG.RESOLUTION:
                    retVal = new byte[9];
                    IppResolution tempRes = (IppResolution)value;

                    if (BitConverter.IsLittleEndian)
                    {
                        tempVal = BitConverter.GetBytes(tempRes.ResolutionForCrossFeedDir);
                        Array.Reverse(tempVal);
                        Array.Copy(tempVal, 0, retVal, 0, 4);

                        tempVal = BitConverter.GetBytes(tempRes.ResolutionForFeedDir);
                        Array.Reverse(tempVal);
                        Array.Copy(tempVal, 0, retVal, 4, 4);
                    }
                    else
                    {
                        tempVal = BitConverter.GetBytes(tempRes.ResolutionForCrossFeedDir);
                        Array.Copy(tempVal, 0, retVal, 0, 4);

                        tempVal = BitConverter.GetBytes(tempRes.ResolutionForFeedDir);
                        Array.Copy(tempVal, 0, retVal, 4, 4);
                    }
                    retVal[8] = tempRes.Unit;
                    return retVal;
                default:
                    return Encoding.UTF8.GetBytes((string)value);
            }
        }

        public static string ToString(byte tag, object value)
        {
            return tag switch
            {
                VALUE_TAG.UINT => $"{(ushort)value}",
                VALUE_TAG.BOOL => $"{(bool)value}",
                VALUE_TAG.INT => $"{(short)value}",
                VALUE_TAG.ENUM => $"{(short)value}",
                VALUE_TAG.DATETIME => ((DateTimeOffset)value).ToString(),
                VALUE_TAG.RANGE_OF_INT => ((IppRangeOfInteger)value).ToString(),
                VALUE_TAG.RESOLUTION => ((IppResolution)value).ToString(),
                _ => (string)value
            };
        }
    }
}
