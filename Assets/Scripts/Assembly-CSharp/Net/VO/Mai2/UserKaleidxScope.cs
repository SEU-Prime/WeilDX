using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct UserKaleidxScope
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
	}
}
