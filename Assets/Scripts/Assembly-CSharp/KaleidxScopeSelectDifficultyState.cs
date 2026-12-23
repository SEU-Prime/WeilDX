using System.Collections.Generic;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Monitor;
using Net.VO.Mai2;
using Process;
using UnityEngine;

public class KaleidxScopeSelectDifficultyState : StateMachineBase<KaleidxScopeSelectDifficultyState, KaleidxScopeSelectDifficultyState.StateType>
{
	public enum StateType
	{
		Fade,
		Update,
		TimeUp,
		FirstTimeInformation,
		Release
	}

	public class Fade : StateBase<KaleidxScopeSelectDifficultyState, StateType>
	{
		public Fade(KaleidxScopeSelectDifficultyState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeSelectDifficultyMonitor.entry)
				{
					kaleidxScopeSelectDifficultyMonitor.GetFirstInfoController().gameObject.SetActive(value: false);
				}
			}
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			stateMachine.container.processManager.NotificationFadeIn();
			bool flag = false;
			for (int i = 0; i < 2; i++)
			{
				if (stateMachine.monitorList[i].entry && !Singleton<UserDataManager>.Instance.GetUserData(i).Detail.ContentBit.IsFlagOn(ContentBitID.FirstKaleidxScopeSelect))
				{
					flag = true;
				}
			}
			if (flag)
			{
				stateMachine.ChangeState(new FirstTimeInformation(stateMachine, StateType.FirstTimeInformation));
			}
			else
			{
				stateMachine.ChangeState(new Update(stateMachine, StateType.Update));
			}
		}

		public override void OnExit()
		{
		}
	}

	public class Update : StateBase<KaleidxScopeSelectDifficultyState, StateType>
	{
		private MusicDifficultyID maxDifficulty;

		private MusicDifficultyID minDifficulty;

		private const float ShowButtonDelayTime = 2f;

		private float timer;

		public Update(KaleidxScopeSelectDifficultyState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			maxDifficulty = MusicDifficultyID.Master;
			minDifficulty = MusicDifficultyID.Master;
			KaleidxScopeGatePhaseExData kaleidxScopeGatePhaseExData = new KaleidxScopeGatePhaseExData();
			GameKaleidxScope[] gameKaleidxScopes = Singleton<OperationManager>.Instance.GetGameKaleidxScopes();
			for (int i = 0; i < gameKaleidxScopes.Length; i++)
			{
				GameKaleidxScope gameKaleidxScope = gameKaleidxScopes[i];
				if (gameKaleidxScope.gateId != Singleton<KaleidxScopeManager>.Instance.gateId)
				{
					continue;
				}
				KaleidxScopeGatePhaseData kaleidxScopeGatePhase = Singleton<DataManager>.Instance.GetKaleidxScopeGatePhase(gameKaleidxScope.gateId);
				int value = gameKaleidxScope.phaseId - 1;
				stateMachine.gatePhaseId = Mathf.Clamp(value, 0, kaleidxScopeGatePhase.KaleidxScopeGatePhaseExDatas.Count - 1);
				kaleidxScopeGatePhaseExData = kaleidxScopeGatePhase.KaleidxScopeGatePhaseExDatas[stateMachine.gatePhaseId];
				if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss))
				{
					KaleidxScopeGateExLifePhaseData kaleidxScopeGateExLifePhase = Singleton<DataManager>.Instance.GetKaleidxScopeGateExLifePhase(gameKaleidxScope.gateId);
					if (kaleidxScopeGateExLifePhase == null)
					{
						continue;
					}
					KaleidxScopeGateExLifePhaseExData exLifePhase = ((stateMachine.gatePhaseId >= kaleidxScopeGateExLifePhase.KaleidxScopeGateExLifePhaseExDatas.Count) ? null : kaleidxScopeGateExLifePhase.KaleidxScopeGateExLifePhaseExDatas[stateMachine.gatePhaseId]);
					Singleton<KaleidxScopeManager>.Instance.SetExLifePhase(exLifePhase);
					if (kaleidxScopeGatePhaseExData.difficulty.id >= 4)
					{
						if (Singleton<KaleidxScopeManager>.Instance.IsWatchLastBossDiffUpMovie())
						{
							minDifficulty = MusicDifficultyID.Master;
							break;
						}
						maxDifficulty = MusicDifficultyID.ReMaster;
						minDifficulty = (MusicDifficultyID)kaleidxScopeGatePhaseExData.difficulty.id;
					}
					else
					{
						maxDifficulty = MusicDifficultyID.ReMaster;
						minDifficulty = (MusicDifficultyID)kaleidxScopeGatePhaseExData.difficulty.id;
					}
					break;
				}
				minDifficulty = (MusicDifficultyID)kaleidxScopeGatePhaseExData.difficulty.id;
				break;
			}
			for (int j = 0; j < 2; j++)
			{
				KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor = stateMachine.monitorList[j];
				if (!kaleidxScopeSelectDifficultyMonitor.entry)
				{
					kaleidxScopeSelectDifficultyMonitor.comfirmedDifficulty = true;
					continue;
				}
				if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss))
				{
					if (kaleidxScopeGatePhaseExData.difficulty.id >= 4)
					{
						if (Singleton<KaleidxScopeManager>.Instance.IsWatchLastBossDiffUpMovie())
						{
							kaleidxScopeSelectDifficultyMonitor.musicDifficultyID = MusicDifficultyID.Master;
						}
						else
						{
							kaleidxScopeSelectDifficultyMonitor.musicDifficultyID = MusicDifficultyID.ReMaster;
						}
					}
					else
					{
						kaleidxScopeSelectDifficultyMonitor.musicDifficultyID = MusicDifficultyID.ReMaster;
					}
				}
				else
				{
					kaleidxScopeSelectDifficultyMonitor.musicDifficultyID = MusicDifficultyID.Master;
				}
				kaleidxScopeSelectDifficultyMonitor.comfirmedDifficulty = false;
				DifficultyContoroller difficultyController = kaleidxScopeSelectDifficultyMonitor.GetDifficultyController();
				difficultyController.InitMaxMinDifficulty(maxDifficulty, minDifficulty);
				difficultyController.SetDifficulty(kaleidxScopeSelectDifficultyMonitor.musicDifficultyID);
				KaleidxScopeDifficultyGateController centerGateController = kaleidxScopeSelectDifficultyMonitor.GetCenterGateController();
				KaleidxScopeDifficultyGateController.SpriteType spriteType = ConvertGateIdToSpriteType(Singleton<KaleidxScopeManager>.Instance.gateId, j);
				centerGateController.ChangeSprite(spriteType);
				centerGateController.PlayAnimation(KaleidxScopeDifficultyGateController.AnimState.In);
				if (spriteType == KaleidxScopeDifficultyGateController.SpriteType.LoseEvent || spriteType >= KaleidxScopeDifficultyGateController.SpriteType.LastEvent)
				{
					KaleidxScopePrismListController prismListController = kaleidxScopeSelectDifficultyMonitor.GetPrismListController();
					foreach (KeyValuePair<int, KaleidxScopeGateData> kaleidxScopeGate in Singleton<DataManager>.Instance.GetKaleidxScopeGates())
					{
						int id = kaleidxScopeGate.Value.name.id;
						int positionId = kaleidxScopeGate.Value.positionId;
						int prismIndex = ConvertPositionIdToPrismIndex(positionId);
						KaleidxScopePrismController.PrismSpriteType prismSpriteType = ConvertGateIdToPrismSpriteType(id);
						KaleidxScopePrismController.AnimState animState = KaleidxScopePrismController.AnimState.OnLoop;
						prismListController.SetPrismSprite(prismIndex, prismSpriteType);
						prismListController.SetPrismAnimation(prismIndex, animState);
						prismListController.SetPrismControllerInitalizedState(prismIndex, initalized: true);
					}
					for (int k = 0; k < prismListController.GetPrismListLength(); k++)
					{
						if (!prismListController.GetPrismControllerInitalizedState(k))
						{
							prismListController.SetPrismAnimation(k, KaleidxScopePrismController.AnimState.None);
							prismListController.SetPrismControllerInitalizedState(k, initalized: true);
						}
					}
				}
				else if (spriteType == KaleidxScopeDifficultyGateController.SpriteType.LastEvent)
				{
					KaleidxScopePrismListController prismListController2 = kaleidxScopeSelectDifficultyMonitor.GetPrismListController();
					KaleidxScopePrismController.AnimState animState2 = KaleidxScopePrismController.AnimState.None;
					foreach (KeyValuePair<int, KaleidxScopeGateData> kaleidxScopeGate2 in Singleton<DataManager>.Instance.GetKaleidxScopeGates())
					{
						int id2 = kaleidxScopeGate2.Value.name.id;
						int positionId2 = kaleidxScopeGate2.Value.positionId;
						int prismIndex2 = ConvertPositionIdToPrismIndex(positionId2);
						ConvertGateIdToPrismSpriteType(id2);
						prismListController2.SetPrismAnimation(prismIndex2, animState2);
						prismListController2.SetPrismControllerInitalizedState(prismIndex2, initalized: true);
					}
				}
				KaleidxScopeMessageInfoController messageInfoController = kaleidxScopeSelectDifficultyMonitor.GetMessageInfoController();
				KaleidxScopeMessageInfoController.SpriteType spriteType2 = ConvertDifficultyIdToSpriteType(kaleidxScopeGatePhaseExData.difficulty.id);
				messageInfoController.PlayAnimation(KaleidxScopeMessageInfoController.AnimState.In);
				messageInfoController.SetLife(kaleidxScopeGatePhaseExData.life);
				messageInfoController.ChangeSprite(spriteType2);
				stateMachine.messageInfoSpriteType = spriteType2;
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(j);
				KaleidxScopeManager.KaleidxScopePhase userKaleidxScopePhase = Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData);
				if (userKaleidxScopePhase >= KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared && userKaleidxScopePhase < KaleidxScopeManager.KaleidxScopePhase.AllClear)
				{
					SoundManager.PlaySE(Cue.SE_KALEID_DOOR_3, j);
				}
				else
				{
					SoundManager.PlaySE(Cue.SE_KALEID_DOOR_1, j);
				}
			}
		}

		public override void OnUpdateInput()
		{
			if (timer < 2f || stateMachine.timeUp)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeSelectDifficultyMonitor.entry || kaleidxScopeSelectDifficultyMonitor.comfirmedDifficulty)
				{
					continue;
				}
				if (InputManager.GetInputDown(i, InputManager.ButtonSetting.Button01, InputManager.TouchPanelArea.A1))
				{
					if (kaleidxScopeSelectDifficultyMonitor.musicDifficultyID < maxDifficulty)
					{
						kaleidxScopeSelectDifficultyMonitor.musicDifficultyID++;
						kaleidxScopeSelectDifficultyMonitor.GetDifficultyController().AddDifficultyKaleidxScope();
						SoundManager.PlaySE(MusicSelectProcess.DifficultySe[(int)kaleidxScopeSelectDifficultyMonitor.musicDifficultyID], i);
					}
				}
				else if (InputManager.GetInputDown(i, InputManager.ButtonSetting.Button08, InputManager.TouchPanelArea.A8))
				{
					if (kaleidxScopeSelectDifficultyMonitor.musicDifficultyID > minDifficulty)
					{
						kaleidxScopeSelectDifficultyMonitor.musicDifficultyID--;
						kaleidxScopeSelectDifficultyMonitor.GetDifficultyController().SubDifficultyKaleidxScope();
						SoundManager.PlaySE(MusicSelectProcess.DifficultySe[(int)kaleidxScopeSelectDifficultyMonitor.musicDifficultyID], i);
					}
				}
				else if (InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
				{
					kaleidxScopeSelectDifficultyMonitor.comfirmedDifficulty = true;
					KaleidxScopeSelectDifficultyButtonController buttonController = kaleidxScopeSelectDifficultyMonitor.GetButtonController();
					buttonController.SetAnimationActive(0);
					buttonController.SetButtons(KaleidxScopeSelectDifficultyButtonController.ButtonControlType.SelectDifficultyOut);
					kaleidxScopeSelectDifficultyMonitor.GetDifficultyController().SetDifficultyExtra(kaleidxScopeSelectDifficultyMonitor.musicDifficultyID);
				}
			}
		}

		public override void OnUpdate()
		{
			float num = timer;
			if (timer < 2f)
			{
				timer += Time.deltaTime;
			}
			if (num < 2f && timer >= 2f)
			{
				stateMachine.setTimer = true;
				for (int i = 0; i < 2; i++)
				{
					KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor = stateMachine.monitorList[i];
					if (kaleidxScopeSelectDifficultyMonitor.entry)
					{
						DifficultyContoroller difficultyController = kaleidxScopeSelectDifficultyMonitor.GetDifficultyController();
						difficultyController.gameObject.SetActive(value: true);
						difficultyController.InitDifficulty(maxDifficulty);
						difficultyController.DifficultyBaseIn();
						kaleidxScopeSelectDifficultyMonitor.GetButtonController().SetButtons(KaleidxScopeSelectDifficultyButtonController.ButtonControlType.SelectDifficultyIn);
					}
				}
			}
			bool flag = stateMachine.monitorList[0].comfirmedDifficulty && stateMachine.monitorList[1].comfirmedDifficulty;
			if (!flag)
			{
				for (int j = 0; j < 2; j++)
				{
					KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor2 = stateMachine.monitorList[j];
					if (kaleidxScopeSelectDifficultyMonitor2.entry && kaleidxScopeSelectDifficultyMonitor2.comfirmedDifficulty)
					{
						stateMachine.ShowWaitWindowLower(j);
					}
				}
			}
			if (stateMachine.timeUp || flag)
			{
				stateMachine.ChangeState(new TimeUp(stateMachine, StateType.TimeUp));
			}
			for (int k = 0; k < 2; k++)
			{
				KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor3 = stateMachine.monitorList[k];
				if (kaleidxScopeSelectDifficultyMonitor3.entry)
				{
					kaleidxScopeSelectDifficultyMonitor3.ViewUpdate();
				}
			}
		}

		public override void OnExit()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeSelectDifficultyMonitor.entry)
				{
					kaleidxScopeSelectDifficultyMonitor.GetCenterGateController().PlayAnimation(KaleidxScopeDifficultyGateController.AnimState.Out);
					kaleidxScopeSelectDifficultyMonitor.GetMessageInfoController().PlayAnimation(KaleidxScopeMessageInfoController.AnimState.Out);
					kaleidxScopeSelectDifficultyMonitor.GetDifficultyController().DifficultyBaseOut();
					stateMachine.HideWaitWindowLower(i);
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
					KaleidxScopeManager.KaleidxScopePhase userKaleidxScopePhase = Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData);
					if (userKaleidxScopePhase >= KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared && userKaleidxScopePhase < KaleidxScopeManager.KaleidxScopePhase.AllClear)
					{
						SoundManager.PlaySE(Cue.SE_KALEID_DOOR_4, i);
					}
					else
					{
						SoundManager.PlaySE(Cue.SE_KALEID_DOOR_2, i);
					}
					if (!kaleidxScopeSelectDifficultyMonitor.comfirmedDifficulty)
					{
						KaleidxScopeSelectDifficultyButtonController buttonController = kaleidxScopeSelectDifficultyMonitor.GetButtonController();
						buttonController.SetButtons(KaleidxScopeSelectDifficultyButtonController.ButtonControlType.SelectDifficultyOut);
						buttonController.SetAnimationActive(0);
						kaleidxScopeSelectDifficultyMonitor.comfirmedDifficulty = true;
					}
				}
			}
		}

		private KaleidxScopePrismController.PrismSpriteType ConvertGateIdToPrismSpriteType(int gateId)
		{
			KaleidxScopePrismController.PrismSpriteType result = KaleidxScopePrismController.PrismSpriteType.Kaleidx_01;
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate != null)
			{
				result = (KaleidxScopePrismController.PrismSpriteType)kaleidxScopeGate.designDataId;
			}
			return result;
		}

		private int ConvertPositionIdToPrismIndex(int positionId)
		{
			return positionId - 1;
		}

		private KaleidxScopePrismController.AnimState GetPrismAnimState(int gateId, UserData userData)
		{
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate == null)
			{
				return KaleidxScopePrismController.AnimState.None;
			}
			if (!Singleton<EventManager>.Instance.IsOpenEvent(kaleidxScopeGate.eventName.id))
			{
				return KaleidxScopePrismController.AnimState.None;
			}
			foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
			{
				if (userKaleidxScope.gateId == gateId && userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && userKaleidxScope.isClear)
				{
					return KaleidxScopePrismController.AnimState.OnLoop;
				}
			}
			return KaleidxScopePrismController.AnimState.None;
		}

		private KaleidxScopeDifficultyGateController.SpriteType ConvertGateIdToSpriteType(int gateId, int monitorIndex)
		{
			KaleidxScopeDifficultyGateController.SpriteType result = KaleidxScopeDifficultyGateController.SpriteType.Youth;
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate != null)
			{
				result = (KaleidxScopeDifficultyGateController.SpriteType)kaleidxScopeGate.designDataId;
				if (kaleidxScopeGate.gateType == GateTypeID.LastBoss && Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).IsClearSelectKaleidxScopeGate(gateId))
				{
					result = KaleidxScopeDifficultyGateController.SpriteType.Cleared;
				}
			}
			return result;
		}

		private KaleidxScopeMessageInfoController.SpriteType ConvertDifficultyIdToSpriteType(int difficultyId)
		{
			if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss))
			{
				if (difficultyId >= 4)
				{
					if (Singleton<KaleidxScopeManager>.Instance.IsWatchLastBossDiffUpMovie())
					{
						return KaleidxScopeMessageInfoController.SpriteType.Master;
					}
					return (KaleidxScopeMessageInfoController.SpriteType)difficultyId;
				}
				return (KaleidxScopeMessageInfoController.SpriteType)difficultyId;
			}
			return (KaleidxScopeMessageInfoController.SpriteType)difficultyId;
		}
	}

	public class TimeUp : StateBase<KaleidxScopeSelectDifficultyState, StateType>
	{
		private bool waitFrame;

		public TimeUp(KaleidxScopeSelectDifficultyState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			stateMachine.timeUp = true;
			for (int i = 0; i < 2; i++)
			{
				GameManager.SelectDifficultyID[i] = (int)stateMachine.monitorList[i].musicDifficultyID;
			}
			KaleidxScopeManager instance = Singleton<KaleidxScopeManager>.Instance;
			instance.gatePhaseId = stateMachine.gatePhaseId;
			instance.messageInfoSpriteType = stateMachine.messageInfoSpriteType;
			instance.ConvertGateIdToCourseId();
			instance.SetScoreList();
			instance.SetLife();
			waitFrame = false;
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			if (!waitFrame)
			{
				waitFrame = true;
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeSelectDifficultyMonitor.entry && (!kaleidxScopeSelectDifficultyMonitor.GetCenterGateController().PlayEnded() || !kaleidxScopeSelectDifficultyMonitor.GetMessageInfoController().PlayEnded()))
				{
					return;
				}
			}
			stateMachine.ChangeState(new Release(stateMachine, StateType.Release));
		}

		public override void OnExit()
		{
			stateMachine.moveToStandBy = true;
		}
	}

	public class FirstTimeInformation : StateBase<KaleidxScopeSelectDifficultyState, StateType>
	{
		private const float CanSkipTime = 1f;

		private const float AutoDisappearedTime = 10f;

		private const float ShowButtonTime = 0.5f;

		private float timer;

		public FirstTimeInformation(KaleidxScopeSelectDifficultyState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			timer = 0f;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeSelectDifficultyMonitor.entry)
				{
					kaleidxScopeSelectDifficultyMonitor.skipedInformation = true;
				}
				else if (!Singleton<UserDataManager>.Instance.GetUserData(i).Detail.ContentBit.IsFlagOn(ContentBitID.FirstKaleidxScopeSelect))
				{
					kaleidxScopeSelectDifficultyMonitor.GetFirstInfoController().PlayAnimation(KaleidxScopeFirstInfoController.AnimState.In);
					kaleidxScopeSelectDifficultyMonitor.skipedInformation = false;
				}
				else
				{
					stateMachine.ShowWaitWindowLower(i);
					kaleidxScopeSelectDifficultyMonitor.skipedInformation = true;
				}
			}
		}

		public override void OnUpdateInput()
		{
			if (timer < 1f)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeSelectDifficultyMonitor.entry && !Singleton<UserDataManager>.Instance.GetUserData(i).Detail.ContentBit.IsFlagOn(ContentBitID.FirstKaleidxScopeSelect) && !kaleidxScopeSelectDifficultyMonitor.skipedInformation && InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
				{
					kaleidxScopeSelectDifficultyMonitor.GetFirstInfoController().PlayAnimation(KaleidxScopeFirstInfoController.AnimState.Out);
					KaleidxScopeSelectDifficultyButtonController buttonController = kaleidxScopeSelectDifficultyMonitor.GetButtonController();
					buttonController.SetButtons(KaleidxScopeSelectDifficultyButtonController.ButtonControlType.FirstInfoOut);
					buttonController.SetAnimationActive(0);
					kaleidxScopeSelectDifficultyMonitor.skipedInformation = true;
				}
			}
		}

		public override void OnUpdate()
		{
			float num = timer;
			if (timer < 10f)
			{
				timer += Time.deltaTime;
			}
			if (num < 0.5f && timer >= 0.5f)
			{
				for (int i = 0; i < 2; i++)
				{
					KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor = stateMachine.monitorList[i];
					if (kaleidxScopeSelectDifficultyMonitor.entry && !kaleidxScopeSelectDifficultyMonitor.skipedInformation)
					{
						kaleidxScopeSelectDifficultyMonitor.GetButtonController().SetButtons(KaleidxScopeSelectDifficultyButtonController.ButtonControlType.FirstInfoIn);
					}
				}
			}
			if (timer >= 10f)
			{
				for (int j = 0; j < 2; j++)
				{
					KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor2 = stateMachine.monitorList[j];
					if (kaleidxScopeSelectDifficultyMonitor2.entry && !kaleidxScopeSelectDifficultyMonitor2.skipedInformation)
					{
						kaleidxScopeSelectDifficultyMonitor2.GetFirstInfoController().PlayAnimation(KaleidxScopeFirstInfoController.AnimState.Out);
						KaleidxScopeSelectDifficultyButtonController buttonController = kaleidxScopeSelectDifficultyMonitor2.GetButtonController();
						buttonController.SetButtons(KaleidxScopeSelectDifficultyButtonController.ButtonControlType.FirstInfoOut);
						buttonController.SetAnimationActive(0);
						kaleidxScopeSelectDifficultyMonitor2.skipedInformation = true;
					}
				}
			}
			bool flag = stateMachine.monitorList[0].skipedInformation && stateMachine.monitorList[1].skipedInformation;
			if (!flag)
			{
				for (int k = 0; k < 2; k++)
				{
					KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor3 = stateMachine.monitorList[k];
					if (kaleidxScopeSelectDifficultyMonitor3.entry && kaleidxScopeSelectDifficultyMonitor3.skipedInformation)
					{
						stateMachine.ShowWaitWindowLower(k);
					}
				}
			}
			if (flag && BothSkipedInformationComplete())
			{
				stateMachine.ChangeState(new Update(stateMachine, StateType.Update));
			}
		}

		public override void OnExit()
		{
			for (int i = 0; i < 2; i++)
			{
				if (stateMachine.monitorList[i].entry)
				{
					Singleton<UserDataManager>.Instance.GetUserData(i).Detail.ContentBit.SetFlag(ContentBitID.FirstKaleidxScopeSelect, flag: true);
					stateMachine.HideWaitWindowLower(i);
				}
			}
		}

		private bool BothSkipedInformationComplete()
		{
			bool result = true;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeSelectDifficultyMonitor kaleidxScopeSelectDifficultyMonitor = stateMachine.monitorList[i];
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (kaleidxScopeSelectDifficultyMonitor.entry && !userData.Detail.ContentBit.IsFlagOn(ContentBitID.FirstKaleidxScopeSelect) && !kaleidxScopeSelectDifficultyMonitor.GetFirstInfoController().PlayEnded())
				{
					result = false;
					break;
				}
			}
			return result;
		}
	}

	public class Release : StateBase<KaleidxScopeSelectDifficultyState, StateType>
	{
		public Release(KaleidxScopeSelectDifficultyState _stateMachine, StateType _enumState)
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

	private static readonly Cue[] DifficultySe = new Cue[5]
	{
		Cue.SE_LEVEL_BASIC,
		Cue.SE_LEVEL_ADVANCED,
		Cue.SE_LEVEL_EXPERT,
		Cue.SE_LEVEL_MASTER,
		Cue.SE_LEVEL_REMASTER
	};

	private List<KaleidxScopeSelectDifficultyMonitor> monitorList = new List<KaleidxScopeSelectDifficultyMonitor>();

	private ProcessDataContainer container;

	private const MusicDifficultyID defaultMusicDifficultyID = MusicDifficultyID.Master;

	private int gatePhaseId;

	private KaleidxScopeMessageInfoController.SpriteType messageInfoSpriteType;

	public bool setTimer { get; private set; }

	public bool timeUp { get; set; }

	public bool moveToStandBy { get; private set; }

	public void Initalize(List<KaleidxScopeSelectDifficultyMonitor> _monitorList, ProcessDataContainer _container)
	{
		monitorList = _monitorList;
		container = _container;
		setTimer = false;
		timeUp = false;
		moveToStandBy = false;
		gatePhaseId = 0;
		messageInfoSpriteType = KaleidxScopeMessageInfoController.SpriteType.Basic;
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
			processManager.CloseWindow(monitorIndex, WindowPositionID.Lower);
		}
	}
}
