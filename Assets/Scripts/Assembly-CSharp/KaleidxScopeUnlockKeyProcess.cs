using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Process;
using UnityEngine;

public class KaleidxScopeUnlockKeyProcess : ProcessBase
{
	private KaleidxScopeUnlockKeyState stateMachine = new KaleidxScopeUnlockKeyState();

	private List<KaleidxScopeUnlockKeyMonitor> monitorList = new List<KaleidxScopeUnlockKeyMonitor>();

	private bool changedProcess;

	public KaleidxScopeUnlockKeyProcess(ProcessDataContainer dataContainer)
		: base(dataContainer)
	{
	}

	public override void OnAddProcess()
	{
	}

	public override void OnStart()
	{
		GameObject prefs = Resources.Load<GameObject>("Process/KaleidxScope/UnlockKLDKeyProcess");
		for (int i = 0; i < 2; i++)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
			KaleidxScopeUnlockKeyMonitor component = CreateInstanceAndSetParent(prefs, (i == 0) ? container.LeftMonitor : container.RightMonitor).GetComponent<KaleidxScopeUnlockKeyMonitor>();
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
			container.processManager.AddProcess(new FadeProcess(container, this, new UnlockMusicProcess(container)), 50);
		}
	}

	public override void OnRelease()
	{
		foreach (KaleidxScopeUnlockKeyMonitor monitor in monitorList)
		{
			Object.Destroy(monitor.gameObject);
		}
		monitorList.Clear();
	}
}
