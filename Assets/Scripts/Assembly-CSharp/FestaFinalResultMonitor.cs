using System.Collections.Generic;
using IO;
using Manager.MaiStudio;
using UnityEngine;

public class FestaFinalResultMonitor : MonitorBase
{
	[SerializeField]
	private FestaFinalResultButtonController _buttonController;

	private FestaFinalResultMonitorState stateMachine = new FestaFinalResultMonitorState();

	public List<FestaRankingRewardExData> finalRewardDataList = new List<FestaRankingRewardExData>();

	[SerializeField]
	private FestaFinalResultCircleRankController festaFinalResultCircleRankController;

	[SerializeField]
	private FestaFinalResultAssetController festaFinalResultAssetController;

	[SerializeField]
	private FestaFinalResultWinFestaSideListController winFestaSideListController;

	[SerializeField]
	private FestaFinalResultFestaSideListController festaSideListController;

	[SerializeField]
	private FestaFinalResultController finalResultController;

	[SerializeField]
	private MusicWindow musicWindow;

	public bool entry { get; private set; }

	public AssetManager assetManager { get; set; }

	public bool showingPleaseWaitWindow { get; set; }

	public bool isWinner { get; set; }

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
		finalRewardDataList.Clear();
		isWinner = true;
		showingPleaseWaitWindow = false;
	}

	public override void ViewUpdate()
	{
		stateMachine.ManualUpdate();
	}

	public FestaFinalResultButtonController GetButtonController()
	{
		return _buttonController;
	}

	public FestaFinalResultMonitorState GetStateMachine()
	{
		return stateMachine;
	}

	public List<FestaRankingRewardExData> GetFinalRewardDataList()
	{
		return finalRewardDataList;
	}

	public FestaFinalResultWinFestaSideListController GetWinFestaSideListController()
	{
		return winFestaSideListController;
	}

	public FestaFinalResultFestaSideListController GetFestaSideListController()
	{
		return festaSideListController;
	}

	public FestaFinalResultCircleRankController GetCircleRankController()
	{
		return festaFinalResultCircleRankController;
	}

	public FestaFinalResultAssetController GetAssetController()
	{
		return festaFinalResultAssetController;
	}

	public FestaFinalResultController GetFinalResultController()
	{
		return finalResultController;
	}

	public MusicWindow GetMusicWindow()
	{
		return musicWindow;
	}

	public void SetCanvasVisable(bool visable)
	{
		Main.gameObject.SetActive(visable);
		Sub.gameObject.SetActive(visable);
	}
}
