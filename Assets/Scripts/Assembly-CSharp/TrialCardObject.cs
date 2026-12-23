using DB;
using Process;
using TMPro;
using UI.DaisyChainList;
using UnityEngine;

public class TrialCardObject : MonoBehaviour
{
	[SerializeField]
	private GameObject _mainCard;

	[SerializeField]
	private GameObject _miniCard;

	[SerializeField]
	private GameObject _mainValidTextObj;

	[SerializeField]
	private GameObject _mainInvalidTextObj;

	[SerializeField]
	private GameObject _miniValidTextObj;

	[SerializeField]
	private GameObject _miniInvalidTextObj;

	[SerializeField]
	[Header("タッチボタン")]
	private GameObject _rightButtonObject;

	[SerializeField]
	private GameObject _leftButtonObject;

	[SerializeField]
	private Animator _rightButtonAnimator;

	[SerializeField]
	private Animator _leftButtonAnimator;

	[SerializeField]
	private CanvasGroup _leftGroup;

	[SerializeField]
	private CanvasGroup _rightGroup;

	[SerializeField]
	private TextMeshProUGUI _disableDetailText;

	[SerializeField]
	private TextMeshProUGUI _mainEnableText;

	[SerializeField]
	private TextMeshProUGUI _mainDisableText;

	[SerializeField]
	private TextMeshProUGUI _miniEnableText;

	[SerializeField]
	private TextMeshProUGUI _miniDisableText;

	private bool _isValid;

	private bool _isPossible;

	public void Initialize(int index)
	{
		_isValid = index > 0;
		_mainValidTextObj.SetActive(_isValid);
		_mainInvalidTextObj.SetActive(!_isValid);
		_miniValidTextObj.SetActive(_isValid);
		_miniInvalidTextObj.SetActive(!_isValid);
		_rightGroup.alpha = 0f;
		_leftGroup.alpha = 0f;
		_mainEnableText.text = CommonMessageID.TrialEnable.GetName();
		_mainDisableText.text = CommonMessageID.TrialDisable.GetName();
		_miniEnableText.text = CommonMessageID.TrialEnable.GetName();
		_miniDisableText.text = CommonMessageID.TrialDisable.GetName();
	}

	public void ViewUpdate(float syncTimer)
	{
	}

	public void ChangeButton(int index, bool isLeftButtonActive, bool isRightButtonActive)
	{
		bool flag = index > 0;
		switch ((MusicSelectProcess.TrialPlayType)index)
		{
		case MusicSelectProcess.TrialPlayType.Basic:
			_mainEnableText.text = CommonMessageID.TrialEnableBasic.GetName();
			_miniEnableText.text = CommonMessageID.TrialEnableBasic.GetName();
			break;
		case MusicSelectProcess.TrialPlayType.Advanced:
			_mainEnableText.text = CommonMessageID.TrialEnableAdvanced.GetName();
			_miniEnableText.text = CommonMessageID.TrialEnableAdvanced.GetName();
			break;
		}
		if (_isValid != flag)
		{
			_isValid = flag;
			_mainValidTextObj.SetActive(_isValid);
			_mainInvalidTextObj.SetActive(!_isValid);
			_miniValidTextObj.SetActive(_isValid);
			_miniInvalidTextObj.SetActive(!_isValid);
			CheckMiniValidTextHide();
		}
		if (isLeftButtonActive)
		{
			SetTrigger(Direction.Left, "In");
			_leftGroup.alpha = 1f;
		}
		if (isRightButtonActive)
		{
			SetTrigger(Direction.Right, "In");
			_rightGroup.alpha = 1f;
		}
	}

	public void PressedButton(Direction direction, bool toOut)
	{
		SetTrigger(direction, "Pressed");
		if (direction == Direction.Right)
		{
			_rightButtonAnimator.SetBool("ToOut", toOut);
		}
		else
		{
			_leftButtonAnimator.SetBool("ToOut", toOut);
		}
	}

	public void SetTrigger(Direction direction, string key)
	{
		switch (direction)
		{
		case Direction.Left:
			_leftButtonAnimator.SetTrigger(key);
			break;
		case Direction.Right:
			_rightButtonAnimator.SetTrigger(key);
			break;
		}
	}

	public void SetImpossibleText(string text)
	{
		_isPossible = text.Length == 0;
		_disableDetailText.text = text;
		CheckMiniValidTextHide();
	}

	public void SetActiveSize(bool isBig)
	{
		if (_isPossible)
		{
			_mainCard.SetActive(isBig);
			_miniCard.SetActive(!isBig);
		}
		else
		{
			_mainCard.SetActive(value: false);
			_miniCard.SetActive(value: true);
		}
	}

	private void CheckMiniValidTextHide()
	{
		if (!_isPossible)
		{
			_miniValidTextObj.SetActive(value: false);
			_miniInvalidTextObj.SetActive(value: false);
		}
	}
}
