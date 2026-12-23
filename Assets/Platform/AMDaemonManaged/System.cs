namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.SerialId (BoardId/KeychipId value type).
	/// </summary>
	public struct SerialId
	{
		public string Value
		{
			get { return string.Empty; }
		}

		public string ShortValue
		{
			get { return string.Empty; }
		}

		public bool IsEmpty
		{
			get { return true; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.System static facade. Reports generic
	/// machine identity; real keychip identity comes from MaiRuntimeConfig via AmDaemonSafe.
	/// </summary>
	public static class System
	{
		/// <summary>SDGB region (1.60): China. Used by WarningProcess; AMDaemon.NET exposes AMDaemon.RegionCode.</summary>
	public static RegionCode RegionCode
	{
		get { return AMDaemon.RegionCode.China; }
	}

	public static bool IsDevelop
		{
			get { return false; }
		}

		public static string GameId
		{
			get { return "SDGB"; }
		}

		public static SerialId BoardId
		{
			get { return default(SerialId); }
		}

		public static SerialId KeychipId
		{
			get { return default(SerialId); }
		}

		public static int ModelType
		{
			get { return 0; }
		}

		public static string AppRootPath
		{
			get { return string.Empty; }
		}
	}
}
