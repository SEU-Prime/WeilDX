using System;
using System.Collections.Generic;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class KaleidxScopeGateExLifePhaseData : SerializeBase, ISerialize
	{
		public StringID name;

		public List<KaleidxScopeGateExLifePhaseExData> KaleidxScopeGateExLifePhaseExDatas;

		public string dataName;

		public KaleidxScopeGateExLifePhaseData()
		{
			name = new StringID();
			KaleidxScopeGateExLifePhaseExDatas = new List<KaleidxScopeGateExLifePhaseExData>();
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.KaleidxScopeGateExLifePhaseData(KaleidxScopeGateExLifePhaseData sz)
		{
			Manager.MaiStudio.KaleidxScopeGateExLifePhaseData kaleidxScopeGateExLifePhaseData = new Manager.MaiStudio.KaleidxScopeGateExLifePhaseData();
			kaleidxScopeGateExLifePhaseData.Init(sz);
			return kaleidxScopeGateExLifePhaseData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			foreach (KaleidxScopeGateExLifePhaseExData kaleidxScopeGateExLifePhaseExData in KaleidxScopeGateExLifePhaseExDatas)
			{
				kaleidxScopeGateExLifePhaseExData.AddPath(parentPath);
			}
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
