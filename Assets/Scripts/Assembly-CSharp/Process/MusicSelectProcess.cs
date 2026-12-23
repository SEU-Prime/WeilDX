using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using DB;
using IO;
using MAI2.Util;
using MAI2System;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Manager.MaiStudio.CardTypeName;
using Manager.Party.Party;
using Manager.UserDatas;
using Monitor;
using Net.VO.Mai2;
using PartyLink;
using Process.MovieTrackStart;
using Process.SubSequence;
using UnityEngine;

namespace Process
{
	public class MusicSelectProcess : ProcessBase, IMusicSelectProcess, IMusicSelectProcessProcessing
	{
		private enum MainSequence
		{
			Init,
			Fade,
			FirstStaging,
			Update,
			ReleaseWait,
			Release
		}

		public enum SubSequence
		{
			Music,
			Genre,
			SortSetting,
			Difficulty,
			UtageDifficulty,
			Menu,
			Option,
			Character
		}

		public enum MenuType
		{
			Matching,
			TrialPlay,
			GameStart,
			Option,
			Volume,
			Max
		}

		public enum TrialPlayType
		{
			None = 0,
			Basic = 1,
			Advanced = 2,
			Max = 2
		}

		public class MusicSelectDetailData
		{
			public int musicId = -1;

			public int difficultyId = -1;

			public int targetPlayer = -1;

			public int startLife = -1;

			public int challengeUnlockDiff = -1;

			public int nextRelaxDay = -1;

			public bool infoEnable;

			public bool jumpOtherCategoryStandard;

			public bool jumpOtherCategoryDeluxe;

			public MusicDifficultyID jumpOtherCategoryLevelStd;

			public MusicDifficultyID jumpOtherCategoryLevelDx;
		}

		public class MusicSelectData
		{
			public MusicData MusicData;

			public List<Notes> ScoreData;

			public int Difficulty;

			public int RatingPlayer = -1;

			public List<bool> isEnable = new List<bool>();

			public List<bool> isExistsScore = new List<bool>();

			public bool isEnableMusic = true;

			public GhostManager.GhostTarget GhostTarget;

			public MusicSelectData(MusicData data, List<Notes> score, int difficulty)
			{
				MusicData = data;
				ScoreData = score;
				isEnable.Clear();
				isExistsScore.Clear();
				bool item = Singleton<NotesListManager>.Instance.GetNotesList()[data.GetID()].IsExistsAllScore();
				for (int i = 0; i < ScoreData.Count; i++)
				{
					isEnable.Add(item);
					isExistsScore.Add(item);
				}
				isEnableMusic = item;
				Difficulty = difficulty;
				RatingPlayer = -1;
				GhostTarget = GhostManager.GhostTarget.End;
			}

			public MusicSelectData(MusicData data, List<Notes> score, int difficulty, int ratingPlayer, GhostManager.GhostTarget target)
			{
				MusicData = data;
				ScoreData = score;
				isEnable.Clear();
				isExistsScore.Clear();
				bool item = Singleton<NotesListManager>.Instance.GetNotesList()[data.GetID()].IsExistsAllScore();
				for (int i = 0; i < ScoreData.Count; i++)
				{
					isEnable.Add(item);
					isExistsScore.Add(item);
				}
				isEnableMusic = item;
				Difficulty = difficulty;
				RatingPlayer = ratingPlayer;
				GhostTarget = target;
			}
		}

		public class GenreSelectData
		{
			public int categoryID;

			public int totalMusicNum;

			public bool isExtra;

			public bool isTournament;

			public Color genreCategoryColor = Color.black;

			public int fcNum;

			public int fcpNum;

			public int apNum;

			public int appNum;

			public int spNum;

			public int fsNum;

			public int fspNum;

			public int fsdNum;

			public int fsdpNum;

			public uint totalAchivement;

			public Dictionary<DeluxcorerankrateID, int> dxScoreList = new Dictionary<DeluxcorerankrateID, int>();

			public Dictionary<DeluxcorerankrateID, int> overDxScoreList = new Dictionary<DeluxcorerankrateID, int>();

			public Dictionary<MusicClearrankID, int> rankNumList = new Dictionary<MusicClearrankID, int>();

			public Dictionary<MusicClearrankID, int> overRankNumList = new Dictionary<MusicClearrankID, int>();

			public GenreSelectData()
			{
			}

			public GenreSelectData(GenreSelectData genreSelectData)
			{
				categoryID = genreSelectData.categoryID;
				totalMusicNum = genreSelectData.totalMusicNum;
				isExtra = genreSelectData.isExtra;
				isTournament = genreSelectData.isTournament;
				genreCategoryColor = genreSelectData.genreCategoryColor;
				fcNum = genreSelectData.fcNum;
				fcpNum = genreSelectData.fcpNum;
				apNum = genreSelectData.apNum;
				appNum = genreSelectData.appNum;
				spNum = genreSelectData.spNum;
				fsNum = genreSelectData.fsNum;
				fspNum = genreSelectData.fspNum;
				fsdNum = genreSelectData.fsdNum;
				fsdpNum = genreSelectData.fsdpNum;
				totalAchivement = genreSelectData.totalAchivement;
				dxScoreList = genreSelectData.dxScoreList;
				overDxScoreList = genreSelectData.overDxScoreList;
				rankNumList = genreSelectData.rankNumList;
				overRankNumList = genreSelectData.overRankNumList;
			}

			public void InputRank(MusicClearrankID rank)
			{
				if (rankNumList.ContainsKey(rank))
				{
					rankNumList[rank]++;
				}
				else
				{
					rankNumList[rank] = 1;
				}
				for (MusicClearrankID musicClearrankID = rank; musicClearrankID >= MusicClearrankID.Rank_D; musicClearrankID--)
				{
					if (overRankNumList.ContainsKey(musicClearrankID))
					{
						overRankNumList[musicClearrankID]++;
					}
					else
					{
						overRankNumList[musicClearrankID] = 1;
					}
				}
			}

			public void InputDxScore(DeluxcorerankrateID dxScoreRank)
			{
				if (dxScoreList.ContainsKey(dxScoreRank))
				{
					dxScoreList[dxScoreRank]++;
				}
				else
				{
					dxScoreList[dxScoreRank] = 1;
				}
				for (DeluxcorerankrateID deluxcorerankrateID = dxScoreRank; deluxcorerankrateID >= DeluxcorerankrateID.Rank_00; deluxcorerankrateID--)
				{
					if (overDxScoreList.ContainsKey(deluxcorerankrateID))
					{
						overDxScoreList[deluxcorerankrateID]++;
					}
					else
					{
						overDxScoreList[deluxcorerankrateID] = 1;
					}
				}
			}

			public void InputCombo(PlayComboflagID comboFlag)
			{
				switch (comboFlag)
				{
				default:
					return;
				case PlayComboflagID.AllPerfectPlus:
					appNum++;
					goto case PlayComboflagID.AllPerfect;
				case PlayComboflagID.AllPerfect:
					apNum++;
					goto case PlayComboflagID.Gold;
				case PlayComboflagID.Gold:
					fcpNum++;
					break;
				case PlayComboflagID.Silver:
					break;
				}
				fcNum++;
			}

			public void InputSync(PlaySyncflagID syncFlag)
			{
				switch (syncFlag)
				{
				default:
					return;
				case PlaySyncflagID.SyncHi:
					fsdpNum++;
					goto case PlaySyncflagID.SyncLow;
				case PlaySyncflagID.SyncLow:
					fsdNum++;
					goto case PlaySyncflagID.ChainHi;
				case PlaySyncflagID.ChainHi:
					fspNum++;
					goto case PlaySyncflagID.ChainLow;
				case PlaySyncflagID.ChainLow:
					fsNum++;
					break;
				case PlaySyncflagID.SyncPlay:
					break;
				}
				spNum++;
			}

			public void InputAchivement(uint achivement)
			{
				totalAchivement += achivement;
			}

			public int GetRankNum(MusicClearrankID rank)
			{
				if (rankNumList.ContainsKey(rank))
				{
					return rankNumList[rank];
				}
				return 0;
			}

			public int GetOverRankNum(MusicClearrankID rank)
			{
				if (overRankNumList.ContainsKey(rank))
				{
					return overRankNumList[rank];
				}
				return 0;
			}

			public int GetDxScoreNum(DeluxcorerankrateID dxScoreRank)
			{
				if (dxScoreList.ContainsKey(dxScoreRank))
				{
					return dxScoreList[dxScoreRank];
				}
				return 0;
			}

			public int GetOverDxScoreNum(DeluxcorerankrateID dxScoreRank)
			{
				if (overDxScoreList.ContainsKey(dxScoreRank))
				{
					return overDxScoreList[dxScoreRank];
				}
				return 0;
			}
		}

		public class CombineMusicSelectData
		{
			public List<MusicSelectData> musicSelectData;

			public MusicSelectDetailData msDetailData;

			public bool existStandardScore { get; set; }

			public bool existDeluxeScore { get; set; }

			public bool isWaitConnectScore { get; set; }

			public bool isRandomScore { get; set; }

			public CombineMusicSelectData()
			{
				existStandardScore = false;
				existDeluxeScore = false;
				isWaitConnectScore = false;
				isRandomScore = false;
				musicSelectData = new List<MusicSelectData>();
				musicSelectData.Clear();
				msDetailData = new MusicSelectDetailData();
			}

			public CombineMusicSelectData(int musicId, int difficultyId, GhostManager.GhostTarget target, ref int inputMusicId, bool isOtherTypeInput = true)
			{
				inputMusicSelectData_old(musicId, difficultyId, -1, target, ref inputMusicId, isOtherTypeInput);
			}

			public CombineMusicSelectData(MusicSelectDetailData msdd, GhostManager.GhostTarget target, ref int inputMusicId, bool isOtherTypeInput = true)
			{
				inputMusicSelectData(msdd, -1, target, ref inputMusicId, isOtherTypeInput);
				msDetailData = msdd;
			}

			public CombineMusicSelectData(int musicId, int difficultyId, ref int inputMusicId, bool isOtherTypeInput = true)
			{
				inputMusicSelectData_old(musicId, difficultyId, -1, GhostManager.GhostTarget.End, ref inputMusicId, isOtherTypeInput);
			}

			public CombineMusicSelectData(MusicSelectDetailData msdd, ref int inputMusicId, bool isOtherTypeInput = true)
			{
				inputMusicSelectData(msdd, -1, GhostManager.GhostTarget.End, ref inputMusicId, isOtherTypeInput);
				msDetailData = msdd;
			}

			public CombineMusicSelectData(int musicId, int difficultyId, int ratingPlayer, ref int inputMusicId, bool isOtherTypeInput = true)
			{
				int inputMusicId2 = -1;
				inputMusicSelectData_old(musicId, difficultyId, ratingPlayer, GhostManager.GhostTarget.End, ref inputMusicId2, isOtherTypeInput);
			}

			public CombineMusicSelectData(MusicSelectDetailData msdd, int ratingPlayer, ref int inputMusicId, bool isOtherTypeInput = true)
			{
				int inputMusicId2 = -1;
				inputMusicSelectData(msdd, ratingPlayer, GhostManager.GhostTarget.End, ref inputMusicId2, isOtherTypeInput);
				msDetailData = msdd;
			}

			public CombineMusicSelectData(int musicId, int difficultyId, bool isOtherTypeInput = true)
			{
				int inputMusicId = -1;
				inputMusicSelectData_old(musicId, difficultyId, -1, GhostManager.GhostTarget.End, ref inputMusicId, isOtherTypeInput);
			}

			public CombineMusicSelectData(MusicSelectDetailData msdd, bool isOtherTypeInput = true)
			{
				int inputMusicId = -1;
				inputMusicSelectData(msdd, -1, GhostManager.GhostTarget.End, ref inputMusicId, isOtherTypeInput);
				msDetailData = msdd;
			}

			public bool isChangeScoreKind()
			{
				if (existStandardScore)
				{
					return existDeluxeScore;
				}
				return false;
			}

			public bool IsJumpGhostBattle(ConstParameter.ScoreKind scoreType, int diff)
			{
				if (musicSelectData[(int)scoreType] != null)
				{
					bool flag = musicSelectData[(int)scoreType].MusicData.GetID() >= 10000;
					if (flag && msDetailData.jumpOtherCategoryDeluxe && diff >= (int)msDetailData.jumpOtherCategoryLevelDx)
					{
						return true;
					}
					if (!flag && msDetailData.jumpOtherCategoryStandard && diff >= (int)msDetailData.jumpOtherCategoryLevelStd)
					{
						return true;
					}
				}
				return false;
			}

			public int GetID(ConstParameter.ScoreKind scoreType)
			{
				int result = 0;
				if (isRandomScore)
				{
					result = 3;
				}
				else if (musicSelectData[(int)scoreType] != null)
				{
					result = musicSelectData[(int)scoreType].MusicData.GetID();
				}
				else if (isWaitConnectScore)
				{
					result = 2;
				}
				return result;
			}

			private int inputMusicSelectData_old(int musicId, int difficultyId, int ratingPlayer, GhostManager.GhostTarget target, ref int inputMusicId, bool isOtherTypeInput)
			{
				existStandardScore = false;
				existDeluxeScore = false;
				isWaitConnectScore = false;
				isRandomScore = false;
				int num = -1;
				MusicData music = Singleton<DataManager>.Instance.GetMusic(musicId);
				List<Notes> notesList = Singleton<NotesListManager>.Instance.GetNotesList()[musicId].NotesList;
				musicSelectData = new List<MusicSelectData>();
				MusicData data = music;
				MusicData data2 = music;
				List<Notes> score = notesList;
				List<Notes> score2 = notesList;
				if (musicId < 10000)
				{
					existStandardScore = true;
					num = musicId + 10000;
				}
				else if (10000 < musicId && musicId < 20000)
				{
					existDeluxeScore = true;
					num = musicId - 10000;
				}
				if (num != -1 && isOtherTypeInput)
				{
					MusicData music2 = Singleton<DataManager>.Instance.GetMusic(num);
					if (Singleton<NotesListManager>.Instance.GetNotesList().ContainsKey(num))
					{
						NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[num];
						List<Notes> notesList2 = notesWrapper.NotesList;
						if (notesWrapper.IsPlayable)
						{
							inputMusicId = num;
							if (num < 10000)
							{
								existStandardScore = true;
								data = music2;
								score = notesList2;
							}
							else if (10000 < num && num < 20000)
							{
								existDeluxeScore = true;
								data2 = music2;
								score2 = notesList2;
							}
						}
					}
				}
				musicSelectData.Add(new MusicSelectData(data, score, difficultyId, ratingPlayer, target));
				musicSelectData.Add(new MusicSelectData(data2, score2, difficultyId, ratingPlayer, target));
				return inputMusicId;
			}

			private int inputMusicSelectData(MusicSelectDetailData msdd, int ratingPlayer, GhostManager.GhostTarget target, ref int inputMusicId, bool isOtherTypeInput)
			{
				existStandardScore = false;
				existDeluxeScore = false;
				isWaitConnectScore = false;
				isRandomScore = false;
				int num = -1;
				MusicData music = Singleton<DataManager>.Instance.GetMusic(msdd.musicId);
				List<Notes> notesList = Singleton<NotesListManager>.Instance.GetNotesList()[msdd.musicId].NotesList;
				musicSelectData = new List<MusicSelectData>();
				MusicData data = music;
				MusicData data2 = music;
				List<Notes> score = notesList;
				List<Notes> score2 = notesList;
				if (msdd.musicId < 10000)
				{
					existStandardScore = true;
					num = msdd.musicId + 10000;
				}
				else if (10000 < msdd.musicId && msdd.musicId < 20000)
				{
					existDeluxeScore = true;
					num = msdd.musicId - 10000;
				}
				else if (msdd.musicId >= 100000)
				{
					existDeluxeScore = true;
				}
				if (num != -1 && isOtherTypeInput)
				{
					MusicData music2 = Singleton<DataManager>.Instance.GetMusic(num);
					if (Singleton<NotesListManager>.Instance.GetNotesList().ContainsKey(num))
					{
						NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[num];
						List<Notes> notesList2 = notesWrapper.NotesList;
						if (notesWrapper.IsPlayable)
						{
							inputMusicId = num;
							if (num < 10000)
							{
								existStandardScore = true;
								data = music2;
								score = notesList2;
							}
							else if (10000 < num && num < 20000)
							{
								existDeluxeScore = true;
								data2 = music2;
								score2 = notesList2;
							}
						}
					}
				}
				musicSelectData.Add(new MusicSelectData(data, score, msdd.difficultyId, ratingPlayer, target));
				musicSelectData.Add(new MusicSelectData(data2, score2, msdd.difficultyId, ratingPlayer, target));
				return inputMusicId;
			}
		}

		public class LevelCategoryData
		{
			public int Category;

			public int Index;
		}

		public class CategoryData
		{
			public MedalData[] MedalDatas;
		}

		public class MedalData
		{
			public MusicClearrankID MinimumClearRank;

			public PlayComboflagID MinimumCombo;

			public MedalData()
			{
				MinimumClearRank = MusicClearrankID.Rank_SSSP;
				MinimumCombo = PlayComboflagID.AllPerfectPlus;
			}

			public void Failed()
			{
				MinimumClearRank = MusicClearrankID.Rank_D;
				MinimumCombo = PlayComboflagID.None;
			}
		}

		public struct FriendSeasonData
		{
			public int seasonNo;

			public int point;

			public string startTime;

			public string endTime;

			public string pointReward;

			public FriendSeasonData(int no, int pt, string sTime, string eTime, string reward)
			{
				seasonNo = no;
				point = pt;
				startTime = sTime;
				endTime = eTime;
				pointReward = reward;
			}
		}

		public static readonly Cue[] DifficultySe = new Cue[5]
		{
			Cue.SE_LEVEL_BASIC,
			Cue.SE_LEVEL_ADVANCED,
			Cue.SE_LEVEL_EXPERT,
			Cue.SE_LEVEL_MASTER,
			Cue.SE_LEVEL_REMASTER
		};

		private SortTabID _categorySortSetting;

		private SortTabID _beforeCategorySortSetting;

		private SortMusicID _musicSortSetting;

		private PlaystatusTabID _playStatusSetting;

		private MainSequence _mainSequence;

		private List<ReadOnlyCollection<CombineMusicSelectData>> _combineMusicDataList;

		private List<CombineMusicSelectData> _connectCombineMusicDataList;

		private ReadOnlyCollection<CombineMusicSelectData> _newCombineMusicDataList;

		private ReadOnlyCollection<CombineMusicSelectData> _combineRankingDataList;

		private ReadOnlyCollection<CombineMusicSelectData>[] _combineRatingDataList;

		private ReadOnlyCollection<CombineMusicSelectData>[] _combineFavouriteDataList;

		private ReadOnlyCollection<CombineMusicSelectData>[] _combineBonusDataList;

		private ReadOnlyCollection<CombineMusicSelectData>[] _combineGhostDataList;

		private ReadOnlyCollection<CombineMusicSelectData>[] _combineMapTaskDataList;

		private ReadOnlyCollection<CombineMusicSelectData>[] _combineChallengeDataList;

		private ReadOnlyCollection<CombineMusicSelectData>[] _combineRecommendSelectDataList;

		private ReadOnlyCollection<CombineMusicSelectData> _combineUtageDataList;

		private List<int>[] _selectionMusicList = new List<int>[2];

		private ReadOnlyCollection<CombineMusicSelectData>[] _combineRecommendRateDataList;

		private List<Net.VO.Mai2.UserRecommendRateMusic>[] _rateMusicList = new List<Net.VO.Mai2.UserRecommendRateMusic>[2];

		private List<int>[] _favouriteMusicList = new List<int>[2];

		private ReadOnlyCollection<CombineMusicSelectData> _combineSpecialRomDataList;

		private Dictionary<int, ReadOnlyCollection<CombineMusicSelectData>> _combineTournamentDataListList;

		private ReadOnlyCollection<CombineMusicSelectData> _combineMaiListDataList;

		private int _utageInputListID;

		private ConstParameter.ResultOfUnlockUtageJudgement _canUnlockUtage1P;

		private ConstParameter.ResultOfUnlockUtageJudgement _canUnlockUtage2P;

		private List<GenreSelectData>[] _genreSelectDataList;

		private ReadOnlyDictionary<string, Sprite> _optionValueSprites;

		private ReadOnlyDictionary<string, Sprite> _sortValueSprites;

		private List<CategoryData>[] _categoryMedalList;

		private SequenceBase[][] _subSequenceArray;

		private SubSequence[] _currentPlayerSubSequence;

		private SubSequence[] _beforePlayerSubSequence;

		private readonly Dictionary<int, LevelCategoryData[]> _levelCategoryPositionList = new Dictionary<int, LevelCategoryData[]>();

		private CharacterSelectProces _characterSelectProces;

		private bool _isShowCancelMessage;

		private bool[] _isUseCharacterSelect;

		private float _messageWaitTimer;

		private float _timeCounter;
		private float _autoNext;
		private int _autoMenuStep;

		private int _frameCount;

		private int _currentExtraCategoryCount;

		private int _extraCategoryCount;

		private int _extraSlotFlag;

		private const int SelectionRecommendNum = 15;

		private const int RateRecommendNum = 30;

		private const int FavouriteNum = 30;

		private int _connectNum;

		private MusicDifficultyID[] _otherDifficulty;

		private bool _isHostWait;

		private bool _clientFinishDeploy;

		private bool _isTimeUpConnect;

		private const bool _isDebugForceOpenCategory = false;

		private bool _isDebugKaleidxScope;

		public SortTabID CategorySortSetting => _categorySortSetting;

		public bool IsLevelCategory { get; private set; }

		public bool IsRankCategory { get; private set; }

		public bool IsVersionCategory { get; private set; }

		public bool IsScoreSort { get; private set; }

		public bool IsConnectCategoryEnable { get; private set; }

		public MusicDifficultyID[] CurrentDifficulty { get; set; }

		public MenuType[] CurrentSelectMenu { get; set; }

		public ConstParameter.ScoreKind ScoreType { get; set; }

		public int SortDecidePlayer { get; set; }

		public List<ReadOnlyCollection<CombineMusicSelectData>> CombineMusicDataList => _combineMusicDataList;

		public ConstParameter.ResultOfUnlockUtageJudgement CanUnlockUtage1P => _canUnlockUtage1P;

		public ConstParameter.ResultOfUnlockUtageJudgement CanUnlockUtage2P => _canUnlockUtage2P;

		public List<GenreSelectData>[] GenreSelectDataList => _genreSelectDataList;

		public List<string> CategoryNameList { get; private set; }

		public SortRootID CurrentSortRootID { get; set; }

		public int CurrentMusicSelect { get; set; }

		public bool RandomSelected { get; set; }

		public int CurrentCategorySelect { get; set; }

		public int[] DifficultySelectIndex { get; set; }

		public int TrialPlayIndex { get; set; }

		public bool SharedIsInputLock { get; set; }

		public bool SharedSlideScrollToRight { get; set; }

		public float SharedSlideScrollTime { get; set; }

		public int SharedSlideScrollCount { get; set; }

		public bool[] IsPreparationCompletes { get; set; }

		public int PlayingScoreID { get; set; }

		public bool[] IsForceMusicBackConfirm { get; private set; }

		public bool IsForceMusicBack { get; set; }

		public int IsForceMusicBackPlayer { get; private set; }

		public bool IsConnectingMusic { get; set; }

		public MusicSelectMonitor[] MonitorArray { get; private set; }

		public RecruitInfo RecruitData { get; private set; }

		public bool JoinActive { get; set; }

		public bool RecruitActive { get; set; }

		public bool RecruitCancel { get; set; }

		public bool PrepareFinish { get; set; }

		public bool BackSetting { get; set; }

		public bool ConnectMusicAllDecide { get; set; }

		public void SendMessage(Message message)
		{
			container.processManager.SendMessage(message);
		}

		public MusicSelectProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		private void SyncNext(SubSequence nextSequence)
		{
			for (int i = 0; i < _currentPlayerSubSequence.Length; i++)
			{
				Next(i, nextSequence);
			}
		}

		private void Next(int playerIndex, SubSequence nextSequence)
		{
			_subSequenceArray[playerIndex][(int)_currentPlayerSubSequence[playerIndex]].Reset();
			_beforePlayerSubSequence[playerIndex] = _currentPlayerSubSequence[playerIndex];
			_currentPlayerSubSequence[playerIndex] = nextSequence;
			_subSequenceArray[playerIndex][(int)nextSequence].OnStartSequence();
		}

		private void UpdateRivalName()
		{
			for (int i = 0; i < 2; i++)
			{
				int num = ((i == 0) ? 1 : 0);
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(num);
				if (userData.IsGuest() || userData2.IsGuest())
				{
					continue;
				}
				string userName = userData2.Detail.UserName;
				foreach (UserRival userRival in userData.UserRivalList)
				{
					if (userRival.RivalID == userData2.Detail.UserID && userName != userRival.RivalName)
					{
						userRival.RivalName = userName;
					}
				}
			}
		}

		public override void OnStart()
		{
			if (Singleton<MAI2System.SystemConfig>.Instance.config.IsAutoPlay)
			{
				Singleton<UserDataManager>.Instance.GetUserData(0).Option.OptionKind = DB.OptionKindID.Custom;
				UnityEngine.Debug.Log("[SDGBDEBUG] AutoPlay force OptionKind=Custom");
			}
			// Hide entry OperationInformation in MusicSelect
			for (int i = 0; i < 2; i++)
			{
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 40000, i, Monitor.Common.OperationInformationController.InformationType.Hide));
			}
			GameManager.IsCoinAcceptable = false;
			if (Manager.Party.Party.Party.Get() == null)
			{
				Manager.Party.Party.Party.CreateManager(new PartyLink.Party.InitParam());
			}
			for (int i = 2; i < 4; i++)
			{
				Singleton<UserDataManager>.Instance.GetUserData(i).Initialize();
				Singleton<UserDataManager>.Instance.SetDefault(i);
			}
			UpdateRivalName();
			_combineMusicDataList = new List<ReadOnlyCollection<CombineMusicSelectData>>();
			CategoryNameList = new List<string>();
			_genreSelectDataList = new List<GenreSelectData>[2];
			PlayingScoreID = 0;
			IsForceMusicBackConfirm = new bool[2];
			IsForceMusicBack = false;
			IsForceMusicBackPlayer = 0;
			ScoreType = ConstParameter.ScoreKind.Deluxe;
			IsConnectingMusic = false;
			RecruitData = null;
			JoinActive = false;
			RecruitActive = false;
			RecruitCancel = false;
			PrepareFinish = false;
			BackSetting = false;
			ConnectMusicAllDecide = false;
			IsConnectCategoryEnable = false;
			_connectNum = 0;
			_otherDifficulty = new MusicDifficultyID[2];
			_clientFinishDeploy = false;
			for (int j = 0; j < 2; j++)
			{
				_otherDifficulty[j] = MusicDifficultyID.Basic;
				IsForceMusicBackConfirm[j] = false;
			}
			Singleton<GhostManager>.Instance.UpdateGhost();
			Singleton<NotesListManager>.Instance.CreateScore();
			SortedDictionary<int, NotesWrapper> notesList = Singleton<NotesListManager>.Instance.GetNotesList();
			for (int k = 0; k < 2; k++)
			{
				_favouriteMusicList[k] = new List<int>();
				foreach (int newFavoriteMusic in Singleton<UserDataManager>.Instance.GetUserData(k).NewFavoriteMusicList)
				{
					_favouriteMusicList[k].Add(newFavoriteMusic);
				}
				_selectionMusicList[k] = new List<int>();
				int[] userSelectionMusic = Singleton<NetDataManager>.Instance.GetUserSelectionMusic(k);
				List<int> list = new List<int>();
				int[] array = userSelectionMusic;
				foreach (int num in array)
				{
					if (!list.Contains(num) && notesList.ContainsKey(num))
					{
						_ = notesList[num];
						int num2 = ((num < 10000) ? (num + 10000) : (num - 10000));
						NotesWrapper notesWrapper = null;
						if (Singleton<DataManager>.Instance.GetMusics().ContainsKey(num2) && notesList.ContainsKey(num2))
						{
							notesWrapper = notesList[num2];
						}
						_selectionMusicList[k].Add(num);
						list.Add(num);
						if (notesWrapper != null)
						{
							list.Add(num2);
						}
					}
				}
				_rateMusicList[k] = new List<Net.VO.Mai2.UserRecommendRateMusic>();
				Net.VO.Mai2.UserRecommendRateMusic[] userRateMusic = Singleton<NetDataManager>.Instance.GetUserRateMusic(k);
				List<Net.VO.Mai2.UserRecommendRateMusic> list2 = new List<Net.VO.Mai2.UserRecommendRateMusic>();
				UserMusicDetail[] musicDetailList = Singleton<NetDataManager>.Instance.GetNetUserData(k).MusicDetailList;
				Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
				UserMusicDetail[] array2 = musicDetailList;
				for (int l = 0; l < array2.Length; l++)
				{
					UserMusicDetail userMusicDetail = array2[l];
					dictionary.Add((int)(userMusicDetail.musicId * 10 + userMusicDetail.level), userMusicDetail.achievement);
				}
				Dictionary<int, UserScore>[] scoreDic = Singleton<UserDataManager>.Instance.GetUserData(k).ScoreDic;
				Net.VO.Mai2.UserRecommendRateMusic[] array3 = userRateMusic;
				for (int l = 0; l < array3.Length; l++)
				{
					Net.VO.Mai2.UserRecommendRateMusic item = array3[l];
					if (!notesList.ContainsKey(item.musicId))
					{
						continue;
					}
					uint value = 0u;
					dictionary.TryGetValue(item.musicId * 10 + item.level, out value);
					if (!notesList[item.musicId].IsPlayable || item.averageAchievement < 900000 || value >= item.averageAchievement)
					{
						continue;
					}
					uint num3 = 0u;
					UserScore value2 = null;
					scoreDic[item.level].TryGetValue(item.musicId, out value2);
					if (value2 != null)
					{
						num3 = value2.achivement;
					}
					bool flag = false;
					if (num3 < item.averageAchievement)
					{
						flag = true;
					}
					else
					{
						int num4 = (int)(GameManager.MusicTrackNumber - 1);
						for (int m = 0; m < num4; m++)
						{
							GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(k, m);
							uint num5 = (uint)GameManager.ConvAchiveDecimalToInt(gameScore.Achivement);
							if (gameScore.SessionInfo.musicId == item.musicId && gameScore.SessionInfo.difficulty == item.level && num3 == num5)
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						list2.Add(item);
					}
				}
				List<int> list3 = new List<int>();
				List<int> list4 = new List<int>();
				List<int> list5 = new List<int>();
				foreach (Net.VO.Mai2.UserRecommendRateMusic item2 in list2)
				{
					if (!list3.Contains(item2.musicId))
					{
						list3.Add(item2.musicId);
					}
					else
					{
						list4.Add(item2.musicId);
					}
				}
				foreach (int item3 in list4)
				{
					int num6 = 4;
					foreach (Net.VO.Mai2.UserRecommendRateMusic item4 in list2)
					{
						if (item3 == item4.musicId && item4.level < num6)
						{
							num6 = item4.level;
						}
					}
					list5.Add(num6);
				}
				foreach (Net.VO.Mai2.UserRecommendRateMusic item5 in list2)
				{
					int num7 = list4.IndexOf(item5.musicId);
					if (num7 < 0)
					{
						_rateMusicList[k].Add(item5);
						continue;
					}
					int num8 = list5[num7];
					if (item5.level == num8)
					{
						_rateMusicList[k].Add(item5);
					}
				}
			}
			_categoryMedalList = new List<CategoryData>[2];
			_isUseCharacterSelect = new bool[2];
			for (int n = 0; n < 2; n++)
			{
				_categoryMedalList[n] = new List<CategoryData>();
				_genreSelectDataList[n] = new List<GenreSelectData>();
			}
			List<CombineMusicSelectData> newCombineMusicList = new List<CombineMusicSelectData>();
			List<CombineMusicSelectData> combineRankingList = new List<CombineMusicSelectData>();
			List<CombineMusicSelectData> combineSpecialRomDataList = new List<CombineMusicSelectData>();
			List<CombineMusicSelectData> combineMaiListList = new List<CombineMusicSelectData>();
			List<CombineMusicSelectData> combineUtageList = new List<CombineMusicSelectData>();
			List<CombineMusicSelectData>[] combineFavouriteList = new List<CombineMusicSelectData>[2];
			List<CombineMusicSelectData>[] combineRatingList = new List<CombineMusicSelectData>[2];
			List<CombineMusicSelectData>[] combineBounsList = new List<CombineMusicSelectData>[2];
			List<CombineMusicSelectData>[] combineGhostList = new List<CombineMusicSelectData>[2];
			List<CombineMusicSelectData>[] combineMapTaskList = new List<CombineMusicSelectData>[2];
			List<CombineMusicSelectData>[] combineChallengeList = new List<CombineMusicSelectData>[2];
			List<CombineMusicSelectData>[] combineRecommendSelectList = new List<CombineMusicSelectData>[2];
			List<CombineMusicSelectData>[] combineRecommendRateList = new List<CombineMusicSelectData>[2];
			Dictionary<int, List<CombineMusicSelectData>> combineTournamentList = new Dictionary<int, List<CombineMusicSelectData>>();
			List<int> existTornamentIdList = new List<int>();
			for (int num9 = 0; num9 < 2; num9++)
			{
				combineFavouriteList[num9] = new List<CombineMusicSelectData>();
				combineRatingList[num9] = new List<CombineMusicSelectData>();
				combineBounsList[num9] = new List<CombineMusicSelectData>();
				combineGhostList[num9] = new List<CombineMusicSelectData>();
				combineMapTaskList[num9] = new List<CombineMusicSelectData>();
				combineChallengeList[num9] = new List<CombineMusicSelectData>();
				combineRecommendSelectList[num9] = new List<CombineMusicSelectData>();
				combineRecommendRateList[num9] = new List<CombineMusicSelectData>();
			}
			GameManager.CanUnlockUtageTotalJudgement(out _canUnlockUtage1P, out _canUnlockUtage2P);
			new SortedDictionary<int, List<CombineMusicSelectData>>();
			if (GameManager.IsCourseMode)
			{
				registerCourseMusic(ref newCombineMusicList, ref combineRankingList, ref combineSpecialRomDataList, ref combineMaiListList, ref combineUtageList, ref combineTournamentList, ref existTornamentIdList, ref combineFavouriteList, ref combineRatingList, ref combineBounsList, ref combineGhostList, ref combineMapTaskList, ref combineChallengeList, ref combineRecommendSelectList, ref combineRecommendRateList);
			}
			else if (Singleton<SpecialRomManager>.Instance.IsTornamentMode())
			{
				registerTornamentRomMusic(ref newCombineMusicList, ref combineRankingList, ref combineSpecialRomDataList, ref combineMaiListList, ref combineUtageList, ref combineTournamentList, ref existTornamentIdList, ref combineFavouriteList, ref combineRatingList, ref combineBounsList, ref combineGhostList, ref combineMapTaskList, ref combineChallengeList, ref combineRecommendSelectList, ref combineRecommendRateList);
			}
			else if (GameManager.IsKaleidxScopeMode)
			{
				registerKaleidxScopeMusic(ref newCombineMusicList, ref combineRankingList, ref combineSpecialRomDataList, ref combineMaiListList, ref combineUtageList, ref combineTournamentList, ref existTornamentIdList, ref combineFavouriteList, ref combineRatingList, ref combineBounsList, ref combineGhostList, ref combineMapTaskList, ref combineChallengeList, ref combineRecommendSelectList, ref combineRecommendRateList);
			}
			else
			{
				registerMusic(ref newCombineMusicList, ref combineRankingList, ref combineSpecialRomDataList, ref combineMaiListList, ref combineUtageList, ref combineTournamentList, ref existTornamentIdList, ref combineFavouriteList, ref combineRatingList, ref combineBounsList, ref combineGhostList, ref combineMapTaskList, ref combineChallengeList, ref combineRecommendSelectList, ref combineRecommendRateList);
			}
			CategoryTabSort(0);
			GameObject prefs = Resources.Load<GameObject>("Process/MusicSelect/MusicSelectProcess");
			MonitorArray = new MusicSelectMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<MusicSelectMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<MusicSelectMonitor>()
			};
			_musicSortSetting = GameManager.SortMusicSetting;
			_categorySortSetting = GameManager.SortCategorySetting;
			_playStatusSetting = GameManager.PlayStatusSetting;
			_beforeCategorySortSetting = _categorySortSetting;
			for (int num10 = 0; num10 < MonitorArray.Length; num10++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(num10).IsEntry)
				{
					SortDecidePlayer = num10;
					break;
				}
			}
			CurrentSelectMenu = new MenuType[MonitorArray.Length];
			CurrentDifficulty = new MusicDifficultyID[MonitorArray.Length];
			ScoreType = (ConstParameter.ScoreKind)GameManager.SelectScoreType;
			for (int num11 = 0; num11 < MonitorArray.Length; num11++)
			{
				CurrentDifficulty[num11] = (MusicDifficultyID)GameManager.SelectDifficultyID[num11];
				CurrentSelectMenu[num11] = MenuType.GameStart;
			}
			bool isForceChangeMusic = GameManager.IsForceChangeMusic;
			for (int num12 = 0; num12 < MonitorArray.Length; num12++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(num12);
				if (!userData.IsEntry)
				{
					continue;
				}
				if (GameManager.MusicTrackNumber == 1)
				{
					bool flag2 = false;
					UserData.UserIDType userType = userData.UserType;
					if (userType == UserData.UserIDType.Exist)
					{
						Manager.UserDatas.UserExtend extend = userData.Extend;
						GameManager.SelectDifficultyID[num12] = extend.SelectDifficultyID;
						GameManager.SelectMusicID[0] = extend.SelectMusicID;
						GameManager.SelectMusicID[1] = extend.SelectMusicID;
						GameManager.SelectScoreType = extend.SelectScoreType;
						flag2 = true;
					}
					if (flag2)
					{
						break;
					}
				}
				else
				{
					Manager.UserDatas.UserExtend extend2 = userData.Extend;
					GameManager.SelectDifficultyID[num12] = extend2.SelectDifficultyID;
					if (GameManager.SelectMusicID[num12] != extend2.SelectMusicID)
					{
						GameManager.SelectMusicID[0] = extend2.SelectMusicID;
						GameManager.SelectMusicID[1] = extend2.SelectMusicID;
						break;
					}
				}
			}
			IsLevelCategory = false;
			IsRankCategory = false;
			IsVersionCategory = false;
			IsScoreSort = false;
			if (GameManager.IsCourseMode || GameManager.IsKaleidxScopeMode)
			{
				_categorySortSetting = SortTabID.Version;
				IsVersionCategory = true;
			}
			OnSortChange(SortDecidePlayer);
			Dictionary<string, Sprite> dictionary2 = new Dictionary<string, Sprite>();
			Sprite[] array4 = Resources.LoadAll<Sprite>("Process/MusicSelect/Sprites/Option");
			foreach (Sprite sprite in array4)
			{
				dictionary2[sprite.name] = sprite;
			}
			_optionValueSprites = new ReadOnlyDictionary<string, Sprite>(dictionary2);
			dictionary2 = new Dictionary<string, Sprite>();
			array4 = Resources.LoadAll<Sprite>("Process/MusicSelect/Sprites/Sort");
			foreach (Sprite sprite2 in array4)
			{
				dictionary2[sprite2.name] = sprite2;
			}
			_sortValueSprites = new ReadOnlyDictionary<string, Sprite>(dictionary2);
			_subSequenceArray = new SequenceBase[MonitorArray.Length][];
			_currentPlayerSubSequence = new SubSequence[MonitorArray.Length];
			_beforePlayerSubSequence = new SubSequence[MonitorArray.Length];
			IsPreparationCompletes = new bool[MonitorArray.Length];
			DifficultySelectIndex = new int[MonitorArray.Length];
			for (int num13 = 0; num13 < MonitorArray.Length; num13++)
			{
				bool isEntry = Singleton<UserDataManager>.Instance.GetUserData(num13).IsEntry;
				MonitorArray[num13].SetOptionSummary(Singleton<UserDataManager>.Instance.GetUserData(num13).Option);
				IsPreparationCompletes[num13] = false;
				DifficultySelectIndex[num13] = -1;
				MonitorArray[num13].gameObject.name = "MusicSelectMonitor:" + num13;
				_isUseCharacterSelect[num13] = false;
				if (GameManager.IsCourseMode || GameManager.IsKaleidxScopeMode)
				{
					_currentPlayerSubSequence[num13] = SubSequence.Menu;
				}
				else if (GameManager.MusicTrackNumber == 1)
				{
					_currentPlayerSubSequence[num13] = SubSequence.Genre;
				}
				else
				{
					_currentPlayerSubSequence[num13] = SubSequence.Music;
				}
				_beforePlayerSubSequence[num13] = _currentPlayerSubSequence[num13];
				_subSequenceArray[num13] = new SequenceBase[8]
				{
					new MusicSelectSequence(num13, isEntry, this),
					new GenreSelectSequence(num13, isEntry, this),
					new SortSettingSequence(num13, isEntry, this, OnSortChange),
					new DifficultySelectSequence(num13, isEntry, this),
					new UtageDifficultySelectSequence(num13, isEntry, this),
					new MenuSelectSequence(num13, isEntry, this, OnGameStart),
					new OptionSelectSequence(num13, isEntry, this, Singleton<UserDataManager>.Instance.GetUserData(num13).Option),
					new CharacterSelectSequence(num13, isEntry, this)
				};
				for (int num14 = 0; num14 < _subSequenceArray[num13].Length; num14++)
				{
					_subSequenceArray[num13][num14].Initialize();
					_subSequenceArray[num13][num14].Next = Next;
					_subSequenceArray[num13][num14].SyncNext = SyncNext;
				}
				MonitorArray[num13].SetData(num13, this, container.assetManager, CurrentDifficulty[num13], isEntry);
				MonitorArray[num13].Initialize(num13, isEntry);
				bool flag3 = false;
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20010, num13, isEntry, flag3));
				if (isEntry)
				{
					Manager.UserDatas.UserDetail detail = Singleton<UserDataManager>.Instance.GetUserData(num13).Detail;
					Manager.UserDatas.UserOption option = Singleton<UserDataManager>.Instance.GetUserData(num13).Option;
					MessageUserInformationData messageUserInformationData = new MessageUserInformationData(num13, container.assetManager, detail, option.DispRate, isSubMonitor: true);
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20011, num13, messageUserInformationData));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30008, num13, option.SubmonitorAppeal));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30013, num13));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20030, num13, true));
					if (GameManager.IsEventMode || Singleton<UserDataManager>.Instance.GetUserData(num13).IsGuest())
					{
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50003, num13, 1));
					}
					else
					{
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50003, num13, detail.SelectMapID));
					}
				}
				else
				{
					IsPreparationCompletes[num13] = true;
				}
			}
			TrialPlayIndex = GameManager.TrialPlayIndex;
			CheckTrialInfo();
			Singleton<KaleidxScopeManager>.Instance.SetIsSpecialMusicTrack(Singleton<KaleidxScopeManager>.Instance.IsSpecialGate() && Singleton<KaleidxScopeManager>.Instance.IsLastTrack() && !Singleton<KaleidxScopeManager>.Instance.IsExTrack);
			if (!GameManager.IsFreedomMode && GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
			{
				for (int num15 = 0; num15 < MonitorArray.Length; num15++)
				{
					MechaManager.Jvs.SetPwmOutput((byte)num15, CommonScriptable.GetLedSetting().BillboardLastColor);
				}
			}
			if (GameManager.IsCourseMode)
			{
				CurrentCategorySelect = 0;
				CurrentMusicSelect = 0;
				int nextDifficultyId = Singleton<CourseManager>.Instance.GetNextDifficultyId();
				for (int num16 = 0; num16 < MonitorArray.Length; num16++)
				{
					CurrentDifficulty[num16] = (MusicDifficultyID)nextDifficultyId;
					DifficultySelectIndex[num16] = nextDifficultyId;
				}
				for (int num17 = 0; num17 < MonitorArray.Length; num17++)
				{
					SoundManager.StopBGM(num17);
				}
				ChangeBGM();
				for (int num18 = 0; num18 < MonitorArray.Length; num18++)
				{
					_subSequenceArray[num18][(int)_currentPlayerSubSequence[num18]].OnStartSequence();
				}
				return;
			}
			if (GameManager.IsKaleidxScopeMode)
			{
				CurrentCategorySelect = 0;
				CurrentMusicSelect = 0;
				for (int num19 = 0; num19 < MonitorArray.Length; num19++)
				{
					int nextDifficultyId2 = Singleton<KaleidxScopeManager>.Instance.GetNextDifficultyId(num19);
					CurrentDifficulty[num19] = (MusicDifficultyID)nextDifficultyId2;
					DifficultySelectIndex[num19] = nextDifficultyId2;
				}
				for (int num20 = 0; num20 < MonitorArray.Length; num20++)
				{
					SoundManager.StopBGM(num20);
				}
				if (!Singleton<KaleidxScopeManager>.Instance.IsViewSpecialAnimation())
				{
					ChangeBGM();
				}
				for (int num21 = 0; num21 < MonitorArray.Length; num21++)
				{
					_subSequenceArray[num21][(int)_currentPlayerSubSequence[num21]].OnStartSequence();
				}
				for (int num22 = 0; num22 < MonitorArray.Length; num22++)
				{
					if (MonitorArray[num22].IsActive())
					{
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, num22, false));
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50006, num22, true));
					}
				}
				if (!(bool)container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50010)))
				{
					HashSet<CommonProcess.MovieType> necessaryKaleidxScopeMovieSet = Singleton<KaleidxScopeManager>.Instance.GetNecessaryKaleidxScopeMovieSet(isTotalResult: false);
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50011, necessaryKaleidxScopeMovieSet));
				}
				return;
			}
			CurrentSortRootID = SortRootID.Tab;
			if (Singleton<SpecialRomManager>.Instance.IsTornamentMode())
			{
				GameManager.CategoryIndex = 300;
			}
			SetCategoryIndex(GameManager.CategoryIndex);
			CurrentMusicSelect = GameManager.MusicIndex;
			for (int num23 = 0; num23 < MonitorArray.Length; num23++)
			{
				if (!Singleton<UserDataManager>.Instance.GetUserData(num23).IsEntry)
				{
					continue;
				}
				if (IsMaiList())
				{
					SearchMusicIndex(isForceChangeMusic, num23);
				}
				else if ((IsSortEnableCategory() && !IsGhostFolder(0)) || isForceChangeMusic)
				{
					if (!(!SetSortIndexToExtraGenre(GameManager.SelectMusicID[num23], CategoryNameList[CurrentCategorySelect]) && isForceChangeMusic))
					{
						break;
					}
					bool flag4 = false;
					foreach (string categoryName in CategoryNameList)
					{
						if (!IsMaiList(categoryName) && SetSortIndexToExtraGenre(GameManager.SelectMusicID[num23], categoryName))
						{
							flag4 = true;
							break;
						}
					}
					if (!flag4 && isForceChangeMusic)
					{
						SearchMusicIndex(isForceChangeMusic, num23);
					}
				}
				else if (IsGhostFolder(0))
				{
					SetSortIndexToExtraGenre(GameManager.SelectMusicID[num23], CategoryNameList[CurrentCategorySelect]);
				}
				else if (!SetGenreSortIndex(CategoryNameList[CurrentCategorySelect]))
				{
					SearchMusicIndex(isForceChangeMusic, num23);
				}
				break;
			}
			GameManager.IsForceChangeMusic = false;
			if (GameManager.MusicTrackNumber == 1)
			{
				bool flag5 = false;
				for (int num24 = 0; num24 < MonitorArray.Length; num24++)
				{
					UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(num24);
					if (userData2.IsEntry && userData2.UserType == UserData.UserIDType.Exist)
					{
						flag5 = true;
						break;
					}
				}
				if (IsConnectionFolder() || !flag5)
				{
					SetCategoryIndex(1);
					CurrentMusicSelect = 0;
				}
			}
			if (Singleton<SpecialRomManager>.Instance.IsTornamentMode() && Singleton<SpecialRomManager>.Instance.IsSpecialTrack())
			{
				CurrentMusicSelect = 0;
			}
			for (int num25 = MonitorArray.Length - 1; num25 >= 0; num25--)
			{
				if (GameManager.EncountNewNpcGhost[num25])
				{
					SetGenreSortIndex(Singleton<DataManager>.Instance.GetMusicGenre(12).genreName);
					GameManager.EncountNewNpcGhost[num25] = false;
				}
			}
			if (GameManager.MusicTrackNumber != 1)
			{
				for (int num26 = 0; num26 < MonitorArray.Length; num26++)
				{
					SoundManager.StopBGM(num26);
				}
			}
			if (Singleton<SpecialRomManager>.Instance.IsSpecialStage())
			{
				for (int num27 = 0; num27 < MonitorArray.Length; num27++)
				{
					SoundManager.StopBGM(num27);
				}
			}
			for (int num28 = 0; num28 < 2; num28++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(num28).IsEntry)
				{
					MonitorArray[num28].SetCharacterSelectMessage(isActive: false, "選択中のちほーは\n変更できません");
				}
			}
			for (int num29 = 0; num29 < MonitorArray.Length; num29++)
			{
				_subSequenceArray[num29][(int)_currentPlayerSubSequence[num29]].OnStartSequence();
			}
			for (int num30 = 0; num30 < MonitorArray.Length; num30++)
			{
				FriendSeasonData friendSeasonData = GetFriendSeasonData(num30);
				int seasonNo = friendSeasonData.seasonNo;
				string openDate = friendSeasonData.startTime + "～" + friendSeasonData.endTime;
				int point = friendSeasonData.point;
				string pointReward = friendSeasonData.pointReward;
				MonitorArray[num30].SetSeasonPointRankingInfo(seasonNo, openDate, point, pointReward);
				int useTicketId = Singleton<TicketManager>.Instance.GetUseTicketId(num30);
				TicketData ticket = Singleton<DataManager>.Instance.GetTicket(useTicketId);
				int ticketKindManager = ticket?.ticketKind.id ?? (-1);
				int creditNum = ticket?.creditNum ?? (-1);
				int cardType = Singleton<UserDataManager>.Instance.GetUserData(num30).Detail.CardType;
				int selectMap = Singleton<UserDataManager>.Instance.GetUserData(num30).Detail.SelectMapID;
				bool isInfinity = Singleton<DataManager>.Instance.GetMapData(selectMap) != null && Singleton<DataManager>.Instance.GetMapData(selectMap).IsInfinity;
				int num31 = (int)(Singleton<UserDataManager>.Instance.GetUserData(num30).MapList.Find((UserMapData t) => t.ID == selectMap)?.Distance ?? 0);
				ReadOnlyCollection<MapTreasureExData> readOnlyCollection = Singleton<DataManager>.Instance.GetMapData(selectMap)?.TreasureExDatas;
				int num32 = -1;
				MapTreasureType mapTreasureType = MapTreasureType.Icon;
				int mapStock = Singleton<UserDataManager>.Instance.GetUserData(num30).Detail.MapStock;
				if (readOnlyCollection != null)
				{
					foreach (MapTreasureExData item6 in readOnlyCollection)
					{
						if (Singleton<DataManager>.Instance.GetMapTreasureData(item6.TreasureId.id) == null)
						{
							continue;
						}
						mapTreasureType = Singleton<DataManager>.Instance.GetMapTreasureData(item6.TreasureId.id).TreasureType;
						if (num31 == item6.Distance && !GameManager.PlayResultParams[num30].GetIsClearChallengeMusic())
						{
							if (mapTreasureType == MapTreasureType.MapTaskMusic || mapTreasureType == MapTreasureType.Challenge)
							{
								num32 = item6.Distance - num31;
								break;
							}
						}
						else if (num31 < item6.Distance)
						{
							int num33 = item6.Distance - num31;
							if (num32 == -1 || num32 > num33)
							{
								num32 = num33;
							}
						}
					}
				}
				bool isFreedomMode = GameManager.IsFreedomMode;
				num32 /= 1000;
				MonitorArray[num30].SetTicketData((TicketKind)ticketKindManager, creditNum, (Table)cardType, num32, mapTreasureType, isInfinity, isFreedomMode, mapStock);
			}
		}

		private void SetCategoryIndex(int categoryID)
		{
			int currentCategorySelect = _currentExtraCategoryCount;
			MusicGenreData musicGenre = Singleton<DataManager>.Instance.GetMusicGenre(categoryID);
			bool flag = IsTournamentFolderForCategoryID(categoryID);
			if (_categorySortSetting == SortTabID.Genre && !flag && musicGenre == null)
			{
				CurrentCategorySelect = currentCategorySelect;
				return;
			}
			if (GameManager.MusicTrackNumber == 1)
			{
				List<GenreSelectData>[] genreSelectDataList = _genreSelectDataList;
				foreach (List<GenreSelectData> list in genreSelectDataList)
				{
					for (int j = 0; j < list.Count; j++)
					{
						GenreSelectData genreSelectData = list[j];
						if (195 == genreSelectData.categoryID || 196 == genreSelectData.categoryID)
						{
							CurrentCategorySelect = j;
							return;
						}
					}
				}
			}
			int num = 0;
			for (int k = 0; k < 2; k++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(k).IsEntry)
				{
					num = k;
					break;
				}
			}
			string musicGenreName = ((musicGenre == null) ? "" : musicGenre.genreName);
			bool flag2 = isExtraFolder(flag, musicGenreName);
			int num2 = (flag2 ? categoryID : (categoryID % 1000));
			if (_categorySortSetting == SortTabID.Rank && !flag2)
			{
				SetSortIndexToMaiList(GameManager.SelectMusicID[num], GameManager.SelectDifficultyID[num]);
				return;
			}
			List<GenreSelectData> list2 = _genreSelectDataList[num];
			for (int l = 0; l < list2.Count; l++)
			{
				GenreSelectData genreSelectData2 = list2[l];
				if (num2 == genreSelectData2.categoryID && flag2 == genreSelectData2.isExtra)
				{
					currentCategorySelect = l;
					break;
				}
			}
			CurrentCategorySelect = currentCategorySelect;
		}

		private bool isExtraFolder(bool isTournament, string musicGenreName)
		{
			bool flag = false;
			if (isTournament)
			{
				return true;
			}
			return (_categorySortSetting == SortTabID.Genre) ? (!IsMaiList(musicGenreName)) : (GameManager.CategoryIndex < 1000);
		}

		private int GetSelectCategoryID()
		{
			GenreSelectData genreSelectData = _genreSelectDataList[0][CurrentCategorySelect];
			if (!genreSelectData.isExtra)
			{
				return genreSelectData.categoryID + (int)CategorySortSetting * 1000;
			}
			return genreSelectData.categoryID;
		}

		private void SearchMusicIndex(bool isForceChangeMusic, int i)
		{
			if (!SetSortIndexToMaiList(GameManager.SelectMusicID[i], GameManager.SelectDifficultyID[i]) && isForceChangeMusic && !SetSortIndexToExtraGenre(GameManager.SelectMusicID[i], Singleton<DataManager>.Instance.GetMusicGenre(196).genreName) && !SetSortIndexToExtraGenre(GameManager.SelectMusicID[i], Singleton<DataManager>.Instance.GetMusicGenre(195).genreName))
			{
				SetSortIndexToExtraGenre(GameManager.SelectMusicID[i], Singleton<DataManager>.Instance.GetMusicGenre(12).genreName);
			}
		}

		public void InputGenreSelectData(ReadOnlyCollection<CombineMusicSelectData> combineList, int categoryID, bool isExtra = false, int insert = -1)
		{
			for (int i = 0; i < 2; i++)
			{
				GenreSelectData genreSelectData = new GenreSelectData();
				foreach (CombineMusicSelectData combine in combineList)
				{
					if (combine.isRandomScore)
					{
						continue;
					}
					genreSelectData.totalMusicNum++;
					genreSelectData.categoryID = categoryID;
					genreSelectData.isExtra = isExtra;
					genreSelectData.isTournament = IsTournamentFolderForCategoryID(categoryID);
					Dictionary<int, UserScore>[] scoreDic = Singleton<UserDataManager>.Instance.GetUserData(i).ScoreDic;
					int iD = combine.GetID(ScoreType);
					int num = 0;
					if (!isExtra && _categorySortSetting == SortTabID.Level)
					{
						if (!combine.isRandomScore)
						{
							num = combine.musicSelectData[(int)ScoreType].Difficulty;
						}
					}
					else if ((!isExtra || (categoryID != Singleton<DataManager>.Instance.GetMusicGenre(12).GetID() && categoryID != Singleton<DataManager>.Instance.GetMusicGenre(4).GetID() && categoryID != Singleton<DataManager>.Instance.GetMusicGenre(14).GetID() && categoryID != Singleton<DataManager>.Instance.GetMusicGenre(197).GetID())) && categoryID != Singleton<DataManager>.Instance.GetMusicGenre(300).GetID())
					{
						num = ((CurrentDifficulty == null) ? GameManager.SelectDifficultyID[i] : ((int)CurrentDifficulty[i]));
					}
					else if (!combine.isRandomScore)
					{
						num = combine.musicSelectData[(int)ScoreType].Difficulty;
					}
					if (num == 4 && !IsRemasterEnableForMusicID(iD))
					{
						num = 3;
					}
					if (categoryID == Singleton<DataManager>.Instance.GetMusicGenre(107).GetID())
					{
						num = 0;
					}
					UserScore value = null;
					scoreDic[num].TryGetValue(iD, out value);
					if (value != null)
					{
						bool utageDoublePlayerScore = combine.musicSelectData[(int)ScoreType].MusicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
						MusicClearrankID clearRank = GameManager.GetClearRank((int)value.achivement, utageDoublePlayerScore);
						genreSelectData.InputCombo(value.combo);
						genreSelectData.InputSync(value.sync);
						genreSelectData.InputRank(clearRank);
						genreSelectData.InputAchivement(value.achivement);
						int num2 = combine.musicSelectData[(int)ScoreType].ScoreData[num].maxNotes * 3;
						int percent = 0;
						if (num2 > 0)
						{
							percent = (int)(value.deluxscore * 100) / num2;
						}
						DeluxcorerankrateID deluxcoreRank = GameManager.GetDeluxcoreRank(percent);
						genreSelectData.InputDxScore(deluxcoreRank);
					}
				}
				if (insert != -1)
				{
					_genreSelectDataList[i].Insert(insert, genreSelectData);
				}
				else
				{
					_genreSelectDataList[i].Add(genreSelectData);
				}
			}
		}

		private void InitalizeMusicData(ref List<CombineMusicSelectData> newCombineMusicList, ref List<CombineMusicSelectData> combineRankingList, ref List<CombineMusicSelectData> combineSpecialRomDataList, ref List<CombineMusicSelectData> combineMaiListList, ref List<CombineMusicSelectData> combineUtageList, ref Dictionary<int, List<CombineMusicSelectData>> combineTournamentList, ref List<int> existTornamentIdList, ref List<CombineMusicSelectData>[] combineFavouriteList, ref List<CombineMusicSelectData>[] combineRatingList, ref List<CombineMusicSelectData>[] combineBounsList, ref List<CombineMusicSelectData>[] combineGhostList, ref List<CombineMusicSelectData>[] combineMapTaskList, ref List<CombineMusicSelectData>[] combineChallengeList, ref List<CombineMusicSelectData>[] combineRecommendSelectList, ref List<CombineMusicSelectData>[] combineRecommendRateList)
		{
			_connectCombineMusicDataList = new List<CombineMusicSelectData>();
			if (!GameManager.IsFreedomMode && !GameManager.IsCourseMode && !GameManager.IsKaleidxScopeMode)
			{
				SetConnectData();
			}
			_newCombineMusicDataList = new ReadOnlyCollection<CombineMusicSelectData>(newCombineMusicList);
			_combineRankingDataList = new ReadOnlyCollection<CombineMusicSelectData>(combineRankingList);
			_combineSpecialRomDataList = new ReadOnlyCollection<CombineMusicSelectData>(combineSpecialRomDataList);
			_combineTournamentDataListList = new Dictionary<int, ReadOnlyCollection<CombineMusicSelectData>>();
			if (!GameManager.IsCourseMode && !GameManager.IsKaleidxScopeMode && !Singleton<SpecialRomManager>.Instance.IsTornamentMode())
			{
				int num = 0;
				foreach (KeyValuePair<int, List<CombineMusicSelectData>> combineTournament in combineTournamentList)
				{
					if (num < existTornamentIdList.Count)
					{
						_combineTournamentDataListList.Add(combineTournament.Key, new ReadOnlyCollection<CombineMusicSelectData>(combineTournament.Value));
					}
					num++;
				}
			}
			_combineFavouriteDataList = new ReadOnlyCollection<CombineMusicSelectData>[2];
			_combineRatingDataList = new ReadOnlyCollection<CombineMusicSelectData>[2];
			_combineBonusDataList = new ReadOnlyCollection<CombineMusicSelectData>[2];
			_combineGhostDataList = new ReadOnlyCollection<CombineMusicSelectData>[2];
			_combineMapTaskDataList = new ReadOnlyCollection<CombineMusicSelectData>[2];
			_combineChallengeDataList = new ReadOnlyCollection<CombineMusicSelectData>[2];
			_combineRecommendSelectDataList = new ReadOnlyCollection<CombineMusicSelectData>[2];
			_combineRecommendRateDataList = new ReadOnlyCollection<CombineMusicSelectData>[2];
			for (int i = 0; i < 2; i++)
			{
				_combineFavouriteDataList[i] = new ReadOnlyCollection<CombineMusicSelectData>(combineFavouriteList[i]);
				_combineRatingDataList[i] = new ReadOnlyCollection<CombineMusicSelectData>(combineRatingList[i]);
				_combineBonusDataList[i] = new ReadOnlyCollection<CombineMusicSelectData>(combineBounsList[i]);
				_combineGhostDataList[i] = new ReadOnlyCollection<CombineMusicSelectData>(combineGhostList[i]);
				_combineMapTaskDataList[i] = new ReadOnlyCollection<CombineMusicSelectData>(combineMapTaskList[i]);
				_combineChallengeDataList[i] = new ReadOnlyCollection<CombineMusicSelectData>(combineChallengeList[i]);
				_combineRecommendSelectDataList[i] = new ReadOnlyCollection<CombineMusicSelectData>(combineRecommendSelectList[i]);
				_combineRecommendRateDataList[i] = new ReadOnlyCollection<CombineMusicSelectData>(combineRecommendRateList[i]);
			}
			_combineMaiListDataList = new ReadOnlyCollection<CombineMusicSelectData>(combineMaiListList);
			_combineUtageDataList = new ReadOnlyCollection<CombineMusicSelectData>(combineUtageList);
		}

		private void registerMusic(ref List<CombineMusicSelectData> newCombineMusicList, ref List<CombineMusicSelectData> combineRankingList, ref List<CombineMusicSelectData> combineSpecialRomDataList, ref List<CombineMusicSelectData> combineMaiListList, ref List<CombineMusicSelectData> combineUtageList, ref Dictionary<int, List<CombineMusicSelectData>> combineTournamentList, ref List<int> existTornamentIdList, ref List<CombineMusicSelectData>[] combineFavouriteList, ref List<CombineMusicSelectData>[] combineRatingList, ref List<CombineMusicSelectData>[] combineBounsList, ref List<CombineMusicSelectData>[] combineGhostList, ref List<CombineMusicSelectData>[] combineMapTaskList, ref List<CombineMusicSelectData>[] combineChallengeList, ref List<CombineMusicSelectData>[] combineRecommendSelectList, ref List<CombineMusicSelectData>[] combineRecommendRateList)
		{
			HashSet<int> hashSet = new HashSet<int>();
			bool flag = false;
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData.IsEntry && !userData.IsGuest())
				{
					flag = true;
				}
			}
			foreach (KeyValuePair<int, MusicData> music2 in Singleton<DataManager>.Instance.GetMusics())
			{
				int id = music2.Value.name.id;
				int inputMusicId = -1;
				if (!Singleton<DataManager>.Instance.GetMusics().ContainsKey(id))
				{
					continue;
				}
				MusicData music = Singleton<DataManager>.Instance.GetMusic(id);
				_ = music.genreName.id;
				if (!Singleton<NotesListManager>.Instance.GetNotesList().ContainsKey(id))
				{
					continue;
				}
				NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[id];
				int key = ((id < 10000) ? (id + 10000) : (id - 10000));
				NotesWrapper notesWrapper2 = null;
				if (Singleton<DataManager>.Instance.GetMusics().ContainsKey(key) && Singleton<NotesListManager>.Instance.GetNotesList().ContainsKey(key))
				{
					notesWrapper2 = Singleton<NotesListManager>.Instance.GetNotesList()[key];
				}
				NotesWrapper notesWrapper3 = ((id < 10000) ? notesWrapper : notesWrapper2);
				NotesWrapper notesWrapper4 = ((id >= 10000) ? notesWrapper : notesWrapper2);
				bool jumpOtherCategoryStandard = false;
				bool jumpOtherCategoryStandard2 = false;
				MusicDifficultyID musicDifficultyID = MusicDifficultyID.Invalid;
				if (notesWrapper3 != null)
				{
					jumpOtherCategoryStandard = notesWrapper3.IsPlayable;
					int num = 0;
					for (int j = 0; j < 2; j++)
					{
						num += notesWrapper3.BossGhost[j].Count;
						num += notesWrapper3.ReliefGhost[j].Count;
						num += notesWrapper3.VsGhost[j].Count;
						num += notesWrapper3.MapGhost[j].Count;
						if (musicDifficultyID == MusicDifficultyID.Invalid)
						{
							if (notesWrapper3.BossGhost[j].Count != 0)
							{
								musicDifficultyID = notesWrapper3.BossGhost[j][0].Difficulty;
							}
							else if (notesWrapper3.ReliefGhost[j].Count != 0)
							{
								musicDifficultyID = notesWrapper3.ReliefGhost[j][0].Difficulty;
							}
							else if (notesWrapper3.VsGhost[j].Count != 0)
							{
								musicDifficultyID = notesWrapper3.VsGhost[j][0].Difficulty;
							}
							else if (notesWrapper3.MapGhost[j].Count != 0)
							{
								musicDifficultyID = notesWrapper3.MapGhost[j][0].Difficulty;
							}
						}
					}
					jumpOtherCategoryStandard2 = num != 0;
				}
				bool jumpOtherCategoryDeluxe = false;
				bool jumpOtherCategoryDeluxe2 = false;
				MusicDifficultyID musicDifficultyID2 = MusicDifficultyID.Invalid;
				if (notesWrapper4 != null)
				{
					jumpOtherCategoryDeluxe = notesWrapper4.IsPlayable;
					int num2 = 0;
					for (int k = 0; k < 2; k++)
					{
						num2 += notesWrapper4.BossGhost[k].Count;
						num2 += notesWrapper4.ReliefGhost[k].Count;
						num2 += notesWrapper4.VsGhost[k].Count;
						num2 += notesWrapper4.MapGhost[k].Count;
						if (musicDifficultyID2 == MusicDifficultyID.Invalid)
						{
							if (notesWrapper4.BossGhost[k].Count != 0)
							{
								musicDifficultyID2 = notesWrapper4.BossGhost[k][0].Difficulty;
							}
							else if (notesWrapper4.ReliefGhost[k].Count != 0)
							{
								musicDifficultyID2 = notesWrapper4.ReliefGhost[k][0].Difficulty;
							}
							else if (notesWrapper4.VsGhost[k].Count != 0)
							{
								musicDifficultyID2 = notesWrapper4.VsGhost[k][0].Difficulty;
							}
							else if (notesWrapper4.MapGhost[k].Count != 0)
							{
								musicDifficultyID2 = notesWrapper4.MapGhost[k][0].Difficulty;
							}
						}
					}
					jumpOtherCategoryDeluxe2 = num2 != 0;
				}
				bool flag2 = Singleton<DataManager>.Instance.IsLong(music.longMusic);
				if (notesWrapper.IsPlayable && !(GameManager.IsFreedomMode && flag2))
				{
					bool flag3 = id >= 100000;
					if (notesWrapper.IsNewMusic && !flag3 && !GameManager.IsEventMode)
					{
						MusicSelectDetailData musicSelectDetailData = new MusicSelectDetailData();
						musicSelectDetailData.musicId = id;
						musicSelectDetailData.difficultyId = 0;
						newCombineMusicList.Add(new CombineMusicSelectData(musicSelectDetailData, ref inputMusicId, isOtherTypeInput: false));
					}
					if (notesWrapper.Ranking > 0 && !flag3 && !GameManager.IsEventMode)
					{
						MusicSelectDetailData musicSelectDetailData2 = new MusicSelectDetailData();
						musicSelectDetailData2.musicId = id;
						musicSelectDetailData2.difficultyId = 0;
						combineRankingList.Add(new CombineMusicSelectData(musicSelectDetailData2, ref inputMusicId, isOtherTypeInput: false));
					}
					if (!GameManager.IsEventMode && flag && !flag3)
					{
						foreach (int scoreRanking in notesWrapper.ScoreRankings)
						{
							bool flag4 = false;
							int num3 = 0;
							foreach (int existTornamentId in existTornamentIdList)
							{
								if (scoreRanking == existTornamentId)
								{
									flag4 = true;
									break;
								}
								num3++;
							}
							if (!flag4)
							{
								combineTournamentList.Add(scoreRanking, new List<CombineMusicSelectData>());
								existTornamentIdList.Add(scoreRanking);
							}
							MusicSelectDetailData musicSelectDetailData3 = new MusicSelectDetailData();
							musicSelectDetailData3.musicId = id;
							musicSelectDetailData3.difficultyId = 0;
							combineTournamentList[scoreRanking].Add(new CombineMusicSelectData(musicSelectDetailData3, ref inputMusicId, isOtherTypeInput: false));
						}
					}
					bool flag5 = false;
					bool flag6 = false;
					for (int l = 0; l < 2; l++)
					{
						if (l < notesWrapper.IsMapBonus.Count && notesWrapper.IsMapBonus[l] && !flag3 && !hashSet.Contains(id) && !GameManager.IsEventMode && flag)
						{
							MusicSelectDetailData musicSelectDetailData4 = new MusicSelectDetailData();
							musicSelectDetailData4.musicId = id;
							musicSelectDetailData4.difficultyId = 0;
							combineBounsList[l].Add(new CombineMusicSelectData(musicSelectDetailData4, ref inputMusicId));
						}
						for (int m = 0; m <= 4; m++)
						{
							if (notesWrapper.IsRating[l][m] && !flag3 && !GameManager.IsEventMode && GameManager.IsCardOpenRating[l])
							{
								MusicSelectDetailData musicSelectDetailData5 = new MusicSelectDetailData();
								musicSelectDetailData5.musicId = id;
								musicSelectDetailData5.difficultyId = m;
								combineRatingList[l].Add(new CombineMusicSelectData(musicSelectDetailData5, l, ref inputMusicId, isOtherTypeInput: false));
							}
						}
						if (!GameManager.IsEventMode && flag && !flag3)
						{
							MusicSelectDetailData musicSelectDetailData6 = new MusicSelectDetailData();
							musicSelectDetailData6.musicId = id;
							musicSelectDetailData6.jumpOtherCategoryStandard = jumpOtherCategoryStandard;
							musicSelectDetailData6.jumpOtherCategoryDeluxe = jumpOtherCategoryDeluxe;
							foreach (GhostMatchData item in notesWrapper.BossGhost[l])
							{
								musicSelectDetailData6.difficultyId = (int)item.Difficulty;
								combineGhostList[l].Add(new CombineMusicSelectData(musicSelectDetailData6, item.Target, ref inputMusicId, isOtherTypeInput: false));
							}
							foreach (GhostMatchData item2 in notesWrapper.ReliefGhost[l])
							{
								musicSelectDetailData6.difficultyId = (int)item2.Difficulty;
								combineGhostList[l].Add(new CombineMusicSelectData(musicSelectDetailData6, item2.Target, ref inputMusicId, isOtherTypeInput: false));
							}
							foreach (GhostMatchData item3 in notesWrapper.VsGhost[l])
							{
								musicSelectDetailData6.difficultyId = (int)item3.Difficulty;
								combineGhostList[l].Add(new CombineMusicSelectData(musicSelectDetailData6, item3.Target, ref inputMusicId, isOtherTypeInput: false));
							}
							foreach (GhostMatchData item4 in notesWrapper.MapGhost[l])
							{
								musicSelectDetailData6.difficultyId = (int)item4.Difficulty;
								combineGhostList[l].Add(new CombineMusicSelectData(musicSelectDetailData6, item4.Target, ref inputMusicId, isOtherTypeInput: false));
							}
						}
						if (!GameManager.IsEventMode && flag && !flag3)
						{
							if (notesWrapper.IsMapTaskMusic[l] && !flag5)
							{
								MusicSelectDetailData musicSelectDetailData7 = new MusicSelectDetailData();
								musicSelectDetailData7.musicId = id;
								musicSelectDetailData7.difficultyId = 0;
								combineMapTaskList[l].Add(new CombineMusicSelectData(musicSelectDetailData7, l, ref inputMusicId, isOtherTypeInput: false));
								flag5 = true;
							}
							if (notesWrapper.ChallengeDetail[l].isEnable && !flag6)
							{
								MusicSelectDetailData musicSelectDetailData8 = new MusicSelectDetailData();
								musicSelectDetailData8.musicId = id;
								musicSelectDetailData8.difficultyId = 0;
								musicSelectDetailData8.startLife = notesWrapper.ChallengeDetail[l].startLife;
								musicSelectDetailData8.challengeUnlockDiff = (int)notesWrapper.ChallengeDetail[l].unlockDifficulty;
								musicSelectDetailData8.nextRelaxDay = notesWrapper.ChallengeDetail[l].nextRelaxDay;
								musicSelectDetailData8.infoEnable = notesWrapper.ChallengeDetail[l].infoEnable;
								musicSelectDetailData8.targetPlayer = l;
								combineChallengeList[l].Add(new CombineMusicSelectData(musicSelectDetailData8, l, ref inputMusicId, isOtherTypeInput: false));
								flag6 = true;
							}
						}
					}
					if (hashSet.Contains(id))
					{
						continue;
					}
					MusicSelectDetailData musicSelectDetailData9 = new MusicSelectDetailData();
					musicSelectDetailData9.musicId = id;
					musicSelectDetailData9.difficultyId = 0;
					musicSelectDetailData9.jumpOtherCategoryStandard = jumpOtherCategoryStandard2;
					musicSelectDetailData9.jumpOtherCategoryDeluxe = jumpOtherCategoryDeluxe2;
					musicSelectDetailData9.jumpOtherCategoryLevelStd = musicDifficultyID;
					musicSelectDetailData9.jumpOtherCategoryLevelDx = musicDifficultyID2;
					if (id >= 100000)
					{
						bool flag7 = _canUnlockUtage1P == ConstParameter.ResultOfUnlockUtageJudgement.Lock && _canUnlockUtage2P == ConstParameter.ResultOfUnlockUtageJudgement.Lock;
						if (!GameManager.IsEventMode && !flag7)
						{
							combineUtageList.Add(new CombineMusicSelectData(musicSelectDetailData9, ref inputMusicId));
						}
					}
					else
					{
						combineMaiListList.Add(new CombineMusicSelectData(musicSelectDetailData9, ref inputMusicId));
					}
					if (inputMusicId != -1)
					{
						hashSet.Add(inputMusicId);
					}
					continue;
				}
				bool flag8 = false;
				bool flag9 = false;
				bool flag10 = id >= 100000;
				for (int n = 0; n < 2; n++)
				{
					if (!GameManager.IsEventMode && flag && !flag10)
					{
						MusicSelectDetailData musicSelectDetailData10 = new MusicSelectDetailData();
						musicSelectDetailData10.musicId = id;
						musicSelectDetailData10.difficultyId = 0;
						musicSelectDetailData10.jumpOtherCategoryStandard = jumpOtherCategoryStandard;
						musicSelectDetailData10.jumpOtherCategoryDeluxe = jumpOtherCategoryDeluxe;
						foreach (GhostMatchData item5 in notesWrapper.BossGhost[n])
						{
							musicSelectDetailData10.difficultyId = (int)item5.Difficulty;
							combineGhostList[n].Add(new CombineMusicSelectData(musicSelectDetailData10, item5.Target, ref inputMusicId, isOtherTypeInput: false));
						}
						foreach (GhostMatchData item6 in notesWrapper.ReliefGhost[n])
						{
							musicSelectDetailData10.difficultyId = (int)item6.Difficulty;
							combineGhostList[n].Add(new CombineMusicSelectData(musicSelectDetailData10, item6.Target, ref inputMusicId, isOtherTypeInput: false));
						}
						foreach (GhostMatchData item7 in notesWrapper.VsGhost[n])
						{
							musicSelectDetailData10.difficultyId = (int)item7.Difficulty;
							combineGhostList[n].Add(new CombineMusicSelectData(musicSelectDetailData10, item7.Target, ref inputMusicId, isOtherTypeInput: false));
						}
						foreach (GhostMatchData item8 in notesWrapper.MapGhost[n])
						{
							musicSelectDetailData10.difficultyId = (int)item8.Difficulty;
							combineGhostList[n].Add(new CombineMusicSelectData(musicSelectDetailData10, item8.Target, ref inputMusicId, isOtherTypeInput: false));
						}
					}
					if (!GameManager.IsEventMode && flag && !flag10)
					{
						if (notesWrapper.IsMapTaskMusic[n] && !flag8)
						{
							MusicSelectDetailData musicSelectDetailData11 = new MusicSelectDetailData();
							musicSelectDetailData11.musicId = id;
							musicSelectDetailData11.difficultyId = 0;
							combineMapTaskList[n].Add(new CombineMusicSelectData(musicSelectDetailData11, n, ref inputMusicId, isOtherTypeInput: false));
							flag8 = true;
						}
						if (notesWrapper.ChallengeDetail[n].isEnable && !flag9)
						{
							MusicSelectDetailData musicSelectDetailData12 = new MusicSelectDetailData();
							musicSelectDetailData12.musicId = id;
							musicSelectDetailData12.difficultyId = 0;
							musicSelectDetailData12.startLife = notesWrapper.ChallengeDetail[n].startLife;
							musicSelectDetailData12.challengeUnlockDiff = (int)notesWrapper.ChallengeDetail[n].unlockDifficulty;
							musicSelectDetailData12.nextRelaxDay = notesWrapper.ChallengeDetail[n].nextRelaxDay;
							musicSelectDetailData12.infoEnable = notesWrapper.ChallengeDetail[n].infoEnable;
							musicSelectDetailData12.targetPlayer = n;
							combineChallengeList[n].Add(new CombineMusicSelectData(musicSelectDetailData12, n, ref inputMusicId, isOtherTypeInput: false));
							flag9 = true;
						}
					}
				}
			}
			if (!GameManager.IsEventMode && flag)
			{
				SortedDictionary<int, NotesWrapper> notesList = Singleton<NotesListManager>.Instance.GetNotesList();
				for (int num4 = 0; num4 < 2; num4++)
				{
					int inputMusicId2 = -1;
					if (Singleton<UserDataManager>.Instance.GetUserData(num4).Detail.PlayCount >= 10)
					{
						foreach (int item9 in _selectionMusicList[num4])
						{
							if (notesList.ContainsKey(item9) && notesList[item9].IsPlayable && combineRecommendSelectList[num4].Count() < 15)
							{
								MusicSelectDetailData musicSelectDetailData13 = new MusicSelectDetailData();
								musicSelectDetailData13.musicId = item9;
								musicSelectDetailData13.difficultyId = 0;
								combineRecommendSelectList[num4].Add(new CombineMusicSelectData(musicSelectDetailData13, num4, ref inputMusicId2));
							}
						}
					}
					_ = Singleton<UserDataManager>.Instance.GetUserData(num4).ScoreDic;
					foreach (Net.VO.Mai2.UserRecommendRateMusic item10 in _rateMusicList[num4])
					{
						if (combineRecommendRateList[num4].Count() < 30)
						{
							MusicSelectDetailData musicSelectDetailData14 = new MusicSelectDetailData();
							musicSelectDetailData14.musicId = item10.musicId;
							musicSelectDetailData14.difficultyId = item10.level;
							combineRecommendRateList[num4].Add(new CombineMusicSelectData(musicSelectDetailData14, num4, ref inputMusicId2, isOtherTypeInput: false));
						}
					}
					foreach (int item11 in _favouriteMusicList[num4])
					{
						if (notesList.ContainsKey(item11) && notesList[item11].IsPlayable && combineFavouriteList[num4].Count() < 30)
						{
							MusicSelectDetailData musicSelectDetailData15 = new MusicSelectDetailData();
							musicSelectDetailData15.musicId = item11;
							musicSelectDetailData15.difficultyId = 0;
							combineFavouriteList[num4].Add(new CombineMusicSelectData(musicSelectDetailData15, num4, ref inputMusicId2));
						}
					}
				}
			}
			InitalizeMusicData(ref newCombineMusicList, ref combineRankingList, ref combineSpecialRomDataList, ref combineMaiListList, ref combineUtageList, ref combineTournamentList, ref existTornamentIdList, ref combineFavouriteList, ref combineRatingList, ref combineBounsList, ref combineGhostList, ref combineMapTaskList, ref combineChallengeList, ref combineRecommendSelectList, ref combineRecommendRateList);
		}

		private bool registerCourseMusic(ref List<CombineMusicSelectData> newCombineMusicList, ref List<CombineMusicSelectData> combineRankingList, ref List<CombineMusicSelectData> combineSpecialRomDataList, ref List<CombineMusicSelectData> combineMaiListList, ref List<CombineMusicSelectData> combineUtageList, ref Dictionary<int, List<CombineMusicSelectData>> combineTournamentList, ref List<int> existTornamentIdList, ref List<CombineMusicSelectData>[] combineFavouriteList, ref List<CombineMusicSelectData>[] combineRatingList, ref List<CombineMusicSelectData>[] combineBounsList, ref List<CombineMusicSelectData>[] combineGhostList, ref List<CombineMusicSelectData>[] combineMapTaskList, ref List<CombineMusicSelectData>[] combineChallengeList, ref List<CombineMusicSelectData>[] combineRecommendSelectList, ref List<CombineMusicSelectData>[] combineRecommendRateList)
		{
			int nextMusicId = Singleton<CourseManager>.Instance.GetNextMusicId();
			if (!Singleton<DataManager>.Instance.GetMusics().ContainsKey(nextMusicId))
			{
				return false;
			}
			if (nextMusicId >= 100000)
			{
				return false;
			}
			Singleton<DataManager>.Instance.GetMusic(nextMusicId);
			if (Singleton<NotesListManager>.Instance.GetNotesList().ContainsKey(nextMusicId))
			{
				_ = Singleton<NotesListManager>.Instance.GetNotesList()[nextMusicId];
				MusicSelectDetailData musicSelectDetailData = new MusicSelectDetailData();
				musicSelectDetailData.musicId = nextMusicId;
				musicSelectDetailData.difficultyId = 0;
				musicSelectDetailData.jumpOtherCategoryStandard = false;
				musicSelectDetailData.jumpOtherCategoryDeluxe = false;
				musicSelectDetailData.difficultyId = 0;
				combineMaiListList.Add(new CombineMusicSelectData(musicSelectDetailData, isOtherTypeInput: false));
				InitalizeMusicData(ref newCombineMusicList, ref combineRankingList, ref combineSpecialRomDataList, ref combineMaiListList, ref combineUtageList, ref combineTournamentList, ref existTornamentIdList, ref combineFavouriteList, ref combineRatingList, ref combineBounsList, ref combineGhostList, ref combineMapTaskList, ref combineChallengeList, ref combineRecommendSelectList, ref combineRecommendRateList);
				return true;
			}
			return false;
		}

		private bool registerKaleidxScopeMusic(ref List<CombineMusicSelectData> newCombineMusicList, ref List<CombineMusicSelectData> combineRankingList, ref List<CombineMusicSelectData> combineSpecialRomDataList, ref List<CombineMusicSelectData> combineMaiListList, ref List<CombineMusicSelectData> combineUtageList, ref Dictionary<int, List<CombineMusicSelectData>> combineTournamentList, ref List<int> existTornamentIdList, ref List<CombineMusicSelectData>[] combineFavouriteList, ref List<CombineMusicSelectData>[] combineRatingList, ref List<CombineMusicSelectData>[] combineBounsList, ref List<CombineMusicSelectData>[] combineGhostList, ref List<CombineMusicSelectData>[] combineMapTaskList, ref List<CombineMusicSelectData>[] combineChallengeList, ref List<CombineMusicSelectData>[] combineRecommendSelectList, ref List<CombineMusicSelectData>[] combineRecommendRateList)
		{
			int nextMusicId = Singleton<KaleidxScopeManager>.Instance.GetNextMusicId();
			if (!Singleton<DataManager>.Instance.GetMusics().ContainsKey(nextMusicId))
			{
				return false;
			}
			if (nextMusicId >= 100000)
			{
				return false;
			}
			if (Singleton<NotesListManager>.Instance.GetNotesList().ContainsKey(nextMusicId))
			{
				_ = Singleton<NotesListManager>.Instance.GetNotesList()[nextMusicId];
				MusicSelectDetailData musicSelectDetailData = new MusicSelectDetailData();
				musicSelectDetailData.musicId = nextMusicId;
				musicSelectDetailData.difficultyId = 0;
				musicSelectDetailData.jumpOtherCategoryStandard = false;
				musicSelectDetailData.jumpOtherCategoryDeluxe = false;
				musicSelectDetailData.difficultyId = 0;
				combineMaiListList.Add(new CombineMusicSelectData(musicSelectDetailData, isOtherTypeInput: false));
				InitalizeMusicData(ref newCombineMusicList, ref combineRankingList, ref combineSpecialRomDataList, ref combineMaiListList, ref combineUtageList, ref combineTournamentList, ref existTornamentIdList, ref combineFavouriteList, ref combineRatingList, ref combineBounsList, ref combineGhostList, ref combineMapTaskList, ref combineChallengeList, ref combineRecommendSelectList, ref combineRecommendRateList);
				return true;
			}
			return false;
		}

		private bool registerTornamentRomMusic(ref List<CombineMusicSelectData> newCombineMusicList, ref List<CombineMusicSelectData> combineRankingList, ref List<CombineMusicSelectData> combineSpecialRomDataList, ref List<CombineMusicSelectData> combineMaiListList, ref List<CombineMusicSelectData> combineUtageList, ref Dictionary<int, List<CombineMusicSelectData>> combineTournamentList, ref List<int> existTornamentIdList, ref List<CombineMusicSelectData>[] combineFavouriteList, ref List<CombineMusicSelectData>[] combineRatingList, ref List<CombineMusicSelectData>[] combineBounsList, ref List<CombineMusicSelectData>[] combineGhostList, ref List<CombineMusicSelectData>[] combineMapTaskList, ref List<CombineMusicSelectData>[] combineChallengeList, ref List<CombineMusicSelectData>[] combineRecommendSelectList, ref List<CombineMusicSelectData>[] combineRecommendRateList)
		{
			new HashSet<int>();
			foreach (int tournamentDisplayScore in Singleton<SpecialRomManager>.Instance.GetTournamentDisplayScoreList())
			{
				int num = tournamentDisplayScore / 100;
				int difficultyId = tournamentDisplayScore % 100;
				if (Singleton<DataManager>.Instance.GetMusics().ContainsKey(num))
				{
					if (num >= 100000)
					{
						return false;
					}
					Singleton<DataManager>.Instance.GetMusic(num);
					if (Singleton<NotesListManager>.Instance.GetNotesList().ContainsKey(num))
					{
						_ = Singleton<NotesListManager>.Instance.GetNotesList()[num];
						MusicSelectDetailData musicSelectDetailData = new MusicSelectDetailData();
						musicSelectDetailData.musicId = num;
						musicSelectDetailData.difficultyId = difficultyId;
						combineSpecialRomDataList.Add(new CombineMusicSelectData(musicSelectDetailData, isOtherTypeInput: false));
					}
				}
			}
			InitalizeMusicData(ref newCombineMusicList, ref combineRankingList, ref combineSpecialRomDataList, ref combineMaiListList, ref combineUtageList, ref combineTournamentList, ref existTornamentIdList, ref combineFavouriteList, ref combineRatingList, ref combineBounsList, ref combineGhostList, ref combineMapTaskList, ref combineChallengeList, ref combineRecommendSelectList, ref combineRecommendRateList);
			return true;
		}

		private static int GetFlagTrueCount(int data, int roopCount)
		{
			int num = 0;
			for (int i = 0; i < roopCount; i++)
			{
				if ((data & (1 << i)) > 0)
				{
					num++;
				}
			}
			return num;
		}

		public override void OnUpdate()
		{
			if (UnityEngine.Time.frameCount % 120 == 0) UnityEngine.Debug.Log("[SDGBDEBUG] MusicSelect seq=" + _mainSequence + " frame=" + _frameCount);
			if (Singleton<MAI2System.SystemConfig>.Instance.config.IsAutoPlay && UnityEngine.Time.unscaledTime >= _autoNext)
			{
				_autoNext = UnityEngine.Time.unscaledTime + 2f;
				InputManager.ButtonSetting autoButton = InputManager.ButtonSetting.Button04;
				if (_currentPlayerSubSequence[0] == SubSequence.Menu && CurrentSelectMenu[0] == MusicSelectProcess.MenuType.GameStart && _autoMenuStep == 0)
				{
					autoButton = InputManager.ButtonSetting.Button03;
					_autoMenuStep = 1;
				}
				else if (_currentPlayerSubSequence[0] == SubSequence.Menu && CurrentSelectMenu[0] == MusicSelectProcess.MenuType.Option && _autoMenuStep == 1)
				{
					autoButton = InputManager.ButtonSetting.Button04;
					_autoMenuStep = 2;
				}
				InputManager.SetButtonDown(0, autoButton);
				UnityEngine.Debug.Log("[SDGBDEBUG] Auto MusicSelect input seq=" + _mainSequence + " sub=" + _currentPlayerSubSequence[0] + " menu=" + CurrentSelectMenu[0] + " button=" + autoButton);
			}
			base.OnUpdate();
			switch (_mainSequence)
			{
			case MainSequence.Init:
			{
				bool flag = (bool)container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50007));
				bool flag2 = !GameManager.IsKaleidxScopeMode && _frameCount > 3;
				bool flag3 = GameManager.IsKaleidxScopeMode && _frameCount > 3 && flag;
				_frameCount++;
				if (flag3)
				{
					for (int m = 0; m < 2; m++)
					{
						UserData userData = Singleton<UserDataManager>.Instance.GetUserData(m);
						switch (Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData))
						{
						case KaleidxScopeManager.KaleidxScopePhase.Normal:
						case KaleidxScopeManager.KaleidxScopePhase.FoundCenterTower:
						case KaleidxScopeManager.KaleidxScopePhase.AllClear:
							container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50013, m, CommonProcess.MovieType.Kaleidx_01));
							container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50014, CommonProcess.MovieType.Kaleidx_01));
							break;
						case KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared:
						case KaleidxScopeManager.KaleidxScopePhase.AfterLoseEvent:
						case KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate:
						case KaleidxScopeManager.KaleidxScopePhase.ClearHopeGate:
						case KaleidxScopeManager.KaleidxScopePhase.LastBoss:
							container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50013, m, CommonProcess.MovieType.Kaleidx_02));
							container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50014, CommonProcess.MovieType.Kaleidx_02));
							break;
						default:
							container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50013, m, CommonProcess.MovieType.Kaleidx_01));
							container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50014, CommonProcess.MovieType.Kaleidx_01));
							break;
						}
					}
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50008));
				}
				if (!(flag2 || flag3))
				{
					break;
				}
				container.processManager.NotificationFadeIn(Singleton<KaleidxScopeManager>.Instance.IsViewSpecialAnimation());
				_frameCount = 0;
				if (GameManager.IsFreedomMode)
				{
					if (!GameManager.IsFreedomCountDown && GameManager.MusicTrackNumber == 1)
					{
						container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20004));
					}
				}
				else if (GameManager.IsCourseMode)
				{
					container.processManager.PrepareTimer(60, 0, isEntry: false, TimerCountUp);
				}
				else if (GameManager.IsKaleidxScopeMode)
				{
					container.processManager.PrepareTimer(60, 0, isEntry: false, TimerCountUp);
				}
				else
				{
					container.processManager.PrepareTimer(99, 0, isEntry: false, TimerCountUp);
				}
				_timeCounter = 0f;
				_mainSequence = MainSequence.Fade;
				if (!GameManager.IsFreedomMode && !GameManager.IsCourseMode && !GameManager.IsKaleidxScopeMode)
				{
					Manager.Party.Party.Party.Get().SelectMusic();
				}
				break;
			}
			case MainSequence.Fade:
				_timeCounter += GameManager.GetGameMSecAdd();
				if (_timeCounter >= 100f)
				{
					_timeCounter = 0f;
					MusicSelectMonitor[] monitorArray = MonitorArray;
					for (int i = 0; i < monitorArray.Length; i++)
					{
						monitorArray[i].Play();
					}
					_mainSequence = MainSequence.FirstStaging;
				}
				break;
			case MainSequence.FirstStaging:
			{
				for (int j = 0; j < MonitorArray.Length; j++)
				{
					MonitorArray[j].ViewUpdate();
				}
				_timeCounter += GameManager.GetGameMSecAdd();
				if (!(_timeCounter >= 1000f))
				{
					break;
				}
				if (GameManager.IsFreedomMode)
				{
					if (!GameManager.IsFreedomCountDown && GameManager.MusicTrackNumber == 1)
					{
						GameManager.StartFreedomModeTimer(GameManager.GetFreedomStartTime());
					}
					else
					{
						GameManager.PauseFreedomModeTimer(isPause: false);
						if (!GameManager.IsFreedomTimeUp)
						{
							container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20002, false));
						}
					}
					container.processManager.PrepareTimer(65535, 0, isEntry: false, null);
				}
				_timeCounter = 0f;
				_mainSequence = MainSequence.Update;
				break;
			}
			case MainSequence.Update:
			{
				if (!GameManager.IsFreedomMode && !GameManager.IsCourseMode && !GameManager.IsKaleidxScopeMode)
				{
					PartyExec();
				}
				CheckDifficultyBack();
				for (int k = 0; k < _subSequenceArray.Length && !_subSequenceArray[k][(int)_currentPlayerSubSequence[k]].Update(); k++)
				{
				}
				IsForceMusicBack = false;
				IsForceMusicBackPlayer = 0;
				for (int l = 0; l < MonitorArray.Length; l++)
				{
					MonitorArray[l].ViewUpdate();
				}
				if (_isShowCancelMessage)
				{
					if (_isHostWait)
					{
						_messageWaitTimer = 0f;
						_isShowCancelMessage = false;
					}
					else
					{
						_messageWaitTimer += GameManager.GetGameMSecAdd();
						if (_messageWaitTimer >= 3000f)
						{
							container.processManager.CloseWindow(0, WindowPositionID.Lower);
							container.processManager.CloseWindow(1, WindowPositionID.Lower);
							_messageWaitTimer = 0f;
							_isShowCancelMessage = false;
						}
					}
				}
				if ((GameManager.IsFreedomMode || GameManager.IsCourseMode || GameManager.IsKaleidxScopeMode) && PrepareFinish)
				{
					ConnectMusicAllDecide = true;
				}
				if (GameManager.IsFreedomMode && GameManager.GetFreedomModeMSec() <= 0)
				{
					TimerCountUp();
					_timeCounter = 0f;
				}
				break;
			}
			case MainSequence.ReleaseWait:
				if (_timeCounter >= 1000f)
				{
					_timeCounter = 0f;
					GameStart();
					_mainSequence = MainSequence.Release;
				}
				_timeCounter += GameManager.GetGameMSecAdd();
				break;
			case MainSequence.Release:
				break;
			}
		}

		private void CheckDifficultyBack()
		{
			for (int i = 0; i < _subSequenceArray.Length; i++)
			{
				if (!IsEntry(i) || (_currentPlayerSubSequence[i] != SubSequence.Difficulty && _currentPlayerSubSequence[i] != SubSequence.UtageDifficulty) || IsInputLocking(i))
				{
					continue;
				}
				if (!IsForceMusicBackConfirm[i])
				{
					if (!InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button05))
					{
						continue;
					}
					if (Manager.Party.Party.Party.Get().IsHost())
					{
						IsForceMusicBackConfirm[i] = true;
						SoundManager.PlaySE(Cue.SE_INFO_ATTENTION, i);
						SetInputLockInfo(i, 100f);
						CallMessage(i, WindowMessageID.MusicSelectCancelConfirmHost);
						MonitorArray[i].SetConnectCancelWarning();
						continue;
					}
					if (!Manager.Party.Party.Party.Get().IsClient())
					{
						IsForceMusicBackPlayer = i;
						IsForceMusicBack = true;
						IsForceMusicBackConfirm[0] = (IsForceMusicBackConfirm[1] = false);
						break;
					}
					IsForceMusicBackConfirm[i] = true;
					SoundManager.PlaySE(Cue.SE_INFO_ATTENTION, i);
					SetInputLockInfo(i, 100f);
					CallMessage(i, WindowMessageID.MusicSelectCancelConfirmClient);
					MonitorArray[i].SetConnectCancelWarning();
				}
				else if (InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button05))
				{
					IsForceMusicBackConfirm[0] = (IsForceMusicBackConfirm[1] = false);
					CloseWindow();
					MonitorArray[0].CloseConnectCancelWarning();
					MonitorArray[1].CloseConnectCancelWarning();
				}
				else if (InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
				{
					IsForceMusicBackPlayer = i;
					IsForceMusicBack = true;
					IsForceMusicBackConfirm[0] = (IsForceMusicBackConfirm[1] = false);
					CloseWindow();
					MonitorArray[0].CloseConnectCancelWarning();
					MonitorArray[1].CloseConnectCancelWarning();
				}
			}
		}

		public override void OnLateUpdate()
		{
		}

		public override void OnRelease()
		{
			if (MonitorArray != null)
			{
				for (int i = 0; i < MonitorArray.Length; i++)
				{
					SequenceBase[][] subSequenceArray = _subSequenceArray;
					if (((subSequenceArray != null) ? subSequenceArray[i] : null) != null)
					{
						SequenceBase[] array = _subSequenceArray[i];
						for (int j = 0; j < array.Length; j++)
						{
							array[j].OnRelease();
						}
					}
					if (MonitorArray[i] != null)
					{
						Object.Destroy(MonitorArray[i].gameObject);
					}
				}
			}
			if (_characterSelectProces != null)
			{
				container.processManager.ReleaseProcess(_characterSelectProces);
			}
		}

		private void TimerCountUp()
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			for (int i = 0; i < 2; i++)
			{
				if (MonitorArray[i].IsOpenMissionWindow())
				{
					MonitorArray[i].SetMissionWindowAnim("Out");
				}
				MonitorArray[i].SetActiveMissionWindowOpenButton(isActive: false);
				if (IsEntry(i))
				{
					switch (_currentPlayerSubSequence[i])
					{
					case SubSequence.Genre:
						flag = true;
						break;
					case SubSequence.SortSetting:
						flag2 = true;
						break;
					case SubSequence.Music:
						flag3 = true;
						break;
					case SubSequence.Difficulty:
						flag4 = true;
						break;
					case SubSequence.UtageDifficulty:
						flag5 = true;
						break;
					}
				}
			}
			if (flag || flag2)
			{
				if (PlayingScoreID != 0 && PlayingScoreID != 3)
				{
					int musicID = PlayingScoreID / 100;
					int difficultyID = PlayingScoreID % 100;
					if (IsMaiList())
					{
						SetSortIndexToMaiList(musicID, difficultyID);
					}
					else if (!SetSortIndexToExtraGenre(musicID, GetMusicCategoryNameFromGenreIndex(0)))
					{
						SetSortIndexToMaiList(musicID, difficultyID);
					}
				}
				else
				{
					CurrentMusicSelect = 0;
				}
			}
			if ((flag3 || flag2) && GetCombineMusic(0).isWaitConnectScore)
			{
				CurrentCategorySelect = 0;
				CurrentMusicSelect = 0;
			}
			if (flag4)
			{
				SetPlayableMusic(CurrentMusicSelect, CurrentCategorySelect, DifficultySelectIndex);
			}
			if (flag3 || flag || flag2)
			{
				CombineMusicSelectData combineMusic = GetCombineMusic(0);
				if (combineMusic.isRandomScore)
				{
					SetRandomIndex();
					combineMusic = GetCombineMusic(0);
				}
				MusicSelectData musicSelectData = combineMusic.musicSelectData[(int)ScoreType];
				for (int j = 0; j < 2; j++)
				{
					bool flag6 = IsLevelTab() || IsExtraFolder(0);
					DifficultySelectIndex[j] = (flag6 ? musicSelectData.Difficulty : ((int)CurrentDifficulty[j]));
				}
				if (IsUtageMusicFolder())
				{
					bool flag7 = _canUnlockUtage1P == ConstParameter.ResultOfUnlockUtageJudgement.Lock && _canUnlockUtage2P == ConstParameter.ResultOfUnlockUtageJudgement.Lock;
					if (flag7)
					{
						CurrentCategorySelect = _currentExtraCategoryCount;
						CurrentMusicSelect = 0;
						for (int k = 0; k < 2; k++)
						{
							DifficultySelectIndex[k] = (int)CurrentDifficulty[k];
						}
					}
					MusicSelectData music = GetMusic(0);
					bool flag8 = !flag7 && Singleton<UserDataManager>.Instance.IsSingleUser();
					bool flag9 = music.MusicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
					bool flag10 = GameManager.IsFinalTrack(GameManager.MusicTrackNumber);
					bool flag11 = Singleton<DataManager>.Instance.IsLong(music.MusicData.longMusic);
					if ((flag8 && flag9) || (flag10 && flag11))
					{
						bool flag12 = false;
						for (int l = 0; l < _combineMusicDataList[_utageInputListID].Count; l++)
						{
							int index = 0;
							UtagePlayStyle utagePlayStyle = _combineMusicDataList[_utageInputListID][l].musicSelectData[index].MusicData.utagePlayStyle;
							int longMusic = _combineMusicDataList[_utageInputListID][l].musicSelectData[index].MusicData.longMusic;
							if ((!flag8 || utagePlayStyle != UtagePlayStyle.DoublePlayerScore) && (!flag10 || !Singleton<DataManager>.Instance.IsLong(longMusic)))
							{
								CurrentMusicSelect = l;
								flag12 = true;
								break;
							}
						}
						if (!flag12)
						{
							CurrentCategorySelect = _currentExtraCategoryCount;
							CurrentMusicSelect = 0;
							SetPlayableMusic(CurrentMusicSelect, CurrentCategorySelect, DifficultySelectIndex);
						}
					}
				}
				else
				{
					SetPlayableMusic(CurrentMusicSelect, CurrentCategorySelect, DifficultySelectIndex);
				}
			}
			if ((flag3 || flag || flag2 || flag5) && IsUtageMusicFolder())
			{
				TrialPlayIndex = 0;
				CheckTrialInfo();
			}
			if ((flag3 || flag2) && IsConnectionFolder())
			{
				UserData[] array = new UserData[2]
				{
					new UserData(),
					new UserData()
				};
				for (int m = 0; m < 2; m++)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(m);
					array[m].SetEntry(userData.IsEntry);
					array[m].Detail.UserID = userData.Detail.UserID;
					array[m].Detail.UserName = userData.Detail.UserName;
					array[m].Detail.ViewIconID = userData.Detail.ViewIconID;
					UserData.UserIDType userType = ((TrialPlayIndex >= 1 && !userData.IsEntry) ? UserData.UserIDType.Trial : userData.UserType);
					array[m].UserType = userType;
				}
				MusicDifficultyID[] fumenDifs = new MusicDifficultyID[2]
				{
					CurrentDifficulty[0],
					CurrentDifficulty[1]
				};
				Manager.Party.Party.Party.Get().SelectMusic();
				if (!Manager.Party.Party.Party.Get().StartJoin(RecruitData.IpAddress, new MechaInfo(array, fumenDifs, GetCombineMusic(0).GetID(ScoreType))))
				{
					CurrentCategorySelect = 0;
					CurrentMusicSelect = 0;
					OnGameStart();
				}
				else
				{
					_isTimeUpConnect = true;
					ClientStartWait();
				}
			}
			else if (Manager.Party.Party.Party.Get().IsClient())
			{
				if (!_isHostWait)
				{
					Manager.Party.Party.Party.Get().FinishSetting();
					ChangeUserInfo();
					PrepareFinish = false;
					_isHostWait = true;
					CallMessage(WindowMessageID.MusicSelectWaitToHost);
					ClientStartWait();
				}
			}
			else if (Manager.Party.Party.Party.Get().IsHost())
			{
				if (IsActiveJoined())
				{
					ChangeUserInfo();
					if (IsClientFinishSetting())
					{
						Manager.Party.Party.Party.Get().GoToTrackStart();
					}
					else
					{
						Manager.Party.Party.Party.Get().GoToTrackStart();
					}
				}
				else
				{
					Manager.Party.Party.Party.Get().Wait();
				}
				ConnectMusicAllDecide = true;
				OnGameStart();
			}
			else
			{
				OnGameStart();
			}
		}

		private void ClientStartWait()
		{
			for (int i = 0; i < 2; i++)
			{
				if (IsEntry(i))
				{
					IsPreparationCompletes[i] = true;
					CurrentSelectMenu[i] = MenuType.GameStart;
					_subSequenceArray[i][(int)_currentPlayerSubSequence[i]].Reset();
					_beforePlayerSubSequence[i] = _currentPlayerSubSequence[i];
					_currentPlayerSubSequence[i] = SubSequence.Menu;
					MonitorArray[i].OnClientTimeOut();
				}
			}
		}

		private void GameStart()
		{
			if (GameManager.IsCourseMode)
			{
				container.processManager.AddProcess(new TrackStartProcess(container), 50);
				container.processManager.ReleaseProcess(this);
			}
			else if (GameManager.IsKaleidxScopeMode)
			{
				bool isDiffUp = false;
				if (Singleton<KaleidxScopeManager>.Instance.IsWatchLastBossMovie(out isDiffUp))
				{
					if (isDiffUp)
					{
						for (int i = 0; i < 2; i++)
						{
							if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
							{
								GameManager.SelectDifficultyID[i] = 4;
							}
						}
					}
					Singleton<KaleidxScopeManager>.Instance.SetWatchLastBossMovie();
					container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new MovieTrackStartProcess(container), releaseCustomMaterial: false), 50);
				}
				else
				{
					container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new TrackStartProcess(container), releaseCustomMaterial: false), 50);
				}
			}
			else if (Singleton<SpecialRomManager>.Instance.IsSpecialMovie())
			{
				container.processManager.AddProcess(new FadeProcess(container, this, new MovieTrackStartProcess(container), releaseCustomMaterial: false), 50);
			}
			else
			{
				container.processManager.AddProcess(new FadeProcess(container, this, new TrackStartProcess(container), releaseCustomMaterial: false), 50);
			}
			SoundManager.PreviewEnd();
			SoundManager.StopBGM(2);
		}

		private void OnGameStart()
		{
			if (_mainSequence == MainSequence.ReleaseWait)
			{
				return;
			}
			_mainSequence = MainSequence.ReleaseWait;
			container.processManager.ClearTimeoutAction();
			NotificationCharacterSelectProcess();
			SoundManager.StopBGM(2);
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, 60));
			container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 45001, false));
			for (int i = 0; i < MonitorArray.Length; i++)
			{
				_subSequenceArray[i][(int)_currentPlayerSubSequence[i]].OnGameStart();
				MonitorArray[i].OnGameStart();
				SoundManager.PreviewEnd();
				SoundManager.PlaySE(Cue.SE_TRACK_START_BUTTON, i);
			}
			CombineMusicSelectData combineMusic = GetCombineMusic(0);
			if (combineMusic.musicSelectData == null || combineMusic.GetID(ScoreType) == 2 || combineMusic.GetID(ScoreType) == 3)
			{
				CurrentMusicSelect = 0;
				CurrentCategorySelect = 0;
				combineMusic = GetCombineMusic(0);
			}
			if (IsUtageMusicFolder())
			{
				GameManager.BackupUserOption();
				GameManager.OverWriteUserOption(combineMusic.msDetailData.musicId);
			}
			MusicSelectData musicSelectData = combineMusic.musicSelectData[(int)ScoreType];
			int num = 0;
			if (IsGhostFolder(0) || IsRecommendRateFolder(0))
			{
				num = musicSelectData.Difficulty;
			}
			bool[] array = IsPlayableMusic(combineMusic.GetID(ScoreType));
			if (!IsConnectionFolder())
			{
				for (int j = 0; j < 2; j++)
				{
					if (IsGhostFolder(0))
					{
						array[0] = true;
						array[1] = true;
						array[2] = true;
					}
					if (DifficultySelectIndex[j] == -1)
					{
						DifficultySelectIndex[j] = 0;
					}
					if (array[DifficultySelectIndex[j]] || DifficultySelectIndex[j] <= num)
					{
						continue;
					}
					for (int num2 = array.Length - 1; num2 >= 0; num2--)
					{
						if (array[num2] || num2 <= 2 || num2 <= num)
						{
							DifficultySelectIndex[j] = num2;
							break;
						}
					}
				}
			}
			else
			{
				for (int k = 0; k < 2; k++)
				{
					if (DifficultySelectIndex[k] == -1)
					{
						DifficultySelectIndex[k] = 0;
					}
					if (DifficultySelectIndex[k] < 3 || array[DifficultySelectIndex[k]])
					{
						continue;
					}
					for (int num3 = array.Length - 1; num3 >= 0; num3--)
					{
						if (array[num3] || num3 <= 2)
						{
							DifficultySelectIndex[k] = num3;
							break;
						}
					}
				}
			}
			GameManager.SelectMusicID[0] = combineMusic.GetID(ScoreType);
			GameManager.SelectMusicID[1] = GameManager.SelectMusicID[0];
			_ = Singleton<NotesListManager>.Instance.GetNotesList()[combineMusic.GetID(ScoreType)];
			if (Singleton<SpecialRomManager>.Instance.IsTornamentMode() && Singleton<SpecialRomManager>.Instance.IsSpecialStage())
			{
				DifficultySelectIndex[0] = GetRealDifficultyId(0, DifficultySelectIndex[0]);
				DifficultySelectIndex[1] = GetRealDifficultyId(1, DifficultySelectIndex[1]);
			}
			GameManager.SelectDifficultyID[0] = DifficultySelectIndex[0];
			GameManager.SelectDifficultyID[1] = DifficultySelectIndex[1];
			if (IsGhostFolder(0))
			{
				int difficulty = combineMusic.musicSelectData[(int)ScoreType].Difficulty;
				GhostManager.GhostTarget ghostTarget = combineMusic.musicSelectData[(int)ScoreType].GhostTarget;
				for (int l = 0; l < MonitorArray.Length; l++)
				{
					bool flag = Singleton<UserDataManager>.Instance.GetUserData(l).IsGuest();
					if (difficulty <= DifficultySelectIndex[l] && !flag)
					{
						GameManager.SelectGhostID[l] = ghostTarget;
					}
					else
					{
						GameManager.SelectGhostID[l] = GhostManager.GhostTarget.End;
					}
				}
				GameManager.SelectedDeleteGhostID = ghostTarget;
				if (GhostManager.GhostTarget.End != GameManager.SelectedDeleteGhostID)
				{
					Manager.UserDatas.UserGhost ghostToEnum = Singleton<GhostManager>.Instance.GetGhostToEnum(GameManager.SelectedDeleteGhostID);
					for (int m = 0; m < MonitorArray.Length; m++)
					{
						if (GhostManager.IsYourGhost(GameManager.SelectedDeleteGhostID, m))
						{
							if (ghostToEnum != null && ghostToEnum.Type == Manager.UserDatas.UserGhost.GhostType.MapNpc)
							{
								Singleton<UserDataManager>.Instance.GetUserData(m).Extend.ClearEncountMapNpc((int)ghostToEnum.Id);
								break;
							}
							if (ghostToEnum != null && ghostToEnum.Type == Manager.UserDatas.UserGhost.GhostType.Player)
							{
								Singleton<GhostManager>.Instance.VsGhostUsed(GameManager.SelectedDeleteGhostID, m);
								break;
							}
							if (ghostToEnum != null && ghostToEnum.Type == Manager.UserDatas.UserGhost.GhostType.Relief)
							{
								Singleton<GhostManager>.Instance.LegendReliefUsed(m);
								break;
							}
						}
					}
				}
			}
			GameManager.IsPerfectChallenge = IsChallengeFolder();
			if (!GameManager.IsCourseMode && !GameManager.IsKaleidxScopeMode)
			{
				GameManager.SortMusicSetting = _musicSortSetting;
				GameManager.SortCategorySetting = _categorySortSetting;
				GameManager.PlayStatusSetting = _playStatusSetting;
			}
			GameManager.CategoryIndex = GetSelectCategoryID();
			GameManager.MusicIndex = CurrentMusicSelect;
			GameManager.ExtraFlag = _extraSlotFlag;
			GameManager.SelectScoreType = (int)ScoreType;
			for (int n = 0; n < MonitorArray.Length; n++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(n);
				if (userData.IsEntry)
				{
					userData.Extend.SortMusicSetting = GameManager.SortMusicSetting;
					userData.Extend.SortCategorySetting = GameManager.SortCategorySetting;
					userData.Extend.PlayStatusSetting = GameManager.PlayStatusSetting;
					userData.Extend.CategoryIndex = GameManager.CategoryIndex;
					userData.Extend.MusicIndex = GameManager.MusicIndex;
					userData.Extend.ExtraFlag = GameManager.ExtraFlag;
					userData.Extend.SelectScoreType = GameManager.SelectScoreType;
					userData.Extend.SelectDifficultyID = GameManager.SelectDifficultyID[n];
					userData.Extend.SelectMusicID = GameManager.SelectMusicID[n];
				}
				SetSelectMusicRivalScoreData(n, GameManager.SelectMusicID[n], GameManager.SelectDifficultyID[n]);
				MonitorArray[n].SetActiveRivalData(isActive: false);
			}
			GameManager.IsTrialPlay = TrialPlayIndex >= 1;
			GameManager.TrialPlayIndex = TrialPlayIndex;
			GameManager.IsUtage = IsUtageMusicFolder();
			container.processManager.SetVisibleTimers(isVisible: false);
			container.processManager.IsTimeCounting(isTimeCount: false);
			GameManager.RandomSelect = RandomSelected;
			GameManager.IsLongMusic = musicSelectData.MusicData.longMusic == 1;
		}

		private void ExtraMusic(int player)
		{
			int num = 0;
			int num2 = 0;
			SortedList<int, List<CombineMusicSelectData>> sortedList = new SortedList<int, List<CombineMusicSelectData>>();
			List<CombineMusicSelectData> sortedList2 = new List<CombineMusicSelectData>();
			HashSet<int> hashSet = new HashSet<int>();
			foreach (CombineMusicSelectData combineUtageData in _combineUtageDataList)
			{
				if (!hashSet.Contains(combineUtageData.GetID(ScoreType)))
				{
					sortedList2.Add(combineUtageData);
					hashSet.Add(combineUtageData.GetID(ScoreType));
				}
			}
			if (sortedList2.Count > 0)
			{
				int id = Singleton<DataManager>.Instance.GetMusicGenre(107).name.id;
				SetSortList(player, id, ref sortedList2);
				sortedList[id] = new List<CombineMusicSelectData>(sortedList2);
				_extraSlotFlag |= 1 << num2++;
			}
			else
			{
				num2++;
			}
			List<CombineMusicSelectData> list = new List<CombineMusicSelectData>();
			for (int i = 0; i < 2; i++)
			{
				foreach (CombineMusicSelectData item in _combineMapTaskDataList[i])
				{
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				int id2 = Singleton<DataManager>.Instance.GetMusicGenre(195).name.id;
				sortedList[id2] = new List<CombineMusicSelectData>(list);
				_extraSlotFlag |= 1 << num2++;
			}
			else
			{
				num2++;
			}
			List<CombineMusicSelectData> list2 = new List<CombineMusicSelectData>();
			for (int j = 0; j < 2; j++)
			{
				foreach (CombineMusicSelectData item2 in _combineChallengeDataList[j])
				{
					list2.Add(item2);
				}
			}
			if (list2.Count > 0)
			{
				int id3 = Singleton<DataManager>.Instance.GetMusicGenre(196).name.id;
				sortedList[id3] = new List<CombineMusicSelectData>(list2);
				_extraSlotFlag |= 1 << num2++;
			}
			else
			{
				num2++;
			}
			List<CombineMusicSelectData> sortedList3 = new List<CombineMusicSelectData>();
			HashSet<int> hashSet2 = new HashSet<int>();
			for (int k = 0; k < 2; k++)
			{
				foreach (CombineMusicSelectData item3 in _combineFavouriteDataList[k])
				{
					if (!hashSet2.Contains(item3.GetID(ScoreType)))
					{
						sortedList3.Add(item3);
						hashSet2.Add(item3.GetID(ScoreType));
					}
				}
			}
			if (sortedList3.Count > 0)
			{
				int id4 = Singleton<DataManager>.Instance.GetMusicGenre(5).name.id;
				SetSortList(player, id4, ref sortedList3);
				AddRandomData(ref sortedList3);
				sortedList[id4] = new List<CombineMusicSelectData>(sortedList3);
				_extraSlotFlag |= 1 << num2++;
			}
			else
			{
				num2++;
			}
			List<CombineMusicSelectData> sortedList4 = new List<CombineMusicSelectData>();
			HashSet<int> hashSet3 = new HashSet<int>();
			for (int l = 0; l < 2; l++)
			{
				foreach (CombineMusicSelectData item4 in _combineBonusDataList[l])
				{
					if (!hashSet3.Contains(item4.GetID(ScoreType)))
					{
						sortedList4.Add(item4);
						hashSet3.Add(item4.GetID(ScoreType));
					}
				}
			}
			if (sortedList4.Count > 0)
			{
				int id5 = Singleton<DataManager>.Instance.GetMusicGenre(10).name.id;
				SetSortList(player, id5, ref sortedList4);
				sortedList[id5] = new List<CombineMusicSelectData>(sortedList4);
				_extraSlotFlag |= 1 << num2++;
			}
			else
			{
				num2++;
			}
			List<CombineMusicSelectData> sortedList5 = new List<CombineMusicSelectData>();
			for (int m = 0; m < 2; m++)
			{
				foreach (CombineMusicSelectData item5 in _combineGhostDataList[m])
				{
					sortedList5.Add(item5);
				}
			}
			if (sortedList5.Count > 0)
			{
				int id6 = Singleton<DataManager>.Instance.GetMusicGenre(12).name.id;
				SetGhostSortList(player, ref sortedList5);
				sortedList[id6] = new List<CombineMusicSelectData>(sortedList5);
				_extraSlotFlag |= 1 << num2++;
			}
			else
			{
				num2++;
			}
			List<CombineMusicSelectData> sortedList6 = new List<CombineMusicSelectData>();
			for (int n = 0; n < 2; n++)
			{
				foreach (CombineMusicSelectData item6 in _combineRatingDataList[n])
				{
					sortedList6.Add(item6);
				}
			}
			if (sortedList6.Count > 0)
			{
				int id7 = Singleton<DataManager>.Instance.GetMusicGenre(14).name.id;
				SetSortList(player, id7, ref sortedList6, isRatingCategory: true);
				sortedList[id7] = new List<CombineMusicSelectData>(sortedList6);
				_extraSlotFlag |= 1 << num2++;
			}
			else
			{
				num2++;
			}
			List<CombineMusicSelectData> list3 = new List<CombineMusicSelectData>();
			for (int num3 = 0; num3 < 2; num3++)
			{
				foreach (CombineMusicSelectData item7 in _combineRecommendRateDataList[num3])
				{
					list3.Add(item7);
				}
			}
			if (list3.Count > 0)
			{
				int id8 = Singleton<DataManager>.Instance.GetMusicGenre(4).name.id;
				sortedList[id8] = new List<CombineMusicSelectData>(list3);
				_extraSlotFlag |= 1 << num2++;
			}
			else
			{
				num2++;
			}
			List<CombineMusicSelectData> sortedList7 = new List<CombineMusicSelectData>();
			HashSet<int> hashSet4 = new HashSet<int>();
			for (int num4 = 0; num4 < 2; num4++)
			{
				foreach (CombineMusicSelectData item8 in _combineRecommendSelectDataList[num4])
				{
					if (!hashSet4.Contains(item8.GetID(ScoreType)))
					{
						sortedList7.Add(item8);
						hashSet4.Add(item8.GetID(ScoreType));
					}
				}
			}
			if (sortedList7.Count > 0)
			{
				int id9 = Singleton<DataManager>.Instance.GetMusicGenre(3).name.id;
				SetDefaultSortList_new(player, ref sortedList7);
				sortedList[id9] = new List<CombineMusicSelectData>(sortedList7);
				_extraSlotFlag |= 1 << num2++;
			}
			else
			{
				num2++;
			}
			if (_combineRankingDataList.Count > 0)
			{
				List<CombineMusicSelectData> sortedList8 = new List<CombineMusicSelectData>();
				HashSet<int> hashSet5 = new HashSet<int>();
				foreach (CombineMusicSelectData combineRankingData in _combineRankingDataList)
				{
					if (!hashSet5.Contains(combineRankingData.GetID(ScoreType)))
					{
						sortedList8.Add(combineRankingData);
						hashSet5.Add(combineRankingData.GetID(ScoreType));
					}
				}
				if (sortedList8.Count > 0)
				{
					int id10 = Singleton<DataManager>.Instance.GetMusicGenre(2).name.id;
					SetSortList(player, id10, ref sortedList8);
					sortedList[id10] = new List<CombineMusicSelectData>(sortedList8);
					_extraSlotFlag |= 1 << num2++;
				}
			}
			else
			{
				num2++;
			}
			List<CombineMusicSelectData> sortedList9 = new List<CombineMusicSelectData>();
			HashSet<int> hashSet6 = new HashSet<int>();
			foreach (CombineMusicSelectData newCombineMusicData in _newCombineMusicDataList)
			{
				if (!hashSet6.Contains(newCombineMusicData.GetID(ScoreType)))
				{
					sortedList9.Add(newCombineMusicData);
					hashSet6.Add(newCombineMusicData.GetID(ScoreType));
				}
			}
			if (sortedList9.Count > 0)
			{
				int id11 = Singleton<DataManager>.Instance.GetMusicGenre(1).name.id;
				SetSortList(player, id11, ref sortedList9);
				sortedList[id11] = new List<CombineMusicSelectData>(sortedList9);
				_extraSlotFlag |= 1 << num2++;
			}
			else
			{
				num2++;
			}
			List<CombineMusicSelectData> list4 = new List<CombineMusicSelectData>();
			foreach (CombineMusicSelectData combineSpecialRomData in _combineSpecialRomDataList)
			{
				list4.Add(combineSpecialRomData);
			}
			if (list4.Count > 0)
			{
				int id12 = Singleton<DataManager>.Instance.GetMusicGenre(300).name.id;
				sortedList[id12] = new List<CombineMusicSelectData>(list4);
				_extraSlotFlag |= 1 << num2++;
			}
			else
			{
				num2++;
			}
			List<int> list5 = new List<int>();
			foreach (KeyValuePair<int, ReadOnlyCollection<CombineMusicSelectData>> combineTournamentDataList in _combineTournamentDataListList)
			{
				if (combineTournamentDataList.Value.Count > 0)
				{
					List<CombineMusicSelectData> sortedList10 = new List<CombineMusicSelectData>();
					HashSet<int> hashSet7 = new HashSet<int>();
					foreach (CombineMusicSelectData item9 in combineTournamentDataList.Value)
					{
						if (!hashSet7.Contains(item9.GetID(ScoreType)))
						{
							sortedList10.Add(item9);
							hashSet7.Add(item9.GetID(ScoreType));
						}
					}
					if (sortedList10.Count > 0)
					{
						int num5 = combineTournamentDataList.Key + 10000;
						SetSortList(player, num5, ref sortedList10);
						sortedList[num5] = new List<CombineMusicSelectData>(sortedList10);
						_extraSlotFlag |= 1 << num2++;
						list5.Add(num5);
					}
				}
				else
				{
					num2++;
				}
			}
			int[] array = new int[12]
			{
				Singleton<DataManager>.Instance.GetMusicGenre(107).name.id,
				Singleton<DataManager>.Instance.GetMusicGenre(195).name.id,
				Singleton<DataManager>.Instance.GetMusicGenre(196).name.id,
				Singleton<DataManager>.Instance.GetMusicGenre(5).name.id,
				Singleton<DataManager>.Instance.GetMusicGenre(10).name.id,
				Singleton<DataManager>.Instance.GetMusicGenre(12).name.id,
				Singleton<DataManager>.Instance.GetMusicGenre(14).name.id,
				Singleton<DataManager>.Instance.GetMusicGenre(4).name.id,
				Singleton<DataManager>.Instance.GetMusicGenre(3).name.id,
				Singleton<DataManager>.Instance.GetMusicGenre(2).name.id,
				Singleton<DataManager>.Instance.GetMusicGenre(1).name.id,
				Singleton<DataManager>.Instance.GetMusicGenre(300).name.id
			};
			for (int num6 = 0; num6 < array.Length; num6++)
			{
				int num7 = array[num6];
				if (sortedList.ContainsKey(num7) && sortedList[num7].Count > 0)
				{
					InputGenreSelectData(new ReadOnlyCollection<CombineMusicSelectData>(sortedList[num7]), num7, isExtra: true, num);
					_combineMusicDataList.Insert(num++, new ReadOnlyCollection<CombineMusicSelectData>(sortedList[num7]));
					if (num7 == Singleton<DataManager>.Instance.GetMusicGenre(107).name.id)
					{
						_utageInputListID = num6;
					}
				}
			}
			foreach (int item10 in list5)
			{
				if (sortedList.ContainsKey(item10) && sortedList[item10].Count > 0)
				{
					InputGenreSelectData(new ReadOnlyCollection<CombineMusicSelectData>(sortedList[item10]), item10, isExtra: true, num);
					_combineMusicDataList.Insert(num++, new ReadOnlyCollection<CombineMusicSelectData>(sortedList[item10]));
				}
			}
			if (_connectCombineMusicDataList.Count > 0)
			{
				InputGenreSelectData(new ReadOnlyCollection<CombineMusicSelectData>(_connectCombineMusicDataList), Singleton<DataManager>.Instance.GetMusicGenre(198).name.id, isExtra: true);
				_combineMusicDataList.Add(new ReadOnlyCollection<CombineMusicSelectData>(_connectCombineMusicDataList));
				IsConnectCategoryEnable = true;
			}
			_currentExtraCategoryCount = num;
			if (Singleton<SpecialRomManager>.Instance.IsTornamentMode())
			{
				_currentExtraCategoryCount = 0;
			}
			_extraCategoryCount = num2;
			ExtraCategoryName();
		}

		private void ExtraCategoryName()
		{
			int num = 0;
			if (_combineUtageDataList.Count > 0)
			{
				CategoryNameList.Insert(num, Singleton<DataManager>.Instance.GetMusicGenre(107).genreName);
				num++;
			}
			for (int i = 0; i < 2; i++)
			{
				if (_combineMapTaskDataList[i].Count > 0)
				{
					CategoryNameList.Insert(num, Singleton<DataManager>.Instance.GetMusicGenre(195).genreName);
					num++;
					break;
				}
			}
			for (int j = 0; j < 2; j++)
			{
				if (_combineChallengeDataList[j].Count > 0)
				{
					CategoryNameList.Insert(num, Singleton<DataManager>.Instance.GetMusicGenre(196).genreName);
					num++;
					break;
				}
			}
			for (int k = 0; k < 2; k++)
			{
				if (_combineFavouriteDataList[k].Count > 0)
				{
					CategoryNameList.Insert(num, Singleton<DataManager>.Instance.GetMusicGenre(5).genreName);
					num++;
					break;
				}
			}
			for (int l = 0; l < 2; l++)
			{
				if (_combineBonusDataList[l].Count > 0)
				{
					CategoryNameList.Insert(num, Singleton<DataManager>.Instance.GetMusicGenre(10).genreName);
					num++;
					break;
				}
			}
			for (int m = 0; m < 2; m++)
			{
				if (_combineGhostDataList[m].Count > 0)
				{
					CategoryNameList.Insert(num, Singleton<DataManager>.Instance.GetMusicGenre(12).genreName);
					num++;
					break;
				}
			}
			for (int n = 0; n < 2; n++)
			{
				if (_combineRatingDataList[n].Count > 0)
				{
					CategoryNameList.Insert(num, Singleton<DataManager>.Instance.GetMusicGenre(14).genreName);
					num++;
					break;
				}
			}
			for (int num2 = 0; num2 < 2; num2++)
			{
				if (_combineRecommendRateDataList[num2].Count > 0)
				{
					CategoryNameList.Insert(num, Singleton<DataManager>.Instance.GetMusicGenre(4).genreName);
					num++;
					break;
				}
			}
			for (int num3 = 0; num3 < 2; num3++)
			{
				if (_combineRecommendSelectDataList[num3].Count > 0)
				{
					CategoryNameList.Insert(num, Singleton<DataManager>.Instance.GetMusicGenre(3).genreName);
					num++;
					break;
				}
			}
			if (_combineRankingDataList.Count > 0)
			{
				CategoryNameList.Insert(num, Singleton<DataManager>.Instance.GetMusicGenre(2).genreName);
				num++;
			}
			if (_newCombineMusicDataList.Count > 0)
			{
				CategoryNameList.Insert(num, Singleton<DataManager>.Instance.GetMusicGenre(1).genreName);
				num++;
			}
			if (_combineSpecialRomDataList.Count > 0)
			{
				CategoryNameList.Insert(num, Singleton<DataManager>.Instance.GetMusicGenre(300).genreName);
				num++;
			}
			foreach (KeyValuePair<int, ReadOnlyCollection<CombineMusicSelectData>> combineTournamentDataList in _combineTournamentDataListList)
			{
				if (combineTournamentDataList.Value.Count > 0)
				{
					int key = combineTournamentDataList.Key;
					if (Singleton<ScoreRankingManager>.Instance.ScoreRankings.ContainsKey(key))
					{
						CategoryNameList.Insert(num, Singleton<ScoreRankingManager>.Instance.ScoreRankings[key].GenreName);
						num++;
					}
				}
			}
			if (_connectCombineMusicDataList.Count > 0)
			{
				CategoryNameList.Add(Singleton<DataManager>.Instance.GetMusicGenre(198).genreName);
			}
		}

		private int GetRealDifficultyId(int monitorId, int currentDifficultyId)
		{
			int result = currentDifficultyId;
			foreach (int tournamentScore in Singleton<SpecialRomManager>.Instance.GetTournamentScoreList())
			{
				int num = tournamentScore / 100;
				int num2 = tournamentScore % 100;
				if (num == GameManager.SelectMusicID[monitorId])
				{
					result = num2;
					break;
				}
			}
			return result;
		}

		public void ExecuteSort(int player)
		{
			int currentCategorySelect = CurrentCategorySelect;
			CategoryTabSort(player);
			ExtraMusic(player);
			CurrentCategorySelect = currentCategorySelect;
		}

		private SortedList<int, List<CombineMusicSelectData>> CategoryTabSort(int player)
		{
			SortedList<int, List<CombineMusicSelectData>> result = null;
			SortedList<int, string> nameList = null;
			bool flag = IsMaiList();
			_combineMusicDataList.Clear();
			_combineMusicDataList.Add(new ReadOnlyCollection<CombineMusicSelectData>(_combineMaiListDataList));
			IsLevelCategory = false;
			IsRankCategory = false;
			IsVersionCategory = false;
			switch (_categorySortSetting)
			{
			case SortTabID.Genre:
				result = CategoryTabGenre(player, ref _combineMusicDataList, out nameList);
				break;
			case SortTabID.All:
				result = CategoryTabAll(player, ref _combineMusicDataList, out nameList);
				break;
			case SortTabID.Name:
				result = CagegoryTabMusicName(player, ref _combineMusicDataList, out nameList);
				break;
			case SortTabID.Level:
				IsLevelCategory = true;
				result = CategoryTabLevel(player, ref _combineMusicDataList, out nameList);
				break;
			case SortTabID.Rank:
				IsRankCategory = true;
				result = CategoryTabRank(player, ref _combineMusicDataList, out nameList);
				break;
			case SortTabID.Version:
				IsVersionCategory = true;
				result = CategoryTabVersion(player, ref _combineMusicDataList, out nameList);
				break;
			}
			if (nameList != null)
			{
				CategoryNameList.Clear();
				foreach (int key in nameList.Keys)
				{
					CategoryNameList.Add(nameList[key]);
				}
				if ((_currentPlayerSubSequence == null || _currentPlayerSubSequence[player] != SubSequence.Genre) && flag)
				{
					CurrentCategorySelect = _currentExtraCategoryCount;
				}
			}
			return result;
		}

		private void OnSortChange(int player, bool deployList = true)
		{
			CombineMusicSelectData combineMusic = GetCombineMusic(0);
			int num = 0;
			if (PlayingScoreID == 3)
			{
				num = PlayingScoreID;
			}
			else if (_currentPlayerSubSequence != null && _currentPlayerSubSequence[player] == SubSequence.SortSetting && GetBeforeSubSeq() == SubSequence.Genre)
			{
				num = PlayingScoreID / 100;
			}
			IsScoreSort = false;
			bool flag = IsSortEnableCategory();
			bool flag2 = IsMaiList();
			string musicCategoryNameFromMusicIndex = GetMusicCategoryNameFromMusicIndex(0);
			SortedList<int, List<CombineMusicSelectData>> sortedList = null;
			sortedList = CategoryTabSort(player);
			_combineMusicDataList.Clear();
			for (int i = 0; i < MonitorArray.Length; i++)
			{
				_genreSelectDataList[i].Clear();
			}
			if (sortedList != null)
			{
				foreach (int key in sortedList.Keys)
				{
					_combineMusicDataList.Add(new ReadOnlyCollection<CombineMusicSelectData>(sortedList[key]));
					InputGenreSelectData(new ReadOnlyCollection<CombineMusicSelectData>(sortedList[key]), key);
				}
			}
			ExtraMusic(player);
			int num2 = _currentExtraCategoryCount;
			if (sortedList != null)
			{
				foreach (int key2 in sortedList.Keys)
				{
					if (!IsLevelCategory)
					{
						continue;
					}
					for (int j = 0; j < sortedList[key2].Count; j++)
					{
						if (sortedList[key2][j].isRandomScore)
						{
							continue;
						}
						int iD = sortedList[key2][j].GetID(ScoreType);
						int difficulty = sortedList[key2][j].musicSelectData[(int)ScoreType].Difficulty;
						if (difficulty <= 4)
						{
							if (_levelCategoryPositionList.ContainsKey(iD))
							{
								_levelCategoryPositionList[iD][difficulty] = new LevelCategoryData
								{
									Category = num2,
									Index = j
								};
							}
							else
							{
								LevelCategoryData[] array = new LevelCategoryData[5];
								array[difficulty] = new LevelCategoryData
								{
									Category = num2,
									Index = j
								};
								_levelCategoryPositionList.Add(iD, array);
							}
						}
					}
					num2++;
				}
			}
			CategoryMedal();
			if (_currentPlayerSubSequence != null && _currentPlayerSubSequence[player] == SubSequence.Genre)
			{
				if (CurrentCategorySelect > CategoryNameList.Count - 1)
				{
					CurrentCategorySelect = CategoryNameList.Count - 1;
				}
			}
			else if (combineMusic != null && flag2)
			{
				SetSortIndexToMaiList(combineMusic, num);
			}
			else if (combineMusic != null && flag)
			{
				int musicID = ((num != 0) ? num : combineMusic.GetID(ScoreType));
				SetSortIndexToExtraGenre(musicID, musicCategoryNameFromMusicIndex);
			}
			else
			{
				SetGenreSortIndex(musicCategoryNameFromMusicIndex);
			}
			_beforeCategorySortSetting = _categorySortSetting;
		}

		public void OnSortChangeDifficultyButton(bool deployList = true)
		{
			int sortDecidePlayer = SortDecidePlayer;
			if (_currentPlayerSubSequence != null)
			{
				if (_categorySortSetting == SortTabID.Level && _currentPlayerSubSequence[sortDecidePlayer] == SubSequence.SortSetting && IsMaiList())
				{
					MusicDifficultyID difficulty = (MusicDifficultyID)GetDifficulty(sortDecidePlayer);
					for (int i = 0; i < MonitorArray.Length; i++)
					{
						CurrentDifficulty[i] = difficulty;
						MonitorArray[i].ChangeDifficulty(difficulty, deployList);
					}
				}
			}
			else if (_categorySortSetting == SortTabID.Level && IsMaiList())
			{
				MusicDifficultyID difficulty2 = (MusicDifficultyID)GetDifficulty(sortDecidePlayer);
				for (int j = 0; j < MonitorArray.Length; j++)
				{
					CurrentDifficulty[j] = difficulty2;
					MonitorArray[j].ChangeDifficulty(difficulty2, deployList);
				}
			}
		}

		private void SetSortList(int player, int key, ref List<CombineMusicSelectData> sortedList, bool isRatingCategory = false)
		{
			SortMusicID sortMusicID = _musicSortSetting;
			if (key == Singleton<DataManager>.Instance.GetMusicGenre(107).name.id)
			{
				sortMusicID = SortMusicID.ID;
			}
			switch (sortMusicID)
			{
			case SortMusicID.Name:
				SetNameSortList(player, ref sortedList);
				return;
			case SortMusicID.Level:
				SetLevelSortList(player, ref sortedList, 1000 <= key && key < 10000, isRatingCategory);
				return;
			case SortMusicID.Rank:
				SetRankSortList(player, ref sortedList, isRatingCategory);
				return;
			case SortMusicID.ApFc:
				SetApFcSortList(player, ref sortedList, isRatingCategory);
				return;
			case SortMusicID.Sync:
				SetSyncSortList(player, ref sortedList, isRatingCategory);
				return;
			case SortMusicID.DxScore:
				SetDxScoreSortList(player, ref sortedList, isRatingCategory);
				return;
			case SortMusicID.BPM:
				SetBPMSortList(player, ref sortedList);
				return;
			case SortMusicID.Release:
				SetReleaseList(player, ref sortedList);
				return;
			}
			if (key == Singleton<DataManager>.Instance.GetMusicGenre(107).name.id)
			{
				SetDefaultSortList_new(player, ref sortedList);
				return;
			}
			if (key == Singleton<DataManager>.Instance.GetMusicGenre(2).name.id)
			{
				SetRankingSortList(player, ref sortedList);
				return;
			}
			if (key == Singleton<DataManager>.Instance.GetMusicGenre(14).name.id)
			{
				SetRatingSortList(player, ref sortedList);
				return;
			}
			if (key == Singleton<DataManager>.Instance.GetMusicGenre(1).name.id)
			{
				SetDescVersionSortList(player, ref sortedList);
				return;
			}
			if (key == Singleton<DataManager>.Instance.GetMusicGenre(10).name.id)
			{
				SetDefaultSortList_new(player, ref sortedList);
				return;
			}
			if (key == Singleton<DataManager>.Instance.GetMusicGenre(5).name.id)
			{
				SetDefaultSortList_new(player, ref sortedList);
				return;
			}
			if (key == Singleton<DataManager>.Instance.GetMusicGenre(195).name.id)
			{
				SetDefaultSortList_new(player, ref sortedList);
				return;
			}
			if (key == Singleton<DataManager>.Instance.GetMusicGenre(196).name.id)
			{
				SetDefaultSortList_new(player, ref sortedList);
				return;
			}
			if (key == Singleton<DataManager>.Instance.GetMusicGenre(197).name.id)
			{
				SetDefaultSortList_new(player, ref sortedList);
				return;
			}
			switch (_categorySortSetting)
			{
			case SortTabID.Genre:
				SetDefaultSortList_new(player, ref sortedList);
				break;
			case SortTabID.All:
				SetDefaultSortList_new(player, ref sortedList);
				break;
			case SortTabID.Version:
				SetAscVersionSortList(player, ref sortedList);
				break;
			case SortTabID.Level:
				SetLevelSortList(player, ref sortedList, 1000 <= key && key < 10000, isRatingCategory);
				break;
			case SortTabID.Name:
				SetNameSortList(player, ref sortedList);
				break;
			case SortTabID.Rank:
				SetRankSortList(player, ref sortedList, isRatingCategory);
				break;
			}
		}

		private void SetGhostSortList(int player, ref List<CombineMusicSelectData> sortedList)
		{
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				GhostManager.GhostTarget ghostTarget = a.musicSelectData[(int)ScoreType].GhostTarget;
				int ghostTarget2 = (int)b.musicSelectData[(int)ScoreType].GhostTarget;
				return (int)(ghostTarget - ghostTarget2);
			});
		}

		private void SetLevelSortList(int player, ref List<CombineMusicSelectData> sortedList, bool isMaiList, bool isRatingCategory)
		{
			IsScoreSort = true;
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				int num = (((isMaiList && IsLevelCategory) || isRatingCategory) ? a.musicSelectData[(int)ScoreType].Difficulty : GetCurrentDifficulty(player));
				int num2 = (((isMaiList && IsLevelCategory) || isRatingCategory) ? b.musicSelectData[(int)ScoreType].Difficulty : GetCurrentDifficulty(player));
				if (num == 4 && !IsRemasterEnableForMusicID(a.musicSelectData[(int)ScoreType].MusicData.name.id))
				{
					num = 3;
				}
				if (num2 == 4 && !IsRemasterEnableForMusicID(b.musicSelectData[(int)ScoreType].MusicData.name.id))
				{
					num2 = 3;
				}
				int num3 = ((a.musicSelectData[(int)ScoreType].ScoreData[num].level * 10 + a.musicSelectData[(int)ScoreType].ScoreData[num].levelDecimal > b.musicSelectData[(int)ScoreType].ScoreData[num2].level * 10 + b.musicSelectData[(int)ScoreType].ScoreData[num2].levelDecimal) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[num].level * 10 + a.musicSelectData[(int)ScoreType].ScoreData[num].levelDecimal < b.musicSelectData[(int)ScoreType].ScoreData[num2].level * 10 + b.musicSelectData[(int)ScoreType].ScoreData[num2].levelDecimal) ? (-1) : 0));
				if (num3 == 0)
				{
					num3 = ((a.musicSelectData[(int)ScoreType].MusicData.priority > b.musicSelectData[(int)ScoreType].MusicData.priority) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.priority < b.musicSelectData[(int)ScoreType].MusicData.priority) ? (-1) : 0));
				}
				return num3;
			});
		}

		private void SetRankSortList(int player, ref List<CombineMusicSelectData> sortedList, bool isRatingCategory)
		{
			int difficulty = GetCurrentDifficulty(player);
			IsScoreSort = true;
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				UserScore userScore;
				UserScore userScore2;
				if (IsLevelCategory || isRatingCategory)
				{
					userScore = GetUserScore(player, a.musicSelectData[(int)ScoreType].Difficulty, a.GetID(ScoreType));
					userScore2 = GetUserScore(player, b.musicSelectData[(int)ScoreType].Difficulty, b.GetID(ScoreType));
				}
				else
				{
					int difficulty2 = difficulty;
					int difficulty3 = difficulty;
					if (difficulty == 4)
					{
						if (!IsRemasterEnableForMusicID(a.musicSelectData[(int)ScoreType].MusicData.name.id))
						{
							difficulty2 = 3;
						}
						if (!IsRemasterEnableForMusicID(b.musicSelectData[(int)ScoreType].MusicData.name.id))
						{
							difficulty3 = 3;
						}
					}
					userScore = GetUserScore(player, difficulty2, a.GetID(ScoreType));
					userScore2 = GetUserScore(player, difficulty3, b.GetID(ScoreType));
				}
				int num;
				if (userScore == null || userScore2 == null)
				{
					if (userScore == null && userScore2 == null)
					{
						num = ((a.musicSelectData[(int)ScoreType].Difficulty > b.musicSelectData[(int)ScoreType].Difficulty) ? 1 : ((a.musicSelectData[(int)ScoreType].Difficulty < b.musicSelectData[(int)ScoreType].Difficulty) ? (-1) : 0));
						if (num == 0)
						{
							if (a.musicSelectData[(int)ScoreType].MusicData.priority <= b.musicSelectData[(int)ScoreType].MusicData.priority)
							{
								if (a.musicSelectData[(int)ScoreType].MusicData.priority >= b.musicSelectData[(int)ScoreType].MusicData.priority)
								{
									return 0;
								}
								return -1;
							}
							return 1;
						}
						return num;
					}
					if (userScore != null)
					{
						return 1;
					}
					return -1;
				}
				bool utageDoublePlayerScore = a.musicSelectData[(int)ScoreType].MusicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
				bool utageDoublePlayerScore2 = b.musicSelectData[(int)ScoreType].MusicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
				MusicClearrankID clearRank = GameManager.GetClearRank((int)userScore.achivement, utageDoublePlayerScore);
				MusicClearrankID clearRank2 = GameManager.GetClearRank((int)userScore2.achivement, utageDoublePlayerScore2);
				num = ((clearRank > clearRank2) ? 1 : ((clearRank < clearRank2) ? (-1) : 0));
				if (num == 0)
				{
					num = ((userScore.achivement < userScore2.achivement) ? (-1) : ((userScore.achivement > userScore2.achivement) ? 1 : 0));
					if (num == 0)
					{
						if (a.musicSelectData[(int)ScoreType].MusicData.priority <= b.musicSelectData[(int)ScoreType].MusicData.priority)
						{
							if (a.musicSelectData[(int)ScoreType].MusicData.priority >= b.musicSelectData[(int)ScoreType].MusicData.priority)
							{
								return 0;
							}
							return -1;
						}
						return 1;
					}
				}
				return num;
			});
		}

		private void SetApFcSortList(int player, ref List<CombineMusicSelectData> sortedList, bool isRatingCategory)
		{
			UserData data = Singleton<UserDataManager>.Instance.GetUserData(player);
			int difficulty = GetCurrentDifficulty(player);
			IsScoreSort = true;
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				UserScore value;
				UserScore value2;
				if (IsLevelCategory || isRatingCategory)
				{
					data.ScoreDic[a.musicSelectData[(int)ScoreType].Difficulty].TryGetValue(a.GetID(ScoreType), out value);
					data.ScoreDic[b.musicSelectData[(int)ScoreType].Difficulty].TryGetValue(b.GetID(ScoreType), out value2);
				}
				else
				{
					int num = difficulty;
					int num2 = difficulty;
					if (difficulty == 4)
					{
						if (!IsRemasterEnableForMusicID(a.musicSelectData[(int)ScoreType].MusicData.name.id))
						{
							num = 3;
						}
						if (!IsRemasterEnableForMusicID(b.musicSelectData[(int)ScoreType].MusicData.name.id))
						{
							num2 = 3;
						}
					}
					data.ScoreDic[num].TryGetValue(a.GetID(ScoreType), out value);
					data.ScoreDic[num2].TryGetValue(b.GetID(ScoreType), out value2);
				}
				int num3;
				if (value == null || value2 == null)
				{
					if (value == null && value2 == null)
					{
						num3 = ((!(IsLevelCategory || isRatingCategory)) ? ((a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID > b.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID < b.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID) ? (-1) : 0)) : ((a.musicSelectData[(int)ScoreType].ScoreData[a.musicSelectData[(int)ScoreType].Difficulty].musicLevelID > b.musicSelectData[(int)ScoreType].ScoreData[b.musicSelectData[(int)ScoreType].Difficulty].musicLevelID) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[a.musicSelectData[(int)ScoreType].Difficulty].musicLevelID < b.musicSelectData[(int)ScoreType].ScoreData[b.musicSelectData[(int)ScoreType].Difficulty].musicLevelID) ? (-1) : 0)));
						if (num3 == 0)
						{
							if (a.musicSelectData[(int)ScoreType].MusicData.priority <= b.musicSelectData[(int)ScoreType].MusicData.priority)
							{
								if (a.musicSelectData[(int)ScoreType].MusicData.priority >= b.musicSelectData[(int)ScoreType].MusicData.priority)
								{
									return 0;
								}
								return -1;
							}
							return 1;
						}
						return num3;
					}
					if (value != null)
					{
						return 1;
					}
					return -1;
				}
				int combo = (int)value.combo;
				int combo2 = (int)value2.combo;
				num3 = ((combo > combo2) ? 1 : ((combo < combo2) ? (-1) : 0));
				if (num3 == 0)
				{
					num3 = ((!(IsLevelCategory || isRatingCategory)) ? ((a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID > b.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID < b.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID) ? (-1) : 0)) : ((a.musicSelectData[(int)ScoreType].ScoreData[a.musicSelectData[(int)ScoreType].Difficulty].musicLevelID > b.musicSelectData[(int)ScoreType].ScoreData[b.musicSelectData[(int)ScoreType].Difficulty].musicLevelID) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[a.musicSelectData[(int)ScoreType].Difficulty].musicLevelID < b.musicSelectData[(int)ScoreType].ScoreData[b.musicSelectData[(int)ScoreType].Difficulty].musicLevelID) ? (-1) : 0)));
					if (num3 == 0)
					{
						num3 = ((value.achivement < value2.achivement) ? (-1) : ((value.achivement > value2.achivement) ? 1 : 0));
						if (num3 == 0)
						{
							num3 = ((a.musicSelectData[(int)ScoreType].MusicData.priority > b.musicSelectData[(int)ScoreType].MusicData.priority) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.priority < b.musicSelectData[(int)ScoreType].MusicData.priority) ? (-1) : 0));
						}
					}
				}
				return num3;
			});
		}

		private void SetSyncSortList(int player, ref List<CombineMusicSelectData> sortedList, bool isRatingCategory)
		{
			UserData data = Singleton<UserDataManager>.Instance.GetUserData(player);
			int difficulty = GetCurrentDifficulty(player);
			IsScoreSort = true;
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				UserScore value;
				UserScore value2;
				if (IsLevelCategory || isRatingCategory)
				{
					data.ScoreDic[a.musicSelectData[(int)ScoreType].Difficulty].TryGetValue(a.GetID(ScoreType), out value);
					data.ScoreDic[b.musicSelectData[(int)ScoreType].Difficulty].TryGetValue(b.GetID(ScoreType), out value2);
				}
				else
				{
					int num = difficulty;
					int num2 = difficulty;
					if (difficulty == 4)
					{
						if (!IsRemasterEnableForMusicID(a.musicSelectData[(int)ScoreType].MusicData.name.id))
						{
							num = 3;
						}
						if (!IsRemasterEnableForMusicID(b.musicSelectData[(int)ScoreType].MusicData.name.id))
						{
							num2 = 3;
						}
					}
					data.ScoreDic[num].TryGetValue(a.GetID(ScoreType), out value);
					data.ScoreDic[num2].TryGetValue(b.GetID(ScoreType), out value2);
				}
				int num3;
				if (value == null || value2 == null)
				{
					if (value == null && value2 == null)
					{
						num3 = ((!(IsLevelCategory || isRatingCategory)) ? ((a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID > b.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID < b.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID) ? (-1) : 0)) : ((a.musicSelectData[(int)ScoreType].ScoreData[a.musicSelectData[(int)ScoreType].Difficulty].musicLevelID > b.musicSelectData[(int)ScoreType].ScoreData[b.musicSelectData[(int)ScoreType].Difficulty].musicLevelID) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[a.musicSelectData[(int)ScoreType].Difficulty].musicLevelID < b.musicSelectData[(int)ScoreType].ScoreData[b.musicSelectData[(int)ScoreType].Difficulty].musicLevelID) ? (-1) : 0)));
						if (num3 == 0)
						{
							if (a.musicSelectData[(int)ScoreType].MusicData.priority <= b.musicSelectData[(int)ScoreType].MusicData.priority)
							{
								if (a.musicSelectData[(int)ScoreType].MusicData.priority >= b.musicSelectData[(int)ScoreType].MusicData.priority)
								{
									return 0;
								}
								return -1;
							}
							return 1;
						}
						return num3;
					}
					if (value != null)
					{
						return 1;
					}
					return -1;
				}
				int num4 = (int)value.sync;
				int num5 = (int)value2.sync;
				switch (num4)
				{
				case 5:
					num4 = 1;
					break;
				default:
					num4++;
					break;
				case 0:
					break;
				}
				switch (num5)
				{
				case 5:
					num5 = 1;
					break;
				default:
					num5++;
					break;
				case 0:
					break;
				}
				num3 = ((num4 > num5) ? 1 : ((num4 < num5) ? (-1) : 0));
				if (num3 == 0)
				{
					num3 = ((!(IsLevelCategory || isRatingCategory)) ? ((a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID > b.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID < b.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID) ? (-1) : 0)) : ((a.musicSelectData[(int)ScoreType].ScoreData[a.musicSelectData[(int)ScoreType].Difficulty].musicLevelID > b.musicSelectData[(int)ScoreType].ScoreData[b.musicSelectData[(int)ScoreType].Difficulty].musicLevelID) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[a.musicSelectData[(int)ScoreType].Difficulty].musicLevelID < b.musicSelectData[(int)ScoreType].ScoreData[b.musicSelectData[(int)ScoreType].Difficulty].musicLevelID) ? (-1) : 0)));
					if (num3 == 0)
					{
						num3 = ((value.achivement < value2.achivement) ? (-1) : ((value.achivement > value2.achivement) ? 1 : 0));
						if (num3 == 0)
						{
							num3 = ((a.musicSelectData[(int)ScoreType].MusicData.priority > b.musicSelectData[(int)ScoreType].MusicData.priority) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.priority < b.musicSelectData[(int)ScoreType].MusicData.priority) ? (-1) : 0));
						}
					}
				}
				return num3;
			});
		}

		private void SetDxScoreSortList(int player, ref List<CombineMusicSelectData> sortedList, bool isRatingCategory)
		{
			UserData data = Singleton<UserDataManager>.Instance.GetUserData(player);
			int difficulty = GetCurrentDifficulty(player);
			IsScoreSort = true;
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				Notes notes = null;
				Notes notes2 = null;
				UserScore value;
				UserScore value2;
				if (IsLevelCategory || isRatingCategory)
				{
					data.ScoreDic[a.musicSelectData[(int)ScoreType].Difficulty].TryGetValue(a.GetID(ScoreType), out value);
					data.ScoreDic[b.musicSelectData[(int)ScoreType].Difficulty].TryGetValue(b.GetID(ScoreType), out value2);
					if (value != null)
					{
						notes = Singleton<NotesListManager>.Instance.GetNotesList()[value.id].NotesList[a.musicSelectData[(int)ScoreType].Difficulty];
					}
					if (value2 != null)
					{
						notes2 = Singleton<NotesListManager>.Instance.GetNotesList()[value2.id].NotesList[b.musicSelectData[(int)ScoreType].Difficulty];
					}
				}
				else
				{
					int num = difficulty;
					int num2 = difficulty;
					if (difficulty == 4)
					{
						if (!IsRemasterEnableForMusicID(a.musicSelectData[(int)ScoreType].MusicData.name.id))
						{
							num = 3;
						}
						if (!IsRemasterEnableForMusicID(b.musicSelectData[(int)ScoreType].MusicData.name.id))
						{
							num2 = 3;
						}
					}
					data.ScoreDic[num].TryGetValue(a.GetID(ScoreType), out value);
					data.ScoreDic[num2].TryGetValue(b.GetID(ScoreType), out value2);
					if (value != null)
					{
						notes = Singleton<NotesListManager>.Instance.GetNotesList()[value.id].NotesList[num];
					}
					if (value2 != null)
					{
						notes2 = Singleton<NotesListManager>.Instance.GetNotesList()[value2.id].NotesList[num2];
					}
				}
				int num3;
				if (value == null || value2 == null)
				{
					if (value == null && value2 == null)
					{
						num3 = ((!(IsLevelCategory || isRatingCategory)) ? ((a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID > b.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID < b.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID) ? (-1) : 0)) : ((a.musicSelectData[(int)ScoreType].ScoreData[a.musicSelectData[(int)ScoreType].Difficulty].musicLevelID > b.musicSelectData[(int)ScoreType].ScoreData[b.musicSelectData[(int)ScoreType].Difficulty].musicLevelID) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[a.musicSelectData[(int)ScoreType].Difficulty].musicLevelID < b.musicSelectData[(int)ScoreType].ScoreData[b.musicSelectData[(int)ScoreType].Difficulty].musicLevelID) ? (-1) : 0)));
						if (num3 == 0)
						{
							if (a.musicSelectData[(int)ScoreType].MusicData.priority <= b.musicSelectData[(int)ScoreType].MusicData.priority)
							{
								if (a.musicSelectData[(int)ScoreType].MusicData.priority >= b.musicSelectData[(int)ScoreType].MusicData.priority)
								{
									return 0;
								}
								return -1;
							}
							return 1;
						}
						return num3;
					}
					if (value != null)
					{
						return 1;
					}
					return -1;
				}
				int num4 = 0;
				if (notes != null)
				{
					num4 = notes.maxNotes * 3;
				}
				int num5 = 0;
				if (notes2 != null)
				{
					num5 = notes2.maxNotes * 3;
				}
				int num6 = 0;
				if (num4 > 0)
				{
					num6 = (int)(value.deluxscore * 100) / num4;
				}
				int num7 = 0;
				if (num5 > 0)
				{
					num7 = (int)(value2.deluxscore * 100) / num5;
				}
				num3 = ((num6 > num7) ? 1 : ((num6 < num7) ? (-1) : 0));
				if (num3 == 0)
				{
					num3 = ((!(IsLevelCategory || isRatingCategory)) ? ((a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID > b.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID < b.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID) ? (-1) : 0)) : ((a.musicSelectData[(int)ScoreType].ScoreData[a.musicSelectData[(int)ScoreType].Difficulty].musicLevelID > b.musicSelectData[(int)ScoreType].ScoreData[b.musicSelectData[(int)ScoreType].Difficulty].musicLevelID) ? 1 : ((a.musicSelectData[(int)ScoreType].ScoreData[a.musicSelectData[(int)ScoreType].Difficulty].musicLevelID < b.musicSelectData[(int)ScoreType].ScoreData[b.musicSelectData[(int)ScoreType].Difficulty].musicLevelID) ? (-1) : 0)));
					if (num3 == 0)
					{
						num3 = ((value.achivement < value2.achivement) ? (-1) : ((value.achivement > value2.achivement) ? 1 : 0));
						if (num3 == 0)
						{
							num3 = ((a.musicSelectData[(int)ScoreType].MusicData.priority > b.musicSelectData[(int)ScoreType].MusicData.priority) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.priority < b.musicSelectData[(int)ScoreType].MusicData.priority) ? (-1) : 0));
						}
					}
				}
				return num3;
			});
		}

		private void SetBPMSortList(int player, ref List<CombineMusicSelectData> sortedList)
		{
			IsScoreSort = true;
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				int num = ((a.musicSelectData[(int)ScoreType].MusicData.bpm > b.musicSelectData[(int)ScoreType].MusicData.bpm) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.bpm < b.musicSelectData[(int)ScoreType].MusicData.bpm) ? (-1) : 0));
				if (num == 0)
				{
					num = ((a.musicSelectData[(int)ScoreType].MusicData.priority > b.musicSelectData[(int)ScoreType].MusicData.priority) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.priority < b.musicSelectData[(int)ScoreType].MusicData.priority) ? (-1) : 0));
				}
				return num;
			});
		}

		private void SetReleaseList(int player, ref List<CombineMusicSelectData> sortedList)
		{
			IsScoreSort = true;
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				int num = ((a.musicSelectData[(int)ScoreType].MusicData.version > b.musicSelectData[(int)ScoreType].MusicData.version) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.version < b.musicSelectData[(int)ScoreType].MusicData.version) ? (-1) : 0));
				if (num == 0)
				{
					num = ((a.musicSelectData[(int)ScoreType].MusicData.priority > b.musicSelectData[(int)ScoreType].MusicData.priority) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.priority < b.musicSelectData[(int)ScoreType].MusicData.priority) ? (-1) : 0));
				}
				return num;
			});
		}

		private void SetNameSortList(int player, ref List<CombineMusicSelectData> sortedList)
		{
			char hStart = SortMusicnameID.H_A_O.GetStartChar()[0];
			char hEnd = SortMusicnameID.H_WA_N.GetEndChar()[0];
			char aStart = SortMusicnameID.A_A_D.GetStartChar()[0];
			char aEnd = SortMusicnameID.A_T_Z.GetEndChar()[0];
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				string sortName = a.musicSelectData[(int)ScoreType].MusicData.sortName;
				string sortName2 = b.musicSelectData[(int)ScoreType].MusicData.sortName;
				int num = ((hStart <= sortName[0] && sortName[0] <= hEnd) ? 1 : ((aStart <= sortName[0] && sortName[0] <= aEnd) ? 2 : 3));
				int num2 = ((hStart <= sortName2[0] && sortName2[0] <= hEnd) ? 1 : ((aStart <= sortName2[0] && sortName2[0] <= aEnd) ? 2 : 3));
				int num3 = ((num < num2) ? (-1) : ((num > num2) ? 1 : 0));
				if (num3 == 0)
				{
					num3 = string.Compare(sortName, sortName2);
					if (num3 == 0)
					{
						num3 = ((a.musicSelectData[(int)ScoreType].MusicData.priority > b.musicSelectData[(int)ScoreType].MusicData.priority) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.priority < b.musicSelectData[(int)ScoreType].MusicData.priority) ? (-1) : 0));
					}
				}
				return num3;
			});
		}

		private void SetAscVersionSortList(int player, ref List<CombineMusicSelectData> sortedList)
		{
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				int num = ((a.musicSelectData[(int)ScoreType].MusicData.version > b.musicSelectData[(int)ScoreType].MusicData.version) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.version < b.musicSelectData[(int)ScoreType].MusicData.version) ? (-1) : 0));
				if (num != 0)
				{
					return num;
				}
				return (a.musicSelectData[(int)ScoreType].MusicData.priority > b.musicSelectData[(int)ScoreType].MusicData.priority) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.priority < b.musicSelectData[(int)ScoreType].MusicData.priority) ? (-1) : 0);
			});
		}

		private void SetDescVersionSortList(int player, ref List<CombineMusicSelectData> sortedList)
		{
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				int num = ((a.musicSelectData[(int)ScoreType].MusicData.version < b.musicSelectData[(int)ScoreType].MusicData.version) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.version > b.musicSelectData[(int)ScoreType].MusicData.version) ? (-1) : 0));
				if (num != 0)
				{
					return num;
				}
				return (a.musicSelectData[(int)ScoreType].MusicData.priority > b.musicSelectData[(int)ScoreType].MusicData.priority) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.priority < b.musicSelectData[(int)ScoreType].MusicData.priority) ? (-1) : 0);
			});
		}

		private void SetDefaultSortList_new(int player, ref List<CombineMusicSelectData> sortedList)
		{
			sortedList.Sort((CombineMusicSelectData a, CombineMusicSelectData b) => (a.musicSelectData[(int)ScoreType].MusicData.priority != b.musicSelectData[(int)ScoreType].MusicData.priority) ? ((a.musicSelectData[(int)ScoreType].MusicData.priority > b.musicSelectData[(int)ScoreType].MusicData.priority) ? 1 : ((a.musicSelectData[(int)ScoreType].MusicData.priority >= b.musicSelectData[(int)ScoreType].MusicData.priority) ? ((a.musicSelectData[(int)ScoreType].Difficulty >= b.musicSelectData[(int)ScoreType].Difficulty) ? ((a.musicSelectData[(int)ScoreType].Difficulty > b.musicSelectData[(int)ScoreType].Difficulty) ? 1 : 0) : (-1)) : (-1))) : 0);
		}

		private void SetRankingSortList(int player, ref List<CombineMusicSelectData> sortedList)
		{
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[a.GetID(ScoreType)];
				NotesWrapper notesWrapper2 = Singleton<NotesListManager>.Instance.GetNotesList()[b.GetID(ScoreType)];
				return (notesWrapper.Ranking >= notesWrapper2.Ranking) ? ((notesWrapper.Ranking > notesWrapper2.Ranking) ? 1 : 0) : (-1);
			});
		}

		private void SetRatingSortList(int player, ref List<CombineMusicSelectData> sortedList)
		{
			sortedList.Sort(delegate(CombineMusicSelectData a, CombineMusicSelectData b)
			{
				Dictionary<int, UserScore>[] scoreDic = Singleton<UserDataManager>.Instance.GetUserData(player).ScoreDic;
				scoreDic[a.musicSelectData[(int)ScoreType].Difficulty].TryGetValue(a.GetID(ScoreType), out var value);
				scoreDic[b.musicSelectData[(int)ScoreType].Difficulty].TryGetValue(b.GetID(ScoreType), out var value2);
				uint num = value?.achivement ?? 0;
				uint num2 = value2?.achivement ?? 0;
				uint num3 = value?.deluxscore ?? 0;
				uint num4 = value2?.deluxscore ?? 0;
				int difficulty = a.musicSelectData[(int)ScoreType].Difficulty;
				int difficulty2 = b.musicSelectData[(int)ScoreType].Difficulty;
				int musicLevelID = a.musicSelectData[(int)ScoreType].ScoreData[difficulty].musicLevelID;
				int musicLevelID2 = b.musicSelectData[(int)ScoreType].ScoreData[difficulty2].musicLevelID;
				if (num == 0 && num2 == 0)
				{
					if (musicLevelID == musicLevelID2)
					{
						return a.musicSelectData[(int)ScoreType].MusicData.priority - b.musicSelectData[(int)ScoreType].MusicData.priority;
					}
					return (musicLevelID > musicLevelID2) ? 1 : (-1);
				}
				return (num == num2) ? ((num3 == num4) ? ((musicLevelID == musicLevelID2) ? (a.musicSelectData[(int)ScoreType].MusicData.priority - b.musicSelectData[(int)ScoreType].MusicData.priority) : ((musicLevelID > musicLevelID2) ? 1 : (-1))) : ((num3 > num4) ? 1 : (-1))) : ((num >= num2) ? 1 : (-1));
			});
		}

		private void SetSortIndexToMaiList(CombineMusicSelectData data, int playingMusicID)
		{
			int num = 0;
			num = ((data.isWaitConnectScore || data.isRandomScore) ? ((int)CurrentDifficulty[SortDecidePlayer]) : ((_beforeCategorySortSetting == SortTabID.Level) ? data.musicSelectData[(int)ScoreType].Difficulty : ((int)CurrentDifficulty[SortDecidePlayer])));
			int musicID = ((playingMusicID != 0) ? playingMusicID : data.GetID(ScoreType));
			SetSortIndexToMaiList(musicID, num);
		}

		private bool SetSortIndexToMaiList(int musicID, int difficultyID, bool isPosReset = true, bool isOtherTypeSearch = true)
		{
			int num = 0;
			int num2 = 0;
			bool flag = false;
			for (int i = 0; i < _combineMusicDataList.Count; i++)
			{
				ReadOnlyCollection<CombineMusicSelectData> readOnlyCollection = _combineMusicDataList[i];
				string categoryName = CategoryNameList[i];
				if (IsMaiList(categoryName))
				{
					num = 0;
					foreach (CombineMusicSelectData item in readOnlyCollection)
					{
						if (item.GetID(ScoreType) == musicID)
						{
							if (IsLevelCategory && !item.isRandomScore)
							{
								if (item.musicSelectData[(int)ScoreType].Difficulty == difficultyID)
								{
									flag = true;
								}
							}
							else
							{
								flag = true;
							}
						}
						if (flag)
						{
							break;
						}
						num++;
					}
				}
				if (flag)
				{
					break;
				}
				num2++;
			}
			if (!flag && isOtherTypeSearch)
			{
				int musicID2 = ((musicID < 10000) ? (musicID + 10000) : (musicID - 10000));
				if (SetSortIndexToMaiList(musicID2, difficultyID, isPosReset, isOtherTypeSearch: false))
				{
					return true;
				}
				if (SetSortIndexToMaiList(musicID, difficultyID - 1, isPosReset, isOtherTypeSearch: false))
				{
					return true;
				}
			}
			else if (!flag && IsLevelCategory && difficultyID == 4 && SetSortIndexToMaiList(musicID, difficultyID - 1, isPosReset, isOtherTypeSearch: false))
			{
				return true;
			}
			if (flag)
			{
				CurrentCategorySelect = num2;
				CurrentMusicSelect = num;
			}
			else if (isPosReset)
			{
				CurrentMusicSelect = 0;
			}
			return flag;
		}

		private bool SetPlayableMusic(int musicIndex, int categoryIndex, int[] difficultyID, bool isPosReset = true, bool isOtherTypeSearch = true)
		{
			bool flag = false;
			bool flag2 = true;
			_ = _combineMusicDataList[categoryIndex];
			CombineMusicSelectData combineMusicSelectData = _combineMusicDataList[categoryIndex][musicIndex];
			bool flag3 = !GameManager.IsFinalTrack(GameManager.MusicTrackNumber);
			if (!flag3 && Singleton<DataManager>.Instance.IsLong(combineMusicSelectData.musicSelectData[(int)ScoreType].MusicData.longMusic))
			{
				flag2 = false;
			}
			for (int i = 0; i < 2; i++)
			{
				if (IsEntry(i))
				{
					int num = difficultyID[i];
					if (!combineMusicSelectData.musicSelectData[(int)ScoreType].ScoreData[num].isEnable)
					{
						num--;
					}
					if (num >= 0 && !combineMusicSelectData.musicSelectData[(int)ScoreType].isEnable[num])
					{
						flag2 = false;
					}
				}
			}
			if (flag2)
			{
				CurrentCategorySelect = categoryIndex;
				CurrentMusicSelect = musicIndex;
			}
			else
			{
				int currentMusicSelect = 0;
				int currentCategorySelect = 0;
				for (int j = _currentExtraCategoryCount; j < _combineMusicDataList.Count; j++)
				{
					ReadOnlyCollection<CombineMusicSelectData> readOnlyCollection = _combineMusicDataList[j];
					int num2 = 0;
					foreach (CombineMusicSelectData item in readOnlyCollection)
					{
						if (!flag3 && Singleton<DataManager>.Instance.IsLong(item.musicSelectData[(int)ScoreType].MusicData.longMusic))
						{
							num2++;
							continue;
						}
						for (int k = 0; k < 2; k++)
						{
							if (IsEntry(k))
							{
								int num3 = ((!combineMusicSelectData.musicSelectData[(int)ScoreType].ScoreData[difficultyID[k]].isEnable) ? (difficultyID[k] - 1) : difficultyID[k]);
								if (num3 < 0 || !item.musicSelectData[(int)ScoreType].isEnable[num3])
								{
									flag = false;
									break;
								}
								currentCategorySelect = j;
								currentMusicSelect = num2;
								ChangeBGM();
								flag = true;
							}
						}
						if (flag)
						{
							break;
						}
						num2++;
					}
					if (flag)
					{
						CurrentCategorySelect = currentCategorySelect;
						CurrentMusicSelect = currentMusicSelect;
						flag2 = true;
						break;
					}
				}
			}
			return flag2;
		}

		private bool SetSortIndexToExtraGenre(int musicID, string genreName)
		{
			int num = 0;
			CurrentMusicSelect = 0;
			SetGenreSortIndex(genreName);
			bool result = false;
			foreach (CombineMusicSelectData item in _combineMusicDataList[CurrentCategorySelect])
			{
				if (item.GetID(ScoreType) == musicID)
				{
					CurrentMusicSelect = num;
					result = true;
					break;
				}
				num++;
			}
			return result;
		}

		private bool SetGenreSortIndex(string genreName)
		{
			bool result = false;
			for (int i = 0; i < CategoryNameList.Count; i++)
			{
				if (genreName == CategoryNameList[i])
				{
					CurrentCategorySelect = i;
					result = true;
					break;
				}
			}
			CurrentMusicSelect = 0;
			return result;
		}

		public void SetGhostJumpIndex()
		{
			if (IsMaiList())
			{
				int iD = _combineMusicDataList[CurrentCategorySelect][CurrentMusicSelect].GetID(ScoreType);
				SetSortIndexToExtraGenre(iD, Singleton<DataManager>.Instance.GetMusicGenre(12).genreName);
			}
			else
			{
				CombineMusicSelectData combineMusicSelectData = _combineMusicDataList[CurrentCategorySelect][CurrentMusicSelect];
				int iD2 = combineMusicSelectData.GetID(ScoreType);
				SetSortIndexToMaiList(combineMusicSelectData, iD2);
			}
			if (MonitorArray != null)
			{
				for (int i = 0; i < MonitorArray.Length; i++)
				{
					MonitorArray[i].SetDeployList(isAnimation: false);
					SetInputLockInfo(i, 200f);
				}
			}
		}

		private void CategoryMedal()
		{
			for (int i = 0; i < 2; i++)
			{
				_categoryMedalList[i].Clear();
			}
			foreach (ReadOnlyCollection<CombineMusicSelectData> combineMusicData in _combineMusicDataList)
			{
				for (int j = 0; j < 2; j++)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(j);
					if (!userData.IsEntry)
					{
						continue;
					}
					MedalData[] array = new MedalData[6];
					for (MusicDifficultyID musicDifficultyID = MusicDifficultyID.Basic; musicDifficultyID < MusicDifficultyID.End; musicDifficultyID++)
					{
						bool flag = false;
						bool flag2 = false;
						MedalData medalData = new MedalData();
						foreach (CombineMusicSelectData item in combineMusicData)
						{
							int iD = item.GetID(ScoreType);
							UserScore value = null;
							userData.ScoreDic[(int)musicDifficultyID].TryGetValue(iD, out value);
							if (Singleton<DataManager>.Instance.GetMusic(iD) != null)
							{
								if (value == null)
								{
									medalData.Failed();
									break;
								}
								bool utageDoublePlayerScore = item.musicSelectData[(int)ScoreType].MusicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
								MusicClearrankID clearRank = GameManager.GetClearRank((int)value.achivement, utageDoublePlayerScore);
								if (clearRank < MusicClearrankID.Rank_S)
								{
									flag = true;
									medalData.MinimumClearRank = MusicClearrankID.Rank_D;
								}
								else if (medalData.MinimumClearRank > clearRank)
								{
									medalData.MinimumClearRank = clearRank;
								}
								PlayComboflagID combo = value.combo;
								if (combo == PlayComboflagID.None)
								{
									flag2 = true;
									medalData.MinimumCombo = PlayComboflagID.None;
								}
								else if (medalData.MinimumCombo > combo)
								{
									medalData.MinimumCombo = combo;
								}
								if (flag && flag2)
								{
									medalData.Failed();
									break;
								}
							}
						}
						array[(int)musicDifficultyID] = medalData;
					}
					_categoryMedalList[j].Add(new CategoryData
					{
						MedalDatas = array
					});
				}
			}
			for (int k = 0; k < _categoryMedalList.Length; k++)
			{
				for (int l = 0; l < _categoryMedalList[k].Count; l++)
				{
					for (int m = 0; m < _categoryMedalList[k][l].MedalDatas.Length; m++)
					{
					}
				}
			}
		}

		private void AddRandomData(ref List<CombineMusicSelectData> list)
		{
			CombineMusicSelectData combineMusicSelectData = new CombineMusicSelectData();
			for (int i = 0; i < 2; i++)
			{
				MusicData music = Singleton<DataManager>.Instance.GetMusic(8);
				List<Notes> notesList = Singleton<NotesListManager>.Instance.GetNotesList()[8].NotesList;
				combineMusicSelectData.musicSelectData.Add(new MusicSelectData(music, notesList, 0));
			}
			combineMusicSelectData.isRandomScore = true;
			list.Add(combineMusicSelectData);
		}

		private SortedList<int, List<CombineMusicSelectData>> CategoryTabGenre(int player, ref List<ReadOnlyCollection<CombineMusicSelectData>> musicList, out SortedList<int, string> nameList)
		{
			SortedList<int, List<CombineMusicSelectData>> dataList = new SortedList<int, List<CombineMusicSelectData>>();
			nameList = new SortedList<int, string>();
			HashSet<int> inputMusicIdList = new HashSet<int>();
			for (int i = 0; i < musicList.Count; i++)
			{
				for (int j = 0; j < musicList[i].Count; j++)
				{
					if (musicList[i][j].musicSelectData[(int)ScoreType].Difficulty == 0)
					{
						SetSortMusicData(musicList[i][j].musicSelectData[(int)ScoreType].MusicData.genreName.id, musicList[i][j], Singleton<DataManager>.Instance.GetMusicGenre(musicList[i][j].musicSelectData[(int)ScoreType].MusicData.genreName.id).genreNameTwoLine, ref dataList, ref nameList, ref inputMusicIdList);
					}
				}
			}
			SortedList<int, List<CombineMusicSelectData>> sortedList = new SortedList<int, List<CombineMusicSelectData>>();
			foreach (int key in dataList.Keys)
			{
				List<CombineMusicSelectData> sortedList2 = new List<CombineMusicSelectData>(dataList[key]);
				SetSortList(player, key + 1000, ref sortedList2);
				AddRandomData(ref sortedList2);
				sortedList[key] = new List<CombineMusicSelectData>(sortedList2);
			}
			return sortedList;
		}

		private SortedList<int, List<CombineMusicSelectData>> CategoryTabAll(int player, ref List<ReadOnlyCollection<CombineMusicSelectData>> musicList, out SortedList<int, string> nameList)
		{
			SortedList<int, List<CombineMusicSelectData>> dataList = new SortedList<int, List<CombineMusicSelectData>>();
			nameList = new SortedList<int, string>();
			HashSet<int> inputMusicIdList = new HashSet<int>();
			for (int i = 0; i < musicList.Count; i++)
			{
				for (int j = 0; j < musicList[i].Count; j++)
				{
					if (musicList[i][j].musicSelectData[(int)ScoreType].Difficulty == 0)
					{
						SetSortMusicData(0, musicList[i][j], Singleton<DataManager>.Instance.GetMusicGenre(199).genreNameTwoLine, ref dataList, ref nameList, ref inputMusicIdList);
					}
				}
			}
			SortedList<int, List<CombineMusicSelectData>> sortedList = new SortedList<int, List<CombineMusicSelectData>>();
			foreach (int key in dataList.Keys)
			{
				List<CombineMusicSelectData> sortedList2 = new List<CombineMusicSelectData>(dataList[key]);
				SetSortList(player, key + 1000, ref sortedList2);
				AddRandomData(ref sortedList2);
				sortedList[key] = new List<CombineMusicSelectData>(sortedList2);
			}
			return sortedList;
		}

		private SortedList<int, List<CombineMusicSelectData>> CategoryTabVersion(int player, ref List<ReadOnlyCollection<CombineMusicSelectData>> musicList, out SortedList<int, string> nameList)
		{
			SortedList<int, List<CombineMusicSelectData>> dataList = new SortedList<int, List<CombineMusicSelectData>>();
			nameList = new SortedList<int, string>();
			HashSet<int> inputMusicIdList = new HashSet<int>();
			foreach (ReadOnlyCollection<CombineMusicSelectData> music in musicList)
			{
				foreach (CombineMusicSelectData item in music)
				{
					for (ConstParameter.ScoreKind scoreKind = ConstParameter.ScoreKind.Standard; scoreKind <= ConstParameter.ScoreKind.Deluxe; scoreKind++)
					{
						if (item.musicSelectData[(int)scoreKind].Difficulty == 0)
						{
							StringID addVersion = item.musicSelectData[(int)scoreKind].MusicData.AddVersion;
							int id = item.musicSelectData[(int)scoreKind].MusicData.AddVersion.id;
							SetUnCombineSortMusicData(scoreKind, id, item, addVersion.str, ref dataList, ref nameList, ref inputMusicIdList);
						}
					}
				}
			}
			SortedList<int, List<CombineMusicSelectData>> sortedList = new SortedList<int, List<CombineMusicSelectData>>();
			foreach (int key in dataList.Keys)
			{
				List<CombineMusicSelectData> sortedList2 = new List<CombineMusicSelectData>(dataList[key]);
				SetSortList(player, key + 1000, ref sortedList2);
				AddRandomData(ref sortedList2);
				sortedList[key] = new List<CombineMusicSelectData>(sortedList2);
			}
			return sortedList;
		}

		private SortedList<int, List<CombineMusicSelectData>> CategoryTabLevel(int player, ref List<ReadOnlyCollection<CombineMusicSelectData>> musicList, out SortedList<int, string> nameList)
		{
			SortedList<int, List<CombineMusicSelectData>> sortedList = new SortedList<int, List<CombineMusicSelectData>>();
			nameList = new SortedList<int, string>();
			HashSet<int> hashSet = new HashSet<int>();
			for (int i = 0; i <= 4; i++)
			{
				for (int j = 0; j < musicList.Count; j++)
				{
					for (int k = 0; k < musicList[j].Count; k++)
					{
						for (ConstParameter.ScoreKind scoreKind = ConstParameter.ScoreKind.Standard; scoreKind <= ConstParameter.ScoreKind.Deluxe; scoreKind++)
						{
							if (musicList[j][k].musicSelectData[(int)scoreKind].Difficulty != 0)
							{
								continue;
							}
							int musicLevelID = musicList[j][k].musicSelectData[(int)scoreKind].ScoreData[i].musicLevelID;
							int iD = musicList[j][k].GetID(scoreKind);
							NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[iD];
							if (i >= 4 && !notesWrapper.IsEnable[4])
							{
								continue;
							}
							int num = iD * 100 + i;
							if (!hashSet.Contains(num))
							{
								MusicSelectDetailData msDetailData = _combineMusicDataList[j][k].msDetailData;
								msDetailData.difficultyId = i;
								msDetailData.musicId = _combineMusicDataList[j][k].GetID(scoreKind);
								int inputMusicId = -1;
								if (sortedList.ContainsKey(musicLevelID))
								{
									sortedList[musicLevelID].Add(new CombineMusicSelectData(msDetailData, ref inputMusicId, isOtherTypeInput: false));
								}
								else
								{
									nameList.Add(musicLevelID, "Lv." + ((MusicLevelID)musicLevelID).GetName());
									sortedList.Add(musicLevelID, new List<CombineMusicSelectData>
									{
										new CombineMusicSelectData(msDetailData, ref inputMusicId, isOtherTypeInput: false)
									});
								}
								if (inputMusicId == -1)
								{
									inputMusicId = num;
									hashSet.Add(inputMusicId);
								}
							}
						}
					}
				}
			}
			SortedList<int, List<CombineMusicSelectData>> sortedList2 = new SortedList<int, List<CombineMusicSelectData>>();
			foreach (int key in sortedList.Keys)
			{
				List<CombineMusicSelectData> sortedList3 = new List<CombineMusicSelectData>(sortedList[key]);
				SetSortList(player, key + 1000, ref sortedList3);
				AddRandomData(ref sortedList3);
				sortedList2[key] = new List<CombineMusicSelectData>(sortedList3);
			}
			return sortedList2;
		}

		private SortedList<int, List<CombineMusicSelectData>> CagegoryTabMusicName(int player, ref List<ReadOnlyCollection<CombineMusicSelectData>> musicList, out SortedList<int, string> nameList)
		{
			List<CombineMusicSelectData> list = new List<CombineMusicSelectData>();
			for (int i = 0; i < musicList.Count; i++)
			{
				list.AddRange(musicList[i]);
			}
			list.Sort((CombineMusicSelectData a, CombineMusicSelectData b) => string.Compare(a.musicSelectData[(int)ScoreType].MusicData.sortName, b.musicSelectData[(int)ScoreType].MusicData.sortName));
			SortedList<int, List<CombineMusicSelectData>> dataList = new SortedList<int, List<CombineMusicSelectData>>();
			nameList = new SortedList<int, string>();
			HashSet<int> inputMusicIdList = new HashSet<int>();
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].musicSelectData[(int)ScoreType].Difficulty > 0 || list[j].musicSelectData[(int)ScoreType].MusicData.sortName.Length == 0)
				{
					continue;
				}
				char c = list[j].musicSelectData[(int)ScoreType].MusicData.sortName[0];
				bool flag = false;
				for (int k = 0; k < 15; k++)
				{
					if (((SortMusicnameID)k).GetStartChar()[0] <= c && c <= ((SortMusicnameID)k).GetEndChar()[0])
					{
						SetSortMusicData(k, list[j], ((SortMusicnameID)k).GetName(), ref dataList, ref nameList, ref inputMusicIdList);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					SetSortMusicData(15, list[j], SortMusicnameID.NumSymbole.GetName(), ref dataList, ref nameList, ref inputMusicIdList);
				}
			}
			SortedList<int, List<CombineMusicSelectData>> sortedList = new SortedList<int, List<CombineMusicSelectData>>();
			foreach (int key in dataList.Keys)
			{
				List<CombineMusicSelectData> sortedList2 = new List<CombineMusicSelectData>(dataList[key]);
				SetSortList(player, key + 1000, ref sortedList2);
				AddRandomData(ref sortedList2);
				sortedList[key] = new List<CombineMusicSelectData>(sortedList2);
			}
			return sortedList;
		}

		private SortedList<int, List<CombineMusicSelectData>> CategoryTabRank(int player, ref List<ReadOnlyCollection<CombineMusicSelectData>> musicList, out SortedList<int, string> nameList)
		{
			SortedList<int, List<CombineMusicSelectData>> dataList = new SortedList<int, List<CombineMusicSelectData>>();
			nameList = new SortedList<int, string>();
			HashSet<int> inputMusicIdList = new HashSet<int>();
			foreach (ReadOnlyCollection<CombineMusicSelectData> music in musicList)
			{
				foreach (CombineMusicSelectData item in music)
				{
					for (ConstParameter.ScoreKind scoreKind = ConstParameter.ScoreKind.Standard; scoreKind <= ConstParameter.ScoreKind.Deluxe; scoreKind++)
					{
						int iD = item.GetID(scoreKind);
						int num = (int)CurrentDifficulty[player];
						if (num != 4 || IsRemasterEnableForMusicID(iD))
						{
							bool utageDoublePlayerScore = item.musicSelectData[(int)ScoreType].MusicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
							MusicClearrankID musicClearrankID = GameManager.GetClearRank((int)(GetUserScore(player, num, iD)?.achivement ?? 0), utageDoublePlayerScore);
							int num2 = (int)musicClearrankID;
							if (num2 <= 4)
							{
								num2 = 4;
								musicClearrankID = MusicClearrankID.Rank_BBB;
							}
							else if (num2 <= 7)
							{
								num2 = 7;
								musicClearrankID = MusicClearrankID.Rank_AAA;
							}
							SetUnCombineSortMusicData(scoreKind, num2, item, musicClearrankID.GetName(), ref dataList, ref nameList, ref inputMusicIdList);
						}
					}
				}
			}
			SortedList<int, List<CombineMusicSelectData>> sortedList = new SortedList<int, List<CombineMusicSelectData>>();
			foreach (int key in dataList.Keys)
			{
				List<CombineMusicSelectData> sortedList2 = new List<CombineMusicSelectData>(dataList[key]);
				SetSortList(player, key + 1000, ref sortedList2);
				AddRandomData(ref sortedList2);
				sortedList[key] = new List<CombineMusicSelectData>(sortedList2);
			}
			return sortedList;
		}

		private void SetSortMusicData(int id, CombineMusicSelectData data, string tabName, ref SortedList<int, List<CombineMusicSelectData>> dataList, ref SortedList<int, string> nameList, ref HashSet<int> inputMusicIdList)
		{
			if (IsPlayEnableMusic(data.GetID(ScoreType)) && !inputMusicIdList.Contains(data.GetID(ScoreType)))
			{
				int inputMusicId = -1;
				if (dataList.ContainsKey(id))
				{
					dataList[id].Add(new CombineMusicSelectData(data.msDetailData, ref inputMusicId));
				}
				else
				{
					nameList.Add(id, tabName);
					dataList.Add(id, new List<CombineMusicSelectData>
					{
						new CombineMusicSelectData(data.msDetailData, ref inputMusicId)
					});
				}
				if (inputMusicId != -1)
				{
					inputMusicIdList.Add(inputMusicId);
				}
			}
		}

		private void SetUnCombineSortMusicData(ConstParameter.ScoreKind type, int id, CombineMusicSelectData data, string tabName, ref SortedList<int, List<CombineMusicSelectData>> dataList, ref SortedList<int, string> nameList, ref HashSet<int> inputMusicIdList)
		{
			if (IsPlayEnableMusic(data.GetID(type)) && !inputMusicIdList.Contains(data.GetID(type)))
			{
				int inputMusicId = -1;
				data.msDetailData.musicId = data.GetID(type);
				if (dataList.ContainsKey(id))
				{
					dataList[id].Add(new CombineMusicSelectData(data.msDetailData, ref inputMusicId, isOtherTypeInput: false));
				}
				else
				{
					nameList.Add(id, tabName);
					dataList.Add(id, new List<CombineMusicSelectData>
					{
						new CombineMusicSelectData(data.msDetailData, ref inputMusicId, isOtherTypeInput: false)
					});
				}
				if (inputMusicId == -1)
				{
					inputMusicIdList.Add(data.GetID(type));
				}
			}
		}

		private bool IsPlayEnableMusic(int musicID)
		{
			if (Singleton<NotesListManager>.Instance.GetNotesList().ContainsKey(musicID) && Singleton<NotesListManager>.Instance.GetNotesList()[musicID].IsPlayable)
			{
				return true;
			}
			return false;
		}

		public MusicSelectData GetMusic(int diffIndex)
		{
			int num = CurrentMusicSelect + diffIndex;
			int num2 = CurrentCategorySelect;
			if (_combineMusicDataList[num2].Count == 0)
			{
				return null;
			}
			while (num >= _combineMusicDataList[num2].Count)
			{
				num -= _combineMusicDataList[num2].Count;
				num2 = ((num2 + 1 < _combineMusicDataList.Count) ? (num2 + 1) : 0);
			}
			while (num < 0)
			{
				num2 = ((num2 - 1 >= 0) ? (num2 - 1) : (_combineMusicDataList.Count - 1));
				num = _combineMusicDataList[num2].Count + num;
			}
			return _combineMusicDataList[num2][num].musicSelectData[(int)ScoreType];
		}

		public CombineMusicSelectData GetCombineMusic(int diffIndex)
		{
			int num = CurrentMusicSelect + diffIndex;
			int num2 = CurrentCategorySelect;
			if (_combineMusicDataList[num2].Count == 0)
			{
				return null;
			}
			while (num >= _combineMusicDataList[num2].Count)
			{
				num -= _combineMusicDataList[num2].Count;
				num2 = ((num2 + 1 < _combineMusicDataList.Count) ? (num2 + 1) : 0);
			}
			while (num < 0)
			{
				num2 = ((num2 - 1 >= 0) ? (num2 - 1) : (_combineMusicDataList.Count - 1));
				num = _combineMusicDataList[num2].Count + num;
			}
			return _combineMusicDataList[num2][num];
		}

		public GenreSelectData GetGenreSelectData(int player, int categoryIndex)
		{
			int num = CurrentCategorySelect + categoryIndex;
			if (num >= 0 && num < _genreSelectDataList[player].Count)
			{
				return _genreSelectDataList[player][num];
			}
			return null;
		}

		public GenreSelectData GetGenreSelectDataForMusicIndex(int player, int musicIndex)
		{
			int num = CurrentMusicSelect + musicIndex;
			int num2 = CurrentCategorySelect;
			if (_combineMusicDataList[num2].Count == 0)
			{
				return null;
			}
			while (num >= _combineMusicDataList[num2].Count)
			{
				num -= _combineMusicDataList[num2].Count;
				num2 = ((num2 + 1 < _combineMusicDataList.Count) ? (num2 + 1) : 0);
			}
			while (num < 0)
			{
				num2 = ((num2 - 1 >= 0) ? (num2 - 1) : (_combineMusicDataList.Count - 1));
				num = _combineMusicDataList[num2].Count + num;
			}
			if (num2 >= 0 && num2 < _genreSelectDataList[player].Count)
			{
				return _genreSelectDataList[player][num2];
			}
			return null;
		}

		public FriendSeasonData GetFriendSeasonData(int player)
		{
			FriendSeasonRankingManager.EventData eventData = Singleton<FriendSeasonRankingManager>.Instance.GetOpenSeasonEventData();
			FriendSeasonData result = new FriendSeasonData(-1, 0, "", "", "");
			if (eventData != null)
			{
				int nextRewardPoint = Singleton<FriendSeasonRankingManager>.Instance.GetNextRewardPoint(player);
				string pointReward = ((nextRewardPoint > 0) ? CommonMessageID.FriendSeasonSPToGet.GetName().Replace(CommonMessageID.FriendSeasonReplaceNumber.GetName(), nextRewardPoint.ToString()) : CommonMessageID.FriendSeasonRewardEarned.GetName());
				IEnumerable<Manager.UserDatas.UserFriendSeasonRanking> source = from t in Singleton<UserDataManager>.Instance.GetUserData(player).FriendSeasonRankingList
					where eventData.seasonId == t.seasonId
					select (t);
				int point = 0;
				if (source.Count() != 0)
				{
					point = source.First().point;
				}
				result.seasonNo = eventData.seasonNo;
				result.point = point;
				result.startTime = TimeManager.GetDateTime(eventData.eventStartUnixTime).ToString("yyyy/MM/dd");
				result.endTime = TimeManager.GetDateTime(eventData.eventEndUnixTime - 25200).ToString("yyyy/MM/dd");
				result.pointReward = pointReward;
			}
			return result;
		}

		public void ReCalcGenreSelectData()
		{
			OnSortChange(SortDecidePlayer, deployList: false);
		}

		public void ReCalcLevelSortData(bool deployList)
		{
			OnSortChange(SortDecidePlayer);
			CalcMonitorDifficulty(deployList);
		}

		public void CalcMonitorDifficulty(bool deployList)
		{
			for (int i = 0; i < MonitorArray.Length; i++)
			{
				if (IsLevelTab())
				{
					CombineMusicSelectData combineMusic = GetCombineMusic(0);
					if (combineMusic != null)
					{
						MonitorArray[i].ChangeDifficulty((MusicDifficultyID)combineMusic.musicSelectData[(int)ScoreType].Difficulty, deployList);
					}
				}
				else
				{
					MonitorArray[i].ChangeDifficulty(CurrentDifficulty[i], deployList);
				}
			}
		}

		public bool IsMusicBoundary(int diffIndex, out int overCount)
		{
			int num = CurrentMusicSelect + diffIndex;
			int num2 = CurrentCategorySelect;
			overCount = 0;
			if (_combineMusicDataList[num2].Count == 0)
			{
				return false;
			}
			if (num >= CombineMusicDataList[num2].Count)
			{
				while (num >= _combineMusicDataList[num2].Count)
				{
					num = num - _combineMusicDataList[num2].Count - 1;
					num2 = ((num2 + 1 < _combineMusicDataList.Count) ? (num2 + 1) : 0);
					overCount++;
				}
			}
			else if (num < -1)
			{
				while (num < 0)
				{
					overCount--;
					num2 = ((num2 - 1 >= 0) ? (num2 - 1) : (_combineMusicDataList.Count - 1));
					num = _combineMusicDataList[num2].Count + num + 1;
				}
			}
			if (num != _combineMusicDataList[num2].Count)
			{
				return num == -1;
			}
			return true;
		}

		public bool IsGenreBoundary(int localIndex, out int overCount)
		{
			int num = CurrentCategorySelect + localIndex;
			overCount = 0;
			if (_combineMusicDataList.Count == 0)
			{
				return false;
			}
			if (num >= _combineMusicDataList.Count)
			{
				while (num >= _combineMusicDataList.Count)
				{
					num = ((num + 1 < _combineMusicDataList.Count) ? (num + 1) : 0);
					num = num - _combineMusicDataList.Count - 1;
					overCount++;
				}
			}
			else if (num < -1)
			{
				while (num < 0)
				{
					overCount--;
					num = _combineMusicDataList.Count + num + 1;
				}
			}
			if (num != _combineMusicDataList.Count)
			{
				return num == -1;
			}
			return true;
		}

		public int GetDifficulty(int playerIndex, int musicIndex = 0)
		{
			if (IsLevelTab(musicIndex))
			{
				return GetDifficultyByLevel(musicIndex);
			}
			return GetCurrentDifficulty(playerIndex);
		}

		public int GetDifficultyByLevel(int diffIndex)
		{
			int num = CurrentMusicSelect + diffIndex;
			int num2 = CurrentCategorySelect;
			if (_combineMusicDataList[num2].Count == 0)
			{
				return 0;
			}
			while (num >= _combineMusicDataList[num2].Count)
			{
				num -= _combineMusicDataList[num2].Count;
				num2 = ((num2 + 1 < _combineMusicDataList.Count) ? (num2 + 1) : 0);
			}
			while (num < 0)
			{
				num2 = ((num2 - 1 >= 0) ? (num2 - 1) : (_combineMusicDataList.Count - 1));
				num = _combineMusicDataList[num2].Count + num;
			}
			if (_combineMusicDataList[num2][num].musicSelectData[(int)ScoreType] == null)
			{
				return 0;
			}
			return _combineMusicDataList[num2][num].musicSelectData[(int)ScoreType].Difficulty;
		}

		public LevelCategoryData GetLevelToListPositoin(int musicId, int difficulty)
		{
			return _levelCategoryPositionList[musicId][difficulty];
		}

		public int GetCurrentDifficulty(int monitorIndex)
		{
			return (int)CurrentDifficulty[monitorIndex];
		}

		public int GetDifficultySelectIndex(int playerIndex)
		{
			return DifficultySelectIndex[playerIndex];
		}

		public bool IsExtraFolder(int diffIndex)
		{
			string musicCategoryNameFromMusicIndex = GetMusicCategoryNameFromMusicIndex(diffIndex);
			return IsExtraFolder(musicCategoryNameFromMusicIndex);
		}

		public bool IsExtraFolder(string categoryName)
		{
			if (!categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(12).genreName) && !categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(4).genreName) && !categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(14).genreName) && !categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(300).genreName))
			{
				return categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(107).genreName);
			}
			return true;
		}

		private void SetSelectMusicRivalScoreData(int monitorIndex, int musicID, int difficulty)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
			UserScore userScore = GetUserScore(monitorIndex, difficulty, musicID);
			int achivement = -1;
			int dxScore = -1;
			if (userScore != null)
			{
				achivement = (int)userScore.achivement;
				dxScore = (int)userScore.deluxscore;
			}
			UserRivalScoreDataList selectRivalScoreDataList = userData.CreateUserRivalScoreData(musicID, difficulty, achivement, dxScore);
			selectRivalScoreDataList.Sort(UserRivalScoreData.CompRivalScoreAchievement);
			selectRivalScoreDataList.SetRivalScoreRankAchivement();
			userData.SetSelectMusicRivalScoreData(ref selectRivalScoreDataList);
		}

		public bool IsViewRivalScore(int diffIndex)
		{
			string musicCategoryNameFromMusicIndex = GetMusicCategoryNameFromMusicIndex(diffIndex);
			if (!IsRandomIndex() && !GameManager.IsKaleidxScopeMode)
			{
				return IsViewRivalScoreFolder(musicCategoryNameFromMusicIndex);
			}
			return false;
		}

		public bool IsViewRivalScoreFolder(string categoryName)
		{
			return !categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(198).genreName) && !categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(12).genreName) && !categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(4).genreName);
		}

		public bool IsMaiList(int musicIndex = 0)
		{
			string musicCategoryNameFromMusicIndex = GetMusicCategoryNameFromMusicIndex(musicIndex);
			return IsMaiList(musicCategoryNameFromMusicIndex);
		}

		public bool IsMaiList(string categoryName)
		{
			return !((categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(1).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(2).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(3).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(4).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(195).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(196).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(300).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(197).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(10).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(12).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(14).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(198).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(5).genreName) || categoryName.Contains(Singleton<DataManager>.Instance.GetMusicGenre(107).genreName)) | IsTournamentFolder(categoryName));
		}

		public bool IsClearRankList(string categoryName)
		{
			if (!categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(0).genreName) && !categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(1).genreName) && !categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(2).genreName) && !categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(3).genreName) && !categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(4).genreName) && !categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(5).genreName) && !categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(6).genreName) && !categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(7).genreName) && !categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(8).genreName) && !categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(9).genreName) && !categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(10).genreName) && !categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(11).genreName) && !categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(12).genreName))
			{
				return categoryName.Equals(Singleton<DataManager>.Instance.GetMusicClearRank(13).genreName);
			}
			return true;
		}

		public bool IsMaiListFromCategoryIndex(int categoryIndex = 0)
		{
			int num = CurrentCategorySelect + categoryIndex;
			if (num < 0 || num >= CategoryNameList.Count)
			{
				return false;
			}
			string categoryName = CategoryNameList[num];
			return IsMaiList(categoryName);
		}

		public bool IsSortEnableCategory(int musicIndex = 0)
		{
			return !GetMusicCategoryNameFromMusicIndex(musicIndex).Contains(Singleton<DataManager>.Instance.GetMusicGenre(198).genreName);
		}

		public bool IsLevelTab(int musicIndex = 0)
		{
			if (IsLevelCategory)
			{
				return IsMaiList(musicIndex);
			}
			return false;
		}

		public bool IsClearRankSetting()
		{
			return _categorySortSetting == SortTabID.Rank;
		}

		public int GetExtraPlayer(int diffIndex)
		{
			GhostManager.GhostTarget ghostTarget = GetCombineMusic(diffIndex).musicSelectData[(int)ScoreType].GhostTarget;
			int num = 0;
			if ((GhostManager.GhostTarget.MapGhost1_1P <= ghostTarget && ghostTarget <= GhostManager.GhostTarget.VsGhost15_1P) || ghostTarget == GhostManager.GhostTarget.BossGhost_1P || ghostTarget == GhostManager.GhostTarget.ReliefGhost_1P)
			{
				return 0;
			}
			if ((GhostManager.GhostTarget.MapGhost1_2P <= ghostTarget && ghostTarget <= GhostManager.GhostTarget.VsGhost15_2P) || ghostTarget == GhostManager.GhostTarget.BossGhost_2P || ghostTarget == GhostManager.GhostTarget.ReliefGhost_2P)
			{
				return 1;
			}
			return -1;
		}

		public GhostManager.GhostType GetGhostType(int musicIndex = 0)
		{
			GhostManager.GhostTarget ghostTarget = GetCombineMusic(musicIndex).musicSelectData[(int)ScoreType].GhostTarget;
			GhostManager.GhostType ghostType = GhostManager.GhostType.Invalid;
			if ((GhostManager.GhostTarget.MapGhost1_1P <= ghostTarget && ghostTarget <= GhostManager.GhostTarget.MapGhost3_1P) || (GhostManager.GhostTarget.MapGhost1_2P <= ghostTarget && ghostTarget <= GhostManager.GhostTarget.MapGhost3_2P))
			{
				return GhostManager.GhostType.Map;
			}
			if ((GhostManager.GhostTarget.VsGhost1_1P <= ghostTarget && ghostTarget <= GhostManager.GhostTarget.VsGhost15_1P) || (GhostManager.GhostTarget.VsGhost1_2P <= ghostTarget && ghostTarget <= GhostManager.GhostTarget.VsGhost15_2P))
			{
				return GhostManager.GhostType.Global;
			}
			if (GhostManager.GhostTarget.ReliefGhost_1P != ghostTarget)
			{
				switch (ghostTarget)
				{
				case GhostManager.GhostTarget.ReliefGhost_2P:
					break;
				case GhostManager.GhostTarget.BossGhost_1P:
				case GhostManager.GhostTarget.BossGhost_2P:
					return GhostManager.GhostType.Boss;
				default:
					return GhostManager.GhostType.Invalid;
				}
			}
			return GhostManager.GhostType.Global;
		}

		public bool IsReliefGhost(int musicIndex = 0)
		{
			GhostManager.GhostTarget ghostTarget = GetCombineMusic(musicIndex).musicSelectData[(int)ScoreType].GhostTarget;
			if (ghostTarget == GhostManager.GhostTarget.ReliefGhost_1P || ghostTarget == GhostManager.GhostTarget.ReliefGhost_2P)
			{
				return true;
			}
			return false;
		}

		public bool IsUtageMusicFolder(int index = 0)
		{
			return GetMusicCategoryNameFromMusicIndex(index).Contains(Singleton<DataManager>.Instance.GetMusicGenre(107).genreName);
		}

		public bool CanPlayMusic()
		{
			MusicSelectData music = GetMusic(0);
			if (music == null)
			{
				return false;
			}
			if (Singleton<DataManager>.Instance.IsLong(music.MusicData.longMusic) && (GameManager.IsFinalTrack(GameManager.MusicTrackNumber) || GameManager.IsFreedomMode))
			{
				return false;
			}
			return true;
		}

		public bool IsGhostFolder(int diffIndex)
		{
			return GetMusicCategoryNameFromMusicIndex(diffIndex).Contains(Singleton<DataManager>.Instance.GetMusicGenre(12).genreName);
		}

		public bool IsFavouriteMusicFolder(int index = 0)
		{
			return GetMusicCategoryNameFromMusicIndex(index).Contains(Singleton<DataManager>.Instance.GetMusicGenre(5).genreName);
		}

		public bool IsRecommendRateFolder(int diffIndex)
		{
			return GetMusicCategoryNameFromMusicIndex(diffIndex).Contains(Singleton<DataManager>.Instance.GetMusicGenre(4).genreName);
		}

		public bool IsRecommendSelectionFolder(int diffIndex)
		{
			return GetMusicCategoryNameFromMusicIndex(diffIndex).Contains(Singleton<DataManager>.Instance.GetMusicGenre(3).genreName);
		}

		public bool IsConnectionFolder(int index = 0)
		{
			return GetMusicCategoryNameFromMusicIndex(index).Contains(Singleton<DataManager>.Instance.GetMusicGenre(198).genreName);
		}

		public bool IsRatingFolder(int index = 0)
		{
			return GetMusicCategoryNameFromMusicIndex(index).Contains(Singleton<DataManager>.Instance.GetMusicGenre(14).genreName);
		}

		public bool IsMapTaskFolder(int index = 0)
		{
			return GetMusicCategoryNameFromMusicIndex(index).Contains(Singleton<DataManager>.Instance.GetMusicGenre(195).genreName);
		}

		public bool IsChallengeFolder(int index = 0)
		{
			return GetMusicCategoryNameFromMusicIndex(index).Contains(Singleton<DataManager>.Instance.GetMusicGenre(196).genreName);
		}

		public bool IsSpecialRomFolder(int index = 0)
		{
			return GetMusicCategoryNameFromMusicIndex(index).Contains(Singleton<DataManager>.Instance.GetMusicGenre(300).genreName);
		}

		public bool IsTournamentFolder(int index = 0)
		{
			string musicCategoryNameFromMusicIndex = GetMusicCategoryNameFromMusicIndex(index);
			return IsTournamentFolder(musicCategoryNameFromMusicIndex);
		}

		private bool IsTournamentFolder(string categoryName)
		{
			if (_combineTournamentDataListList != null)
			{
				foreach (KeyValuePair<int, ReadOnlyCollection<CombineMusicSelectData>> combineTournamentDataList in _combineTournamentDataListList)
				{
					int key = combineTournamentDataList.Key;
					if (Singleton<ScoreRankingManager>.Instance.ScoreRankings.ContainsKey(key))
					{
						string genreName = Singleton<ScoreRankingManager>.Instance.ScoreRankings[key].GenreName;
						if (categoryName.Contains(genreName))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		public int GetTournamentRankingID(int index = 0)
		{
			string musicCategoryNameFromMusicIndex = GetMusicCategoryNameFromMusicIndex(index);
			foreach (KeyValuePair<int, ReadOnlyCollection<CombineMusicSelectData>> combineTournamentDataList in _combineTournamentDataListList)
			{
				int key = combineTournamentDataList.Key;
				if (Singleton<ScoreRankingManager>.Instance.ScoreRankings.ContainsKey(key))
				{
					string genreName = Singleton<ScoreRankingManager>.Instance.ScoreRankings[key].GenreName;
					if (musicCategoryNameFromMusicIndex.Contains(genreName))
					{
						return key;
					}
				}
			}
			return -1;
		}

		private bool IsTournamentFolderForCategoryID(int categoryID)
		{
			int key = categoryID - 10000;
			return Singleton<ScoreRankingManager>.Instance.ScoreRankings.ContainsKey(key);
		}

		public bool IsOptionBoundary(int playerIndex, int diffIndex, out int overCount)
		{
			return ((OptionSelectSequence)_subSequenceArray[playerIndex][6]).IsOptionBoundary(diffIndex, out overCount);
		}

		public string GetOptionName(int playerIndex, int diffIndex, out OptionCategoryID category, out string value, out string detail, out string valueDetails, out string spriteKey, out bool isLeftButtonActive, out bool isRightButtonActive)
		{
			return ((OptionSelectSequence)_subSequenceArray[playerIndex][6]).GetCategory(diffIndex, out category, out value, out detail, out valueDetails, out spriteKey, out isLeftButtonActive, out isRightButtonActive);
		}

		public string GetOptionCategoryName(int playerIndex, int diffIndex)
		{
			return ((OptionSelectSequence)_subSequenceArray[playerIndex][6]).GetCategoryName(diffIndex);
		}

		public SortData GetSortData(SortRootID root)
		{
			SortData result = default(SortData);
			result.TargetName = root.GetName();
			result.SortTypeName = GetSortName(root);
			result.DetailName = GetSortDatails(root);
			return result;
		}

		public string GetCategoryName(int playerIndex, int diff)
		{
			string text = "";
			SubSequence subSequence = _currentPlayerSubSequence[playerIndex];
			if (subSequence == SubSequence.Option)
			{
				return ((OptionSelectSequence)_subSequenceArray[playerIndex][6]).GetCategoryName(diff);
			}
			return GetMusicCategoryNameFromGenreIndex(diff);
		}

		public string GetMusicCategoryNameFromMusicIndex(int musicIndex)
		{
			int num = ((musicIndex != 0) ? (CurrentMusicSelect + musicIndex) : 0);
			int num2 = CurrentCategorySelect;
			if (_combineMusicDataList.Count == 0)
			{
				return "";
			}
			if (_combineMusicDataList[num2].Count == 0)
			{
				return "";
			}
			while (num >= _combineMusicDataList[num2].Count)
			{
				num -= _combineMusicDataList[num2].Count;
				num2 = ((num2 + 1 < _combineMusicDataList.Count) ? (num2 + 1) : 0);
			}
			while (num < 0)
			{
				num2 = ((num2 - 1 >= 0) ? (num2 - 1) : (_combineMusicDataList.Count - 1));
				num = _combineMusicDataList[num2].Count + num;
			}
			return CategoryNameList[num2];
		}

		public string GetMusicCategoryNameFromGenreIndex(int genreIndex)
		{
			int num = CurrentCategorySelect + genreIndex;
			if (_combineMusicDataList.Count <= 0)
			{
				return CategoryNameList[num];
			}
			while (num >= _combineMusicDataList.Count)
			{
				num -= _combineMusicDataList.Count;
			}
			while (num < 0)
			{
				num = _combineMusicDataList.Count + num;
			}
			return CategoryNameList[num];
		}

		public PlaystatusTabID GetPlayStatus()
		{
			return _playStatusSetting;
		}

		public bool ScoreKindMove()
		{
			if (IsMaiList() && (IsVersionCategory || IsLevelCategory || IsRankCategory))
			{
				int iD = GetCombineMusic(0).GetID(ScoreType);
				int num = 0;
				num = ((iD >= 10000) ? (iD - 10000) : (iD + 10000));
				int difficultyID = 0;
				if (IsLevelCategory)
				{
					difficultyID = CombineMusicDataList[CurrentCategorySelect][CurrentMusicSelect].musicSelectData[(int)ScoreType].Difficulty;
				}
				return SetSortIndexToMaiList(num, difficultyID, isPosReset: false, isOtherTypeSearch: false);
			}
			return false;
		}

		public MedalData GetCategoryMedalData(int playerIndex, int diff)
		{
			int num;
			for (num = CurrentCategorySelect + diff; num >= CategoryNameList.Count; num -= CategoryNameList.Count)
			{
			}
			while (num < 0)
			{
				num = CategoryNameList.Count + num;
			}
			int currentDifficulty = GetCurrentDifficulty(playerIndex);
			return _categoryMedalList[playerIndex][num].MedalDatas[currentDifficulty];
		}

		public int GetCategoryGenruColor(int playerIndex, int diff)
		{
			int result = -1;
			if (_currentPlayerSubSequence[playerIndex] == SubSequence.Music && _categorySortSetting == SortTabID.Genre)
			{
				int num = CurrentCategorySelect + diff;
				if (CategoryNameList.Count > 0)
				{
					while (num >= CategoryNameList.Count)
					{
						num -= CategoryNameList.Count;
					}
					while (num < 0)
					{
						num = CategoryNameList.Count + num;
					}
				}
				result = _combineMusicDataList[num][0].musicSelectData[(int)ScoreType].MusicData.genreName.id;
			}
			return result;
		}

		public int GetCurrentMusicListMax()
		{
			return _combineMusicDataList[CurrentCategorySelect].Count;
		}

		public int GetCurrentListIndex(int playerIndex)
		{
			SubSequence subSequence = _currentPlayerSubSequence[playerIndex];
			if (subSequence == SubSequence.Option)
			{
				return ((OptionSelectSequence)_subSequenceArray[playerIndex][6]).CurrentOption;
			}
			return CurrentMusicSelect;
		}

		public int GetCurrentCategoryMax(int playerIndex)
		{
			SubSequence subSequence = _currentPlayerSubSequence[playerIndex];
			if (subSequence == SubSequence.Option)
			{
				return ((OptionSelectSequence)_subSequenceArray[playerIndex][6]).CurrentOptionCategory.GetCategoryMax();
			}
			return GetCurrentMusicListMax();
		}

		public Sprite GetTabSprite(GenreSelectData data)
		{
			return MonitorArray[0].GetTabSprite(data);
		}

		public Sprite[] GetCompIconSprite(MusicClearrankID rank, MusicSelectMonitor.FcapIconEnum fcap)
		{
			return MonitorArray[0].GetCompIconSprite(rank, fcap);
		}

		public int GetCurrentMenu(int playerIndex)
		{
			return (int)CurrentSelectMenu[playerIndex];
		}

		public float GetVolumeAmount(int playerIndex)
		{
			return Singleton<UserDataManager>.Instance.GetUserData(playerIndex).Option.HeadPhoneVolume.GetValue();
		}

		public UserData GetUserData(int playerIndex)
		{
			return Singleton<UserDataManager>.Instance.GetUserData(playerIndex);
		}

		public UserScore GetUserScore(int playerIndex, int difficulty, int musicId)
		{
			Singleton<UserDataManager>.Instance.GetUserData(playerIndex).ScoreDic[difficulty].TryGetValue(musicId, out var value);
			return value;
		}

		public MusicData GetMusicNotes(int musicID)
		{
			return Singleton<DataManager>.Instance.GetMusic(musicID);
		}

		public void CallWaitMessage(int playerIndex)
		{
			container.processManager.EnqueueMessage(playerIndex, WindowMessageID.PlayPreparationWait);
		}

		public void CallCancelMessage(int playerIndex)
		{
			if (playerIndex != -1)
			{
				playerIndex = ((playerIndex == 0) ? 1 : 0);
				if (Singleton<UserDataManager>.Instance.GetUserData(playerIndex).IsEntry)
				{
					container.processManager.EnqueueMessage(playerIndex, WindowMessageID.PlayPreparationCancel);
					IsPreparationCompletes[0] = (IsPreparationCompletes[1] = false);
					_isShowCancelMessage = true;
				}
				return;
			}
			for (int i = 0; i < MonitorArray.Length; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
				{
					container.processManager.EnqueueMessage(i, WindowMessageID.PlayPreparationCancel);
					IsPreparationCompletes[0] = (IsPreparationCompletes[1] = false);
					_isShowCancelMessage = true;
				}
			}
		}

		public void CallMessage(int playerIndex, WindowMessageID id)
		{
			container.processManager.EnqueueMessage(playerIndex, id);
		}

		public void CallMessage(WindowMessageID id)
		{
			for (int i = 0; i < MonitorArray.Length; i++)
			{
				if (IsEntry(i))
				{
					container.processManager.EnqueueMessage(i, id);
				}
			}
		}

		public void CloseWindow(int playerIndex = -1)
		{
			if (playerIndex == -1)
			{
				for (int i = 0; i < MonitorArray.Length; i++)
				{
					container.processManager.ForcedCloseWindow(i);
				}
			}
			else
			{
				container.processManager.ForcedCloseWindow(playerIndex);
			}
		}

		public Sprite GetOptionValueSprite(string key)
		{
			if (!_optionValueSprites.ContainsKey(key))
			{
				return _optionValueSprites["UI_OPT_00_00"];
			}
			return _optionValueSprites[key];
		}

		public Sprite GetSortValueSprite(SortRootID root)
		{
			string key = "";
			switch (root)
			{
			case SortRootID.Tab:
				key = _categorySortSetting.GetFilePath();
				break;
			case SortRootID.Music:
				key = _musicSortSetting.GetFilePath();
				break;
			case SortRootID.PlayStatus:
				key = _playStatusSetting.GetFilePath();
				break;
			}
			if (!_sortValueSprites.ContainsKey(key))
			{
				return _optionValueSprites["UI_OPT_00_00"];
			}
			return _sortValueSprites[key];
		}

		public Texture2D[] GetGenreTextureList(int index = 0)
		{
			Texture2D[] array = new Texture2D[8];
			if (Singleton<SpecialRomManager>.Instance.IsSpecialStage())
			{
				string jacketFileName = Singleton<SpecialRomManager>.Instance.GetJacketFileName();
				for (int i = 0; i < 8; i++)
				{
					array[i] = container.assetManager.GetJacketThumbTexture2D(jacketFileName);
				}
			}
			else
			{
				int num = _combineMusicDataList[CurrentCategorySelect].Count();
				if (IsMaiList() || IsFavouriteMusicFolder())
				{
					num--;
				}
				if (num != 0)
				{
					for (int j = 0; j < 8; j++)
					{
						CombineMusicSelectData combineMusicSelectData = _combineMusicDataList[CurrentCategorySelect][(j + index) % num];
						if (!combineMusicSelectData.isWaitConnectScore && !combineMusicSelectData.isRandomScore)
						{
							string thumbnailName = combineMusicSelectData.musicSelectData[(int)ScoreType].MusicData.thumbnailName;
							array[j] = container.assetManager.GetJacketThumbTexture2D(thumbnailName);
						}
					}
				}
			}
			return array;
		}

		public Texture2D GetGenreTexture(int index)
		{
			Texture2D result = null;
			if (Singleton<SpecialRomManager>.Instance.IsSpecialStage())
			{
				string jacketFileName = Singleton<SpecialRomManager>.Instance.GetJacketFileName();
				result = container.assetManager.GetJacketThumbTexture2D(jacketFileName);
			}
			else
			{
				int num = _combineMusicDataList[CurrentCategorySelect].Count();
				if (IsMaiList() || IsFavouriteMusicFolder())
				{
					num--;
				}
				if (num != 0)
				{
					CombineMusicSelectData combineMusicSelectData = _combineMusicDataList[CurrentCategorySelect][(index + 8 - 1) % num];
					if (!combineMusicSelectData.isWaitConnectScore && !combineMusicSelectData.isRandomScore)
					{
						string thumbnailName = combineMusicSelectData.musicSelectData[(int)ScoreType].MusicData.thumbnailName;
						result = container.assetManager.GetJacketThumbTexture2D(thumbnailName);
					}
				}
			}
			return result;
		}

		public SubSequence GetBeforeSubSeq(int playerIndex = -1)
		{
			int num = playerIndex;
			if (num == -1)
			{
				for (int i = 0; i < MonitorArray.Length; i++)
				{
					if (IsEntry(i))
					{
						num = i;
						break;
					}
				}
			}
			return _beforePlayerSubSequence[num];
		}

		public bool IsRemasterEnable(int index = 0)
		{
			int iD = GetCombineMusic(index).GetID(ScoreType);
			NotesWrapper notesWrapper = (Singleton<NotesListManager>.Instance.GetNotesList().ContainsKey(iD) ? Singleton<NotesListManager>.Instance.GetNotesList()[iD] : null);
			if (Singleton<SpecialRomManager>.Instance.IsTornamentMode() && Singleton<SpecialRomManager>.Instance.IsSpecialStage() && Singleton<SpecialRomManager>.Instance.HideScore)
			{
				foreach (int tournamentHideScore in Singleton<SpecialRomManager>.Instance.GetTournamentHideScoreList())
				{
					int num = tournamentHideScore / 100;
					int index2 = tournamentHideScore % 100;
					if (notesWrapper != null && num == iD)
					{
						notesWrapper.IsEnable[index2] = false;
					}
				}
			}
			if (notesWrapper == null)
			{
				return true;
			}
			if (notesWrapper.IsEnable[4])
			{
				return true;
			}
			return false;
		}

		private bool IsRemasterEnableForMusicID(int musicID)
		{
			if (!Singleton<NotesListManager>.Instance.GetNotesList().ContainsKey(musicID))
			{
				return true;
			}
			return Singleton<NotesListManager>.Instance.GetNotesList()[musicID]?.IsEnable[4] ?? false;
		}

		public bool IsMusicSeq(int player = -1)
		{
			if (player == -1)
			{
				for (int i = 0; i < _currentPlayerSubSequence.Length; i++)
				{
					if (IsEntry(i))
					{
						player = i;
						break;
					}
				}
			}
			if (player >= 0 && player < _currentPlayerSubSequence.Length && _currentPlayerSubSequence[player] == SubSequence.Music)
			{
				return true;
			}
			return false;
		}

		public bool IsGenreSeq(int player = -1)
		{
			if (player == -1)
			{
				for (int i = 0; i < _currentPlayerSubSequence.Length; i++)
				{
					if (IsEntry(i))
					{
						player = i;
						break;
					}
				}
			}
			if (player >= 0 && player < _currentPlayerSubSequence.Length && _currentPlayerSubSequence[player] == SubSequence.Genre)
			{
				return true;
			}
			return false;
		}

		public bool[] IsPlayableMusic(int musicID)
		{
			bool[] array = new bool[6];
			NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[musicID];
			for (MusicDifficultyID musicDifficultyID = MusicDifficultyID.Basic; musicDifficultyID <= MusicDifficultyID.ReMaster; musicDifficultyID++)
			{
				if (IsChallengeFolder() || IsMapTaskFolder())
				{
					array[(int)musicDifficultyID] = notesWrapper.IsEnable[(int)musicDifficultyID] && notesWrapper.IsExistsScore[(int)musicDifficultyID];
				}
				else
				{
					array[(int)musicDifficultyID] = notesWrapper.IsEnable[(int)musicDifficultyID] && notesWrapper.IsUnlock[(int)musicDifficultyID] && notesWrapper.IsExistsScore[(int)musicDifficultyID];
				}
				MusicData music = Singleton<DataManager>.Instance.GetMusic(musicID);
				if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber) && Singleton<DataManager>.Instance.IsLong(music.longMusic) && !GameManager.IsKaleidxScopeMode)
				{
					array[(int)musicDifficultyID] = false;
				}
			}
			return array;
		}

		public bool IsInputLocking(int monitorId)
		{
			return IsInputLock(monitorId);
		}

		public bool IsEntry(int playerIndex)
		{
			return Singleton<UserDataManager>.Instance.GetUserData(playerIndex).IsEntry;
		}

		public string GetSortName(SortRootID root)
		{
			string result = string.Empty;
			switch (root)
			{
			case SortRootID.Tab:
				result = _categorySortSetting.GetName();
				break;
			case SortRootID.Music:
				result = _musicSortSetting.GetName();
				break;
			case SortRootID.PlayStatus:
				result = _playStatusSetting.GetName();
				break;
			}
			return result;
		}

		public string GetSortDatails(SortRootID root)
		{
			string result = string.Empty;
			switch (root)
			{
			case SortRootID.Tab:
				result = _categorySortSetting.GetDetail();
				break;
			case SortRootID.Music:
				result = _musicSortSetting.GetDetail();
				break;
			case SortRootID.PlayStatus:
				result = _playStatusSetting.GetDetail();
				break;
			}
			return result;
		}

		public int GetSortValueIndex(SortRootID root)
		{
			int result = -1;
			switch (root)
			{
			case SortRootID.Tab:
				result = (int)_categorySortSetting;
				break;
			case SortRootID.Music:
				result = (int)_musicSortSetting;
				break;
			case SortRootID.PlayStatus:
				result = (int)_playStatusSetting;
				break;
			}
			return result;
		}

		public int GetSortMax(SortRootID root)
		{
			int result = -1;
			switch (root)
			{
			case SortRootID.Tab:
				result = SortTabID.End.GetEnd();
				break;
			case SortRootID.Music:
				result = SortMusicID.End.GetEnd();
				break;
			case SortRootID.PlayStatus:
				result = PlaystatusTabID.End.GetEnd();
				break;
			}
			return result;
		}

		public void AddSort(SortRootID root)
		{
			switch (root)
			{
			case SortRootID.Tab:
				_categorySortSetting = ((_categorySortSetting + 1 >= SortTabID.End) ? SortTabID.All : (_categorySortSetting + 1));
				break;
			case SortRootID.Music:
				_musicSortSetting = ((_musicSortSetting + 1 >= SortMusicID.End) ? SortMusicID.DxScore : (_musicSortSetting + 1));
				break;
			case SortRootID.PlayStatus:
				_playStatusSetting = ((_playStatusSetting + 1 >= PlaystatusTabID.End) ? PlaystatusTabID.DxScore : (_playStatusSetting + 1));
				break;
			}
		}

		public void SubSort(SortRootID root)
		{
			switch (root)
			{
			case SortRootID.Tab:
				_categorySortSetting = ((_categorySortSetting - 1 >= SortTabID.Genre) ? (_categorySortSetting - 1) : SortTabID.Genre);
				break;
			case SortRootID.Music:
				_musicSortSetting = ((_musicSortSetting - 1 >= SortMusicID.ID) ? (_musicSortSetting - 1) : SortMusicID.ID);
				break;
			case SortRootID.PlayStatus:
				_playStatusSetting = ((_playStatusSetting - 1 >= PlaystatusTabID.ClearNum) ? (_playStatusSetting - 1) : PlaystatusTabID.ClearNum);
				break;
			}
		}

		public void CharacterSelectReset(int playerIndex)
		{
			_characterSelectProces?.Reset(playerIndex);
		}

		public void NotificationCharacterSelectProcess()
		{
			for (int i = 0; i < 2; i++)
			{
				if (_currentPlayerSubSequence[i] == SubSequence.Character)
				{
					_characterSelectProces.Escape(i);
					MonitorArray[i].RetrunCharacterSelect();
				}
			}
		}

		public bool IsUseCharacterSelect(int monitorId)
		{
			return _isUseCharacterSelect[monitorId];
		}

		public void ClampMusicIndex()
		{
			int count = _combineMusicDataList[CurrentCategorySelect].Count;
			if (CurrentMusicSelect >= count)
			{
				CurrentMusicSelect = 0;
			}
		}

		public void ChangeBGM()
		{
			if (CurrentCategorySelect >= _combineMusicDataList.Count || CurrentMusicSelect >= _combineMusicDataList[CurrentCategorySelect].Count)
			{
				return;
			}
			switch (_combineMusicDataList[CurrentCategorySelect][CurrentMusicSelect].GetID(ScoreType))
			{
			case 2:
				SoundManager.PreviewEnd();
				if (Singleton<SpecialRomManager>.Instance.IsSpecialStage())
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, 60));
				}
				else
				{
					SoundManager.PlayBGM(Singleton<FestaManager>.Instance.GetEntryBgmEnum(), 2);
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, 137));
				}
				return;
			case 3:
				SoundManager.PreviewEnd();
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, 141));
				SoundManager.PlayBGM(Cue.BGM_RANDOM, 2);
				PlayingScoreID = 3;
				return;
			case 0:
				return;
			}
			SoundManager.StopBGM(2);
			CombineMusicSelectData combineMusicSelectData = _combineMusicDataList[CurrentCategorySelect][CurrentMusicSelect];
			PlayingScoreID = combineMusicSelectData.GetID(ScoreType) * 100 + combineMusicSelectData.musicSelectData[(int)ScoreType].Difficulty;
			if (Singleton<SpecialRomManager>.Instance.IsSpecialStage())
			{
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, 60));
				return;
			}
			int bpm = combineMusicSelectData.musicSelectData[(int)ScoreType].MusicData.bpm;
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, bpm));
			SoundManager.PreviewPlay(combineMusicSelectData.musicSelectData[(int)ScoreType].MusicData.cueName.id);
		}

		public void SetRandomIndex()
		{
			RandomSelected = false;
			if (IsRandomIndex())
			{
				int count = _combineMusicDataList[CurrentCategorySelect].Count;
				if (count >= 2)
				{
					int currentMusicSelect = Random.Range(0, count - 1);
					CurrentMusicSelect = currentMusicSelect;
					ChangeBGM();
					RandomSelected = true;
				}
			}
		}

		public void ReturnRandomIndex()
		{
			if (RandomSelected)
			{
				CurrentMusicSelect = _combineMusicDataList[CurrentCategorySelect].Count - 1;
				ChangeBGM();
				RandomSelected = false;
			}
		}

		public bool IsRandomIndex()
		{
			int count = _combineMusicDataList.Count;
			int num = 0;
			bool flag = false;
			if (CurrentCategorySelect < count)
			{
				num = _combineMusicDataList[CurrentCategorySelect].Count;
				if (CurrentMusicSelect < num)
				{
					flag = _combineMusicDataList[CurrentCategorySelect][CurrentMusicSelect].isRandomScore;
				}
			}
			return (IsMaiList() || IsFavouriteMusicFolder()) && flag;
		}

		public bool IsRandomSelected()
		{
			return RandomSelected;
		}

		public void ChangeTargetRate()
		{
			if (IsRecommendRateFolder(0))
			{
				CombineMusicSelectData combineMusicSelectData = _combineMusicDataList[CurrentCategorySelect][CurrentMusicSelect];
				int ratingPlayer = combineMusicSelectData.musicSelectData[(int)ScoreType].RatingPlayer;
				int iD = combineMusicSelectData.GetID(ScoreType);
				int num = combineMusicSelectData.msDetailData.difficultyId;
				for (int i = 0; i < MonitorArray.Length; i++)
				{
					if (i != ratingPlayer)
					{
						MonitorArray[i].SetTargetRateActive(active: false);
						continue;
					}
					int num2 = DifficultySelectIndex[i];
					if (num2 >= 0)
					{
						num = num2;
					}
					List<Net.VO.Mai2.UserRecommendRateMusic> obj = _rateMusicList[i];
					uint num3 = 0u;
					foreach (Net.VO.Mai2.UserRecommendRateMusic item in obj)
					{
						if (item.musicId == iD && item.level == num)
						{
							num3 = (uint)item.averageAchievement;
							break;
						}
					}
					if (num3 != 0)
					{
						MonitorArray[i].SetTargetRateActive(active: true);
						MonitorArray[i].SetTargetRate(num3);
					}
					else
					{
						MonitorArray[i].SetTargetRateActive(active: false);
					}
				}
			}
			else
			{
				for (int j = 0; j < MonitorArray.Length; j++)
				{
					MonitorArray[j].SetTargetRateActive(active: false);
				}
			}
		}

		public void SetTargetRate(int monitorId)
		{
			if (IsRecommendRateFolder(0))
			{
				CombineMusicSelectData combineMusicSelectData = _combineMusicDataList[CurrentCategorySelect][CurrentMusicSelect];
				int ratingPlayer = combineMusicSelectData.musicSelectData[(int)ScoreType].RatingPlayer;
				int iD = combineMusicSelectData.GetID(ScoreType);
				int num = combineMusicSelectData.msDetailData.difficultyId;
				if (monitorId != ratingPlayer)
				{
					MonitorArray[monitorId].SetTargetRateActive(active: false);
					return;
				}
				int num2 = DifficultySelectIndex[monitorId];
				if (num2 >= 0)
				{
					num = num2;
				}
				List<Net.VO.Mai2.UserRecommendRateMusic> obj = _rateMusicList[monitorId];
				uint num3 = 0u;
				foreach (Net.VO.Mai2.UserRecommendRateMusic item in obj)
				{
					if (item.musicId == iD && item.level == num)
					{
						num3 = (uint)item.averageAchievement;
						break;
					}
				}
				if (num3 != 0)
				{
					MonitorArray[monitorId].SetTargetRateActive(active: true);
					MonitorArray[monitorId].SetTargetRate(num3);
				}
				else
				{
					MonitorArray[monitorId].SetTargetRateActive(active: false);
				}
			}
			else
			{
				MonitorArray[monitorId].SetTargetRateActive(active: false);
			}
		}

		public void SetTargetRateActive(bool active)
		{
			for (int i = 0; i < MonitorArray.Length; i++)
			{
				MonitorArray[i].SetTargetRateActive(active);
			}
		}

		public void SetTargetRateActive(int monitorId, bool active)
		{
			MonitorArray[monitorId].SetTargetRateActive(active);
		}

		public void CheckTrialInfo()
		{
			if (TrialPlayIndex >= 1)
			{
				for (int i = 0; i < MonitorArray.Length; i++)
				{
					if (!Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
					{
						MonitorArray[i].FadeInTrial2pInfoView(TrialPlayIndex - 1);
						MonitorArray[i].ActivateMaintenanceInformation(isActive: false);
						SoundManager.PlaySE(Cue.SE_INFO_NORMAL, 2);
						break;
					}
				}
				return;
			}
			for (int j = 0; j < MonitorArray.Length; j++)
			{
				if (!Singleton<UserDataManager>.Instance.GetUserData(j).IsEntry)
				{
					MonitorArray[j].FadeOutTrial2pInfoView();
					MonitorArray[j].ActivateMaintenanceInformation(isActive: true);
					break;
				}
			}
		}

		private void SetConnectData()
		{
			_connectCombineMusicDataList.Clear();
			IsConnectCategoryEnable = false;
			if (RecruitData != null)
			{
				int musicID = RecruitData.MusicID;
				CombineMusicSelectData combineMusicSelectData = new CombineMusicSelectData();
				MusicData music = Singleton<DataManager>.Instance.GetMusic(musicID);
				List<Notes> notesList = Singleton<NotesListManager>.Instance.GetNotesList()[musicID].NotesList;
				if (musicID < 10000)
				{
					combineMusicSelectData.existStandardScore = true;
				}
				else if (10000 < musicID && musicID < 20000)
				{
					combineMusicSelectData.existDeluxeScore = true;
				}
				for (int i = 0; i < 2; i++)
				{
					combineMusicSelectData.musicSelectData.Add(new MusicSelectData(music, notesList, 0));
				}
				_connectCombineMusicDataList.Add(combineMusicSelectData);
				string thumbnailName = music.thumbnailName;
				for (int j = 0; j < MonitorArray.Length; j++)
				{
					if (IsEntry(j))
					{
						MonitorArray[j].SetRecruitInfo(thumbnailName);
						SoundManager.PlaySE(Cue.SE_INFO_NORMAL, j);
					}
				}
				IsConnectingMusic = true;
			}
			else
			{
				CombineMusicSelectData combineMusicSelectData2 = new CombineMusicSelectData();
				for (int k = 0; k < 2; k++)
				{
					combineMusicSelectData2.musicSelectData.Add(null);
				}
				combineMusicSelectData2.isWaitConnectScore = true;
				_connectCombineMusicDataList.Add(combineMusicSelectData2);
				IsConnectingMusic = false;
			}
			if (MonitorArray == null)
			{
				return;
			}
			for (int l = 0; l < MonitorArray.Length; l++)
			{
				if (_currentPlayerSubSequence[l] != 0)
				{
					continue;
				}
				MonitorArray[l].SetDeployList(isAnimation: false);
				if (IsConnectionFolder())
				{
					ChangeBGM();
					if (IsEntry(l))
					{
						MonitorArray[l].SetVisibleButton(IsConnectingMusic, InputManager.ButtonSetting.Button04);
						MonitorArray[l].CheckLongMusicCaution();
					}
				}
			}
		}

		private void reinputConnectCombineData()
		{
			_combineMusicDataList.RemoveAt(_combineMusicDataList.Count - 1);
			for (int i = 0; i < MonitorArray.Length; i++)
			{
				_genreSelectDataList[i].RemoveAt(_genreSelectDataList[i].Count - 1);
			}
			InputGenreSelectData(new ReadOnlyCollection<CombineMusicSelectData>(_connectCombineMusicDataList), Singleton<DataManager>.Instance.GetMusicGenre(198).name.id, isExtra: true);
			_combineMusicDataList.Add(new ReadOnlyCollection<CombineMusicSelectData>(_connectCombineMusicDataList));
		}

		private bool IsConnectStart()
		{
			if (!IsConnectingMusic)
			{
				RecruitInfo recruitInfo = Manager.Party.Party.Party.Get().GetRecruitListWithoutMe().FirstOrDefault();
				if (recruitInfo != null)
				{
					RecruitData = new RecruitInfo(recruitInfo);
					SetConnectData();
					return true;
				}
			}
			else
			{
				RecruitInfo recruitInfo2 = Manager.Party.Party.Party.Get().GetRecruitListWithoutMe().FirstOrDefault();
				if (recruitInfo2 != null && RecruitData.MechaInfo.GetIpAddress() != recruitInfo2.MechaInfo.GetIpAddress())
				{
					RecruitData = new RecruitInfo(recruitInfo2);
					SetConnectData();
					return true;
				}
			}
			return false;
		}

		private bool IsConnectStop()
		{
			if (IsConnectingMusic && Manager.Party.Party.Party.Get().GetRecruitListWithoutMe().FirstOrDefault() == null)
			{
				RecruitData = null;
				SetConnectData();
				return true;
			}
			return false;
		}

		private void PartyExec()
		{
			if (!Manager.Party.Party.Party.Get().IsHost() && !Manager.Party.Party.Party.Get().IsClient())
			{
				if (Manager.Party.Party.Party.Get().IsRequest() || Manager.Party.Party.Party.Get().IsConnect())
				{
					return;
				}
				if (IsConnectStop() || IsConnectStart())
				{
					reinputConnectCombineData();
				}
				if (RecruitData != null && JoinActive)
				{
					UserData[] array = new UserData[2]
					{
						new UserData(),
						new UserData()
					};
					for (int i = 0; i < 2; i++)
					{
						UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
						array[i].SetEntry(userData.IsEntry);
						array[i].Detail.UserID = userData.Detail.UserID;
						array[i].Detail.UserName = userData.Detail.UserName;
						array[i].Detail.ViewIconID = userData.Detail.ViewIconID;
						UserData.UserIDType userType = ((TrialPlayIndex >= 1 && !userData.IsEntry) ? UserData.UserIDType.Trial : userData.UserType);
						array[i].UserType = userType;
					}
					MusicDifficultyID[] fumenDifs = new MusicDifficultyID[2]
					{
						CurrentDifficulty[0],
						CurrentDifficulty[1]
					};
					Manager.Party.Party.Party.Get().SelectMusic();
					Manager.Party.Party.Party.Get().StartJoin(RecruitData.IpAddress, new MechaInfo(array, fumenDifs, GetCombineMusic(0).GetID(ScoreType)));
					JoinActive = false;
				}
				if (RecruitActive)
				{
					UserData[] array2 = new UserData[2]
					{
						new UserData(),
						new UserData()
					};
					for (int j = 0; j < 2; j++)
					{
						UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(j);
						array2[j].SetEntry(userData2.IsEntry);
						array2[j].Detail.UserID = userData2.Detail.UserID;
						array2[j].Detail.UserName = userData2.Detail.UserName;
						array2[j].Detail.ViewIconID = userData2.Detail.ViewIconID;
						UserData.UserIDType userType2 = ((TrialPlayIndex >= 1 && !userData2.IsEntry) ? UserData.UserIDType.Trial : userData2.UserType);
						array2[j].UserType = userType2;
					}
					MusicDifficultyID[] fumenDifs2 = new MusicDifficultyID[2]
					{
						(MusicDifficultyID)DifficultySelectIndex[0],
						(MusicDifficultyID)DifficultySelectIndex[1]
					};
					Manager.Party.Party.Party.Get().StartRecruit(new MechaInfo(array2, fumenDifs2, GetCombineMusic(0).GetID(ScoreType)), RecruitStance.OnlyFriend);
					RecruitActive = false;
				}
				if (PrepareFinish)
				{
					ConnectMusicAllDecide = true;
				}
			}
			else if (Manager.Party.Party.Party.Get().IsHost())
			{
				if (IsConnectStop() || IsConnectStart())
				{
					reinputConnectCombineData();
				}
				if (RecruitCancel)
				{
					Manager.Party.Party.Party.Get().CancelBothRecruitJoin();
					RecruitCancel = false;
					_clientFinishDeploy = false;
					_connectNum = 0;
					return;
				}
				if (PrepareFinish)
				{
					if (IsActiveJoined())
					{
						if (IsClientFinishSetting())
						{
							Manager.Party.Party.Party.Get().GoToTrackStart();
						}
						else
						{
							Manager.Party.Party.Party.Get().GoToTrackStart();
						}
					}
					else
					{
						Manager.Party.Party.Party.Get().Wait();
					}
					ConnectMusicAllDecide = true;
				}
				if (!_clientFinishDeploy && IsClientFinishSetting())
				{
					for (int k = 0; k < MonitorArray.Length; k++)
					{
						if (_currentPlayerSubSequence[k] == SubSequence.Menu && !IsPreparationCompletes[k])
						{
							MonitorArray[k].SetMenuReset();
						}
					}
					_clientFinishDeploy = true;
				}
				if (_connectNum != Manager.Party.Party.Party.Get().GetEntryNumber())
				{
					for (int l = 0; l < MonitorArray.Length; l++)
					{
						if (_currentPlayerSubSequence[l] == SubSequence.Menu && !IsPreparationCompletes[l])
						{
							MonitorArray[l].SetMenuReset();
						}
					}
					IEnumerable<MechaInfo> joinMembersWithoutMe = Manager.Party.Party.Party.Get().GetPartyMemberInfo().GetJoinMembersWithoutMe();
					if (_connectNum < Manager.Party.Party.Party.Get().GetEntryNumber())
					{
						foreach (MechaInfo item in joinMembersWithoutMe)
						{
							int num = 0;
							Texture2D[] array3 = new Texture2D[MonitorArray.Length];
							string[] array4 = new string[MonitorArray.Length];
							string[] array5 = new string[MonitorArray.Length];
							for (int m = 0; m < MonitorArray.Length; m++)
							{
								if (item.Entrys[num])
								{
									array3[m] = container.assetManager.GetIconTexture2D(num + 2, item.IconIDs[num]);
									array4[m] = num + 2 + 1 + "P";
									array5[m] = item.UserNames[num];
								}
								else
								{
									array3[m] = null;
									array4[m] = "";
									array5[m] = "";
								}
								num++;
							}
							for (int n = 0; n < MonitorArray.Length; n++)
							{
								if (IsEntry(n))
								{
									MonitorArray[n].SetConnectingInfo(array3, array4, array5);
									SoundManager.PlaySE(Cue.SE_INFO_NORMAL, n);
								}
							}
						}
						_clientFinishDeploy = false;
					}
					else
					{
						for (int num2 = 0; num2 < MonitorArray.Length; num2++)
						{
							if (IsEntry(num2) && !ConnectMusicAllDecide)
							{
								MonitorArray[num2].SetCancelInfo();
								SoundManager.PlaySE(Cue.SE_INFO_NORMAL, num2);
							}
						}
					}
					_connectNum = Manager.Party.Party.Party.Get().GetEntryNumber();
				}
				UpdateChangeInfo();
			}
			else
			{
				if (!Manager.Party.Party.Party.Get().IsClient() || Manager.Party.Party.Party.Get().IsRequest())
				{
					return;
				}
				if (IsHostGameStart())
				{
					ConnectMusicAllDecide = true;
					if (!PrepareFinish)
					{
						OnGameStart();
						ChangeUserInfo();
						if (!_isHostWait)
						{
							CallMessage(WindowMessageID.MusicSelectForceTrackStart);
						}
						else
						{
							CloseWindow();
						}
					}
					PrepareFinish = false;
					RecruitCancel = false;
				}
				else if (IsHostDisconnect())
				{
					Manager.Party.Party.Party.Get().CancelBothRecruitJoin();
					PrepareFinish = false;
					RecruitCancel = false;
					_isHostWait = false;
					CallMessage(WindowMessageID.MusicSelectCanceRecruit);
					IsForceMusicBack = true;
					IsPreparationCompletes[0] = (IsPreparationCompletes[1] = false);
					IsForceMusicBackConfirm[0] = (IsForceMusicBackConfirm[1] = false);
					MonitorArray[0].CloseConnectCancelWarning();
					MonitorArray[1].CloseConnectCancelWarning();
					container.processManager.SetTimerSecurity(10, 0, TimerCountUp);
				}
				else if (_isTimeUpConnect)
				{
					Manager.Party.Party.Party.Get().FinishSetting();
					PrepareFinish = false;
					_isHostWait = true;
					_isTimeUpConnect = false;
					CallMessage(WindowMessageID.MusicSelectWaitToHost);
					container.processManager.SetTimerSecurity(0, 0, TimerCountUp);
				}
				else if (PrepareFinish)
				{
					Manager.Party.Party.Party.Get().FinishSetting();
					PrepareFinish = false;
					_isHostWait = true;
					CallMessage(WindowMessageID.MusicSelectWaitToHost);
				}
				else if (RecruitCancel)
				{
					Manager.Party.Party.Party.Get().CancelBothRecruitJoin();
					RecruitCancel = false;
				}
				UpdateChangeInfo();
			}
		}

		private void UpdateChangeInfo()
		{
			IEnumerable<MechaInfo> joinMembersWithoutMe = Manager.Party.Party.Party.Get().GetPartyMemberInfo().GetJoinMembersWithoutMe();
			bool flag = false;
			foreach (MechaInfo item in joinMembersWithoutMe)
			{
				for (int i = 0; i < item.Entrys.Length; i++)
				{
					if (item.Entrys[i] && _otherDifficulty[i] != (MusicDifficultyID)item.FumenDifs[i])
					{
						_otherDifficulty[i] = (MusicDifficultyID)item.FumenDifs[i];
						flag = true;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			for (int j = 0; j < MonitorArray.Length; j++)
			{
				if (_currentPlayerSubSequence[j] == SubSequence.Menu && !IsPreparationCompletes[j])
				{
					MonitorArray[j].SetMenuReset();
				}
			}
		}

		public void ChangeUserInfo()
		{
			UserData[] array = new UserData[2]
			{
				new UserData(),
				new UserData()
			};
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				array[i].SetEntry(userData.IsEntry);
				array[i].Detail.UserID = userData.Detail.UserID;
				array[i].Detail.UserName = userData.Detail.UserName;
				array[i].Detail.ViewIconID = userData.Detail.ViewIconID;
				UserData.UserIDType userType = ((TrialPlayIndex >= 1 && !userData.IsEntry) ? UserData.UserIDType.Trial : userData.UserType);
				array[i].UserType = userType;
			}
			MusicDifficultyID[] fumenDifs = new MusicDifficultyID[2]
			{
				(MusicDifficultyID)DifficultySelectIndex[0],
				(MusicDifficultyID)DifficultySelectIndex[1]
			};
			Manager.Party.Party.Party.Get().SendMechaInfo(new MechaInfo(array, fumenDifs, GetCombineMusic(0).GetID(ScoreType)));
		}

		private bool IsJoinedFromClient()
		{
			bool result = false;
			foreach (MechaInfo item in Manager.Party.Party.Party.Get().GetPartyMemberInfo().GetJoinMembersWithoutMe())
			{
				_ = item;
				result = true;
			}
			return result;
		}

		public bool IsClientFinishSetting()
		{
			int entryNumber = Manager.Party.Party.Party.Get().GetEntryNumber();
			int num = 0;
			PartyMemberState partyMemberState = Manager.Party.Party.Party.Get().GetPartyMemberState();
			for (int i = 0; i < partyMemberState.StateList.Length; i++)
			{
				if (partyMemberState.GetState(i) != 0 && partyMemberState.GetState(i) == PartyPartyClientStateID.FinishSetting)
				{
					num++;
				}
			}
			return entryNumber - 1 <= num;
		}

		public bool IsActiveJoined()
		{
			return Manager.Party.Party.Party.Get().GetEntryNumber() > 1;
		}

		private bool IsHostGameStart()
		{
			if (Manager.Party.Party.Party.Get().IsClient())
			{
				return Manager.Party.Party.Party.Get().IsClientToReady();
			}
			return false;
		}

		private bool IsHostDisconnect()
		{
			return !Manager.Party.Party.Party.Get().IsJoinAndActive();
		}

		private bool IsJoinConnect()
		{
			return Manager.Party.Party.Party.Get().GetClientStateID() == PartyPartyClientStateID.Connect;
		}

		private bool IsJoinRequest()
		{
			return Manager.Party.Party.Party.Get().GetClientStateID() == PartyPartyClientStateID.Request;
		}

		public bool CanUnlockUtage()
		{
			if (_canUnlockUtage1P == ConstParameter.ResultOfUnlockUtageJudgement.Lock || _canUnlockUtage2P == ConstParameter.ResultOfUnlockUtageJudgement.Lock)
			{
				return false;
			}
			return true;
		}

		private void DebugTest()
		{
			_combineMusicDataList.Clear();
			CategoryNameList.Clear();
			List<CombineMusicSelectData> list = new List<CombineMusicSelectData>();
			MusicData music = Singleton<DataManager>.Instance.GetMusic(381);
			list.Add(new CombineMusicSelectData(music.GetID(), 3));
			_combineMusicDataList.Add(new ReadOnlyCollection<CombineMusicSelectData>(list));
			list = new List<CombineMusicSelectData>();
			music = Singleton<DataManager>.Instance.GetMusic(125);
			list.Add(new CombineMusicSelectData(music.GetID(), 3));
			_combineMusicDataList.Add(new ReadOnlyCollection<CombineMusicSelectData>(list));
			list = new List<CombineMusicSelectData>();
			music = Singleton<DataManager>.Instance.GetMusic(792);
			list.Add(new CombineMusicSelectData(music.GetID(), 3));
			_combineMusicDataList.Add(new ReadOnlyCollection<CombineMusicSelectData>(list));
			list = new List<CombineMusicSelectData>();
			music = Singleton<DataManager>.Instance.GetMusic(125);
			list.Add(new CombineMusicSelectData(music.GetID(), 3));
			_combineMusicDataList.Add(new ReadOnlyCollection<CombineMusicSelectData>(list));
			string[] array = new string[4] { "ケース１", "ケース２", "ケース３", "ケース４" };
			foreach (string item in array)
			{
				CategoryNameList.Add(item);
			}
			CategoryMedal();
		}
	}
}
