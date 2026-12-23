using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserKaleidxScopeResponseVO : VOSerializer
	{
		public ulong userId;

		public UserKaleidxScope[] userKaleidxScopeList;
	}
}
