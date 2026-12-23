using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct UserFriendSeasonRanking
	{
		public int seasonId;

		public int point;

		public int rank;

		public bool rewardGet;

		public string userName;

		public string recordDate;
	}
}
