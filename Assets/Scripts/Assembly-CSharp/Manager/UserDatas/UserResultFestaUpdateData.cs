using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class UserResultFestaUpdateData
	{
		public int eventId;

		public int receivedRewardBorder;

		public bool resultRewardGet;

		public UserResultFestaUpdateData()
		{
			Initalize();
		}

		public void Initalize()
		{
			eventId = 0;
			receivedRewardBorder = 0;
			resultRewardGet = false;
		}
	}
}
