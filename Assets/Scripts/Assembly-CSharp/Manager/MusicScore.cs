using System;
using System.Text;

namespace Manager
{
	public class MusicScore
	{
		public bool IsDownloaded;

		public int MusicID { get; private set; }

		public int Level { get; private set; }

		public ScoreType Type { get; private set; }

		public int EventID { get; private set; }

		public string ScoreData { get; private set; }

		public void Initialize(int musicID, int level, ScoreType type, int eventID, string scoreData)
		{
			MusicID = musicID;
			Level = level;
			Type = type;
			EventID = eventID;
			ScoreData = scoreData;
		}

		public void SetScoreData(string scoreData)
		{
			ScoreData = Encoding.UTF8.GetString(Convert.FromBase64String(scoreData));
			if (ScoreData != "")
			{
				IsDownloaded = true;
			}
		}
	}
}
