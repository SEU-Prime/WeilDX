using System.Collections.Generic;
using DB;
using MAI2.Util;
using MAI2System;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Process;
using UnityEngine;

public class KaleidxScopeTotalResultState : StateMachineBase<KaleidxScopeTotalResultState, KaleidxScopeTotalResultState.StateType>
{
	public enum StateType
	{
		Fade,
		Update,
		UnlockMusic,
		TimeUp,
		Release
	}

	public enum NextProcessType
	{
		KaleidxScopeUnlock,
		TotalResult
	}

	public class Fade : StateBase<KaleidxScopeTotalResultState, StateType>
	{
		public Fade(KaleidxScopeTotalResultState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			ProcessDataContainer container = stateMachine.container;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeTotalResultMonitor.entry)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, i, true));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50006, i, false));
				}
				else
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, i, false));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50006, i, true));
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
					kaleidxScopeTotalResultMonitor.kaleidxScopePhase = Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData);
				}
			}
			if (!(bool)container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50010)))
			{
				HashSet<CommonProcess.MovieType> necessaryKaleidxScopeMovieSet = Singleton<KaleidxScopeManager>.Instance.GetNecessaryKaleidxScopeMovieSet(!stateMachine.skipUnlockMusic);
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50011, necessaryKaleidxScopeMovieSet));
			}
			bool flag = Singleton<KaleidxScopeManager>.Instance.IsEntryBanUser();
			bool flag2 = Singleton<KaleidxScopeManager>.Instance.gateTypeID != GateTypeID.Normal;
			stateMachine.skipUnlockMusic = flag2 && flag;
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			ProcessDataContainer container = stateMachine.container;
			if (!(bool)container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50007)))
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				switch (Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData))
				{
				case KaleidxScopeManager.KaleidxScopePhase.Normal:
				case KaleidxScopeManager.KaleidxScopePhase.FoundCenterTower:
				case KaleidxScopeManager.KaleidxScopePhase.AllClear:
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50013, i, CommonProcess.MovieType.Kaleidx_01));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50014, CommonProcess.MovieType.Kaleidx_01));
					break;
				case KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared:
				case KaleidxScopeManager.KaleidxScopePhase.AfterLoseEvent:
				case KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate:
				case KaleidxScopeManager.KaleidxScopePhase.ClearHopeGate:
				case KaleidxScopeManager.KaleidxScopePhase.LastBoss:
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50013, i, CommonProcess.MovieType.Kaleidx_02));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50014, CommonProcess.MovieType.Kaleidx_02));
					break;
				default:
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50013, i, CommonProcess.MovieType.Kaleidx_01));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50014, CommonProcess.MovieType.Kaleidx_01));
					break;
				}
			}
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50008));
			stateMachine.container.processManager.NotificationFadeIn();
			stateMachine.ChangeState(new Update(stateMachine, StateType.Update));
		}

		public override void OnExit()
		{
		}
	}

	public class Update : StateBase<KaleidxScopeTotalResultState, StateType>
	{
		private const float TimeLimit = 30f;

		private float timer;

		private bool bothSkip;

		private const float SkipWaitTimeIn = 3f;

		private const float SkipWaitTimeInClear = 5f;

		public Update(KaleidxScopeTotalResultState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			timer = 0f;
			bothSkip = false;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor = stateMachine.monitorList[i];
				kaleidxScopeTotalResultMonitor.Skip = !kaleidxScopeTotalResultMonitor.entry;
				if (!kaleidxScopeTotalResultMonitor.entry)
				{
					continue;
				}
				KaleidxScopeTotalResultController kaleidxScopeTotalResultController = kaleidxScopeTotalResultMonitor.GetKaleidxScopeTotalResultController();
				kaleidxScopeTotalResultController.monitorIndex = i;
				int restLife = Singleton<KaleidxScopeManager>.Instance.GetRestLife(i);
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				List<UserKaleidxScope> validKaleidxScopeList = Singleton<KaleidxScopeManager>.Instance.GetValidKaleidxScopeList(userData);
				bool flag = false;
				bool flag2 = false;
				foreach (UserKaleidxScope item in validKaleidxScopeList)
				{
					if (item.gateId == Singleton<KaleidxScopeManager>.Instance.gateId && item.isGateFound && item.isKeyFound && !stateMachine.skipUnlockMusic)
					{
						flag = true;
						flag2 = item.isClear;
						break;
					}
				}
				if (flag && restLife > 0)
				{
					kaleidxScopeTotalResultController.PlayAnimation(KaleidxScopeTotalResultController.AnimState.InClear);
					kaleidxScopeTotalResultMonitor.skipButtonWaitTime = 5f;
					if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Hope) || Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss))
					{
						kaleidxScopeTotalResultController.SetVisibleFrame(isVisible: false);
					}
				}
				else
				{
					kaleidxScopeTotalResultController.PlayAnimation(KaleidxScopeTotalResultController.AnimState.In);
					kaleidxScopeTotalResultMonitor.skipButtonWaitTime = 3f;
					kaleidxScopeTotalResultController.SetVisibleFrame(isVisible: true);
				}
				if (Singleton<KaleidxScopeManager>.Instance.IsChallengeExLife)
				{
					kaleidxScopeTotalResultController.PlayLifeAnimation(KaleidxScopeTotalResultController.LifeAnimState.Special_Result_In);
				}
				else
				{
					kaleidxScopeTotalResultController.PlayLifeAnimation(KaleidxScopeTotalResultController.LifeAnimState.Result_In);
				}
				KaleidxScopeResultTextController resultTextController = kaleidxScopeTotalResultController.GetResultTextController();
				if (flag && restLife > 0)
				{
					resultTextController.SetClearTextVisable(visable: true);
					resultTextController.SetFailedTextVisable(visable: false);
					resultTextController.SetEffectVisable(visable: true);
					SoundManager.PlaySE(Cue.SE_KALEID_CLEAR, i);
				}
				else if (flag && restLife <= 0)
				{
					resultTextController.SetClearTextVisable(visable: false);
					resultTextController.SetFailedTextVisable(visable: true);
					resultTextController.SetEffectVisable(visable: false);
				}
				else
				{
					resultTextController.SetClearTextVisable(visable: false);
					resultTextController.SetFailedTextVisable(visable: false);
					resultTextController.SetEffectVisable(visable: false);
				}
				if (flag && restLife > 0 && !flag2)
				{
					kaleidxScopeTotalResultMonitor.unlockMusic = true;
					Singleton<KaleidxScopeManager>.Instance.firstClearList[i] = true;
				}
			}
			for (int j = 0; j < 2; j++)
			{
				KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor2 = stateMachine.monitorList[j];
				if (kaleidxScopeTotalResultMonitor2.entry)
				{
					kaleidxScopeTotalResultMonitor2.GetKaleidxScopeTotalResultController().GetResultListController().SetTrackDatasVisable(Singleton<GamePlayManager>.Instance.GetScoreListCount());
				}
			}
			for (int k = 0; k < 2; k++)
			{
				KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor3 = stateMachine.monitorList[k];
				if (!kaleidxScopeTotalResultMonitor3.entry)
				{
					continue;
				}
				KaleidxScopeResultListController resultListController = kaleidxScopeTotalResultMonitor3.GetKaleidxScopeTotalResultController().GetResultListController();
				List<KOP_ResultTrackData> resultTrackDatas = resultListController.GetResultTrackDatas();
				uint num = 0u;
				int num2 = 0;
				int scoreListCount = Singleton<GamePlayManager>.Instance.GetScoreListCount();
				for (int l = 0; l < scoreListCount; l++)
				{
					GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(k, l);
					int musicId = gameScore.SessionInfo.musicId;
					MusicData music = Singleton<DataManager>.Instance.GetMusic(musicId);
					int difficulty = gameScore.SessionInfo.difficulty;
					string str = music.name.str;
					ConstParameter.ScoreKind scoreKind = GameManager.GetScoreKind(musicId);
					Texture2D jacketThumbTexture2D = stateMachine.container.assetManager.GetJacketThumbTexture2D(music.thumbnailName);
					uint achivement = Singleton<GamePlayManager>.Instance.GetAchivement(k, l);
					int deluxeScore = (int)Singleton<GamePlayManager>.Instance.GetDeluxeScore(k, l);
					Notes notes = music.notesData[difficulty];
					int level = notes.level;
					MusicLevelID musicLevelID = (MusicLevelID)notes.musicLevelID;
					bool isSpecial = false;
					if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Boss))
					{
						isSpecial = gameScore.IsSpecialMusic;
					}
					else if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss))
					{
						isSpecial = gameScore.IsSpecialMusic && Singleton<GamePlayManager>.Instance.IsSkipGame();
					}
					resultTrackDatas[l].Initialize(isSpecial);
					resultTrackDatas[l].SetDisplay(isResultOpen: true);
					resultTrackDatas[l].SetMusicData(l, str, scoreKind, jacketThumbTexture2D, Singleton<DataManager>.Instance.IsLong(music.longMusic));
					resultTrackDatas[l].SetDeluxeScore(deluxeScore);
					resultTrackDatas[l].SetDifficultyLevel(level, musicLevelID, difficulty);
					resultTrackDatas[l].SetAchievementData(achivement);
					num += achivement;
					num2 += deluxeScore;
				}
				resultListController.SetTotalAchievement(num);
				resultListController.SetTotalDeluxeScore(num2);
				resultListController.SetKaleidxScopeLife(Singleton<KaleidxScopeManager>.Instance.restLifeList[k]);
				Singleton<KaleidxScopeManager>.Instance.totalAchievementList[k] = num;
				Singleton<KaleidxScopeManager>.Instance.totalDeluxeScoreList[k] = num2;
			}
			for (int m = 0; m < 2; m++)
			{
				KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor4 = stateMachine.monitorList[m];
				if (kaleidxScopeTotalResultMonitor4.entry)
				{
					KaleidxScopeTotalResultController kaleidxScopeTotalResultController2 = kaleidxScopeTotalResultMonitor4.GetKaleidxScopeTotalResultController();
					KaleidxScopeResultCharaController resultCharaController = kaleidxScopeTotalResultController2.GetResultCharaController();
					KaleidxScopeResultCharaController.SpriteType spriteType = ConvertGateIdToCharaSpriteType(Singleton<KaleidxScopeManager>.Instance.gateId);
					resultCharaController.ChangeSprite(spriteType);
					KaleidxScopeResultIconController resultIconController = kaleidxScopeTotalResultController2.GetResultIconController();
					KaleidxScopeResultIconController.SpriteType spriteType2 = ConvertGateIdToIconSpriteType(Singleton<KaleidxScopeManager>.Instance.gateId);
					resultIconController.ChangeSprite(spriteType2);
				}
			}
			Singleton<KaleidxScopeManager>.Instance.PlayBGMUserKaleidxScopePhase(stateMachine.monitorList[0].entry, stateMachine.monitorList[1].entry, stateMachine.monitorList[0].kaleidxScopePhase, stateMachine.monitorList[1].kaleidxScopePhase, result: true);
		}

		public override void OnUpdateInput()
		{
			if (stateMachine.timeUp)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeTotalResultMonitor.entry && !(kaleidxScopeTotalResultMonitor.skipButtonWaitTime > 0f) && !kaleidxScopeTotalResultMonitor.Skip && InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
				{
					kaleidxScopeTotalResultMonitor.Skip = true;
					KaleidxScopeTotalResultButtonController buttonController = kaleidxScopeTotalResultMonitor.GetButtonController();
					buttonController.SetButtons(KaleidxScopeTotalResultButtonController.ButtonControlType.NextOut);
					buttonController.SetAnimationActive(0);
				}
			}
		}

		public override void OnUpdate()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeTotalResultMonitor.entry)
				{
					float skipButtonWaitTime = kaleidxScopeTotalResultMonitor.skipButtonWaitTime;
					if (kaleidxScopeTotalResultMonitor.skipButtonWaitTime > 0f)
					{
						kaleidxScopeTotalResultMonitor.skipButtonWaitTime -= Time.deltaTime;
					}
					if (skipButtonWaitTime > 0f && kaleidxScopeTotalResultMonitor.skipButtonWaitTime <= 0f)
					{
						kaleidxScopeTotalResultMonitor.GetButtonController().SetButtons(KaleidxScopeTotalResultButtonController.ButtonControlType.NextIn);
					}
				}
			}
			if (timer < 30f)
			{
				timer += Time.deltaTime;
			}
			if (timer >= 30f)
			{
				stateMachine.timeUp = true;
			}
			bothSkip = stateMachine.monitorList[0].Skip && stateMachine.monitorList[1].Skip;
			if (!bothSkip)
			{
				for (int j = 0; j < 2; j++)
				{
					KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor2 = stateMachine.monitorList[j];
					if (kaleidxScopeTotalResultMonitor2.entry && kaleidxScopeTotalResultMonitor2.Skip)
					{
						stateMachine.ShowWaitWindowLower(j);
					}
				}
			}
			if (stateMachine.timeUp || bothSkip)
			{
				if (stateMachine.monitorList[0].unlockMusic || stateMachine.monitorList[1].unlockMusic)
				{
					stateMachine.ChangeState(new UnlockMusic(stateMachine, StateType.UnlockMusic));
				}
				else
				{
					stateMachine.ChangeState(new TimeUp(stateMachine, StateType.TimeUp));
				}
			}
		}

		public override void OnExit()
		{
		}

		private KaleidxScopeResultCharaController.SpriteType ConvertGateIdToCharaSpriteType(int gateId)
		{
			KaleidxScopeResultCharaController.SpriteType result = KaleidxScopeResultCharaController.SpriteType.Kaleidx_01;
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate != null)
			{
				result = ((kaleidxScopeGate.gateType != GateTypeID.LastBoss) ? ((KaleidxScopeResultCharaController.SpriteType)kaleidxScopeGate.designDataId) : ((!Singleton<KaleidxScopeManager>.Instance.IsSpecialGate()) ? KaleidxScopeResultCharaController.SpriteType.Kaleidx_11 : ((KaleidxScopeResultCharaController.SpriteType)kaleidxScopeGate.designDataId)));
			}
			return result;
		}

		private KaleidxScopeResultIconController.SpriteType ConvertGateIdToIconSpriteType(int gateId)
		{
			KaleidxScopeResultIconController.SpriteType result = KaleidxScopeResultIconController.SpriteType.Kaleidx_01;
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate != null)
			{
				result = (KaleidxScopeResultIconController.SpriteType)kaleidxScopeGate.designDataId;
			}
			return result;
		}
	}

	public class UnlockMusic : StateBase<KaleidxScopeTotalResultState, StateType>
	{
		private const float TimeLimit = 5f;

		private const float ShowButtonTime = 1f;

		private float timer;

		private bool bothSkip;

		private bool timeUp;

		private int rewardMusicIndex;

		public UnlockMusic(KaleidxScopeTotalResultState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeTotalResultMonitor.entry)
				{
					kaleidxScopeTotalResultMonitor.Skip = true;
				}
				else if (kaleidxScopeTotalResultMonitor.unlockMusic)
				{
					stateMachine.HideWaitWindowLower(i);
					kaleidxScopeTotalResultMonitor.Skip = false;
					KaleidxScopeCourseData kaleidxScopeCourse = Singleton<DataManager>.Instance.GetKaleidxScopeCourse(Singleton<KaleidxScopeManager>.Instance.courseId);
					if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Hope))
					{
						int[] hOPE_GATE_EX_REWARD = Singleton<KaleidxScopeManager>.Instance.HOPE_GATE_EX_REWARD;
						for (int j = 0; j < hOPE_GATE_EX_REWARD.Length; j++)
						{
							stateMachine.rewardMusicID.Add(hOPE_GATE_EX_REWARD[j]);
						}
					}
					stateMachine.rewardMusicID.Add(kaleidxScopeCourse.getMusicName.id);
					InitMusicWindow(stateMachine.rewardMusicID[rewardMusicIndex], i);
				}
				else
				{
					stateMachine.ShowWaitWindowLower(i);
					kaleidxScopeTotalResultMonitor.Skip = true;
				}
			}
		}

		private void InitMusicWindow(int musicID, int monitorIndex)
		{
			KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor = stateMachine.monitorList[monitorIndex];
			MusicData music = Singleton<DataManager>.Instance.GetMusic(musicID);
			string str = music.name.str;
			Texture2D jacketTexture2D = stateMachine.container.assetManager.GetJacketTexture2D(music.jacketFile);
			Sprite jacket = Sprite.Create(jacketTexture2D, new Rect(0f, 0f, jacketTexture2D.width, jacketTexture2D.height), new Vector2(0.5f, 0.5f));
			MusicWindow musicWindow = kaleidxScopeTotalResultMonitor.GetMusicWindow();
			musicWindow.gameObject.SetActive(value: true);
			musicWindow.Set(jacket, str);
			musicWindow.Play(null);
			SoundManager.PlaySE(Cue.JINGLE_MAP_GET, monitorIndex);
			rewardMusicIndex++;
		}

		public override void OnUpdateInput()
		{
			if (timeUp || timer < 1f)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeTotalResultMonitor.entry && !kaleidxScopeTotalResultMonitor.Skip && InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
				{
					kaleidxScopeTotalResultMonitor.Skip = true;
					kaleidxScopeTotalResultMonitor.GetMusicWindow().Skip();
					KaleidxScopeTotalResultButtonController buttonController = kaleidxScopeTotalResultMonitor.GetButtonController();
					buttonController.SetButtons(KaleidxScopeTotalResultButtonController.ButtonControlType.NextOut);
					buttonController.SetAnimationActive(0);
				}
			}
		}

		public override void OnUpdate()
		{
			float num = timer;
			if (timer < 5f)
			{
				timer += Time.deltaTime;
			}
			for (int i = 0; i < 2; i++)
			{
				if (timer >= 5f)
				{
					if (stateMachine.rewardMusicID.Count <= rewardMusicIndex)
					{
						timeUp = true;
					}
					else
					{
						KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor = stateMachine.monitorList[i];
						if (!kaleidxScopeTotalResultMonitor.entry || !kaleidxScopeTotalResultMonitor.unlockMusic)
						{
							continue;
						}
						timer = 0f;
						stateMachine.monitorList[i].Skip = false;
						InitMusicWindow(stateMachine.rewardMusicID[rewardMusicIndex], i);
					}
				}
				if (!stateMachine.monitorList[i].Skip)
				{
					continue;
				}
				if (stateMachine.rewardMusicID.Count <= rewardMusicIndex)
				{
					stateMachine.monitorList[i].Skip = true;
					continue;
				}
				KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor2 = stateMachine.monitorList[i];
				if (kaleidxScopeTotalResultMonitor2.entry && kaleidxScopeTotalResultMonitor2.unlockMusic)
				{
					timer = 0f;
					stateMachine.monitorList[i].Skip = false;
					InitMusicWindow(stateMachine.rewardMusicID[rewardMusicIndex], i);
				}
			}
			for (int j = 0; j < 2; j++)
			{
				KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor3 = stateMachine.monitorList[j];
				if (kaleidxScopeTotalResultMonitor3.entry && kaleidxScopeTotalResultMonitor3.unlockMusic && num < 1f && timer >= 1f)
				{
					kaleidxScopeTotalResultMonitor3.GetButtonController().SetButtons(KaleidxScopeTotalResultButtonController.ButtonControlType.NextIn);
				}
			}
			bothSkip = stateMachine.monitorList[0].Skip && stateMachine.monitorList[1].Skip;
			if (!bothSkip)
			{
				for (int k = 0; k < 2; k++)
				{
					KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor4 = stateMachine.monitorList[k];
					if (kaleidxScopeTotalResultMonitor4.entry && kaleidxScopeTotalResultMonitor4.Skip)
					{
						stateMachine.ShowWaitWindowLower(k);
					}
				}
			}
			if (timeUp || bothSkip)
			{
				stateMachine.ChangeState(new TimeUp(stateMachine, StateType.TimeUp));
			}
		}

		public override void OnExit()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeTotalResultMonitor kaleidxScopeTotalResultMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeTotalResultMonitor.entry && kaleidxScopeTotalResultMonitor.unlockMusic && !kaleidxScopeTotalResultMonitor.Skip)
				{
					kaleidxScopeTotalResultMonitor.GetMusicWindow().Skip();
					KaleidxScopeTotalResultButtonController buttonController = kaleidxScopeTotalResultMonitor.GetButtonController();
					buttonController.SetButtons(KaleidxScopeTotalResultButtonController.ButtonControlType.NextOut);
					buttonController.SetAnimationActive(0);
				}
			}
		}
	}

	public class TimeUp : StateBase<KaleidxScopeTotalResultState, StateType>
	{
		private float waitTime = 1f;

		public TimeUp(KaleidxScopeTotalResultState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			if (stateMachine.monitorList[0].unlockMusic || stateMachine.monitorList[1].unlockMusic)
			{
				stateMachine.nextProcess = NextProcessType.KaleidxScopeUnlock;
			}
			else
			{
				stateMachine.nextProcess = NextProcessType.TotalResult;
			}
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			else
			{
				stateMachine.ChangeState(new Release(stateMachine, StateType.Release));
			}
		}

		public override void OnExit()
		{
			for (int i = 0; i < 2; i++)
			{
				if (!stateMachine.monitorList[i].entry)
				{
					continue;
				}
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				UserKaleidxScope userKaleidxScope = Singleton<KaleidxScopeManager>.Instance.GetValidKaleidxScopeList(userData).Find((UserKaleidxScope a) => a.gateId == Singleton<KaleidxScopeManager>.Instance.gateId);
				if (userKaleidxScope == null || stateMachine.skipUnlockMusic)
				{
					continue;
				}
				userKaleidxScope.lastPlayDate = TimeManager.GetNowDateString();
				if (!userKaleidxScope.isGateFound || !userKaleidxScope.isKeyFound)
				{
					continue;
				}
				uint num = Singleton<KaleidxScopeManager>.Instance.totalAchievementList[i];
				int num2 = Singleton<KaleidxScopeManager>.Instance.totalDeluxeScoreList[i];
				int totalRestLife = Singleton<KaleidxScopeManager>.Instance.restLifeList[i];
				bool isClear = userKaleidxScope.isClear;
				bool flag = Singleton<KaleidxScopeManager>.Instance.restLifeList[i] > 0;
				bool flag2 = userKaleidxScope.totalAchievement < num;
				bool flag3 = false;
				if (!isClear && flag)
				{
					flag3 = true;
				}
				else if (flag && flag2)
				{
					flag3 = true;
				}
				else if (!isClear && !flag && flag2)
				{
					flag3 = true;
				}
				if (flag3)
				{
					userKaleidxScope.totalAchievement = (int)num;
					userKaleidxScope.totalDeluxscore = num2;
					userKaleidxScope.totalRestLife = totalRestLife;
				}
				if (userKaleidxScope.bestAchievement < num)
				{
					userKaleidxScope.bestAchievement = (int)num;
					userKaleidxScope.bestAchievementDate = TimeManager.GetNowDateString();
				}
				if (userKaleidxScope.bestDeluxscore < num2)
				{
					userKaleidxScope.bestDeluxscore = num2;
					userKaleidxScope.bestDeluxscoreDate = TimeManager.GetNowDateString();
				}
				userKaleidxScope.playCount++;
				if (!isClear && flag)
				{
					userKaleidxScope.isClear = true;
					userKaleidxScope.clearDate = TimeManager.GetNowDateString();
					for (int j = 0; j < stateMachine.rewardMusicID.Count; j++)
					{
						userData.AddUnlockMusic(UserData.MusicUnlock.Base, stateMachine.rewardMusicID[j]);
					}
				}
			}
			stateMachine.moveToNextProcess = true;
		}
	}

	public class Release : StateBase<KaleidxScopeTotalResultState, StateType>
	{
		public Release(KaleidxScopeTotalResultState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
		}

		public override void OnExit()
		{
		}
	}

	private List<KaleidxScopeTotalResultMonitor> monitorList = new List<KaleidxScopeTotalResultMonitor>();

	private ProcessDataContainer container;

	public List<int> rewardMusicID = new List<int>();

	public bool timeUp { get; set; }

	public bool moveToNextProcess { get; private set; }

	public NextProcessType nextProcess { get; private set; }

	public bool skipUnlockMusic { get; private set; }

	public void Initalize(List<KaleidxScopeTotalResultMonitor> _monitorList, ProcessDataContainer _container)
	{
		monitorList = _monitorList;
		container = _container;
		timeUp = false;
		moveToNextProcess = false;
		nextProcess = NextProcessType.KaleidxScopeUnlock;
		skipUnlockMusic = false;
		ChangeState(new Fade(this, StateType.Fade));
	}

	private void ShowWaitWindowLower(int monitorIndex)
	{
		ProcessManager processManager = container.processManager;
		if (!processManager.IsOpening(monitorIndex, WindowPositionID.Lower))
		{
			processManager.EnqueueMessage(monitorIndex, WindowMessageID.PlayPreparationWait, WindowPositionID.Lower);
		}
	}

	private void HideWaitWindowLower(int monitorIndex)
	{
		ProcessManager processManager = container.processManager;
		if (processManager.IsOpening(monitorIndex, WindowPositionID.Lower))
		{
			processManager.ForcedCloseWindow(monitorIndex);
		}
	}
}
