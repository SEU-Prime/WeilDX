using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Process;
using UnityEngine;

public class KaleidxScopeSelectDifficultyProcess : ProcessBase
{
	private KaleidxScopeSelectDifficultyState stateMachine = new KaleidxScopeSelectDifficultyState();

	private List<KaleidxScopeSelectDifficultyMonitor> monitorList = new List<KaleidxScopeSelectDifficultyMonitor>();

	private bool setTimer;

	private bool timeUp;

	private bool changedProcess;

	public KaleidxScopeSelectDifficultyProcess(ProcessDataContainer dataContainer)
		: base(dataContainer)
	{
	}

	public override void OnAddProcess()
	{
	}

	public override void OnStart()
	{
		GameObject prefs = Resources.Load<GameObject>("Process/KaleidxScope/KaleidLevelSelectProcess");
		for (int i = 0; i < 2; i++)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
			KaleidxScopeSelectDifficultyMonitor component = CreateInstanceAndSetParent(prefs, (i == 0) ? container.LeftMonitor : container.RightMonitor).GetComponent<KaleidxScopeSelectDifficultyMonitor>();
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
	}

	public override void OnLateUpdate()
	{
		bool flag = timeUp;
		timeUp = stateMachine.timeUp;
		if (timeUp && !flag)
		{
			for (int i = 0; i < 2; i++)
			{
				container.processManager.SetVisibleTimer(i, isVisible: false);
			}
		}
		if (stateMachine.moveToStandBy && !changedProcess)
		{
			changedProcess = true;
			container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new MusicSelectProcess(container)), 50);
		}
	}

	public override void OnRelease()
	{
		foreach (KaleidxScopeSelectDifficultyMonitor monitor in monitorList)
		{
			Object.Destroy(monitor.gameObject);
		}
		monitorList.Clear();
	}

	public KaleidxScopeSelectDifficultyState.StateType GetCurrentState()
	{
		return stateMachine.GetCurrentState();
	}

	private void SetTimer()
	{
		container.processManager.PrepareTimer(20, 0, isEntry: false, TimeUp);
		for (int i = 0; i < 2; i++)
		{
			container.processManager.SetVisibleTimer(i, monitorList[i].entry);
		}
	}

	private void TimeUp()
	{
		stateMachine.timeUp = true;
	}
}
