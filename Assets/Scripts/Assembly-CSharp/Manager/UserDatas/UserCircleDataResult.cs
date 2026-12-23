using System;
using System.Collections.Generic;

namespace Manager.UserDatas
{
	[Serializable]
	public class UserCircleDataResult
	{
		public long circleId;

		public string circleName;

		public bool isPlace;

		public int circleClass;

		public string lastLoginDate;

		public List<CirclePointRanking> circlePointRankingList;

		public UserCircleDataResult()
		{
			Initialize();
		}

		public void Initialize()
		{
			circleId = 0L;
			circleName = "";
			isPlace = false;
			circleClass = 0;
			lastLoginDate = "";
			circlePointRankingList = new List<CirclePointRanking>();
		}
	}
}
