using System;

namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.BackupRecord. Constructed from the
	/// record object and device; the managed stub stores them without persisting.
	/// </summary>
	public class BackupRecord
	{
		public object Data { get; private set; }

		public BackupDevice Device { get; private set; }

		public BackupRecord(object data, BackupDevice device)
		{
			Data = data;
			Device = device;
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.Backup static facade. Reports the backup
	/// service as idle and accepts SetupRecords/SaveRecord as no-ops.
	/// </summary>
	public static class Backup
	{
		public static bool IsAsync
		{
			set { }
		}

		public static bool IsBusy
		{
			get { return false; }
		}

		public static bool IsSetupSucceeded
		{
			get { return false; }
		}

		public static int RecordCount
		{
			get { return 0; }
		}

		public static int MaxRecordCount
		{
			get { return 5; }
		}

		public static void SetupRecords(BackupRecord[] records)
		{
		}

		public static BackupRecordStatus GetRecordStatus(int index)
		{
			return BackupRecordStatus.Valid;
		}

		public static void SaveRecord(int index)
		{
		}

		public static void SaveAllRecords()
		{
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.OptionImageInfo.
	/// </summary>
	public class OptionImageInfo
	{
		public string Name
		{
			get { return string.Empty; }
		}

		public DateTime CreationTime
		{
			get { return DateTime.MinValue; }
		}
	}

	/// <summary>
	/// Managed replacement for AMDaemon.NET.AppImage static facade. Reports no
	/// option images; CurrentVersion matches the recovered game version 1.70.0.
	/// </summary>
	public static class AppImage
	{
		public static Version CurrentVersion
		{
			get { return new Version(1u, 70u, 0u); }
		}

		public static DateTime CreationTime
		{
			get { return DateTime.MinValue; }
		}

		public static int OptionCount
		{
			get { return 0; }
		}

		public static LazyCollection<OptionImageInfo> OptionInfos
		{
			get { return LazyCollection<OptionImageInfo>.Empty; }
		}

		public static string OptionMountRootPath
		{
			get { return string.Empty; }
		}

		public static bool ExistsOption(string name)
		{
			return false;
		}
	}
}
