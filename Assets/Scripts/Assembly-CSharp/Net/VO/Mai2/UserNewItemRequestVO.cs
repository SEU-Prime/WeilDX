using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserNewItemRequestVO : VOSerializer
	{
		public ulong userId;

		public int version;

		public UserPlaylog[] userPlaylogList;
	}
}
