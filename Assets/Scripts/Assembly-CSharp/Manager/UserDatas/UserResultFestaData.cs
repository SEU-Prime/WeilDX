using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class UserResultFestaData
	{
		public int eventId;

		public long circleId;

		public string circleName;

		public int festaSideId;

		public int circleRankInFestaSide;

		public int receivedRewardBorder;

		public int circleTotalFestaPoint;

		public bool resultRewardGet;

		public UserResultFestaData()
		{
			Initialize();
		}

		public void Initialize()
		{
			eventId = 0;
			circleId = -1L;
			circleName = "";
			festaSideId = -1;
			circleRankInFestaSide = 0;
			receivedRewardBorder = 0;
			circleTotalFestaPoint = 0;
			resultRewardGet = false;
		}
	}
}
