using TMPro;
using UnityEngine;

public class UtageFixedOptionUnitController : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _optionTitle;

	[SerializeField]
	private TextMeshProUGUI _optionValue;

	public void SetData(string title, string value)
	{
		SetTitle(title);
		SetValue(value);
	}

	public void SetTitle(string text)
	{
		_optionTitle.SetText(text);
	}

	public void SetValue(string text)
	{
		_optionValue.SetText(text);
	}
}
