using Mai2.Mai2Cue;
using Manager;
using UnityEngine;

public class LogoObj : MonoBehaviour
{
	private int _monitorIndex;

	public void SetMonitorIndex(int index)
	{
		_monitorIndex = index;
	}

	public void SetIsSegaLogoFadeInEnd()
	{
		SoundManager.PlaySE(Cue.SE_SEGA_CI, _monitorIndex);
	}

	public void debug()
	{
		UnityEngine.Debug.Log("アニメーション終了");
	}
}
