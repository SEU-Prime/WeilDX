using DB;

namespace Manager.UserDatas
{
	public class UserRivalScoreData
	{
		public int Rank;

		public ulong UserID;

		public string UserName;

		public int Achievement;

		public int Deluxscore;

		public DeluxcorerankrateID DeluxcoreRankRate;

		public bool isMyScore;

		public bool isDummy;

		public bool isView;

		public static UserRivalScoreData GetDummyUserRivalScoreData()
		{
			return new UserRivalScoreData
			{
				Rank = 0,
				UserID = 0uL,
				UserName = "",
				Achievement = -1,
				Deluxscore = -1,
				DeluxcoreRankRate = DeluxcorerankrateID.Invalid,
				isMyScore = false,
				isDummy = true,
				isView = false
			};
		}

		public static int CompRivalScoreAchievement(UserRivalScoreData a, UserRivalScoreData b)
		{
			if (a.Achievement < b.Achievement)
			{
				return 1;
			}
			if (a.Achievement > b.Achievement)
			{
				return -1;
			}
			return CompIsMyScore(a, b);
		}

		public static int CompRivalScoreDeluxscoreMax(UserRivalScoreData a, UserRivalScoreData b)
		{
			if (a.Deluxscore < b.Deluxscore)
			{
				return 1;
			}
			if (a.Deluxscore > b.Deluxscore)
			{
				return -1;
			}
			return CompIsMyScore(a, b);
		}

		public static int CompIsMyScore(UserRivalScoreData a, UserRivalScoreData b)
		{
			if (a.isMyScore && !b.isMyScore)
			{
				if (!a.isView)
				{
					return 1;
				}
				return -1;
			}
			if (!a.isMyScore && b.isMyScore)
			{
				if (!b.isView)
				{
					return -1;
				}
				return 1;
			}
			return CompDummyScore(a, b);
		}

		public static int CompDummyScore(UserRivalScoreData a, UserRivalScoreData b)
		{
			if (a.isDummy && !b.isDummy)
			{
				if (!a.isView)
				{
					return 1;
				}
				return -1;
			}
			if (!a.isDummy && b.isDummy)
			{
				if (!b.isView)
				{
					return -1;
				}
				return 1;
			}
			return CompUserId(a, b);
		}

		public static int CompUserId(UserRivalScoreData a, UserRivalScoreData b)
		{
			if (a.UserID < b.UserID)
			{
				return -1;
			}
			if (a.UserID > b.UserID)
			{
				return 1;
			}
			return 0;
		}
	}
}
