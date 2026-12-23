using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct UserCirclePointRankingResult
	{
		public long circleId;

		public string circleName;

		public string aggrDate;

		public int lastMonthCircleRank;

		public int lastMonthPoint;
	}
}
