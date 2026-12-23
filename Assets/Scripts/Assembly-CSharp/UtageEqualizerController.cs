using UnityEngine;

public class UtageEqualizerController : MonoBehaviour
{
	[SerializeField]
	private UtageEqualizerUnit[] _utageEqualizerUnits;

	public int _unitLength => _utageEqualizerUnits.Length;

	public void SetVolume(int index, float normalizedValue)
	{
		if (index >= 0 && index < _utageEqualizerUnits.Length)
		{
			_utageEqualizerUnits[index].SetVolume(normalizedValue);
		}
	}

	public void ResetVolume()
	{
		UtageEqualizerUnit[] utageEqualizerUnits = _utageEqualizerUnits;
		for (int i = 0; i < utageEqualizerUnits.Length; i++)
		{
			utageEqualizerUnits[i].ResetVolume();
		}
	}
}
