using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class PlaceCircleResponseVO : VOSerializer
	{
		public int returnCode;

		public long circleId;

		public string aggrDate;
	}
}
