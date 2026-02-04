using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace IPP
{
	public class IppMessage
	{
		public string IpAddr { get; set; }
		public byte MajorVersion { get; set; }
		public byte MinorVersion { get; set; }
		public int RequestId { get; set; }
		public byte[] RawData { get; set; } = null;    // optional
		public ATTR_GROUP OpGroup { get; set; }
		public List<Attribute> IppOpAttributes { get; set; } = new List<Attribute>();
		public List<Collection> IppOpCollections { get; set; } = new List<Collection>();
		public List<Attribute> IppJobAttributes { get; set; } = new List<Attribute>();
		public List<Collection> IppJobCollections { get; set; } = new List<Collection>();

		public virtual short GetId()
		{
			return 0;
		}
		public virtual void SetId(short id)
        {
			return;
        }

		public virtual void Generate()
		{
			MajorVersion = IPPUtil.MajorVersion;
			MinorVersion = IPPUtil.MinorVersion;

			IppOpAttributes.Add(new Attribute()
			{
				Tag = VALUE_TAG.CHARSET,
				Name = "attributes-charset",
				Value = (object)"utf-8"
			});
			IppOpAttributes.Add(new Attribute()
			{
				Tag = VALUE_TAG.NANTURAL_LANG,
				Name = "attributes-natural-language",
				Value = (object)"en-us"
			});
		}

		public void Parse(byte[] data)
		{
			using (var ms = new MemoryStream(data))
			using (var reader = new BinaryReader(ms))
			{
				// Version
				MajorVersion = reader.ReadByte();
				MinorVersion = reader.ReadByte();
				Console.WriteLine($"[IppReceive] Version : {MajorVersion}.{MinorVersion}");

				// Status Code
				SetId(IPPUtil.ReadInt16BigEndian(reader));
				Console.WriteLine($"[IppReceive] Status code : {GetId()}");

				// Request ID
				RequestId = IPPUtil.ReadInt32BigEndian(reader);
				Console.WriteLine($"[IppReceive] Request ID : {RequestId}");
				if (RequestId == 0)
					throw new Exception(String.Format("Request ID should not be 0"));

				// Attributes
				while (ms.Position < ms.Length)
				{
					byte tag = reader.ReadByte();

					if (tag == DELIMITER_TAG.END_OF_ATTRIBUTES)
					{
						Console.WriteLine("\n[IppReceive] Parsing Attributes is done.");
						break;
					}

					if (tag < VALUE_TAG.UNSPPORTED)
					{
						// Console.WriteLine($"\n[IppReceive] Delimiter tage : {tag:X}");
						continue;
					}

					if (tag != VALUE_TAG.BEG_COLLECTION)
					{
						// Generate & Add attribute
						IppOpAttributes.Add(new(tag, reader));
					}
					else
					{
						// Read collection
						IppOpCollections.Add(new(reader));
					}
				}
			}
		}

		public byte[] GetBytes()
		{
			byte[] outBytes = new byte[GetSize()];

			outBytes[0] = MajorVersion;
			outBytes[1] = MinorVersion;

			byte[] temp = BitConverter.GetBytes(GetId());
			if (BitConverter.IsLittleEndian) Array.Reverse(temp);
			Array.Copy(temp, 0, outBytes, 2, temp.Length);

			temp = BitConverter.GetBytes(RequestId);
			if (BitConverter.IsLittleEndian) Array.Reverse(temp);
			Array.Copy(temp, 0, outBytes, 4, temp.Length);

			int startIdx = 8;
			if (IppOpAttributes.Count > 0 || IppOpCollections.Count > 0)
			{
				outBytes[startIdx++] = DELIMITER_TAG.OPERATION_ATTRIBUTES;
				foreach (Attribute attr in IppOpAttributes)
				{
					byte[] attrTemp = attr.GetBytes();
					Array.Copy(attrTemp, 0, outBytes, startIdx, attrTemp.Length);
					startIdx += attrTemp.Length;

				}
				foreach (Collection coln in IppOpCollections)
				{
					byte[] colnTemp = coln.GetBytes();
					Array.Copy(colnTemp, 0, outBytes, startIdx, colnTemp.Length);
					startIdx += colnTemp.Length;
				}
			}

			if (IppJobAttributes.Count > 0 || IppJobCollections.Count > 0)
			{
				outBytes[startIdx++] = DELIMITER_TAG.JOB_ATTRIBUTES;
				foreach (Attribute attr in IppJobAttributes)
				{
					byte[] attrTemp = attr.GetBytes();
					Array.Copy(attrTemp, 0, outBytes, startIdx, attrTemp.Length);
					startIdx += attrTemp.Length;

				}
				foreach (Collection coln in IppJobCollections)
				{
					byte[] colnTemp = coln.GetBytes();
					Array.Copy(colnTemp, 0, outBytes, startIdx, colnTemp.Length);
					startIdx += colnTemp.Length;
				}
			}

			outBytes[startIdx++] = DELIMITER_TAG.END_OF_ATTRIBUTES;

			if (RawData != null)
				Array.Copy(RawData, 0, outBytes, startIdx, RawData.Length);

			return outBytes;
		}

		public int GetSize()
		{
			int thisSize = 8;   // version(2), op id(2), request id(4)

			if (IppOpAttributes.Count > 0 || IppOpCollections.Count > 0)
			{
				thisSize++;     // operation-attributes-tag(1)
				
				foreach (Attribute attr in IppOpAttributes)
					thisSize += attr.GetSize();

				foreach (Collection colln in IppOpCollections)
					thisSize += colln.GetSize();
			}

			if (IppJobAttributes.Count > 0 || IppJobCollections.Count > 0)
			{
				thisSize++;     // job-attributes-tag(1)

				foreach (Attribute attr in IppJobAttributes)
					thisSize += attr.GetSize();

				foreach (Collection colln in IppJobCollections)
					thisSize += colln.GetSize();
			}

			thisSize++; //end-of-attributes-tag(1)

			if (RawData != null)
				thisSize += RawData.Length;

			return thisSize;
		}
	}

	public class IppRequest : IppMessage
	{
		public short OperationId { get; set; }
		public string UserName { get; set; } = "anonymous";

		public override short GetId()
        {
			return OperationId;
        }
        public override void SetId(short id)
        {
			OperationId = id;
        }

        public override void Generate()
        {
			base.Generate();
			RequestId = IPPUtil.GetMessageId();

			IppOpAttributes.Add(new Attribute()
			{
				Tag = VALUE_TAG.URI,
				Name = "printer-uri",
				Value = (object)$"ipp://{IpAddr}/ipp"
			});

			switch (OperationId)
			{
				case OPERATION_TAG.GET_PRINTER_ATTR_OP:
					IppOpAttributes.Add(new Attribute()
					{
						Tag = VALUE_TAG.NAME_WITH_LANG,
						Name = "requesting-user-name",
						Value = (object)UserName
					});
					IppOpAttributes.Add(new Attribute()
					{
						Tag = VALUE_TAG.KEYWORD,
						Name = "requested-attributes",
						Value = (object)"all"
					});
					break;
				case OPERATION_TAG.PRINT_JOP_OP:
					IppOpAttributes.Add(new Attribute()
					{
						Tag = VALUE_TAG.NAME_WITHOUT_LANG,
						Name = "job-name",
						Value = (object)"Print Test"
					});
					IppOpAttributes.Add(new Attribute()
					{
						Tag = VALUE_TAG.BOOL,
						Name = "ipp-attribute-fidelity",
						Value = (object)true
					});
					// Job attributes
					IppJobAttributes.Add(new Attribute()
					{
						Tag = VALUE_TAG.NAME_WITHOUT_LANG,
						Name = "document-name",
						Value = (object)"ipp_test_2sides"
					});
					IppJobAttributes.Add(new Attribute()
					{
						Tag = VALUE_TAG.MIME_MEDIA_TYPE,
						Name = "document-format",
						Value = (object)"application/pdf"
					});
					IppJobAttributes.Add(new Attribute()
					{
						Tag = VALUE_TAG.INT,
						Name = "copies",
						Value = (object)((short)1),
					});
					IppJobAttributes.Add(new Attribute()
					{
						Tag = VALUE_TAG.KEYWORD,
						Name = "sides",
						Value = (object)"two-sided-long-edge",
					});
					break;
				default:
					throw new Exception(String.Format("Other operations have not been implemented yet"));
			}

		}
    }

	public class IppResponse : IppMessage
    {
		public short StatusCode { get; set; } = STATUS_CODE.SUCCESSFUL_OK;
        public override short GetId()
        {
            return StatusCode;
        }
        public override void SetId(short id)
        {
			StatusCode = id;
        }
        public override void Generate()
        {
            base.Generate();

			IppOpAttributes.Add(new Attribute()
			{
				Tag = VALUE_TAG.NAME_WITHOUT_LANG,
				Name = "status-message",
				Value = (object)(IPPUtil.StatusMessageTable[StatusCode])
			});
        }
    }
}
