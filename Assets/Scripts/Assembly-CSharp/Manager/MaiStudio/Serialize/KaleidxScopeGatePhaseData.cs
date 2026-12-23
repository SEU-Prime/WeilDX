using System;
using System.Collections.Generic;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class KaleidxScopeGatePhaseData : SerializeBase, ISerialize
	{
		public StringID name;

		public List<KaleidxScopeGatePhaseExData> KaleidxScopeGatePhaseExDatas;

		public string dataName;

		public KaleidxScopeGatePhaseData()
		{
			name = new StringID();
			KaleidxScopeGatePhaseExDatas = new List<KaleidxScopeGatePhaseExData>();
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.KaleidxScopeGatePhaseData(KaleidxScopeGatePhaseData sz)
		{
			Manager.MaiStudio.KaleidxScopeGatePhaseData kaleidxScopeGatePhaseData = new Manager.MaiStudio.KaleidxScopeGatePhaseData();
			kaleidxScopeGatePhaseData.Init(sz);
			return kaleidxScopeGatePhaseData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			foreach (KaleidxScopeGatePhaseExData kaleidxScopeGatePhaseExData in KaleidxScopeGatePhaseExDatas)
			{
				kaleidxScopeGatePhaseExData.AddPath(parentPath);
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
