using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Process;
using Process.FriendSeasonRanking;
using UnityEngine;

public class FestaFinalResultProcess : ProcessBase
{
	private FestaFinalResultState stateMachine = new FestaFinalResultState();

	private List<FestaFinalResultMonitor> monitorList = new List<FestaFinalResultMonitor>();

	private bool setTimer;

	private bool timeUp;

	private bool changedProcess;

	public bool[] _isMajorVersionUp = new bool[2];

	public FestaFinalResultProcess(ProcessDataContainer dataContainer, params object[] args)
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

	public override void OnStart()
	{
		GameObject prefs = Resources.Load<GameObject>("Process/FestaResult/FestaFinalResultProcess");
		for (int i = 0; i < 2; i++)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
			FestaFinalResultMonitor component = CreateInstanceAndSetParent(prefs, (i == 0) ? container.LeftMonitor : container.RightMonitor).GetComponent<FestaFinalResultMonitor>();
			component.Initialize(i, userData.IsEntry);
			component.assetManager = container.assetManager;
			monitorList.Add(component);
		}
		stateMachine.manualUpdate = true;
		stateMachine.Initalize(monitorList, container);
		setTimer = false;
		timeUp = false;
		changedProcess = false;
	}

	public override void OnUpdate()
	{
		bool flag = setTimer;
		setTimer = stateMachine.setTimer;
		if (setTimer && !flag)
		{
			SetTimer();
		}
		stateMachine.ManualUpdate();
		foreach (FestaFinalResultMonitor monitor in monitorList)
		{
			monitor.ViewUpdate();
		}
	}

	public override void OnLateUpdate()
	{
		if (stateMachine.moveToNextProcess && !changedProcess)
		{
			changedProcess = true;
			container.processManager.AddProcess(new FadeProcess(container, this, new FriendSeasonRankingProcess(container, _isMajorVersionUp[0], _isMajorVersionUp[1])), 50);
		}
	}

	public override void OnRelease()
	{
		foreach (FestaFinalResultMonitor monitor in monitorList)
		{
			Object.Destroy(monitor.gameObject);
		}
		monitorList.Clear();
	}

	public FestaFinalResultState.StateType GetCurrentState()
	{
		return stateMachine.GetCurrentState();
	}

	private void SetTimer()
	{
		container.processManager.PrepareTimer(30, 0, isEntry: false, TimeUp, isVisible: false);
	}

	private void TimeUp()
	{
		stateMachine.timeUp = true;
	}
}
