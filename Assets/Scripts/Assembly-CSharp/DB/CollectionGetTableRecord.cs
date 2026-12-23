namespace DB
{
	public class CollectionGetTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public CollectionGetTableRecord()
		{
		}

		public CollectionGetTableRecord(int EnumValue, string EnumName, string Name)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
		}
	}
}
