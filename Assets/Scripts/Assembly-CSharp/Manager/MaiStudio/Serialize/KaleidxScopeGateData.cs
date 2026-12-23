using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class KaleidxScopeGateData : SerializeBase, ISerialize
	{
		public StringID name;

		public StringID eventName;

		public StringID releaseTagName;

		public StringID netOpenName;

		public int positionId;

		public int positionIdEx;

		public int positionIdModeSelect;

		public int designDataId;

		public GateTypeID gateType;

		public int priority;

		public string dataName;

		public KaleidxScopeGateData()
		{
			name = new StringID();
			eventName = new StringID();
			releaseTagName = new StringID();
			netOpenName = new StringID();
			positionId = 0;
			positionIdEx = 0;
			positionIdModeSelect = 0;
			designDataId = 0;
			gateType = (GateTypeID)0;
			priority = 0;
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.KaleidxScopeGateData(KaleidxScopeGateData sz)
		{
			Manager.MaiStudio.KaleidxScopeGateData kaleidxScopeGateData = new Manager.MaiStudio.KaleidxScopeGateData();
			kaleidxScopeGateData.Init(sz);
			return kaleidxScopeGateData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			eventName.AddPath(parentPath);
			releaseTagName.AddPath(parentPath);
			netOpenName.AddPath(parentPath);
		}

		public int GetID()
		{
			return name.id;
		}

		public void SetPriority(int pri)
		{
			priority = pri;
		}

		public bool IsDisable()
		{
			return false;
		}
	}
}
