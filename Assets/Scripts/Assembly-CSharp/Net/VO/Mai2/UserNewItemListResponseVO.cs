using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserNewItemListResponseVO : VOSerializer
	{
		public ulong userId;

		public UserItem[] userItemList;
	}
}
