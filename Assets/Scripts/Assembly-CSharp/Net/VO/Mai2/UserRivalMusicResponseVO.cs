using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserRivalMusicResponseVO : VOSerializer
	{
		public ulong userId;

		public ulong rivalId;

		public int nextIndex;

		public UserRivalMusic[] userRivalMusicList;
	}
}
