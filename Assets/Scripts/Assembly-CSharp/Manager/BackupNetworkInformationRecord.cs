using System;
using System.Runtime.InteropServices;

namespace Manager
{
	[StructLayout(LayoutKind.Sequential)]
	public class BackupNetworkInformationRecord
	{
		[Serializable]
		public struct PingResult
		{
			public short date;

			public short ping;

			public short loss;

			public short max;

			public void Clear()
			{
				date = 0;
				ping = 0;
				loss = 0;
				max = 0;
			}
		}

		public enum ErrorKind
		{
			PacketStatus_ErrorConnection,
			PacketStatus_ErrorInternal,
			PacketStatus_ErrorTimeout,
			Packet_Retry,
			PacketUserLogin,
			PacketUpsertUserAll,
			PacketGetUserRival,
			E07,
			E08,
			E09,
			UserDataDownloadError,
			UserDataUploadSkip,
			ErrorToGuest,
			InTestMode,
			E14,
			E15,
			E_END
		}

		public enum Error2Kind
		{
			E00,
			E01,
			E02,
			E03,
			E04,
			E05,
			E06,
			E07,
			E08,
			E09,
			E10,
			E11,
			E12,
			E13,
			E14,
			E15,
			E_END
		}

		public int backupVersion;

		public const int PingResultSize = 24;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
		public PingResult[] pingResult = new PingResult[24];

		public const int ErrorNumSize = 16;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public int[] errorNum = new int[16];

		public const int Error2NumSize = 16;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16)]
		public int[] error2Num = new int[16];

		private const int ReservedSize = 48;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 48)]
		public uint[] reserved = new uint[48];

		public BackupNetworkInformationRecord()
		{
			Clear();
		}

		public void Clear()
		{
			backupVersion = 2;
			for (int i = 0; i < pingResult.Length; i++)
			{
				pingResult[i].Clear();
			}
			for (int j = 0; j < errorNum.Length; j++)
			{
				errorNum[j] = 0;
			}
			for (int k = 0; k < error2Num.Length; k++)
			{
				error2Num[k] = 0;
			}
			for (int l = 0; l < reserved.Length; l++)
			{
				reserved[l] = 0u;
			}
		}
	}
}
