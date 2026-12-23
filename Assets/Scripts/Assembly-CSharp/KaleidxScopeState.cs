using System.Collections.Generic;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Process;
using UnityEngine;
using Util;

public class KaleidxScopeState : StateMachineBase<KaleidxScopeState, KaleidxScopeState.StateType>
{
	public enum StateType
	{
		FadeIn,
		CourseSelectIn,
		Update,
		OpenLastBoss,
		ConfirmWindow,
		TimeUp,
		ReleaseWait
	}

	public class FadeIn : StateBase<KaleidxScopeState, StateType>
	{
		public FadeIn(KaleidxScopeState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			Singleton<KaleidxScopeManager>.Instance.Initalize();
			Safe.ReadonlySortedDictionary<int, KaleidxScopeGateData> kaleidxScopeGates = Singleton<DataManager>.Instance.GetKaleidxScopeGates();
			ProcessDataContainer container = stateMachine.container;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[i];
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (!kaleidxScopeMonitor.entry)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, i, true));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50006, i, false));
					continue;
				}
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, i, false));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50006, i, true));
				kaleidxScopeMonitor.kaleidxScopePhase = Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData);
				List<GateTypeID> list = new List<GateTypeID>();
				switch (kaleidxScopeMonitor.kaleidxScopePhase)
				{
				case KaleidxScopeManager.KaleidxScopePhase.Normal:
				case KaleidxScopeManager.KaleidxScopePhase.FoundCenterTower:
					list.Add(GateTypeID.Boss);
					list.Add(GateTypeID.LastBoss);
					break;
				case KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared:
					list.Add(GateTypeID.CenterTower);
					list.Add(GateTypeID.LastBoss);
					Singleton<KaleidxScopeManager>.Instance.watchedBackGroundSwitchingScene[i] = true;
					break;
				case KaleidxScopeManager.KaleidxScopePhase.AfterLoseEvent:
					list.Add(GateTypeID.CenterTower);
					list.Add(GateTypeID.LastBoss);
					break;
				case KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate:
					list.Add(GateTypeID.LastBoss);
					break;
				case KaleidxScopeManager.KaleidxScopePhase.ClearHopeGate:
					list.Add(GateTypeID.Boss);
					break;
				case KaleidxScopeManager.KaleidxScopePhase.LastBoss:
					list.Add(GateTypeID.Boss);
					break;
				case KaleidxScopeManager.KaleidxScopePhase.AllClear:
					list.Add(GateTypeID.Boss);
					Singleton<KaleidxScopeManager>.Instance.watchedBackGroundSwitchingScene[i] = true;
					break;
				}
				KaleidxScopeCenterTitleController centerTitleController = kaleidxScopeMonitor.GetCenterTitleController();
				SetCenterTitleUI(centerTitleController, kaleidxScopeMonitor.kaleidxScopePhase);
				bool flag = false;
				bool flag2 = true;
				switch (kaleidxScopeMonitor.kaleidxScopePhase)
				{
				case KaleidxScopeManager.KaleidxScopePhase.AfterLoseEvent:
					flag2 = false;
					break;
				case KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate:
				case KaleidxScopeManager.KaleidxScopePhase.ClearHopeGate:
					flag = true;
					flag2 = false;
					break;
				case KaleidxScopeManager.KaleidxScopePhase.LastBoss:
					flag = true;
					break;
				case KaleidxScopeManager.KaleidxScopePhase.AllClear:
					flag = true;
					break;
				}
				KaleidxScopeGateListController kaleidxScopeGateListController = kaleidxScopeMonitor.GetGateListController();
				KaleidxScopeGateListController gateExListController = kaleidxScopeMonitor.GetGateExListController();
				kaleidxScopeGateListController.gameObject.SetActive(!flag);
				gateExListController.gameObject.SetActive(flag);
				if (flag)
				{
					kaleidxScopeGateListController = gateExListController;
				}
				foreach (KeyValuePair<int, KaleidxScopeGateData> item in kaleidxScopeGates)
				{
					if (list.Contains(item.Value.gateType))
					{
						continue;
					}
					int id = item.Value.name.id;
					int gatePositionID = Singleton<KaleidxScopeManager>.Instance.GetGatePositionID(item.Value, i);
					int gateIndex = stateMachine.ConvertPositionIdToGateIndex(gatePositionID);
					KaleidxScopeGateController.GateSpriteType gateSpriteType = ConvertGateIdToSpriteType(id);
					KaleidxScopeGateController.AnimState animState = kaleidxScopeGateListController.GetgateAnimStateFromUserData(id, userData, touchUI: true);
					KaleidxScopeGateController.GateState gateState = ConvertGateAnimStateToGateState(animState);
					KaleidxScopeGateController.BaseType gateBaseTypeFromUserData = kaleidxScopeGateListController.GetGateBaseTypeFromUserData(id, userData);
					KaleidxScopeGateController.EffectType effectTypeFromUserData = kaleidxScopeGateListController.GetEffectTypeFromUserData(id, userData);
					kaleidxScopeGateListController.SetGateSprite(gateIndex, gateSpriteType);
					kaleidxScopeGateListController.SetGateAnimation(gateIndex, animState);
					kaleidxScopeGateListController.SetGateBaseType(gateIndex, gateBaseTypeFromUserData);
					kaleidxScopeGateListController.SetGateEffectType(gateIndex, effectTypeFromUserData);
					kaleidxScopeGateListController.SetGateState(gateIndex, gateState);
					kaleidxScopeGateListController.SetGateControllerInitalizedState(gateIndex, initalized: true);
					switch (kaleidxScopeMonitor.kaleidxScopePhase)
					{
					case KaleidxScopeManager.KaleidxScopePhase.Normal:
						if (item.Value.gateType == GateTypeID.CenterTower)
						{
							kaleidxScopeGateListController.SetGateVisable(gateIndex, visable: false);
						}
						break;
					case KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared:
						if (item.Value.gateType == GateTypeID.CenterTower || item.Value.gateType == GateTypeID.Boss || item.Value.gateType == GateTypeID.LastBoss)
						{
							kaleidxScopeGateListController.SetGateVisable(gateIndex, visable: false);
						}
						break;
					case KaleidxScopeManager.KaleidxScopePhase.AfterLoseEvent:
						if (item.Value.gateType == GateTypeID.CenterTower || item.Value.gateType == GateTypeID.Boss || item.Value.gateType == GateTypeID.LastBoss)
						{
							kaleidxScopeGateListController.SetGateVisable(gateIndex, visable: false);
						}
						break;
					case KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate:
						if (item.Value.gateType == GateTypeID.Boss || item.Value.gateType == GateTypeID.LastBoss)
						{
							kaleidxScopeGateListController.SetGateVisable(gateIndex, visable: false);
						}
						break;
					case KaleidxScopeManager.KaleidxScopePhase.ClearHopeGate:
						if (item.Value.gateType == GateTypeID.Boss || item.Value.gateType == GateTypeID.LastBoss)
						{
							kaleidxScopeGateListController.SetGateVisable(gateIndex, visable: false);
						}
						break;
					case KaleidxScopeManager.KaleidxScopePhase.LastBoss:
						if (item.Value.gateType == GateTypeID.Boss || item.Value.gateType == GateTypeID.LastBoss)
						{
							kaleidxScopeGateListController.SetGateVisable(gateIndex, visable: false);
						}
						break;
					case KaleidxScopeManager.KaleidxScopePhase.AllClear:
						if (item.Value.gateType == GateTypeID.Boss || item.Value.gateType == GateTypeID.LastBoss)
						{
							kaleidxScopeGateListController.SetGateVisable(gateIndex, visable: false);
						}
						break;
					}
				}
				for (int j = 0; j < kaleidxScopeGateListController.GetGateListLength(); j++)
				{
					if (!kaleidxScopeGateListController.GetGateControllerInitalizedState(j))
					{
						kaleidxScopeGateListController.SetGateAnimation(j, KaleidxScopeGateController.AnimState.None);
						kaleidxScopeGateListController.SetGateBaseType(j, KaleidxScopeGateController.BaseType.Dummy);
						kaleidxScopeGateListController.SetGateControllerInitalizedState(j, initalized: true);
						if (j == 6 || j == 8)
						{
							kaleidxScopeGateListController.SetGateAnimation(j, KaleidxScopeGateController.AnimState.None);
							kaleidxScopeGateListController.SetGateBaseType(j, KaleidxScopeGateController.BaseType.None);
							kaleidxScopeGateListController.SetGateControllerInitalizedState(j, initalized: true);
						}
					}
				}
				KaleidxScopePrismListController prismListController = kaleidxScopeMonitor.GetPrismListController();
				if (flag2)
				{
					foreach (KeyValuePair<int, KaleidxScopeGateData> item2 in kaleidxScopeGates)
					{
						int id2 = item2.Value.name.id;
						int positionId = item2.Value.positionId;
						int prismIndex = ConvertPositionIdToPrismIndex(positionId);
						KaleidxScopePrismController.PrismSpriteType prismSpriteType = ConvertGateIdToPrismSpriteType(id2);
						KaleidxScopePrismController.AnimState prismAnimState = GetPrismAnimState(id2, userData);
						prismListController.SetPrismSprite(prismIndex, prismSpriteType);
						prismListController.SetPrismAnimation(prismIndex, prismAnimState);
						prismListController.SetPrismControllerInitalizedState(prismIndex, initalized: true);
					}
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
			if (!(bool)container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50010)))
			{
				HashSet<CommonProcess.MovieType> necessaryKaleidxScopeMovieSet = Singleton<KaleidxScopeManager>.Instance.GetNecessaryKaleidxScopeMovieSet(isTotalResult: false);
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50011, necessaryKaleidxScopeMovieSet));
			}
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
				switch (stateMachine.monitorList[i].kaleidxScopePhase)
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
			stateMachine.ChangeState(new CourseSelectIn(stateMachine, StateType.CourseSelectIn));
		}

		public override void OnExit()
		{
			stateMachine.setTimer = true;
		}

		private KaleidxScopeGateController.GateSpriteType ConvertGateIdToSpriteType(int gateId)
		{
			KaleidxScopeGateController.GateSpriteType result = KaleidxScopeGateController.GateSpriteType.Kaleidx_01;
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate != null)
			{
				result = (KaleidxScopeGateController.GateSpriteType)kaleidxScopeGate.designDataId;
			}
			return result;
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
			foreach (UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
			{
				if (userKaleidxScope.gateId == gateId && userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && userKaleidxScope.isClear)
				{
					return KaleidxScopePrismController.AnimState.OnLoop;
				}
			}
			return KaleidxScopePrismController.AnimState.None;
		}

		private KaleidxScopeGateController.GateState ConvertGateAnimStateToGateState(KaleidxScopeGateController.AnimState animState)
		{
			KaleidxScopeGateController.GateState result = KaleidxScopeGateController.GateState.None;
			switch (animState)
			{
			case KaleidxScopeGateController.AnimState.None:
				result = KaleidxScopeGateController.GateState.None;
				break;
			case KaleidxScopeGateController.AnimState.Close:
				result = KaleidxScopeGateController.GateState.Close;
				break;
			case KaleidxScopeGateController.AnimState.Open:
				result = KaleidxScopeGateController.GateState.Open;
				break;
			case KaleidxScopeGateController.AnimState.Clear:
				result = KaleidxScopeGateController.GateState.Clear;
				break;
			}
			return result;
		}

		private void SetCenterTitleUI(KaleidxScopeCenterTitleController centerTitleController, KaleidxScopeManager.KaleidxScopePhase kaleidxScopePhase)
		{
			switch (kaleidxScopePhase)
			{
			case KaleidxScopeManager.KaleidxScopePhase.Normal:
				centerTitleController.PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_01);
				break;
			case KaleidxScopeManager.KaleidxScopePhase.FoundCenterTower:
				centerTitleController.PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_02);
				break;
			case KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared:
				centerTitleController.PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_03);
				break;
			case KaleidxScopeManager.KaleidxScopePhase.AfterLoseEvent:
			case KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate:
			case KaleidxScopeManager.KaleidxScopePhase.ClearHopeGate:
				centerTitleController.PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_04);
				break;
			case KaleidxScopeManager.KaleidxScopePhase.LastBoss:
				centerTitleController.PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_05);
				break;
			case KaleidxScopeManager.KaleidxScopePhase.AllClear:
				centerTitleController.PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_06);
				break;
			default:
				centerTitleController.PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_01);
				break;
			}
		}
	}

	public class CourseSelectIn : StateBase<KaleidxScopeState, StateType>
	{
		private float waitTime = 2.5f;

		public CourseSelectIn(KaleidxScopeState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeMonitor.entry)
				{
					kaleidxScopeMonitor.GetCourseSelectAnimController().PlayAnimation(KaleidxScopeCourseSelectAnimController.AnimState.In);
				}
			}
			Singleton<KaleidxScopeManager>.Instance.PlayBGMUserKaleidxScopePhase(stateMachine.monitorList[0].entry, stateMachine.monitorList[1].entry, stateMachine.monitorList[0].kaleidxScopePhase, stateMachine.monitorList[1].kaleidxScopePhase, result: false);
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
				stateMachine.ChangeState(new Update(stateMachine, StateType.Update));
			}
		}

		public override void OnExit()
		{
		}
	}

	public class Update : StateBase<KaleidxScopeState, StateType>
	{
		private enum ResultStatus
		{
			Failed,
			IdenticalFailed,
			PromotionFailed,
			UsedReleaseFailed,
			UnownedFailed,
			ExpiredFailed,
			Success
		}

		private class ReadResult
		{
			public ResultStatus Status { get; }

			public int ID { get; }

			public ReadResult(int id, ResultStatus status)
			{
				ID = id;
				Status = status;
			}
		}

		private List<List<InputManager.TouchPanelArea>> touchPanelAreas = new List<List<InputManager.TouchPanelArea>>
		{
			new List<InputManager.TouchPanelArea>
			{
				InputManager.TouchPanelArea.A1,
				InputManager.TouchPanelArea.D2,
				InputManager.TouchPanelArea.E2
			},
			new List<InputManager.TouchPanelArea>
			{
				InputManager.TouchPanelArea.A2,
				InputManager.TouchPanelArea.A3,
				InputManager.TouchPanelArea.D3,
				InputManager.TouchPanelArea.E3
			},
			new List<InputManager.TouchPanelArea>
			{
				InputManager.TouchPanelArea.A4,
				InputManager.TouchPanelArea.D4,
				InputManager.TouchPanelArea.E4
			},
			new List<InputManager.TouchPanelArea>
			{
				InputManager.TouchPanelArea.A5,
				InputManager.TouchPanelArea.D6,
				InputManager.TouchPanelArea.E6
			},
			new List<InputManager.TouchPanelArea>
			{
				InputManager.TouchPanelArea.A6,
				InputManager.TouchPanelArea.A7,
				InputManager.TouchPanelArea.D7,
				InputManager.TouchPanelArea.E7
			},
			new List<InputManager.TouchPanelArea>
			{
				InputManager.TouchPanelArea.A8,
				InputManager.TouchPanelArea.D8,
				InputManager.TouchPanelArea.E8
			},
			new List<InputManager.TouchPanelArea>
			{
				InputManager.TouchPanelArea.C1,
				InputManager.TouchPanelArea.C2
			}
		};

		private List<List<InputManager.TouchPanelArea>> touchPanelExAreas = new List<List<InputManager.TouchPanelArea>>
		{
			new List<InputManager.TouchPanelArea> { InputManager.TouchPanelArea.A1 },
			new List<InputManager.TouchPanelArea> { InputManager.TouchPanelArea.A2 },
			new List<InputManager.TouchPanelArea> { InputManager.TouchPanelArea.A3 },
			new List<InputManager.TouchPanelArea> { InputManager.TouchPanelArea.A4 },
			new List<InputManager.TouchPanelArea> { InputManager.TouchPanelArea.A5 },
			new List<InputManager.TouchPanelArea> { InputManager.TouchPanelArea.A6 },
			new List<InputManager.TouchPanelArea> { InputManager.TouchPanelArea.A7 },
			new List<InputManager.TouchPanelArea> { InputManager.TouchPanelArea.A8 },
			new List<InputManager.TouchPanelArea>
			{
				InputManager.TouchPanelArea.C1,
				InputManager.TouchPanelArea.C2
			}
		};

		private List<Cue> touchGateSeList = new List<Cue>
		{
			Cue.SE_KALEID_SELECT_GATE_1,
			Cue.SE_KALEID_SELECT_GATE_2,
			Cue.SE_KALEID_SELECT_GATE_3,
			Cue.SE_KALEID_SELECT_GATE_4,
			Cue.SE_KALEID_SELECT_GATE_5,
			Cue.SE_KALEID_SELECT_GATE_6,
			Cue.SE_KALEID_SELECT_GATE_7
		};

		private List<Cue> touchALLGateSeList = new List<Cue>
		{
			Cue.SE_KALEID_SELECT_GATE_1,
			Cue.SE_KALEID_SELECT_GATE_2,
			Cue.SE_KALEID_SELECT_GATE_3,
			Cue.SE_KALEID_SELECT_GATE_4,
			Cue.SE_KALEID_SELECT_GATE_5,
			Cue.SE_KALEID_SELECT_GATE_6,
			Cue.SE_KALEID_SELECT_GATE_7,
			Cue.SE_KALEID_SELECT_GATE_8,
			Cue.SE_KALEID_SELECT_GATE_ALL
		};

		private List<int> gatePositionIdSaveList = new List<int>();

		private List<bool> touchedList = new List<bool>();

		private int finalGateId;

		private MonitorType selectorIndex;

		private bool playedTouchAnim;

		private float nextStateWaitTime = 0.5f;

		private float touchLockedGateCoolDownTimer;

		private const float TouchLockedGateCoolDownTime = 0.5f;

		public Update(KaleidxScopeState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < 2; i++)
			{
				gatePositionIdSaveList.Add(-1);
				touchedList.Add(item: false);
				KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[i];
				kaleidxScopeMonitor.selectGatePositionId = -1;
				kaleidxScopeMonitor.decideGate = false;
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				stateMachine.SetWaitWindow(i, userData);
				List<UserKaleidxScope> validKaleidxScopeList = Singleton<KaleidxScopeManager>.Instance.GetValidKaleidxScopeList(userData, kaleidxScopeMonitor.kaleidxScopePhase);
				for (int num = validKaleidxScopeList.Count - 1; num >= 0; num--)
				{
					UserKaleidxScope userKaleidxScope = validKaleidxScopeList[num];
					if (userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound)
					{
						Singleton<KaleidxScopeManager>.Instance.SetChallengableGateList(userKaleidxScope.gateId, i);
						break;
					}
				}
			}
			finalGateId = -1;
			selectorIndex = MonitorType.End;
		}

		public override void OnUpdateInput()
		{
			if (stateMachine.timeUp || (playedTouchAnim && nextStateWaitTime > 0f))
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				if (stateMachine.monitorList[i].entry)
				{
					gatePositionIdSaveList[i] = UpdateTouchPanelInput(i);
				}
			}
		}

		public override void OnUpdate()
		{
			for (int i = 0; i < 2; i++)
			{
				ProcessGateSelectPerMonitor(i);
			}
			ProcessGateSelectResultAllMonitor();
			if (touchLockedGateCoolDownTimer > 0f)
			{
				touchLockedGateCoolDownTimer -= Time.deltaTime;
			}
			for (int j = 0; j < 2; j++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(j);
				UserKaleidxScope userKaleidxScopeData = userData.GetUserKaleidxScopeData(10);
				if (userData.IsClearSelectKaleidxScopeGate(9) && userKaleidxScopeData == null)
				{
					stateMachine.ChangeState(new OpenLastBoss(stateMachine, StateType.OpenLastBoss, j));
				}
			}
			for (int k = 0; k < 2; k++)
			{
				if (!(touchLockedGateCoolDownTimer > 0f) && touchedList[k])
				{
					touchedList[k] = false;
					KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[k];
					KaleidxScopeGateListController kaleidxScopeGateListController = kaleidxScopeMonitor.GetGateListController();
					if (kaleidxScopeMonitor.kaleidxScopePhase >= KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate)
					{
						kaleidxScopeGateListController = kaleidxScopeMonitor.GetGateExListController();
					}
					int gateIndex = stateMachine.ConvertPositionIdToGateIndex(gatePositionIdSaveList[k]);
					if (kaleidxScopeGateListController.GetGateState(gateIndex) == KaleidxScopeGateController.GateState.Close)
					{
						kaleidxScopeGateListController.SetGateAnimation(gateIndex, KaleidxScopeGateController.AnimState.TouchClose);
						SoundManager.PlaySE(Cue.SE_KALEID_DOOR_LOCK, k);
						touchLockedGateCoolDownTimer = 0.5f;
					}
				}
			}
			if (stateMachine.timeUp)
			{
				SetFinalGateIdTimeUp();
				TimeUpParam param = default(TimeUpParam);
				param.gateId = finalGateId;
				stateMachine.ChangeState(new TimeUp(stateMachine, StateType.TimeUp, param));
			}
			else
			{
				if (finalGateId == -1)
				{
					return;
				}
				ConfirmWindowParam param2 = default(ConfirmWindowParam);
				param2.gateId = finalGateId;
				param2.selectorIndex = selectorIndex;
				if (!playedTouchAnim)
				{
					PlayTouchGateAnim(finalGateId);
					playedTouchAnim = true;
					PlayTouchGateSE(finalGateId);
				}
				if (playedTouchAnim)
				{
					if (nextStateWaitTime > 0f)
					{
						nextStateWaitTime -= Time.deltaTime;
					}
					else
					{
						stateMachine.ChangeState(new ConfirmWindow(stateMachine, StateType.ConfirmWindow, param2));
					}
				}
			}
		}

		public override void OnExit()
		{
			for (int i = 0; i < 2; i++)
			{
				stateMachine.HideWaitWindowLower(i);
			}
			Singleton<DxPassReadManager>.Instance.OnRelease();
		}

		private int UpdateTouchPanelInput(int monitorIndex)
		{
			int result = -1;
			KaleidxScopeManager.KaleidxScopePhase kaleidxScopePhase = stateMachine.monitorList[monitorIndex].kaleidxScopePhase;
			List<List<InputManager.TouchPanelArea>> list = null;
			list = ((kaleidxScopePhase < KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate) ? touchPanelAreas : touchPanelExAreas);
			for (int i = 0; i < list.Count; i++)
			{
				foreach (InputManager.TouchPanelArea item in list[i])
				{
					if (InputManager.GetTouchPanelAreaDown(monitorIndex, item))
					{
						result = i + 1;
						touchedList[monitorIndex] = true;
						break;
					}
				}
			}
			return result;
		}

		private void PlayTouchGateAnim(int gateId)
		{
			if (selectorIndex == MonitorType.End)
			{
				return;
			}
			KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[(int)selectorIndex];
			if (!kaleidxScopeMonitor.entry)
			{
				return;
			}
			KaleidxScopeGateController.AnimState animState = KaleidxScopeGateController.AnimState.None;
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData((long)selectorIndex);
			foreach (UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
			{
				if (userKaleidxScope.gateId == gateId)
				{
					if (userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && !userKaleidxScope.isClear)
					{
						animState = KaleidxScopeGateController.AnimState.EnableOpen;
					}
					else if (userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && userKaleidxScope.isClear)
					{
						animState = KaleidxScopeGateController.AnimState.EnableClear;
					}
				}
			}
			int positionId = stateMachine.ConvertGateIdToGatePositionId(gateId, (int)selectorIndex);
			int gateIndex = stateMachine.ConvertPositionIdToGateIndex(positionId);
			KaleidxScopeGateListController kaleidxScopeGateListController = kaleidxScopeMonitor.GetGateListController();
			if (kaleidxScopeMonitor.kaleidxScopePhase >= KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate)
			{
				kaleidxScopeGateListController = kaleidxScopeMonitor.GetGateExListController();
			}
			kaleidxScopeGateListController.SetGateAnimation(gateIndex, animState);
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate == null)
			{
				return;
			}
			GateTypeID gateType = kaleidxScopeGate.gateType;
			KaleidxScopeManager.KaleidxScopePhase userKaleidxScopePhase = Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData);
			switch (gateType)
			{
			case GateTypeID.CenterTower:
				if (userKaleidxScopePhase == KaleidxScopeManager.KaleidxScopePhase.FoundCenterTower && (animState == KaleidxScopeGateController.AnimState.EnableOpen || animState == KaleidxScopeGateController.AnimState.EnableClear))
				{
					kaleidxScopeMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Enable_01);
				}
				break;
			case GateTypeID.Boss:
				if (userKaleidxScopePhase == KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared && animState == KaleidxScopeGateController.AnimState.EnableOpen)
				{
					kaleidxScopeMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Enable_02);
				}
				if (userKaleidxScopePhase >= KaleidxScopeManager.KaleidxScopePhase.AfterLoseEvent)
				{
					kaleidxScopeMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_01);
				}
				break;
			case GateTypeID.LastBoss:
				if (userKaleidxScopePhase == KaleidxScopeManager.KaleidxScopePhase.LastBoss && animState == KaleidxScopeGateController.AnimState.EnableOpen)
				{
					kaleidxScopeMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Enable_03);
				}
				else if (userKaleidxScopePhase == KaleidxScopeManager.KaleidxScopePhase.AllClear && animState == KaleidxScopeGateController.AnimState.EnableOpen)
				{
					kaleidxScopeMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Enable_04);
				}
				break;
			case GateTypeID.Hope:
				break;
			}
		}

		private void PlayTouchGateSE(int gateId)
		{
			if (selectorIndex == MonitorType.End)
			{
				return;
			}
			KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[(int)selectorIndex];
			if (kaleidxScopeMonitor.entry)
			{
				int positionId = stateMachine.ConvertGateIdToGatePositionId(gateId, (int)selectorIndex);
				int index = stateMachine.ConvertPositionIdToGateIndex(positionId);
				if (kaleidxScopeMonitor.kaleidxScopePhase >= KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate)
				{
					SoundManager.PlaySE(touchALLGateSeList[index], (int)selectorIndex);
				}
				else
				{
					SoundManager.PlaySE(touchGateSeList[index], (int)selectorIndex);
				}
			}
		}

		private void ProcessGateSelectPerMonitor(int monitorIndex)
		{
			int num = gatePositionIdSaveList[monitorIndex];
			if (num != -1)
			{
				ChangeGatePositionIdJudge(monitorIndex, num);
				if (stateMachine.monitorList[monitorIndex].selectGatePositionId != -1)
				{
					stateMachine.monitorList[monitorIndex].decideGate = true;
				}
			}
		}

		private void ChangeGatePositionIdJudge(int monitorIndex, int newGatePositionId)
		{
			if (newGatePositionId == -1)
			{
				return;
			}
			foreach (UserKaleidxScope userKaleidxScope in Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).userKaleidxScopeList)
			{
				KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(userKaleidxScope.gateId);
				if (kaleidxScopeGate == null || Singleton<KaleidxScopeManager>.Instance.GetGatePositionID(kaleidxScopeGate, monitorIndex) != newGatePositionId)
				{
					continue;
				}
				switch (stateMachine.monitorList[monitorIndex].kaleidxScopePhase)
				{
				case KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared:
					if (kaleidxScopeGate.gateType == GateTypeID.CenterTower)
					{
						continue;
					}
					break;
				case KaleidxScopeManager.KaleidxScopePhase.AfterLoseEvent:
					if (kaleidxScopeGate.positionId == 7)
					{
						continue;
					}
					break;
				case KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate:
					if (kaleidxScopeGate.gateType == GateTypeID.Boss)
					{
						continue;
					}
					break;
				case KaleidxScopeManager.KaleidxScopePhase.ClearHopeGate:
					if (kaleidxScopeGate.gateType == GateTypeID.Boss)
					{
						continue;
					}
					break;
				case KaleidxScopeManager.KaleidxScopePhase.LastBoss:
					if (kaleidxScopeGate.gateType == GateTypeID.Boss)
					{
						continue;
					}
					break;
				}
				if (userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound)
				{
					stateMachine.monitorList[monitorIndex].selectGatePositionId = newGatePositionId;
					break;
				}
			}
		}

		private void ProcessGateSelectResultAllMonitor()
		{
			bool flag = stateMachine.monitorList[0].decideGate || stateMachine.monitorList[1].decideGate;
			bool num = stateMachine.monitorList[0].decideGate && stateMachine.monitorList[1].decideGate;
			int num2 = -1;
			if (num)
			{
				num2 = stateMachine.monitorList[0].selectGatePositionId;
				selectorIndex = MonitorType.Left;
			}
			else if (flag)
			{
				for (int i = 0; i < 2; i++)
				{
					if (stateMachine.monitorList[i].decideGate)
					{
						num2 = stateMachine.monitorList[i].selectGatePositionId;
						selectorIndex = (MonitorType)i;
						break;
					}
				}
			}
			if (num2 != -1)
			{
				int num3 = stateMachine.ConvertGatePositionIdToGateId(num2, (int)selectorIndex);
				KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(num3);
				if (kaleidxScopeGate != null && Singleton<EventManager>.Instance.IsOpenEvent(kaleidxScopeGate.eventName.id) && num3 != -1)
				{
					finalGateId = num3;
				}
			}
		}

		private void SetFinalGateIdTimeUp()
		{
			int num = -1;
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[i];
				new List<UserKaleidxScope>();
				foreach (UserKaleidxScope validKaleidxScope in Singleton<KaleidxScopeManager>.Instance.GetValidKaleidxScopeList(userData, kaleidxScopeMonitor.kaleidxScopePhase))
				{
					if (validKaleidxScope.isGateFound && validKaleidxScope.isKeyFound)
					{
						int num2 = num;
						num = Mathf.Max(num, validKaleidxScope.gateId);
						if (num2 != num)
						{
							selectorIndex = (MonitorType)i;
						}
					}
				}
			}
			finalGateId = num;
		}
	}

	public class OpenLastBoss : StateBase<KaleidxScopeState, StateType>
	{
		private enum SelectType
		{
			None,
			Confirm
		}

		private List<SelectType> selectTypeList = new List<SelectType>();

		private SelectType finalSelectType;

		private float inputLockTimer;

		private float watchTimer;

		private const float WaitWindowTime = 0.5f;

		private const float WatchWindowTime = 10f;

		private int activeMonitorIndex;

		private bool isActiveInput;

		private bool timeUpWindow;

		public OpenLastBoss(KaleidxScopeState _stateMachine, StateType _enumState, int monitorIndex)
			: base(_stateMachine, _enumState)
		{
			activeMonitorIndex = monitorIndex;
		}

		public override void OnEnter()
		{
			stateMachine.setTimer = false;
			SoundManager.PlaySE(Cue.SE_KALEID_SELECT_GATE_6, activeMonitorIndex);
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeMonitor.entry)
				{
					if (i != activeMonitorIndex)
					{
						selectTypeList.Add(SelectType.Confirm);
						stateMachine.ShowWaitWindowLower(i);
						continue;
					}
					selectTypeList.Add(SelectType.None);
					Safe.ReadonlySortedDictionary<int, KaleidxScopeGateData> kaleidxScopeGates = Singleton<DataManager>.Instance.GetKaleidxScopeGates();
					KaleidxScopePrismListController prismListController = kaleidxScopeMonitor.GetPrismListController();
					foreach (KeyValuePair<int, KaleidxScopeGateData> item in kaleidxScopeGates)
					{
						int id = item.Value.name.id;
						int positionId = item.Value.positionId;
						int prismIndex = ConvertPositionIdToPrismIndex(positionId);
						KaleidxScopePrismController.PrismSpriteType prismSpriteType = ConvertGateIdToPrismSpriteType(id);
						KaleidxScopePrismController.AnimState animState = KaleidxScopePrismController.AnimState.OnLoop;
						prismListController.SetPrismSprite(prismIndex, prismSpriteType);
						prismListController.SetPrismAnimation(prismIndex, animState);
						prismListController.SetPrismControllerInitalizedState(prismIndex, initalized: true);
					}
					kaleidxScopeMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Spiral_In_02);
					SoundManager.PlaySE(Cue.SE_KALEID_HOPE_KEY, i);
				}
				else
				{
					selectTypeList.Add(SelectType.Confirm);
				}
			}
			inputLockTimer = 0.5f;
			watchTimer = 10f;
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

		private bool isConfirmAll()
		{
			for (int i = 0; i < 2; i++)
			{
				if (selectTypeList[i] != SelectType.Confirm)
				{
					return false;
				}
			}
			return true;
		}

		public override void OnUpdateInput()
		{
			finalSelectType = (isConfirmAll() ? SelectType.Confirm : SelectType.None);
			if (!isActiveInput)
			{
				return;
			}
			KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[activeMonitorIndex];
			KaleidxScopeButtonController buttonController = kaleidxScopeMonitor.GetButtonController();
			if (watchTimer <= 0f)
			{
				timeUpWindow = true;
				if (kaleidxScopeMonitor.entry)
				{
					buttonController.SetAnimationActive(0);
				}
			}
			else if (!(inputLockTimer > 0f) && kaleidxScopeMonitor.entry && selectTypeList[activeMonitorIndex] == SelectType.None && InputManager.GetButtonDown(activeMonitorIndex, InputManager.ButtonSetting.Button04))
			{
				selectTypeList[activeMonitorIndex] = SelectType.Confirm;
				buttonController.SetAnimationActive(0);
			}
		}

		public override void OnUpdate()
		{
			if (!isActiveInput)
			{
				KaleidxScopeCenterTitleController centerTitleController = stateMachine.monitorList[activeMonitorIndex].GetCenterTitleController();
				if (centerTitleController.IsEndAnim(KaleidxScopeCenterTitleController.AnimState.Spiral_In_02))
				{
					centerTitleController.PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_05);
					ShowWindow(activeMonitorIndex);
					isActiveInput = true;
				}
				return;
			}
			if (inputLockTimer > 0f)
			{
				inputLockTimer -= Time.deltaTime;
			}
			if (watchTimer > 0f)
			{
				watchTimer -= Time.deltaTime;
			}
			if (timeUpWindow || finalSelectType == SelectType.Confirm)
			{
				stateMachine.ChangeState(new Update(stateMachine, StateType.Update));
			}
		}

		public override void OnExit()
		{
			for (int i = 0; i < 2; i++)
			{
				stateMachine.HideWaitWindowLower(i);
			}
			for (int j = 0; j < 2; j++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(j);
				stateMachine.SetWaitWindow(j, userData);
			}
			Singleton<UserDataManager>.Instance.GetUserData(activeMonitorIndex).AddSpecialKaleidxScope(10, isGateFound: true, isKeyFound: true, isInfoWatched: false);
			stateMachine.monitorList[activeMonitorIndex].kaleidxScopePhase = KaleidxScopeManager.KaleidxScopePhase.LastBoss;
			HideWindowAll();
			stateMachine.setTimer = true;
		}

		private void ShowWindow(int monitorIndex)
		{
			KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[monitorIndex];
			KaleidxScopeDialog dialog = kaleidxScopeMonitor.GetDialog();
			dialog.SetWindowType(KaleidxScopeDialog.WindowType.LastBoss);
			dialog.SetOpenLastBossGateText();
			dialog.PlayAnimation(KaleidxScopeDialog.AnimState.In);
			kaleidxScopeMonitor.GetButtonController().SetButtons(KaleidxScopeButtonController.ButtonControlType.ConfirmWindow);
		}

		private void HideWindowAll()
		{
			for (int i = 0; i < 2; i++)
			{
				HideWindow(i);
			}
		}

		private void HideWindow(int monitorIndex)
		{
			KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[monitorIndex];
			if (kaleidxScopeMonitor.entry)
			{
				KaleidxScopeDialog dialog = kaleidxScopeMonitor.GetDialog();
				if (dialog.state != KaleidxScopeDialog.AnimState.Out)
				{
					dialog.PlayAnimation(KaleidxScopeDialog.AnimState.Out);
				}
				kaleidxScopeMonitor.GetButtonController().SetButtons(KaleidxScopeButtonController.ButtonControlType.CloseWindow);
			}
		}
	}

	public struct ConfirmWindowParam
	{
		public int gateId;

		public MonitorType selectorIndex;
	}

	public class ConfirmWindow : StateBase<KaleidxScopeState, StateType>
	{
		private enum SelectType
		{
			None,
			Confirm,
			Cancel
		}

		private ConfirmWindowParam param;

		private List<SelectType> selectTypeList = new List<SelectType>();

		private SelectType finalSelectType;

		private bool sameFrameInput;

		private StateType nextState;

		private float inputLockTimer;

		private const float WaitWindowTime = 0.5f;

		private GateTypeID gateType;

		public ConfirmWindow(KaleidxScopeState _stateMachine, StateType _enumState, ConfirmWindowParam _param)
			: base(_stateMachine, _enumState)
		{
			param = _param;
		}

		public override void OnEnter()
		{
			for (int i = 0; i < 2; i++)
			{
				if (stateMachine.monitorList[i].entry)
				{
					selectTypeList.Add(SelectType.None);
				}
				else
				{
					selectTypeList.Add(SelectType.Confirm);
				}
			}
			finalSelectType = SelectType.None;
			sameFrameInput = false;
			nextState = StateType.Update;
			inputLockTimer = 0.5f;
			ShowWindowAll();
		}

		public override void OnUpdateInput()
		{
			if (stateMachine.timeUp)
			{
				for (int i = 0; i < 2; i++)
				{
					KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[i];
					if (kaleidxScopeMonitor.entry)
					{
						kaleidxScopeMonitor.GetButtonController().SetAnimationActive(0);
					}
				}
			}
			else
			{
				if (inputLockTimer > 0f)
				{
					return;
				}
				int num = 0;
				for (int j = 0; j < 2; j++)
				{
					KaleidxScopeMonitor kaleidxScopeMonitor2 = stateMachine.monitorList[j];
					if (kaleidxScopeMonitor2.entry && selectTypeList[j] == SelectType.None)
					{
						KaleidxScopeButtonController buttonController = kaleidxScopeMonitor2.GetButtonController();
						if (InputManager.GetButtonDown(j, InputManager.ButtonSetting.Button04))
						{
							selectTypeList[j] = SelectType.Confirm;
							buttonController.SetAnimationActive(0);
							num++;
						}
						else if (InputManager.GetButtonDown(j, InputManager.ButtonSetting.Button05))
						{
							selectTypeList[j] = SelectType.Cancel;
							buttonController.SetAnimationActive(1);
							num++;
						}
					}
				}
				if (num == 2)
				{
					sameFrameInput = true;
				}
				else
				{
					sameFrameInput = false;
				}
			}
		}

		public override void OnUpdate()
		{
			if (inputLockTimer > 0f)
			{
				inputLockTimer -= Time.deltaTime;
			}
			UpdateSelectTypeAllMonitor();
			for (int i = 0; i < 2; i++)
			{
				UpdatePerMonitorView(i);
			}
			if (stateMachine.timeUp || finalSelectType == SelectType.Confirm)
			{
				TimeUpParam timeUpParam = default(TimeUpParam);
				timeUpParam.gateId = param.gateId;
				PlayGateConfirmAnim(param.gateId);
				nextState = StateType.TimeUp;
				stateMachine.ChangeState(new TimeUp(stateMachine, nextState, timeUpParam));
			}
			else if (finalSelectType == SelectType.Cancel)
			{
				nextState = StateType.Update;
				PlayTouchCancelGateAnim(param.gateId);
				stateMachine.ChangeState(new Update(stateMachine, nextState));
			}
		}

		public override void OnExit()
		{
			switch (nextState)
			{
			case StateType.Update:
			{
				for (int j = 0; j < 2; j++)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(j);
					stateMachine.SetWaitWindow(j, userData);
				}
				break;
			}
			case StateType.TimeUp:
			{
				for (int i = 0; i < 2; i++)
				{
					stateMachine.HideWaitWindowLower(i);
				}
				break;
			}
			}
			HideWindowAll();
		}

		private void UpdatePerMonitorView(int monitorIndex)
		{
			if (stateMachine.monitorList[monitorIndex].entry && finalSelectType == SelectType.None && selectTypeList[monitorIndex] == SelectType.Confirm)
			{
				stateMachine.ShowWaitWindowLower(monitorIndex);
				HideWindow(monitorIndex);
			}
		}

		private void UpdateSelectTypeAllMonitor()
		{
			if (sameFrameInput)
			{
				finalSelectType = selectTypeList[0];
				return;
			}
			finalSelectType = SelectType.Confirm;
			foreach (SelectType selectType in selectTypeList)
			{
				if (selectType == SelectType.Cancel)
				{
					finalSelectType = SelectType.Cancel;
					inputLockTimer = 0.5f;
					return;
				}
			}
			foreach (SelectType selectType2 in selectTypeList)
			{
				if (selectType2 == SelectType.None)
				{
					finalSelectType = SelectType.None;
					break;
				}
			}
		}

		private void ShowWindowAll()
		{
			for (int i = 0; i < 2; i++)
			{
				ShowWindow(i);
			}
		}

		private void ShowWindow(int monitorIndex)
		{
			KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[monitorIndex];
			if (!kaleidxScopeMonitor.entry)
			{
				return;
			}
			KaleidxScopeDialog dialog = kaleidxScopeMonitor.GetDialog();
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(param.gateId);
			KaleidxScopeDialog.AnimState animState = KaleidxScopeDialog.AnimState.In;
			if (kaleidxScopeGate != null)
			{
				gateType = kaleidxScopeGate.gateType;
				if (gateType == GateTypeID.LastBoss)
				{
					dialog.SetWindowType(KaleidxScopeDialog.WindowType.LastBoss);
					dialog.SetConfirmLastBossGateText();
				}
				else if (gateType == GateTypeID.Boss)
				{
					dialog.SetWindowType(KaleidxScopeDialog.WindowType.LoseEvent);
					dialog.SetConfirmLoseEventChallengeText();
					animState = KaleidxScopeDialog.AnimState.In_01;
				}
				else if (gateType == GateTypeID.Hope)
				{
					dialog.SetWindowType(KaleidxScopeDialog.WindowType.TextOnly);
					dialog.SetConfirmChallengeHopeGateText(param.gateId);
				}
				else
				{
					dialog.SetWindowType(KaleidxScopeDialog.WindowType.TextOnly);
					dialog.SetConfirmChallengeText(param.gateId);
				}
			}
			dialog.PlayAnimation(animState);
			kaleidxScopeMonitor.GetButtonController().SetButtons(KaleidxScopeButtonController.ButtonControlType.OpenWindow);
		}

		private void HideWindowAll()
		{
			for (int i = 0; i < 2; i++)
			{
				HideWindow(i);
			}
		}

		private void HideWindow(int monitorIndex)
		{
			KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[monitorIndex];
			if (!kaleidxScopeMonitor.entry)
			{
				return;
			}
			KaleidxScopeDialog dialog = kaleidxScopeMonitor.GetDialog();
			if (gateType == GateTypeID.Boss)
			{
				if (dialog.state != KaleidxScopeDialog.AnimState.Out_01)
				{
					dialog.PlayAnimation(KaleidxScopeDialog.AnimState.Out_01);
				}
			}
			else if (dialog.state != KaleidxScopeDialog.AnimState.Out)
			{
				dialog.PlayAnimation(KaleidxScopeDialog.AnimState.Out);
			}
			kaleidxScopeMonitor.GetButtonController().SetButtons(KaleidxScopeButtonController.ButtonControlType.CloseWindow);
		}

		private void PlayTouchCancelGateAnim(int gateId)
		{
			if (param.selectorIndex == MonitorType.End)
			{
				return;
			}
			KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[(int)param.selectorIndex];
			if (!kaleidxScopeMonitor.entry)
			{
				return;
			}
			KaleidxScopeGateController.AnimState animState = KaleidxScopeGateController.AnimState.None;
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData((long)param.selectorIndex);
			foreach (UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
			{
				if (userKaleidxScope.gateId == gateId)
				{
					if (userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && !userKaleidxScope.isClear)
					{
						animState = KaleidxScopeGateController.AnimState.DisableOpen;
					}
					else if (userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && userKaleidxScope.isClear)
					{
						animState = KaleidxScopeGateController.AnimState.DisableClear;
					}
				}
			}
			int positionId = stateMachine.ConvertGateIdToGatePositionId(gateId, (int)param.selectorIndex);
			int gateIndex = stateMachine.ConvertPositionIdToGateIndex(positionId);
			KaleidxScopeGateListController kaleidxScopeGateListController = kaleidxScopeMonitor.GetGateListController();
			if (kaleidxScopeMonitor.kaleidxScopePhase >= KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate)
			{
				kaleidxScopeGateListController = kaleidxScopeMonitor.GetGateExListController();
			}
			kaleidxScopeGateListController.SetGateAnimation(gateIndex, animState);
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate == null)
			{
				return;
			}
			GateTypeID gateTypeID = kaleidxScopeGate.gateType;
			KaleidxScopeManager.KaleidxScopePhase userKaleidxScopePhase = Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData);
			switch (gateTypeID)
			{
			case GateTypeID.CenterTower:
				if (userKaleidxScopePhase == KaleidxScopeManager.KaleidxScopePhase.FoundCenterTower && (animState == KaleidxScopeGateController.AnimState.DisableOpen || animState == KaleidxScopeGateController.AnimState.DisableClear))
				{
					kaleidxScopeMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Disable_01);
				}
				break;
			case GateTypeID.Boss:
				if (userKaleidxScopePhase == KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared && (animState == KaleidxScopeGateController.AnimState.DisableOpen || animState == KaleidxScopeGateController.AnimState.DisableClear))
				{
					kaleidxScopeMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Disable_02);
				}
				break;
			case GateTypeID.LastBoss:
				if (userKaleidxScopePhase == KaleidxScopeManager.KaleidxScopePhase.LastBoss && (animState == KaleidxScopeGateController.AnimState.DisableOpen || animState == KaleidxScopeGateController.AnimState.DisableClear))
				{
					kaleidxScopeMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Disable_03);
				}
				else if (userKaleidxScopePhase == KaleidxScopeManager.KaleidxScopePhase.AllClear && (animState == KaleidxScopeGateController.AnimState.DisableOpen || animState == KaleidxScopeGateController.AnimState.DisableClear))
				{
					kaleidxScopeMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Disable_04);
				}
				break;
			case GateTypeID.Hope:
				break;
			}
		}

		private void PlayGateConfirmAnim(int gateId)
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeMonitor kaleidxScopeMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeMonitor.entry)
				{
					continue;
				}
				KaleidxScopeGateController.AnimState animState = KaleidxScopeGateController.AnimState.None;
				foreach (UserKaleidxScope userKaleidxScope in Singleton<UserDataManager>.Instance.GetUserData(i).userKaleidxScopeList)
				{
					if (userKaleidxScope.gateId == gateId)
					{
						if (userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && !userKaleidxScope.isClear)
						{
							animState = KaleidxScopeGateController.AnimState.EnableOpen;
						}
						else if (userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && userKaleidxScope.isClear)
						{
							animState = KaleidxScopeGateController.AnimState.EnableClear;
						}
					}
				}
				if (animState != 0)
				{
					int positionId = stateMachine.ConvertGateIdToGatePositionId(gateId, i);
					int gateIndex = stateMachine.ConvertPositionIdToGateIndex(positionId);
					KaleidxScopeGateListController kaleidxScopeGateListController = kaleidxScopeMonitor.GetGateListController();
					if (kaleidxScopeMonitor.kaleidxScopePhase >= KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate)
					{
						kaleidxScopeGateListController = kaleidxScopeMonitor.GetGateExListController();
					}
					kaleidxScopeGateListController.SetGateAnimation(gateIndex, animState);
				}
			}
		}
	}

	public struct TimeUpParam
	{
		public int gateId;
	}

	public class TimeUp : StateBase<KaleidxScopeState, StateType>
	{
		private TimeUpParam param;

		private float waitTime = 1f;

		public TimeUp(KaleidxScopeState _stateMachine, StateType _enumState, TimeUpParam _param)
			: base(_stateMachine, _enumState)
		{
			param = _param;
		}

		public override void OnEnter()
		{
			stateMachine.timeUp = true;
			Singleton<KaleidxScopeManager>.Instance.gateId = param.gateId;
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
				stateMachine.ChangeState(new ReleaseWait(stateMachine, StateType.ReleaseWait));
			}
		}

		public override void OnExit()
		{
			stateMachine.moveToDifficultySelect = true;
		}
	}

	public class ReleaseWait : StateBase<KaleidxScopeState, StateType>
	{
		public ReleaseWait(KaleidxScopeState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			GameManager.SetMaxTrack();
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

	private List<KaleidxScopeMonitor> monitorList = new List<KaleidxScopeMonitor>();

	private ProcessDataContainer container;

	public bool setTimer { get; private set; }

	public bool timeUp { get; set; }

	public bool moveToDifficultySelect { get; private set; }

	public void Initalize(List<KaleidxScopeMonitor> _monitorList, ProcessDataContainer _container)
	{
		monitorList = _monitorList;
		container = _container;
		setTimer = false;
		timeUp = false;
		moveToDifficultySelect = false;
		ChangeState(new FadeIn(this, StateType.FadeIn));
	}

	private int ConvertGatePositionIdToGateId(int gatePositionId, int monitorIndex)
	{
		int result = -1;
		Safe.ReadonlySortedDictionary<int, KaleidxScopeGateData> kaleidxScopeGates = Singleton<DataManager>.Instance.GetKaleidxScopeGates();
		KaleidxScopeManager.KaleidxScopePhase kaleidxScopePhase = monitorList[monitorIndex].kaleidxScopePhase;
		foreach (KeyValuePair<int, KaleidxScopeGateData> item in kaleidxScopeGates)
		{
			int gatePositionID = Singleton<KaleidxScopeManager>.Instance.GetGatePositionID(item.Value, monitorIndex);
			if (gatePositionId == gatePositionID && (kaleidxScopePhase < KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared || kaleidxScopePhase >= KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate || item.Value.gateType != GateTypeID.CenterTower) && (kaleidxScopePhase < KaleidxScopeManager.KaleidxScopePhase.AfterLoseEvent || item.Value.gateType != GateTypeID.Boss))
			{
				result = item.Value.name.id;
				break;
			}
		}
		return result;
	}

	private int ConvertGateIdToGatePositionId(int gateId, int monitorIndex)
	{
		int result = -1;
		foreach (KeyValuePair<int, KaleidxScopeGateData> kaleidxScopeGate in Singleton<DataManager>.Instance.GetKaleidxScopeGates())
		{
			if (gateId == kaleidxScopeGate.Value.name.id)
			{
				result = Singleton<KaleidxScopeManager>.Instance.GetGatePositionID(kaleidxScopeGate.Value, monitorIndex);
				break;
			}
		}
		return result;
	}

	private int ConvertPositionIdToGateIndex(int positionId)
	{
		return positionId - 1;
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

	private void SetWaitWindow(int monitorIndex, UserData userData)
	{
		if (!userData.IsEntry)
		{
			return;
		}
		List<UserKaleidxScope> list = new List<UserKaleidxScope>();
		list = Singleton<KaleidxScopeManager>.Instance.GetValidKaleidxScopeList(userData);
		if (list.Count <= 0)
		{
			ShowWaitWindowLower(monitorIndex);
			return;
		}
		foreach (UserKaleidxScope item in list)
		{
			if (item.isGateFound && item.isKeyFound)
			{
				HideWaitWindowLower(monitorIndex);
				return;
			}
		}
		ShowWaitWindowLower(monitorIndex);
	}
}
