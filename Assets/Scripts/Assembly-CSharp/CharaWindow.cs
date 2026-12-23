using DB;
using TMPro;
using UI;
using UnityEngine;

public class CharaWindow : EventWindowBase
{
	[SerializeField]
	private MultiImage _chara;

	[SerializeField]
	private TextMeshProUGUI _charaName;

	[SerializeField]
	private TextMeshProUGUI _infoText;

	private void Awake()
	{
		_infoText.text = CommonMessageID.GetWindowChara.GetName();
	}

	public void Set(Sprite chara, string charaName)
	{
		_chara.sprite = chara;
		_charaName.text = charaName;
	}
}
