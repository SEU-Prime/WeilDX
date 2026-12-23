namespace DB
{
	public class KaleidxscopeTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public KaleidxscopeTableRecord()
		{
		}

		public KaleidxscopeTableRecord(int EnumValue, string EnumName, string Name)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
		}
	}
}
