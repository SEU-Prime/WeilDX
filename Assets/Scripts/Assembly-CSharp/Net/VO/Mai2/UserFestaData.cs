using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct UserFestaData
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
	}
}
