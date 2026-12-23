using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserFriendSeasonRankingResponseVO : VOSerializer
	{
		public ulong userId;

		public long nextIndex;

		public UserFriendSeasonRanking[] userFriendSeasonRankingList;
	}
}
