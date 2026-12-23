using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserCirclePointRankingResponseVO : VOSerializer
	{
		public long circleId;

		public string circleName;

		public string aggrDate;

		public int lastMonthCircleRank;

		public int lastMonthPoint;
	}
}
