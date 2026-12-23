using System.Collections.Generic;

namespace Manager
{
	public class MeterChangeDataList : List<MeterChangeData>
	{
		public bool Empty()
		{
			return base.Count <= 0;
		}
	}
}
