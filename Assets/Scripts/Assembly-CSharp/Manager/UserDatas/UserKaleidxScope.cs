using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class UserKaleidxScope
	{
		public int gateId;

		public bool isGateFound;

		public bool isKeyFound;

		public bool isClear;

		public int totalRestLife;

		public int totalAchievement;

		public int totalDeluxscore;

		public int bestAchievement;

		public int bestDeluxscore;

		public string bestAchievementDate;

		public string bestDeluxscoreDate;

		public int playCount;

		public string clearDate;

		public string lastPlayDate;

		public bool isInfoWatched;

		public UserKaleidxScope()
		{
			gateId = 0;
			isGateFound = false;
			isKeyFound = false;
			isClear = false;
			totalRestLife = 0;
			totalAchievement = 0;
			totalDeluxscore = 0;
			bestAchievement = 0;
			bestDeluxscore = 0;
			bestAchievementDate = "";
			bestDeluxscoreDate = "";
			playCount = 0;
			clearDate = "";
			lastPlayDate = "";
			isInfoWatched = false;
		}
	}
}
