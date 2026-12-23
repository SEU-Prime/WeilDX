namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.AimeResult. The managed simulation never
	/// reaches a live AimeUnit result, so every member reports an invalid/empty state.
	/// </summary>
	public class AimeResult
	{
		public bool IsValid
		{
			get { return false; }
		}

		public AccessCode AccessCode
		{
			get { return AccessCode.Invalid; }
		}

		public AimeId AimeId
		{
			get { return AimeId.Invalid; }
		}

		public AimeOfflineId OfflineId
		{
			get { return AimeOfflineId.Zero; }
		}

		public string SegaIdAuthKey
		{
			get { return string.Empty; }
		}

		public string HardVersion
		{
			get { return string.Empty; }
		}

		public string FirmVersion
		{
			get { return string.Empty; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.AimeErrorInfo. Reports no error.
	/// </summary>
	public class AimeErrorInfo
	{
		public AimeErrorCategory Category
		{
			get { return AimeErrorCategory.None; }
		}

		public int Id
		{
			get { return 0; }
		}

		public int Number
		{
			get { return 0; }
		}

		public string Message
		{
			get { return string.Empty; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.AimeUnit. The managed simulation never
	/// constructs a live unit (_unit is always null on the managed path), so these
	/// members exist for compile completeness and never execute at runtime.
	/// </summary>
	public class AimeUnit
	{
		public bool IsBusy
		{
			get { return false; }
		}

		public bool HasConfirm
		{
			get { return false; }
		}

		public AimeConfirm Confirm
		{
			get { return AimeConfirm.None; }
		}

		public bool HasResult
		{
			get { return false; }
		}

		public AimeResult Result
		{
			get { return null; }
		}

		public bool HasError
		{
			get { return false; }
		}

		public AimeErrorInfo ErrorInfo
		{
			get { return null; }
		}

		public bool Start(AimeCommand command)
		{
			return false;
		}

		public void SetLedStatus(AimeLedStatus status)
		{
		}

		public void SetLed(bool onR, bool onG, bool onB)
		{
		}

		public bool Cancel()
		{
			return false;
		}

		public void AcceptConfirm()
		{
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Aime static facade. Reports the reader
	/// as unavailable and accepts SendLog as a no-op.
	/// </summary>
	public static class Aime
	{
		public static bool IsAvailable
		{
			get { return false; }
		}

		public static bool IsDBAlive
		{
			get { return false; }
		}

		public static bool IsFirmUpdating
		{
			get { return false; }
		}

		public static float FirmUpdateProgress
		{
			get { return 0f; }
		}

		public static int UnitCount
		{
			get { return 0; }
		}

		public static LazyCollection<AimeUnit> Units
		{
			get { return LazyCollection<AimeUnit>.Empty; }
		}

		public static void SendLog(AimeId aimeId, AimeLogStatus logStatus)
		{
		}

		public static void SendLog(AimeId aimeId, AimeLogStatus logStatus, int gameCostIndex)
		{
		}
	}
}
