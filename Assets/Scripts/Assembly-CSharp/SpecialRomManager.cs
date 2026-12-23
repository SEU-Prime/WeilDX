using System.Collections.Generic;
using DB;
using MAI2.Util;
using Manager;
using UnityEngine;

public class SpecialRomManager : Singleton<SpecialRomManager>
{
	public enum SpecialRomRegion
	{
		JAPAN,
		WORLD,
		MAX
	}

	public enum MovieType
	{
		Left,
		Right,
		Max
	}

	public bool isTournamentRom;

	private bool isSpecialStage = true;

	private bool isSpecialStageMovie = true;

	private bool isContinueOnSpecial = true;

	private int specialStageOpenForMaxTrackNum = 3;

	private SpecialRomRegion _specialRomRegion;

	private int[] tmpNormalScoreIdList = new int[47]
	{
		49603, 1166103, 1174103, 1174603, 64303, 1137403, 45603, 1122303, 1167303, 1161903,
		1155403, 74603, 1161203, 1136403, 1139203, 57103, 83403, 79903, 1166203, 1116503,
		1168503, 77303, 1137903, 1153703, 1102603, 83303, 1110603, 1153003, 38403, 1123503,
		1139103, 1139403, 1138803, 77903, 1147003, 1174503, 1110203, 1131103, 1166303, 81204,
		22704, 79904, 80304, 83304, 36504, 82504, 83404
	};

	private int SpecialScoreId = 1175303;

	private int WorldSpecialScoreId = 1175203;

	private int SpecialDisplayScoreId = 1175303;

	private int SpecialHideScoreId = 1175303;

	private string specialTitle = "KOP6th 決勝楽曲";

	private string specialArtist = "??????????";

	private int specialBpm = 125;

	private string specialNotesDesigner = "??????";

	private const string soundFileName = "KOP6th_JPN_MA";

	private List<string> movieFileName = new List<string>();

	private const string jacketFileName = "Jacket_S/UI_Jacket_kop_rom_S.png";

	private string specialTitleWorld = "KOP6th International ver.決勝楽曲";

	private string specialArtistWorld = "??????????";

	private int specialBpmWorld = 250;

	private const string soundFileNameWorld = "KOP6th_ENG_MA";

	private List<string> movieFileNameWorld = new List<string>();

	private const string jacketFileNameWorld = "Jacket_S/UI_Jacket_kop_rom_S.png";

	private List<int> normalScoreIdList = new List<int>();

	private List<int> normalMusicIdList = new List<int>();

	public bool HideScore { get; private set; }

	public bool UseSpecialNotesDesigner { get; private set; } = true;


	public bool UseKaleidxScopeTransition { get; private set; } = true;


	public int GateId { get; private set; } = 4;


	public SpecialRomRegion GetSpecialRomRegion()
	{
		return _specialRomRegion;
	}

	public uint GetSpecialRomMaxTrack(EventModeMusicCountID eventModeMaxTrack)
	{
		if (eventModeMaxTrack == EventModeMusicCountID._4)
		{
			_specialRomRegion = SpecialRomRegion.WORLD;
		}
		else
		{
			_specialRomRegion = SpecialRomRegion.JAPAN;
		}
		return (uint)Mathf.Min(eventModeMaxTrack.GetTrack(), 3);
	}

	public SpecialRomManager()
	{
		for (int i = 0; i < tmpNormalScoreIdList.Length; i++)
		{
			normalScoreIdList.Add(tmpNormalScoreIdList[i]);
			normalMusicIdList.Add(tmpNormalScoreIdList[i] / 100);
		}
		if (!HideScore)
		{
			SpecialDisplayScoreId = SpecialScoreId;
		}
		movieFileName.Add("KOP6th_maimai_JPN_L");
		movieFileName.Add("KOP6th_maimai_JPN_R");
		movieFileNameWorld.Add("KOP6th_maimai_ENG");
		movieFileNameWorld.Add("KOP6th_maimai_ENG");
	}

	public bool IsTornamentMode()
	{
		if (isTournamentRom)
		{
			return SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.IsEventMode;
		}
		return false;
	}

	public bool IsSpecialStage()
	{
		if (IsTornamentMode() && isSpecialStage && IsSpecialTrack() && IsSpecialStageContinueConditions())
		{
			return true;
		}
		return false;
	}

	public bool IsSpecialMovie()
	{
		if (IsSpecialStage() && isSpecialStageMovie)
		{
			return true;
		}
		return false;
	}

	public List<int> GetTournamentScoreList()
	{
		List<int> list = new List<int>();
		if (IsSpecialStage())
		{
			list.Add((_specialRomRegion == SpecialRomRegion.JAPAN) ? SpecialScoreId : WorldSpecialScoreId);
		}
		else
		{
			foreach (int normalScoreId in normalScoreIdList)
			{
				list.Add(normalScoreId);
			}
		}
		return list;
	}

	public List<int> GetTournamentDisplayScoreList()
	{
		List<int> list = new List<int>();
		if (IsSpecialStage())
		{
			list.Add((_specialRomRegion == SpecialRomRegion.JAPAN) ? SpecialDisplayScoreId : WorldSpecialScoreId);
		}
		else
		{
			foreach (int normalScoreId in normalScoreIdList)
			{
				list.Add(normalScoreId);
			}
		}
		return list;
	}

	public List<int> GetTournamentHideScoreList()
	{
		return new List<int> { SpecialHideScoreId };
	}

	public bool IsTournamentScoreId(int scoreId)
	{
		if (IsSpecialStage())
		{
			if (_specialRomRegion != 0)
			{
				return WorldSpecialScoreId == scoreId;
			}
			return SpecialScoreId == scoreId;
		}
		return normalScoreIdList.Contains(scoreId);
	}

	public bool IsTournamentDisplayScoreId(int scoreId)
	{
		if (IsSpecialStage())
		{
			if (_specialRomRegion != 0)
			{
				return WorldSpecialScoreId == scoreId;
			}
			return SpecialDisplayScoreId == scoreId;
		}
		return normalScoreIdList.Contains(scoreId);
	}

	public bool IsTournamentMusicList(int musicId)
	{
		if (IsSpecialStage())
		{
			if (_specialRomRegion != 0)
			{
				return WorldSpecialScoreId / 100 == musicId;
			}
			return SpecialScoreId / 100 == musicId;
		}
		return normalMusicIdList.Contains(musicId);
	}

	public string GetSoundFileName()
	{
		if (_specialRomRegion != 0)
		{
			return "KOP6th_ENG_MA";
		}
		return "KOP6th_JPN_MA";
	}

	public string GetMovieFileName(MovieType movieType)
	{
		if (_specialRomRegion != 0)
		{
			return movieFileNameWorld[(int)movieType];
		}
		return movieFileName[(int)movieType];
	}

	public string GetJacketFileName()
	{
		if (_specialRomRegion != 0)
		{
			return "Jacket_S/UI_Jacket_kop_rom_S.png";
		}
		return "Jacket_S/UI_Jacket_kop_rom_S.png";
	}

	public string GetSpecialTitle()
	{
		if (_specialRomRegion != 0)
		{
			return specialTitleWorld;
		}
		return specialTitle;
	}

	public string GetSpecialArtist()
	{
		if (_specialRomRegion != 0)
		{
			return specialArtistWorld;
		}
		return specialArtist;
	}

	public int GetSpecialBpm()
	{
		if (_specialRomRegion != 0)
		{
			return specialBpmWorld;
		}
		return specialBpm;
	}

	public string GetSpecialNotesDesigner()
	{
		return specialNotesDesigner;
	}

	public bool IsSpecialTrack()
	{
		int track = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.EventModeTrack.GetTrack();
		if (GameManager.MusicTrackNumber == (uint)specialStageOpenForMaxTrackNum && track >= specialStageOpenForMaxTrackNum)
		{
			return true;
		}
		return false;
	}

	private bool IsSpecialStageContinueConditions()
	{
		if (isContinueOnSpecial)
		{
			if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.IsContinue)
			{
				return true;
			}
			return false;
		}
		return true;
	}
}
