using UnityEngine;
using UnityEngine.UI;

public class BonusMedalObject : BonusObject
{
	[SerializeField]
	private Image _medalImage;

	public void SetMedalImage(Sprite sprite)
	{
		if (sprite != null)
		{
			_medalImage.sprite = sprite;
		}
	}
}
