namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.AimeId. The managed simulation resolves
	/// the simulated card id via MaiRuntimeConfig and keeps AimeId as an opaque
	/// value wrapper with the sentinel members the wrapper code touches.
	/// </summary>
	public struct AimeId
	{
		public static readonly AimeId Zero = new AimeId(0u);

		public static readonly AimeId Invalid = new AimeId(0u);

		public uint Value;

		public AimeId(uint value)
		{
			Value = value;
		}

		public bool IsValid
		{
			get { return Value != 0u && Value != 0xFFFFFFFFu; }
		}

		public static bool operator ==(AimeId left, AimeId right)
		{
			return left.Value == right.Value;
		}

		public static bool operator !=(AimeId left, AimeId right)
		{
			return left.Value != right.Value;
		}

		public override bool Equals(object obj)
		{
			return obj is AimeId && ((AimeId)obj).Value == Value;
		}

		public override int GetHashCode()
		{
			return Value.GetHashCode();
		}

		public override string ToString()
		{
			return Value.ToString();
		}

		public static implicit operator uint(AimeId self)
		{
			return self.Value;
		}
	}
}
