using System;

namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.EMoneyBrand. A value type because the
	/// wrapper code uses default(EMoneyBrand).
	/// </summary>
	public struct EMoneyBrand
	{
		public EMoneyBrandId Id
		{
			get { return EMoneyBrandId.Nanaco; }
		}

		public string Name
		{
			get { return string.Empty; }
		}

		public bool HasBalance
		{
			get { return false; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.EMoneySound.
	/// </summary>
	public class EMoneySound
	{
		public string Id
		{
			get { return string.Empty; }
		}

		public string FilePath
		{
			get { return string.Empty; }
		}

		public bool IsStopRequired
		{
			get { return false; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.EMoneyResult.
	/// </summary>
	public class EMoneyResult
	{
		public DateTime Time
		{
			get { return DateTime.MinValue; }
		}

		public EMoneyResultStatus Status
		{
			get { return EMoneyResultStatus.Fail; }
		}

		public EMoneyBrand Brand
		{
			get { return default(EMoneyBrand); }
		}

		public string DealNumber
		{
			get { return string.Empty; }
		}

		public string CardNumber
		{
			get { return string.Empty; }
		}

		public uint Amount
		{
			get { return 0u; }
		}

		public uint BalanceBefore
		{
			get { return 0u; }
		}

		public uint BalanceAfter
		{
			get { return 0u; }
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
	/// Managed replacement for AMDaemon.NET.EMoneyReport.
	/// </summary>
	public class EMoneyReport
	{
		public DateTime Time
		{
			get { return DateTime.MinValue; }
		}

		public bool IsSucceeded
		{
			get { return false; }
		}

		public uint Count
		{
			get { return 0u; }
		}

		public uint Amount
		{
			get { return 0u; }
		}

		public uint AlarmCount
		{
			get { return 0u; }
		}

		public uint AlarmAmount
		{
			get { return 0u; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.EMoneyOperation. The managed simulation
	/// never operates a live e-money terminal; every command returns false and every
	/// state reports idle.
	/// </summary>
	public class EMoneyOperation
	{
		public bool IsBusy
		{
			get { return false; }
		}

		public bool IsCancellable
		{
			get { return false; }
		}

		public bool IsDealAvailable
		{
			get { return false; }
		}

		public bool CanOperateDeal
		{
			get { return false; }
		}

		public bool IsErrorOccurred
		{
			get { return false; }
		}

		public bool IsHeldOver
		{
			get { return false; }
		}

		public bool HasResult
		{
			get { return false; }
		}

		public EMoneyResult Result
		{
			get { return null; }
		}

		public bool AuthTerminal()
		{
			return false;
		}

		public bool RemoveTerminal()
		{
			return false;
		}

		public bool Cancel()
		{
			return false;
		}

		public bool PayToCoin(int player, EMoneyBrandId brandId, uint coins)
		{
			return false;
		}

		public bool RequestBalance(EMoneyBrandId brandId)
		{
			return false;
		}

		public bool CheckDisplay()
		{
			return false;
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.EMoney static facade. Reports the
	/// e-money service as unavailable; SoundHook is stored but never invoked.
	/// </summary>
	public static class EMoney
	{
		private static Action<EMoneySound> _soundHook;

		public static bool IsAvailable
		{
			get { return false; }
		}

		public static bool IsServiceAlive
		{
			get { return false; }
		}

		public static bool IsAuthCompleted
		{
			get { return false; }
		}

		public static bool IsReporting
		{
			get { return false; }
		}

		public static int AvailableBrandCount
		{
			get { return 0; }
		}

		public static LazyCollection<EMoneyBrand> AvailableBrands
		{
			get { return LazyCollection<EMoneyBrand>.Empty; }
		}

		public static bool IsBrandAvailable(EMoneyBrandId brandId)
		{
			return false;
		}

		public static EMoneyOperation Operation
		{
			get { return null; }
		}

		public static Action<EMoneySound> SoundHook
		{
			set { _soundHook = value; }
		}

		public static string TerminalId
		{
			get { return string.Empty; }
		}

		public static int DealResultCount
		{
			get { return 0; }
		}

		public static LazyCollection<EMoneyResult> DealResults
		{
			get { return LazyCollection<EMoneyResult>.Empty; }
		}

		public static int ReportCount
		{
			get { return 0; }
		}

		public static LazyCollection<EMoneyReport> Reports
		{
			get { return LazyCollection<EMoneyReport>.Empty; }
		}
	}
}
