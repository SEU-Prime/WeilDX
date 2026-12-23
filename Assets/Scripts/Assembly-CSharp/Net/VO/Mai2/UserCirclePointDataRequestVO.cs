using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserCirclePointDataRequestVO : VOSerializer
	{
		public ulong userId;

		public long circleId;
	}
}
