using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Process;
using Process.FriendSeasonRanking;
using UnityEngine;

public class FestaPlayResultProcess : ProcessBase
{
	private FestaPlayResultState stateMachine = new FestaPlayResultState();

	private List<FestaPlayResultMonitor> monitorList = new List<FestaPlayResultMonitor>();

	private bool setTimer;

	private bool timeUp;

	private bool changedProcess;

	public FestaPlayResultProcess(ProcessDataContainer dataContainer)
		: base(dataContainer)
	{
	}

	public override void OnAddProcess()
	{
	}

	public override void OnStart()
	{
		GameObject prefs = Resources.Load<GameObject>("Process/FestaResult/FestaPlayResultProcess");
		for (int i = 0; i < 2; i++)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
			FestaPlayResultMonitor component = CreateInstanceAndSetParent(prefs, (i == 0) ? container.LeftMonitor : container.RightMonitor).GetComponent<FestaPlayResultMonitor>();
			component.Initialize(i, userData.IsEntry);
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
		foreach (FestaPlayResultMonitor monitor in monitorList)
		{
			monitor.ViewUpdate();
		}
	}

	public override void OnLateUpdate()
	{
		if (stateMachine.moveToNextProcess && !changedProcess)
		{
			changedProcess = true;
			FriendSeasonRankingProcess friendSeasonRankingProcess = new FriendSeasonRankingProcess(container);
			friendSeasonRankingProcess.SetBeforeReleaseFlag();
			container.processManager.AddProcess(new FadeProcess(container, this, friendSeasonRankingProcess), 50);
		}
	}

	public override void OnRelease()
	{
		foreach (FestaPlayResultMonitor monitor in monitorList)
		{
			Object.Destroy(monitor.gameObject);
		}
		monitorList.Clear();
	}

	public FestaPlayResultState.StateType GetCurrentState()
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
