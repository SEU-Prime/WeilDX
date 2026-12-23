using System.Collections.Generic;
using IO;
using Manager.MaiStudio;
using UnityEngine;

public class KaleidxScopeUnlockKeyMonitor : MonitorBase
{
	[SerializeField]
	private KaleidxScopeUnlockKeyButtonController _buttonController;

	[SerializeField]
	private KaleidxScopeDialog kaleidxScopeDialog;

	public bool entry { get; private set; }

	public List<KaleidxScopeKeyData> getKeyDataList { get; set; } = new List<KaleidxScopeKeyData>();


	public bool showingWindow { get; set; }

	public int showingWindowIndex { get; set; }

	public float timer { get; set; }

	public float windowCoolDownTimer { get; set; }

	public bool canSkip { get; set; }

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
		getKeyDataList.Clear();
		showingWindow = false;
		showingWindowIndex = 0;
		timer = 0f;
		windowCoolDownTimer = 0f;
		canSkip = false;
	}

	public override void ViewUpdate()
	{
	}

	public KaleidxScopeUnlockKeyButtonController GetButtonController()
	{
		return _buttonController;
	}

	public KaleidxScopeDialog GetKaleidxScopeDialog()
	{
		return kaleidxScopeDialog;
	}
}
