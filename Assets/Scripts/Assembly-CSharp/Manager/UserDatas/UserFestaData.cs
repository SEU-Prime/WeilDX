using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class UserFestaData
	{
		public int eventId;

		public long circleId;

		public int festaSideId;

		public int circleTotalFestaPoint;

		public int currentTotalFestaPoint;

		public int circleRankInFestaSide;

		public string circleRecordDate;

		public bool isDailyBonus;

		public bool participationRewardGet;

		public int receivedRewardBorder;

		public UserFestaData()
		{
			Initialize();
		}

		public void Initialize()
		{
			eventId = 0;
			circleId = -1L;
			festaSideId = -1;
			circleTotalFestaPoint = 0;
			currentTotalFestaPoint = 0;
			circleRankInFestaSide = 0;
			circleRecordDate = "";
			isDailyBonus = false;
			participationRewardGet = false;
			receivedRewardBorder = 0;
		}
	}
}
