using System.Collections.Generic;
using System.Collections.ObjectModel;
using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class KaleidxScopeGateExLifePhaseExData : AccessorBase
	{
		public int life { get; private set; }

		public ReadOnlyCollection<int> subLife { get; private set; }

		public KaleidxScopeGateExLifePhaseExData()
		{
			life = 0;
			subLife = new ReadOnlyCollection<int>(new List<int>());
		}

		public void Init(Manager.MaiStudio.Serialize.KaleidxScopeGateExLifePhaseExData sz)
		{
			life = sz.life;
			List<int> list = new List<int>();
			foreach (int item in sz.subLife)
			{
				list.Add(item);
			}
			subLife = new ReadOnlyCollection<int>(list);
		}
	}
}
