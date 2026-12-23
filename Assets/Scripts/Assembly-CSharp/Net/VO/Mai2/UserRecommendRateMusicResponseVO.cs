using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserRecommendRateMusicResponseVO : VOSerializer
	{
		public ulong userId;

		public UserRecommendRateMusic[] userRecommendRateMusicIdList;
	}
}
