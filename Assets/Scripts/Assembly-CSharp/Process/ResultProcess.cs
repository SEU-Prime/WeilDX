using System;
using System.Collections.Generic;
using DB;
using Datas.DebugData;
using Game;
using IO;
using MAI2.Util;
using MAI2System;
using Mai2.Mai2Cue;
using Mai2.Voice_Partner_000001;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Monitor;
using Monitor.Result;
using UI;
using UnityEngine;

namespace Process
{
	public class ResultProcess : ProcessBase
	{
		public enum ResultSequence
		{
			Init,
			Start,
			Staging,
			Convention,
			Update,
			GhostResult,
			Release
		}

		public enum ResultStagingSequence
		{
			Init,
			Staging,
			SyncWait,
			End
		}

		public enum ResultScoreViewType
		{
			VSResult,
			ScoreDetail,
			RivalScore
		}

		private readonly string[] _derakkumaMessages = new string[5]
		{
			CommonMessageID.ResultKumaMessage01.GetName(),
			CommonMessageID.ResultKumaMessage02.GetName(),
			CommonMessageID.ResultKumaMessage03.GetName(),
			CommonMessageID.ResultKumaMessage04.GetName(),
			CommonMessageID.ResultKumaMessage05.GetName()
		};

		private ResultSequence _sequence;

		private float _timer;
		private float _autoResultButton;
		private float _autoResultNext;

		private bool _isConvention;

		private bool _conventionSkipEnable;

		private float _conventionSkipWaitTimer;

		private ResultMonitor[] _monitors;

		private GameObject _leftInstance;

		private GameObject _rightInstance;

		private UserData[] _userData;

		private UserScore[] _userScores;

		private GameScoreList[] _gameScoreLists;

		private GameScoreList[,] _conventionScores;

		private DebugGameScoreListData[] _debugGameScore;

		private int _musicID;

		private bool[] _isSinglePlay;

		private float[] _waitTimers;

		private float[] _touchWaitTimers;

		private float[] _waitMissionClearTimer;

		private bool[] _isInitMissionClearAnim;

		private bool[] _isFinishMissionClearAnim;

		private uint[] _rateAchivementScore;

		private int[] _touchCounter;

		private bool[] _isNewRecord;

		private ResultScoreViewType[] _resultScoreViewType;

		private bool[] _isButtonActive;

		private bool[] _isNextWait;

		private bool _isDebug;

		private int[] _prevHighestRating;

		private FriendBattleResultProcess _battleResultProcess;

		private bool _isGhostResult;

		private bool _initiative;

		private bool[] _isHideScore = new bool[2];

		public ResultStagingSequence[] StagingSequence { get; private set; }

		public ResultProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public ResultStagingSequence GetStagingSequence(int index)
		{
			return StagingSequence[index];
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/Result/ResultProcess");
			_initiative = true;
			_leftInstance = CreateInstanceAndSetParent(prefs, container.LeftMonitor);
			_rightInstance = CreateInstanceAndSetParent(prefs, container.RightMonitor);
			DebugGameScoreList debugGameScoreList = null;
			for (int i = 0; i < 2; i++)
			{
				debugGameScoreList = Singleton<GamePlayManager>.Instance.GetDebugGameScore(i);
				if (debugGameScoreList != null)
				{
					break;
				}
			}
			if (debugGameScoreList == null)
			{
				_musicID = GameManager.SelectMusicID[0];
			}
			else
			{
				_musicID = debugGameScoreList.GameScoreData[GameManager.MusicTrackNumber - 1].Score.id;
			}
			MusicData music = Singleton<DataManager>.Instance.GetMusic(_musicID);
			Texture2D jacketThumbTexture2D = container.assetManager.GetJacketThumbTexture2D(music.thumbnailName);
			_monitors = new ResultMonitor[2]
			{
				_leftInstance.GetComponent<ResultMonitor>(),
				_rightInstance.GetComponent<ResultMonitor>()
			};
			_userData = new UserData[4];
			_userScores = new UserScore[4];
			_gameScoreLists = new GameScoreList[4];
			_debugGameScore = new DebugGameScoreListData[4];
			_conventionScores = new GameScoreList[_monitors.Length, 4];
			StagingSequence = new ResultStagingSequence[2];
			_rateAchivementScore = new uint[2];
			_isNewRecord = new bool[2];
			_resultScoreViewType = new ResultScoreViewType[2];
			_isGhostResult = false;
			_isNextWait = new bool[_monitors.Length];
			_prevHighestRating = new int[2];
			_isButtonActive = new bool[_monitors.Length];
			_touchCounter = new int[_monitors.Length];
			_isSinglePlay = new bool[2] { true, true };
			_waitTimers = new float[2];
			_touchWaitTimers = new float[2];
			_waitMissionClearTimer = new float[2] { 2500f, 2500f };
			_isInitMissionClearAnim = new bool[2];
			_isFinishMissionClearAnim = new bool[2];
			if (GameManager.IsKaleidxScopeMode)
			{
				if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Boss))
				{
					for (int j = 0; j < 2; j++)
					{
						_isHideScore[j] = Singleton<KaleidxScopeManager>.Instance.IsSpecialMusicTrack();
					}
				}
				else if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss))
				{
					for (int k = 0; k < 2; k++)
					{
						_isHideScore[k] = Singleton<KaleidxScopeManager>.Instance.IsSpecialMusicTrack() && Singleton<KaleidxScopeManager>.Instance.IsLifeGameOver(k) && !Singleton<KaleidxScopeManager>.Instance.IsExTrack;
						if (Singleton<KaleidxScopeManager>.Instance.IsExTrackPlayed)
						{
							Singleton<KaleidxScopeManager>.Instance.AddLastBossReward(k);
						}
					}
				}
			}
			for (int l = 0; l < 4; l++)
			{
				DebugGameScoreList debugGameScore = Singleton<GamePlayManager>.Instance.GetDebugGameScore(l);
				if (debugGameScore == null)
				{
					_userScores[l] = new UserScore(_musicID)
					{
						achivement = Singleton<GamePlayManager>.Instance.GetAchivement(l),
						combo = Singleton<GamePlayManager>.Instance.GetComboType(l),
						sync = Singleton<GamePlayManager>.Instance.GetSyncType(l),
						deluxscore = Singleton<GamePlayManager>.Instance.GetDeluxeScore(l),
						scoreRank = Singleton<GamePlayManager>.Instance.GetClearRank(l, music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore)
					};
					_gameScoreLists[l] = Singleton<GamePlayManager>.Instance.GetGameScore(l);
				}
				else
				{
					_isDebug = true;
					int num = l;
					_gameScoreLists[num] = debugGameScore.GetGameScoreList(num, (int)(GameManager.MusicTrackNumber - 1));
					debugGameScore = Singleton<GamePlayManager>.Instance.GetDebugGameScore(num);
					DebugGameScoreListData debugGameScoreListData = debugGameScore.GameScoreData[GameManager.MusicTrackNumber - 1];
					GameManager.SelectMusicID[num] = debugGameScoreListData.Score.id;
					GameManager.SelectDifficultyID[num] = (int)debugGameScoreListData.Difficulty;
					_userScores[l] = debugGameScoreListData.Score;
					for (int m = 0; m < 4; m++)
					{
						DebugGameScoreListData debugGameScoreListData2 = debugGameScore.GameScoreData[m];
						_conventionScores[l, m] = debugGameScoreListData2.GetGameScoreList(l);
					}
					Singleton<GamePlayManager>.Instance.DebugSetGameScore(num, _gameScoreLists[num]);
					int id = debugGameScoreListData.Score.id;
					int difficulty = (int)debugGameScoreListData.Difficulty;
					Singleton<GamePlayManager>.Instance.GetGameScore(num).SessionInfo = new SessionInfo
					{
						notesData = Singleton<DataManager>.Instance.GetMusic(id).notesData[difficulty],
						musicId = debugGameScoreListData.Score.id,
						difficulty = (int)debugGameScoreListData.Difficulty
					};
					if (num < 2)
					{
						_resultScoreViewType[num] = debugGameScore.resultScoreViewType;
					}
					_debugGameScore[num] = debugGameScoreListData;
				}
				if (GameManager.IsKaleidxScopeMode && l < 2 && _isHideScore[l])
				{
					_userScores[l] = new UserScore(_musicID);
					_gameScoreLists[l].InitializeHideScore(l, isParty: false);
					_gameScoreLists[l].IsSpecialMusic = true;
				}
			}
			_isConvention = GameManager.IsEventMode;
			_conventionSkipEnable = false;
			_conventionSkipWaitTimer = 0f;
			for (int n = 0; n < _monitors.Length; n++)
			{
				StagingSequence[n] = ResultStagingSequence.Init;
				_userData[n] = Singleton<UserDataManager>.Instance.GetUserData(n);
				_monitors[n].Initialize(n, _userData[n].IsEntry);
				container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 45001, !_userData[n].IsEntry));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50015, n));
				_isSinglePlay[n] = Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutSpecialPlay() <= 1 || _userData[n].IsTrial();
				_touchCounter[n] = 1;
				if (_debugGameScore[n] == null)
				{
					_resultScoreViewType[n] = GameManager.SelectResultScoreViewType[n];
				}
				_resultScoreViewType[n] = (ResultScoreViewType)_userData[n].Extend.SelectResultScoreViewType;
				if (_resultScoreViewType[n] == ResultScoreViewType.RivalScore && !_userData[n].IsActiveRivalData())
				{
					_resultScoreViewType[n] = ResultScoreViewType.VSResult;
				}
				if (!_userData[n].IsEntry)
				{
					StagingSequence[n] = ResultStagingSequence.End;
					_isNextWait[n] = true;
					_monitors[n].SetDisable();
					continue;
				}
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20020, n, false));
				_isNextWait[n] = false;
				_monitors[n].SetDerakkumaMessages(_derakkumaMessages);
				int num2 = GameManager.SelectDifficultyID[n];
				Notes notes = null;
				MusicDifficultyID musicDifficultyID = (MusicDifficultyID)num2;
				if ((uint)musicDifficultyID <= 4u)
				{
					notes = Singleton<DataManager>.Instance.GetMusic(_musicID).notesData[num2];
				}
				int level = notes?.level ?? 0;
				int levelID = notes?.musicLevelID ?? 0;
				_monitors[n].SetMusicData(music.name.str, GameManager.MusicTrackNumber, jacketThumbTexture2D, Singleton<DataManager>.Instance.IsLong(music.longMusic));
				_monitors[n].SetLevel(level, (MusicLevelID)levelID, num2, music.GetID() >= 100000);
				bool flag = _userData[n].IsFavoriteItemMusic(_musicID);
				_monitors[n].UpdateFavoriteMusic(flag ? FavoriteMusicButtonObject.SpriteType.ON : FavoriteMusicButtonObject.SpriteType.OFF);
				_rateAchivementScore[n] = 0u;
				uint rating = _userData[n].Detail.Rating;
				_ = _userData[n].Detail.GradeRating;
				_ = _userData[n].Detail.MusicRating;
				_ = Singleton<GamePlayManager>.Instance.GetGameScore(n).PreDan;
				uint preClassValue = Singleton<GamePlayManager>.Instance.GetGameScore(n).PreClassValue;
				_prevHighestRating[n] = (int)_userData[n].Detail.HighestRating;
				if (!_userData[n].IsTrial() && !GameManager.IsUtage && !_isHideScore[n])
				{
					_userData[n].UpdateScore(_musicID, num2, _userScores[n].achivement, (uint)music.version, _userScores[n].combo);
					if (GameManager.SelectGhostID[n] != GhostManager.GhostTarget.End)
					{
						bool vsGhostWin = Singleton<GamePlayManager>.Instance.GetVsGhostWin(n);
						int classValue = (int)Singleton<GamePlayManager>.Instance.GetGhostScore().ClassValue;
						bool isBoss = (n == 0 && GameManager.SelectGhostID[n] == GhostManager.GhostTarget.BossGhost_1P) || (n == 1 && GameManager.SelectGhostID[n] == GhostManager.GhostTarget.BossGhost_2P);
						_userData[n].RatingList.Udemae.UpdateResult(vsGhostWin, classValue, Singleton<GamePlayManager>.Instance.GetGhostScore().IsNpc(), isBoss);
					}
					_userData[n].UpdateUserRate();
				}
				uint rating2 = _userData[n].Detail.Rating;
				uint gradeRating = _userData[n].Detail.GradeRating;
				uint musicRating = _userData[n].Detail.MusicRating;
				int classValue2 = _userData[n].RatingList.Udemae.ClassValue;
				UserUdemae.GetRateToUdemaeID((int)preClassValue);
				UdemaeID rateToUdemaeID = UserUdemae.GetRateToUdemaeID(classValue2);
				Singleton<GamePlayManager>.Instance.GetGameScore(n).SetPlayAfterRate((int)musicRating, (int)gradeRating, rateToUdemaeID, classValue2);
				if (CheckGhostUpload(n))
				{
					_userData[n].CreateGhost(n);
				}
				int arrowState = ((rating2 <= rating) ? ((rating2 >= rating) ? 1 : 2) : 0);
				bool isColorChange = GetRateingColorID(rating) < GetRateingColorID(rating2);
				Sprite prevPlate = Resources.Load<Sprite>("Common/Sprites/DXRating/UI_CMN_DXRating_" + GetRatePlate(rating));
				Sprite currentPlate = Resources.Load<Sprite>("Common/Sprites/DXRating/UI_CMN_DXRating_" + GetRatePlate(rating2));
				_monitors[n].SetDxRate(rating2, (int)rating, (int)(rating2 - rating), arrowState, currentPlate, prevPlate, isColorChange);
				Resources.Load<Sprite>($"Common/Sprites/Dani/UI_CMN_MatchLevel_{(int)(rateToUdemaeID + 1):00}");
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30007, n, rating2));
				ConstParameter.ScoreKind scoreKind = GameManager.GetScoreKind(_musicID);
				_monitors[n].SetGameScoreType(scoreKind, GameManager.IsUtage, music.utageKanjiName, music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore);
				UserScore value = null;
				_userData[n].ScoreDic[num2].TryGetValue(_musicID, out value);
				uint bestScore = 0u;
				uint diffScore = 0u;
				uint num3 = _userScores[n].deluxscore;
				int num4 = Singleton<GamePlayManager>.Instance.GetGameScore(n).SessionInfo.notesData.maxNotes * 3;
				if (_isHideScore[n])
				{
					num3 = 0u;
					num4 = 0;
				}
				int percent = 0;
				if (num4 > 0)
				{
					percent = (int)(num3 * 100) / num4;
				}
				DeluxcorerankrateID deluxcoreRank = GameManager.GetDeluxcoreRank(percent);
				bool isChallenge = Singleton<GamePlayManager>.Instance.GetGameScore(n).IsChallenge;
				uint life = Singleton<GamePlayManager>.Instance.GetGameScore(n).Life;
				_monitors[n].SetActivePerfectChallenge(isChallenge);
				_monitors[n].SetPerfectChallenge((int)life, life != 0);
				_ = GameManager.MusicTrackNumber;
				bool isClear = Singleton<KaleidxScopeManager>.Instance.IsLastTrack() && life != 0;
				_monitors[n].SetActiveKaleidxScope(GameManager.IsKaleidxScopeMode && !Singleton<KaleidxScopeManager>.Instance.IsExTrack);
				_monitors[n].SetKaleidxScope((int)life, isClear);
				if (value == null)
				{
					_monitors[n].SetDxScore(num3, (int)num3, num4, deluxcoreRank);
					_userScores[n].playcount++;
					int num5 = 1010000;
					if (music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore)
					{
						num5 *= 2;
					}
					if (_userScores[n].achivement >= num5)
					{
						_userScores[n].extNum1++;
					}
					_userData[n].ScoreDic[num2].Add(_userScores[n].id, _userScores[n]);
					if (_userScores[n].achivement != 0)
					{
						_isNewRecord[n] = true;
						bestScore = 0u;
						diffScore = _userScores[n].achivement;
					}
				}
				else
				{
					int deluxscore = (int)value.deluxscore;
					int fluctuation = (int)_userScores[n].deluxscore - deluxscore;
					if (_isDebug)
					{
						deluxscore = (int)_debugGameScore[n].DxScore;
						fluctuation = (int)_userScores[n].deluxscore - deluxscore;
					}
					if (_isHideScore[n])
					{
						fluctuation = 0;
					}
					_monitors[n].SetDxScore(num3, fluctuation, num4, deluxcoreRank);
					int num6 = 0;
					if (value.achivement < _userScores[n].achivement)
					{
						int num7 = 1010000;
						bool flag2 = music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
						if (flag2)
						{
							num7 *= 2;
						}
						if (_userScores[n].achivement >= num7)
						{
							num6++;
						}
						diffScore = _userScores[n].achivement - value.achivement;
						bestScore = value.achivement;
						value.achivement = _userScores[n].achivement;
						value.scoreRank = GameManager.GetClearRank((int)value.achivement, flag2);
						_isNewRecord[n] = true;
					}
					else
					{
						int num8 = 1010000;
						if (music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore)
						{
							num8 *= 2;
						}
						if (_userScores[n].achivement >= num8)
						{
							num6 = ((value.extNum1 != 0) ? 1 : 2);
						}
						diffScore = value.achivement - _userScores[n].achivement;
						bestScore = value.achivement;
						_isNewRecord[n] = false;
					}
					value.extNum1 += (uint)num6;
					if (value.combo < _userScores[n].combo)
					{
						value.combo = _userScores[n].combo;
					}
					if (_userScores[n].sync == PlaySyncflagID.SyncPlay)
					{
						if (value.sync == PlaySyncflagID.None)
						{
							value.sync = _userScores[n].sync;
						}
					}
					else if (value.sync == PlaySyncflagID.SyncPlay)
					{
						if (_userScores[n].sync != 0)
						{
							value.sync = _userScores[n].sync;
						}
					}
					else if (value.sync < _userScores[n].sync)
					{
						value.sync = _userScores[n].sync;
					}
					if (value.deluxscore < _userScores[n].deluxscore)
					{
						value.deluxscore = _userScores[n].deluxscore;
					}
					value.playcount++;
				}
				SetPlayResultParam(n);
				if (_isHideScore[n])
				{
					bestScore = 0u;
					diffScore = 0u;
				}
				_monitors[n].SetMyBestAchievement(bestScore, diffScore, _isNewRecord[n]);
				bool flag3 = _userData[n].Option.DispJudge.IsCritical();
				_monitors[n].SetActiveCriticalScore(flag3);
				NoteScore.EScoreType[] array = (NoteScore.EScoreType[])Enum.GetValues(typeof(NoteScore.EScoreType));
				foreach (NoteScore.EScoreType eScoreType in array)
				{
					if (eScoreType != NoteScore.EScoreType.End)
					{
						uint num10 = _gameScoreLists[n].GetJudgeTotalNum(eScoreType);
						float perfect = 0f;
						float critical = 0f;
						float great = 0f;
						float good = 0f;
						uint num11 = _gameScoreLists[n].GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Critical);
						uint num12 = _gameScoreLists[n].GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Perfect);
						uint num13 = _gameScoreLists[n].GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Great);
						uint num14 = _gameScoreLists[n].GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Good);
						uint miss = _gameScoreLists[n].GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Miss);
						if (0 < num10)
						{
							perfect = (float)(num11 + num12) / (float)num10;
							critical = (float)num11 / (float)num10;
							great = (float)num13 / (float)num10;
							good = (float)num14 / (float)num10;
						}
						if (_isDebug)
						{
							critical = _debugGameScore[n].GetNoteScore(eScoreType, NoteJudge.ETiming.Critical);
							perfect = _debugGameScore[n].GetNoteScore(eScoreType, NoteJudge.ETiming.LatePerfect);
							great = _debugGameScore[n].GetNoteScore(eScoreType, NoteJudge.ETiming.LateGreat);
							good = _debugGameScore[n].GetNoteScore(eScoreType, NoteJudge.ETiming.LateGood);
							num10 = _debugGameScore[n].GetCount(eScoreType);
							num11 = _debugGameScore[n].GetScore(eScoreType, NoteJudge.JudgeBox.Critical);
							num12 = _debugGameScore[n].GetScore(eScoreType, NoteJudge.JudgeBox.Perfect);
							num13 = _debugGameScore[n].GetScore(eScoreType, NoteJudge.JudgeBox.Great);
							num14 = _debugGameScore[n].GetScore(eScoreType, NoteJudge.JudgeBox.Good);
							miss = _debugGameScore[n].GetScore(eScoreType, NoteJudge.JudgeBox.Miss);
						}
						if (!flag3)
						{
							num12 += num11;
							num11 = 0u;
						}
						if (eScoreType == NoteScore.EScoreType.Break)
						{
							num11 = _gameScoreLists[n].GetJudgeBreakNum(NoteJudge.JudgeBox.Critical);
							num12 = _gameScoreLists[n].GetJudgeBreakNum(NoteJudge.JudgeBox.Perfect);
						}
						_monitors[n].SetScoreData(eScoreType, num11, num12, num13, num14, miss);
						if (!flag3)
						{
							critical = 0f;
						}
						_monitors[n].SetScoreGauge(eScoreType, perfect, critical, great, good, num10);
					}
				}
				if (_isDebug)
				{
					_monitors[n].SetTotalScoreDetils(_debugGameScore[n].Critical, _debugGameScore[n].Perfect, _debugGameScore[n].Great, _debugGameScore[n].Good, _debugGameScore[n].Miss);
				}
				else
				{
					_monitors[n].SetTotalScoreDetils(_gameScoreLists[n].CriticalNum, _gameScoreLists[n].PerfectNum, _gameScoreLists[n].GreatNum, _gameScoreLists[n].GoodNum, _gameScoreLists[n].MissNum);
				}
				_monitors[n].SetVisibleFastLate(isVisible: true);
				_monitors[n].SetFastLate(_gameScoreLists[n].Fast, _gameScoreLists[n].Late);
				bool utageDoublePlayerScoreFlag = music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore;
				_monitors[n].SetUtageDoublePlayerScoreFlag(utageDoublePlayerScoreFlag);
				_monitors[n].SetAchievementRate(_userScores[n].achivement);
				for (int num15 = 0; num15 < 4; num15++)
				{
					if (num15 != n)
					{
						GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(num15);
						if (gameScore.IsEnable && gameScore.IsHuman() && !gameScore.IsTrial())
						{
							int difficulty2 = ((gameScore.SessionInfo.musicId >= 100000) ? 10 : gameScore.SessionInfo.difficulty);
							Singleton<GamePlayManager>.Instance.GetGameScore(n).AddRival((int)gameScore.UserID, gameScore.UserName, difficulty2);
						}
					}
				}
			}
			for (int num16 = 0; num16 < _monitors.Length; num16++)
			{
				int num17 = ((num16 == 0) ? 1 : 0);
				if (_userData[num16].IsHuman() && _userData[num17].IsHuman())
				{
					int difficulty3 = ((_musicID >= 100000) ? 10 : GameManager.SelectDifficultyID[num17]);
					_userData[num16].UpdateUserRivalMusic(_userData[num17].Detail.UserID, _musicID, difficulty3, (int)_userScores[num17].achivement, (int)_userScores[num17].deluxscore);
				}
				int num18 = GameManager.SelectDifficultyID[num16];
				UserScore value2 = null;
				_userData[num16].ScoreDic[num18].TryGetValue(_musicID, out value2);
				int achivement = (int)(value2?.achivement ?? _userScores[num16].achivement);
				int dxScore = (int)(value2?.deluxscore ?? _userScores[num16].deluxscore);
				UserRivalScoreDataList rivalScoreDataList = _userData[num16].CreateUserRivalScoreData(_musicID, num18, achivement, dxScore);
				_monitors[num16].SetRivalScore(ref rivalScoreDataList);
			}
			if (GameManager.IsTrialPlay)
			{
				bool isClearedTrial = true;
				for (int num19 = 0; num19 < _monitors.Length; num19++)
				{
					if (!Singleton<GamePlayManager>.Instance.GetGameScore(num19).IsClear)
					{
						isClearedTrial = false;
					}
				}
				if (!GameManager.IsPlayedTrial)
				{
					GameManager.IsPlayedTrial = true;
				}
				if (!GameManager.IsClearedTrial)
				{
					GameManager.IsClearedTrial = isClearedTrial;
				}
			}
			if (_isConvention)
			{
				int[] array2 = new int[_monitors.Length];
				int[] array3 = new int[_monitors.Length];
				int num20 = 0;
				for (int num21 = 0; num21 < _monitors.Length; num21++)
				{
					if (!_userData[num21].IsEntry)
					{
						continue;
					}
					_monitors[num21].InitConventionResultWindow((int)GameManager.GetMaxTrackCount());
					for (int num22 = 0; num22 < 4; num22++)
					{
						DebugGameScoreList debugGameScore2 = Singleton<GamePlayManager>.Instance.GetDebugGameScore(num21);
						if (num22 < Singleton<GamePlayManager>.Instance.GetScoreListCount() && debugGameScore2 == null)
						{
							_conventionScores[num21, num22] = Singleton<GamePlayManager>.Instance.GetGameScore(num21, num22);
						}
						else if (debugGameScore2 == null)
						{
							_conventionScores[num21, num22] = null;
						}
						if (_conventionScores[num21, num22] != null)
						{
							int musicId = _conventionScores[num21, num22].SessionInfo.musicId;
							MusicData music2 = Singleton<DataManager>.Instance.GetMusic(musicId);
							int difficulty4 = _conventionScores[num21, num22].SessionInfo.difficulty;
							Notes notes2 = music2.notesData[difficulty4];
							int num23 = (int)((debugGameScore2 == null) ? Singleton<GamePlayManager>.Instance.GetAchivement(num21, num22) : debugGameScore2.GameScoreData[num22].Score.achivement);
							ConstParameter.ScoreKind scoreKind2 = GameManager.GetScoreKind(musicId);
							int num24 = (int)((debugGameScore2 == null) ? Singleton<GamePlayManager>.Instance.GetDeluxeScore(num21, num22) : debugGameScore2.GameScoreData[num22].DxScore);
							int level2 = notes2.level;
							MusicLevelID musicLevelID = (MusicLevelID)notes2.musicLevelID;
							array2[num21] += num23;
							array3[num21] += num24;
							Texture2D jacketThumbTexture2D2 = container.assetManager.GetJacketThumbTexture2D(music2.thumbnailName);
							_monitors[num21].SetConventionData(num22, num23, num24, difficulty4, musicLevelID, level2, scoreKind2, music2.name.str, jacketThumbTexture2D2, Singleton<DataManager>.Instance.IsLong(music2.longMusic));
						}
						else
						{
							_monitors[num21].SetConventionTrack(num22);
						}
					}
					if (num20 < array2[num21])
					{
						num20 = array2[num21];
					}
					_monitors[num21].SetTotalConventionData((uint)array2[num21], array3[num21]);
				}
				for (int num25 = 0; num25 < _monitors.Length; num25++)
				{
					int num26 = 0;
					for (int num27 = 0; num27 < array2.Length; num27++)
					{
						if (num20 == array2[num25])
						{
							break;
						}
						if (array2[num25] < array2[num27])
						{
							num26++;
						}
					}
					_monitors[num25].SetTotalRankData(num26, array2[num25] - num20);
				}
			}
			for (int num28 = 0; num28 < _monitors.Length; num28++)
			{
				if (_gameScoreLists[num28] != null)
				{
					DebugGameScoreList debugGameScore3 = Singleton<GamePlayManager>.Instance.GetDebugGameScore(num28);
					int difficulty5 = GameManager.SelectDifficultyID[num28];
					if (_isDebug && debugGameScore3 != null)
					{
						difficulty5 = (int)debugGameScore3.GameScoreData[GameManager.MusicTrackNumber - 1].Difficulty;
					}
					MusicClearrankID clearRank = GameManager.GetClearRank((int)_userScores[num28].achivement, _gameScoreLists[num28].SessionInfo.isUtageCoop);
					string name = clearRank.GetName();
					Animator clearRankOriginal = Resources.Load<Animator>("Process/Result/Prefabs/ClearRank/" + name);
					int num29 = Singleton<UserDataManager>.Instance.GetUserData(num28).Detail.EquipPartnerID;
					if (GameManager.IsKaleidxScopeMode && Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss) && Singleton<KaleidxScopeManager>.Instance.IsExTrackPlayed)
					{
						num29 = 34;
					}
					SoundManager.SetPartnerVoiceCue(num28, num29);
					int id2 = Singleton<DataManager>.Instance.GetPartner(num29).naviChara.id;
					_monitors[num28].SetStartData(clearRankOriginal, clearRank, difficulty5, _resultScoreViewType[num28], _isSinglePlay[num28], clearRank >= MusicClearrankID.Rank_A, id2, GameManager.IsUtage);
					float rate = 0f;
					if (_gameScoreLists[num28].TheoryCombo != 0)
					{
						rate = (float)_gameScoreLists[num28].MaxCombo / (float)_gameScoreLists[num28].TheoryCombo;
					}
					_monitors[num28].SetCombo(_gameScoreLists[num28].MaxCombo, _gameScoreLists[num28].TheoryCombo, rate);
					MedalDisplayObject.MedalTarget medalTarget = ((!_isSinglePlay[num28]) ? MedalDisplayObject.MedalTarget.Sync : MedalDisplayObject.MedalTarget.Combo);
					uint toValue = (_isSinglePlay[num28] ? _gameScoreLists[num28].MaxCombo : _gameScoreLists[num28].MaxChain);
					_monitors[num28].SetMedalData(_userScores[num28].combo, _userScores[num28].sync, medalTarget, toValue);
					int level3 = music.notesData[GameManager.SelectDifficultyID[num28]].level * 10 + music.notesData[GameManager.SelectDifficultyID[num28]].levelDecimal;
					if (_userData[num28].Detail.HighestRating >= 1000)
					{
						int num30 = _prevHighestRating[num28] / 1000;
						int num31 = (int)_userData[num28].Detail.HighestRating / 1000;
						if (num31 - num30 > 0)
						{
							_userData[num28].Activity.DxRate(num31 * 1000);
						}
					}
					if (Singleton<GamePlayManager>.Instance.GetGameScore(num28).Dan > Singleton<GamePlayManager>.Instance.GetGameScore(num28).PreDan)
					{
						_userData[num28].Activity.ClassUp(Singleton<GamePlayManager>.Instance.GetGameScore(num28).Dan);
					}
					if (_userScores[num28].sync > PlaySyncflagID.None)
					{
						UserAct.ActivityCode code = (UserAct.ActivityCode)(_userScores[num28].sync + 39);
						switch (_userScores[num28].sync)
						{
						case PlaySyncflagID.ChainHi:
							code = UserAct.ActivityCode.FullSyncP;
							break;
						case PlaySyncflagID.SyncLow:
							code = UserAct.ActivityCode.FullSyncDx;
							break;
						case PlaySyncflagID.SyncHi:
							code = UserAct.ActivityCode.FullSyncDxP;
							break;
						}
						_userData[num28].Activity.MusicAchivement(_musicID, GameManager.SelectDifficultyID[num28], code, level3);
					}
					if (_userScores[num28].combo > PlayComboflagID.None)
					{
						UserAct.ActivityCode code2 = UserAct.ActivityCode.FullCombo;
						switch (_userScores[num28].combo)
						{
						case PlayComboflagID.Gold:
							code2 = UserAct.ActivityCode.FullComboP;
							break;
						case PlayComboflagID.AllPerfect:
							code2 = UserAct.ActivityCode.AllPerfect;
							break;
						case PlayComboflagID.AllPerfectPlus:
							code2 = UserAct.ActivityCode.AllPerfectP;
							break;
						}
						_userData[num28].Activity.MusicAchivement(_musicID, GameManager.SelectDifficultyID[num28], code2, level3);
					}
					if (clearRank >= MusicClearrankID.Rank_S)
					{
						_userData[num28].Activity.MusicAchivement(_musicID, GameManager.SelectDifficultyID[num28], clearRank switch
						{
							MusicClearrankID.Rank_S => UserAct.ActivityCode.RankS, 
							MusicClearrankID.Rank_SP => UserAct.ActivityCode.RankSP, 
							MusicClearrankID.Rank_SS => UserAct.ActivityCode.RankSS, 
							MusicClearrankID.Rank_SSP => UserAct.ActivityCode.RankSSP, 
							MusicClearrankID.Rank_SSS => UserAct.ActivityCode.RankSSS, 
							MusicClearrankID.Rank_SSSP => UserAct.ActivityCode.RankSSSP, 
							_ => UserAct.ActivityCode.RankS, 
						}, level3);
					}
					_userData[num28].Activity.PlayMusic(_musicID);
					int num32 = Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutSpecialPlay();
					if (_userData[num28].IsTrial())
					{
						num32 = 1;
					}
					if (num32 > 1)
					{
						SortedDictionary<int, List<int>> sortedDictionary = new SortedDictionary<int, List<int>>();
						_monitors[num28].InitMultiUserData(num32);
						for (int num33 = 0; num33 < 4; num33++)
						{
							GameScoreList gameScore2 = Singleton<GamePlayManager>.Instance.GetGameScore(num33);
							if (gameScore2.IsEnable && gameScore2.IsHuman() && !gameScore2.IsTrial())
							{
								int vsRank = (int)Singleton<GamePlayManager>.Instance.GetVsRank(num33);
								if (sortedDictionary.ContainsKey(vsRank))
								{
									sortedDictionary[vsRank].Add(num33);
									continue;
								}
								sortedDictionary.Add(vsRank, new List<int> { num33 });
							}
						}
						int num34 = 0;
						foreach (KeyValuePair<int, List<int>> item in sortedDictionary)
						{
							if (item.Value.Count > 1)
							{
								item.Value.Sort((int a, int b) => Singleton<GamePlayManager>.Instance.GetGameScore(a).PlayerIndex - Singleton<GamePlayManager>.Instance.GetGameScore(b).PlayerIndex);
							}
							foreach (int item2 in item.Value)
							{
								UserData userData = Singleton<UserDataManager>.Instance.GetUserData(item2);
								Texture2D iconTexture2D = container.assetManager.GetIconTexture2D(item2, userData.Detail.ViewIconID);
								Sprite userIcon = Sprite.Create(iconTexture2D, new Rect(0f, 0f, iconTexture2D.width, iconTexture2D.height), new Vector2(0.5f, 0.5f));
								MusicDifficultyID difficulty6 = (_isDebug ? Singleton<GamePlayManager>.Instance.GetDebugGameScore(item2).GameScoreData[GameManager.MusicTrackNumber - 1].Difficulty : ((MusicDifficultyID)GameManager.SelectDifficultyID[item2]));
								uint achivement2 = _userScores[item2].achivement;
								PlayComboflagID combo = _userScores[item2].combo;
								bool utage = _userScores[item2].id >= 100000;
								_monitors[num28].SetMultiUserData(num34, userData.Detail.UserName, userIcon, difficulty6, achivement2, item.Key, combo, num28 == item2, utage);
								num34++;
							}
						}
					}
					_monitors[num28].TimelineInterpretation();
				}
				if (_isSinglePlay[num28])
				{
					_monitors[num28].SetActiveMultiPlayObject(isActive: false);
					continue;
				}
				_monitors[num28].SetActiveMultiPlayObject(isActive: true);
				_monitors[num28].SetRankOrder(Singleton<GamePlayManager>.Instance.GetVsRank(num28));
				int num35 = ((num28 != 0) ? 1 : 0);
				int num36 = ((num28 == 0) ? 1 : 0);
				float num37 = (float)_gameScoreLists[num35].MaxChain / (float)_gameScoreLists[num35].TheoryChain;
				float num38 = (float)_gameScoreLists[num36].MaxChain / (float)_gameScoreLists[num36].TheoryChain;
				_monitors[num28].SetSync(_gameScoreLists[num28].MaxChain, _gameScoreLists[num28].TheoryChain, num37 * 0.5f, num38 * 0.5f);
			}
			_isGhostResult = false;
			for (int num39 = 0; num39 < 2; num39++)
			{
				if (GameManager.SelectGhostID[num39] != GhostManager.GhostTarget.End)
				{
					_isGhostResult = true;
					break;
				}
			}
			if (_isGhostResult)
			{
				_battleResultProcess = new FriendBattleResultProcess(container, OnGhostResultProcessCallback);
				container.processManager.AddProcess(_battleResultProcess, 15);
			}
		}

		public override void OnUpdate()
		{
			LogicUpdate();
			if (Singleton<MAI2System.SystemConfig>.Instance.config.IsAutoPlay && _sequence == ResultSequence.Update)
			{
				if (_autoResultNext == 0f) _autoResultNext = UnityEngine.Time.unscaledTime;
				else if (UnityEngine.Time.unscaledTime - _autoResultNext > 5f)
				{
					UnityEngine.Debug.Log("[SDGBDEBUG] Auto Result ToNextCheck");
					ToNextCheck();
					_autoResultNext = 0f;
				}
			}
			if (Singleton<MAI2System.SystemConfig>.Instance.config.IsAutoPlay && UnityEngine.Time.unscaledTime >= _autoResultButton)
			{
				_autoResultButton = UnityEngine.Time.unscaledTime + 1.5f;
				InputManager.SetButtonDown(0, InputManager.ButtonSetting.Button04);
				UnityEngine.Debug.Log("[SDGBDEBUG] Auto Result input Button04 seq=" + _sequence);
			}
			ResultMonitor[] monitors = _monitors;
			for (int i = 0; i < monitors.Length; i++)
			{
				monitors[i].ViewUpdate();
			}
		}

		public override void OnLateUpdate()
		{
		}

		private void LogicUpdate()
		{
			switch (_sequence)
			{
			case ResultSequence.Init:
				if (_timer >= 100f)
				{
					for (int k = 0; k < _monitors.Length; k++)
					{
						if (!_userData[k].IsEntry || _gameScoreLists[k] == null)
						{
							continue;
						}
						MusicClearrankID clearRank = GameManager.GetClearRank((int)_userScores[k].achivement, _gameScoreLists[k].SessionInfo.isUtageCoop);
						SoundManager.StopBGM(k);
						if (!_isConvention)
						{
							if (clearRank >= MusicClearrankID.Rank_A)
							{
								SoundManager.PlayBGM(Mai2.Mai2Cue.Cue.BGM_RESULT_CLEAR, k);
							}
							else
							{
								SoundManager.PlayBGM(Mai2.Mai2Cue.Cue.BGM_RESULT, k);
							}
							_monitors[k].SetAnimeBPM(142);
							container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, 142));
						}
					}
					_timer = 0f;
					container.processManager.NotificationFadeIn();
					if (_isGhostResult)
					{
						for (int l = 0; l < _monitors.Length; l++)
						{
							_monitors[l].SetActive(isActive: false);
						}
						_initiative = false;
						_battleResultProcess.PlayStart();
						for (int m = 0; m < 2; m++)
						{
							if (_userData[m].IsEntry)
							{
								_monitors[m].SetGhostResult();
							}
						}
						_sequence = ResultSequence.GhostResult;
					}
					else
					{
						_sequence = ResultSequence.Start;
					}
				}
				else
				{
					_timer += GameManager.GetGameMSecAdd();
				}
				break;
			case ResultSequence.Start:
			{
				_sequence = ResultSequence.Staging;
				for (int j = 0; j < _monitors.Length; j++)
				{
					if (_userData[j].IsEntry)
					{
						_isButtonActive[j] = false;
						_monitors[j].PlayStaging();
						_monitors[j].SetVisibleButton(InputManager.ButtonSetting.Button03, isVisisble: false);
						_monitors[j].SetVisibleButton(InputManager.ButtonSetting.Button04, isVisisble: false);
						_monitors[j].SetVisibleButton(InputManager.ButtonSetting.Button06, isVisisble: false);
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, j, false));
						StagingSequence[j] = ResultStagingSequence.Staging;
					}
				}
				_timer = 0f;
				break;
			}
			case ResultSequence.Staging:
			{
				for (int num3 = 0; num3 < _monitors.Length; num3++)
				{
					if (_monitors[num3].IsSkip() && !_isButtonActive[num3] && !_isConvention)
					{
						_isButtonActive[num3] = true;
						if (!_monitors[num3].IsDXRatingUP)
						{
							_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button03, isVisisble: true);
							_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button06, IsViewFavoriteButton(num3));
						}
						_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button04, isVisisble: true);
					}
					else if (_monitors[num3].IsSkip() && _monitors[num3].IsColorChange && _isConvention)
					{
						_monitors[num3].Skip();
					}
					if (_isButtonActive[num3] && !_monitors[num3].IsSkip())
					{
						_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button04, isVisisble: false);
					}
					if (_userData[num3].IsEntry && _monitors[num3].IsSkip() && StagingSequence[num3] == ResultStagingSequence.Staging && !_isConvention)
					{
						if (InputManager.GetInputDown(num3, InputManager.ButtonSetting.Button04, InputManager.TouchPanelArea.A4))
						{
							_monitors[num3].PreseedButton(InputManager.ButtonSetting.Button04);
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_SKIP, num3);
							_monitors[num3].Skip();
							int num4 = ((num3 == 0) ? 1 : 0);
							if (_userData[num4].IsEntry && StagingSequence[num4] == ResultStagingSequence.Staging)
							{
								_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button04, isVisisble: false);
							}
							if (!_monitors[num3].IsDXRatingUP)
							{
								StagingSequence[num3] = ResultStagingSequence.SyncWait;
							}
							else
							{
								_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button04, isVisisble: false);
							}
							_waitTimers[num3] = 100f;
							continue;
						}
						if (!_monitors[num3].IsDXRatingUP && InputManager.GetInputDown(num3, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3))
						{
							_monitors[num3].PreseedButton(InputManager.ButtonSetting.Button03);
							_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button04, isVisisble: false);
							_monitors[num3].Skip();
							StagingSequence[num3] = ResultStagingSequence.SyncWait;
							bool isViewRivalScore2 = ChangeResultScoreViewType(num3);
							_monitors[num3].ChangeScoreBoard(_resultScoreViewType[num3], isViewRivalScore2);
							_waitTimers[num3] = 100f;
							continue;
						}
						if (!_monitors[num3].IsDXRatingUP && InputManager.GetInputDown(num3, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6))
						{
							if (IsViewFavoriteButton(num3))
							{
								_monitors[num3].PreseedButton(InputManager.ButtonSetting.Button06);
								_monitors[num3].SetVisibleButton(InputManager.ButtonSetting.Button04, isVisisble: false);
								_monitors[num3].Skip();
								bool flag3 = _userData[num3].UpdateFavoriteItemMusic(_musicID);
								_monitors[num3].UpdateFavoriteMusic(flag3 ? FavoriteMusicButtonObject.SpriteType.ON : FavoriteMusicButtonObject.SpriteType.OFF);
								if (flag3)
								{
									container.processManager.EnqueueMessage(num3, WindowMessageID.AddFavoriteMusic);
								}
								StagingSequence[num3] = ResultStagingSequence.SyncWait;
								_waitTimers[num3] = 100f;
							}
							continue;
						}
					}
					if (_monitors[num3].IsStagingEnd() && StagingSequence[num3] == ResultStagingSequence.Staging)
					{
						StagingSequence[num3] = ResultStagingSequence.End;
					}
					if (StagingSequence[num3] == ResultStagingSequence.SyncWait)
					{
						int num5 = ((num3 == 0) ? 1 : 0);
						if (StagingSequence[num5] != ResultStagingSequence.Staging)
						{
							StagingSequence[num3] = ResultStagingSequence.End;
						}
					}
					if (_waitTimers[num3] > 0f)
					{
						_waitTimers[num3] -= GameManager.GetGameMSecAdd();
					}
					else
					{
						if (StagingSequence[num3] != ResultStagingSequence.SyncWait)
						{
							continue;
						}
						if (InputManager.GetInputDown(num3, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3))
						{
							_monitors[num3].PreseedButton(InputManager.ButtonSetting.Button03);
							bool isViewRivalScore3 = ChangeResultScoreViewType(num3);
							_monitors[num3].ChangeScoreBoard(_resultScoreViewType[num3], isViewRivalScore3);
							_waitTimers[num3] = 100f;
						}
						else if (InputManager.GetInputDown(num3, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) && IsViewFavoriteButton(num3))
						{
							_monitors[num3].PreseedButton(InputManager.ButtonSetting.Button06);
							bool flag4 = _userData[num3].UpdateFavoriteItemMusic(_musicID);
							_monitors[num3].UpdateFavoriteMusic(flag4 ? FavoriteMusicButtonObject.SpriteType.ON : FavoriteMusicButtonObject.SpriteType.OFF);
							if (flag4)
							{
								container.processManager.EnqueueMessage(num3, WindowMessageID.AddFavoriteMusic);
							}
							_waitTimers[num3] = 100f;
						}
					}
				}
				if (StagingSequence[0] != ResultStagingSequence.End || StagingSequence[1] != ResultStagingSequence.End)
				{
					break;
				}
				for (int num6 = 0; num6 < 2; num6++)
				{
					if (!_isConvention)
					{
						_monitors[num6].ChangeButtonSymbol(InputManager.ButtonSetting.Button04, 5);
						_monitors[num6].SetVisibleButton(InputManager.ButtonSetting.Button04, isVisisble: true);
						_monitors[num6].SetVisibleButton(InputManager.ButtonSetting.Button03, isVisisble: true);
						_monitors[num6].SetVisibleButton(InputManager.ButtonSetting.Button06, IsViewFavoriteButton(num6));
					}
					StagingSequence[num6] = ResultStagingSequence.End;
				}
				if (!GameManager.IsEventMode)
				{
					if (GameManager.IsFreedomMode)
					{
						container.processManager.PrepareTimer(60, 0, isEntry: false, ToNextCheck, isVisible: false);
					}
					else
					{
						container.processManager.PrepareTimer(20, 0, isEntry: false, ToNextCheck, isVisible: false);
					}
				}
				if (_isConvention)
				{
					for (int num7 = 0; num7 < _monitors.Length; num7++)
					{
						if (_userData[num7].IsEntry)
						{
							_monitors[num7].PlayConventionFadeIn((int)GameManager.MusicTrackNumber);
						}
					}
					_waitTimers[0] = 500f;
					_timer = 0f;
					_sequence = ResultSequence.Convention;
				}
				else
				{
					_sequence = ResultSequence.Update;
				}
				break;
			}
			case ResultSequence.Update:
			{
				for (int n = 0; n < _monitors.Length; n++)
				{
					if (_waitTimers[n] > 0f)
					{
						_waitTimers[n] -= GameManager.GetGameMSecAdd();
						continue;
					}
					if (!_isInitMissionClearAnim[n])
					{
						_isInitMissionClearAnim[n] = true;
						if (_monitors[n].IsMissionClear())
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_RESULT_MISSION_CLEAR, n);
							_monitors[n].MissionClearBannerPlayAnimation("In");
						}
					}
					else if (_waitMissionClearTimer[n] > 0f)
					{
						_waitMissionClearTimer[n] -= GameManager.GetGameMSecAdd();
					}
					else if (!_isFinishMissionClearAnim[n])
					{
						_isFinishMissionClearAnim[n] = true;
						if (_monitors[n].IsMissionClear())
						{
							_monitors[n].MissionClearBannerPlayAnimation("Out");
						}
					}
					if (!_userData[n].IsEntry || _isNextWait[n])
					{
						continue;
					}
					if (InputManager.GetButtonDown(n, InputManager.ButtonSetting.Button04))
					{
						_isNextWait[n] = true;
						bool flag = true;
						for (int num = 0; num < _monitors.Length; num++)
						{
							if (!_isNextWait[num])
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							ToNextCheck();
						}
						else
						{
							_monitors[n].SetNextWait();
							container.processManager.EnqueueMessage(n, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
						}
						_monitors[n].PreseedButton(InputManager.ButtonSetting.Button04);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, n);
					}
					else if (InputManager.GetInputDown(n, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3))
					{
						_monitors[n].PreseedButton(InputManager.ButtonSetting.Button03);
						bool isViewRivalScore = ChangeResultScoreViewType(n);
						_monitors[n].ChangeScoreBoard(_resultScoreViewType[n], isViewRivalScore);
						_waitTimers[n] = 100f;
					}
					else if (InputManager.GetInputDown(n, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6))
					{
						if (!IsViewFavoriteButton(n))
						{
							continue;
						}
						_monitors[n].PreseedButton(InputManager.ButtonSetting.Button06);
						bool flag2 = _userData[n].UpdateFavoriteItemMusic(_musicID);
						_monitors[n].UpdateFavoriteMusic(flag2 ? FavoriteMusicButtonObject.SpriteType.ON : FavoriteMusicButtonObject.SpriteType.OFF);
						if (flag2)
						{
							container.processManager.EnqueueMessage(n, WindowMessageID.AddFavoriteMusic);
						}
						StagingSequence[n] = ResultStagingSequence.SyncWait;
						_waitTimers[n] = 100f;
					}
					if (_touchWaitTimers[n] > 0f)
					{
						_touchWaitTimers[n] -= GameManager.GetGameMSecAdd();
					}
					else if (InputManager.GetTouchPanelAreaDown(n, InputManager.TouchPanelArea.B1, InputManager.TouchPanelArea.E2, InputManager.TouchPanelArea.B2, InputManager.TouchPanelArea.B3, InputManager.TouchPanelArea.E3, InputManager.TouchPanelArea.E4))
					{
						if (_touchCounter[n] <= 0)
						{
							SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000252, n);
							_monitors[n].TouchPartnerCharacter();
							_waitTimers[n] = 100f;
							_touchWaitTimers[n] = 2500f;
							_touchCounter[n] = 1;
						}
						else
						{
							_touchCounter[n]--;
						}
					}
				}
				break;
			}
			case ResultSequence.Convention:
				if (_conventionSkipWaitTimer >= 3000f && !_conventionSkipEnable)
				{
					_conventionSkipEnable = true;
				}
				if (_conventionSkipEnable)
				{
					if (InputManager.GetButtonPush(0, InputManager.ButtonSetting.Select) && InputManager.GetButtonPush(1, InputManager.ButtonSetting.Select))
					{
						_timer += GameManager.GetGameMSecAdd();
						_waitTimers[0] += GameManager.GetGameMSecAdd();
						if (2000f <= _timer)
						{
							for (int num2 = 0; num2 < _monitors.Length; num2++)
							{
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, num2);
								_waitTimers[num2] = 0f;
								if (_userData[num2].IsEntry)
								{
									_monitors[num2].PlayConventionFadeOut();
									_monitors[num2].ChangeButtonSymbol(InputManager.ButtonSetting.Button04, 5);
									_monitors[num2].SetVisibleButton(InputManager.ButtonSetting.Button04, isVisisble: true);
									_monitors[num2].SetVisibleButton(InputManager.ButtonSetting.Button03, isVisisble: true);
								}
							}
							_sequence = ResultSequence.Update;
						}
						else if (_waitTimers[0] >= 500f)
						{
							SoundManager.PlayGameSE(Mai2.Mai2Cue.Cue.SE_GAME_CLICK, 0, 1f);
							SoundManager.PlayGameSE(Mai2.Mai2Cue.Cue.SE_GAME_CLICK, 1, 1f);
							_waitTimers[0] = 0f;
						}
					}
					else
					{
						if (_timer > 0f)
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CANCEL, 0);
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CANCEL, 1);
						}
						_timer = 0f;
					}
				}
				else
				{
					_conventionSkipWaitTimer += GameManager.GetGameMSecAdd();
				}
				break;
			case ResultSequence.GhostResult:
			{
				if (!_initiative)
				{
					break;
				}
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
					{
						_monitors[i].SetActive(isActive: true);
					}
				}
				_sequence = ResultSequence.Start;
				break;
			}
			case ResultSequence.Release:
				break;
			}
		}

		private void OnGhostResultProcessCallback()
		{
			_initiative = true;
		}

		public override void OnRelease()
		{
			if (_leftInstance != null)
			{
				UnityEngine.Object.Destroy(_leftInstance);
			}
			if (_rightInstance != null)
			{
				UnityEngine.Object.Destroy(_rightInstance);
			}
		}

		private void ToNextCheck()
		{
			if (_sequence != ResultSequence.Release)
			{
				container.processManager.ForceTimeUp();
				ToNextProcess();
				_sequence = ResultSequence.Release;
			}
		}

		private void ToNextProcess()
		{
			if (Singleton<SystemConfig>.Instance.config.IsMovieSupervision)
			{
				container.processManager.AddProcess(new FadeProcess(container, this, new MusicSelectProcess(container), FadeProcess.FadeType.Type2), 50);
			}
			else
			{
				bool flag = false;
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
					{
						bool flag2 = false;
						bool flag3 = false;
						GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(i);
						int musicId = gameScore.SessionInfo.musicId;
						int difficulty = gameScore.SessionInfo.difficulty;
						bool flag4 = Singleton<NotesListManager>.Instance.HasMasterScore(musicId, i);
						bool flag5 = Singleton<NotesListManager>.Instance.HasReMasterScore(musicId, i);
						bool flag6 = difficulty >= 2;
						bool flag7 = GameManager.ConvAchiveDecimalToInt(gameScore.GetAchivement()) >= MusicClearrankID.Rank_S.GetAchvement();
						flag2 = !flag4 && flag6 && flag7;
						flag3 = !flag5 && flag6 && flag7;
						if (!Singleton<NotesListManager>.Instance.GetNotesList()[musicId].IsEnable[3])
						{
							flag2 = false;
						}
						if (!Singleton<NotesListManager>.Instance.GetNotesList()[musicId].IsEnable[4] || Singleton<DataManager>.Instance.GetMusics()[musicId].subLockType != 0)
						{
							flag3 = false;
						}
						if (flag2 || flag3)
						{
							flag = true;
						}
					}
				}
				bool flag8 = true;
				for (int j = 0; j < _monitors.Length; j++)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(j);
					if (userData.MapList.Count != 0 && userData.IsEntry && !userData.IsGuest())
					{
						flag8 = false;
						break;
					}
				}
				if (flag && !GameManager.IsEventMode)
				{
					if (GameManager.IsKaleidxScopeMode)
					{
						container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new UnlockProcess(container)), 50);
					}
					else
					{
						container.processManager.AddProcess(new FadeProcess(container, this, new UnlockProcess(container)), 50);
					}
				}
				else if (GameManager.IsEventMode)
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (GameManager.IsFreedomMapSkip())
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (GameManager.IsCourseMode)
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (GameManager.IsKaleidxScopeMode)
				{
					if (Singleton<KaleidxScopeManager>.Instance.IsExTrack)
					{
						container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new PhotoEditProcess(container)), 50);
						SoundManager.PlayBGM(Mai2.Mai2Cue.Cue.BGM_KALEID_RESULT, 2);
					}
					else if (Singleton<KaleidxScopeManager>.Instance.IsGameOver())
					{
						container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new KaleidxScopeTotalResultProcess(container)), 50);
					}
					else
					{
						GameManager.MusicTrackNumber++;
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20031));
						KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(Singleton<KaleidxScopeManager>.Instance.gateId);
						bool flag9 = false;
						if (kaleidxScopeGate != null && kaleidxScopeGate.gateType == GateTypeID.Hope)
						{
							for (int k = 0; k < 2; k++)
							{
								UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(k);
								if (Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData2) == KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate && !Singleton<KaleidxScopeManager>.Instance.IsLifeGameOver(k))
								{
									flag9 = true;
									break;
								}
							}
						}
						if (Singleton<KaleidxScopeManager>.Instance.IsLastTrack() && flag9)
						{
							container.processManager.AddProcess(new InputtableFadeProcess(container, this, new MusicSelectProcess(container)), 50);
						}
						else
						{
							container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new MusicSelectProcess(container)), 50);
						}
					}
				}
				else if (!GameManager.IsFinalTrack(GameManager.MusicTrackNumber) && GameManager.CategoryIndex != 196 && GameManager.CategoryIndex != 195)
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (flag8)
				{
					container.processManager.AddProcess(new MapResultProcess(container), 50);
					container.processManager.ReleaseProcess(this);
				}
				else
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new MapResultProcess(container)), 50);
				}
			}
			if (_battleResultProcess != null)
			{
				container.processManager.ReleaseProcess(_battleResultProcess);
			}
			for (int l = 0; l < 2; l++)
			{
				UserDetail detail = Singleton<UserDataManager>.Instance.GetUserData(l).Detail;
				UserOption option = Singleton<UserDataManager>.Instance.GetUserData(l).Option;
				MessageUserInformationData messageUserInformationData = new MessageUserInformationData(l, container.assetManager, detail, option.DispRate, isSubMonitor: true);
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20011, l, messageUserInformationData));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30013, l));
			}
			for (int m = 0; m < 2; m++)
			{
				GameManager.SelectResultScoreViewType[m] = _resultScoreViewType[m];
				if (_monitors[m].IsActive())
				{
					MechaManager.LedIf[m].ButtonLedReset();
				}
				UserData userData3 = Singleton<UserDataManager>.Instance.GetUserData(m);
				if (userData3.IsEntry)
				{
					userData3.Extend.SelectResultScoreViewType = (int)GameManager.SelectResultScoreViewType[m];
				}
			}
			if (GameManager.IsUtage)
			{
				GameManager.RecoverUserOption();
			}
			if (Singleton<KaleidxScopeManager>.Instance.IsExTrack)
			{
				GameManager.RecoverUserOption();
			}
			for (int n = 0; n < _monitors.Length; n++)
			{
				if (_userData[n].IsEntry)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, n, true));
				}
			}
		}

		private bool CheckGhostUpload(int playerId)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(playerId);
			GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(playerId);
			int musicId = gameScore.SessionInfo.musicId;
			int difficulty = gameScore.SessionInfo.difficulty;
			if (difficulty > 4)
			{
				return false;
			}
			if (musicId >= 100000)
			{
				return false;
			}
			if (Singleton<GamePlayManager>.Instance.GetGameScore(playerId).IsTrackSkip)
			{
				return false;
			}
			if (!Singleton<GamePlayManager>.Instance.GetGameScore(playerId).IsClear)
			{
				return false;
			}
			if (GameManager.IsEventMode)
			{
				return false;
			}
			if (userData.Detail.PlayCount == 0)
			{
				return false;
			}
			UdemaeID rateToUdemaeID = UserUdemae.GetRateToUdemaeID(userData.RatingList.Udemae.ClassValue);
			int npcParamBoss = rateToUdemaeID.GetNpcParamBoss();
			UdemaeBossData udemaeBoss = Singleton<DataManager>.Instance.GetUdemaeBoss(npcParamBoss);
			if (udemaeBoss == null)
			{
				return false;
			}
			MusicData music = Singleton<DataManager>.Instance.GetMusic(musicId);
			if (music.lockType == MusicLockType.Challenge || music.lockType == MusicLockType.Transmission || music.lockType == MusicLockType.KaleidScope || music.lockType == MusicLockType.NextGenTrans)
			{
				return false;
			}
			Notes notes = music.notesData[difficulty];
			int num = notes.level * 10 + notes.levelDecimal;
			MusicData music2 = Singleton<DataManager>.Instance.GetMusic(udemaeBoss.music.id);
			if (music2 == null)
			{
				npcParamBoss = Mathf.Max(npcParamBoss - 1, 0);
				udemaeBoss = Singleton<DataManager>.Instance.GetUdemaeBoss(npcParamBoss);
				music2 = Singleton<DataManager>.Instance.GetMusic(udemaeBoss.music.id);
			}
			Notes notes2 = music2.notesData[udemaeBoss.difficulty.id];
			int achieve = udemaeBoss.achieve;
			int num2 = notes2.level * 10 + notes2.levelDecimal;
			int num3 = achieve - rateToUdemaeID.GetNpcFluctuateAchieveLower();
			int num4 = achieve + rateToUdemaeID.GetNpcFluctuateAchieveUpper();
			int num5 = num2 - rateToUdemaeID.GetNpcFluctuateLevelLower();
			int num6 = num2 + rateToUdemaeID.GetNpcFluctuateLevelUpper();
			int num7 = (int)(gameScore.Achivement * 10000m);
			if (num5 <= num && num <= num6 && num3 <= num7 && num7 <= num4)
			{
				return true;
			}
			return false;
		}

		private bool ChangeResultScoreViewType(int monitorIndex)
		{
			bool num = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).IsActiveRivalData();
			if (num)
			{
				_resultScoreViewType[monitorIndex] = ((_resultScoreViewType[monitorIndex] + 1 <= ResultScoreViewType.RivalScore) ? (++_resultScoreViewType[monitorIndex]) : ResultScoreViewType.VSResult);
				return num;
			}
			_resultScoreViewType[monitorIndex] = ((_resultScoreViewType[monitorIndex] + 1 < ResultScoreViewType.RivalScore) ? (++_resultScoreViewType[monitorIndex]) : ResultScoreViewType.VSResult);
			return num;
		}

		public static string GetRatePlate(uint rating)
		{
			string result = "01";
			if (rating >= RateColorID.Rainbow1.GetRate())
			{
				result = "11";
			}
			else if (rating >= RateColorID.Platinum1.GetRate())
			{
				result = "10";
			}
			else if (rating >= RateColorID.Gold1.GetRate())
			{
				result = "09";
			}
			else if (rating >= RateColorID.Silver1.GetRate())
			{
				result = "08";
			}
			else if (rating >= RateColorID.Copper1.GetRate())
			{
				result = "07";
			}
			else if (rating >= RateColorID.Purple1.GetRate())
			{
				result = "06";
			}
			else if (rating >= RateColorID.Red1.GetRate())
			{
				result = "05";
			}
			else if (rating >= RateColorID.Yellow1.GetRate())
			{
				result = "04";
			}
			else if (rating >= RateColorID.Green1.GetRate())
			{
				result = "03";
			}
			else if (rating >= RateColorID.Blue1.GetRate())
			{
				result = "02";
			}
			return result;
		}

		public RateColorID GetRateingColorID(uint rating)
		{
			RateColorID result = RateColorID.White1;
			if (rating >= RateColorID.Rainbow1.GetRate())
			{
				result = RateColorID.Rainbow1;
			}
			else if (rating >= RateColorID.Platinum1.GetRate())
			{
				result = RateColorID.Platinum1;
			}
			else if (rating >= RateColorID.Gold1.GetRate())
			{
				result = RateColorID.Gold1;
			}
			else if (rating >= RateColorID.Silver1.GetRate())
			{
				result = RateColorID.Silver1;
			}
			else if (rating >= RateColorID.Copper1.GetRate())
			{
				result = RateColorID.Copper1;
			}
			else if (rating >= RateColorID.Purple1.GetRate())
			{
				result = RateColorID.Purple1;
			}
			else if (rating >= RateColorID.Red1.GetRate())
			{
				result = RateColorID.Red1;
			}
			else if (rating >= RateColorID.Yellow1.GetRate())
			{
				result = RateColorID.Yellow1;
			}
			else if (rating >= RateColorID.Green1.GetRate())
			{
				result = RateColorID.Green1;
			}
			else if (rating >= RateColorID.Blue1.GetRate())
			{
				result = RateColorID.Blue1;
			}
			return result;
		}

		private bool IsViewFavoriteButton(int monitorIndex)
		{
			bool flag = Singleton<NotesListManager>.Instance.IsUnlock(monitorIndex, _musicID);
			bool flag2 = GameManager.IsKaleidxScopeMode && Singleton<KaleidxScopeManager>.Instance.IsSpecialMusicTrack();
			if (!GameManager.IsEventMode && !GameManager.IsUtage && flag && !flag2 && _userData[monitorIndex].IsAimeUser())
			{
				if (_userData[monitorIndex].IsMaxFavoriteMusic())
				{
					if (_userData[monitorIndex].IsMaxFavoriteMusic())
					{
						return _userData[monitorIndex].IsFavoriteItemMusic(_musicID);
					}
					return false;
				}
				return true;
			}
			return false;
		}

		private void SetPlayResultParam(int playerIndex)
		{
			GameManager.PlayResultParams[playerIndex].SetPlayComboflagID(_userScores[playerIndex].combo);
			GameManager.PlayResultParams[playerIndex].SetSyncflagID(_userScores[playerIndex].sync);
			int num = ((playerIndex == 0) ? 1 : 0);
			if (num >= 0 && Singleton<UserDataManager>.Instance.GetUserData(num).IsTrial() && _userScores[playerIndex].scoreRank >= MusicClearrankID.Rank_A && _userScores[num].scoreRank >= MusicClearrankID.Rank_A)
			{
				GameManager.PlayResultParams[playerIndex].SetIsTrialPlayBonus(isTrialPlayBonus: true);
			}
			if (Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutSpecialPlay() > 1)
			{
				GameManager.PlayResultParams[playerIndex].SetIsMultiPlayBonus(isMultiPlayBonus: true);
			}
		}
	}
}
