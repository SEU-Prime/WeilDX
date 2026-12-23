using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class KaleidxScopeGatePhaseExData : SerializeBase
	{
		public int life;

		public StringID difficulty;

		public KaleidxScopeGatePhaseExData()
		{
			life = 0;
			difficulty = new StringID();
		}

		public static explicit operator Manager.MaiStudio.KaleidxScopeGatePhaseExData(KaleidxScopeGatePhaseExData sz)
		{
			Manager.MaiStudio.KaleidxScopeGatePhaseExData kaleidxScopeGatePhaseExData = new Manager.MaiStudio.KaleidxScopeGatePhaseExData();
			kaleidxScopeGatePhaseExData.Init(sz);
			return kaleidxScopeGatePhaseExData;
		}

		public override void AddPath(string parentPath)
		{
			difficulty.AddPath(parentPath);
		}
	}
}
