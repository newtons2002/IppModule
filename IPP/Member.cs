using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace IPP
{
    public class Member
    {
        private byte Tag { get; set; }
        private string Name { get; set; } = "";
        private object Value { get; set; }

        public Member(BinaryReader reader)
        {
            //***** name-length ************************************
            short tempLen = IPPUtil.ReadInt16BigEndian(reader);
            if(tempLen != 0)
                throw new Exception(
                    String.Format("[Member] name-length should be 0"));

            //***** value-length ***********************************
            tempLen = IPPUtil.ReadInt16BigEndian(reader);

            //***** value (member-name) ****************************
            byte[] tempBytes = reader.ReadBytes(tempLen);
            Name = Encoding.UTF8.GetString(tempBytes);
            Console.Write($"\n\t{Name} = ");

            //***** member-value-tag *******************************
            Tag = reader.ReadByte();

            //***** name-length ************************************
            tempLen = IPPUtil.ReadInt16BigEndian(reader);
            if (tempLen != 0)
                throw new Exception(
                    String.Format("[Member] name-length should be 0"));

            //***** member-value-length ****************************
            tempLen = IPPUtil.ReadInt16BigEndian(reader);

            //***** member-value **********************************
            tempBytes = reader.ReadBytes(tempLen);
            Value = IPPUtil.ParseValue(Tag, tempBytes);
            Console.Write($"{IPPUtil.ToString(Tag, Value)}");
        }

        public int GetSize()
        {
            byte[] temp = Encoding.UTF8.GetBytes(Name);
            return 10 + temp.Length + IPPUtil.GetValueSize(Tag, Value);  // value-tag(1), name-length(2), value-length(2), member-value-tag(1), name-length(2), member-value-length(2)
        }

        public byte[] GetBytes()
        {
            byte[] outBytes = new byte[GetSize()];

            //***** value-tag **************************************
            outBytes[0] = VALUE_TAG.MEMBER_ATTR_NAME;

            // name-length *****************************************
            int startIdx = 1;
            byte[] tempNum = BitConverter.GetBytes(CONSTANTS.ZERO_VALUE);
            Array.Copy(tempNum, 0, outBytes, startIdx, tempNum.Length);

            //***** value-length ***********************************
            startIdx += tempNum.Length;
            byte[] valTemp = Encoding.UTF8.GetBytes(Name);

            tempNum = BitConverter.GetBytes((short)valTemp.Length);
            if (BitConverter.IsLittleEndian) Array.Reverse(tempNum);
            Array.Copy(tempNum, 0, outBytes, startIdx, tempNum.Length);

            //***** value (member-name) ****************************
            startIdx += tempNum.Length;
            Array.Copy(valTemp, 0, outBytes, startIdx, valTemp.Length);

            //***** member-value-tag *******************************
            startIdx += valTemp.Length;
            outBytes[startIdx++] = Tag;

            //***** name-length ************************************
            tempNum = BitConverter.GetBytes(CONSTANTS.ZERO_VALUE);
            Array.Copy(tempNum, 0, outBytes, startIdx, tempNum.Length);

            //***** member-value-length ****************************
            startIdx += tempNum.Length;
            valTemp = IPPUtil.GetValueBytes(Tag, Value);

            tempNum = BitConverter.GetBytes((short)valTemp.Length);
            if (BitConverter.IsLittleEndian) Array.Reverse(tempNum);
            Array.Copy(tempNum, 0, outBytes, startIdx, tempNum.Length);

            //***** member-value **********************************
            startIdx += tempNum.Length;
            Array.Copy(valTemp, 0, outBytes, startIdx, valTemp.Length);     

            return outBytes;
        }
    }
}
