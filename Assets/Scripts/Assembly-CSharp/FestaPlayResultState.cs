using System.Collections.Generic;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Net.VO.Mai2;
using Process;

public class FestaPlayResultState : StateMachineBase<FestaPlayResultState, FestaPlayResultState.StateType>
{
	public enum StateType
	{
		FadeIn,
		Update,
		TimeUp,
		ReleaseWait
	}

	public class FadeIn : StateBase<FestaPlayResultState, StateType>
	{
		public FadeIn(FestaPlayResultState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < stateMachine.monitorList.Count; i++)
			{
				FestaPlayResultMonitor festaPlayResultMonitor = stateMachine.monitorList[i];
				FestaPlayResultMonitorState festaPlayResultMonitorState = festaPlayResultMonitor.GetStateMachine();
				if (!festaPlayResultMonitor.entry)
				{
					festaPlayResultMonitorState.ChangeState(new FestaPlayResultMonitorState.PleaseWait(festaPlayResultMonitorState, FestaPlayResultMonitorState.StateType.PleaseWait));
					continue;
				}
				SoundManager.PlayBGM(Cue.BGM_RESULT_FESTA, i);
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (!Singleton<FestaManager>.Instance.CanAttendFesta(i))
				{
					festaPlayResultMonitorState.ChangeState(new FestaPlayResultMonitorState.PleaseWait(festaPlayResultMonitorState, FestaPlayResultMonitorState.StateType.PleaseWait));
					stateMachine.ShowWaitWindowLower(i);
					festaPlayResultMonitor.showingPleaseWaitWindow = true;
					festaPlayResultMonitor.SetCanvasVisable(visable: false);
					continue;
				}
				foreach (FestaManager.FestaPoint festaPoint in festaPlayResultMonitor.festaPointList)
				{
					switch (festaPoint.type)
					{
					case FestaManager.PointType.MusicClear:
					{
						GameScoreList[] gameScores = Singleton<GamePlayManager>.Instance.GetGameScores(i);
						int clearLongMusicCount = 0;
						festaPoint.hasPoint = Singleton<FestaManager>.Instance.JudgeMusicClearPoint(gameScores, Singleton<FestaManager>.Instance.openFestaData, ref festaPoint.num, ref clearLongMusicCount);
						festaPlayResultMonitor.clearLongMusicCount = clearLongMusicCount;
						break;
					}
					case FestaManager.PointType.Rally:
					{
						Net.VO.Mai2.FestaSideData[] festaSideDataList = Singleton<OperationManager>.Instance.GetGameFesta().gameFestaData.festaSideDataList;
						for (int j = 0; j < festaSideDataList.Length; j++)
						{
							Net.VO.Mai2.FestaSideData festaSideData = festaSideDataList[j];
							if (festaSideData.festaSideId == userData.userFestaData.festaSideId)
							{
								festaPoint.hasPoint = Singleton<FestaManager>.Instance.JudgeRallyPoint(Singleton<FestaManager>.Instance.openFestaData, festaSideData.rankInPlace, ref festaPoint.num);
							}
						}
						break;
					}
					case FestaManager.PointType.Bonus2P:
						festaPoint.hasPoint = Singleton<FestaManager>.Instance.JudgeBonusPoint2P(Singleton<FestaManager>.Instance.openFestaData, ref festaPoint.num);
						break;
					case FestaManager.PointType.Daliy:
						festaPoint.hasPoint = Singleton<FestaManager>.Instance.JudgeDaliyBonus(Singleton<FestaManager>.Instance.openFestaData, userData, ref festaPoint.num);
						break;
					}
				}
				foreach (FestaManager.FestaBonus festaBonus in festaPlayResultMonitor.festaBonusList)
				{
					if (festaBonus.type == FestaManager.BonusType.Ticket)
					{
						int useTicketId = Singleton<TicketManager>.Instance.GetUseTicketId(i);
						festaBonus.hasBonus = Singleton<FestaManager>.Instance.JudgeTicketBonus(useTicketId, ref festaBonus.times);
					}
				}
				festaPlayResultMonitor.totalPoint = 0;
				foreach (FestaManager.FestaPoint festaPoint2 in festaPlayResultMonitor.festaPointList)
				{
					festaPlayResultMonitor.totalPoint += festaPoint2.num;
				}
				festaPlayResultMonitor.totalBonus = 0;
				foreach (FestaManager.FestaBonus festaBonus2 in festaPlayResultMonitor.festaBonusList)
				{
					festaPlayResultMonitor.totalBonus += festaBonus2.times;
				}
				festaPlayResultMonitor.finalPoint = festaPlayResultMonitor.totalPoint;
				if (festaPlayResultMonitor.totalBonus > 0)
				{
					festaPlayResultMonitor.finalPoint *= festaPlayResultMonitor.totalBonus;
				}
				festaPlayResultMonitorState.ChangeState(new FestaPlayResultMonitorState.ShowPoint(festaPlayResultMonitorState, FestaPlayResultMonitorState.StateType.ShowPoint));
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

	public class Update : StateBase<FestaPlayResultState, StateType>
	{
		private bool bothMonitorWaiting;

		public Update(FestaPlayResultState _stateMachine, StateType _enumState)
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
				if (stateMachine.monitorList[i].GetStateMachine().GetCurrentState() != FestaPlayResultMonitorState.StateType.PleaseWait)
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
				FestaPlayResultMonitor festaPlayResultMonitor = stateMachine.monitorList[j];
				if (festaPlayResultMonitor.entry && festaPlayResultMonitor.GetStateMachine().GetCurrentState() == FestaPlayResultMonitorState.StateType.PleaseWait && !festaPlayResultMonitor.showingPleaseWaitWindow)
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

	public class TimeUp : StateBase<FestaPlayResultState, StateType>
	{
		public TimeUp(FestaPlayResultState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < stateMachine.monitorList.Count; i++)
			{
				FestaPlayResultMonitor festaPlayResultMonitor = stateMachine.monitorList[i];
				if (!festaPlayResultMonitor.entry)
				{
					continue;
				}
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (!Singleton<FestaManager>.Instance.CanAttendFesta(i))
				{
					continue;
				}
				Manager.UserDatas.UserFestaUpdateData userFestaUpdateData = userData.userFestaUpdateData;
				userFestaUpdateData.eventId = Singleton<FestaManager>.Instance.openFestaData.openEventId.id;
				userFestaUpdateData.festaPoint = festaPlayResultMonitor.finalPoint;
				userFestaUpdateData.clearLongMusicCount = festaPlayResultMonitor.clearLongMusicCount;
				userFestaUpdateData.clearPoint = festaPlayResultMonitor.festaPointList[0].num;
				userFestaUpdateData.rallyPoint = festaPlayResultMonitor.festaPointList[1].num;
				userFestaUpdateData.dailyBonusPoint = festaPlayResultMonitor.festaPointList[2].num;
				userFestaUpdateData.bonusPoint2p = festaPlayResultMonitor.festaPointList[3].num;
				userFestaUpdateData.ticketBonusPoint = festaPlayResultMonitor.festaBonusList[0].times;
				if (userData.userFestaData.participationRewardGet)
				{
					continue;
				}
				Manager.MaiStudio.FestaSideData festaSide = Singleton<DataManager>.Instance.GetFestaSide(userData.userFestaData.festaSideId);
				if (festaSide != null)
				{
					bool flag = false;
					switch (festaSide.rewardType)
					{
					case RewardItemType.Partner:
						flag = userData.AddCollections(UserData.Collection.Partner, festaSide.rewardId, addNewGet: true);
						break;
					case RewardItemType.Character:
						flag = userData.AddCollections(UserData.Collection.Chara, festaSide.rewardId, addNewGet: true);
						break;
					case RewardItemType.MusicNew:
						flag = userData.AddUnlockMusic(UserData.MusicUnlock.Base, festaSide.rewardId);
						break;
					case RewardItemType.Title:
						flag = userData.AddCollections(UserData.Collection.Title, festaSide.rewardId, addNewGet: true);
						break;
					case RewardItemType.Plate:
						flag = userData.AddCollections(UserData.Collection.Plate, festaSide.rewardId, addNewGet: true);
						break;
					case RewardItemType.Icon:
						flag = userData.AddCollections(UserData.Collection.Icon, festaSide.rewardId, addNewGet: true);
						break;
					case RewardItemType.Frame:
						flag = userData.AddCollections(UserData.Collection.Frame, festaSide.rewardId, addNewGet: true);
						break;
					case RewardItemType.Ticket:
						flag = userData.AddCollections(UserData.Collection.Ticket, festaSide.rewardId, addNewGet: true);
						break;
					}
					if (flag)
					{
						userFestaUpdateData.participationRewardGet = true;
					}
				}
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

	public class ReleaseWait : StateBase<FestaPlayResultState, StateType>
	{
		public ReleaseWait(FestaPlayResultState _stateMachine, StateType _enumState)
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

	private List<FestaPlayResultMonitor> monitorList = new List<FestaPlayResultMonitor>();

	private ProcessDataContainer container;

	public bool setTimer { get; private set; }

	public bool timeUp { get; set; }

	public bool moveToNextProcess { get; private set; }

	public void Initalize(List<FestaPlayResultMonitor> _monitorList, ProcessDataContainer _container)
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
