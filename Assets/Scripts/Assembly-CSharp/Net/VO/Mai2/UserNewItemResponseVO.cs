using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserNewItemResponseVO : VOSerializer
	{
		public ulong userId;

		public int itemKind;

		public int itemId;
	}
}
