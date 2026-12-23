using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class KaleidxScopeKeyConditionData : AccessorBase
	{
		public StringID name { get; private set; }

		public StringsCollection musicIds { get; private set; }

		public string dataName { get; private set; }

		public KaleidxScopeKeyConditionData()
		{
			name = new StringID();
			musicIds = new StringsCollection();
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.KaleidxScopeKeyConditionData sz)
		{
			name = (StringID)sz.name;
			musicIds = (StringsCollection)sz.musicIds;
			dataName = sz.dataName;
		}

		public int GetID()
		{
			return name.id;
		}

		public void SetPriority(int pri)
		{
		}

		public bool IsDisable()
		{
			return false;
		}
	}
}
