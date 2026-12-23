using System.Collections.Generic;

namespace Manager
{
	public class NoteDataList : List<NoteData>
	{
		public bool Empty()
		{
			return base.Count <= 0;
		}
	}
}
