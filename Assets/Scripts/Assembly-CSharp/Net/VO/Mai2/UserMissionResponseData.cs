using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct UserMissionResponseData
	{
		public UserWeeklyData userWeeklyData;

		public UserMissionData[] userMissionDataList;
	}
}
