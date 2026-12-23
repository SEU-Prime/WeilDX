namespace DB
{
	public class CircleTextTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public CircleTextTableRecord()
		{
		}

		public CircleTextTableRecord(int EnumValue, string EnumName, string Name)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
		}
	}
}
