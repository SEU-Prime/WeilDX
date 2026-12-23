using System.Collections.Generic;
using System.Collections.ObjectModel;
using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class KaleidxScopeGatePhaseData : AccessorBase
	{
		public StringID name { get; private set; }

		public ReadOnlyCollection<KaleidxScopeGatePhaseExData> KaleidxScopeGatePhaseExDatas { get; private set; }

		public string dataName { get; private set; }

		public KaleidxScopeGatePhaseData()
		{
			name = new StringID();
			KaleidxScopeGatePhaseExDatas = new ReadOnlyCollection<KaleidxScopeGatePhaseExData>(new List<KaleidxScopeGatePhaseExData>());
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.KaleidxScopeGatePhaseData sz)
		{
			name = (StringID)sz.name;
			List<KaleidxScopeGatePhaseExData> list = new List<KaleidxScopeGatePhaseExData>();
			foreach (Manager.MaiStudio.Serialize.KaleidxScopeGatePhaseExData kaleidxScopeGatePhaseExData in sz.KaleidxScopeGatePhaseExDatas)
			{
				list.Add((KaleidxScopeGatePhaseExData)kaleidxScopeGatePhaseExData);
			}
			KaleidxScopeGatePhaseExDatas = new ReadOnlyCollection<KaleidxScopeGatePhaseExData>(list);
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
