namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.AimeOfflineId. The simulation never
	/// resolves a real Felica offline id; the type exists so AimeReaderManager's
	/// non-simulation state machine compiles against a non-null stub.
	/// </summary>
	public struct AimeOfflineId
	{
		public static readonly AimeOfflineId Zero = default(AimeOfflineId);

		public static AimeOfflineId Make(AccessCode accessCode)
		{
			AimeOfflineId result = default(AimeOfflineId);
			result._type = accessCode.IsValid ? AimeOfflineIdType.AccessCode : AimeOfflineIdType.None;
			result._accessCode = accessCode;
			return result;
		}

		private AimeOfflineIdType _type;
		private AccessCode _accessCode;

		public AimeOfflineIdType Type
		{
			get { return _type; }
		}

		public bool IsValid
		{
			get { return _type != AimeOfflineIdType.None; }
		}

		public AccessCode GetAccessCodeData()
		{
			return _accessCode;
		}

		public object GetFeliCaIdData()
		{
			return null;
		}
	}
}
