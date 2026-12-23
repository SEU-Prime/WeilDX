using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserShopStockResponseVO : VOSerializer
	{
		public ulong userId;

		public UserShopStock[] userShopStockList;
	}
}
