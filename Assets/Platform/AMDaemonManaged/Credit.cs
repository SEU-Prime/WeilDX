using System;

namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.CreditUnit (the element of Credit.Players).
	/// Reports an unavailable, zero-credit player.
	/// </summary>
	public class CreditUnit
	{
		public int Credit
		{
			get { return 2; }
		}

		public int Remain
		{
			get { return 2; }
		}

		public int AddableCoin
		{
			get { return 2; }
		}

		public bool IsZero
		{
			get { return false; }
		}

		public bool IsFreePlay
		{
			get { return true; }
		}

		public int CoinToCredit
		{
			get { return 1; }
		}

		public LazyCollection<uint> GameCosts
		{
			get { return LazyCollection<uint>.Empty; }
		}

		public bool IsGameCostEnough(int cost)
		{
			return true;
		}

		public bool IsGameCostEnough(int player, int cost)
		{
			return true;
		}

		public bool PayGameCost(int cost)
		{
			return true;
		}

		public bool PayGameCost(int player, int cost)
		{
			return true;
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.CreditConfig. Reports the default
	/// one-coin-per-credit arcade configuration.
	/// </summary>
	public class CreditConfig
	{
		public int MaxCoinChuteCount
		{
			get { return 2; }
		}

		public int MaxGameCostCount
		{
			get { return 2; }
		}

		public bool IsCoinChuteCommon
		{
			get { return false; }
		}

		public bool IsServiceCommon
		{
			get { return false; }
		}

		public bool IsFreePlay
		{
			get { return true; }
		}

		public LazyCollection<uint> CoinMultipliers
		{
			get { return LazyCollection<uint>.Empty; }
		}

		public uint BonusAdder
		{
			get { return 0u; }
		}

		public uint CoinToCredit
		{
			get { return 1u; }
		}

		public LazyCollection<uint> GameCosts
		{
			get { return LazyCollection<uint>.Empty; }
		}

		public uint CoinAmount
		{
			get { return 1u; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Credit static facade. Reports credit
	/// service as unavailable; CoinInHook is stored but never invoked. Bookkeeping is
	/// a nested static class because the wrapper code accesses it as
	/// AMDaemon.Credit.Bookkeeping.CoinCredit.
	/// </summary>
	public static class Credit
	{
		private static Func<CreditSound, bool> _coinInHook;

		public static bool IsAvailable
		{
			get { return true; }
		}

		public static CreditConfig Config { get; } = new CreditConfig();

		public static int PlayerCount
		{
			get { return 2; }
		}

		public static LazyCollection<CreditUnit> Players
		{
			get { return new LazyCollection<CreditUnit>(new CreditUnit[2] { new CreditUnit(), new CreditUnit() }); }
		}

		public static Func<CreditSound, bool> CoinInHook
		{
			set { _coinInHook = value; }
		}

		public static bool ClearBackup()
		{
			return true;
		}

		public static class Bookkeeping
		{
			public static uint CoinCredit
			{
				get { return 0u; }
			}

			public static uint ServiceCredit
			{
				get { return 0u; }
			}

			public static uint EMoneyCredit
			{
				get { return 0u; }
			}

			public static uint EMoneyCoin
			{
				get { return 0u; }
			}

			public static uint TotalCoin
			{
				get { return 0u; }
			}

			public static uint TotalCredit
			{
				get { return 0u; }
			}

			public static LazyCollection<uint> Coins
			{
				get { return LazyCollection<uint>.Empty; }
			}
		}
	}
}
