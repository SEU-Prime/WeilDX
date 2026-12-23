namespace Manager.UserDatas
{
	public class UserWeeklyData
	{
		public string LastLoginWeek { get; set; }

		public string BeforeLoginWeek { get; set; }

		public bool FriendBonusFlag { get; set; }

		public UserWeeklyData()
		{
			Clear();
		}

		public void Clear()
		{
			LastLoginWeek = "1900/01/01";
			BeforeLoginWeek = "1900/01/01";
			FriendBonusFlag = false;
		}
	}
}
