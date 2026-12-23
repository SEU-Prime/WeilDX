using System;
using System.Collections.Generic;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class KaleidxScopeGateExLifePhaseExData : SerializeBase
	{
		public int life;

		public List<int> subLife;

		public KaleidxScopeGateExLifePhaseExData()
		{
			life = 0;
			subLife = new List<int>();
		}

		public static explicit operator Manager.MaiStudio.KaleidxScopeGateExLifePhaseExData(KaleidxScopeGateExLifePhaseExData sz)
		{
			Manager.MaiStudio.KaleidxScopeGateExLifePhaseExData kaleidxScopeGateExLifePhaseExData = new Manager.MaiStudio.KaleidxScopeGateExLifePhaseExData();
			kaleidxScopeGateExLifePhaseExData.Init(sz);
			return kaleidxScopeGateExLifePhaseExData;
		}

		public override void AddPath(string parentPath)
		{
		}
	}
}
