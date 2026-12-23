using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class GameNgMusicIdResponseVO : VOSerializer
	{
		public long length;

		public int[] musicIdList;
	}
}
