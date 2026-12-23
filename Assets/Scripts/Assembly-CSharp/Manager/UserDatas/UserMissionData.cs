namespace Manager.UserDatas
{
	public class UserMissionData
	{
		public bool IsActive { get; set; }

		public int Type { get; set; }

		public int Difficulty { get; set; }

		public int TargetGenreId { get; set; }

		public int TargetGenreTableId { get; set; }

		public int ConditionGenreId { get; set; }

		public int ConditionGenreTableId { get; set; }

		public bool ClearFlag { get; set; }

		public UserMissionData()
		{
			Clear();
		}

		public void Clear()
		{
			Type = 0;
			Difficulty = 0;
			TargetGenreId = 0;
			TargetGenreTableId = 0;
			ConditionGenreId = 0;
			ConditionGenreTableId = 0;
			ClearFlag = false;
			IsActive = false;
		}
	}
}
