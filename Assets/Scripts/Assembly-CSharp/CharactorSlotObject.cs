using TMPro;
using UI;
using UnityEngine;

public class CharactorSlotObject : MonoBehaviour
{
	[SerializeField]
	private bool _isLeader;

	[SerializeField]
	private GameObject _baseSetObj;

	[SerializeField]
	[Tooltip("キャラクター背景")]
	private MultipleImage _baseImage;

	[SerializeField]
	[Tooltip("キャラクターマスク")]
	private GameObject _maskObject;

	[SerializeField]
	[Tooltip("キャラクター画像")]
	private CustomImage _faceImage;

	[SerializeField]
	[Tooltip("フレーム")]
	private MultipleImage _frameImage;

	[SerializeField]
	[Tooltip("レベル数表示")]
	private SpriteCounter _levelText;

	[SerializeField]
	private AwakeIconController _awakeIconController;

	[SerializeField]
	private GameObject _rebornStarObj;

	[SerializeField]
	private TextMeshProUGUI _rebornStarNumText;

	public virtual void SetSlotActive(bool isActive)
	{
		_levelText.gameObject.SetActive(isActive);
	}

	public void SetCurrentSlotCard(bool isSelect)
	{
		_faceImage.color = (isSelect ? Color.gray : Color.white);
	}

	public void SetData(MessageCharactorInfomationData infoData)
	{
		SetLevel(infoData.Level);
		if (!_maskObject.activeSelf)
		{
			_maskObject.SetActive(value: true);
		}
		SetAwakening(infoData.AwakeRate, (int)infoData.Awakening);
		Sprite sprite = Sprite.Create(infoData.Character, new Rect(0f, 0f, infoData.Character.width, infoData.Character.height), new Vector2(0.5f, 0.5f));
		if (!_isLeader)
		{
			_baseImage.ChangeSprite((int)infoData.Awakening);
		}
		_frameImage.ChangeSprite((int)infoData.Awakening);
		_faceImage.sprite = sprite;
		SetReincarnation(infoData.Reincarnation);
		SetVisibleCharacterSet(isActive: true);
	}

	public void SetVisibleCharacterSet(bool isActive)
	{
		_baseSetObj.gameObject.SetActive(isActive);
	}

	private void SetAwakening(float gaugeAmount, int awakeNum)
	{
		_awakeIconController.Prepare(gaugeAmount, awakeNum);
	}

	public void SetLevel(uint level)
	{
		if (_levelText != null)
		{
			_levelText.ChangeText(level.ToString().PadRight(4));
		}
	}

	public virtual void ResetData()
	{
		if (_levelText != null)
		{
			_levelText.ChangeText("0   ");
		}
		_maskObject.SetActive(value: false);
		SetVisibleCharacterSet(isActive: false);
	}

	private void SetReincarnation(uint reincarnationNum)
	{
		_rebornStarObj.SetActive(reincarnationNum != 0);
		_rebornStarNumText.SetText(reincarnationNum.ToString());
	}
}
