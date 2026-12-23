namespace AMDaemon
{
	public enum ErrorResetType
	{
		None = 0,
		Any = 1,
		Shutdown = 2,
		Operation = 3,
		Test = 4,
	}

	public enum AimeCommand
	{
		ScanOffline = 0,
		Scan = 1,
	}

	public enum AimeConfirm
	{
		None = 0,
		FeliCaDB = 1,
		AimeDB = 2,
	}

	public enum AimeLedStatus
	{
		None = 0,
		Scanning = 1,
		Success = 2,
		Warning = 3,
		Error = 4,
	}

	public enum AimeErrorCategory
	{
		None = 0,
		Warning = 1,
		Network = 2,
		Fatal = 3,
		Unknown = 4,
	}

	public enum AimeOfflineIdType
	{
		None = 0,
		AccessCode = 1,
		FeliCaId = 2,
	}

	public enum AimeLogStatus
	{
		Enter = 0,
		Continue = 1,
		Leave = 2,
		Cancel = 3,
	}

	public enum CreditSound
	{
		None = 0,
		Coin = 1,
		Credit = 2,
	}

	public enum NextProcess
	{
		Auto = 0,
		SegaBoot = 1,
		SegaBootError = 2,
		SystemTest = 3,
	}

	public enum BackupDevice
	{
		Eeprom = 0,
		Sram = 1,
		File = 2,
	}

	public enum BackupRecordStatus
	{
		Valid = 0,
		DiffApp = 1,
		BrokenData = 2,
		InvalidCall = -1,
	}

	public enum EMoneyBrandId
	{
		Nanaco = 0,
		Edy = 1,
		Transport = 2,
		Waon = 3,
		Paseli = 4,
		iD = 5,
		Sapica = 6,
	}

	public enum EMoneyResultStatus
	{
		Fail = 0,
		Success = 1,
		Unconfirm = 2,
		Incomplete = 3,
		Cancel = 4,
	}

	public enum RegionCode
	{
		Unknown = 0,
		Japan = 1,
		China = 2,
		Export = 3,
	}
}
