using System;

namespace AMDaemon.Allnet
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.Allnet.Auth static facade. Reports the
	/// ALLS auth service as unavailable so network-dependent power-on checks degrade
	/// the same way as the rest of the managed AMDaemon stubs.
	/// </summary>
	public static class Auth
	{
		private static readonly string[] EmptyStrings = new string[0];

		public static bool IsAvailable
		{
			get { return false; }
		}

		public static bool IsGood
		{
			get { return false; }
		}

		public static bool IsDevelop
		{
			get { return false; }
		}

		public static DateTime AuthTime
		{
			get { return DateTime.MinValue; }
		}

		public static string AuthData
		{
			get { return string.Empty; }
		}

		public static LineType LineType
		{
			get { return LineType.Unknown; }
		}

		public static string GameServerUri
		{
			get { return string.Empty; }
		}

		public static string GameServerHost
		{
			get { return string.Empty; }
		}

		public static uint LocationId
		{
			get { return 0u; }
		}

		public static string LocationName
		{
			get { return string.Empty; }
		}

		public static string[] LocationNicknames
		{
			get { return EmptyStrings; }
		}

		public static int RegionCode
		{
			get { return 0; }
		}

		public static string[] RegionNames
		{
			get { return EmptyStrings; }
		}

		public static string CountryCode
		{
			get { return string.Empty; }
		}
	}
}
