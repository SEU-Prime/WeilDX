using UI;
using UnityEngine;

public class CollectionOtherParts : MonoBehaviour
{
	[SerializeField]
	[Header("その他のパーツ")]
	private CanvasGroup _canvasGroup;

	[SerializeField]
	private GameObject _lockObj;

	[SerializeField]
	[Header("装備フレーム")]
	private GameObject _setFrameObj;

	[SerializeField]
	[Header("キラ属性")]
	private GameObject _setSpecialObj;

	[SerializeField]
	[Header("お気に入り")]
	private MultipleImage _favoriteButtonImage;

	[SerializeField]
	private GameObject _favoriteUI;

	private StateAnimController _controller;

	private bool _isActive;

	public void SetOtherParts(bool isHave, bool isActive, bool isEquipment, bool isRandom, bool isSpecial, int monitorIndex)
	{
		_isActive = isActive;
		_lockObj.SetActive(!_isActive);
		if (_setFrameObj != null)
		{
			_setFrameObj?.SetActive(_isActive);
		}
		if (_setFrameObj != null && isSpecial)
		{
			_setSpecialObj?.SetActive(value: true);
		}
		else
		{
			_setSpecialObj?.SetActive(value: false);
		}
		if (_favoriteButtonImage != null)
		{
			_favoriteButtonImage.gameObject.transform.parent.gameObject.SetActive(value: false);
		}
		if (_favoriteUI != null)
		{
			_favoriteUI.SetActive(value: false);
		}
		SetVisibleSetIcon(isEquipment);
	}

	public void SetOtherParts(bool isHave, bool isActive, bool isEquipment, bool isRandom, bool isSpecial, bool isFavorite, int monitorIndex)
	{
		_isActive = isActive;
		_lockObj.SetActive(!_isActive);
		if (_setFrameObj != null && isSpecial)
		{
			_setSpecialObj?.SetActive(value: true);
		}
		else
		{
			_setSpecialObj?.SetActive(value: false);
		}
		if (_favoriteButtonImage != null)
		{
			_favoriteButtonImage.gameObject.transform.parent.gameObject.SetActive(value: true);
		}
		if (_favoriteUI != null)
		{
			_favoriteUI.SetActive(isFavorite);
		}
		SetVisibleSetIcon(isEquipment);
	}

	public void UpdateView(float syncTimer)
	{
		_ = _isActive;
	}

	public void SetVisibleSetIcon(bool isEquipment)
	{
		if (_isActive)
		{
			_setFrameObj?.SetActive(isEquipment);
		}
	}

	public bool IsActive()
	{
		return _canvasGroup.alpha != 0f;
	}

	public void SetVisible(bool isVisible)
	{
		_canvasGroup.alpha = (isVisible ? 1 : 0);
	}

	public void SetActiveFavoriteCollection(bool isActive)
	{
		if (_favoriteButtonImage != null)
		{
			_favoriteButtonImage.gameObject.SetActive(isActive);
		}
		if (_favoriteUI != null)
		{
			_favoriteUI.SetActive(isActive);
		}
	}

	public void UpdateFavoriteCollection(CollectionChainCard.FavoriteType type)
	{
		if (_favoriteButtonImage != null)
		{
			_favoriteButtonImage.ChangeSprite((int)type);
		}
		if (_favoriteUI != null)
		{
			_favoriteUI.SetActive(type == CollectionChainCard.FavoriteType.ON);
		}
	}
}
