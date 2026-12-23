namespace Manager.UserDatas
{
	public class UserFriendSeasonRanking
	{
		public int seasonId { get; set; }

		public int point { get; set; }

		public int rank { get; set; }

		public bool rewardGet { get; set; }

		public string userName { get; set; }

		public string recordDate { get; set; }

		public UserFriendSeasonRanking()
		{
			Clear();
		}

		public UserFriendSeasonRanking(int id, int point, int rank, bool isGet, string name, string date)
		{
			seasonId = id;
			this.point = point;
			this.rank = rank;
			rewardGet = isGet;
			userName = name;
			recordDate = date;
		}

		public void Clear()
		{
			seasonId = 0;
			point = 0;
			rank = 0;
			rewardGet = false;
			userName = "";
			recordDate = "";
		}
	}
}
