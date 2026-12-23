using IO;
using Manager;
using Monitor;
using UnityEngine;

public class KaleidxScopeSelectDifficultyMonitor : MonitorBase
{
	[SerializeField]
	private KaleidxScopeSelectDifficultyButtonController _buttonController;

	[SerializeField]
	private GameObject difficultyControllerPrefab;

	[SerializeField]
	private Transform difficultyControllerParentTransform;

	private DifficultyContoroller difficultyController;

	[SerializeField]
	private GameObject firstInfoPrefab;

	[SerializeField]
	private Transform firstInfoParentTransform;

	private KaleidxScopeFirstInfoController firstInfoController;

	[SerializeField]
	private KaleidxScopeDifficultyGateController centerGateController;

	[SerializeField]
	private KaleidxScopePrismListController kaleidxScopePrismListController;

	[SerializeField]
	private GameObject messageInfoPrefab;

	[SerializeField]
	private Transform messageInfoParentTransform;

	private KaleidxScopeMessageInfoController messageInfoController;

	public bool entry { get; private set; }

	public MusicDifficultyID musicDifficultyID { get; set; }

	public bool skipedInformation { get; set; }

	public bool comfirmedDifficulty { get; set; }

	public override void Initialize(int monIndex, bool active)
	{
		entry = active;
		base.Initialize(monIndex, active);
		if (IsActive())
		{
			MechaManager.LedIf[monIndex].ButtonLedReset();
		}
		if (!active)
		{
			Main.gameObject.SetActive(value: false);
			Sub.gameObject.SetActive(value: false);
			return;
		}
		_buttonController.Initialize(monIndex);
		musicDifficultyID = MusicDifficultyID.Basic;
		skipedInformation = false;
		comfirmedDifficulty = false;
		difficultyController = Object.Instantiate(difficultyControllerPrefab, difficultyControllerParentTransform).GetComponent<DifficultyContoroller>();
		difficultyController.Initialize(monIndex, kaleidoScope: true);
		difficultyController.gameObject.SetActive(value: false);
		firstInfoController = Object.Instantiate(firstInfoPrefab, firstInfoParentTransform).GetComponent<KaleidxScopeFirstInfoController>();
		messageInfoController = Object.Instantiate(messageInfoPrefab, messageInfoParentTransform).GetComponent<KaleidxScopeMessageInfoController>();
	}

	public override void ViewUpdate()
	{
		if (entry)
		{
			difficultyController.ViewUpdate();
		}
	}

	public DifficultyContoroller GetDifficultyController()
	{
		return difficultyController;
	}

	public KaleidxScopeFirstInfoController GetFirstInfoController()
	{
		return firstInfoController;
	}

	public KaleidxScopeSelectDifficultyButtonController GetButtonController()
	{
		return _buttonController;
	}

	public KaleidxScopeDifficultyGateController GetCenterGateController()
	{
		return centerGateController;
	}

	public KaleidxScopeMessageInfoController GetMessageInfoController()
	{
		return messageInfoController;
	}

	public KaleidxScopePrismListController GetPrismListController()
	{
		return kaleidxScopePrismListController;
	}
}
