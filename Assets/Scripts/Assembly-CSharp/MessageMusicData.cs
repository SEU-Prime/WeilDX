using MAI2System;
using Manager;
using Manager.MaiStudio;
using UnityEngine;

public class MessageMusicData
{
	public Texture2D Jacket { get; private set; }

	public string Name { get; private set; }

	public string UtageKanji { get; private set; }

	public UtagePlayStyle UtagePlayStyle { get; private set; }

	public int MusicId { get; private set; }

	public int MusicDifficultyID { get; private set; }

	public int LevelID { get; private set; }

	public ConstParameter.ScoreKind Kind { get; private set; }

	public bool LongMusic { get; private set; }

	public MessageMusicData(Texture2D jacket, string name, string utageKanji, UtagePlayStyle utagePlayStyle, int musicId, int difficulty, int level, ConstParameter.ScoreKind kind, bool longMusic)
	{
		SetData(jacket, name, utageKanji, utagePlayStyle, musicId, difficulty, level, kind, longMusic);
	}

	public void SetData(Texture2D jacket, string name, string utageKanji, UtagePlayStyle utagePlayStyle, int musicId, int difficulty, int level, ConstParameter.ScoreKind kind, bool longMusic)
	{
		Jacket = jacket;
		Name = name;
		UtageKanji = utageKanji;
		UtagePlayStyle = utagePlayStyle;
		MusicId = musicId;
		MusicDifficultyID = difficulty;
		LevelID = level;
		Kind = kind;
		LongMusic = longMusic;
	}

	public void SetData(MusicDifficultyID difficulty, MusicLevelID levelId)
	{
		MusicDifficultyID = (int)difficulty;
		LevelID = (int)levelId;
	}
}
