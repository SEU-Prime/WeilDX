namespace DB
{
	public class PartnerRoomTextTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public PartnerRoomTextTableRecord()
		{
		}

		public PartnerRoomTextTableRecord(int EnumValue, string EnumName, string Name)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
		}
	}
}
