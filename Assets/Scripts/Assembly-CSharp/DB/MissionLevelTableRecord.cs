namespace DB
{
	public class MissionLevelTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public MissionLevelTableRecord()
		{
		}

		public MissionLevelTableRecord(int EnumValue, string EnumName, string Name)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
		}
	}
}
