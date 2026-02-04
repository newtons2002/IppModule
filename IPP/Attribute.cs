using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace IPP
{
	public class Attribute
	{
		public byte Tag { get; set; }
		public string Name { get; set; } = "";
		public object Value { get; set; }
		public byte[] RawValue { get; set; }    // 원본 Data가 필요한 경우

		public Attribute() { }

		public Attribute(byte tag, BinaryReader reader) 
		{
			//***** value-tag ******************************************
			Tag = tag;

			//***** name-length ****************************************
			short nameLen = IPPUtil.ReadInt16BigEndian(reader);
			if (nameLen > 0)
			{
				//***** name *******************************************
				byte[] nameBytes = reader.ReadBytes(nameLen);
				Name = Encoding.UTF8.GetString(nameBytes);
			}

			//***** value-length ***************************************
			short valueLen = IPPUtil.ReadInt16BigEndian(reader);

			//***** value **********************************************
			byte[] valueBytes = reader.ReadBytes(valueLen);
			Value = IPPUtil.ParseValue(tag, valueBytes);

			if (nameLen > 0)
				Console.Write($"\n{Name} = {Value}");
			else
				Console.Write($", {IPPUtil.ToString(Tag, Value)}");
		}

		public int GetSize()
        {
			int outSize = 5;    // value-tag(1), name-length(2), value-length(2)
			if (Name.Length > 0)
            {
				byte[] temp = Encoding.UTF8.GetBytes(Name);
				outSize += temp.Length;
			}
			outSize += IPPUtil.GetValueSize(Tag, Value);

			return outSize;
		}

		public byte[] GetBytes()
        {
			byte[] outBytes = new byte[GetSize()];

			//***** value-tag ******************************************
			outBytes[0] = Tag;

			//***** name-length ****************************************
			int startIdx = 1;
			byte[] tempNum = BitConverter.GetBytes((short)Name.Length);
			if (BitConverter.IsLittleEndian) Array.Reverse(tempNum);
			Array.Copy(tempNum, 0, outBytes, startIdx, tempNum.Length);

			//***** name ***********************************************
			startIdx += tempNum.Length;
			if(Name.Length > 0)
            {
				byte[] tempName = Encoding.UTF8.GetBytes(Name);
				Array.Copy(tempName, 0, outBytes, startIdx, tempName.Length);
				startIdx += tempName.Length;
            }

			//***** value-length ***************************************
			byte[] tempVal = IPPUtil.GetValueBytes(Tag, Value);
			tempNum = BitConverter.GetBytes((short)tempVal.Length);
			if (BitConverter.IsLittleEndian) Array.Reverse(tempNum);
			Array.Copy(tempNum, 0, outBytes, startIdx, tempNum.Length);

			//***** value **********************************************
			startIdx += tempNum.Length;
			Array.Copy(tempVal, 0, outBytes, startIdx, tempVal.Length);

			return outBytes;
        }
    }
}
