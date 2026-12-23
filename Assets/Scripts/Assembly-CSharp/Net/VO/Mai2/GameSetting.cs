using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct GameSetting
	{
		public bool isMaintenance;

		public int requestInterval;

		public string rebootStartTime;

		public string rebootEndTime;

		public int movieUploadLimit;

		public int movieStatus;

		public string movieServerUri;

		public string deliverServerUri;

		public string oldServerUri;

		public string usbDlServerUri;

		public int rebootInterval;

		public bool pingDisable;

		public int packetTimeout;

		public int packetTimeoutLong;

		public int packetRetryCount;

		public int userDataDlErrTimeout;

		public int userDataDlErrRetryCount;

		public int userDataDlErrSamePacketRetryCount;

		public int userDataUpSkipTimeout;

		public int userDataUpSkipRetryCount;

		public bool iconPhotoDisable;

		public bool uploadPhotoDisable;

		public bool nameEntryDisable;

		public int packetRecreateCount;

		public bool collectDelayInfoDisable;
	}
}
