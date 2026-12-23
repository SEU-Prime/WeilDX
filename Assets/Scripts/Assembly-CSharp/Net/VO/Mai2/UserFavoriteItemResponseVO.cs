using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserFavoriteItemResponseVO : VOSerializer
	{
		public ulong userId;

		public int kind;

		public ulong nextIndex;

		public UserFavoriteItem[] userFavoriteItemList;
	}
}
