namespace DB
{
	public class OptionTapSuccessSeTableRecord
	{
		public int EnumValue;

		public string EnumName;

		public string Name;

		public string NameEx;

		public string Detail;

		public string DetailEx;

		public string SeEnumCritical;

		public string SeEnumPerfect;

		public string SeEnumGreat;

		public string SeEnumGood;

		public bool isDefault;

		public string FilePath;

		public OptionTapSuccessSeTableRecord()
		{
		}

		public OptionTapSuccessSeTableRecord(int EnumValue, string EnumName, string Name, string NameEx, string Detail, string DetailEx, string SeEnumCritical, string SeEnumPerfect, string SeEnumGreat, string SeEnumGood, int isDefault, string FilePath)
		{
			this.EnumValue = EnumValue;
			this.EnumName = EnumName;
			this.Name = Name;
			this.NameEx = NameEx;
			this.Detail = Detail;
			this.DetailEx = DetailEx;
			this.SeEnumCritical = SeEnumCritical;
			this.SeEnumPerfect = SeEnumPerfect;
			this.SeEnumGreat = SeEnumGreat;
			this.SeEnumGood = SeEnumGood;
			this.isDefault = isDefault != 0;
			this.FilePath = FilePath;
		}
	}
}
