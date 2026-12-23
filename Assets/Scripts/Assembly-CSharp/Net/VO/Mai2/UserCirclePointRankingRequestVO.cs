using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserCirclePointRankingRequestVO : VOSerializer
	{
		public ulong userId;

		public long circleId;
	}
}
