using System.Collections.Generic;

namespace Manager.UserDatas
{
	public class UserRivalScoreDataList : List<UserRivalScoreData>
	{
		public void InitRivalScoreRank()
		{
			for (int i = 0; i < base.Count; i++)
			{
				base[i].Rank = 0;
			}
		}

		public void SetRivalScoreRankAchivement()
		{
			for (int i = 0; i < base.Count; i++)
			{
				for (int j = i; j < base.Count; j++)
				{
					if (i != j)
					{
						if (base[i].Achievement > base[j].Achievement)
						{
							base[j].Rank++;
						}
						else if (base[i].Achievement < base[j].Achievement)
						{
							base[i].Rank++;
						}
					}
				}
			}
		}

		public void SetRivalScoreRankDeluxScore()
		{
			for (int i = 0; i < base.Count; i++)
			{
				for (int j = i; j < base.Count; j++)
				{
					if (i != j)
					{
						if (base[i].Deluxscore > base[j].Deluxscore)
						{
							base[j].Rank++;
						}
						else if (base[i].Deluxscore < base[j].Deluxscore)
						{
							base[i].Rank++;
						}
					}
				}
			}
		}

		public OrderType CalcResultOrder(UserRivalScoreData userRivalScore)
		{
			for (int i = 0; i < base.Count; i++)
			{
				if (base[i].UserID == userRivalScore.UserID)
				{
					if (base[i].Rank > userRivalScore.Rank)
					{
						return OrderType.Up;
					}
					if (base[i].Rank < userRivalScore.Rank)
					{
						return OrderType.Down;
					}
					return OrderType.None;
				}
			}
			return OrderType.None;
		}
	}
}
