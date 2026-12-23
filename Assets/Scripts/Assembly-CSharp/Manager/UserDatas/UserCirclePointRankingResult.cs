using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class UserCirclePointRankingResult
	{
		public long circleId;

		public string circleName;

		public string aggrDate;

		public int lastMonthCircleRank;

		public int lastMonthPoint;

		public UserCirclePointRankingResult()
		{
			Initialize();
		}

		public void Initialize()
		{
			circleId = 0L;
			circleName = "";
			aggrDate = "";
			lastMonthCircleRank = 0;
			lastMonthPoint = 0;
		}
	}
}
