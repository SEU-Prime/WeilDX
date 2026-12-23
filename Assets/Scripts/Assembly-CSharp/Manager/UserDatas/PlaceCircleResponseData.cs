using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class PlaceCircleResponseData
	{
		public int returnCode;

		public long circleId;

		public string aggrDate;

		public PlaceCircleResponseData()
		{
			returnCode = 0;
			circleId = -1L;
			aggrDate = string.Empty;
		}
	}
}
