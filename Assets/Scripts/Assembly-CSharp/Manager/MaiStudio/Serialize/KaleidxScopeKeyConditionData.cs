using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class KaleidxScopeKeyConditionData : SerializeBase, ISerialize
	{
		public StringID name;

		public StringsCollection musicIds;

		public string dataName;

		public KaleidxScopeKeyConditionData()
		{
			name = new StringID();
			musicIds = new StringsCollection();
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.KaleidxScopeKeyConditionData(KaleidxScopeKeyConditionData sz)
		{
			Manager.MaiStudio.KaleidxScopeKeyConditionData kaleidxScopeKeyConditionData = new Manager.MaiStudio.KaleidxScopeKeyConditionData();
			kaleidxScopeKeyConditionData.Init(sz);
			return kaleidxScopeKeyConditionData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			musicIds.AddPath(parentPath);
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
