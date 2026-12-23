namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.AccessCode. The simulation treats the
	/// access code as a 20-digit decimal string; CanMake delegates to the same
	/// format check MaiRuntimeConfig uses for the managed access code.
	/// </summary>
	public struct AccessCode
	{
		public static readonly AccessCode Invalid = default(AccessCode);

		public static readonly AccessCode Zero = default(AccessCode);

		private readonly string _value;

		public AccessCode(string value)
		{
			_value = value;
		}

		public bool IsValid
		{
			get { return !string.IsNullOrEmpty(_value) && IsManagedFormat(_value); }
		}

		public static bool CanMake(string value)
		{
			return IsManagedFormat(value);
		}

		public static AccessCode Make(string value)
		{
			return IsManagedFormat(value) ? new AccessCode(value) : Invalid;
		}

		private static bool IsManagedFormat(string value)
		{
			if (value == null || value.Length != 20)
			{
				return false;
			}
			for (int i = 0; i < value.Length; i++)
			{
				if (value[i] < '0' || value[i] > '9')
				{
					return false;
				}
			}
			return true;
		}

		public override string ToString()
		{
			return _value ?? string.Empty;
		}
	}
}
