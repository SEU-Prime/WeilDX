using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class KaleidxScopeGatePhaseExData : AccessorBase
	{
		public int life { get; private set; }

		public StringID difficulty { get; private set; }

		public KaleidxScopeGatePhaseExData()
		{
			life = 0;
			difficulty = new StringID();
		}

		public void Init(Manager.MaiStudio.Serialize.KaleidxScopeGatePhaseExData sz)
		{
			life = sz.life;
			difficulty = (StringID)sz.difficulty;
		}
	}
}
