using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class FestaSideData
	{
		public int festaSideId;

		public int rankInPlace;

		public int advantagePercent;

		public FestaSideData()
		{
			festaSideId = 0;
			rankInPlace = 0;
			advantagePercent = 0;
		}
	}
}
