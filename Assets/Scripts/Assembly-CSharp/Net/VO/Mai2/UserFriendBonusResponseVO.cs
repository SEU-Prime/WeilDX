using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserFriendBonusResponseVO : VOSerializer
	{
		public ulong userId;

		public int returnCode;

		public ulong getMiles;
	}
}
