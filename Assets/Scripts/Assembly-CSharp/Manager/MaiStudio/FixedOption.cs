using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class FixedOption : AccessorBase
	{
		public string _fixedOptionName { get; private set; }

		public string _fixedOptionValue { get; private set; }

		public FixedOption()
		{
			_fixedOptionName = "";
			_fixedOptionValue = "";
		}

		public void Init(Manager.MaiStudio.Serialize.FixedOption sz)
		{
			_fixedOptionName = sz._fixedOptionName;
			_fixedOptionValue = sz._fixedOptionValue;
		}
	}
}
