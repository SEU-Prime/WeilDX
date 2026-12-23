using System.Collections.Generic;
using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Process;

public class FestaFinalResultState : StateMachineBase<FestaFinalResultState, FestaFinalResultState.StateType>
{
	public enum StateType
	{
		FadeIn,
		Update,
		TimeUp,
		ReleaseWait
	}

	public class FadeIn : StateBase<FestaFinalResultState, StateType>
	{
		public FadeIn(FestaFinalResultState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < stateMachine.monitorList.Count; i++)
			{
				FestaFinalResultMonitor festaFinalResultMonitor = stateMachine.monitorList[i];
				FestaFinalResultMonitorState festaFinalResultMonitorState = festaFinalResultMonitor.GetStateMachine();
				if (!festaFinalResultMonitor.entry)
				{
					festaFinalResultMonitorState.ChangeState(new FestaFinalResultMonitorState.PleaseWait(festaFinalResultMonitorState, FestaFinalResultMonitorState.StateType.PleaseWait));
					continue;
				}
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (!Singleton<FestaManager>.Instance.AttendedResultFesta(i))
				{
					festaFinalResultMonitorState.ChangeState(new FestaFinalResultMonitorState.PleaseWait(festaFinalResultMonitorState, FestaFinalResultMonitorState.StateType.PleaseWait));
					stateMachine.ShowWaitWindowLower(i);
					festaFinalResultMonitor.SetCanvasVisable(visable: false);
					festaFinalResultMonitor.showingPleaseWaitWindow = true;
				}
				else
				{
					festaFinalResultMonitorState.ChangeState(new FestaFinalResultMonitorState.ShowWinInfo(festaFinalResultMonitorState, FestaFinalResultMonitorState.StateType.ShowWinInfo));
					bool win = false;
					festaFinalResultMonitor.finalRewardDataList = Singleton<FestaManager>.Instance.GetFinalFestaRewardList(userData, ref win);
					festaFinalResultMonitor.isWinner = win;
				}
			}
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			stateMachine.ChangeState(new Update(stateMachine, StateType.Update));
		}

		public override void OnExit()
		{
			stateMachine.container.processManager.NotificationFadeIn();
			stateMachine.setTimer = true;
		}
	}

	public class Update : StateBase<FestaFinalResultState, StateType>
	{
		private bool bothMonitorWaiting;

		public Update(FestaFinalResultState _stateMachine, StateType _enumState)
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
			bothMonitorWaiting = true;
			for (int i = 0; i < stateMachine.monitorList.Count; i++)
			{
				if (stateMachine.monitorList[i].GetStateMachine().GetCurrentState() != FestaFinalResultMonitorState.StateType.PleaseWait)
				{
					bothMonitorWaiting = false;
					break;
				}
			}
			for (int j = 0; j < stateMachine.monitorList.Count; j++)
			{
				if (bothMonitorWaiting)
				{
					break;
				}
				FestaFinalResultMonitor festaFinalResultMonitor = stateMachine.monitorList[j];
				if (festaFinalResultMonitor.entry && festaFinalResultMonitor.GetStateMachine().GetCurrentState() == FestaFinalResultMonitorState.StateType.PleaseWait && !festaFinalResultMonitor.showingPleaseWaitWindow)
				{
					stateMachine.ShowWaitWindowLower(j);
				}
			}
			if (stateMachine.timeUp || bothMonitorWaiting)
			{
				stateMachine.ChangeState(new TimeUp(stateMachine, StateType.TimeUp));
			}
		}

		public override void OnExit()
		{
		}
	}

	public class TimeUp : StateBase<FestaFinalResultState, StateType>
	{
		public TimeUp(FestaFinalResultState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < stateMachine.monitorList.Count; i++)
			{
				FestaFinalResultMonitor festaFinalResultMonitor = stateMachine.monitorList[i];
				if (!festaFinalResultMonitor.entry)
				{
					continue;
				}
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (!Singleton<FestaManager>.Instance.AttendedResultFesta(i))
				{
					continue;
				}
				foreach (FestaRankingRewardExData finalRewardData in festaFinalResultMonitor.finalRewardDataList)
				{
					switch (finalRewardData.rewardType)
					{
					case RewardItemType.Partner:
						userData.AddCollections(UserData.Collection.Partner, finalRewardData.rewardId, addNewGet: true);
						break;
					case RewardItemType.Character:
						userData.AddCollections(UserData.Collection.Chara, finalRewardData.rewardId, addNewGet: true);
						break;
					case RewardItemType.MusicNew:
						userData.AddUnlockMusic(UserData.MusicUnlock.Base, finalRewardData.rewardId);
						break;
					case RewardItemType.Title:
						userData.AddCollections(UserData.Collection.Title, finalRewardData.rewardId, addNewGet: true);
						break;
					case RewardItemType.Plate:
						userData.AddCollections(UserData.Collection.Plate, finalRewardData.rewardId, addNewGet: true);
						break;
					case RewardItemType.Icon:
						userData.AddCollections(UserData.Collection.Icon, finalRewardData.rewardId, addNewGet: true);
						break;
					case RewardItemType.Frame:
						userData.AddCollections(UserData.Collection.Frame, finalRewardData.rewardId, addNewGet: true);
						break;
					case RewardItemType.Ticket:
						userData.AddCollections(UserData.Collection.Ticket, finalRewardData.rewardId, addNewGet: true);
						break;
					case RewardItemType.MaiMile:
						userData.AddPresentMile(finalRewardData.num);
						break;
					}
				}
				UserResultFestaUpdateData userResultFestaUpdateData = userData.userResultFestaUpdateData;
				userResultFestaUpdateData.eventId = Singleton<FestaManager>.Instance.openFestaResultData.resultEventId.id;
				userResultFestaUpdateData.resultRewardGet = true;
			}
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			stateMachine.ChangeState(new ReleaseWait(stateMachine, StateType.ReleaseWait));
		}

		public override void OnExit()
		{
			stateMachine.moveToNextProcess = true;
		}
	}

	public class ReleaseWait : StateBase<FestaFinalResultState, StateType>
	{
		public ReleaseWait(FestaFinalResultState _stateMachine, StateType _enumState)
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

	private List<FestaFinalResultMonitor> monitorList = new List<FestaFinalResultMonitor>();

	private ProcessDataContainer container;

	public bool setTimer { get; private set; }

	public bool timeUp { get; set; }

	public bool moveToNextProcess { get; private set; }

	public void Initalize(List<FestaFinalResultMonitor> _monitorList, ProcessDataContainer _container)
	{
		monitorList = _monitorList;
		container = _container;
		setTimer = false;
		timeUp = false;
		moveToNextProcess = false;
		ChangeState(new FadeIn(this, StateType.FadeIn));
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
