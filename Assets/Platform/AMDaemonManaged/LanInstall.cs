namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.LanInstall static facade. The managed
	/// simulation has no LAN cabinet installation; reports not-server, no exit needed.
	/// </summary>
	public static class LanInstall
	{
		public static bool IsServer
		{
			get { return false; }
		}

		public static bool IsClient
		{
			get { return false; }
		}

		public static bool IsAvailable
		{
			get { return false; }
		}

		public static bool IsExitNeeded
		{
			get { return false; }
		}

		public static int ServerCount
		{
			get { return 0; }
		}
	}
}
