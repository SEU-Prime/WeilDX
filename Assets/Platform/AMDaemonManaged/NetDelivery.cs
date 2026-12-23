using System;

namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.NetDeliveryProgress.
	/// </summary>
	public struct NetDeliveryProgress
	{
		public int Current
		{
			get { return 0; }
		}

		public int Total
		{
			get { return 0; }
		}

		public float Percentage
		{
			get { return 0f; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.NetDeliveryAppImageInfo /
	/// NetDeliveryOptionImageInfo. Exposes both Progress and TotalProgress so the
	/// single type serves the App and Option image info call sites.
	/// </summary>
	public class NetDeliveryImageInfo
	{
		public Version Version
		{
			get { return new Version(0u, 0u, 0u); }
		}

		public NetDeliveryProgress Progress
		{
			get { return default(NetDeliveryProgress); }
		}

		public NetDeliveryProgress TotalProgress
		{
			get { return default(NetDeliveryProgress); }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.NetDeliveryTimeInfo.
	/// </summary>
	public class NetDeliveryTimeInfo
	{
		public DateTime Order
		{
			get { return DateTime.MinValue; }
		}

		public DateTime Release
		{
			get { return DateTime.MinValue; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.NetDelivery static facade. Reports no
	/// application or option image present.
	/// </summary>
	public static class NetDelivery
	{
		public static bool IsAvailable
		{
			get { return false; }
		}

		public static bool IsExistsApp
		{
			get { return false; }
		}

		public static bool IsExistsOption
		{
			get { return false; }
		}

		public static bool IsExitNeeded
		{
			get { return false; }
		}

		public static NetDeliveryImageInfo AppImageInfo
		{
			get { return new NetDeliveryImageInfo(); }
		}

		public static NetDeliveryImageInfo OptionImageInfo
		{
			get { return new NetDeliveryImageInfo(); }
		}

		public static NetDeliveryTimeInfo AppTimeInfo
		{
			get { return new NetDeliveryTimeInfo(); }
		}

		public static NetDeliveryTimeInfo OptionTimeInfo
		{
			get { return new NetDeliveryTimeInfo(); }
		}
	}
}
