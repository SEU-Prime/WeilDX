using System;

namespace Manager
{
	public class BackupNetworkInformation : IBackup
	{
		public const int BackupVersion = 2;

		private BackupNetworkInformationRecord _record = new BackupNetworkInformationRecord();

		private bool _isDirty;

		public BackupNetworkInformationRecord.PingResult[] pingResult => _record.pingResult;

		public int[] errorNum => _record.errorNum;

		public int[] error2Num => _record.error2Num;

		public object getRecord()
		{
			return _record;
		}

		public bool getDirty()
		{
			return _isDirty;
		}

		public void resetDirty()
		{
			_isDirty = false;
		}

		public bool verify()
		{
			if (2 != _record.backupVersion)
			{
				Array.Clear(_record.error2Num, 0, _record.error2Num.Length);
				_record.backupVersion = 2;
			}
			return true;
		}

		public void clear()
		{
			_record.Clear();
			_isDirty = true;
		}

		public BackupNetworkInformationRecord.PingResult GetPingReslut(int hour)
		{
			if (hour < 0 || hour >= 24)
			{
				hour = 19;
			}
			return _record.pingResult[hour];
		}

		public void SetPingResult(int hour, BackupNetworkInformationRecord.PingResult result)
		{
			if (hour >= 0 && hour < 24)
			{
				_record.pingResult[hour] = result;
				_isDirty = true;
			}
		}

		public void AddErrorNum(BackupNetworkInformationRecord.ErrorKind kind)
		{
			_record.errorNum[(int)kind]++;
			_isDirty = true;
		}

		public int GetErrorNum(BackupNetworkInformationRecord.ErrorKind kind)
		{
			return _record.errorNum[(int)kind];
		}

		public void AddError2Num(BackupNetworkInformationRecord.Error2Kind kind)
		{
			_record.error2Num[(int)kind]++;
			_isDirty = true;
		}

		public int GetError2Num(BackupNetworkInformationRecord.Error2Kind kind)
		{
			return _record.error2Num[(int)kind];
		}
	}
}
