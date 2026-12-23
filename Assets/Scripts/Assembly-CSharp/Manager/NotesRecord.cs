using System.Collections.Generic;
using System.IO;

namespace Manager
{
	public class NotesRecord
	{
		private List<MA2Record> _list = new List<MA2Record>();

		public MA2RecordList _roList;

		public NotesRecord()
		{
			_roList = new MA2RecordList(_list);
		}

		public bool load(string filename)
		{
			FileInfo fileInfo = new FileInfo(filename);
			try
			{
				using StreamReader streamReader = fileInfo.OpenText();
				string text = "";
				while ((text = streamReader.ReadLine()) != null)
				{
					addRecord(text);
				}
			}
			catch
			{
			}
			return _list.Count != 0;
		}

		public bool loadStr(string data)
		{
			if (data == "")
			{
				return false;
			}
			char[] separator = new char[2] { '\r', '\n' };
			string[] array = data.Split(separator);
			foreach (string text in array)
			{
				if (text != "")
				{
					addRecord(text);
				}
			}
			return _list.Count != 0;
		}

		public bool addRecord(string str)
		{
			MA2Record mA2Record = new MA2Record();
			if (!mA2Record.init(str))
			{
				return false;
			}
			return addRecord(mA2Record);
		}

		public bool addRecord(MA2Record rec)
		{
			if (!rec.getType().isValid())
			{
				return false;
			}
			_list.Add(rec);
			return true;
		}

		public MA2RecordList getList()
		{
			return _roList;
		}
	}
}
