using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct UserCirclePointDataResult
	{
		public ulong userId;

		public string aggrDate;

		public UserCirclePointData[] userCirclePointDataList;
	}
}
