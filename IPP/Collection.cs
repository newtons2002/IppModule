using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace IPP
{
    public class Collection
    {
        public string Name { get; set; } = "";
        public List<Member> members = new List<Member>();

        public Collection(BinaryReader reader)
        {
            //***** name-length ***************************************
            short nameLen = IPPUtil.ReadInt16BigEndian(reader);

            //***** name **********************************************
            if (nameLen > 0)
            {
                byte[] nameBytes = reader.ReadBytes(nameLen);
                Name = Encoding.UTF8.GetString(nameBytes);
            }

            //***** value-length **************************************
            short tempLen = IPPUtil.ReadInt16BigEndian(reader);
            if(tempLen != 0)
                throw new Exception(
                    String.Format("[Collection] value-length should be 0"));

            //***** member-attribute **********************************
            if(nameLen > 0)
                Console.Write($"\n{Name} = {{");
            else
                Console.Write($"\n{{");

            while (true)
            {
                byte tag = reader.ReadByte();
                if (tag == VALUE_TAG.END_COLLECTION)
                    break;

                if (tag == VALUE_TAG.MEMBER_ATTR_NAME)
                {
                    members.Add(new(reader));
                }
            }

            //***** end-name-length ***********************************
            tempLen = IPPUtil.ReadInt16BigEndian(reader);
            if (tempLen != 0)
                throw new Exception(
                    String.Format("[Collection] end-name-length should be 0"));

            //***** end-value-length **********************************
            tempLen = IPPUtil.ReadInt16BigEndian(reader);
            if (tempLen != 0)
                throw new Exception(
                    String.Format("[Collection] end-value-length should be 0"));

            Console.Write("\n}");
        }

        public int GetSize()
        {
            int outSize = 10;   // value-tag(1), name-length(2), value-length(2), end-value-tag(1), end-name-length(2), end-value-length(2)

            byte[] temp = Encoding.UTF8.GetBytes(Name);
            outSize += temp.Length;

            foreach(Member mem in members)
            {
                outSize += mem.GetSize();
            }

            return outSize;
        }

        public byte[] GetBytes()
        {
            byte[] outBytes = new byte[GetSize()];

            //***** value-tag ******************************************
            outBytes[0] = VALUE_TAG.BEG_COLLECTION;

            //***** name-length ****************************************
            int startIdx = 1;
            byte[] tempVal = Encoding.UTF8.GetBytes(Name);
            byte[] tempNum = BitConverter.GetBytes((short)tempVal.Length);
            if (BitConverter.IsLittleEndian) Array.Reverse(tempNum);
            Array.Copy(tempNum, 0, outBytes, startIdx, tempNum.Length);

            //***** name **********************************************
            startIdx += tempNum.Length;
            Array.Copy(tempVal, 0, outBytes, startIdx, tempVal.Length);

            //***** value-length **************************************
            startIdx += tempVal.Length;
            tempNum = BitConverter.GetBytes(CONSTANTS.ZERO_VALUE);
            Array.Copy(tempNum, 0, outBytes, startIdx, tempNum.Length);

            //***** member-attribute **********************************
            startIdx += tempNum.Length;
            foreach (Member mem in members)
            {
                tempVal = mem.GetBytes();
                Array.Copy(tempVal, 0, outBytes, startIdx, tempVal.Length);
                startIdx += tempVal.Length;
            }

            //***** end-value-tag *************************************
            outBytes[startIdx++] = VALUE_TAG.END_COLLECTION;

            //***** end-name-length ***********************************
            tempNum = BitConverter.GetBytes(CONSTANTS.ZERO_VALUE);
            Array.Copy(tempNum, 0, outBytes, startIdx, tempNum.Length);

            //***** end-value-length **********************************
            startIdx += tempNum.Length;
            Array.Copy(tempNum, 0, outBytes, startIdx, tempNum.Length);   // end-value-length (== 0x0000)

            return outBytes;
        }
    }
}
