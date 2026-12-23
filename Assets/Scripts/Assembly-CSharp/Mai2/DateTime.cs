using System;
using System.Runtime.InteropServices;

namespace MAI2
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct DateTime
	{
		public static System.DateTime Now => GetDateTimeNow();

		public static System.DateTime Today => GetDateTimeToday();

		private static System.DateTime GetDateTimeNow()
		{
			TimeSpan baseUtcOffset = TimeZoneInfo.Local.BaseUtcOffset;
			return System.DateTime.UtcNow + baseUtcOffset;
		}

		private static System.DateTime GetDateTimeToday()
		{
			System.DateTime dateTimeNow = GetDateTimeNow();
			TimeSpan timeSpan = new TimeSpan(dateTimeNow.Hour, dateTimeNow.Minute, dateTimeNow.Second);
			return dateTimeNow - timeSpan;
		}
	}
}
