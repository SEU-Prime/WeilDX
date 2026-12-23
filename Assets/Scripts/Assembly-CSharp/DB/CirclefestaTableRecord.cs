namespace DB
{
	public class CirclefestaTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public CirclefestaTableRecord()
		{
		}

		public CirclefestaTableRecord(int EnumValue, string EnumName, string Name)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
		}
	}
}
