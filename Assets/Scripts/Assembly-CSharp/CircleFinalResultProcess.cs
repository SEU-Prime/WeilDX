using System;
using System.Collections.Generic;
using System.Linq;
using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Monitor.CircleFinalResult;
using Process;
using Process.CodeRead;
using Process.LoginBonus;
using UnityEngine;

public class CircleFinalResultProcess : ProcessBase
{
	private enum ProcessState : byte
	{
		Init,
		Wait,
		PlaySubMode,
		Release,
		Released
	}

	private enum ProcessSubMode
	{
		Init,
		NormalFadeIn_Start,
		NormalFadeIn_Wait,
		TopRankFadeIn_Start,
		TopRankFadeIn_Wait,
		CollectionWindowFadeIn_Start,
		CollectionWindowFadeIn_Wait,
		CollectionWindowFadeOut_Start,
		CollectionWindowFadeOut_Wait,
		RankRewardFadeOutAnim,
		ResultWait,
		FadeOut,
		FadeOutAnim,
		OtherWaitIn,
		OtherWait,
		End
	}

	public class ShowResultInfo
	{
		public int year;

		public int month;

		public int circlePoint;

		public int circleRank;

		public CircleClassID circleClass = CircleClassID.Invalid;
	}

	public const int Prize_TopRank_1 = 10;

	public const int Prize_TopRank_2 = 30;

	public const float Animation_FadeIn_Time = 2500f;

	public const float WaitTime_Reward = 1000f;

	public const float WaitTime_Last = 11000f;

	public const float WaitTime_CollectionWindow = 12000f;

	public const float Play_RankSE_Timing = 1500f;

	public const float Play_StampSE_Timing = 2100f;

	private CircleFinalResultMonitor[] _monitors;

	private ProcessState _state;

	private ProcessSubMode[] _subState;

	private ShowResultInfo[] _resultInfo;

	private float[] _timer;

	private int _waitFrame;

	private bool _isSkipSequence = true;

	private bool[] _isSkipPlayer;

	private int[] _circleRank;

	private bool[] _isRankRewardGet;

	private RewardItemType _rewardType = RewardItemType.Title;

	private int _rewardId;

	public bool _toggleSEFlag;

	public bool[] _isMajorVersionUp = new bool[2];

	public CircleFinalResultProcess(ProcessDataContainer dataContainer)
		: base(dataContainer)
	{
	}

	public CircleFinalResultProcess(ProcessDataContainer dataContainer, params object[] args)
		: base(dataContainer)
	{
		if (args == null)
		{
			return;
		}
		uint num = (uint)args.Length;
		if (num == 2)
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
		GameObject prefs = Resources.Load<GameObject>("Process/CircleFinalResult/CircleFinalResultProcess");
		_monitors = new CircleFinalResultMonitor[2]
		{
			CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<CircleFinalResultMonitor>(),
			CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<CircleFinalResultMonitor>()
		};
		_subState = new ProcessSubMode[_monitors.Length];
		_resultInfo = new ShowResultInfo[_monitors.Length];
		_timer = new float[_monitors.Length];
		_isSkipPlayer = new bool[_monitors.Length];
		_circleRank = new int[_monitors.Length];
		_isRankRewardGet = new bool[_monitors.Length];
		for (int i = 0; i < _monitors.Length; i++)
		{
			_subState[i] = ProcessSubMode.Init;
			_resultInfo[i] = new ShowResultInfo();
			_timer[i] = 0f;
			_isSkipPlayer[i] = !Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry;
			_circleRank[i] = 0;
			_isRankRewardGet[i] = false;
			_monitors[i].SetCollectionWindowActive(visible: false);
		}
		_waitFrame = 0;
		_isSkipSequence = true;
		_toggleSEFlag = false;
		for (int j = 0; j < _monitors.Length; j++)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(j);
			UserCircleDataResult userCircleDataResult = userData.userCircleDataResult;
			UserCirclePointRankingResult userCirclePointRankingResult = userData.userCirclePointRankingResult;
			if (userCirclePointRankingResult != null && userCirclePointRankingResult.aggrDate != "" && userCirclePointRankingResult.lastMonthCircleRank > 0 && userCircleDataResult.circleId > 0 && !userCircleDataResult.isPlace && userData.IsGetCirclePointRewardThisCredit())
			{
				string circleName = userCircleDataResult.circleName;
				CircleClassID circleClass = (CircleClassID)userCircleDataResult.circleClass;
				if (DateTime.TryParse(userCirclePointRankingResult.aggrDate, out var result))
				{
					_monitors[j].SetYearMonthText(result.Year, result.Month);
				}
				else
				{
					_monitors[j].SetYearMonthText(2000, 1);
				}
				_monitors[j].SetRankPointText(userCirclePointRankingResult.lastMonthCircleRank, userCirclePointRankingResult.lastMonthPoint);
				_circleRank[j] = userCirclePointRankingResult.lastMonthCircleRank;
				if (_circleRank[j] <= 10)
				{
					_monitors[j].SetPrizeRankText(10);
				}
				else if (_circleRank[j] <= 30)
				{
					_monitors[j].SetPrizeRankText(30);
				}
				_monitors[j].SetCirclePlateData(circleName, circleClass);
				CircleClassID circleClassID = CircleClassID.Rainbow;
				_rewardId = circleClassID.GetRewardID();
				if (circleClass == circleClassID)
				{
					List<UserItem> list = null;
					UserData.Collection type = UserData.Collection.End;
					if (circleClassID.GetRewardType() == "Title")
					{
						list = userData.TitleList.Where((UserItem item) => item.stock > 0).ToList();
						_rewardType = RewardItemType.Title;
						type = UserData.Collection.Title;
					}
					if (list != null && !list.Any((UserItem item) => item.itemId == _rewardId))
					{
						userData.AddCollections(type, _rewardId, addNewGet: true);
						_isRankRewardGet[j] = true;
					}
				}
				_isSkipSequence = false;
			}
			else
			{
				_isSkipPlayer[j] = true;
			}
		}
		if (_isSkipSequence)
		{
			_state = ProcessState.Release;
			return;
		}
		for (int k = 0; k < _monitors.Length; k++)
		{
			UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(k);
			_monitors[k].Initialize(k, userData2.IsEntry);
			_monitors[k].SetOkButtonVisible(visible: false);
			_monitors[k].SetMainVisible(!_isSkipPlayer[k]);
		}
		container.processManager.NotificationFadeIn();
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		switch (_state)
		{
		case ProcessState.Init:
			if (_waitFrame >= 5)
			{
				_state = ProcessState.Wait;
			}
			_waitFrame++;
			break;
		case ProcessState.Wait:
		{
			for (int k = 0; k < _monitors.Length; k++)
			{
				_timer[k] = 50f;
			}
			_state = ProcessState.PlaySubMode;
			break;
		}
		case ProcessState.PlaySubMode:
			SubUpdate();
			if (SubModeAllEnd())
			{
				_state = ProcessState.Release;
			}
			break;
		case ProcessState.Release:
		{
			ProcessBase processBase = null;
			bool flag = false;
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData.IsEntry && !userData.IsGuest() && userData.Detail.PlayCount >= 0)
				{
					flag = true;
				}
			}
			if (GameManager.IsEventMode)
			{
				flag = false;
			}
			processBase = (flag ? new LoginBonusProcess(container, _isMajorVersionUp[0], _isMajorVersionUp[1]) : (GameManager.IsKaleidxScopeMode ? new KaleidxScopeProcess(container) : (GameManager.IsGotoCodeRead ? new CodeReadProcess(container) : (GameManager.IsGotoPhotoShoot ? new PhotoShootProcess(container) : ((GameManager.IsCourseMode || GameManager.IsFreedomMode) ? ((ProcessBase)new GetPresentProcess(container, GetPresentProcess.GetPresentType.Music)) : ((ProcessBase)new RegionalSelectProcess(container)))))));
			if (!_isSkipSequence)
			{
				processBase = new FadeProcess(container, this, processBase);
			}
			for (int j = 0; j < 2; j++)
			{
				UserDetail detail = Singleton<UserDataManager>.Instance.GetUserData(j).Detail;
				UserOption option = Singleton<UserDataManager>.Instance.GetUserData(j).Option;
				MessageUserInformationData messageUserInformationData = new MessageUserInformationData(j, container.assetManager, detail, option.DispRate, isSubMonitor: true);
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20011, j, messageUserInformationData));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30013, j));
			}
			container.processManager.AddProcess(processBase, 50);
			if (_isSkipSequence)
			{
				container.processManager.ReleaseProcess(this);
			}
			container.processManager.SetVisibleTimers(isVisible: false);
			_state = ProcessState.Released;
			break;
		}
		case ProcessState.Released:
			break;
		}
	}

	private void SubUpdate()
	{
		for (int i = 0; i < _monitors.Length; i++)
		{
			if (_timer[i] > 0f)
			{
				_timer[i] -= GameManager.GetGameMSecAdd();
			}
			switch (_subState[i])
			{
			case ProcessSubMode.Init:
				if (_timer[i] <= 0f)
				{
					if (!Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
					{
						_subState[i] = ProcessSubMode.End;
					}
					else if (_isSkipPlayer[i])
					{
						_subState[i] = ProcessSubMode.OtherWaitIn;
					}
					else if (_circleRank[i] <= 30)
					{
						_subState[i] = ProcessSubMode.TopRankFadeIn_Start;
					}
					else
					{
						_subState[i] = ProcessSubMode.NormalFadeIn_Start;
					}
				}
				break;
			case ProcessSubMode.NormalFadeIn_Start:
				_monitors[i].StartNormalFadeIn();
				_timer[i] = 2500f;
				_subState[i] = ProcessSubMode.NormalFadeIn_Wait;
				break;
			case ProcessSubMode.NormalFadeIn_Wait:
				if (_timer[i] <= 1000f && !_toggleSEFlag)
				{
					_monitors[i].PlayRankingSE();
					_toggleSEFlag = true;
				}
				if (_monitors[i].IsAnimationEnd() && _timer[i] <= 0f)
				{
					_monitors[i].StartNormalLoop();
					_monitors[i].SetButtonNext();
					_monitors[i].SetOkButtonVisible(visible: true);
					_timer[i] = 11000f;
					container.processManager.PrepareTimer(10, 0, isEntry: false, null);
					_subState[i] = ProcessSubMode.ResultWait;
				}
				break;
			case ProcessSubMode.TopRankFadeIn_Start:
				_monitors[i].StartTopRankFadeIn();
				_timer[i] = 2500f;
				_subState[i] = ProcessSubMode.TopRankFadeIn_Wait;
				break;
			case ProcessSubMode.TopRankFadeIn_Wait:
				if (_timer[i] <= 400f)
				{
					if (_toggleSEFlag)
					{
						_monitors[i].PlayStampSE();
						_toggleSEFlag = false;
					}
				}
				else if (_timer[i] <= 1000f && !_toggleSEFlag)
				{
					_monitors[i].PlayRankingSE();
					_toggleSEFlag = true;
				}
				if (_monitors[i].IsAnimationEnd() && _timer[i] <= 0f)
				{
					_monitors[i].StartTopRankLoop();
					if (_isRankRewardGet[i])
					{
						_monitors[i].SetRewardData(_rewardType, _rewardId);
						_timer[i] = 1000f;
						_subState[i] = ProcessSubMode.CollectionWindowFadeIn_Start;
					}
					else
					{
						_monitors[i].SetButtonNext();
						_monitors[i].SetOkButtonVisible(visible: true);
						_timer[i] = 11000f;
						container.processManager.PrepareTimer(10, 0, isEntry: false, null);
						_subState[i] = ProcessSubMode.ResultWait;
					}
				}
				break;
			case ProcessSubMode.CollectionWindowFadeIn_Start:
				if (_timer[i] <= 0f)
				{
					_monitors[i].StartCollectionWindowFadeIn();
					_timer[i] = 1000f;
					_subState[i] = ProcessSubMode.CollectionWindowFadeIn_Wait;
				}
				break;
			case ProcessSubMode.CollectionWindowFadeIn_Wait:
				if (_timer[i] <= 0f)
				{
					_monitors[i].SetButtonSkip();
					_monitors[i].SetOkButtonVisible(visible: true);
					_timer[i] = 12000f;
					_subState[i] = ProcessSubMode.CollectionWindowFadeOut_Start;
				}
				break;
			case ProcessSubMode.CollectionWindowFadeOut_Start:
				if (_timer[i] <= 0f)
				{
					_monitors[i].StartCollectionWindowFadeOut();
					_monitors[i].SetOkButtonVisible(visible: false);
					_timer[i] = 500f;
					_subState[i] = ProcessSubMode.CollectionWindowFadeOut_Wait;
				}
				break;
			case ProcessSubMode.CollectionWindowFadeOut_Wait:
				if (_timer[i] <= 0f)
				{
					_monitors[i].SetButtonNext();
					_monitors[i].SetOkButtonVisible(visible: true);
					_timer[i] = 11000f;
					container.processManager.PrepareTimer(10, 0, isEntry: false, null);
					_subState[i] = ProcessSubMode.ResultWait;
				}
				break;
			case ProcessSubMode.ResultWait:
				if (_timer[i] <= 0f)
				{
					_monitors[i].PlayButtonAnimation();
					_timer[i] = 100f;
					_subState[i] = ProcessSubMode.OtherWaitIn;
				}
				break;
			case ProcessSubMode.OtherWaitIn:
				if (_timer[i] <= 0f)
				{
					if (SubModeAllFinish())
					{
						_subState[i] = ProcessSubMode.End;
					}
					else if (!container.processManager.IsOpening(_monitors[i].MonitorIndex, WindowPositionID.Middle))
					{
						container.processManager.EnqueueMessage(_monitors[i].MonitorIndex, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
						_subState[i] = ProcessSubMode.OtherWait;
					}
				}
				break;
			case ProcessSubMode.OtherWait:
				if (SubModeAllFinish())
				{
					_subState[i] = ProcessSubMode.End;
				}
				break;
			}
		}
	}

	protected override void UpdateInput(int monitorId)
	{
		if (Singleton<UserDataManager>.Instance.GetUserData(monitorId).IsEntry)
		{
			ProcessSubMode processSubMode = _subState[monitorId];
			if ((processSubMode == ProcessSubMode.CollectionWindowFadeOut_Start || processSubMode == ProcessSubMode.ResultWait) && InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
			{
				_timer[monitorId] = 0f;
				_monitors[monitorId].PlayButtonAnimation();
			}
		}
	}

	public override void OnLateUpdate()
	{
	}

	private bool SubModeAllFinish()
	{
		bool result = true;
		for (int i = 0; i < _monitors.Length; i++)
		{
			if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && _subState[i] <= ProcessSubMode.FadeOut)
			{
				result = false;
			}
		}
		return result;
	}

	private bool SubModeAllEnd()
	{
		bool result = true;
		for (int i = 0; i < _monitors.Length; i++)
		{
			if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && _subState[i] <= ProcessSubMode.OtherWait)
			{
				result = false;
			}
		}
		return result;
	}
}
