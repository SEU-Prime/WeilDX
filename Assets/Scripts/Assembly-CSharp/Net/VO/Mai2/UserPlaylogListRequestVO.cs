using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserPlaylogListRequestVO : VOSerializer
	{
		public ulong userId;

		public UserPlaylog[] userPlaylogList;
	}
}
