using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class FixedOption : SerializeBase
	{
		public string _fixedOptionName;

		public string _fixedOptionValue;

		public FixedOption()
		{
			_fixedOptionName = "";
			_fixedOptionValue = "";
		}

		public static explicit operator Manager.MaiStudio.FixedOption(FixedOption sz)
		{
			Manager.MaiStudio.FixedOption fixedOption = new Manager.MaiStudio.FixedOption();
			fixedOption.Init(sz);
			return fixedOption;
		}

		public override void AddPath(string parentPath)
		{
		}
	}
}
