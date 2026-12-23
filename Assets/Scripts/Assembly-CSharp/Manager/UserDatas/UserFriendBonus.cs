namespace Manager.UserDatas
{
	public class UserFriendBonus
	{
		public int ReturnCode { get; set; }

		public ulong GetMiles { get; set; }

		public UserFriendBonus()
		{
			Clear();
		}

		public void Clear()
		{
			ReturnCode = 0;
			GetMiles = 0uL;
		}
	}
}
