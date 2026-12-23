using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserFavoriteItemRequestVO : VOSerializer
	{
		public ulong userId;

		public int kind;

		public ulong nextIndex;

		public int maxCount = 100;

		public bool isAllFavoriteItem;
	}
}
