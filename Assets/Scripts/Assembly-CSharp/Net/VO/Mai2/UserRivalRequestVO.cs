using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserRivalRequestVO : VOSerializer
	{
		public ulong userId;

		public ulong rivalId;
	}
}
