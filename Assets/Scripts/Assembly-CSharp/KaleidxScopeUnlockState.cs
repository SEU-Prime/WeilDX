using System.Collections.Generic;
using DB;
using IO;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Monitor.LoginBonus;
using Process;
using UnityEngine;

public class KaleidxScopeUnlockState : StateMachineBase<KaleidxScopeUnlockState, KaleidxScopeUnlockState.StateType>
{
	public enum StateType
	{
		Fade,
		KaleidxScopeClear,
		CenterTowerClear,
		LastBossClear,
		Information,
		GetCollection,
		GetMasterKey,
		AdditionalAnnouncement,
		TimeUp,
		Release
	}

	public class Fade : StateBase<KaleidxScopeUnlockState, StateType>
	{
		public Fade(KaleidxScopeUnlockState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			ProcessDataContainer container = stateMachine.container;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeUnlockMonitor.entry)
				{
					continue;
				}
				kaleidxScopeUnlockMonitor.GetButtonController().SetButtons(KaleidxScopeUnlockButtonController.ButtonControlType.Initialize);
				kaleidxScopeUnlockMonitor.firstClear = Singleton<KaleidxScopeManager>.Instance.firstClearList[i];
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				kaleidxScopeUnlockMonitor.getMasterKey = CanGetMasterKey(userData, kaleidxScopeUnlockMonitor.firstClear);
				KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(Singleton<KaleidxScopeManager>.Instance.gateId);
				Singleton<KaleidxScopeManager>.Instance.gateTypeID = kaleidxScopeGate.gateType;
				if (kaleidxScopeUnlockMonitor.firstClear && kaleidxScopeGate.gateType == GateTypeID.CenterTower)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50013, i, CommonProcess.MovieType.Kaleidx_03));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50014, CommonProcess.MovieType.Kaleidx_03));
					continue;
				}
				if (kaleidxScopeUnlockMonitor.firstClear && kaleidxScopeGate.gateType == GateTypeID.LastBoss)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50013, i, CommonProcess.MovieType.Kaleidx_04));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50014, CommonProcess.MovieType.Kaleidx_04));
					continue;
				}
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
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			stateMachine.container.processManager.NotificationFadeIn();
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(Singleton<KaleidxScopeManager>.Instance.gateId);
			if (kaleidxScopeGate != null)
			{
				Singleton<KaleidxScopeManager>.Instance.gateTypeID = kaleidxScopeGate.gateType;
				switch (kaleidxScopeGate.gateType)
				{
				case GateTypeID.Normal:
					stateMachine.ChangeState(new KaleidxScopeClear(stateMachine, StateType.KaleidxScopeClear));
					break;
				case GateTypeID.CenterTower:
					stateMachine.ChangeState(new CenterTowerClear(stateMachine, StateType.CenterTowerClear));
					break;
				case GateTypeID.LastBoss:
					stateMachine.ChangeState(new LastBossClear(stateMachine, StateType.LastBossClear));
					break;
				default:
					stateMachine.ChangeState(new KaleidxScopeClear(stateMachine, StateType.KaleidxScopeClear));
					break;
				}
			}
		}

		public override void OnExit()
		{
		}

		private bool CanGetMasterKey(UserData userData, bool firstClear)
		{
			List<UserKaleidxScope> userKaleidxScopeList = userData.userKaleidxScopeList;
			foreach (UserKaleidxScope item in userKaleidxScopeList)
			{
				KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(item.gateId);
				if (kaleidxScopeGate != null && kaleidxScopeGate.gateType == GateTypeID.CenterTower && item.isKeyFound)
				{
					return false;
				}
			}
			List<int> list = new List<int> { 1, 2, 3, 4, 5, 6 };
			foreach (UserKaleidxScope item2 in userKaleidxScopeList)
			{
				if (item2.isClear)
				{
					KaleidxScopeGateData kaleidxScopeGate2 = Singleton<DataManager>.Instance.GetKaleidxScopeGate(item2.gateId);
					if (kaleidxScopeGate2 != null && Singleton<EventManager>.Instance.IsOpenEvent(kaleidxScopeGate2.eventName.id))
					{
						list.Remove(item2.gateId);
					}
				}
			}
			if (firstClear)
			{
				list.Remove(Singleton<KaleidxScopeManager>.Instance.gateId);
			}
			return list.Count == 0;
		}
	}

	public class KaleidxScopeClear : StateBase<KaleidxScopeUnlockState, StateType>
	{
		private bool timeUp;

		private const float MaxTime = 5f;

		private const float PrismAnimationStartTime = 3.2f;

		private float timer;

		public KaleidxScopeClear(KaleidxScopeUnlockState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			timeUp = false;
			timer = 0f;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeUnlockMonitor.entry)
				{
					continue;
				}
				if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Hope))
				{
					SoundManager.PlaySE(Cue.SE_KALEID_CARDMAKER_INFO, i);
				}
				else
				{
					SoundManager.PlaySE(Cue.SE_KALEID_FRAGMENT, i);
				}
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				List<UserKaleidxScope> userKaleidxScopeList = userData.userKaleidxScopeList;
				KaleidxScopeManager.KaleidxScopePhase userKaleidxScopePhase = Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData);
				bool flag = false;
				bool flag2 = true;
				switch (userKaleidxScopePhase)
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
				case KaleidxScopeManager.KaleidxScopePhase.AllClear:
					flag = true;
					break;
				}
				KaleidxScopeGateListController kaleidxScopeGateListController = kaleidxScopeUnlockMonitor.GetGateListController();
				KaleidxScopeGateListController gateExListController = kaleidxScopeUnlockMonitor.GetGateExListController();
				kaleidxScopeGateListController.gameObject.SetActive(!flag);
				gateExListController.gameObject.SetActive(flag);
				if (flag)
				{
					kaleidxScopeGateListController = gateExListController;
				}
				int gateListLength = kaleidxScopeGateListController.GetGateListLength();
				List<GateTypeID> list = new List<GateTypeID>();
				switch (userKaleidxScopePhase)
				{
				case KaleidxScopeManager.KaleidxScopePhase.Normal:
				case KaleidxScopeManager.KaleidxScopePhase.FoundCenterTower:
					list.Add(GateTypeID.Boss);
					break;
				case KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared:
					list.Add(GateTypeID.CenterTower);
					break;
				case KaleidxScopeManager.KaleidxScopePhase.AfterLoseEvent:
					list.Add(GateTypeID.Boss);
					list.Add(GateTypeID.CenterTower);
					break;
				case KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate:
					list.Add(GateTypeID.Boss);
					break;
				}
				KaleidxScopeCenterTitleController centerTitleController = kaleidxScopeUnlockMonitor.GetCenterTitleController();
				stateMachine.SetCenterTitleUi(centerTitleController, userKaleidxScopePhase);
				foreach (UserKaleidxScope item in userKaleidxScopeList)
				{
					KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(item.gateId);
					if (!list.Contains(kaleidxScopeGate.gateType))
					{
						int gateId = item.gateId;
						int positionId = stateMachine.ConvertGateIdToGatePositionId(gateId, i);
						int gateIndex = stateMachine.ConvertPositionIdToGateIndex(positionId);
						KaleidxScopeGateController.GateSpriteType gateSpriteType = stateMachine.ConvertGateIdToSpriteType(gateId);
						if (Singleton<KaleidxScopeManager>.Instance.gateId == item.gateId && kaleidxScopeUnlockMonitor.firstClear)
						{
							kaleidxScopeGateListController.SetGateAnimation(gateIndex, KaleidxScopeGateController.AnimState.OpenDoor);
							kaleidxScopeGateListController.SetGateBaseType(gateIndex, KaleidxScopeGateController.BaseType.Normal);
							kaleidxScopeGateListController.SetGateSprite(gateIndex, gateSpriteType);
						}
						else
						{
							KaleidxScopeGateController.AnimState animState = kaleidxScopeGateListController.GetgateAnimStateFromUserData(gateId, userData, touchUI: false);
							KaleidxScopeGateController.BaseType gateBaseTypeFromUserData = kaleidxScopeGateListController.GetGateBaseTypeFromUserData(gateId, userData);
							KaleidxScopeGateController.EffectType effectTypeFromUserData = kaleidxScopeGateListController.GetEffectTypeFromUserData(gateId, userData);
							kaleidxScopeGateListController.SetGateSprite(gateIndex, gateSpriteType);
							kaleidxScopeGateListController.SetGateAnimation(gateIndex, animState);
							kaleidxScopeGateListController.SetGateBaseType(gateIndex, gateBaseTypeFromUserData);
							kaleidxScopeGateListController.SetGateEffectType(gateIndex, effectTypeFromUserData);
						}
						kaleidxScopeGateListController.SetGateControllerInitalizedState(gateIndex, initalized: true);
					}
				}
				for (int j = 0; j < gateListLength; j++)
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
				KaleidxScopePrismListController prismListController = kaleidxScopeUnlockMonitor.GetPrismListController();
				int prismListLength = prismListController.GetPrismListLength();
				if (flag2)
				{
					foreach (UserKaleidxScope item2 in userKaleidxScopeList)
					{
						int positionId2 = stateMachine.ConvertGateIdToGatePositionId(item2.gateId);
						int prismIndex = stateMachine.ConvertPositionIdToGateIndex(positionId2);
						KaleidxScopePrismController.PrismSpriteType prismSpriteType = stateMachine.ConvertGateIdToPrismSpriteType(item2.gateId);
						prismListController.SetPrismSprite(prismIndex, prismSpriteType);
						bool flag3 = Singleton<KaleidxScopeManager>.Instance.gateId == item2.gateId && kaleidxScopeUnlockMonitor.firstClear;
						if (item2.isClear && !flag3)
						{
							prismListController.SetPrismAnimation(prismIndex, KaleidxScopePrismController.AnimState.OnLoop);
						}
						else
						{
							prismListController.SetPrismAnimation(prismIndex, KaleidxScopePrismController.AnimState.None);
						}
						prismListController.SetPrismControllerInitalizedState(prismIndex, initalized: true);
					}
				}
				for (int k = 0; k < prismListLength; k++)
				{
					if (!prismListController.GetPrismControllerInitalizedState(k))
					{
						prismListController.SetPrismAnimation(k, KaleidxScopePrismController.AnimState.None);
						prismListController.SetPrismControllerInitalizedState(k, initalized: true);
					}
				}
				if (!kaleidxScopeUnlockMonitor.firstClear)
				{
					stateMachine.ShowWaitWindowLower(i);
				}
			}
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			float num = timer;
			if (!timeUp)
			{
				timer += Time.deltaTime;
			}
			if (num < 3.2f && timer >= 3.2f)
			{
				for (int i = 0; i < 2; i++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
					if (kaleidxScopeUnlockMonitor.entry && kaleidxScopeUnlockMonitor.firstClear)
					{
						KaleidxScopePrismListController prismListController = kaleidxScopeUnlockMonitor.GetPrismListController();
						int positionId = stateMachine.ConvertGateIdToGatePositionId(Singleton<KaleidxScopeManager>.Instance.gateId);
						int prismIndex = stateMachine.ConvertPositionIdToGateIndex(positionId);
						prismListController.SetPrismAnimation(prismIndex, KaleidxScopePrismController.AnimState.On);
					}
				}
			}
			timeUp = timer >= 5f;
			if (timeUp)
			{
				stateMachine.ChangeState(new Information(stateMachine, StateType.Information));
			}
		}

		public override void OnExit()
		{
		}
	}

	public class Information : StateBase<KaleidxScopeUnlockState, StateType>
	{
		private bool timeUp;

		private const float MaxTime = 4f;

		private const float CloseInfoTime = 3f;

		private float timer;

		private bool isDefaultDialog;

		public Information(KaleidxScopeUnlockState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			timeUp = false;
			timer = 0f;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeUnlockMonitor.entry)
				{
					continue;
				}
				if (kaleidxScopeUnlockMonitor.firstClear)
				{
					KaleidxScopeCourseData kaleidxScopeCourse = Singleton<DataManager>.Instance.GetKaleidxScopeCourse(Singleton<KaleidxScopeManager>.Instance.courseId);
					if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Hope))
					{
						isDefaultDialog = true;
						continue;
					}
					isDefaultDialog = false;
					KaleidxScopeDialogGetFragment dialogGetFragment = kaleidxScopeUnlockMonitor.GetDialogGetFragment();
					dialogGetFragment.SetText(kaleidxScopeCourse.clearMessage);
					dialogGetFragment.PlayAnimation(KaleidxScopeDialogGetFragment.AnimState.In);
				}
				else
				{
					stateMachine.ShowWaitWindowLower(i);
				}
			}
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			float num = timer;
			if (!timeUp)
			{
				timer += Time.deltaTime;
			}
			if (num < 3f && timer >= 3f)
			{
				for (int i = 0; i < 2; i++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
					if (kaleidxScopeUnlockMonitor.entry && kaleidxScopeUnlockMonitor.firstClear && !isDefaultDialog)
					{
						kaleidxScopeUnlockMonitor.GetDialogGetFragment().PlayAnimation(KaleidxScopeDialogGetFragment.AnimState.Out);
					}
				}
			}
			timeUp = timer >= 4f;
			if (timeUp)
			{
				if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss))
				{
					stateMachine.ChangeState(new TimeUp(stateMachine, StateType.TimeUp));
				}
				else
				{
					stateMachine.ChangeState(new GetCollection(stateMachine, StateType.GetCollection));
				}
			}
		}

		public override void OnExit()
		{
		}
	}

	public class GetCollection : StateBase<KaleidxScopeUnlockState, StateType>
	{
		private bool timeUp;

		private bool bothSkip;

		private const float CanSkipTime = 1f;

		private const float MaxTime = 10f;

		private float timer;

		public GetCollection(KaleidxScopeUnlockState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			timeUp = false;
			bothSkip = false;
			timer = 0f;
			int id = Singleton<DataManager>.Instance.GetKaleidxScopeCourse(Singleton<KaleidxScopeManager>.Instance.courseId).iconName.id;
			stateMachine.InitalizeSkipWindowFlag();
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockMonitor.entry && kaleidxScopeUnlockMonitor.firstClear)
				{
					CollectionWindow collectionWindow = kaleidxScopeUnlockMonitor.GetCollectionWindow();
					IconData icon = Singleton<DataManager>.Instance.GetIcon(id);
					Texture2D iconTexture2D = AssetManager.Instance().GetIconTexture2D(i, icon.GetID());
					Sprite collectSprite = Sprite.Create(iconTexture2D, new Rect(0f, 0f, iconTexture2D.width, iconTexture2D.height), new Vector2(0.5f, 0.5f));
					collectionWindow.GetComponent<RewardDetail>().Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
					collectionWindow.gameObject.SetActive(value: true);
					collectionWindow.SetIcon(collectSprite, icon.name.str);
					collectionWindow.Play2(null);
					SoundManager.PlaySE(Cue.JINGLE_MAP_GET_02, i);
				}
			}
		}

		public override void OnUpdateInput()
		{
			if (timeUp || timer < 1f || bothSkip)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockMonitor.entry && !kaleidxScopeUnlockMonitor.skipedWindow && InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
				{
					kaleidxScopeUnlockMonitor.skipedWindow = true;
					kaleidxScopeUnlockMonitor.GetCollectionWindow().Skip();
					KaleidxScopeUnlockButtonController buttonController = kaleidxScopeUnlockMonitor.GetButtonController();
					buttonController.SetButtons(KaleidxScopeUnlockButtonController.ButtonControlType.NextOut);
					buttonController.SetAnimationActive(0);
					if (!stateMachine.BothSkip())
					{
						stateMachine.ShowWaitWindowLower(i);
					}
				}
			}
		}

		public override void OnUpdate()
		{
			float num = timer;
			if (!timeUp)
			{
				timer += Time.deltaTime;
			}
			if (num < 1f && timer >= 1f)
			{
				for (int i = 0; i < 2; i++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
					if (kaleidxScopeUnlockMonitor.entry && !kaleidxScopeUnlockMonitor.skipedWindow)
					{
						kaleidxScopeUnlockMonitor.GetButtonController().SetButtons(KaleidxScopeUnlockButtonController.ButtonControlType.NextIn);
					}
				}
			}
			timeUp = timer >= 10f;
			bothSkip = stateMachine.BothSkip();
			if (timeUp || bothSkip)
			{
				if (stateMachine.monitorList[0].getMasterKey || stateMachine.monitorList[1].getMasterKey)
				{
					stateMachine.ChangeState(new GetMasterKey(stateMachine, StateType.GetMasterKey));
				}
				else
				{
					stateMachine.ChangeState(new TimeUp(stateMachine, StateType.TimeUp));
				}
			}
		}

		public override void OnExit()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockMonitor.entry && !kaleidxScopeUnlockMonitor.skipedWindow)
				{
					kaleidxScopeUnlockMonitor.GetCollectionWindow().Skip();
					KaleidxScopeUnlockButtonController buttonController = kaleidxScopeUnlockMonitor.GetButtonController();
					buttonController.SetButtons(KaleidxScopeUnlockButtonController.ButtonControlType.NextOut);
					buttonController.SetAnimationActive(0);
				}
			}
		}
	}

	public class GetMasterKey : StateBase<KaleidxScopeUnlockState, StateType>
	{
		private bool timeUp;

		private bool skip;

		private const float KeyWaitTime = 0.5f;

		private const float DialogWaitTime = 2f;

		private const float CanSkipTime = 4f;

		private const float MaxTime = 10f;

		private float timer;

		public GetMasterKey(KaleidxScopeUnlockState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			timeUp = false;
			skip = false;
			timer = 0f;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockMonitor.entry)
				{
					if (kaleidxScopeUnlockMonitor.getMasterKey)
					{
						stateMachine.HideWaitWindowLower(i);
						kaleidxScopeUnlockMonitor.GetCenterTowerObject().SetActive(value: false);
						kaleidxScopeUnlockMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_01);
					}
					else
					{
						stateMachine.ShowWaitWindowLower(i);
					}
				}
			}
		}

		public override void OnUpdateInput()
		{
			if (timeUp || timer < 4f || skip)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockMonitor.entry && kaleidxScopeUnlockMonitor.getMasterKey && InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
				{
					skip = true;
				}
			}
		}

		public override void OnUpdate()
		{
			float num = timer;
			if (!timeUp)
			{
				timer += Time.deltaTime;
			}
			if (num < 0.5f && timer >= 0.5f)
			{
				for (int i = 0; i < 2; i++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
					if (kaleidxScopeUnlockMonitor.entry && kaleidxScopeUnlockMonitor.getMasterKey)
					{
						kaleidxScopeUnlockMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.GetKey_In);
						SoundManager.PlaySE(Cue.SE_KALEID_MASTER_KEY, i);
					}
				}
			}
			if (num < 2f && timer >= 2f)
			{
				for (int j = 0; j < 2; j++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor2 = stateMachine.monitorList[j];
					if (kaleidxScopeUnlockMonitor2.entry && kaleidxScopeUnlockMonitor2.getMasterKey)
					{
						KaleidxScopeDialogGetFragment dialogGetFragment = kaleidxScopeUnlockMonitor2.GetDialogGetFragment();
						string text = string.Format(KaleidxscopeID.GetKey.GetName(), KaleidxscopeID.MasterKey.GetName().ToString());
						dialogGetFragment.SetText(text);
						dialogGetFragment.PlayAnimation(KaleidxScopeDialogGetFragment.AnimState.In);
					}
				}
			}
			if (num < 4f && timer >= 4f)
			{
				for (int k = 0; k < 2; k++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor3 = stateMachine.monitorList[k];
					if (kaleidxScopeUnlockMonitor3.entry && kaleidxScopeUnlockMonitor3.getMasterKey)
					{
						kaleidxScopeUnlockMonitor3.GetButtonController().SetButtons(KaleidxScopeUnlockButtonController.ButtonControlType.NextIn);
					}
				}
			}
			timeUp = timer >= 10f;
			if (!timeUp && !skip)
			{
				return;
			}
			for (int l = 0; l < 2; l++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor4 = stateMachine.monitorList[l];
				if (kaleidxScopeUnlockMonitor4.entry && kaleidxScopeUnlockMonitor4.getMasterKey)
				{
					KaleidxScopeUnlockButtonController buttonController = kaleidxScopeUnlockMonitor4.GetButtonController();
					buttonController.SetButtons(KaleidxScopeUnlockButtonController.ButtonControlType.NextOut);
					buttonController.SetAnimationActive(0);
					kaleidxScopeUnlockMonitor4.GetDialogGetFragment().PlayAnimation(KaleidxScopeDialogGetFragment.AnimState.Out);
				}
			}
			bool flag = false;
			KaleidxScopeGateData kaleidxScopeGateByGateType = Singleton<DataManager>.Instance.GetKaleidxScopeGateByGateType(GateTypeID.CenterTower);
			if (kaleidxScopeGateByGateType == null)
			{
				flag = true;
			}
			else if (!Singleton<EventManager>.Instance.IsOpenEvent(kaleidxScopeGateByGateType.eventName.id))
			{
				flag = true;
			}
			if (flag)
			{
				stateMachine.ChangeState(new AdditionalAnnouncement(stateMachine, StateType.AdditionalAnnouncement));
			}
			else
			{
				stateMachine.ChangeState(new TimeUp(stateMachine, StateType.TimeUp));
			}
		}

		public override void OnExit()
		{
		}
	}

	public class AdditionalAnnouncement : StateBase<KaleidxScopeUnlockState, StateType>
	{
		private bool timeUp;

		private const float waitTime = 1f;

		private const float MaxTime = 4f;

		private float timer;

		public AdditionalAnnouncement(KaleidxScopeUnlockState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			timeUp = false;
			timer = 0f;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockMonitor.entry)
				{
					if (kaleidxScopeUnlockMonitor.getMasterKey)
					{
						stateMachine.HideWaitWindowLower(i);
					}
					else
					{
						stateMachine.ShowWaitWindowLower(i);
					}
				}
			}
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			float num = timer;
			if (!timeUp)
			{
				timer += Time.deltaTime;
			}
			if (num < 1f && timer >= 1f)
			{
				for (int i = 0; i < 2; i++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
					if (kaleidxScopeUnlockMonitor.entry && kaleidxScopeUnlockMonitor.getMasterKey)
					{
						KaleidxScopeDialog kaleidxScopeDialog = kaleidxScopeUnlockMonitor.GetKaleidxScopeDialog();
						kaleidxScopeDialog.SetCanChallengeText();
						kaleidxScopeDialog.SetWindowType(KaleidxScopeDialog.WindowType.TextOnly);
						kaleidxScopeDialog.PlayAnimation(KaleidxScopeDialog.AnimState.In);
					}
				}
			}
			timeUp = timer >= 4f;
			if (timeUp)
			{
				stateMachine.ChangeState(new TimeUp(stateMachine, StateType.TimeUp));
			}
		}

		public override void OnExit()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockMonitor.entry && kaleidxScopeUnlockMonitor.getMasterKey)
				{
					kaleidxScopeUnlockMonitor.GetKaleidxScopeDialog().PlayAnimation(KaleidxScopeDialog.AnimState.Out);
				}
			}
		}
	}

	public class CenterTowerClear : StateBase<KaleidxScopeUnlockState, StateType>
	{
		private bool timeUp;

		private const float CenterDisappearTime = 0.45f;

		private const float StopBGMTime = 8.75f;

		private const float PlayNewBGMTime = 16f;

		private const float InfoTime = 16f;

		private const float InfoOutTime = 19f;

		private const float GetCollectionTime = 20f;

		private const float MaxTime = 25f;

		private float timer;

		public CenterTowerClear(KaleidxScopeUnlockState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			timeUp = false;
			timer = 0f;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeUnlockMonitor.entry)
				{
					continue;
				}
				KaleidxScopeGateListController gateListController = kaleidxScopeUnlockMonitor.GetGateListController();
				KaleidxScopePrismListController prismListController = kaleidxScopeUnlockMonitor.GetPrismListController();
				GameObject backgroundCover = kaleidxScopeUnlockMonitor.GetBackgroundCover();
				GameObject kaleidxScopeTitleObject = kaleidxScopeUnlockMonitor.GetKaleidxScopeTitleObject();
				GameObject centerTowerObject = kaleidxScopeUnlockMonitor.GetCenterTowerObject();
				if (!kaleidxScopeUnlockMonitor.firstClear)
				{
					backgroundCover.SetActive(value: true);
					kaleidxScopeTitleObject.SetActive(value: false);
					centerTowerObject.SetActive(value: false);
					gateListController.gameObject.SetActive(value: false);
					continue;
				}
				backgroundCover.SetActive(value: false);
				kaleidxScopeTitleObject.SetActive(value: true);
				centerTowerObject.SetActive(value: true);
				int gateListLength = gateListController.GetGateListLength();
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				List<UserKaleidxScope> userKaleidxScopeList = userData.userKaleidxScopeList;
				KaleidxScopeCenterTitleController centerTitleController = kaleidxScopeUnlockMonitor.GetCenterTitleController();
				stateMachine.SetCenterTitleUi(centerTitleController, KaleidxScopeManager.KaleidxScopePhase.FoundCenterTower);
				List<GateTypeID> list = new List<GateTypeID>();
				list.Add(GateTypeID.Boss);
				list.Add(GateTypeID.Hope);
				list.Add(GateTypeID.LastBoss);
				foreach (UserKaleidxScope item in userKaleidxScopeList)
				{
					KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(item.gateId);
					if (!list.Contains(kaleidxScopeGate.gateType))
					{
						int gateId = item.gateId;
						int positionId = stateMachine.ConvertGateIdToGatePositionId(gateId, i);
						int gateIndex = stateMachine.ConvertPositionIdToGateIndex(positionId);
						KaleidxScopeGateController.GateSpriteType gateSpriteType = stateMachine.ConvertGateIdToSpriteType(gateId);
						if (Singleton<KaleidxScopeManager>.Instance.gateId == item.gateId && kaleidxScopeUnlockMonitor.firstClear && kaleidxScopeGate.gateType == GateTypeID.CenterTower)
						{
							gateListController.SetGateAnimation(gateIndex, KaleidxScopeGateController.AnimState.OpenDoor);
							gateListController.SetGateBaseType(gateIndex, KaleidxScopeGateController.BaseType.CenterTowerPositionCenter);
							gateListController.SetGateSprite(gateIndex, gateSpriteType);
						}
						else
						{
							KaleidxScopeGateController.AnimState animState = gateListController.GetgateAnimStateFromUserData(gateId, userData, touchUI: false);
							KaleidxScopeGateController.BaseType gateBaseTypeFromUserData = gateListController.GetGateBaseTypeFromUserData(gateId, userData);
							KaleidxScopeGateController.EffectType effectTypeFromUserData = gateListController.GetEffectTypeFromUserData(gateId, userData);
							gateListController.SetGateSprite(gateIndex, gateSpriteType);
							gateListController.SetGateAnimation(gateIndex, animState);
							gateListController.SetGateBaseType(gateIndex, gateBaseTypeFromUserData);
							gateListController.SetGateEffectType(gateIndex, effectTypeFromUserData);
						}
						gateListController.SetGateControllerInitalizedState(gateIndex, initalized: true);
					}
				}
				for (int j = 0; j < gateListLength; j++)
				{
					if (!gateListController.GetGateControllerInitalizedState(j))
					{
						gateListController.SetGateAnimation(j, KaleidxScopeGateController.AnimState.None);
						gateListController.SetGateBaseType(j, KaleidxScopeGateController.BaseType.Dummy);
						gateListController.SetGateControllerInitalizedState(j, initalized: true);
					}
				}
				int prismListLength = prismListController.GetPrismListLength();
				foreach (UserKaleidxScope item2 in userKaleidxScopeList)
				{
					int positionId2 = stateMachine.ConvertGateIdToGatePositionId(item2.gateId);
					int prismIndex = stateMachine.ConvertPositionIdToGateIndex(positionId2);
					KaleidxScopePrismController.PrismSpriteType prismSpriteType = stateMachine.ConvertGateIdToPrismSpriteType(item2.gateId);
					prismListController.SetPrismSprite(prismIndex, prismSpriteType);
					if (Singleton<KaleidxScopeManager>.Instance.gateId == item2.gateId)
					{
						_ = kaleidxScopeUnlockMonitor.firstClear;
					}
					else
						_ = 0;
					if (item2.isClear)
					{
						prismListController.SetPrismAnimation(prismIndex, KaleidxScopePrismController.AnimState.OnLoop);
					}
					else
					{
						prismListController.SetPrismAnimation(prismIndex, KaleidxScopePrismController.AnimState.None);
					}
					prismListController.SetPrismControllerInitalizedState(prismIndex, initalized: true);
				}
				for (int k = 0; k < prismListLength; k++)
				{
					if (!prismListController.GetPrismControllerInitalizedState(k))
					{
						prismListController.SetPrismAnimation(k, KaleidxScopePrismController.AnimState.None);
						prismListController.SetPrismControllerInitalizedState(k, initalized: true);
					}
				}
			}
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			float num = timer;
			if (!timeUp)
			{
				timer += Time.deltaTime;
			}
			if (num < 0.45f && timer >= 0.45f)
			{
				for (int i = 0; i < 2; i++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
					if (kaleidxScopeUnlockMonitor.entry && kaleidxScopeUnlockMonitor.firstClear)
					{
						KaleidxScopeGateListController gateListController = kaleidxScopeUnlockMonitor.GetGateListController();
						int gateId = Singleton<KaleidxScopeManager>.Instance.gateId;
						int positionId = stateMachine.ConvertGateIdToGatePositionId(gateId, i);
						int gateIndex = stateMachine.ConvertPositionIdToGateIndex(positionId);
						gateListController.SetGateAnimation(gateIndex, KaleidxScopeGateController.AnimState.CenterDoorOut);
						kaleidxScopeUnlockMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Spiral_In_01);
						SoundManager.PlaySE(Cue.SE_KALEID_PRISM_TOWER_CLEAR, i);
					}
				}
			}
			bool flag = stateMachine.monitorList[0].entry && stateMachine.monitorList[1].entry;
			if (num < 8.75f && timer >= 8.75f)
			{
				for (int j = 0; j < 2; j++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor2 = stateMachine.monitorList[j];
					if (kaleidxScopeUnlockMonitor2.entry && kaleidxScopeUnlockMonitor2.firstClear)
					{
						if (!flag)
						{
							SoundManager.StopBGM(2);
						}
						else
						{
							SoundManager.StopBGM(j);
						}
					}
				}
			}
			if (num < 16f && timer >= 16f)
			{
				for (int k = 0; k < 2; k++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor3 = stateMachine.monitorList[k];
					if (kaleidxScopeUnlockMonitor3.entry && kaleidxScopeUnlockMonitor3.firstClear)
					{
						if (!flag)
						{
							SoundManager.PlayBGM(Cue.BGM_KALEID_SELECT_BLACK, 2);
						}
						else
						{
							SoundManager.PlayBGM(Cue.BGM_KALEID_SELECT_BLACK, k);
						}
					}
				}
			}
			if (num < 16f && timer >= 16f)
			{
				for (int l = 0; l < 2; l++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor4 = stateMachine.monitorList[l];
					if (kaleidxScopeUnlockMonitor4.entry && kaleidxScopeUnlockMonitor4.firstClear)
					{
						KaleidxScopeDialogGetFragment dialogGetFragment = kaleidxScopeUnlockMonitor4.GetDialogGetFragment();
						string arg = "";
						KaleidxScopeCourseData kaleidxScopeCourseData = Singleton<KaleidxScopeManager>.Instance.SearchSpecialCourse(GateTypeID.Boss);
						if (kaleidxScopeCourseData != null)
						{
							arg = kaleidxScopeCourseData.gateName.str;
						}
						string text = string.Format(KaleidxscopeID.UnlockChallenge.GetName(), arg);
						dialogGetFragment.SetText(text);
						dialogGetFragment.PlayAnimation(KaleidxScopeDialogGetFragment.AnimState.In);
					}
				}
			}
			if (num < 19f && timer >= 19f)
			{
				for (int m = 0; m < 2; m++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor5 = stateMachine.monitorList[m];
					if (kaleidxScopeUnlockMonitor5.entry && kaleidxScopeUnlockMonitor5.firstClear)
					{
						kaleidxScopeUnlockMonitor5.GetDialogGetFragment().PlayAnimation(KaleidxScopeDialogGetFragment.AnimState.Out);
					}
				}
			}
			if (num < 20f && timer >= 20f)
			{
				for (int n = 0; n < 2; n++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor6 = stateMachine.monitorList[n];
					if (kaleidxScopeUnlockMonitor6.entry && kaleidxScopeUnlockMonitor6.firstClear)
					{
						int id = Singleton<DataManager>.Instance.GetKaleidxScopeCourse(Singleton<KaleidxScopeManager>.Instance.courseId).iconName.id;
						CollectionWindow collectionWindow = kaleidxScopeUnlockMonitor6.GetCollectionWindow();
						IconData icon = Singleton<DataManager>.Instance.GetIcon(id);
						Texture2D iconTexture2D = AssetManager.Instance().GetIconTexture2D(n, icon.GetID());
						Sprite collectSprite = Sprite.Create(iconTexture2D, new Rect(0f, 0f, iconTexture2D.width, iconTexture2D.height), new Vector2(0.5f, 0.5f));
						collectionWindow.GetComponent<RewardDetail>().Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
						collectionWindow.gameObject.SetActive(value: true);
						collectionWindow.SetIcon(collectSprite, icon.name.str);
						collectionWindow.Play2(null);
						SoundManager.PlaySE(Cue.JINGLE_MAP_GET_02, n);
					}
				}
			}
			timeUp = timer >= 25f;
			if (timeUp)
			{
				stateMachine.ChangeState(new TimeUp(stateMachine, StateType.TimeUp));
			}
		}

		public override void OnExit()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockMonitor.entry && kaleidxScopeUnlockMonitor.firstClear)
				{
					Singleton<KaleidxScopeManager>.Instance.watchedBackGroundSwitchingScene[i] = true;
				}
			}
		}
	}

	public class LastBossClear : StateBase<KaleidxScopeUnlockState, StateType>
	{
		private bool timeUp;

		private const float CenterChangeTime = 0.1f;

		private const float StopBGMTime = 4f;

		private const float MaxTime = 10f;

		private float timer;

		public LastBossClear(KaleidxScopeUnlockState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			timeUp = false;
			timer = 0f;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeUnlockMonitor.entry)
				{
					continue;
				}
				KaleidxScopeGateListController gateListController = kaleidxScopeUnlockMonitor.GetGateListController();
				KaleidxScopeGateListController gateExListController = kaleidxScopeUnlockMonitor.GetGateExListController();
				GameObject backgroundCover = kaleidxScopeUnlockMonitor.GetBackgroundCover();
				GameObject kaleidxScopeTitleObject = kaleidxScopeUnlockMonitor.GetKaleidxScopeTitleObject();
				GameObject centerTowerObject = kaleidxScopeUnlockMonitor.GetCenterTowerObject();
				if (!kaleidxScopeUnlockMonitor.firstClear)
				{
					backgroundCover.SetActive(value: true);
					kaleidxScopeTitleObject.SetActive(value: false);
					centerTowerObject.SetActive(value: false);
					gateListController.gameObject.SetActive(value: false);
					gateExListController.gameObject.SetActive(value: false);
					continue;
				}
				backgroundCover.SetActive(value: false);
				kaleidxScopeTitleObject.SetActive(value: true);
				centerTowerObject.SetActive(value: false);
				gateListController.gameObject.SetActive(value: false);
				gateExListController.gameObject.SetActive(value: true);
				gateListController = gateExListController;
				int gateListLength = gateListController.GetGateListLength();
				List<GateTypeID> list = new List<GateTypeID>();
				list.Add(GateTypeID.Boss);
				list.Add(GateTypeID.LastBoss);
				KaleidxScopeCenterTitleController centerTitleController = kaleidxScopeUnlockMonitor.GetCenterTitleController();
				stateMachine.SetCenterTitleUi(centerTitleController, KaleidxScopeManager.KaleidxScopePhase.LastBoss);
				SoundManager.PlaySE(Cue.SE_KALEID_RETRY_CLEAR, i);
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				List<UserKaleidxScope> userKaleidxScopeList = userData.userKaleidxScopeList;
				foreach (UserKaleidxScope item in userKaleidxScopeList)
				{
					KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(item.gateId);
					if (!list.Contains(kaleidxScopeGate.gateType))
					{
						int gateId = item.gateId;
						int positionId = stateMachine.ConvertGateIdToGatePositionId(gateId, i);
						int gateIndex = stateMachine.ConvertPositionIdToGateIndex(positionId);
						KaleidxScopeGateController.GateSpriteType gateSpriteType = stateMachine.ConvertGateIdToSpriteType(gateId);
						if (Singleton<KaleidxScopeManager>.Instance.gateId == item.gateId && kaleidxScopeUnlockMonitor.firstClear)
						{
							gateListController.SetGateAnimation(gateIndex, KaleidxScopeGateController.AnimState.OpenDoor);
							gateListController.SetGateBaseType(gateIndex, KaleidxScopeGateController.BaseType.Normal);
							gateListController.SetGateSprite(gateIndex, gateSpriteType);
						}
						else
						{
							KaleidxScopeGateController.AnimState animState = gateListController.GetgateAnimStateFromUserData(gateId, userData, touchUI: false);
							KaleidxScopeGateController.BaseType gateBaseTypeFromUserData = gateListController.GetGateBaseTypeFromUserData(gateId, userData);
							KaleidxScopeGateController.EffectType effectTypeFromUserData = gateListController.GetEffectTypeFromUserData(gateId, userData);
							gateListController.SetGateSprite(gateIndex, gateSpriteType);
							gateListController.SetGateAnimation(gateIndex, animState);
							gateListController.SetGateBaseType(gateIndex, gateBaseTypeFromUserData);
							gateListController.SetGateEffectType(gateIndex, effectTypeFromUserData);
						}
						gateListController.SetGateControllerInitalizedState(gateIndex, initalized: true);
					}
				}
				for (int j = 0; j < gateListLength; j++)
				{
					if (!gateListController.GetGateControllerInitalizedState(j))
					{
						gateListController.SetGateAnimation(j, KaleidxScopeGateController.AnimState.None);
						gateListController.SetGateBaseType(j, KaleidxScopeGateController.BaseType.Dummy);
						gateListController.SetGateControllerInitalizedState(j, initalized: true);
						if (j == 8)
						{
							gateListController.SetGateAnimation(j, KaleidxScopeGateController.AnimState.None);
							gateListController.SetGateBaseType(j, KaleidxScopeGateController.BaseType.None);
							gateListController.SetGateControllerInitalizedState(j, initalized: true);
						}
					}
				}
				KaleidxScopePrismListController prismListController = kaleidxScopeUnlockMonitor.GetPrismListController();
				int prismListLength = prismListController.GetPrismListLength();
				foreach (UserKaleidxScope item2 in userKaleidxScopeList)
				{
					int positionId2 = stateMachine.ConvertGateIdToGatePositionId(item2.gateId);
					int prismIndex = stateMachine.ConvertPositionIdToGateIndex(positionId2);
					KaleidxScopePrismController.PrismSpriteType prismSpriteType = stateMachine.ConvertGateIdToPrismSpriteType(item2.gateId);
					prismListController.SetPrismSprite(prismIndex, prismSpriteType);
					bool flag = Singleton<KaleidxScopeManager>.Instance.gateId == item2.gateId && kaleidxScopeUnlockMonitor.firstClear;
					if (item2.isClear && !flag)
					{
						prismListController.SetPrismAnimation(prismIndex, KaleidxScopePrismController.AnimState.OnLoop);
					}
					else
					{
						prismListController.SetPrismAnimation(prismIndex, KaleidxScopePrismController.AnimState.None);
					}
					prismListController.SetPrismControllerInitalizedState(prismIndex, initalized: true);
				}
				for (int k = 0; k < prismListLength; k++)
				{
					if (!prismListController.GetPrismControllerInitalizedState(k))
					{
						prismListController.SetPrismAnimation(k, KaleidxScopePrismController.AnimState.None);
						prismListController.SetPrismControllerInitalizedState(k, initalized: true);
					}
				}
			}
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			float num = timer;
			if (!timeUp)
			{
				timer += Time.deltaTime;
			}
			if (num < 0.1f && timer >= 0.1f)
			{
				for (int i = 0; i < 2; i++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
					if (kaleidxScopeUnlockMonitor.entry && kaleidxScopeUnlockMonitor.firstClear)
					{
						kaleidxScopeUnlockMonitor.GetCenterTitleController().PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Clear);
					}
				}
			}
			bool flag = stateMachine.monitorList[0].entry && stateMachine.monitorList[1].entry;
			if (num < 4f && timer >= 4f)
			{
				for (int j = 0; j < 2; j++)
				{
					KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor2 = stateMachine.monitorList[j];
					if (kaleidxScopeUnlockMonitor2.entry && kaleidxScopeUnlockMonitor2.firstClear)
					{
						if (!flag)
						{
							SoundManager.StopBGM(2);
						}
						else
						{
							SoundManager.StopBGM(j);
						}
					}
				}
				stateMachine.isStartLEDAnim = true;
			}
			if (stateMachine.isStartLEDAnim)
			{
				stateMachine.UpdateLED();
			}
			timeUp = timer >= 10f;
			if (timeUp)
			{
				stateMachine.ChangeState(new TimeUp(stateMachine, StateType.TimeUp));
			}
		}

		public override void OnExit()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockMonitor.entry && kaleidxScopeUnlockMonitor.firstClear)
				{
					Singleton<KaleidxScopeManager>.Instance.watchedBackGroundSwitchingScene[i] = true;
				}
			}
		}
	}

	public class TimeUp : StateBase<KaleidxScopeUnlockState, StateType>
	{
		private float timer;

		private const float WaitTime = 1f;

		public TimeUp(KaleidxScopeUnlockState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			timer = 0f;
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			if (stateMachine.isStartLEDAnim)
			{
				stateMachine.UpdateLED();
			}
			if (timer < 1f)
			{
				timer += Time.deltaTime;
			}
			else
			{
				stateMachine.ChangeState(new Release(stateMachine, StateType.Release));
			}
		}

		public override void OnExit()
		{
			stateMachine.ResetLED();
			KaleidxScopeCourseData kaleidxScopeCourse = Singleton<DataManager>.Instance.GetKaleidxScopeCourse(Singleton<KaleidxScopeManager>.Instance.courseId);
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeUnlockMonitor.entry)
				{
					continue;
				}
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (!Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss) && kaleidxScopeUnlockMonitor.firstClear)
				{
					userData.AddCollections(UserData.Collection.Icon, kaleidxScopeCourse.iconName.id, addNewGet: true);
				}
				if (kaleidxScopeUnlockMonitor.getMasterKey)
				{
					userData.ForceAddMasterKey();
				}
				if (kaleidxScopeUnlockMonitor.firstClear && Singleton<KaleidxScopeManager>.Instance.gateTypeID == GateTypeID.CenterTower)
				{
					KaleidxScopeCourseData kaleidxScopeCourseData = Singleton<KaleidxScopeManager>.Instance.SearchSpecialCourse(GateTypeID.Boss);
					if (kaleidxScopeCourseData != null)
					{
						userData.AddSpecialKaleidxScope(kaleidxScopeCourseData.name.id, isGateFound: true, isKeyFound: true, isInfoWatched: true);
					}
				}
			}
			stateMachine.moveToNextProcess = true;
		}
	}

	public class Release : StateBase<KaleidxScopeUnlockState, StateType>
	{
		public Release(KaleidxScopeUnlockState _stateMachine, StateType _enumState)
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

	private List<KaleidxScopeUnlockMonitor> monitorList = new List<KaleidxScopeUnlockMonitor>();

	private ProcessDataContainer container;

	public int frameCount;

	public bool isStartLEDAnim;

	public Color32[] _colorTbl = new Color32[8]
	{
		new Color32(byte.MaxValue, 0, 0, byte.MaxValue),
		new Color32(byte.MaxValue, 150, 0, byte.MaxValue),
		new Color32(byte.MaxValue, byte.MaxValue, 0, byte.MaxValue),
		new Color32(0, 135, 0, byte.MaxValue),
		new Color32(0, 41, byte.MaxValue, byte.MaxValue),
		new Color32(0, 100, 190, byte.MaxValue),
		new Color32(150, 0, 190, byte.MaxValue),
		new Color32(byte.MaxValue, 0, 150, byte.MaxValue)
	};

	public bool moveToNextProcess { get; private set; }

	private void UpdateLED()
	{
		for (int i = 0; i < 2; i++)
		{
			KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = monitorList[i];
			if (!kaleidxScopeUnlockMonitor.entry || !kaleidxScopeUnlockMonitor.firstClear || frameCount < 57)
			{
				continue;
			}
			int num = frameCount - 57;
			int num2 = num / 6;
			int num3 = num % 6;
			if (num3 == 0)
			{
				for (int j = 0; j < _colorTbl.Length; j++)
				{
					int num4 = (j + num2) % _colorTbl.Length;
					MechaManager.LedIf[i].SetColorButton((byte)num4, _colorTbl[j]);
				}
				continue;
			}
			for (int k = 0; k < _colorTbl.Length; k++)
			{
				int num5 = (k + num2) % _colorTbl.Length;
				int num6 = k - 1;
				if (num6 < 0)
				{
					num6 = 7;
				}
				Color32 color = default(Color32);
				color.r = (byte)(_colorTbl[k].r + (_colorTbl[num6].r - _colorTbl[k].r) / 6 * num3);
				color.g = (byte)(_colorTbl[k].g + (_colorTbl[num6].g - _colorTbl[k].g) / 6 * num3);
				color.b = (byte)(_colorTbl[k].b + (_colorTbl[num6].b - _colorTbl[k].b) / 6 * num3);
				color.a = byte.MaxValue;
				MechaManager.LedIf[i].SetColorButton((byte)num5, color);
			}
		}
		frameCount++;
	}

	private void ResetLED()
	{
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < _colorTbl.Length; j++)
			{
				MechaManager.LedIf[i].SetColorButton((byte)j, Color.black);
			}
		}
	}

	public void Initalize(List<KaleidxScopeUnlockMonitor> _monitorList, ProcessDataContainer _container)
	{
		monitorList = _monitorList;
		container = _container;
		moveToNextProcess = false;
		ChangeState(new Fade(this, StateType.Fade));
	}

	private void InitalizeSkipWindowFlag()
	{
		for (int i = 0; i < 2; i++)
		{
			KaleidxScopeUnlockMonitor kaleidxScopeUnlockMonitor = monitorList[i];
			kaleidxScopeUnlockMonitor.skipedWindow = !kaleidxScopeUnlockMonitor.firstClear;
		}
	}

	private bool BothSkip()
	{
		if (monitorList[0].skipedWindow)
		{
			return monitorList[1].skipedWindow;
		}
		return false;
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

	private int ConvertGateIdToGatePositionId(int gateId)
	{
		int result = -1;
		foreach (KeyValuePair<int, KaleidxScopeGateData> kaleidxScopeGate in Singleton<DataManager>.Instance.GetKaleidxScopeGates())
		{
			if (gateId == kaleidxScopeGate.Value.name.id)
			{
				result = kaleidxScopeGate.Value.positionId;
				break;
			}
		}
		return result;
	}

	private int ConvertPositionIdToGateIndex(int positionId)
	{
		return positionId - 1;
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

	private void SetCenterTitleUi(KaleidxScopeCenterTitleController centerTitleController, KaleidxScopeManager.KaleidxScopePhase kaleidxScopePhase)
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
