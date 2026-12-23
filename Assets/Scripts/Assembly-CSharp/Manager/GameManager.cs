using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using AMDaemon;
using DB;
using MAI2;
using MAI2.Util;
using MAI2System;
using Manager.MaiStudio;
using Manager.UserDatas;
using Process;
using UnityEngine;
using Util;

namespace Manager
{
	public static class GameManager
	{
		public enum TargetID
		{
			Left,
			Right,
			End
		}

		public enum PlayerID
		{
			ThisLeft,
			ThisRight,
			OtherLeft,
			OtherRight,
			End
		}

		public enum TutorialEnum
		{
			NotPlay,
			BasicPlay,
			NewPlay
		}

		public enum AutoPlayMode
		{
			None,
			Critical,
			Perfect,
			Great,
			Good,
			Miss,
			Random
		}

		public const int SpecialMax = 2069;

		public const int MaxRivalNum = 3;

		public const int MaxButtonNum = 8;

		public const int MaxCharaSlotNum = 5;

		public const int MaxMapNpcNum = 3;

		public const int MaxUserGhostNum = 15;

		public const int MaxCardLogNum = 5;

		public const uint FREEDOM_MODE_TIME_MSEC = 600000u;

		public const uint FREEDOM_CARD_ADDTIME_MSEC = 120000u;

		public const long GuestUserIDBase = 281474976710657L;

		public const uint MaxPlayTrackCount = 4u;

		public const uint MaxNormalPlayTrackCount = 3u;

		public const uint MaxNewFreePlayTrackCount = 1u;

		public const uint MaxCourseTrackCount = 4u;

		public const uint MaxKaleidxScopeTrackCount = 3u;

		public const uint MaxKaleidxScopeLastBossTrackCount = 1u;

		public static uint TempMaxTrackCount = 1u;

		public const int MaxFavoriteMusicNum = 30;

		public const int SuggestOptionPlayCount = 20;

		public const int RecvItemDivNum = 100;

		public const int RecvMusicDivNum = 50;

		public const int RecvActivityDivNum = 100;

		public const int RecvCourseDivNum = 50;

		public const int TrnsItemDivNum = 40;

		public const int TrnsMusicDivNum = 20;

		public const int TrnsFriendDivNum = 20;

		public const int TrnsRankGradeDivNum = 20;

		private static readonly int[] SpecialMapIDList = new int[0];

		private static readonly int[] SpecialMusicIDList = new int[0];

		public static string StreamingAssetsPath;

		public static bool IsGotoSystemTest = false;

		public static bool IsGotoReboot = false;

		public static bool IsException = false;

		public static bool IsGotoSystemError = false;

		public static bool IsErrorMode = false;

		public static bool IsGameProcMode = false;

		public static bool IsInitializeEnd = false;

		private static readonly Stopwatch GameMasterTimer = Stopwatch.StartNew();

		private static long _gameMasterPreTime;

		private static long _gameMasterTime;

		private static float _gameMasterFrame;

		private static float _gameMasterAddFrame;

		private static long _gameMasterPreRealTime;

		private static long _freedomTime = 600000L;

		private static double _gameMasterTimeD;

		private static double _gameMasterPreTimeD;

		public const int FreedomModeMusicSelectTimerShowTime = 100000;

		public static readonly float MainMonitorSize = 1080f;

		public static readonly float SubMonitorHeight = 478f;

		public const decimal TheoryMaxAchive = 101.0m;

		public const int MAX_ACHIVE = 1010000;

		public const decimal TheoryAchive = 100.0m;

		public static readonly float TheoryRateBorderNum = 1010000f * (float)RatingTableID.Rate_22.GetOffset() * 100000f;

		private static bool _init = false;

		public static bool[] ShowedUtageInformation = new bool[2];

		public static PlayResultParam[] PlayResultParams = new PlayResultParam[2];

		private static UserOption[] userOptionsBackup = new UserOption[2];

		private static bool canBackupUserOption = true;

		public static uint MusicTrackNumber = 1u;

		public static readonly float Speed = 1f;

		private static readonly ReadOnlyCollection<NoteJudge.ETiming> RandTiming = Array.AsReadOnly(new NoteJudge.ETiming[4]
		{
			NoteJudge.ETiming.TooLate,
			NoteJudge.ETiming.LateGood,
			NoteJudge.ETiming.LateGreat,
			NoteJudge.ETiming.Critical
		});

		private static ResultProcess.ResultScoreViewType[] _selectResultScoreViewType = new ResultProcess.ResultScoreViewType[2];

		public const int AchiveDeimalToIntParam = 10000;

		public const decimal AchiveIntToDecimalParam = 10000m;

		public static bool IsNoteCheckMode;

		public static bool IsBeatCheckMode;

		public static string NoteCheckPath;

		public static bool IsMovieCheckMode;

		public static int DebugAchievement;

		public static bool SpecialAP { get; set; }

		public static bool IsEventMode => SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.IsEventMode;

		public static bool IsNormalMode { get; set; }

		public static bool IsCourseMode { get; set; }

		public static bool IsFreedomMode { get; set; }

		public static bool IsKaleidxScopeMode { get; set; }

		public static bool IsFreedomCountDown { get; private set; }

		public static bool IsFreedomTimerPause { get; private set; }

		public static bool IsFreedomTimeUp { get; set; }

		public static bool IsInGame { get; set; }

		public static bool CanCheckNetwork { get; set; }

		public static int PingMsec { get; set; } = 0;


		public static bool IsCardFreedomAddTime { get; private set; }

		public static bool IsCardOpenMaster { get; private set; }

		public static bool[] IsCardOpenRating { get; private set; } = new bool[4];


		public static int[] SelectMusicID { get; set; } = new int[4];


		public static int[] SelectDifficultyID { get; set; } = new int[4];


		public static GhostManager.GhostTarget[] SelectGhostID { get; set; } = new GhostManager.GhostTarget[2];


		public static GhostManager.GhostTarget SelectedDeleteGhostID { get; set; } = GhostManager.GhostTarget.End;


		public static bool[] EncountNewNpcGhost { get; set; } = new bool[2];


		public static bool IsPerfectChallenge { get; set; } = false;


		public static bool IsTrialPlay { get; set; } = false;


		public static int TrialPlayIndex { get; set; } = 0;


		public static bool IsPlayedTrial { get; set; } = false;


		public static bool IsClearedTrial { get; set; } = false;


		public static bool IsUtage { get; set; } = false;


		public static bool RandomSelect { get; set; } = false;


		public static bool IsLongMusic { get; set; } = false;


		public static int FriendRegistReturnCode { get; set; } = 0;


		public static bool IsCoinAcceptable { get; set; } = true;


		public static uint PlayedLongMusicNum { get; set; } = 0u;


		public static bool IsMaxTrack { get; set; } = false;


		public static bool IsPhotoAgree { get; set; } = false;


		public static bool IsGotoPhotoShoot { get; set; }

		public static bool IsGotoCodeRead { get; set; } = false;


		public static bool IsGotoCharacterSelect { get; set; }

		public static TutorialEnum TutorialPlayed { get; set; } = TutorialEnum.NotPlay;


		public static bool[] IsSelectContinue { get; set; } = new bool[2];


		public static int[] UsedTicketID { get; set; } = new int[2];


		public static int SelectedModeID { get; set; } = 0;


		public static AutoPlayMode AutoPlay { get; set; }

		public static bool IsSafeLife { get; set; }

		public static int CategoryIndex { get; set; }

		public static int MusicIndex { get; set; }

		public static int ExtraFlag { get; set; }

		public static int SelectScoreType { get; set; }

		public static bool IsForceChangeMusic { get; set; }

		public static ResultProcess.ResultScoreViewType[] SelectResultScoreViewType
		{
			get
			{
				return _selectResultScoreViewType;
			}
			set
			{
				_selectResultScoreViewType = value;
			}
		}

		public static SortTabID SortCategorySetting { get; set; }

		public static SortMusicID SortMusicSetting { get; set; }

		public static PlaystatusTabID PlayStatusSetting { get; set; }

		public static Texture2D[] FaceIconTexture { get; set; } = new Texture2D[2];


		public static bool[] IsTakeFaceIcon { get; set; } = new bool[2];


		public static bool[] IsUploadPhoto { get; set; } = new bool[2];


		public static int[] PhotoTrackNo { get; set; } = new int[2];


		public static Texture2D[] PhotoTexture { get; set; } = new Texture2D[2];


		public static int[] RandomSeed { get; set; } = new int[4];


		public static bool IsTutorial { get; set; } = false;


		public static bool IsAdvDemo { get; set; } = false;


		public static bool NextMapSelect { get; set; } = false;


		public static bool NextCharaSelect { get; set; } = false;


		public static void ClearSpecial()
		{
			SpecialAP = false;
		}

		public static int CalcSpecialNum()
		{
			int mouse = 0;
			int keyboard = 0;
			int hid = 0;
			Win32.getRawInputDeviceCount(out mouse, out keyboard, out hid);
			int num = 0;
			if (SpecialAP)
			{
				num |= 1;
			}
			if (IsAutoPlay())
			{
				num |= 2;
			}
			if (keyboard > 0)
			{
				num |= 4;
			}
			if (mouse > 0)
			{
				num |= 8;
			}
			if (Singleton<SystemConfig>.Instance.config.IsAutoPlay || Singleton<SystemConfig>.Instance.config.IsDebugDisp || Singleton<SystemConfig>.Instance.config.IsAllOpen)
			{
				num |= 0x10;
			}
			if (AMDaemon.System.IsDevelop)
			{
				num |= 0x20;
			}
			if (!SystemInfo.deviceName.Contains("ACA"))
			{
				num |= 0x40;
			}
			if (!SystemInfo.graphicsDeviceName.Contains("GeForce GTX"))
			{
				num |= 0x80;
			}
			if (!SystemInfo.processorType.Contains("Core(TM) i3-8100"))
			{
				num |= 0x100;
			}
			num |= 0x400;
			UnityEngine.Debug.LogWarning("SpecialNum:" + num + "," + Convert.ToString(num, 2));
			return num;
		}

		public static bool IsSpecialMap(int mapID)
		{
			for (int i = 0; i < SpecialMapIDList.Length; i++)
			{
				if (SpecialMapIDList[i] == mapID)
				{
					return true;
				}
			}
			return false;
		}

		public static bool IsSpecialMusic(int musicID)
		{
			for (int i = 0; i < SpecialMusicIDList.Length; i++)
			{
				if (SpecialMusicIDList[i] == musicID)
				{
					return true;
				}
			}
			return false;
		}

		private static double GetGameMicroSec()
		{
			return GetGameMilliSec() * 1000.0;
		}

		private static double GetGameMilliSec()
		{
			return (double)GameMasterTimer.ElapsedTicks / (double)Stopwatch.Frequency * 1000.0;
		}

		public static void UpdateGameTimer()
		{
			_gameMasterPreTime = _gameMasterTime;
			_gameMasterTime = GameMasterTimer.ElapsedMilliseconds;
			_gameMasterFrame = (float)GetGameMSec() / 16.666666f;
			_gameMasterAddFrame = (float)GetGameMSecAdd() / 16.666666f;
			_gameMasterPreRealTime = GameMasterTimer.ElapsedMilliseconds;
			_gameMasterPreTimeD = _gameMasterTimeD;
			_gameMasterTimeD = GetGameMilliSec();
			if (_freedomTime <= 0)
			{
				IsFreedomCountDown = false;
			}
			if (IsFreedomMode && IsFreedomCountDown && !IsFreedomTimerPause)
			{
				_freedomTime -= GetGameMSecAdd();
				if (DebugInput.GetKey(KeyCode.F4))
				{
					_freedomTime -= GetGameMSecAdd() * 50;
				}
			}
		}

		public static long GetGameRealMSec()
		{
			return GameMasterTimer.ElapsedMilliseconds;
		}

		public static long GetGameRealAddMSec()
		{
			return GetGameRealMSec() - _gameMasterPreRealTime;
		}

		public static long GetGameMSec()
		{
			return _gameMasterTime;
		}

		public static float GetGameFrame()
		{
			return _gameMasterFrame;
		}

		public static double GetGameMSecD()
		{
			return _gameMasterTimeD;
		}

		public static double GetGameMSecAddD()
		{
			return _gameMasterTimeD - _gameMasterPreTimeD;
		}

		public static long GetGameMSecAdd()
		{
			return _gameMasterTime - _gameMasterPreTime;
		}

		public static float GetGameFrameAdd()
		{
			return _gameMasterAddFrame;
		}

		public static long GetFreedomStartTime()
		{
			return (uint)(IsCardFreedomAddTime ? 720000 : 600000);
		}

		public static long GetFreedomModeMSec()
		{
			return _freedomTime;
		}

		public static bool IsFreedomMapSkip()
		{
			if (!IsFreedomMode)
			{
				return false;
			}
			return true;
		}

		public static bool BackupUserOption()
		{
			if (!canBackupUserOption)
			{
				return false;
			}
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData != null)
				{
					userOptionsBackup[i] = new UserOption(userData.Option);
				}
			}
			canBackupUserOption = false;
			return true;
		}

		public static void RecoverUserOption()
		{
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData != null)
				{
					userData.Option = new UserOption(userOptionsBackup[i]);
				}
			}
			canBackupUserOption = true;
		}

		public static void OverWriteUserOption(int musicId)
		{
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData == null)
				{
					continue;
				}
				foreach (FixedOption fixedOption in Singleton<DataManager>.Instance.GetMusic(musicId).fixedOptions)
				{
					if (!(fixedOption._fixedOptionName == "None"))
					{
						userData.Option.SetOptionByEnumName(fixedOption._fixedOptionName, fixedOption._fixedOptionValue);
					}
				}
			}
		}

		public static void ResetUserOptionBackUpFlag()
		{
			canBackupUserOption = true;
		}

		public static bool IsGotoGameOver()
		{
			return MusicTrackNumber >= GetMaxTrackCount();
		}

		public static bool IsFinalTrack(uint track)
		{
			return track == GetMaxTrackCount();
		}

		public static uint GetMaxTrackCount()
		{
			if (IsFreedomMode)
			{
				return MusicTrackNumber;
			}
			return TempMaxTrackCount;
		}

		public static void SetMaxTrack()
		{
			if (IsEventMode)
			{
				uint tempMaxTrackCount = (uint)SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.EventModeTrack.GetTrack();
				if (Singleton<SpecialRomManager>.Instance.isTournamentRom)
				{
					tempMaxTrackCount = Singleton<SpecialRomManager>.Instance.GetSpecialRomMaxTrack(SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.EventModeTrack);
				}
				TempMaxTrackCount = tempMaxTrackCount;
			}
			else if (IsCourseMode)
			{
				TempMaxTrackCount = 4u;
			}
			else if (IsKaleidxScopeMode)
			{
				if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss))
				{
					TempMaxTrackCount = 1u;
				}
				else
				{
					TempMaxTrackCount = 3u;
				}
			}
			else if (IsMaxTrack)
			{
				TempMaxTrackCount = 4u;
			}
			else
			{
				bool flag = (Singleton<UserDataManager>.Instance.GetUserData(0L).IsEntry && Singleton<UserDataManager>.Instance.GetUserData(0L).UserType == UserData.UserIDType.New) || (Singleton<UserDataManager>.Instance.GetUserData(1L).IsEntry && Singleton<UserDataManager>.Instance.GetUserData(1L).UserType == UserData.UserIDType.New);
				if (Singleton<UserDataManager>.Instance.IsSingleUser() && flag)
				{
					TempMaxTrackCount = 1u;
				}
				else
				{
					TempMaxTrackCount = 3u;
				}
			}
			if (IsNormalMode && Singleton<SystemConfig>.Instance.config.MaxTrack > 0)
			{
				TempMaxTrackCount = (uint)Singleton<SystemConfig>.Instance.config.MaxTrack;
			}
			if (!IsKaleidxScopeMode)
			{
				TempMaxTrackCount -= PlayedLongMusicNum;
			}
		}

		public static void StartFreedomModeTimer(long startTimeSec)
		{
			IsFreedomCountDown = true;
			IsFreedomTimerPause = false;
			IsFreedomTimeUp = false;
			_freedomTime = startTimeSec;
		}

		public static void PauseFreedomModeTimer(bool isPause)
		{
			IsFreedomTimerPause = isPause;
		}

		public static void ForcedTerminationForFreedomMode()
		{
			_freedomTime = 0L;
		}

		public static void Initialize()
		{
			if (!_init)
			{
				_init = true;
			}
			Clear();
		}

		public static void Clear()
		{
			for (int i = 0; i < 4; i++)
			{
				SelectMusicID[i] = 0;
				SelectDifficultyID[i] = 0;
			}
			for (int j = 0; j < 2; j++)
			{
				IsSelectContinue[j] = false;
				SelectResultScoreViewType[j] = ResultProcess.ResultScoreViewType.VSResult;
				SelectGhostID[j] = GhostManager.GhostTarget.End;
				FaceIconTexture[j] = null;
				IsTakeFaceIcon[j] = false;
				EncountNewNpcGhost[j] = false;
				IsUploadPhoto[j] = false;
				PhotoTrackNo[j] = 0;
				PhotoTexture[j] = null;
				IsCardOpenRating[j] = false;
			}
			SelectedDeleteGhostID = GhostManager.GhostTarget.End;
			IsPerfectChallenge = false;
			IsTrialPlay = false;
			TrialPlayIndex = 0;
			IsPlayedTrial = false;
			IsClearedTrial = false;
			IsUtage = false;
			FriendRegistReturnCode = 0;
			IsCoinAcceptable = true;
			for (int k = 0; k < 2; k++)
			{
				ShowedUtageInformation[k] = false;
				if (PlayResultParams[k] == null)
				{
					PlayResultParams[k] = new PlayResultParam();
				}
				PlayResultParams[k].Clear();
			}
			CategoryIndex = 0;
			MusicIndex = 0;
			ExtraFlag = 0;
			SelectScoreType = 1;
			IsForceChangeMusic = false;
			SortCategorySetting = SortTabID.Genre;
			SortMusicSetting = SortMusicID.ID;
			MusicTrackNumber = 1u;
			PlayedLongMusicNum = 0u;
			IsCourseMode = false;
			IsNormalMode = false;
			IsFreedomMode = false;
			IsKaleidxScopeMode = false;
			IsMaxTrack = false;
			IsFreedomCountDown = false;
			IsFreedomTimerPause = false;
			IsFreedomTimeUp = false;
			IsPhotoAgree = false;
			TutorialPlayed = TutorialEnum.NotPlay;
			IsCardFreedomAddTime = false;
			IsCardOpenMaster = false;
			NextMapSelect = false;
			NextCharaSelect = false;
			IsInGame = false;
			CanCheckNetwork = false;
			Singleton<GamePlayManager>.Instance.ClaerLog();
			TimeManager.Reset();
			Singleton<MapMaster>.Instance.IsCreateMapData = false;
			Singleton<MapMaster>.Instance.ResetMapData();
			Singleton<MapMaster>.Instance.ClearConvertMapDistance();
			Singleton<MissionManager>.Instance.Clear();
			IsGotoPhotoShoot = false;
			IsGotoCodeRead = false;
			IsGotoCharacterSelect = false;
			IsTutorial = false;
			IsAdvDemo = false;
			IsNoteCheckMode = false;
			IsBeatCheckMode = false;
			IsMovieCheckMode = false;
			NoteCheckPath = "";
			DebugAchievement = 0;
		}

		public static float GetNoteSpeedForBeat(int index)
		{
			return 1000f / (GetNoteSpeed(index) / 60f);
		}

		public static float GetTouchSpeedForBeat(int index)
		{
			return 1000f / (GetTouchSpeed(index) / 60f);
		}

		public static float GetNoteSpeed(int index)
		{
			return ((OptionNotespeedID)index).GetValue();
		}

		public static float GetTouchSpeed(int index)
		{
			return ((OptionTouchspeedID)index).GetValue();
		}

		public static bool IsAutoPlay()
		{
			return AutoPlay != AutoPlayMode.None;
		}

		public static NoteJudge.ETiming AutoJudge()
		{
			if (!IsTutorial && !IsAdvDemo)
			{
				SpecialAP = true;
			}
			return AutoPlay switch
			{
				AutoPlayMode.Critical => NoteJudge.ETiming.Critical, 
				AutoPlayMode.Perfect => NoteJudge.ETiming.LatePerfect2nd, 
				AutoPlayMode.Great => NoteJudge.ETiming.LateGreat, 
				AutoPlayMode.Good => NoteJudge.ETiming.LateGood, 
				AutoPlayMode.Miss => NoteJudge.ETiming.TooLate, 
				AutoPlayMode.Random => RandTiming[UnityEngine.Random.Range(0, RandTiming.Count)], 
				_ => NoteJudge.ETiming.TooFast, 
			};
		}

		public static MusicClearrankID GetClearRank(int achievement, bool utageDoublePlayerScore)
		{
			for (int i = 0; i < 13; i++)
			{
				int num = 0;
				MusicClearRankData musicClearRank = Singleton<DataManager>.Instance.GetMusicClearRank(i + 1);
				if (musicClearRank != null)
				{
					num = musicClearRank.achieve;
				}
				if (utageDoublePlayerScore)
				{
					num *= 2;
				}
				if (achievement < num)
				{
					return (MusicClearrankID)i;
				}
			}
			return MusicClearrankID.Rank_SSSP;
		}

		public static MusicClearrankID GetClearRank(uint achievement, bool utageDoublePlayerScore)
		{
			return GetClearRank((int)achievement, utageDoublePlayerScore);
		}

		public static MusicClearrankID GetClearRank(decimal achievement, bool utageDoublePlayerScore)
		{
			return GetClearRank(ConvAchiveDecimalToInt(achievement), utageDoublePlayerScore);
		}

		public static MusicLevelID GetMusicLevelID(int levelx10)
		{
			if (levelx10 < 10)
			{
				return MusicLevelID.None;
			}
			if (levelx10 < 20)
			{
				return MusicLevelID.Level1;
			}
			if (levelx10 < 30)
			{
				return MusicLevelID.Level2;
			}
			if (levelx10 < 40)
			{
				return MusicLevelID.Level3;
			}
			if (levelx10 < 50)
			{
				return MusicLevelID.Level4;
			}
			if (levelx10 < 60)
			{
				return MusicLevelID.Level5;
			}
			if (levelx10 < 70)
			{
				return MusicLevelID.Level6;
			}
			if (levelx10 < 76)
			{
				return MusicLevelID.Level7;
			}
			if (levelx10 < 80)
			{
				return MusicLevelID.Level7P;
			}
			if (levelx10 < 86)
			{
				return MusicLevelID.Level8;
			}
			if (levelx10 < 90)
			{
				return MusicLevelID.Level8P;
			}
			if (levelx10 < 96)
			{
				return MusicLevelID.Level9;
			}
			if (levelx10 < 100)
			{
				return MusicLevelID.Level9P;
			}
			if (levelx10 < 106)
			{
				return MusicLevelID.Level10;
			}
			if (levelx10 < 110)
			{
				return MusicLevelID.Level10P;
			}
			if (levelx10 < 116)
			{
				return MusicLevelID.Level11;
			}
			if (levelx10 < 120)
			{
				return MusicLevelID.Level11P;
			}
			if (levelx10 < 126)
			{
				return MusicLevelID.Level12;
			}
			if (levelx10 < 130)
			{
				return MusicLevelID.Level12P;
			}
			if (levelx10 < 136)
			{
				return MusicLevelID.Level13;
			}
			if (levelx10 < 140)
			{
				return MusicLevelID.Level13P;
			}
			if (levelx10 < 146)
			{
				return MusicLevelID.Level14;
			}
			if (levelx10 < 150)
			{
				return MusicLevelID.Level14P;
			}
			if (levelx10 < 156)
			{
				return MusicLevelID.Level15;
			}
			return MusicLevelID.None;
		}

		public static int ConvAchiveDecimalToInt(decimal achive)
		{
			return (int)(achive * 10000m);
		}

		public static decimal ConvAchiveIntToDecimal(int achive)
		{
			return (decimal)achive / 10000m;
		}

		public static ConstParameter.ScoreKind GetScoreKind(int musicID)
		{
			if (musicID < 10000)
			{
				return ConstParameter.ScoreKind.Standard;
			}
			if (musicID < 20000)
			{
				return ConstParameter.ScoreKind.Deluxe;
			}
			return ConstParameter.ScoreKind.Max;
		}

		public static DeluxcorerankrateID GetDeluxcoreRank(int percent)
		{
			for (DeluxcorerankrateID deluxcorerankrateID = DeluxcorerankrateID.Rank_00; deluxcorerankrateID < DeluxcorerankrateID.End; deluxcorerankrateID++)
			{
				if (percent < deluxcorerankrateID.GetAchieve())
				{
					return deluxcorerankrateID - 1;
				}
			}
			return DeluxcorerankrateID.Rank_05;
		}

		public static bool IsRhythmTestMusicID(int monIndex)
		{
			return SelectMusicID[monIndex] == 854;
		}

		public static bool ForceHideNote(int monIndex)
		{
			if (SelectMusicID[monIndex] == 854)
			{
				return SelectDifficultyID[monIndex] >= 3;
			}
			return false;
		}

		public static void CanUnlockUtageTotalJudgement(out ConstParameter.ResultOfUnlockUtageJudgement result1P, out ConstParameter.ResultOfUnlockUtageJudgement result2P)
		{
			result1P = CanSinglePlayerOpenUtage(0);
			result2P = CanSinglePlayerOpenUtage(1);
			bool flag = false;
			bool flag2 = false;
			ConstParameter.ResultOfUnlockUtageJudgement resultOfUnlockUtageJudgement = result1P;
			if (resultOfUnlockUtageJudgement == ConstParameter.ResultOfUnlockUtageJudgement.UnlockBySelf || resultOfUnlockUtageJudgement == ConstParameter.ResultOfUnlockUtageJudgement.Unlocked)
			{
				flag = true;
			}
			resultOfUnlockUtageJudgement = result2P;
			if (resultOfUnlockUtageJudgement == ConstParameter.ResultOfUnlockUtageJudgement.UnlockBySelf || resultOfUnlockUtageJudgement == ConstParameter.ResultOfUnlockUtageJudgement.Unlocked)
			{
				flag2 = true;
			}
			if (flag && !flag2)
			{
				result2P = ConstParameter.ResultOfUnlockUtageJudgement.UnlockWithHelp;
			}
			else if (!flag && flag2)
			{
				result1P = ConstParameter.ResultOfUnlockUtageJudgement.UnlockWithHelp;
			}
			else if (!flag && !flag2 && CanDoublePlayersOpenUtage() == ConstParameter.ResultOfUnlockUtageJudgement.UnlockWithHelp)
			{
				result1P = ConstParameter.ResultOfUnlockUtageJudgement.UnlockWithHelp;
				result2P = ConstParameter.ResultOfUnlockUtageJudgement.UnlockWithHelp;
			}
		}

		private static ConstParameter.ResultOfUnlockUtageJudgement CanSinglePlayerOpenUtage(int playerIndex)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(playerIndex);
			if (userData.Detail.ContentBit.IsFlagOn(ContentBitID.FirstUnlockUtage))
			{
				return ConstParameter.ResultOfUnlockUtageJudgement.Unlocked;
			}
			if (playerIndex < 0 || playerIndex >= 2)
			{
				return ConstParameter.ResultOfUnlockUtageJudgement.Lock;
			}
			UserData.UserIDType userType = userData.UserType;
			if ((uint)(userType - 1) <= 2u)
			{
				if (userData.Detail.HighestRating >= 10000 || userData.Detail.Rating >= 10000)
				{
					return ConstParameter.ResultOfUnlockUtageJudgement.UnlockBySelf;
				}
				return ConstParameter.ResultOfUnlockUtageJudgement.Lock;
			}
			return ConstParameter.ResultOfUnlockUtageJudgement.Lock;
		}

		private static ConstParameter.ResultOfUnlockUtageJudgement CanDoublePlayersOpenUtage()
		{
			UserData[] array = new UserData[2]
			{
				new UserData(),
				new UserData()
			};
			for (int i = 0; i < 2; i++)
			{
				array[i] = Singleton<UserDataManager>.Instance.GetUserData(i);
			}
			int num = 0;
			UserData[] array2 = array;
			foreach (UserData userData in array2)
			{
				num += (int)Mathf.Max(userData.Detail.Rating, userData.Detail.HighestRating);
			}
			if (num >= 10000)
			{
				return ConstParameter.ResultOfUnlockUtageJudgement.UnlockWithHelp;
			}
			return ConstParameter.ResultOfUnlockUtageJudgement.Lock;
		}

		public static void UpdateRandom()
		{
			for (int i = 0; i < 4; i++)
			{
				RandomSeed[i] = UnityEngine.Random.Range(0, int.MaxValue);
			}
		}

		public static void SetCardEffect(int cardBit, int playerIndex)
		{
			if (((uint)cardBit & (true ? 1u : 0u)) != 0)
			{
				IsCardOpenMaster = true;
			}
			if (((uint)cardBit & 2u) != 0)
			{
				IsCardOpenRating[playerIndex] = true;
			}
			if (((uint)cardBit & 4u) != 0)
			{
				IsCardFreedomAddTime = true;
			}
		}

		public static void SetOpenMaster()
		{
			IsCardOpenMaster = true;
		}
	}
}
