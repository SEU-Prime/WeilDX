using System;

namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.Core static facade. The managed
	/// simulation reports the daemon as not ready so AmManager stays on its
	/// InitializeForSimulation path. Execute/Kill/Reboot are no-ops.
	/// </summary>
	public static class Core
	{
		private static Action<DaemonException> _exceptionHook;

		public static bool IsReady
		{
			get { return true; }
		}

		public static Action<DaemonException> ExceptionHook
		{
			set { _exceptionHook = value; }
		}

		public static void Execute()
		{
		}

		public static void Kill(NextProcess nextProcess)
		{
		}

		public static void Reboot()
		{
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Sequence static facade. The managed
	/// simulation never drives AMDaemon play state; every command is a no-op.
	/// </summary>
	public static class Sequence
	{
		public static bool IsTest
		{
			get { return false; }
		}

		public static bool IsPlaying(int player)
		{
			return false;
		}

		public static bool IsPlayingAny
		{
			get { return false; }
		}

		public static bool BeginPlay(int player)
		{
			return false;
		}

		public static bool EndPlay(int player)
		{
			return false;
		}

		public static bool BeginTest()
		{
			return false;
		}

		public static bool EndTest()
		{
			return false;
		}

		public static bool ClearBackup()
		{
			return true;
		}

		public static class Bookkeeping
		{
			public static TimeSpan TotalTime
			{
				get { return TimeSpan.Zero; }
			}
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.ErrorInfo. Reports no error.
	/// </summary>
	public class ErrorInfo
	{
		public bool IsOccurred
		{
			get { return false; }
		}

		public int Number
		{
			get { return 0; }
		}

		public int SubNumber
		{
			get { return 0; }
		}

		public string Message
		{
			get { return string.Empty; }
		}

		public ErrorResetType ResetType
		{
			get { return ErrorResetType.None; }
		}

		public DateTime Time
		{
			get { return DateTime.MinValue; }
		}

		public string MakeNumberString()
		{
			return string.Empty;
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Error static facade. Reports no error.
	/// </summary>
	public static class Error
	{
		public static ErrorInfo Info { get; } = new ErrorInfo();

		public static bool IsOccurred
		{
			get { return false; }
		}

		public static int Number
		{
			get { return 0; }
		}

		public static int SubNumber
		{
			get { return 0; }
		}

		public static string Message
		{
			get { return string.Empty; }
		}

		public static ErrorResetType ResetType
		{
			get { return ErrorResetType.None; }
		}

		public static bool CanReset
		{
			get { return false; }
		}

		public static DateTime Time
		{
			get { return DateTime.MinValue; }
		}

		public static string MakeNumberString()
		{
			return string.Empty;
		}

		public static bool Set(int number)
		{
			return false;
		}

		public static bool Set(int number, int subNumber)
		{
			return false;
		}

		public static bool Reset()
		{
			return false;
		}
	}
}
