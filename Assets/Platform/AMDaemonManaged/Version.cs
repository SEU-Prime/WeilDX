namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.Version. A simple value triple matching
	/// the runtime game version reported by AmManager.InitializeForSimulation (1.70.0).
	/// </summary>
	public struct Version
	{
		public uint Major;
		public uint Minor;
		public uint Patch;

		public Version(uint major, uint minor, uint patch)
		{
			Major = major;
			Minor = minor;
			Patch = patch;
		}
	}
}
