using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class UserCirclePointData
	{
		public long circleId;

		public string userName;

		public string aggrDate;

		public int point;

		public string recordDate;

		public bool rewardGet;

		public UserCirclePointData()
		{
			circleId = 0L;
			userName = "";
			aggrDate = "";
			point = 0;
			recordDate = "";
			rewardGet = false;
		}
	}
}
