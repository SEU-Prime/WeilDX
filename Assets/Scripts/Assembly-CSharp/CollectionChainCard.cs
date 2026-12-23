using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using UI;
using UI.DaisyChainList;
using UnityEngine;
using UnityEngine.UI;

public class CollectionChainCard : ChainObject
{
	public enum FavoriteType
	{
		OFF,
		ON,
		Dissable
	}

	private static readonly Vector2 DefaultSize = new Vector2(360f, 426f);

	private static readonly Vector2 ShortSize = new Vector2(360f, 366f);

	[SerializeField]
	[Header("Common")]
	private GameObject _originNewIconObj;

	[SerializeField]
	private Transform _newIconTran;

	[SerializeField]
	[Header("カードフレーム")]
	private MultipleImage _cardFrameImage;

	[SerializeField]
	private CollectionTypeParts _typeParts;

	[SerializeField]
	private CollectionParts _collectionParts;

	[SerializeField]
	private CollectionOtherParts _otherParts;

	[SerializeField]
	private CollectionName _collectionName;

	[SerializeField]
	private PartnerGauge _partnerGauge;

	[SerializeField]
	private ShopCard _shopCard;

	[SerializeField]
	private ShopDetail _shopDetail;

	[SerializeField]
	private ShopDisable _shopDisable;

	[SerializeField]
	private Image _netCard;

	[SerializeField]
	private GameObject _favoriteUI;

	[SerializeField]
	private RandomCard _randomUI;

	[SerializeField]
	private Image _partnerRoomCard;

	[SerializeField]
	private GameObject _kldCoverObject;

	[SerializeField]
	[Header("MainCardのみ")]
	protected CanvasGroup _miniCardGroup;

	[SerializeField]
	private RectTransform _mainCardRect;

	[SerializeField]
	protected CanvasGroup _mainCardGroup;

	[SerializeField]
	protected CollectionChainCard _miniCard;

	[SerializeField]
	private GameObject _mainExit;

	[SerializeField]
	private GameObject _miniExit;

	[SerializeField]
	private GameObject _partnerPersentButton;

	[SerializeField]
	private GameObject _partnerPersentButtonDisable;

	private float _syncTimer;

	private GameObject _newIconObj;

	protected override void Awake()
	{
		base.Awake();
		_newIconObj = Object.Instantiate(_originNewIconObj, _newIconTran);
		_otherParts?.SetActiveFavoriteCollection(isActive: false);
		_randomUI.gameObject.SetActive(value: true);
		_randomUI.SetActive(isActive: false);
	}

	public void ResetExitCardIcon(bool isReset = false)
	{
		if (_mainExit != null)
		{
			_mainExit.SetActive(isReset);
		}
		if (_miniCard != null)
		{
			_miniExit.SetActive(isReset);
		}
	}

	public void SetCurrentParts(CollectionGenreID type, string itemName, string acquisitionText, bool isHaveNewCard, bool isSpecial)
	{
		bool isTypeCard = true;
		SetCommonParts(type, itemName, acquisitionText, isHaveNewCard, isSpecial, isTypeCard);
		if (_mainCardRect != null)
		{
			_mainCardRect.sizeDelta = ShortSize;
		}
		_typeParts?.SetParts((int)type);
		if (type == CollectionGenreID.Exit || type == CollectionGenreID.ExitLeft)
		{
			ResetExitCardIcon(isReset: true);
		}
		else
		{
			ResetExitCardIcon();
		}
	}

	public void SetCurrentParts(CollectionGenreID type, string itemName, string acquisitionText, bool isHaveNewCard, bool isSpecial, int monitorID)
	{
		_kldCoverObject.SetActive(value: false);
		if (Singleton<KaleidxScopeManager>.Instance.IsLoseEventWatched(monitorID) && type >= CollectionGenreID.Title && type <= CollectionGenreID.Shop)
		{
			_kldCoverObject.SetActive(value: true);
		}
		SetCurrentParts(type, itemName, acquisitionText, isHaveNewCard, isSpecial);
		if (_miniCard != null)
		{
			_miniCard.GetComponent<CollectionChainCard>().SetCurrentParts(type, itemName, acquisitionText, isHaveNewCard, isSpecial, monitorID);
		}
	}

	public void SetPartsData(CollectionGenreID type, CollectionData data, bool isEquipment, int monitorIndex)
	{
		string nameStr = data.NameStr;
		string normText = data.NormText;
		bool isHave = data.IsHave;
		bool isNew = data.IsNew;
		bool isDisp = data.IsDisp;
		bool flag = !(!isHave && isDisp);
		bool isRandom = data.IsRandom;
		bool isSpecial = false;
		bool isTypeCard = false;
		bool isFavorite = data.IsFavorite;
		data.GetID();
		if (type == CollectionGenreID.Frame)
		{
			FrameData frame = Singleton<DataManager>.Instance.GetFrame(data.GetID());
			if (frame != null && frame.isEffect)
			{
				isSpecial = true;
			}
		}
		SetCommonParts(type, nameStr, normText, isNew, isSpecial, isTypeCard);
		if (_mainCardRect != null)
		{
			_mainCardRect.sizeDelta = (flag ? DefaultSize : ShortSize);
		}
		_otherParts?.SetOtherParts(isHave, flag, isEquipment, isRandom, isSpecial, isFavorite, monitorIndex);
		if (data.IsRandom)
		{
			InitRandomCard(data);
		}
		if (_miniCard != null)
		{
			_miniCard.GetComponent<CollectionChainCard>().SetPartsData(type, data, isEquipment, monitorIndex);
		}
	}

	public void SetActiveChildren(GameObject obj, bool active)
	{
		int childCount = obj.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			obj.transform.GetChild(i).gameObject.SetActive(active);
		}
	}

	public void SetOtherParts(bool isHave, bool isActive, bool isEquipment, bool isRandom, bool isSpecial, int monitorIndex)
	{
		_otherParts?.SetOtherParts(isHave, isActive, isEquipment, isRandom, isSpecial, monitorIndex);
	}

	public void SetGenreName(bool isActive)
	{
		_typeParts?.SetVisible(isActive);
	}

	public void SetGenreNameMiniCard(bool isActive)
	{
		if (_miniCard != null)
		{
			_miniCard.GetComponent<CollectionChainCard>().SetGenreName(isActive);
		}
	}

	private void SetCommonParts(CollectionGenreID type, string itemName, string conditionText, bool isNew, bool isSpecial, bool isTypeCard)
	{
		bool flag = false;
		SetCardFrameSprite(type);
		_collectionParts?.SetVisibleCollectionParts(type, isSpecial);
		SetCollectionNameAndAcquitionCondition(type, itemName, conditionText);
		SetVisibleNewIcon(isNew);
		SetGenreName(isTypeCard);
		flag = !isTypeCard;
		if (isSpecial)
		{
			flag = true;
		}
		_otherParts?.SetVisible(flag);
		_otherParts?.SetVisibleSetIcon(isEquipment: false);
		if (_otherParts != null)
		{
			SetActiveChildren(_otherParts.gameObject, active: false);
		}
	}

	public void SetShopTicketVisable()
	{
		_collectionParts?.SetVisibleTicketParts();
		_miniCard?.SetShopTicketVisable();
	}

	public void SetShopIntimateItemVisable()
	{
		_collectionParts?.SetVisibleIntimateItemParts();
		_miniCard?.SetShopIntimateItemVisable();
	}

	public void SetCardFrameSprite(CollectionGenreID type)
	{
		if (_cardFrameImage != null)
		{
			_cardFrameImage.ChangeSprite((int)type);
		}
	}

	public void SetDetailParts(Texture2D tex, CollectionGenreID type)
	{
		switch (type)
		{
		case CollectionGenreID.ExitLeft:
		case CollectionGenreID.Icon:
		case CollectionGenreID.Exit:
			_collectionParts.SetIconTexture(tex);
			break;
		case CollectionGenreID.Plate:
		{
			Sprite plateSprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), Vector2.zero);
			_collectionParts.SetPlateSprite(plateSprite);
			break;
		}
		case CollectionGenreID.Partner:
			_collectionParts.SetPartnerTexture(tex);
			break;
		case CollectionGenreID.Frame:
			_collectionParts.SetFrameTexture(tex);
			break;
		}
		_miniCard?.SetDetailParts(tex, type);
	}

	public void SetDetailParts(string title, Sprite titleBaseSprite)
	{
		_collectionParts.SetTitle(title, titleBaseSprite);
		_miniCard?.SetDetailParts(title, titleBaseSprite);
	}

	public void SetTicketDetailParts(Texture2D tex)
	{
		_collectionParts.SetTicketTexture(tex);
		_miniCard?.SetTicketDetailParts(tex);
	}

	public void SetIntimateItemDetailParts(int index)
	{
		_collectionParts.SetIntimateItemTexture(index);
		_miniCard?.SetIntimateItemDetailParts(index);
	}

	public void SetDetailPartsPartnerPresent(CollectionProcess.SubSequence subSequence, bool isHave, bool isCopyright, int intimate)
	{
		if (isHave && !isCopyright && subSequence == CollectionProcess.SubSequence.Prtner)
		{
			_partnerGauge.gameObject.SetActive(value: true);
			_partnerGauge.SetIntimateNum(intimate);
			if (_partnerPersentButton != null)
			{
				_partnerPersentButton.SetActive(value: true);
			}
			if (_partnerPersentButtonDisable != null)
			{
				_partnerPersentButtonDisable.SetActive(value: false);
			}
		}
		else if (isHave && isCopyright && subSequence == CollectionProcess.SubSequence.Prtner)
		{
			_partnerGauge.gameObject.SetActive(value: false);
			if (_partnerPersentButton != null)
			{
				_partnerPersentButton.SetActive(value: false);
			}
			if (_partnerPersentButtonDisable != null)
			{
				_partnerPersentButtonDisable.SetActive(value: true);
			}
		}
		else
		{
			_partnerGauge.gameObject.SetActive(value: false);
			if (_partnerPersentButton != null)
			{
				_partnerPersentButton.SetActive(value: false);
			}
			if (_partnerPersentButtonDisable != null)
			{
				_partnerPersentButtonDisable.SetActive(value: false);
			}
		}
		_miniCard?.SetDetailPartsPartnerPresent(subSequence, isHave, isCopyright, intimate);
	}

	private void SetCollectionNameAndAcquitionCondition(CollectionGenreID type, string collectionName, string condition)
	{
		if (_collectionName != null)
		{
			_collectionName.Prepare(type, collectionName, condition);
		}
	}

	private void SetVisibleNewIcon(bool isActive)
	{
		if (_newIconObj != null)
		{
			_newIconObj.gameObject.GetComponent<NewIconObject>().SetView(isActive);
		}
	}

	public override void ViewUpdate(float gameMsecAdd)
	{
		base.ViewUpdate(gameMsecAdd);
		_syncTimer += (float)GameManager.GetGameMSecAdd() / 1000f;
		if (_otherParts.IsActive())
		{
			_otherParts.UpdateView(_syncTimer);
		}
		if (_collectionParts.IsActive())
		{
			_collectionParts.UpdateView(_syncTimer);
		}
		if (_collectionName != null)
		{
			_collectionName.ViewUpdate();
		}
		if (1f < _syncTimer)
		{
			_syncTimer = 0f;
		}
	}

	public void ChangeSize(bool isMainActive)
	{
		if (_miniCard != null)
		{
			_miniCardGroup.alpha = ((!isMainActive) ? 1 : 0);
			_mainCardGroup.alpha = (isMainActive ? 1 : 0);
		}
	}

	public override void OnCenterIn()
	{
		ChangeSize(isMainActive: true);
		ResetPosition();
	}

	public override void OnCenterOut()
	{
		ChangeSize(isMainActive: false);
		ResetPosition();
	}

	private void ResetPosition()
	{
		if (_collectionName != null)
		{
			_collectionName.ResetPosition();
		}
		if (_collectionParts.IsActive())
		{
			_collectionParts.ResetScrollText();
		}
	}

	public void SetVisibleSetIcon(bool isEquipment)
	{
		_otherParts?.SetVisibleSetIcon(isEquipment);
		if (_miniCard != null)
		{
			_miniCard.SetVisibleSetIcon(isEquipment);
		}
	}

	public void SetShopCardVisable(bool visable)
	{
		_shopCard.SetVisable(visable);
		if (_miniCard != null)
		{
			_miniCard.SetShopCardVisable(visable);
		}
	}

	public void SetShopDetailVisable(bool visable)
	{
		_shopDetail.SetVisable(visable);
		if (_miniCard != null)
		{
			_miniCard.SetShopDetailVisable(visable);
		}
	}

	public void SetShopItemDetailTitle(string title)
	{
		_shopDetail.SetTitle(title);
		if (_miniCard != null)
		{
			_miniCard.SetShopItemDetailTitle(title);
		}
	}

	public void SetShopItemDetailPrice(int price)
	{
		_shopDetail.SetPrice(price);
		if (_miniCard != null)
		{
			_miniCard.SetShopItemDetailPrice(price);
		}
	}

	public void SetShopItemDetailRemaining(int remaining)
	{
		_shopDetail.SetRemaining(remaining);
	}

	public void SetShopItemDetailRemainingVisable(bool visable)
	{
		_shopDetail.SetRemainingVisable(visable);
	}

	public void SetNetCardVisable(bool visable)
	{
		_netCard.gameObject.SetActive(visable);
		if (_miniCard != null)
		{
			_miniCard.SetNetCardVisable(visable);
		}
	}

	public void SetPartnerRoomCardVisable(bool visable)
	{
		_partnerRoomCard.gameObject.SetActive(visable);
		if (_miniCard != null)
		{
			_miniCard.SetPartnerRoomCardVisable(visable);
		}
	}

	public void SetFrameImageCardVisable(bool visable)
	{
		_cardFrameImage.gameObject.SetActive(visable);
		if (_miniCard != null)
		{
			_miniCard.SetFrameImageCardVisable(visable);
		}
	}

	public void SetShopItemDisable(bool disable)
	{
		_shopDisable.SetShopDisableVisable(disable);
		if (_miniCard != null)
		{
			_miniCard.SetShopItemDisable(disable);
		}
	}

	public void SetActiveFavoriteCollection(bool isActive)
	{
		_otherParts.SetActiveFavoriteCollection(isActive);
		if (_miniCard != null)
		{
			_miniCard.SetActiveFavoriteCollection(isActive);
		}
	}

	public void InitRandomCard(CollectionData data)
	{
		_randomUI.Initialize(data);
	}

	public void SetActiveRandom(bool isActive)
	{
		_randomUI.SetActive(isActive);
		SetActiveFavoriteCollection(!isActive);
		_collectionParts.SetVisible(!isActive);
		if (_miniCard != null)
		{
			_miniCard.SetActiveRandom(isActive);
		}
	}

	public void UpdateFavoriteCollection(FavoriteType type)
	{
		_otherParts.UpdateFavoriteCollection(type);
		if (_miniCard != null)
		{
			_miniCard.UpdateFavoriteCollection(type);
		}
	}

	public void SetShopDisableText(string text)
	{
		_shopDisable.SetShopDisableText(text);
		if (_miniCard != null)
		{
			_miniCard.SetShopDisableText(text);
		}
	}

	public void SetCollectionNameVisable(bool visable)
	{
		_collectionName.SetVisable(visable);
		if (_miniCard != null)
		{
			_miniCard.SetCollectionNameVisable(visable);
		}
	}
}
