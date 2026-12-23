using System;

namespace AMDaemon.Allnet
{
	public enum LineType
	{
		Unknown = 0,
		Broadband = 1,
		Mobile = 2,
		Xdsl = 3,
	}

	public enum AccountingMode
	{
		None = 0,
		A = 1,
		B1 = 2,
		B2 = 3,
	}

	public enum AccountingPlayCountMonth
	{
		Current = 0,
		Last = 1,
		BeforeLast = 2,
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Allnet.AccountingPlayCountMonthInfo.
	/// </summary>
	public struct AccountingPlayCountMonthInfo
	{
		public int Year;
		public int Month;
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Allnet.AccountingPlayCountItem.
	/// The managed simulation reports no play-count history.
	/// </summary>
	public struct AccountingPlayCountItem
	{
		public bool IsValid
		{
			get { return false; }
		}

		public AccountingPlayCountMonthInfo Month
		{
			get { return default(AccountingPlayCountMonthInfo); }
		}

		public int Count
		{
			get { return 0; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Allnet.AccountingHandle. A value type
	/// with a Zero sentinel; the managed simulation never holds a real handle.
	/// </summary>
	public struct AccountingHandle
	{
		public static readonly AccountingHandle Zero = default(AccountingHandle);

		public bool IsValid
		{
			get { return false; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Allnet.AccountingUnit (element of
	/// Accounting.Players). All accounting calls return false/zero.
	/// </summary>
	public class AccountingUnit
	{
		public AccountingHandle BeginPlay(int kind, int status)
		{
			return AccountingHandle.Zero;
		}

		public bool EndPlay(AccountingHandle handle, int kind, int status, int count)
		{
			return false;
		}

		public bool AccountItem(int kind, int status, int count)
		{
			return false;
		}

		public bool PutGeneralId(int kind, string data)
		{
			return false;
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Allnet.Accounting static facade.
	/// Reports accounting as unavailable with no players.
	/// </summary>
	public static class Accounting
	{
		public static bool IsAvailable
		{
			get { return false; }
		}

		public static bool IsReporting
		{
			get { return false; }
		}

		public static int PlayerCount
		{
			get { return 0; }
		}

		public static AMDaemon.LazyCollection<AccountingUnit> Players
		{
			get { return AMDaemon.LazyCollection<AccountingUnit>.Empty; }
		}

		public static AccountingMode Mode
		{
			get { return AccountingMode.None; }
		}

		public static bool IsLogFull
		{
			get { return false; }
		}

		public static bool IsNearFullEnabled
		{
			get { return false; }
			set { }
		}

		public static DateTime ReportTime
		{
			get { return DateTime.MinValue; }
		}

		public static DateTime BackgroundReportTime
		{
			get { return DateTime.MinValue; }
		}

		public static AccountingPlayCountItem GetPlayCountItem(AccountingPlayCountMonth month)
		{
			return default(AccountingPlayCountItem);
		}

		public static void SetNearFullEnabled(bool value)
		{
		}
	}
}
