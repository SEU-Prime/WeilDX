using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Process;
using Process.ModeSelect;
using UnityEngine;

public class KaleidxScopeUnlockCourseProcess : ProcessBase
{
	private KaleidxScopeUnlockCourseState stateMachine = new KaleidxScopeUnlockCourseState();

	private List<KaleidxScopeUnlockCourseMonitor> monitorList = new List<KaleidxScopeUnlockCourseMonitor>();

	private bool changedProcess;

	public bool[] _isMajorVersionUp = new bool[2];

	public KaleidxScopeUnlockCourseProcess(ProcessDataContainer dataContainer, params object[] args)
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
		GameObject prefs = Resources.Load<GameObject>("Process/KaleidxScope/UnlockKLDCallengeProcess");
		for (int i = 0; i < 2; i++)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
			KaleidxScopeUnlockCourseMonitor component = CreateInstanceAndSetParent(prefs, (i == 0) ? container.LeftMonitor : container.RightMonitor).GetComponent<KaleidxScopeUnlockCourseMonitor>();
			component.Initialize(i, userData.IsEntry);
			monitorList.Add(component);
		}
		stateMachine.manualUpdate = true;
		stateMachine.Initalize(monitorList, container);
	}

	public override void OnUpdate()
	{
		stateMachine.ManualUpdate();
	}

	public override void OnLateUpdate()
	{
		if (stateMachine.moveToNextProcess && !changedProcess)
		{
			changedProcess = true;
			container.processManager.AddProcess(new FadeProcess(container, this, new ModeSelectProcess(container, _isMajorVersionUp[0], _isMajorVersionUp[1])), 50);
		}
	}

	public override void OnRelease()
	{
		foreach (KaleidxScopeUnlockCourseMonitor monitor in monitorList)
		{
			Object.Destroy(monitor.gameObject);
		}
		monitorList.Clear();
	}

	public KaleidxScopeUnlockCourseState.StateType GetCurrentState()
	{
		return stateMachine.GetCurrentState();
	}
}
