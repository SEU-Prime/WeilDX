using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserNewItemListRequestVO : VOSerializer
	{
		public ulong userId;

		public int version;

		public UserDetail[] userData;

		public UserPlaylog[] userPlaylogList;
	}
}
