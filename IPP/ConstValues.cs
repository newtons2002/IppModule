using System;

namespace IPP
{
	public enum MESSAGE_TYPE { REQUEST, RESPONSE };
	public enum CHARSET_TYPE { UTF8, UTF16 };
	public enum ATTR_GROUP { NA, OPERATION, JOB };
	public class DELIMITER_TAG
	{
		public const byte BEGIN_ATTRIBUTE_GROUP = 0x00;
		public const byte OPERATION_ATTRIBUTES = 0x01;
		public const byte JOB_ATTRIBUTES = 0x02;
		public const byte END_OF_ATTRIBUTES = 0x03;
		public const byte PRINTER_ATTRIBUTES = 0x04;
		public const byte UNSUPPORTED_ATTRIBUTES = 0x05;
	}
	public class VALUE_TAG
	{
		public const byte UNSPPORTED = 0x10;
		public const byte UNKNOWN = 0x12;
		public const byte NO_VALUE = 0x13;

		public const byte UINT = 0x20;
		public const byte INT = 0x21;
		public const byte BOOL = 0x22;                  // signed-byte
		public const byte ENUM = 0x23;

		public const byte OCTET_STRING = 0x30;
		public const byte DATETIME = 0x31;              // 11 octets - "DateAndTime" [RFC 2579]
		public const byte RESOLUTION = 0x32;            // 9 octest - 2 Signed-Integer (cross feed direction / feed direction_ + 1 Signed-Byte (unit value)
		public const byte RANGE_OF_INT = 0x33;          // 8 octets - 2 Signed-Integer (Lower Bound / Upper Bound)
		public const byte BEG_COLLECTION = 0x34;
		public const byte TEXT_WITH_LANG = 0x35;        // 4 fields : 1(Sigend-short) : 다음 octet 개수, 2: natural language type, 3(Sigend-Short) : 다음 octet 개수, 4: text 
		public const byte NAME_WITH_LANG = 0x36;        // 4 fields : 1(Sigend-short) : 다음 octet 개수, 2: natural language type, 3(Sigend-Short) : 다음 octet 개수, 4: text 
		public const byte END_COLLECTION = 0x37;

		public const byte UCHAR_STRING = 0x40;
		public const byte TEXT_WITHOUT_LANG = 0x4;      // localized string
		public const byte NAME_WITHOUT_LANG = 0x42;     // localized string
		public const byte UCHAR_STRING_EXT = 0x43;
		public const byte KEYWORD = 0x44;               // ascii string
		public const byte URI = 0x45;                   // ascii string
		public const byte URI_SCHEME = 0x46;            // ascii string
		public const byte CHARSET = 0x47;               // ascii string
		public const byte NANTURAL_LANG = 0x48;         // ascii string
		public const byte MIME_MEDIA_TYPE = 0x49;       // ascii string
		public const byte MEMBER_ATTR_NAME = 0x4a;
	}
	public class OPERATION_TAG
	{
		public const short PRINT_JOP_OP = 0x0002;
		public const short PRINT_URI_OP = 0x0003;
		public const short VALIDATE_JOB_OP = 0x0004;
		public const short CREATE_JOB_OP = 0x0005;
		public const short SEND_DOCUMENT_OP = 0x0006;
		public const short SEND_URI_OP = 0x0007;
		public const short CANCEL_JOB_OP = 0x0008;
		public const short GET_JOB_ATTR_OP = 0x0009;
		public const short GET_JOBS_OP = 0x000a;
		public const short GET_PRINTER_ATTR_OP = 0x000b;
		public const short HOLD_JOB_OP = 0x000c;
		public const short RELEASE_JOB_OP = 0x000d;
		public const short RESTART_JOB_OP = 0x000e;
		public const short PAUSE_PRINTER_OP = 0x0010;
		public const short RESUME_PRINTER_OP = 0x0011;
		public const short PURGE_JOBS_OP = 0x0012;
	}

	public class CONSTANTS
	{
		public const short ZERO_VALUE = 0x0000;
		public const UInt16 VERSION_INFO = 0x0101;  // ipp 1.1
	}
	public class STATUS_CODE
    {
		public const short SUCCESSFUL_OK = 0x0000;
		public const short SUCCESSFUL_OK_IGNORED_OR_SUBSTITUTED = 0x0001;
		public const short SUCCESSFUL_OK_CONFLICTING = 0x0002;
		public const short CLIENT_ERROR_BAD_REQUEST = 0x0400;
		public const short CLIENT_ERROR_FORBIDDEN = 0x0401;
		public const short CLIENT_ERROR_NOT_AUTHENTICATED = 0x0402;
		public const short CLIENT_ERROR_NOT_AUTHORIZEd = 0x0403;
		public const short CLIENT_ERROR_NOT_POSSIBLE = 0x0404;
		public const short CLIENT_ERROR_TIMEOUT = 0x0405;
		public const short CLIENT_ERROR_NOT_FOUND = 0x0406;
		public const short CLIENT_ERROR_GONE = 0x0407;
		public const short CLIENT_ERROR_REQUEST_ENTITY_TOO_LARGE = 0x0408;
		public const short CLIENT_ERROR_REQUEST_VALUE_TOO_LONG = 0x0409;
		public const short CLIENT_ERROR_DOC_FORMAT_NOT_SUPPORTED = 0x040a;
		public const short CLIENT_ERROR_ATTR_OR_VALUE_NOT_SUPPORTED = 0x040b;
		public const short CLIENT_ERROR_URI_SCHEME_NOT_SUPPORTED = 0x040c;
		public const short CLIENT_ERROR_CHARSET_NOT_SUPPORTED = 0x040d;
		public const short CLIENT_ERROR_CONFLICTING_ATTR = 0x040e;
		public const short CLIENT_ERROR_COMPRESSION_NOT_SUPPORTED = 0x040f;
		public const short CLIENT_ERROR_COMPRESSION_ERROR = 0x0410;
		public const short CLIENT_ERROR_DOC_FORMAT_ERROR = 0x0411;
		public const short CLIENT_ERROR_DOC_ACCESS_ERROR = 0x0412;
		public const short SERVER_ERROR_INTERNAL_ERROR = 0x0500;
		public const short SERVER_ERROR_OP_NOT_SUPPORTED = 0x0501;
		public const short SERVER_ERROR_SERVICE_UNAVAILABLE = 0x0502;
		public const short SERVER_ERROR_VERSION_NOT_SUPPORTED = 0x0503;
		public const short SERVER_ERROR_DEVICE_ERROR = 0x0504;
		public const short SERVER_ERROR_TEMPORARY_ERROR = 0x0505;
		public const short SERVER_ERROR_NOT_ACCEPTING_JOBS = 0x0506;
		public const short SERVER_ERROR_BUSY = 0x0507;
		public const short SERVER_ERROR_JOB_CANCELED = 0x0508;
		public const short SERVER_ERROR_MULTI_DOC_JOBS_NOT_SUPPORTED = 0x0509;
	}
}
