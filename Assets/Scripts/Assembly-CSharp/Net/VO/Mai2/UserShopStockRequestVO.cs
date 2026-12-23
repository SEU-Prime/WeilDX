using System;
using System.Collections.Generic;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserShopStockRequestVO : VOSerializer
	{
		public ulong userId;

		public List<long> shopItemIdList;
	}
}
