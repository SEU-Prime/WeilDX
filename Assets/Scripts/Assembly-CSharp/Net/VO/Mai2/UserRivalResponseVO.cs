using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserRivalResponseVO : VOSerializer
	{
		public ulong userId;

		public UserRivalData userRivalData;
	}
}
