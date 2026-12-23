using System.Collections.Generic;
using System.Collections.ObjectModel;
using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class KaleidxScopeGateExLifePhaseData : AccessorBase
	{
		public StringID name { get; private set; }

		public ReadOnlyCollection<KaleidxScopeGateExLifePhaseExData> KaleidxScopeGateExLifePhaseExDatas { get; private set; }

		public string dataName { get; private set; }

		public KaleidxScopeGateExLifePhaseData()
		{
			name = new StringID();
			KaleidxScopeGateExLifePhaseExDatas = new ReadOnlyCollection<KaleidxScopeGateExLifePhaseExData>(new List<KaleidxScopeGateExLifePhaseExData>());
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.KaleidxScopeGateExLifePhaseData sz)
		{
			name = (StringID)sz.name;
			List<KaleidxScopeGateExLifePhaseExData> list = new List<KaleidxScopeGateExLifePhaseExData>();
			foreach (Manager.MaiStudio.Serialize.KaleidxScopeGateExLifePhaseExData kaleidxScopeGateExLifePhaseExData in sz.KaleidxScopeGateExLifePhaseExDatas)
			{
				list.Add((KaleidxScopeGateExLifePhaseExData)kaleidxScopeGateExLifePhaseExData);
			}
			KaleidxScopeGateExLifePhaseExDatas = new ReadOnlyCollection<KaleidxScopeGateExLifePhaseExData>(list);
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
