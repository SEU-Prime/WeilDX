using System.Collections.Generic;
using IO;
using Manager;
using UnityEngine;

public class FestaPlayResultMonitor : MonitorBase
{
	[SerializeField]
	private FestaPlayResultButtonController _buttonController;

	private FestaPlayResultMonitorState stateMachine = new FestaPlayResultMonitorState();

	[SerializeField]
	private FestaPlayResultController festaPlayResultController;

	[SerializeField]
	private FestaPointIconListController festaPointIconListController;

	[SerializeField]
	private FestaPlayResultCircleDataController festaPlayResultCircleDataController;

	public bool entry { get; private set; }

	public List<FestaManager.FestaPoint> festaPointList { get; set; } = new List<FestaManager.FestaPoint>();


	public List<FestaManager.FestaBonus> festaBonusList { get; set; } = new List<FestaManager.FestaBonus>();


	public int totalPoint { get; set; }

	public int totalBonus { get; set; }

	public int finalPoint { get; set; }

	public bool showingPleaseWaitWindow { get; set; }

	public int clearLongMusicCount { get; set; }

	public override void Initialize(int monIndex, bool active)
	{
		entry = active;
		base.Initialize(monIndex, active);
		if (IsActive())
		{
			MechaManager.LedIf[monIndex].ButtonLedReset();
		}
		stateMachine.manualUpdate = true;
		stateMachine.Initalize(this);
		if (!active)
		{
			Main.gameObject.SetActive(value: false);
			Sub.gameObject.SetActive(value: false);
			return;
		}
		_buttonController.Initialize(monIndex);
		for (int i = 0; i < 4; i++)
		{
			festaPointList.Add(new FestaManager.FestaPoint((FestaManager.PointType)i));
		}
		for (int j = 0; j < 1; j++)
		{
			festaBonusList.Add(new FestaManager.FestaBonus((FestaManager.BonusType)j));
		}
		totalPoint = 0;
		totalBonus = 0;
		finalPoint = 0;
		showingPleaseWaitWindow = false;
		clearLongMusicCount = 0;
	}

	public override void ViewUpdate()
	{
		stateMachine.ManualUpdate();
	}

	public FestaPlayResultButtonController GetButtonController()
	{
		return _buttonController;
	}

	public FestaPlayResultMonitorState GetStateMachine()
	{
		return stateMachine;
	}

	public FestaPlayResultController GetPlayResultController()
	{
		return festaPlayResultController;
	}

	public FestaPointIconListController GetPointIconListController()
	{
		return festaPointIconListController;
	}

	public FestaPlayResultCircleDataController GetCircleDataController()
	{
		return festaPlayResultCircleDataController;
	}

	public void SetCanvasVisable(bool visable)
	{
		Main.gameObject.SetActive(visable);
		Sub.gameObject.SetActive(visable);
	}
}
