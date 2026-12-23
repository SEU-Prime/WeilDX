namespace DB
{
	public class CircleClassTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public int RequiredPoint;

		public float Percentage;

		public int RequiredRank;

		public string RewardType;

		public int RewardID;

		public CircleClassTableRecord()
		{
		}

		public CircleClassTableRecord(int EnumValue, string EnumName, int RequiredPoint, float Percentage, int RequiredRank, string RewardType, int RewardID)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.RequiredPoint = RequiredPoint;
			this.Percentage = Percentage;
			this.RequiredRank = RequiredRank;
			this.RewardType = RewardType;
			this.RewardID = RewardID;
		}
	}
}
