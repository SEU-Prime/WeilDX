using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct UserCircleDataResult
	{
		public long circleId;

		public string circleName;

		public bool isPlace;

		public int circleClass;

		public string lastLoginDate;

		public CirclePointRanking[] circlePointRankingList;
	}
}
