using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct UserResultFestaData
	{
		public int eventId;

		public long circleId;

		public string circleName;

		public int festaSideId;

		public int circleRankInFestaSide;

		public int receivedRewardBorder;

		public int circleTotalFestaPoint;

		public bool resultRewardGet;
	}
}
