using System.Collections.Generic;

namespace Manager
{
	public class BPMChangeDataList : List<BPMChangeData>
	{
		public bool Empty()
		{
			return base.Count <= 0;
		}
	}
}
