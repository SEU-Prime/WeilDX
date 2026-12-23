using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Process;
using UnityEngine;

public class KaleidxScopeTotalResultProcess : ProcessBase
{
	private KaleidxScopeTotalResultState stateMachine = new KaleidxScopeTotalResultState();

	private List<KaleidxScopeTotalResultMonitor> monitorList = new List<KaleidxScopeTotalResultMonitor>();

	private bool changedProcess;

	public KaleidxScopeTotalResultProcess(ProcessDataContainer dataContainer)
		: base(dataContainer)
	{
	}

	public override void OnAddProcess()
	{
	}

	public override void OnStart()
	{
		GameObject prefs = Resources.Load<GameObject>("Process/KaleidxScope/KaleidResultProcess");
		for (int i = 0; i < 2; i++)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
			KaleidxScopeTotalResultMonitor component = CreateInstanceAndSetParent(prefs, (i == 0) ? container.LeftMonitor : container.RightMonitor).GetComponent<KaleidxScopeTotalResultMonitor>();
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
			switch (stateMachine.nextProcess)
			{
			case KaleidxScopeTotalResultState.NextProcessType.KaleidxScopeUnlock:
				container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new KaleidxScopeUnlockProcess(container)), 50);
				break;
			case KaleidxScopeTotalResultState.NextProcessType.TotalResult:
				container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new PhotoEditProcess(container)), 50);
				break;
			}
		}
	}

	public override void OnRelease()
	{
		KaleidxScopeTotalResultState.NextProcessType nextProcess = stateMachine.nextProcess;
		if (nextProcess == KaleidxScopeTotalResultState.NextProcessType.TotalResult)
		{
			for (int i = 0; i < 2; i++)
			{
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, i, true));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50006, i, false));
			}
		}
		foreach (KaleidxScopeTotalResultMonitor monitor in monitorList)
		{
			Object.Destroy(monitor.gameObject);
		}
		monitorList.Clear();
	}
}
