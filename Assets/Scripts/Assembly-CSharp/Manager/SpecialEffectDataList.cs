using System.Collections.Generic;

namespace Manager
{
	public class SpecialEffectDataList : List<SpecialEffectData>
	{
		public bool Empty()
		{
			return base.Count <= 0;
		}
	}
}
