using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct GameFestaData
	{
		public int eventId;

		public bool isRallyPeriod;

		public bool isCircleJoinNotAllowed;

		public int jackingFestaSideId;

		public FestaSideData[] festaSideDataList;
	}
}
