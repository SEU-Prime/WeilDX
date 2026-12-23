using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class UserFestaUpdateData
	{
		public int eventId;

		public int festaPoint;

		public int clearPoint;

		public int clearLongMusicCount;

		public int rallyPoint;

		public int bonusPoint2p;

		public int ticketBonusPoint;

		public int dailyBonusPoint;

		public bool participationRewardGet;

		public int receivedRewardBorder;

		public UserFestaUpdateData()
		{
			Initalize();
		}

		public void Initalize()
		{
			eventId = 0;
			festaPoint = 0;
			clearPoint = 0;
			clearLongMusicCount = 0;
			rallyPoint = 0;
			bonusPoint2p = 0;
			ticketBonusPoint = 0;
			dailyBonusPoint = 0;
			participationRewardGet = false;
			receivedRewardBorder = 0;
		}
	}
}
