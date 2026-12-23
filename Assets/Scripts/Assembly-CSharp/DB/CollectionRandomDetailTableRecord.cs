namespace DB
{
	public class CollectionRandomDetailTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public CollectionRandomDetailTableRecord()
		{
		}

		public CollectionRandomDetailTableRecord(int EnumValue, string EnumName, string Name)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
		}
	}
}
