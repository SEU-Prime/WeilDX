using DB;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectionWindow : EventWindowBase
{
	[SerializeField]
	private GameObject _jacketRoot;

	[SerializeField]
	private GameObject _namePlateRoot;

	[SerializeField]
	private GameObject _frameRoot;

	[SerializeField]
	private GameObject _iconRoot;

	[SerializeField]
	private GameObject _titleRoot;

	[SerializeField]
	private GameObject _itemRoot;

	[SerializeField]
	private Image _namePlate;

	[SerializeField]
	private Image _frame;

	[SerializeField]
	private Image _icon;

	[SerializeField]
	private Image _titleBackground;

	[SerializeField]
	private CustomTextScroll _titleTextScroll;

	[SerializeField]
	private TextMeshProUGUI _itemName;

	[SerializeField]
	private TextMeshProUGUI _infoText;

	[SerializeField]
	private TextMeshProUGUI _infoText2;

	private bool _setInfoText;

	private void Awake()
	{
		if (!_setInfoText)
		{
			_infoText.text = CommonMessageID.GetWindowCollection.GetName();
		}
		_infoText2.text = CommonMessageID.LoginBonusPreviewInfo.GetName();
	}

	public void SetNamePlate(Sprite collectSprite, string itemName)
	{
		_jacketRoot.SetActive(value: false);
		_namePlateRoot.SetActive(value: true);
		_frameRoot.SetActive(value: false);
		_iconRoot.SetActive(value: false);
		_titleRoot.SetActive(value: false);
		_itemRoot.SetActive(value: false);
		_namePlate.sprite = collectSprite;
		_itemName.text = itemName;
	}

	public void SetFrame(Sprite collectSprite, string itemName)
	{
		_jacketRoot.SetActive(value: false);
		_namePlateRoot.SetActive(value: false);
		_frameRoot.SetActive(value: true);
		_iconRoot.SetActive(value: false);
		_titleRoot.SetActive(value: false);
		_itemRoot.SetActive(value: false);
		_frame.sprite = collectSprite;
		_itemName.text = itemName;
	}

	public void SetIcon(Sprite collectSprite, string itemName)
	{
		_jacketRoot.SetActive(value: false);
		_namePlateRoot.SetActive(value: false);
		_frameRoot.SetActive(value: false);
		_iconRoot.SetActive(value: true);
		_titleRoot.SetActive(value: false);
		_itemRoot.SetActive(value: false);
		_icon.sprite = collectSprite;
		_itemName.text = itemName;
	}

	public void SetTitle(string itemName)
	{
		_jacketRoot.SetActive(value: false);
		_namePlateRoot.SetActive(value: false);
		_frameRoot.SetActive(value: false);
		_iconRoot.SetActive(value: false);
		_titleRoot.SetActive(value: true);
		_itemRoot.SetActive(value: false);
		_itemName.text = itemName;
	}

	public void SetItem(string itemName)
	{
		_jacketRoot.SetActive(value: false);
		_namePlateRoot.SetActive(value: false);
		_frameRoot.SetActive(value: false);
		_iconRoot.SetActive(value: false);
		_titleRoot.SetActive(value: false);
		_itemRoot.SetActive(value: true);
		_itemName.text = itemName;
	}

	public void SetInfo(string infoText)
	{
		_infoText.text = infoText;
		_setInfoText = true;
	}
}
