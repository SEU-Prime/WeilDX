using TMPro;
using UnityEngine;

public class UI_CardSelectObject : MonoBehaviour
{
	[SerializeField]
	private GameObject _stampTextObj;

	[SerializeField]
	private TextMeshProUGUI _stampText;

	[SerializeField]
	private GameObject _charaSelectObj;

	[SerializeField]
	private Animator _charaSelectAnim;

	[SerializeField]
	private TextMeshProUGUI _characterSelectText;

	[SerializeField]
	private CustomTextScroll _scrollBonusItemNameText;

	public void SetActiveStampTextObj(bool isActive)
	{
		_stampTextObj.SetActive(isActive);
	}

	public void SetActiveCharaSelectObj(bool isActive)
	{
		_charaSelectObj.SetActive(isActive);
	}

	public void SetStampText(string text)
	{
		_stampText.text = text;
	}

	public void SetCharacterSelectText(string text)
	{
		_characterSelectText.text = text;
	}

	public void PlayCharaSelectAnim(string stateName, int layer = -1, float normalizedTime = float.NegativeInfinity)
	{
		_charaSelectAnim.Play(stateName, layer, normalizedTime);
	}

	public void InitScrollText(bool isActive, string text)
	{
		_scrollBonusItemNameText.gameObject.SetActive(isActive);
		_scrollBonusItemNameText.SetData(text);
		_scrollBonusItemNameText.ResetPosition();
	}

	public void UpdateScrolltext()
	{
		_scrollBonusItemNameText.ViewUpdate();
	}
}
