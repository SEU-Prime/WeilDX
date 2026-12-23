using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserMissionResponseVO : VOSerializer
	{
		public ulong userId;

		public UserWeeklyData userWeeklyData;

		public UserMissionData[] userMissionDataList;
	}
}
