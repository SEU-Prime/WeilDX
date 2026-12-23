using System;
using System.Collections.Generic;
using System.Linq;
using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Process;
using UnityEngine;

public class CircleRewardProcess : ProcessBase
{
	private enum State : byte
	{
		Init,
		GotoEnd,
		StartAnim,
		Wait,
		Update,
		Finish,
		Released
	}

	private CircleRewardMonitor[] _monitors;

	private bool[] _isEntry;

	private State _state;

	private bool _isPassedInit;

	private bool[] _isComplete;

	private bool _isFinished;

	private List<CirclePointRewardExData>[] _rewardList;

	public bool[] _isMajorVersionUp;

	public CircleRewardProcess(ProcessDataContainer dataContainer)
		: base(dataContainer)
	{
	}

	public CircleRewardProcess(ProcessDataContainer dataContainer, params object[] args)
		: base(dataContainer)
	{
		_isMajorVersionUp = new bool[2];
		if (args != null && args.Length == 2)
		{
			for (int i = 0; i < 2; i++)
			{
				_isMajorVersionUp[i] = (bool)args[i];
			}
		}
	}

	public override void OnAddProcess()
	{
	}

	public override void OnRelease()
	{
		if (_monitors == null)
		{
			return;
		}
		for (int i = 0; i < _monitors.Length; i++)
		{
			if (_monitors[i] != null)
			{
				UnityEngine.Object.Destroy(_monitors[i].gameObject);
			}
		}
	}

	public override void OnStart()
	{
		GameObject prefs = Resources.Load<GameObject>("Process/CircleReward/CircleRewardProcess");
		_monitors = new CircleRewardMonitor[2]
		{
			CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<CircleRewardMonitor>(),
			CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<CircleRewardMonitor>()
		};
		_isEntry = new bool[_monitors.Length];
		_isComplete = new bool[_monitors.Length];
		for (int i = 0; i < _monitors.Length; i++)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
			_isEntry[i] = userData.IsEntry;
			_isComplete[i] = !_isEntry[i];
			CirclePointEventData resultEventData = GetResultEventData(i);
			if (!userData.IsGuest() && !userData.IsNewUser() && userData.userCircleDataResult.circleId > 0 && !userData.isProvisionalCircle)
			{
				userData.CirclePointRewardList = GetAvailableCirclePointRewards(i, resultEventData);
				if (userData.CirclePointRewardList.Count > 0)
				{
					foreach (CirclePointRewardExData circlePointReward in userData.CirclePointRewardList)
					{
						switch (circlePointReward.rewardType)
						{
						case RewardItemType.Partner:
							userData.AddCollections(UserData.Collection.Partner, circlePointReward.rewardId, addNewGet: true);
							break;
						case RewardItemType.Character:
							userData.AddCollections(UserData.Collection.Chara, circlePointReward.rewardId, addNewGet: true);
							break;
						case RewardItemType.MusicNew:
							userData.AddUnlockMusic(UserData.MusicUnlock.Base, circlePointReward.rewardId);
							break;
						case RewardItemType.Title:
							userData.AddCollections(UserData.Collection.Title, circlePointReward.rewardId, addNewGet: true);
							break;
						case RewardItemType.Plate:
							userData.AddCollections(UserData.Collection.Plate, circlePointReward.rewardId, addNewGet: true);
							break;
						case RewardItemType.Icon:
							userData.AddCollections(UserData.Collection.Icon, circlePointReward.rewardId, addNewGet: true);
							break;
						case RewardItemType.Frame:
							userData.AddCollections(UserData.Collection.Frame, circlePointReward.rewardId, addNewGet: true);
							break;
						case RewardItemType.Ticket:
							userData.AddCollections(UserData.Collection.Ticket, circlePointReward.rewardId);
							break;
						case RewardItemType.MaiMile:
							userData.AddCirclePointRewardMile(circlePointReward.num);
							break;
						case RewardItemType.Present:
							userData.AddIntimateItem(circlePointReward.num);
							break;
						}
					}
				}
				string aggrDate = userData.userCirclePointRankingResult.aggrDate;
				if (aggrDate != "")
				{
					userData.SetCirclePointRewardGet(aggrDate, newRewardGet: true);
				}
				if (userData.CirclePointRewardList.Count == 0)
				{
					_isComplete[i] = true;
				}
			}
			else
			{
				_isComplete[i] = true;
			}
			_monitors[i].Initialize(i, !_isComplete[i]);
			_monitors[i].SetFixedWindowMessage(WindowMessageID.CollectionGetAnnounceInfo.GetName());
			if (resultEventData != null)
			{
				_monitors[i].SetYearMonthText(resultEventData.year, resultEventData.month);
			}
			_monitors[i].StartAnimation(Init, userData.CirclePointRewardList);
		}
		if (_isComplete[0] && _isComplete[1])
		{
			_state = State.GotoEnd;
			return;
		}
		SetMessege();
		_state = State.StartAnim;
		container.processManager.NotificationFadeIn();
	}

	private void Init()
	{
		if (_isPassedInit)
		{
			return;
		}
		container.processManager.PrepareTimer(10, 0, isEntry: false, ChangeFinishState);
		for (int i = 0; i < _monitors.Length; i++)
		{
			if (_isComplete[i])
			{
				container.processManager.SetVisibleTimer(i, isVisible: false);
				continue;
			}
			_monitors[i].SetActiveButton();
			ViewFirstInfo(i);
		}
		_isPassedInit = true;
		_state = State.Update;
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		switch (_state)
		{
		case State.GotoEnd:
			GotoSkipNextProcess();
			break;
		case State.Finish:
			GotoNextProcess();
			break;
		}
		for (int i = 0; i < _monitors.Length; i++)
		{
			if (_isEntry[i])
			{
				_monitors[i].ViewUpdate();
			}
		}
	}

	private void SetMessege()
	{
		if (!_isComplete.Contains(value: false))
		{
			ChangeFinishState();
			container.processManager.ClearTimeoutAction();
			return;
		}
		for (int i = 0; i < _monitors.Length; i++)
		{
			if (_isEntry[i] && _isComplete[i])
			{
				container.processManager.EnqueueMessage(i, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
				_monitors[i].SetVisibleBlur(isActive: true);
				container.processManager.SetVisibleTimer(i, isVisible: false);
			}
		}
	}

	protected override void UpdateInput(int monitorId)
	{
		if (_isEntry[monitorId] && !_isComplete[monitorId])
		{
			switch (_state)
			{
			case State.Update:
				UpdateDetailInput(monitorId);
				break;
			case State.Init:
			case State.GotoEnd:
			case State.StartAnim:
			case State.Wait:
			case State.Finish:
			case State.Released:
				break;
			}
		}
	}

	private void UpdateDetailInput(int monitorId)
	{
		if (_monitors[monitorId].IsActiveInfo())
		{
			if (_monitors[monitorId].IsCloseInfo())
			{
				container.processManager.ForcedCloseWindow(monitorId);
				_monitors[monitorId]._windowMessageList.RemoveAt(0);
				ViewFirstInfo(monitorId);
			}
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04) && !_isComplete[monitorId])
		{
			_isComplete[monitorId] = true;
			_monitors[monitorId].SetButtonAnimationActive();
			SetMessege();
			SetInputLockInfo(monitorId, 100f);
		}
	}

	public override void OnLateUpdate()
	{
	}

	private void ChangeFinishState()
	{
		if (!_isFinished)
		{
			_state = State.Finish;
			_isFinished = true;
		}
	}

	private void GotoSkipNextProcess()
	{
		ProcessBase process = new CircleFinalResultProcess(container, _isMajorVersionUp[0], _isMajorVersionUp[1]);
		container.processManager.AddProcess(process, 50);
		container.processManager.ReleaseProcess(this);
		container.processManager.SetVisibleTimers(isVisible: false);
		_state = State.Released;
	}

	private void GotoNextProcess()
	{
		ProcessBase process = new FadeProcess(container, this, new CircleFinalResultProcess(container, _isMajorVersionUp[0], _isMajorVersionUp[1]));
		container.processManager.AddProcess(process, 50);
		container.processManager.ForceTimeUp();
		container.processManager.SetVisibleTimers(isVisible: false);
		_state = State.Released;
	}

	private void ViewFirstInfo(int monitorId)
	{
		if (_monitors[monitorId]._windowMessageList.Count > 0)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
			container.processManager.EnqueueMessage(monitorId, _monitors[monitorId]._windowMessageList[0], WindowPositionID.Middle);
			WindowMessageID windowMessageID = _monitors[monitorId]._windowMessageList[0];
			if (windowMessageID == WindowMessageID.GetMileFirst)
			{
				_monitors[monitorId].SetInfoTimer(240u);
				userData.Detail.ContentBit.SetFlag(ContentBitID.FirstGetMile, flag: true);
			}
		}
		else
		{
			_monitors[monitorId].SetActiveInfo(isActive: false);
		}
		_state = State.Update;
	}

	private CirclePointEventData GetResultEventData(int monitorIndex)
	{
		if (DateTime.TryParse(Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).userCirclePointRankingResult.aggrDate, out var result))
		{
			return Singleton<DataManager>.Instance.GetCirclePointEvent(result.Year, result.Month);
		}
		return null;
	}

	private List<CirclePointRewardExData> GetAvailableCirclePointRewards(int monitorIndex, CirclePointEventData resultEventData)
	{
		resultEventData = GetResultEventData(monitorIndex);
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
		if (resultEventData != null && userData.IsGetCirclePointRewardThisCredit())
		{
			UserCirclePointRankingResult userCirclePointRankingResult = userData.userCirclePointRankingResult;
			CirclePointRewardData circlePointReward = Singleton<DataManager>.Instance.GetCirclePointReward(resultEventData.circlePointRewardName.id);
			List<CirclePointRewardExData> list = new List<CirclePointRewardExData>();
			{
				foreach (CirclePointRewardExData circlePointRewardExData in circlePointReward.CirclePointRewardExDatas)
				{
					if (userCirclePointRankingResult.lastMonthPoint >= circlePointRewardExData.circlePoint)
					{
						list.Add(circlePointRewardExData);
					}
				}
				return list;
			}
		}
		return new List<CirclePointRewardExData>();
	}
}
