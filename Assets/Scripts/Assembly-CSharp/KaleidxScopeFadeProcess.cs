using System.Collections.Generic;
using Process;
using UnityEngine;

public class KaleidxScopeFadeProcess : ProcessBase
{
	private List<GameObject> fadeObjectList = new List<GameObject>();

	private List<KaleidxScopeFadeController> mainControllerList = new List<KaleidxScopeFadeController>();

	private List<KaleidxScopeSubFadeController> subControllerList = new List<KaleidxScopeSubFadeController>();

	protected ProcessBase fromProcess;

	protected ProcessBase toProcess;

	private bool isReleaseCustomMaterial = true;

	private KaleidxScopeFadeState stateMachine = new KaleidxScopeFadeState();

	public KaleidxScopeFadeProcess(ProcessDataContainer dataContainer, ProcessBase from, ProcessBase to, bool releaseCustomMaterial = true)
		: base(dataContainer)
	{
		fromProcess = from;
		toProcess = to;
		isReleaseCustomMaterial = releaseCustomMaterial;
	}

	public override void OnAddProcess()
	{
	}

	public override void OnUpdate()
	{
		stateMachine.ManualUpdate();
	}

	public override void OnLateUpdate()
	{
		if (stateMachine.canRelease)
		{
			container.processManager.ReleaseProcess(this);
		}
	}

	public override void OnRelease()
	{
		foreach (GameObject fadeObject in fadeObjectList)
		{
			Object.Destroy(fadeObject);
		}
	}

	public override void OnStart()
	{
		GameObject prefs = Resources.Load<GameObject>("Process/Fade/FadeProcess");
		fadeObjectList.Add(CreateInstanceAndSetParent(prefs, container.LeftMonitor));
		fadeObjectList.Add(CreateInstanceAndSetParent(prefs, container.RightMonitor));
		GameObject prefs2 = Resources.Load<GameObject>("Process/Kaleidxscope/Prefab/UI_KLD_ChangeScreen");
		mainControllerList.Add(CreateInstanceAndSetParent(prefs2, fadeObjectList[0].transform.Find("Canvas/Main")).GetComponent<KaleidxScopeFadeController>());
		mainControllerList.Add(CreateInstanceAndSetParent(prefs2, fadeObjectList[1].transform.Find("Canvas/Main")).GetComponent<KaleidxScopeFadeController>());
		GameObject prefs3 = Resources.Load<GameObject>("Process/Kaleidxscope/Prefab/UI_KLD_Sub_ChangeScreen");
		subControllerList.Add(CreateInstanceAndSetParent(prefs3, fadeObjectList[0].transform.Find("Canvas/Sub")).GetComponent<KaleidxScopeSubFadeController>());
		subControllerList.Add(CreateInstanceAndSetParent(prefs3, fadeObjectList[1].transform.Find("Canvas/Sub")).GetComponent<KaleidxScopeSubFadeController>());
		stateMachine.Initalize(container, fromProcess, toProcess, mainControllerList, subControllerList, isReleaseCustomMaterial);
		stateMachine.manualUpdate = true;
	}

	public virtual void ProcessingProcess()
	{
		stateMachine.ProcessingProcess();
	}

	public virtual void StartFadeIn(bool isLastTrackFade = false)
	{
		if (stateMachine.GetCurrentState() != KaleidxScopeFadeState.StateType.FadeOut)
		{
			stateMachine.ChangeState(new KaleidxScopeFadeState.FadeOut(stateMachine, KaleidxScopeFadeState.StateType.FadeOut, isLastTrackFade));
		}
	}
}
