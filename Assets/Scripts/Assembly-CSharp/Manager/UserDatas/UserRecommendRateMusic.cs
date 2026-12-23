namespace Manager.UserDatas
{
	public class UserRecommendRateMusic
	{
		public int musicId;

		public int level;

		public int averageAchievement;

		public UserRecommendRateMusic()
		{
			Clear();
		}

		public void Clear()
		{
			musicId = 0;
			level = 0;
			averageAchievement = 0;
		}
	}
}
