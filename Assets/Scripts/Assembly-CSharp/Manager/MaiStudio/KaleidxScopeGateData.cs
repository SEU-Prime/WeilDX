using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class KaleidxScopeGateData : AccessorBase
	{
		public StringID name { get; private set; }

		public StringID eventName { get; private set; }

		public StringID releaseTagName { get; private set; }

		public StringID netOpenName { get; private set; }

		public int positionId { get; private set; }

		public int positionIdEx { get; private set; }

		public int positionIdModeSelect { get; private set; }

		public int designDataId { get; private set; }

		public GateTypeID gateType { get; private set; }

		public int priority { get; private set; }

		public string dataName { get; private set; }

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

		public void Init(Manager.MaiStudio.Serialize.KaleidxScopeGateData sz)
		{
			name = (StringID)sz.name;
			eventName = (StringID)sz.eventName;
			releaseTagName = (StringID)sz.releaseTagName;
			netOpenName = (StringID)sz.netOpenName;
			positionId = sz.positionId;
			positionIdEx = sz.positionIdEx;
			positionIdModeSelect = sz.positionIdModeSelect;
			designDataId = sz.designDataId;
			gateType = sz.gateType;
			priority = sz.priority;
			dataName = sz.dataName;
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
