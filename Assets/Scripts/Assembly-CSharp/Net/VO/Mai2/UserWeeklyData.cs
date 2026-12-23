using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct UserWeeklyData
	{
		public string lastLoginWeek;

		public string beforeLoginWeek;

		public bool friendBonusFlag;
	}
}
