using System;

namespace Manager
{
	public struct Version
	{
		public string str;

		public int major;

		public int minor;

		public int release;

		public Version(int majorArg, int minorArg, int releaseArg)
		{
			str = string.Empty;
			major = majorArg;
			minor = minorArg;
			release = releaseArg;
		}

		public bool init(string ver = "")
		{
			str = string.Empty;
			major = 0;
			minor = 0;
			release = 0;
			if (ver.Length == 0)
			{
				return true;
			}
			str = ver;
			int num = str.IndexOf('.');
			if (num == -1)
			{
				return false;
			}
			int num2 = str.IndexOf('.', num + 1);
			if (num2 == -1)
			{
				return false;
			}
			if (str.IndexOf('.', num2 + 1) != -1)
			{
				return false;
			}
			string s = str.Substring(0, num);
			string s2 = str.Substring(num + 1, num2 - num - 1);
			string s3 = str.Substring(num2 + 1);
			try
			{
				major = int.Parse(s);
				minor = int.Parse(s2);
				release = int.Parse(s3);
			}
			catch (Exception)
			{
				init();
				return false;
			}
			return true;
		}

		public static bool operator <(Version me, Version other)
		{
			return getCompareVal(ref me, ref other) < 0;
		}

		public static bool operator <=(Version me, Version other)
		{
			return getCompareVal(ref me, ref other) <= 0;
		}

		public static bool operator >(Version me, Version other)
		{
			return getCompareVal(ref me, ref other) > 0;
		}

		public static bool operator >=(Version me, Version other)
		{
			return getCompareVal(ref me, ref other) >= 0;
		}

		public static bool operator ==(Version me, Version other)
		{
			return getCompareVal(ref me, ref other) == 0;
		}

		public static bool operator !=(Version me, Version other)
		{
			return getCompareVal(ref me, ref other) != 0;
		}

		public override bool Equals(object o)
		{
			return (Version)o == this;
		}

		public override int GetHashCode()
		{
			return major * 1000 * 1000 + minor * 1000 + release;
		}

		private static int getCompareVal(ref Version me, ref Version other)
		{
			if (me.major != other.major)
			{
				return me.major - other.major;
			}
			if (me.minor != other.minor)
			{
				return me.minor - other.minor;
			}
			if (me.release != other.release)
			{
				return me.release - other.release;
			}
			return 0;
		}
	}
}
