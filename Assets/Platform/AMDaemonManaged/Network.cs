using System;

namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.NetworkProperty.
	/// </summary>
	public class NetworkProperty
	{
		public string Address
		{
			get { return "127.0.0.1"; }
		}

		public string SubnetMask
		{
			get { return "255.255.255.0"; }
		}

		public string Gateway
		{
			get { return "127.0.0.1"; }
		}

		public string PrimaryDns
		{
			get { return "8.8.8.8"; }
		}

		public string SecondaryDns
		{
			get { return "8.8.4.4"; }
		}

		public bool IsValid
		{
			get { return false; }
		}

		public bool IsDhcpEnabled
		{
			get { return false; }
		}
	}

	public enum NetworkTestItem
	{
		IpAddress = 0,
		Gateway = 1,
		LanDns = 2,
		Hops = 3,
		LineType = 4,
		AllnetAuth = 5,
		Aime = 6,
		EMoney = 7,
		AimePay = 8,
	}

	public enum NetworkTestState
	{
		None = 0,
		Busy = 1,
		Done = 2,
	}

	public enum TestResult
	{
		None = 0,
		NA = 1,
		Good = 2,
		Bad = 3,
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET's NetworkTestItem.ToText extension.
	/// </summary>
	public static class NetworkTestItemExtensions
	{
		public static string ToText(this NetworkTestItem item)
		{
			return item.ToString();
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.NetworkTestInfo. Reports the test as
	/// completed with no results.
	/// </summary>
	public class NetworkTestInfo
	{
		public bool IsRunning
		{
			get { return false; }
		}

		public bool IsCompleted
		{
			get { return true; }
		}

		public LazyCollection<NetworkTestItem> AvailableItems
		{
			get { return LazyCollection<NetworkTestItem>.Empty; }
		}

		public int AvailableItemCount
		{
			get { return 0; }
		}

		public int Hops
		{
			get { return 0; }
		}

		public bool IsBusy(NetworkTestItem item)
		{
			return false;
		}

		public bool IsDone(NetworkTestItem item)
		{
			return true;
		}

		public TestResult GetResult(NetworkTestItem item)
		{
			return TestResult.NA;
		}

		public NetworkTestState GetState(NetworkTestItem item)
		{
			return NetworkTestState.Done;
		}

		public string GetStatusText(NetworkTestItem item)
		{
			return string.Empty;
		}

		public string GetStatusText(NetworkTestItem item, bool detail)
		{
			return string.Empty;
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Network static facade. Reports LAN as
	/// unavailable; StartTest is a no-op.
	/// </summary>
	public static class Network
	{
		public static bool IsAvailable
		{
			get { return false; }
		}

		public static bool IsLanAvailable
		{
			get { return false; }
		}

		public static bool IsLocationLanAvailable
		{
			get { return false; }
		}

		public static bool IsWanAvailable
		{
			get { return false; }
		}

		public static NetworkProperty Property
		{
			get { return new NetworkProperty(); }
		}

		public static NetworkTestInfo PowerOnTestInfo
		{
			get { return new NetworkTestInfo(); }
		}

		public static NetworkTestInfo TestInfo
		{
			get { return new NetworkTestInfo(); }
		}

		public static bool CanStartTest
		{
			get { return false; }
		}

		public static void StartTest()
		{
		}
	}
}
