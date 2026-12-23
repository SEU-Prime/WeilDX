using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class GameMusicScoreRequestVO : VOSerializer
	{
		public int musicId;

		public int level;

		public int type;
	}
}
