using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BonusTicketObject : BonusObject
{
	[SerializeField]
	private Image _ticketImage;

	[SerializeField]
	private TextMeshProUGUI _numBonusText;

	public void SetTicketImage(Sprite sprite)
	{
		if (sprite != null)
		{
			_ticketImage.sprite = sprite;
		}
	}

	public void SetTextNumBonus(string text)
	{
		_numBonusText.text = text;
	}
}
