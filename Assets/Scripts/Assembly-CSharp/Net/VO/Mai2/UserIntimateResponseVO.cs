using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserIntimateResponseVO : VOSerializer
	{
		public ulong userId;

		public int length;

		public UserIntimate[] userIntimateList;
	}
}
