using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Manager
{
	public class MA2RecordList : ReadOnlyCollection<MA2Record>
	{
		public MA2RecordList(List<MA2Record> list)
			: base((IList<MA2Record>)list)
		{
		}
	}
}
