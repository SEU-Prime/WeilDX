using TMPro;
using UnityEngine;

public class BonusTrackObject : BonusObject
{
	[SerializeField]
	private TextMeshProUGUI _numTrackText;

	[SerializeField]
	private TextMeshProUGUI _numBonusText;

	public void SetTextNumTrack(string text)
	{
		_numTrackText.text = text;
	}

	public void SetTextNumBonus(string text)
	{
		_numBonusText.text = text;
	}
}
