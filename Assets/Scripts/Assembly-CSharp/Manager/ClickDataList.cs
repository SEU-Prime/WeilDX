using System.Collections.Generic;

namespace Manager
{
	public class ClickDataList : List<ClickData>
	{
		public bool Empty()
		{
			return base.Count <= 0;
		}
	}
}
