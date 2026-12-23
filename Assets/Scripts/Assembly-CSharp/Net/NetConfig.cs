namespace Net
{
	public static class NetConfig
	{
		public const int DefaultTimeOutInMSec = 10000;

		public const int DefaultTimeOutInMSecLong = 60000;

		public const int DefaultMaxRecreate = 0;

		public const int DefaultMaxRetry = 3;

		public const int DefaultTimeOutMSecToErrorWithDownload = 180000;

		public const int DefaultRetryCountToErrorWithDownload = 5000;

		public const int DefaultRetryCountToErrorWithSamePacket = 1000;

		public const int DefaultTimeOutMSecToSkipWithUpload = 60000;

		public const int DefaultRetryCountToSkipWithUpload = 1000;

		public static int TimeOutInMSec { get; set; } = 10000;


		public static int TimeOutInMSecLong { get; set; } = 60000;


		public static int MaxRecreate { get; set; } = 0;


		public static int MaxRetry { get; set; } = 3;


		public static float RetryWaitInSec { get; set; } = 3f;


		public static string ClientId { get; set; } = string.Empty;


		public static int TimeOutMSecToErrorWithDownload { get; set; } = 180000;


		public static int RetryCountToErrorWithDownload { get; set; } = 5000;


		public static int RetryCountToErrorWithSamePacket { get; set; } = 1000;


		public static int TimeOutMSecToSkipWithUpload { get; set; } = 60000;


		public static int RetryCountToSkipWithUpload { get; set; } = 1000;

	}
}
