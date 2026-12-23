namespace DB
{
	public class ShopTextTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public ShopTextTableRecord()
		{
		}

		public ShopTextTableRecord(int EnumValue, string EnumName, string Name)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
		}
	}
}
