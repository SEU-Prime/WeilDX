namespace DB
{
	public class MissionTextTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public MissionKindID Kind;

		public MissionLevelID Level;

		public string Detail;

		public MissionTextTableRecord()
		{
		}

		public MissionTextTableRecord(int EnumValue, string EnumName, string Name, int Kind, int Level, string Detail)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
			this.Kind = (MissionKindID)Kind;
			this.Level = (MissionLevelID)Level;
			this.Detail = Detail;
		}
	}
}
