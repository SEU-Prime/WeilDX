using IO;
using Manager;
using UnityEngine;

public class KaleidxScopeMonitor : MonitorBase
{
	[SerializeField]
	private KaleidxScopeButtonController _buttonController;

	[SerializeField]
	private KaleidxScopeGateListController kaleidxScopeGateListController;

	[SerializeField]
	private KaleidxScopeGateListController kaleidxScopeGateExListController;

	[SerializeField]
	private KaleidxScopePrismListController kaleidxScopePrismListController;

	[SerializeField]
	private KaleidxScopeDialog kaleidxScopeDialog;

	[SerializeField]
	private KaleidxScopeCourseSelectAnimController kaleidxScopeCourseSelectAnimController;

	[SerializeField]
	private KaleidxScopeCenterTitleController kaleidxScopeCenterTitleController;

	public const int PositionIdDefault = -1;

	public const int InvalidGateId = -1;

	public int selectGatePositionId { get; set; }

	public bool decideGate { get; set; }

	public bool entry { get; private set; }

	public bool isGateEx { get; set; }

	public KaleidxScopeManager.KaleidxScopePhase kaleidxScopePhase { get; set; }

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
		kaleidxScopeGateListController.gameObject.SetActive(value: false);
		kaleidxScopeGateExListController.gameObject.SetActive(value: false);
		selectGatePositionId = -1;
		decideGate = false;
		kaleidxScopePhase = KaleidxScopeManager.KaleidxScopePhase.Normal;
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

	public KaleidxScopeDialog GetDialog()
	{
		return kaleidxScopeDialog;
	}

	public KaleidxScopeButtonController GetButtonController()
	{
		return _buttonController;
	}

	public KaleidxScopeCourseSelectAnimController GetCourseSelectAnimController()
	{
		return kaleidxScopeCourseSelectAnimController;
	}

	public KaleidxScopeCenterTitleController GetCenterTitleController()
	{
		return kaleidxScopeCenterTitleController;
	}
}
