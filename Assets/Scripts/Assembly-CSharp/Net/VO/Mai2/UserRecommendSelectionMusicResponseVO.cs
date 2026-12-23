using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserRecommendSelectionMusicResponseVO : VOSerializer
	{
		public ulong userId;

		public int[] userRecommendSelectionMusicIdList;
	}
}
