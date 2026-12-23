using System;

namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.DaemonException. The recovered simulation
	/// never raises a real daemon exception; this type exists so callback signatures
	/// such as Action&lt;DaemonException&gt; compile against the managed stub.
	/// </summary>
	public class DaemonException : Exception
	{
		public DaemonException()
		{
		}

		public DaemonException(string message)
			: base(message)
		{
		}

		public DaemonException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
