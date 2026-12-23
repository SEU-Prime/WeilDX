namespace Manager
{
	public class NotesTotal
	{
		public uint[] _totalData = new uint[19];

		public uint _allPerfectScore;

		public uint _breakBonusScore;

		public uint _allPerfectPlusScore;

		public NotesTotal()
		{
			clear();
		}

		public NotesTotal(NotesTotal notesTotal)
		{
			_totalData = notesTotal._totalData;
			_allPerfectScore = notesTotal._allPerfectScore;
			_breakBonusScore = notesTotal._breakBonusScore;
			_allPerfectPlusScore = notesTotal._allPerfectPlusScore;
		}

		public static NotesTotal operator +(NotesTotal a)
		{
			return a;
		}

		public static NotesTotal operator +(NotesTotal a, NotesTotal b)
		{
			for (int i = 0; i < a._totalData.Length; i++)
			{
				a._totalData[i] += b._totalData[i];
			}
			a._allPerfectScore += b._allPerfectScore;
			a._breakBonusScore += b._breakBonusScore;
			a._allPerfectPlusScore += b._allPerfectPlusScore;
			return a;
		}

		public void clear()
		{
			for (int i = 0; i < 19; i++)
			{
				_totalData[i] = 0u;
			}
			_allPerfectScore = 0u;
			_breakBonusScore = 0u;
			_allPerfectPlusScore = 0u;
		}

		public uint GetTapNum()
		{
			return 0 + _totalData[0] + _totalData[2] + _totalData[6] + _totalData[8];
		}

		public uint GetBreakNum()
		{
			return 0 + _totalData[1] + _totalData[11] + _totalData[7] + _totalData[17] + _totalData[12] + _totalData[13] + _totalData[14] + _totalData[16];
		}

		public uint GetHoldNum()
		{
			return 0 + _totalData[3] + _totalData[4] + _totalData[10];
		}

		public uint GetSlideNum()
		{
			return 0 + _totalData[5] + _totalData[15];
		}

		public uint GetTouchNum()
		{
			return 0 + _totalData[9];
		}

		public uint GetSpecialNoteNum()
		{
			return 0 + _totalData[18];
		}

		public uint GetAllNoteNum()
		{
			return 0 + GetTapNum() + GetBreakNum() + GetHoldNum() + GetSlideNum() + GetTouchNum();
		}

		public uint GetAllNoteNumWithSpechialNotes()
		{
			return 0 + GetAllNoteNum() + GetSpecialNoteNum();
		}
	}
}
