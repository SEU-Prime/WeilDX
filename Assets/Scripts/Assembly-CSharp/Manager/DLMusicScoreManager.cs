using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using MAI2.Util;
using Manager.MaiStudio;

namespace Manager
{
	public class DLMusicScoreManager : Singleton<DLMusicScoreManager>
	{
		private List<MusicScore> MusicScoreList = new List<MusicScore>();

		public void Initialize()
		{
			MusicScoreList.Clear();
		}

		public void SetMusicScore(MusicScore musicScore)
		{
			MusicScoreList.Add(musicScore);
		}

		public List<MusicScore> GetMusicScoreList()
		{
			return MusicScoreList;
		}

		public bool ExistsMusicScore(string filePath, int playerID, out string musicScore)
		{
			musicScore = "";
			if (File.Exists(filePath))
			{
				return true;
			}
			int num = 0;
			int num2 = 0;
			ScoreType scoreType = ScoreType.Solo;
			num = int.Parse(Regex.Replace(Regex.Match(filePath, "\\d{6}_").Value, "[^0-9]", ""));
			num2 = int.Parse(Regex.Replace(Regex.Match(filePath, "_\\d{1,2}").Value, "[^0-9]", ""));
			string value = Regex.Match(filePath, "_[L, R].ma2").Value;
			scoreType = ScoreType.Solo;
			if (value != "")
			{
				scoreType = ((playerID == 0) ? ScoreType.L : ScoreType.R);
			}
			GetMusicScore(num, num2, scoreType, out musicScore);
			return musicScore != "";
		}

		public bool ExistsMusicScore(MusicData musicData, int difficulty, GameManager.TargetID playerID, out string musicScore)
		{
			musicScore = "";
			string text = musicData.notesData[difficulty].file.path;
			if (musicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore)
			{
				text = ((playerID == GameManager.TargetID.Left) ? text.Replace(".ma2", "_L.ma2") : text.Replace(".ma2", "_R.ma2"));
			}
			if (File.Exists(text))
			{
				return true;
			}
			ScoreType scoreType = ScoreType.Solo;
			scoreType = ScoreType.Solo;
			if (musicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore)
			{
				scoreType = ((playerID == GameManager.TargetID.Left) ? ScoreType.L : ScoreType.R);
			}
			GetMusicScore(musicData.GetID(), difficulty, scoreType, out musicScore);
			return musicScore != "";
		}

		public bool GetMusicScore(int musicID, int musicLevel, ScoreType scoreType, out string Score)
		{
			Score = "";
			for (int i = 0; i < MusicScoreList.Count; i++)
			{
				if (MusicScoreList[i].MusicID == musicID && MusicScoreList[i].Level == musicLevel && MusicScoreList[i].Type == scoreType)
				{
					Score = MusicScoreList[i].ScoreData;
					return true;
				}
			}
			return false;
		}
	}
}
