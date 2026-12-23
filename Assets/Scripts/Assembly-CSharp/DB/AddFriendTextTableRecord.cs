namespace DB
{
	public class AddFriendTextTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public AddFriendTextTableRecord()
		{
		}

		public AddFriendTextTableRecord(int EnumValue, string EnumName, string Name)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
		}
	}
}
