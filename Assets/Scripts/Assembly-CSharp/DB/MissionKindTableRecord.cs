namespace DB
{
	public class MissionKindTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public MissionKindTableRecord()
		{
		}

		public MissionKindTableRecord(int EnumValue, string EnumName, string Name)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
		}
	}
}
