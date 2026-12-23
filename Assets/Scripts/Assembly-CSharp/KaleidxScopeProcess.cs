using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Process;
using UnityEngine;

public class KaleidxScopeProcess : ProcessBase
{
	private KaleidxScopeState stateMachine = new KaleidxScopeState();

	private List<KaleidxScopeMonitor> monitorList = new List<KaleidxScopeMonitor>();

	private bool setTimer;

	private bool timeUp;

	private bool changedProcess;

	public KaleidxScopeProcess(ProcessDataContainer dataContainer)
		: base(dataContainer)
	{
	}

	public override void OnAddProcess()
	{
	}

	public override void OnStart()
	{
		GameManager.IsCoinAcceptable = false;
		GameObject prefs = Resources.Load<GameObject>("Process/KaleidxScope/KaleidCourseSelectProcess");
		for (int i = 0; i < 2; i++)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
			KaleidxScopeMonitor component = CreateInstanceAndSetParent(prefs, (i == 0) ? container.LeftMonitor : container.RightMonitor).GetComponent<KaleidxScopeMonitor>();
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
		else if (!setTimer && flag)
		{
			SetVisibleTimer(isActive: false);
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
		if (stateMachine.moveToDifficultySelect && !changedProcess)
		{
			changedProcess = true;
			container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new KaleidxScopeSelectDifficultyProcess(container)), 50);
		}
	}

	public override void OnRelease()
	{
		foreach (KaleidxScopeMonitor monitor in monitorList)
		{
			Object.Destroy(monitor.gameObject);
		}
		monitorList.Clear();
	}

	public KaleidxScopeState.StateType GetCurrentState()
	{
		return stateMachine.GetCurrentState();
	}

	public void SetVisibleTimer(bool isActive)
	{
		setTimer = isActive;
		for (int i = 0; i < 2; i++)
		{
			container.processManager.SetVisibleTimer(i, isActive);
		}
	}

	private void SetTimer()
	{
		container.processManager.PrepareTimer(30, 0, isEntry: false, TimeUp);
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
