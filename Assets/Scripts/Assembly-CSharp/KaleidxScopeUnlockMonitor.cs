using IO;
using UnityEngine;

public class KaleidxScopeUnlockMonitor : MonitorBase
{
	[SerializeField]
	private KaleidxScopeUnlockButtonController _buttonController;

	[SerializeField]
	private KaleidxScopeGateListController kaleidxScopeGateListController;

	[SerializeField]
	private KaleidxScopeGateListController kaleidxScopeGateExListController;

	[SerializeField]
	private KaleidxScopePrismListController kaleidxScopePrismListController;

	[SerializeField]
	private CollectionWindow collectionWindow;

	[SerializeField]
	private KaleidxScopeDialogGetFragment dialogGetFragment;

	[SerializeField]
	private GameObject kaleidxScopeTitleObj;

	[SerializeField]
	private KaleidxScopeCenterTitleController kaleidxScopeCenterTitleController;

	[SerializeField]
	private KaleidxScopeDialog kaleidxScopeDialog;

	[SerializeField]
	private GameObject centerTowerObject;

	[SerializeField]
	private GameObject backgroundCover;

	public bool entry { get; private set; }

	public bool firstClear { get; set; }

	public bool skipedWindow { get; set; }

	public bool getMasterKey { get; set; }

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
		}
		else
		{
			_buttonController.Initialize(monIndex);
			firstClear = false;
			skipedWindow = false;
		}
	}

	public override void ViewUpdate()
	{
	}

	public KaleidxScopeGateListController GetGateListController()
	{
		return kaleidxScopeGateListController;
	}

	public KaleidxScopeGateListController GetGateExListController()
	{
		return kaleidxScopeGateExListController;
	}

	public KaleidxScopePrismListController GetPrismListController()
	{
		return kaleidxScopePrismListController;
	}

	public CollectionWindow GetCollectionWindow()
	{
		return collectionWindow;
	}

	public KaleidxScopeUnlockButtonController GetButtonController()
	{
		return _buttonController;
	}

	public KaleidxScopeDialogGetFragment GetDialogGetFragment()
	{
		return dialogGetFragment;
	}

	public GameObject GetKaleidxScopeTitleObject()
	{
		return kaleidxScopeTitleObj;
	}

	public KaleidxScopeCenterTitleController GetCenterTitleController()
	{
		return kaleidxScopeCenterTitleController;
	}

	public KaleidxScopeDialog GetKaleidxScopeDialog()
	{
		return kaleidxScopeDialog;
	}

	public GameObject GetCenterTowerObject()
	{
		return centerTowerObject;
	}

	public GameObject GetBackgroundCover()
	{
		return backgroundCover;
	}
}
