using System.Collections.Generic;

namespace Manager
{
	public class BarDataList : List<BarData>
	{
		public bool Empty()
		{
			return base.Count <= 0;
		}
	}
}
