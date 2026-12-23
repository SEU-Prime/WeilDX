using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserCirclePointDataResponseVO : VOSerializer
	{
		public ulong userId;

		public string aggrDate;

		public UserCirclePointData[] userCirclePointDataList;
	}
}
