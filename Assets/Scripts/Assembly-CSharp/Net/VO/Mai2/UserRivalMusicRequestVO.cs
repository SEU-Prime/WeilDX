using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserRivalMusicRequestVO : VOSerializer
	{
		public ulong userId;

		public ulong rivalId;

		public int nextIndex;

		public UserRivalMusicLevel[] userRivalMusicLevelList = new UserRivalMusicLevel[6]
		{
			new UserRivalMusicLevel
			{
				level = 0
			},
			new UserRivalMusicLevel
			{
				level = 1
			},
			new UserRivalMusicLevel
			{
				level = 2
			},
			new UserRivalMusicLevel
			{
				level = 3
			},
			new UserRivalMusicLevel
			{
				level = 4
			},
			new UserRivalMusicLevel
			{
				level = 10
			}
		};
	}
}
