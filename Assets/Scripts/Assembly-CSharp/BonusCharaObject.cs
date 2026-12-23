using UI;
using UnityEngine;
using UnityEngine.UI;

public class BonusCharaObject : BonusObject
{
	[SerializeField]
	private MultipleImage _multiImageMapBG;

	[SerializeField]
	private Image _charaBaseImage;

	[SerializeField]
	private MultiImage _charaImage;

	[SerializeField]
	private MultipleImage _frameImage;

	[SerializeField]
	private GameObject _maskObject;

	public void SetBGImage(int awakeNum)
	{
		_multiImageMapBG.ChangeSprite(awakeNum);
	}

	public void SetCharaBaseImage(Sprite sprite)
	{
		if (sprite != null)
		{
			_charaBaseImage.sprite = sprite;
		}
	}

	public void SetCharaImage(Sprite sprite)
	{
		if (sprite != null)
		{
			_charaImage.sprite = sprite;
		}
	}

	public void SetFrameImage(int awakeNum)
	{
		_frameImage.ChangeSprite(awakeNum);
	}

	public void SetActiveMask(bool isActive)
	{
		_maskObject.SetActive(isActive);
	}
}
