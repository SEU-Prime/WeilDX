using System;

namespace Manager.UserDatas
{
	[Serializable]
	public class UserCircleData
	{
		public string lastLoginDate;

		public UserCircleData()
		{
			Initialize();
		}

		public void Initialize()
		{
			lastLoginDate = "";
		}
	}
}
