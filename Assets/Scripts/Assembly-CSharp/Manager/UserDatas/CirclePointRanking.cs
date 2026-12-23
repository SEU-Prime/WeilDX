using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class CirclePointRanking
	{
		public long userId;

		public string userName;

		public int rank;

		public int point;

		public CirclePointRanking()
		{
			userId = 0L;
			userName = "";
			rank = 0;
			point = 0;
		}
	}
}
