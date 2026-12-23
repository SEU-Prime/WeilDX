using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserPlaceCircleRegistRequestVO : VOSerializer
	{
		public long userId;

		public long circleId;
	}
}
