using System.Collections.Generic;
using DB;
using MAI2.Util;
using MAI2System;
using Mai2.Mai2Cue;
using Manager.MaiStudio;
using Manager.UserDatas;
using Net.VO.Mai2;
using Process;
using UnityEngine;
using Util;

namespace Manager
{
	public class KaleidxScopeManager : Singleton<KaleidxScopeManager>
	{
		public enum KaleidxScopePhase
		{
			Normal,
			FoundCenterTower,
			CenterTowerCleared,
			AfterLoseEvent,
			OpenHopeGate,
			ClearHopeGate,
			LastBoss,
			AllClear,
			Max
		}

		private bool _isWatchSpecialAnim;

		private bool _isWatchedSpecialAnim;

		private bool _isSpecialMusicTrack;

		private KaleidxScopeGateExLifePhaseExData _kaleidxScopeGateExLifePhaseData;

		private bool[] _isLoseEventWatched = new bool[2];

		private List<List<uint>> _beforeChallengeExLifeDamage = new List<List<uint>>(2);

		private float _TimerMSec;

		public const int CENTER_POSITION_ID = 7;

		public const int CENTER_POSITION_ID_EX = 7;

		public readonly int[] HOPE_GATE_EX_REWARD = new int[2] { 1736, 10835 };

		public const int NAVICHARA_REWARD_ID = 34;

		public const int EX_TRACK_MUSIC_ID = 11821;

		public const int HOPE_KEY_ID = 559999;

		private const int SPECIALEVENT_TROPHY_REWARD_ID = 559999;

		private const int NOISE_JACKET_ID = 1879;

		public int gateId { get; set; }

		public int gatePhaseId { get; set; }

		public KaleidxScopeMessageInfoController.SpriteType messageInfoSpriteType { get; set; }

		public int courseId { get; private set; }

		public List<int> restLifeList { get; private set; }

		public List<uint> totalAchievementList { get; set; }

		public List<int> totalDeluxeScoreList { get; set; }

		public List<List<int>> scoreIdList { get; private set; }

		public List<bool> firstClearList { get; set; }

		public GateTypeID gateTypeID { get; set; }

		public List<bool> watchedBackGroundSwitchingScene { get; set; }

		public List<int> challengableGateList { get; private set; }

		public bool IsChallengeExLife { get; private set; }

		public bool IsExTrack { get; private set; }

		public bool IsExTrackPlayed { get; private set; }

		public bool IsBlackOutFade { get; set; }

		public string LastBossMovieFileName { get; private set; }

		public string LastBossSoundFileName { get; private set; }

		public void SetChallengableGateList(int gateId, int monitorIndex)
		{
			challengableGateList[monitorIndex] = gateId;
		}

		public void SetExLifePhase(KaleidxScopeGateExLifePhaseExData kaleidxScopeGateExLifePhaseData)
		{
			_kaleidxScopeGateExLifePhaseData = kaleidxScopeGateExLifePhaseData;
		}

		public KaleidxScopeGateExLifePhaseExData GetExLifePhase()
		{
			return _kaleidxScopeGateExLifePhaseData;
		}

		public void SetIsExTrack(bool isExTrack)
		{
			IsExTrack = isExTrack;
		}

		public void SetIsExTrackPlayed(bool isExTrack)
		{
			IsExTrackPlayed = isExTrack;
		}

		public void SetChallengeExLifePhase(bool isChallengeExLife)
		{
			IsChallengeExLife = isChallengeExLife;
			SetBeforeChallengeExLifeDamage();
		}

		public void SetBeforeChallengeExLifeDamage()
		{
			for (int i = 0; i < 2; i++)
			{
				GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(i);
				if (gameScore != null)
				{
					_beforeChallengeExLifeDamage[i].Add(gameScore.TruePerfectNum);
					_beforeChallengeExLifeDamage[i].Add(gameScore.GreatNum);
					_beforeChallengeExLifeDamage[i].Add(gameScore.GoodNum);
					_beforeChallengeExLifeDamage[i].Add(gameScore.MissNum);
				}
				else
				{
					_beforeChallengeExLifeDamage[i].Add(0u);
					_beforeChallengeExLifeDamage[i].Add(0u);
					_beforeChallengeExLifeDamage[i].Add(0u);
					_beforeChallengeExLifeDamage[i].Add(0u);
				}
			}
		}

		public string GetNoiseJacketID()
		{
			return "Jacket_S/UI_Jacket_" + $"{1879:D6}" + "_s.png";
		}

		public float GetTimerMSec()
		{
			return _TimerMSec;
		}

		public void CalcTimerMSec(SpecialEffectDataList effectList)
		{
			SpecialEffectData specialEffectData = null;
			SpecialEffectData specialEffectData2 = null;
			for (int i = 0; i < effectList.Count; i++)
			{
				switch ((SpecialEffectManager.EffectType)effectList[i].effectID)
				{
				case SpecialEffectManager.EffectType.UI_KLD_Timer:
					specialEffectData = effectList[i];
					break;
				case SpecialEffectManager.EffectType.TimerEnd:
					specialEffectData2 = effectList[i];
					break;
				}
			}
			if (specialEffectData2 != null && specialEffectData != null)
			{
				_TimerMSec = Mathf.Max(0f, specialEffectData2.time.msec - specialEffectData.time.msec);
			}
		}

		public bool IsEnableLoseEventWatch()
		{
			bool result = false;
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate == null || kaleidxScopeGate.gateType != GateTypeID.Boss)
			{
				return result;
			}
			for (int i = 0; i < 2; i++)
			{
				if (IsEnableLoseEventWatch(i))
				{
					SetIsLoseEventWatched(isLoseEvent: true, i);
					result = true;
				}
			}
			return result;
		}

		private bool IsEnableLoseEventWatch(int monitorIndex)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
			if (!userData.IsEntry)
			{
				return false;
			}
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(challengableGateList[monitorIndex]);
			if (kaleidxScopeGate == null)
			{
				return false;
			}
			SetLifeCalc(monitorIndex, Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex));
			if (kaleidxScopeGate.gateType == GateTypeID.Boss && Singleton<GamePlayManager>.Instance.GetTrackSkipFlag(monitorIndex))
			{
				return false;
			}
			bool flag = userData.IsClearSelectKaleidxScopeGate(gateId);
			bool flag2 = kaleidxScopeGate.gateType != GateTypeID.Boss;
			bool flag3 = userData.IsGuest();
			if (flag || flag2 || flag3)
			{
				return false;
			}
			return true;
		}

		public void SetIsLoseEventWatched(bool isLoseEvent, int monitorIndex)
		{
			_isLoseEventWatched[monitorIndex] = isLoseEvent;
		}

		public bool IsLoseEventWatched()
		{
			if (!_isLoseEventWatched[0])
			{
				return _isLoseEventWatched[1];
			}
			return true;
		}

		public bool IsLoseEventWatched(int monitorIndex)
		{
			return _isLoseEventWatched[monitorIndex];
		}

		public void SetWatchLastBossMovie()
		{
			if (!IsEqualsGateType(GateTypeID.LastBoss))
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (!userData.IsEntry)
				{
					continue;
				}
				foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
				{
					if (userKaleidxScope.gateId == gateId && userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && !userKaleidxScope.isInfoWatched)
					{
						userKaleidxScope.isInfoWatched = true;
					}
				}
			}
		}

		public bool IsWatchLastBossDiffUpMovie()
		{
			if (!IsEqualsGateType(GateTypeID.LastBoss))
			{
				return false;
			}
			bool result = false;
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (!userData.IsEntry)
				{
					continue;
				}
				foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
				{
					if (userKaleidxScope.gateId == gateId && userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && !userKaleidxScope.isInfoWatched)
					{
						KaleidxScopeGatePhaseExData selectGateFase = GetSelectGateFase(gateId);
						if (selectGateFase != null && selectGateFase.difficulty.id >= 4)
						{
							result = true;
						}
					}
				}
			}
			return result;
		}

		public bool IsWatchLastBossMovie(out bool isDiffUp)
		{
			isDiffUp = false;
			if (!IsEqualsGateType(GateTypeID.LastBoss))
			{
				return false;
			}
			bool result = false;
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (!userData.IsEntry)
				{
					continue;
				}
				foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
				{
					if (userKaleidxScope.gateId != gateId || !userKaleidxScope.isGateFound || !userKaleidxScope.isKeyFound || userKaleidxScope.isInfoWatched)
					{
						continue;
					}
					KaleidxScopeGatePhaseExData selectGateFase = GetSelectGateFase(gateId);
					if (selectGateFase != null)
					{
						if (selectGateFase.difficulty.id >= 4)
						{
							result = true;
							isDiffUp = true;
							LastBossMovieFileName = ConstParameter.KaleidxScopeMovieLastBossReMAS;
							LastBossSoundFileName = ConstParameter.KaleidxScopeSoundLastBossReMAS;
						}
						else
						{
							result = true;
							isDiffUp = false;
							LastBossMovieFileName = ConstParameter.KaleidxScopeMovieLastBoss;
							LastBossSoundFileName = ConstParameter.KaleidxScopeSoundLastBoss;
						}
					}
				}
			}
			return result;
		}

		public bool IsGateTypeBoss(int gateId)
		{
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate == null)
			{
				return false;
			}
			return kaleidxScopeGate.gateType == GateTypeID.Boss;
		}

		public bool IsGateTypeLastBoss(int gateId)
		{
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate == null)
			{
				return false;
			}
			return kaleidxScopeGate.gateType == GateTypeID.LastBoss;
		}

		public bool IsEntryBanUser()
		{
			bool result = false;
			for (int i = 0; i < 2; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).Detail.BanState != 0)
				{
					result = true;
					break;
				}
			}
			return result;
		}

		public void OverWriteUserOption(int monitorIndex)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
			if (userData != null)
			{
				userData.Option.TrackSkip = OptionTrackskipID.Off;
				userData.Option.MirrorMode = OptionMirrorID.Normal;
				userData.Option.DispCenter = OptionCenterdisplayID.Off;
				userData.Option.OutFrameType = OptionOutframedisplayID.OFF;
				userData.Option.OutlineDesign = OptionGameoutlineID.Simple;
				userData.Option.Brightness = OptionMoviebrightnessID.Bright_3;
			}
		}

		public KaleidxScopeManager()
		{
			restLifeList = new List<int>();
			scoreIdList = new List<List<int>>();
			totalAchievementList = new List<uint>();
			totalDeluxeScoreList = new List<int>();
			firstClearList = new List<bool>();
			_isLoseEventWatched = new bool[2];
			challengableGateList = new List<int>();
			watchedBackGroundSwitchingScene = new List<bool>();
		}

		public void Initalize()
		{
			gateId = -1;
			gatePhaseId = 0;
			messageInfoSpriteType = KaleidxScopeMessageInfoController.SpriteType.Basic;
			courseId = 0;
			restLifeList.Clear();
			scoreIdList.Clear();
			totalAchievementList.Clear();
			totalDeluxeScoreList.Clear();
			firstClearList.Clear();
			challengableGateList.Clear();
			_TimerMSec = 0f;
			IsChallengeExLife = false;
			_isSpecialMusicTrack = false;
			IsExTrack = false;
			IsExTrackPlayed = false;
			IsBlackOutFade = false;
			_beforeChallengeExLifeDamage.Clear();
			watchedBackGroundSwitchingScene.Clear();
			_kaleidxScopeGateExLifePhaseData = null;
			SetIsWatchSpecialAnim(enable: false);
			SetIsWatchedSpecialAnim(enable: false);
			for (int i = 0; i < 2; i++)
			{
				totalAchievementList.Add(0u);
				totalDeluxeScoreList.Add(0);
				firstClearList.Add(item: false);
				_isLoseEventWatched[i] = false;
				challengableGateList.Add(0);
				_beforeChallengeExLifeDamage.Add(new List<uint>());
				watchedBackGroundSwitchingScene.Add(item: false);
			}
		}

		public void SetScoreList()
		{
			scoreIdList.Clear();
			for (int i = 0; i < 2; i++)
			{
				scoreIdList.Add(new List<int>());
			}
			Safe.ReadonlySortedDictionary<int, KaleidxScopeCourseData> kaleidxScopeCourses = Singleton<DataManager>.Instance.GetKaleidxScopeCourses();
			List<KaleidxScopeMusicGroupData> list = new List<KaleidxScopeMusicGroupData>();
			foreach (KeyValuePair<int, KaleidxScopeCourseData> item2 in kaleidxScopeCourses)
			{
				if (item2.Value.gateName.id == gateId)
				{
					if (IsEqualsGateType(GateTypeID.LastBoss))
					{
						list.Add(Singleton<DataManager>.Instance.GetKaleidxScopeMusicGroup(item2.Value.musicGroup01Name.id));
						break;
					}
					list.Add(Singleton<DataManager>.Instance.GetKaleidxScopeMusicGroup(item2.Value.musicGroup01Name.id));
					list.Add(Singleton<DataManager>.Instance.GetKaleidxScopeMusicGroup(item2.Value.musicGroup02Name.id));
					list.Add(Singleton<DataManager>.Instance.GetKaleidxScopeMusicGroup(item2.Value.musicGroup03Name.id));
					break;
				}
			}
			foreach (KaleidxScopeMusicGroupData item3 in list)
			{
				int count = item3.musicIds.list.Count;
				int index = Random.Range(0, count);
				for (int j = 0; j < 2; j++)
				{
					int item = item3.musicIds.list[index].id * 100 + GameManager.SelectDifficultyID[j];
					scoreIdList[j].Add(item);
				}
			}
		}

		public void SetLife()
		{
			Safe.ReadonlySortedDictionary<int, KaleidxScopeGatePhaseData> kaleidxScopeGatePhases = Singleton<DataManager>.Instance.GetKaleidxScopeGatePhases();
			KaleidxScopeGatePhaseData kaleidxScopeGatePhaseData = new KaleidxScopeGatePhaseData();
			foreach (KeyValuePair<int, KaleidxScopeGatePhaseData> item in kaleidxScopeGatePhases)
			{
				if (item.Value.name.id == gateId)
				{
					kaleidxScopeGatePhaseData = item.Value;
				}
			}
			int index = Mathf.Clamp(gatePhaseId, 0, kaleidxScopeGatePhaseData.KaleidxScopeGatePhaseExDatas.Count - 1);
			int life = kaleidxScopeGatePhaseData.KaleidxScopeGatePhaseExDatas[index].life;
			restLifeList.Clear();
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData == null)
				{
					restLifeList.Add(0);
				}
				else if (!userData.IsEntry)
				{
					restLifeList.Add(0);
				}
				else
				{
					restLifeList.Add(life);
				}
			}
		}

		public int GetNextMusicId()
		{
			return scoreIdList[0][(int)(GameManager.MusicTrackNumber - 1)] / 100;
		}

		public int GetNextDifficultyId(int monitorIndex)
		{
			return scoreIdList[monitorIndex][(int)(GameManager.MusicTrackNumber - 1)] % 100;
		}

		private int ConvertKaleidxScopeMusicGroupIdToGateId(int musicGroupId)
		{
			return musicGroupId / 10;
		}

		public int GetRestLife(int playerIndex)
		{
			return restLifeList[playerIndex];
		}

		public KaleidxScopeGatePhaseExData GetSelectGateFase(int gateId)
		{
			GameKaleidxScope[] gameKaleidxScopes = Singleton<OperationManager>.Instance.GetGameKaleidxScopes();
			for (int i = 0; i < gameKaleidxScopes.Length; i++)
			{
				GameKaleidxScope gameKaleidxScope = gameKaleidxScopes[i];
				if (gameKaleidxScope.gateId == gateId)
				{
					KaleidxScopeGatePhaseData kaleidxScopeGatePhase = Singleton<DataManager>.Instance.GetKaleidxScopeGatePhase(gameKaleidxScope.gateId);
					int index = Mathf.Clamp(gameKaleidxScope.phaseId - 1, 0, kaleidxScopeGatePhase.KaleidxScopeGatePhaseExDatas.Count - 1);
					return kaleidxScopeGatePhase.KaleidxScopeGatePhaseExDatas[index];
				}
			}
			return null;
		}

		public int GetLifeSelectGateFase(int gateId)
		{
			GameKaleidxScope[] gameKaleidxScopes = Singleton<OperationManager>.Instance.GetGameKaleidxScopes();
			for (int i = 0; i < gameKaleidxScopes.Length; i++)
			{
				GameKaleidxScope gameKaleidxScope = gameKaleidxScopes[i];
				if (gameKaleidxScope.gateId == gateId)
				{
					KaleidxScopeGatePhaseData kaleidxScopeGatePhase = Singleton<DataManager>.Instance.GetKaleidxScopeGatePhase(gameKaleidxScope.gateId);
					int index = Mathf.Clamp(gameKaleidxScope.phaseId - 1, 0, kaleidxScopeGatePhase.KaleidxScopeGatePhaseExDatas.Count - 1);
					return kaleidxScopeGatePhase.KaleidxScopeGatePhaseExDatas[index].life;
				}
			}
			return -1;
		}

		public void SetLife(int playerIndex, int life)
		{
			restLifeList[playerIndex] = life;
			restLifeList[playerIndex] = Mathf.Clamp(restLifeList[playerIndex], 0, 999);
		}

		private void SetDecreaseLife(int playerIndex, int decreaseLife)
		{
			restLifeList[playerIndex] -= decreaseLife;
			restLifeList[playerIndex] = Mathf.Clamp(restLifeList[playerIndex], 0, 999);
		}

		public void SetLifeCalc(int playerIndex, GameScoreList scoreList)
		{
			int num = 0;
			if (IsChallengeExLife)
			{
				List<uint> list = _beforeChallengeExLifeDamage[playerIndex];
				num += (int)(scoreList.TruePerfectNum - list[0]) * _kaleidxScopeGateExLifePhaseData.subLife[0];
				num += (int)(scoreList.GreatNum - list[1]) * _kaleidxScopeGateExLifePhaseData.subLife[1];
				num += (int)(scoreList.GoodNum - list[2]) * _kaleidxScopeGateExLifePhaseData.subLife[2];
				num += (int)(scoreList.MissNum - list[3]) * _kaleidxScopeGateExLifePhaseData.subLife[3];
			}
			else
			{
				num += (int)scoreList.GreatNum;
				num += (int)scoreList.GoodNum;
				num += (int)scoreList.MissNum;
			}
			SetDecreaseLife(playerIndex, num);
		}

		public bool IsGameOver()
		{
			bool result = true;
			for (int i = 0; i < 2; i++)
			{
				if (restLifeList[i] > 0)
				{
					result = false;
					break;
				}
			}
			if (IsLastTrack())
			{
				result = true;
			}
			return result;
		}

		public bool IsLifeGameOver(int monitorIndex)
		{
			bool result = true;
			if (restLifeList[monitorIndex] > 0)
			{
				result = false;
			}
			return result;
		}

		public void ConvertGateIdToCourseId()
		{
			foreach (KeyValuePair<int, KaleidxScopeCourseData> kaleidxScopeCourse in Singleton<DataManager>.Instance.GetKaleidxScopeCourses())
			{
				if (kaleidxScopeCourse.Value.gateName.id == gateId)
				{
					courseId = kaleidxScopeCourse.Value.name.id;
					break;
				}
			}
		}

		public List<Manager.UserDatas.UserKaleidxScope> GetValidKaleidxScopeList(UserData userData)
		{
			List<Manager.UserDatas.UserKaleidxScope> list = new List<Manager.UserDatas.UserKaleidxScope>();
			foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
			{
				KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(userKaleidxScope.gateId);
				if (kaleidxScopeGate != null && Singleton<EventManager>.Instance.IsOpenEvent(kaleidxScopeGate.eventName.id))
				{
					list.Add(userKaleidxScope);
				}
			}
			return list;
		}

		public List<Manager.UserDatas.UserKaleidxScope> GetValidKaleidxScopeList(UserData userData, KaleidxScopePhase kaleidxScopePhase)
		{
			List<Manager.UserDatas.UserKaleidxScope> list = new List<Manager.UserDatas.UserKaleidxScope>();
			foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
			{
				KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(userKaleidxScope.gateId);
				if (kaleidxScopeGate != null && Singleton<EventManager>.Instance.IsOpenEvent(kaleidxScopeGate.eventName.id) && (kaleidxScopePhase != KaleidxScopePhase.CenterTowerCleared || kaleidxScopeGate.gateType != GateTypeID.CenterTower) && (kaleidxScopePhase != KaleidxScopePhase.AfterLoseEvent || kaleidxScopeGate.positionId != 7) && (kaleidxScopePhase != KaleidxScopePhase.OpenHopeGate || kaleidxScopeGate.gateType != GateTypeID.Boss) && (kaleidxScopePhase != KaleidxScopePhase.ClearHopeGate || kaleidxScopeGate.gateType != GateTypeID.Boss) && (kaleidxScopePhase != KaleidxScopePhase.LastBoss || kaleidxScopeGate.gateType != GateTypeID.Boss))
				{
					list.Add(userKaleidxScope);
				}
			}
			return list;
		}

		public bool CompletedDownload()
		{
			Singleton<NotesListManager>.Instance.CreateScore();
			foreach (KeyValuePair<int, KaleidxScopeCourseData> kaleidxScopeCourse in Singleton<DataManager>.Instance.GetKaleidxScopeCourses())
			{
				if (!Singleton<EventManager>.Instance.IsOpenEvent(kaleidxScopeCourse.Value.eventName.id))
				{
					continue;
				}
				List<KaleidxScopeMusicGroupData> list = new List<KaleidxScopeMusicGroupData>();
				if (IsEqualsGateType(kaleidxScopeCourse.Value.GetID(), GateTypeID.LastBoss))
				{
					list.Add(Singleton<DataManager>.Instance.GetKaleidxScopeMusicGroup(kaleidxScopeCourse.Value.musicGroup01Name.id));
				}
				else
				{
					list.Add(Singleton<DataManager>.Instance.GetKaleidxScopeMusicGroup(kaleidxScopeCourse.Value.musicGroup01Name.id));
					list.Add(Singleton<DataManager>.Instance.GetKaleidxScopeMusicGroup(kaleidxScopeCourse.Value.musicGroup02Name.id));
					list.Add(Singleton<DataManager>.Instance.GetKaleidxScopeMusicGroup(kaleidxScopeCourse.Value.musicGroup03Name.id));
				}
				foreach (KaleidxScopeMusicGroupData item in list)
				{
					if (item == null || item.musicIds == null)
					{
						continue;
					}
					foreach (StringID item2 in item.musicIds.list)
					{
						if (!Singleton<NotesListManager>.Instance.GetNotesList().ContainsKey(item2.id))
						{
							return false;
						}
						NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[item2.id];
						for (int i = 0; i < 4; i++)
						{
							if (notesWrapper.IsEnable[i] && !notesWrapper.IsExistsScore[i])
							{
								return false;
							}
						}
					}
				}
			}
			return true;
		}

		public bool IsLastTrack()
		{
			if (GameManager.IsKaleidxScopeMode)
			{
				uint num = 0u;
				num = (IsEqualsGateType(GateTypeID.LastBoss) ? 1u : 3u);
				return GameManager.MusicTrackNumber >= num;
			}
			return false;
		}

		public void SetIsWatchSpecialAnim(bool enable)
		{
			_isWatchSpecialAnim = enable;
		}

		public bool IsWatchSpecialAnim()
		{
			return _isWatchSpecialAnim;
		}

		public void SetIsWatchedSpecialAnim(bool enable)
		{
			_isWatchedSpecialAnim = enable;
		}

		public bool IsWatchedSpecialAnim()
		{
			return _isWatchedSpecialAnim;
		}

		public bool CheckGetHopeGate(ref UserData userData)
		{
			bool result = false;
			KaleidxScopeCourseData kaleidxScopeCourseData = SearchSpecialCourse(GateTypeID.Hope);
			if (kaleidxScopeCourseData != null && Singleton<EventManager>.Instance.IsOpenEvent(kaleidxScopeCourseData.eventName.id))
			{
				foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
				{
					if (userKaleidxScope.gateId == kaleidxScopeCourseData.gateName.id && !userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound)
					{
						userData.AddKaleidxScopeGate(kaleidxScopeCourseData.gateName.id);
					}
				}
			}
			return result;
		}

		public bool IsHideMusicData(int trackNo = -1)
		{
			bool flag = false;
			for (int i = 0; i < 2; i++)
			{
				GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(i, trackNo);
				if (gameScore != null && gameScore.IsSpecialMusic)
				{
					flag = true;
					break;
				}
			}
			if (!flag && IsLastTrack() && IsEqualsGateType(GateTypeID.Boss))
			{
				flag = true;
			}
			return flag;
		}

		public void SetIsSpecialMusicTrack(bool enable)
		{
			_isSpecialMusicTrack = enable;
		}

		public bool IsSpecialMusicTrack()
		{
			return _isSpecialMusicTrack;
		}

		public bool IsEqualsGateType(GateTypeID gateType)
		{
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate == null)
			{
				return false;
			}
			return kaleidxScopeGate.gateType == gateType;
		}

		public bool IsEqualsGateType(int gateID, GateTypeID gateType)
		{
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateID);
			if (kaleidxScopeGate == null)
			{
				return false;
			}
			return kaleidxScopeGate.gateType == gateType;
		}

		public bool IsSpecialEvent()
		{
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate == null)
			{
				return false;
			}
			bool result = false;
			switch (kaleidxScopeGate.gateType)
			{
			case GateTypeID.Boss:
				result = IsLastTrack();
				break;
			case GateTypeID.LastBoss:
			{
				for (int i = 0; i < 2; i++)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
					if (!userData.IsEntry)
					{
						continue;
					}
					foreach (Manager.UserDatas.UserKaleidxScope validKaleidxScope in GetValidKaleidxScopeList(userData))
					{
						if (validKaleidxScope.gateId == gateId && validKaleidxScope.isGateFound && validKaleidxScope.isKeyFound && !validKaleidxScope.isClear && !validKaleidxScope.isInfoWatched)
						{
							result = true;
						}
					}
				}
				break;
			}
			}
			return result;
		}

		public bool IsSpecialGate()
		{
			if (IsEqualsGateType(GateTypeID.Boss))
			{
				return true;
			}
			if (IsEqualsGateType(GateTypeID.LastBoss))
			{
				for (int i = 0; i < 2; i++)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
					if (!userData.IsEntry)
					{
						continue;
					}
					foreach (Manager.UserDatas.UserKaleidxScope validKaleidxScope in GetValidKaleidxScopeList(userData))
					{
						if (validKaleidxScope.gateId == gateId && validKaleidxScope.isGateFound && validKaleidxScope.isKeyFound && !validKaleidxScope.isClear)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		public bool IsViewableSpecialEffect()
		{
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate == null)
			{
				return false;
			}
			bool result = false;
			switch (kaleidxScopeGate.gateType)
			{
			case GateTypeID.Boss:
				return true;
			case GateTypeID.LastBoss:
			{
				for (int i = 0; i < 2; i++)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
					if (!userData.IsEntry)
					{
						continue;
					}
					foreach (Manager.UserDatas.UserKaleidxScope validKaleidxScope in GetValidKaleidxScopeList(userData))
					{
						if (validKaleidxScope.gateId == gateId && !validKaleidxScope.isClear)
						{
							result = true;
						}
					}
				}
				break;
			}
			}
			return result;
		}

		public void UpdateLoseEventGateClear(bool isClear)
		{
			for (int i = 0; i < 2; i++)
			{
				if (!_isLoseEventWatched[i])
				{
					continue;
				}
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				KaleidxScopeCourseData kaleidxScopeData = SearchSpecialCourse(GateTypeID.Boss);
				if (kaleidxScopeData != null)
				{
					GetValidKaleidxScopeList(userData).Find((Manager.UserDatas.UserKaleidxScope a) => a.gateId == kaleidxScopeData.gateName.id).isClear = isClear;
					userData.AddCollections(UserData.Collection.Title, 559999);
					userData.Detail.EquipTitleID = 559999;
				}
			}
		}

		public void AddHopeGateData()
		{
			for (int i = 0; i < 2; i++)
			{
				if (_isLoseEventWatched[i])
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
					KaleidxScopeCourseData kaleidxScopeCourseData = SearchSpecialCourse(GateTypeID.Hope);
					if (kaleidxScopeCourseData != null)
					{
						userData.AddKaleidxScopeKey(kaleidxScopeCourseData.name.id);
					}
				}
			}
		}

		public void AddLastBossReward(int monitorIndex)
		{
			if (!firstClearList[monitorIndex])
			{
				return;
			}
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
			KaleidxScopeCourseData kaleidxScopeCourseData = SearchSpecialCourse(GateTypeID.LastBoss);
			if (kaleidxScopeCourseData != null)
			{
				int presentId = 0;
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Icon, kaleidxScopeCourseData.iconName.id, out presentId))
				{
					userData.NewItemList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				int presentId2 = 0;
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Music, 11821, out presentId2))
				{
					userData.NewItemList.Add(new Manager.UserDatas.UserItem(presentId2));
				}
				int presentId3 = 0;
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Partner, 34, out presentId3))
				{
					userData.NewItemList.Add(new Manager.UserDatas.UserItem(presentId3));
				}
			}
		}

		public KaleidxScopeCourseData SearchSpecialCourse(GateTypeID gateTypeID)
		{
			foreach (KeyValuePair<int, KaleidxScopeCourseData> kaleidxScopeCourse in Singleton<DataManager>.Instance.GetKaleidxScopeCourses())
			{
				KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(kaleidxScopeCourse.Value.gateName.id);
				if (kaleidxScopeGate != null && kaleidxScopeGate.gateType == gateTypeID)
				{
					return kaleidxScopeCourse.Value;
				}
			}
			return null;
		}

		public int GetGatePositionID(KaleidxScopeGateData gateData, int monitorIndex)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
			if (Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData) < KaleidxScopePhase.OpenHopeGate)
			{
				return gateData.positionId;
			}
			return gateData.positionIdEx;
		}

		public bool IsViewSpecialAnimation()
		{
			if (_isWatchedSpecialAnim)
			{
				return false;
			}
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData.IsEntry && !userData.IsClearSelectKaleidxScopeGate(gateId))
				{
					if (IsEqualsGateType(GateTypeID.Hope))
					{
						_isWatchedSpecialAnim = true;
						return false;
					}
					return IsLastTrack();
				}
			}
			return false;
		}

		public KaleidxScopePhase GetUserKaleidxScopePhase(UserData userData)
		{
			KaleidxScopePhase kaleidxScopePhase = KaleidxScopePhase.Normal;
			foreach (Manager.UserDatas.UserKaleidxScope validKaleidxScope in GetValidKaleidxScopeList(userData))
			{
				KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(validKaleidxScope.gateId);
				if (kaleidxScopeGate == null)
				{
					continue;
				}
				if (kaleidxScopeGate.gateType == GateTypeID.CenterTower)
				{
					if (validKaleidxScope.isClear)
					{
						kaleidxScopePhase = KaleidxScopePhase.CenterTowerCleared;
					}
					else if (validKaleidxScope.isGateFound)
					{
						kaleidxScopePhase = KaleidxScopePhase.FoundCenterTower;
					}
				}
				if (kaleidxScopeGate.gateType == GateTypeID.Boss && validKaleidxScope.isClear)
				{
					kaleidxScopePhase = KaleidxScopePhase.AfterLoseEvent;
				}
				if (kaleidxScopeGate.gateType == GateTypeID.Hope)
				{
					if (validKaleidxScope.isKeyFound && validKaleidxScope.isGateFound && validKaleidxScope.isClear)
					{
						kaleidxScopePhase = KaleidxScopePhase.ClearHopeGate;
					}
					else if (validKaleidxScope.isKeyFound && validKaleidxScope.isGateFound)
					{
						kaleidxScopePhase = KaleidxScopePhase.OpenHopeGate;
					}
				}
				if (kaleidxScopeGate.gateType == GateTypeID.LastBoss)
				{
					if (validKaleidxScope.isKeyFound && validKaleidxScope.isGateFound && validKaleidxScope.isClear)
					{
						kaleidxScopePhase = KaleidxScopePhase.AllClear;
					}
					else if (validKaleidxScope.isKeyFound && validKaleidxScope.isGateFound)
					{
						kaleidxScopePhase = KaleidxScopePhase.LastBoss;
					}
				}
			}
			if (kaleidxScopePhase >= KaleidxScopePhase.CenterTowerCleared && IsEntryBanUser())
			{
				kaleidxScopePhase = KaleidxScopePhase.FoundCenterTower;
			}
			return kaleidxScopePhase;
		}

		public void PlayBGMUserKaleidxScopePhase(bool leftEntry, bool rightEntry, KaleidxScopePhase leftPhase, KaleidxScopePhase rightPhase, bool result)
		{
			List<bool> list = new List<bool> { leftEntry, rightEntry };
			List<KaleidxScopePhase> list2 = new List<KaleidxScopePhase> { leftPhase, rightPhase };
			List<Cue> list3 = new List<Cue>
			{
				Cue.BGM_KALEID_SELECT,
				Cue.BGM_KALEID_SELECT
			};
			if (result)
			{
				list3[0] = Cue.BGM_KALEID_RESULT;
			}
			list3[1] = Cue.BGM_KALEID_SELECT_BLACK;
			List<Cue> list4 = new List<Cue>
			{
				list3[0],
				list3[0]
			};
			for (int i = 0; i < 2; i++)
			{
				switch (list2[i])
				{
				case KaleidxScopePhase.Normal:
				case KaleidxScopePhase.FoundCenterTower:
				case KaleidxScopePhase.AllClear:
					list4[i] = list3[0];
					break;
				case KaleidxScopePhase.CenterTowerCleared:
				case KaleidxScopePhase.AfterLoseEvent:
				case KaleidxScopePhase.OpenHopeGate:
				case KaleidxScopePhase.ClearHopeGate:
				case KaleidxScopePhase.LastBoss:
					list4[i] = list3[1];
					break;
				default:
					list4[i] = list3[0];
					break;
				}
			}
			if (!(leftEntry && rightEntry))
			{
				for (int j = 0; j < 2; j++)
				{
					if (!list[j])
					{
						list4[j] = list4[(j + 1) % 2];
					}
				}
			}
			List<SoundTarget> list5 = new List<SoundTarget>
			{
				SoundTarget.Left,
				SoundTarget.Right
			};
			for (int k = 0; k < 2; k++)
			{
				SoundManager.PlayBGM(list4[k], (int)list5[k]);
			}
		}

		public HashSet<CommonProcess.MovieType> GetNecessaryKaleidxScopeMovieSet(bool isTotalResult)
		{
			HashSet<CommonProcess.MovieType> hashSet = new HashSet<CommonProcess.MovieType>();
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				KaleidxScopePhase userKaleidxScopePhase = GetUserKaleidxScopePhase(userData);
				bool flag = false;
				if (isTotalResult)
				{
					Manager.UserDatas.UserKaleidxScope userKaleidxScope = GetValidKaleidxScopeList(userData).Find((Manager.UserDatas.UserKaleidxScope item) => item.gateId == gateId);
					if (userKaleidxScope != null && userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && !userKaleidxScope.isClear && restLifeList[i] > 0)
					{
						flag = true;
					}
				}
				switch (userKaleidxScopePhase)
				{
				case KaleidxScopePhase.Normal:
				case KaleidxScopePhase.AllClear:
					hashSet.Add(CommonProcess.MovieType.Kaleidx_01);
					break;
				case KaleidxScopePhase.FoundCenterTower:
					hashSet.Add(CommonProcess.MovieType.Kaleidx_01);
					if (isTotalResult && flag)
					{
						hashSet.Add(CommonProcess.MovieType.Kaleidx_03);
					}
					break;
				case KaleidxScopePhase.CenterTowerCleared:
				case KaleidxScopePhase.AfterLoseEvent:
				case KaleidxScopePhase.OpenHopeGate:
				case KaleidxScopePhase.ClearHopeGate:
					hashSet.Add(CommonProcess.MovieType.Kaleidx_02);
					break;
				case KaleidxScopePhase.LastBoss:
					hashSet.Add(CommonProcess.MovieType.Kaleidx_02);
					if (isTotalResult && flag)
					{
						hashSet.Add(CommonProcess.MovieType.Kaleidx_04);
					}
					break;
				}
			}
			return hashSet;
		}
	}
}
