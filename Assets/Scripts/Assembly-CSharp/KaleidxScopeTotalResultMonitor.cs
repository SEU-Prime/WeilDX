using IO;
using Manager;
using UnityEngine;

public class KaleidxScopeTotalResultMonitor : MonitorBase
{
	[SerializeField]
	private KaleidxScopeTotalResultButtonController _buttonController;

	[SerializeField]
	private KaleidxScopeTotalResultController kaleidxScopeTotalResultController;

	[SerializeField]
	private MusicWindow musicWindow;

	public bool entry { get; private set; }

	public bool Skip { get; set; }

	public float skipButtonWaitTime { get; set; }

	public bool unlockMusic { get; set; }

	public KaleidxScopeManager.KaleidxScopePhase kaleidxScopePhase { get; set; }

	public override void Initialize(int monIndex, bool active)
	{
		entry = active;
		skipButtonWaitTime = 0f;
		unlockMusic = false;
		kaleidxScopePhase = KaleidxScopeManager.KaleidxScopePhase.Normal;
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
			Skip = false;
		}
	}

	public override void ViewUpdate()
	{
	}

	public KaleidxScopeTotalResultController GetKaleidxScopeTotalResultController()
	{
		return kaleidxScopeTotalResultController;
	}

	public KaleidxScopeTotalResultButtonController GetButtonController()
	{
		return _buttonController;
	}

	public MusicWindow GetMusicWindow()
	{
		return musicWindow;
	}
}
