using System;
using System.Collections.Generic;
using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using UI.DaisyChainList;
using UnityEngine;

public class CollectionChainList : DaisyChainList
{
	private const string TITLE_SPRITE_PATH = "Process/Common/Sprites/UpperMonitor/UI_CMN_Shougou_";

	private const int ErrorValue = -999;

	protected ICollectionProcess _process;

	protected AssetManager _assetManager;

	protected int _monitorId;

	private CollectionProcess.SubSequence _currentSequence;

	private CollectionGenreID _currentCollectionType;

	private Dictionary<TrophyRareType, Sprite> _trophyTypeSprites = new Dictionary<TrophyRareType, Sprite>();

	public virtual void AdvancedInitialize(ICollectionProcess process, AssetManager manager, int monitorId)
	{
		_process = process;
		_monitorId = monitorId;
		_assetManager = manager;
		LoadSprite();
	}

	public bool IsCrossBoundary(Direction direction)
	{
		return SpotArray[(int)(4 + direction)] is SeparateChainObject;
	}

	public override void Deploy()
	{
		RemoveAll();
		_currentSequence = _process.CurrentSubSequence(_monitorId);
		_currentCollectionType = _process.CurrentColletionType(_monitorId);
		if (_currentSequence == CollectionProcess.SubSequence.SelectCollectionType || _currentSequence == CollectionProcess.SubSequence.Information)
		{
			DeployOnCollectionType();
		}
		else if (_currentSequence == CollectionProcess.SubSequence.Shop || _currentSequence == CollectionProcess.SubSequence.ShopPartnerGetWindow || _currentSequence == CollectionProcess.SubSequence.ShopPartnerSetDialog)
		{
			DeployOnShop();
		}
		else if (_currentSequence != CollectionProcess.SubSequence.PartnerPresent && _currentSequence != CollectionProcess.SubSequence.PartnerPresentConfirm && _currentSequence != CollectionProcess.SubSequence.PartnerPresentReward)
		{
			DeployOnCollection();
		}
		base.Deploy();
	}

	protected override void Next(int targetIndex, Direction direction)
	{
		if (_currentSequence == CollectionProcess.SubSequence.Icon || _currentSequence == CollectionProcess.SubSequence.Title || _currentSequence == CollectionProcess.SubSequence.NamePlate || _currentSequence == CollectionProcess.SubSequence.Prtner || _currentSequence == CollectionProcess.SubSequence.Frame || _currentSequence == CollectionProcess.SubSequence.Shop)
		{
			NextOnCollection(targetIndex, direction);
		}
		else if (_currentSequence == CollectionProcess.SubSequence.SelectCollectionType || _currentSequence == CollectionProcess.SubSequence.Information)
		{
			NextOnCollectionType(targetIndex, direction);
		}
	}

	public void ChangeEquipmentIcon()
	{
		for (int i = 0; i < 9; i++)
		{
			if (SpotArray[i] != null && SpotArray[i] is CollectionChainCard)
			{
				((CollectionChainCard)SpotArray[i]).SetVisibleSetIcon(i == 4);
			}
		}
	}

	public override void SetScrollCard(bool isVisible)
	{
		if (isVisible)
		{
			CollectionChainCard collectionChainCard = (CollectionChainCard)ScrollChainCard;
			collectionChainCard.ChangeSize(isMainActive: true);
			SetPartnerGauge(_currentSequence, collectionChainCard, 0);
			if (_currentSequence != CollectionProcess.SubSequence.Shop)
			{
				collectionChainCard.SetNetCardVisable(visable: false);
				collectionChainCard.SetPartnerRoomCardVisable(visable: false);
				collectionChainCard.SetFrameImageCardVisable(visable: true);
			}
			SetCollectionData(collectionChainCard, 0);
		}
		base.SetScrollCard(isVisible);
	}

	private void NextOnCollection(int targetIndex, Direction direction)
	{
		int num = 0;
		for (int i = 0; i < 9; i++)
		{
			if (SpotArray[i] is SeparateChainObject)
			{
				if (i < 4 && direction == Direction.Right)
				{
					num++;
				}
				else if (i > 4 && direction == Direction.Left)
				{
					num--;
				}
			}
		}
		int index = ((direction != Direction.Right) ? 8 : 0);
		if (IsBoundary(4 * (int)direction, out var overCount))
		{
			string right = _process.CategoryName(_monitorId, overCount - 1);
			string left = _process.CategoryName(_monitorId, overCount);
			SetSpot(index, GetSeparate(left, right));
		}
		else
		{
			CollectionChainCard chain = GetChain<CollectionChainCard>();
			SetCollectionData(chain, targetIndex + num);
			chain.ChangeSize(isMainActive: false);
			SetSpot(index, chain);
			SetPartnerGauge(_currentSequence, chain, targetIndex + num);
		}
	}

	public void UpdateFavoriteCollection(UserData.Collection collectionType, bool isFavorite)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorId);
		CollectionChainCard.FavoriteType favoriteType = CollectionChainCard.FavoriteType.OFF;
		favoriteType = (isFavorite ? CollectionChainCard.FavoriteType.ON : (userData.IsMaxFavoriteItem(collectionType) ? CollectionChainCard.FavoriteType.Dissable : CollectionChainCard.FavoriteType.OFF));
		((CollectionChainCard)SpotArray[4]).UpdateFavoriteCollection(favoriteType);
	}

	private void NextOnCollectionType(int targetIndex, Direction direction)
	{
		int num = (int)_process.CurrentColletionType(_monitorId);
		int index = ((direction != Direction.Right) ? 8 : 0);
		int num2 = targetIndex + num;
		if (num2 >= 0 && 8 > num2)
		{
			SetCollectionData(null, index, num2);
		}
	}

	private void DeployOnCollection()
	{
		int num = 0;
		int overCount;
		for (int i = 0; i < 4; i++)
		{
			int index = -4 + i;
			if (IsBoundary(index, out overCount))
			{
				num++;
			}
		}
		int num2 = -4 + num;
		int num3 = 0;
		int num4 = 0;
		for (int j = 0; j < 9; j++)
		{
			int num5 = -4 + j;
			CollectionChainCard card = GetCard<CollectionChainCard>(j);
			if (_currentSequence != CollectionProcess.SubSequence.Exit && _currentSequence != CollectionProcess.SubSequence.ExitLeft)
			{
				card.ResetExitCardIcon();
			}
			else
			{
				card.ResetExitCardIcon(isReset: true);
			}
			if (IsBoundary(num5, out overCount))
			{
				string right;
				string left;
				if (num5 > 0)
				{
					right = _process.CategoryName(_monitorId, overCount + 1);
					left = _process.CategoryName(_monitorId, overCount);
				}
				else
				{
					right = _process.CategoryName(_monitorId, overCount - 1);
					left = _process.CategoryName(_monitorId, overCount);
				}
				num3++;
				SetSpot(j, GetSeparate(left, right));
			}
			else
			{
				CollectionChainCard chain = GetChain<CollectionChainCard>();
				SetCollectionData(chain, num2);
				chain.ChangeSize(j == 4);
				chain.SetShopCardVisable(visable: false);
				chain.SetNetCardVisable(visable: false);
				chain.SetPartnerRoomCardVisable(visable: false);
				chain.SetFrameImageCardVisable(visable: true);
				chain.SetShopDetailVisable(visable: false);
				chain.SetCollectionNameVisable(visable: true);
				SetPartnerGauge(_currentSequence, chain, num2);
				SetSpot(j, chain);
				num4++;
				num2++;
			}
		}
	}

	private void DeployOnShop()
	{
		int num = 0;
		int overCount;
		for (int i = 0; i < 4; i++)
		{
			int index = -4 + i;
			if (IsBoundary(index, out overCount))
			{
				num++;
			}
		}
		int num2 = -4 + num;
		int num3 = 0;
		int num4 = 0;
		for (int j = 0; j < 9; j++)
		{
			int num5 = -4 + j;
			CollectionChainCard card = GetCard<CollectionChainCard>(j);
			if (_currentSequence != CollectionProcess.SubSequence.Exit && _currentSequence != CollectionProcess.SubSequence.ExitLeft)
			{
				card.ResetExitCardIcon();
			}
			else
			{
				card.ResetExitCardIcon(isReset: true);
			}
			if (IsBoundary(num5, out overCount))
			{
				string right;
				string left;
				if (num5 > 0)
				{
					right = _process.CategoryName(_monitorId, overCount + 1);
					left = _process.CategoryName(_monitorId, overCount);
				}
				else
				{
					right = _process.CategoryName(_monitorId, overCount - 1);
					left = _process.CategoryName(_monitorId, overCount);
				}
				num3++;
				SetSpot(j, GetSeparate(left, right));
			}
			else
			{
				CollectionChainCard chain = GetChain<CollectionChainCard>();
				SetCollectionData(chain, num2);
				chain.ChangeSize(j == 4);
				SetPartnerGauge(_currentSequence, chain, num2);
				SetSpot(j, chain);
				num4++;
				num2++;
			}
		}
	}

	private void DeployOnCollectionType()
	{
		int num = (int)_process.CurrentColletionType(_monitorId);
		int num2 = num - 4;
		if (num2 < 0)
		{
			num2 = 0;
		}
		int num3 = 4 - num;
		if (num3 < 0)
		{
			num3 = 0;
		}
		for (int i = num3; i < 9; i++)
		{
			SetChainData(num2, i);
			num2++;
			if (num2 >= 8)
			{
				break;
			}
		}
	}

	private void SetChainData(int typeCount, int index)
	{
		if (8 <= typeCount)
		{
			return;
		}
		CollectionChainCard chain = GetChain<CollectionChainCard>();
		CollectionGenreID collectionGenreID = CollectionGenreID.End;
		string text = "";
		bool isHaveNewCard = false;
		string acquisitionText = "";
		CollectionData collectionData = null;
		bool flag = false;
		if (chain != null)
		{
			chain.ResetExitCardIcon();
		}
		chain.SetShopItemDisable(disable: false);
		chain.SetActiveRandom(isActive: false);
		switch (typeCount)
		{
		case 1:
		{
			collectionGenreID = CollectionGenreID.Title;
			int equipTitleID = Singleton<UserDataManager>.Instance.GetUserData(_monitorId).Detail.EquipTitleID;
			collectionData = _process.GetTitleById(_monitorId, equipTitleID);
			if (collectionData != null)
			{
				text = collectionData.NameStr;
				acquisitionText = collectionData.NormText;
				isHaveNewCard = _process.IsHaveNewTitle(_monitorId);
				Sprite titleBaseSprite = _trophyTypeSprites[collectionData.TrophyRareType];
				chain.SetDetailParts(text, titleBaseSprite);
				chain.SetShopCardVisable(visable: false);
				chain.SetNetCardVisable(visable: false);
				chain.SetPartnerRoomCardVisable(visable: false);
				chain.SetFrameImageCardVisable(visable: true);
				chain.SetShopDetailVisable(visable: false);
				chain.SetCollectionNameVisable(visable: true);
				SetPartnerGauge(_currentSequence, chain, equipTitleID);
			}
			break;
		}
		case 2:
		{
			collectionGenreID = CollectionGenreID.Icon;
			int equipIconID = Singleton<UserDataManager>.Instance.GetUserData(_monitorId).Detail.EquipIconID;
			collectionData = _process.GetIconById(_monitorId, equipIconID);
			if (collectionData != null)
			{
				text = collectionData.NameStr;
				acquisitionText = collectionData.NormText;
				isHaveNewCard = _process.IsHaveNewIcon(_monitorId);
				Texture2D iconTexture2D = _assetManager.GetIconTexture2D(_monitorId, collectionData.GetID());
				chain.SetDetailParts(iconTexture2D, collectionGenreID);
				chain.SetShopCardVisable(visable: false);
				chain.SetNetCardVisable(visable: false);
				chain.SetPartnerRoomCardVisable(visable: false);
				chain.SetFrameImageCardVisable(visable: true);
				chain.SetShopDetailVisable(visable: false);
				chain.SetCollectionNameVisable(visable: true);
				SetPartnerGauge(_currentSequence, chain, equipIconID);
			}
			break;
		}
		case 3:
		{
			collectionGenreID = CollectionGenreID.Plate;
			int equipPlateID = Singleton<UserDataManager>.Instance.GetUserData(_monitorId).Detail.EquipPlateID;
			collectionData = _process.GetPlateById(_monitorId, equipPlateID);
			if (collectionData != null)
			{
				text = collectionData.NameStr;
				acquisitionText = collectionData.NormText;
				isHaveNewCard = _process.IsHaveNewNamePlate(_monitorId);
				Texture2D plateTexture2D = _assetManager.GetPlateTexture2D(collectionData.GetID());
				chain.SetDetailParts(plateTexture2D, collectionGenreID);
				chain.SetShopCardVisable(visable: false);
				chain.SetNetCardVisable(visable: false);
				chain.SetPartnerRoomCardVisable(visable: false);
				chain.SetFrameImageCardVisable(visable: true);
				chain.SetShopDetailVisable(visable: false);
				chain.SetCollectionNameVisable(visable: true);
				SetPartnerGauge(_currentSequence, chain, equipPlateID);
			}
			break;
		}
		case 5:
		{
			collectionGenreID = CollectionGenreID.Partner;
			int equipPartnerID = Singleton<UserDataManager>.Instance.GetUserData(_monitorId).Detail.EquipPartnerID;
			collectionData = _process.GetPartnerById(_monitorId, equipPartnerID);
			if (collectionData != null)
			{
				text = collectionData.NameStr;
				acquisitionText = collectionData.NormText;
				isHaveNewCard = _process.IsHaveNewPartner(_monitorId);
				Texture2D partnerTexture2D = _assetManager.GetPartnerTexture2D(collectionData.GetID());
				chain.SetDetailParts(partnerTexture2D, collectionGenreID);
				chain.SetShopCardVisable(visable: false);
				chain.SetNetCardVisable(visable: false);
				chain.SetPartnerRoomCardVisable(visable: false);
				chain.SetFrameImageCardVisable(visable: true);
				chain.SetShopDetailVisable(visable: false);
				chain.SetCollectionNameVisable(visable: true);
				SetPartnerGauge(_currentSequence, chain, equipPartnerID);
			}
			break;
		}
		case 4:
		{
			collectionGenreID = CollectionGenreID.Frame;
			int equipFrameID = Singleton<UserDataManager>.Instance.GetUserData(_monitorId).Detail.EquipFrameID;
			collectionData = _process.GetFrameById(_monitorId, equipFrameID);
			if (collectionData != null)
			{
				text = collectionData.NameStr;
				acquisitionText = collectionData.NormText;
				isHaveNewCard = _process.IsHaveNewFrame(_monitorId);
				Texture2D frameThumbTexture2D = _assetManager.GetFrameThumbTexture2D(collectionData.GetID());
				chain.SetDetailParts(frameThumbTexture2D, collectionGenreID);
				chain.SetShopCardVisable(visable: false);
				chain.SetNetCardVisable(visable: false);
				chain.SetPartnerRoomCardVisable(visable: false);
				chain.SetFrameImageCardVisable(visable: true);
				chain.SetShopDetailVisable(visable: false);
				chain.SetCollectionNameVisable(visable: true);
				SetPartnerGauge(_currentSequence, chain, equipFrameID);
				FrameData frame = Singleton<DataManager>.Instance.GetFrame(collectionData.GetID());
				if (frame != null && frame.isEffect)
				{
					flag = true;
				}
			}
			break;
		}
		case 6:
			collectionGenreID = CollectionGenreID.Shop;
			isHaveNewCard = false;
			chain.SetShopCardVisable(visable: true);
			chain.SetNetCardVisable(visable: false);
			chain.SetPartnerRoomCardVisable(visable: false);
			chain.SetFrameImageCardVisable(visable: true);
			chain.SetShopDetailVisable(visable: false);
			chain.SetCollectionNameVisable(visable: true);
			SetPartnerGauge(_currentSequence, chain, 0);
			break;
		case 7:
		{
			collectionGenreID = CollectionGenreID.Exit;
			text = CollectionGenreID.Exit.GetGenreName();
			acquisitionText = CollectionGenreID.Exit.GetGenreName();
			Texture2D tex2 = Resources.Load<Texture2D>("Process/Collection/Sprites/UI_CLC_Exit");
			chain.SetDetailParts(tex2, collectionGenreID);
			chain.SetShopCardVisable(visable: false);
			chain.SetNetCardVisable(visable: false);
			chain.SetPartnerRoomCardVisable(visable: false);
			chain.SetFrameImageCardVisable(visable: true);
			chain.SetShopDetailVisable(visable: false);
			chain.SetCollectionNameVisable(visable: true);
			SetPartnerGauge(_currentSequence, chain, 0);
			break;
		}
		case 0:
		{
			collectionGenreID = CollectionGenreID.ExitLeft;
			text = CollectionGenreID.ExitLeft.GetGenreName();
			acquisitionText = CollectionGenreID.ExitLeft.GetGenreName();
			Texture2D tex = Resources.Load<Texture2D>("Process/Collection/Sprites/UI_CLC_Exit");
			chain.SetDetailParts(tex, collectionGenreID);
			chain.SetShopCardVisable(visable: false);
			chain.SetNetCardVisable(visable: false);
			chain.SetPartnerRoomCardVisable(visable: false);
			chain.SetFrameImageCardVisable(visable: true);
			chain.SetShopDetailVisable(visable: false);
			chain.SetCollectionNameVisable(visable: true);
			SetPartnerGauge(_currentSequence, chain, 0);
			break;
		}
		}
		chain.SetCurrentParts(collectionGenreID, text, acquisitionText, isHaveNewCard, flag, _monitorId);
		if (flag && collectionData != null)
		{
			bool isEquipment = false;
			bool flag2 = true;
			bool flag3 = false;
			if (collectionGenreID == CollectionGenreID.Frame)
			{
				chain.SetOtherParts(collectionData.IsHave, collectionData.IsHave || !collectionData.IsDisp, isEquipment, collectionData.IsRandom, flag, _monitorId);
				flag3 = true;
			}
			if (flag3)
			{
				chain.SetGenreName(flag2);
				chain.SetGenreNameMiniCard(flag2);
			}
		}
		chain.ChangeSize(index == 4);
		SetSpot(index, chain);
	}

	private void SetPartnerGauge(CollectionProcess.SubSequence subSequence, CollectionChainCard card, int index)
	{
		CollectionData partner = _process.GetPartner(_monitorId, index);
		bool isHave = false;
		bool isCopyright = false;
		int intimate = 0;
		if (partner != null)
		{
			isHave = partner.IsHave;
			PartnerData partner2 = Singleton<DataManager>.Instance.GetPartner(partner.ID);
			_process.HasPartnerClosenessData(_monitorId, partner2.GetID(), out var outPartnerClosenessesData);
			if (outPartnerClosenessesData != null)
			{
				intimate = outPartnerClosenessesData.closeness;
			}
			isCopyright = partner2.isCopyright;
		}
		card.SetDetailPartsPartnerPresent(subSequence, isHave, isCopyright, intimate);
	}

	private void SetCollectionData(CollectionChainCard card, int index, int loadIndex = 0)
	{
		CollectionData collectionData = null;
		switch (_currentSequence)
		{
		case CollectionProcess.SubSequence.Title:
			collectionData = _process.GetTitle(_monitorId, index);
			SetTitleData(card, collectionData);
			break;
		case CollectionProcess.SubSequence.Icon:
			collectionData = _process.GetIcon(_monitorId, index);
			SetIconData(card, collectionData);
			break;
		case CollectionProcess.SubSequence.NamePlate:
			collectionData = _process.GetPlate(_monitorId, index);
			SetPlateData(card, collectionData);
			break;
		case CollectionProcess.SubSequence.Prtner:
			collectionData = _process.GetPartner(_monitorId, index);
			SetPartnerData(card, collectionData);
			break;
		case CollectionProcess.SubSequence.Frame:
			collectionData = _process.GetFrame(_monitorId, index);
			SetFrameData(card, collectionData);
			break;
		case CollectionProcess.SubSequence.Shop:
		case CollectionProcess.SubSequence.ShopPartnerGetWindow:
		case CollectionProcess.SubSequence.ShopPartnerSetDialog:
			collectionData = _process.GetShopItem(_monitorId, index);
			SetShopItemData(card, collectionData, _monitorId, index);
			break;
		case CollectionProcess.SubSequence.SelectCollectionType:
		case CollectionProcess.SubSequence.Information:
			SetChainData(loadIndex, index);
			break;
		case CollectionProcess.SubSequence.PartnerPresent:
		case CollectionProcess.SubSequence.PartnerPresentConfirm:
		case CollectionProcess.SubSequence.PartnerPresentReward:
		case CollectionProcess.SubSequence.Exit:
		case CollectionProcess.SubSequence.ExitLeft:
			break;
		}
	}

	private void SetCollectionDataById(CollectionChainCard card, int index, int loadIndex = 0)
	{
		CollectionData collectionData = null;
		switch (_currentSequence)
		{
		case CollectionProcess.SubSequence.Title:
			collectionData = _process.GetTitle(_monitorId, index);
			SetTitleData(card, collectionData);
			break;
		case CollectionProcess.SubSequence.Icon:
			collectionData = _process.GetIcon(_monitorId, index);
			SetIconData(card, collectionData);
			break;
		case CollectionProcess.SubSequence.NamePlate:
			collectionData = _process.GetPlate(_monitorId, index);
			SetPlateData(card, collectionData);
			break;
		case CollectionProcess.SubSequence.Prtner:
			collectionData = _process.GetPartner(_monitorId, index);
			SetPartnerData(card, collectionData);
			break;
		case CollectionProcess.SubSequence.Frame:
			collectionData = _process.GetFrame(_monitorId, index);
			SetFrameData(card, collectionData);
			break;
		case CollectionProcess.SubSequence.SelectCollectionType:
		case CollectionProcess.SubSequence.Information:
			SetChainData(loadIndex, index);
			break;
		}
	}

	private void SetIconData(CollectionChainCard card, CollectionData data)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorId);
		int equipIconID = userData.Detail.EquipIconID;
		if (data != null)
		{
			int iD = data.GetID();
			bool isEquipment = equipIconID == iD;
			bool flag = userData.IsFavorite(UserData.Collection.Icon, iD);
			Texture2D iconTexture2D = _assetManager.GetIconTexture2D(_monitorId, data.GetID());
			if (card != null)
			{
				card.SetShopCardVisable(visable: false);
				card.SetShopDetailVisable(visable: false);
				card.SetCollectionNameVisable(visable: true);
				card.SetShopItemDisable(disable: false);
				card.SetActiveRandom(data.IsRandom);
				card.SetActiveFavoriteCollection(data.IsHave && !data.IsRandom && data.ID != 10);
				CollectionChainCard.FavoriteType favoriteType = CollectionChainCard.FavoriteType.OFF;
				favoriteType = (flag ? CollectionChainCard.FavoriteType.ON : (userData.IsMaxFavoriteItem(UserData.Collection.Icon) ? CollectionChainCard.FavoriteType.Dissable : CollectionChainCard.FavoriteType.OFF));
				card.UpdateFavoriteCollection(favoriteType);
				card.SetPartsData(CollectionGenreID.Icon, data, isEquipment, _monitorId);
				card.SetDetailParts(iconTexture2D, CollectionGenreID.Icon);
			}
		}
	}

	private void SetTitleData(CollectionChainCard card, CollectionData data)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorId);
		int equipTitleID = userData.Detail.EquipTitleID;
		if (data != null)
		{
			int iD = data.GetID();
			TrophyRareType trophyRareType = data.TrophyRareType;
			Sprite titleBaseSprite = _trophyTypeSprites[trophyRareType];
			bool isEquipment = equipTitleID == iD;
			string nameStr = data.NameStr;
			bool flag = userData.IsFavorite(UserData.Collection.Title, iD);
			if (card != null)
			{
				card.SetShopCardVisable(visable: false);
				card.SetShopDetailVisable(visable: false);
				card.SetCollectionNameVisable(visable: true);
				card.SetShopItemDisable(disable: false);
				card.SetActiveRandom(data.IsRandom);
				card.SetActiveFavoriteCollection(data.IsHave && !data.IsRandom);
				CollectionChainCard.FavoriteType favoriteType = CollectionChainCard.FavoriteType.OFF;
				favoriteType = (flag ? CollectionChainCard.FavoriteType.ON : (userData.IsMaxFavoriteItem(UserData.Collection.Title) ? CollectionChainCard.FavoriteType.Dissable : CollectionChainCard.FavoriteType.OFF));
				card.UpdateFavoriteCollection(favoriteType);
				card.SetPartsData(CollectionGenreID.Title, data, isEquipment, _monitorId);
				card.SetDetailParts(nameStr, titleBaseSprite);
			}
		}
	}

	private void SetPlateData(CollectionChainCard card, CollectionData data)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorId);
		int equipPlateID = userData.Detail.EquipPlateID;
		if (data != null)
		{
			int iD = data.GetID();
			Texture2D plateTexture2D = _assetManager.GetPlateTexture2D(data.GetID());
			bool isEquipment = equipPlateID == iD;
			bool flag = userData.IsFavorite(UserData.Collection.Plate, iD);
			if (card != null)
			{
				card.SetShopCardVisable(visable: false);
				card.SetShopDetailVisable(visable: false);
				card.SetCollectionNameVisable(visable: true);
				card.SetShopItemDisable(disable: false);
				card.SetActiveRandom(data.IsRandom);
				card.SetActiveFavoriteCollection(data.IsHave && !data.IsRandom);
				CollectionChainCard.FavoriteType favoriteType = CollectionChainCard.FavoriteType.OFF;
				favoriteType = (flag ? CollectionChainCard.FavoriteType.ON : (userData.IsMaxFavoriteItem(UserData.Collection.Plate) ? CollectionChainCard.FavoriteType.Dissable : CollectionChainCard.FavoriteType.OFF));
				card.UpdateFavoriteCollection(favoriteType);
				card.SetPartsData(CollectionGenreID.Plate, data, isEquipment, _monitorId);
				card.SetDetailParts(plateTexture2D, CollectionGenreID.Plate);
			}
		}
	}

	private void SetPartnerData(CollectionChainCard card, CollectionData data)
	{
		int equipPartnerID = Singleton<UserDataManager>.Instance.GetUserData(_monitorId).Detail.EquipPartnerID;
		if (data != null)
		{
			int iD = data.GetID();
			Texture2D partnerTexture2D = _assetManager.GetPartnerTexture2D(data.GetID());
			bool isEquipment = equipPartnerID == iD;
			if (card != null)
			{
				card.SetShopCardVisable(visable: false);
				card.SetShopDetailVisable(visable: false);
				card.SetCollectionNameVisable(visable: true);
				card.SetShopItemDisable(disable: false);
				card.SetActiveRandom(isActive: false);
				card.SetActiveFavoriteCollection(isActive: false);
				card.SetPartsData(CollectionGenreID.Partner, data, isEquipment, _monitorId);
				card.SetDetailParts(partnerTexture2D, CollectionGenreID.Partner);
			}
		}
	}

	private void SetFrameData(CollectionChainCard card, CollectionData data)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorId);
		int equipFrameID = userData.Detail.EquipFrameID;
		if (data != null)
		{
			int iD = data.GetID();
			Texture2D frameThumbTexture2D = _assetManager.GetFrameThumbTexture2D(data.GetID());
			bool isEquipment = equipFrameID == iD;
			bool flag = userData.IsFavorite(UserData.Collection.Frame, iD);
			if (card != null)
			{
				card.SetShopCardVisable(visable: false);
				card.SetShopDetailVisable(visable: false);
				card.SetCollectionNameVisable(visable: true);
				card.SetShopItemDisable(disable: false);
				card.SetActiveRandom(data.IsRandom);
				card.SetActiveFavoriteCollection(data.IsHave && !data.IsRandom);
				CollectionChainCard.FavoriteType favoriteType = CollectionChainCard.FavoriteType.OFF;
				favoriteType = (flag ? CollectionChainCard.FavoriteType.ON : (userData.IsMaxFavoriteItem(UserData.Collection.Frame) ? CollectionChainCard.FavoriteType.Dissable : CollectionChainCard.FavoriteType.OFF));
				card.UpdateFavoriteCollection(favoriteType);
				card.SetPartsData(CollectionGenreID.Frame, data, isEquipment, _monitorId);
				card.SetDetailParts(frameThumbTexture2D, CollectionGenreID.Frame);
			}
		}
	}

	private void SetShopItemData(CollectionChainCard card, CollectionData data, int monitorId, int index)
	{
		if (data == null)
		{
			return;
		}
		int iD = data.GetID();
		card.SetActiveRandom(isActive: false);
		card.SetActiveFavoriteCollection(isActive: false);
		switch (iD)
		{
		case -1:
			card.SetNetCardVisable(visable: true);
			card.SetShopCardVisable(visable: false);
			card.SetShopItemDisable(disable: false);
			card.SetPartnerRoomCardVisable(visable: false);
			card.SetFrameImageCardVisable(visable: false);
			card.SetPartsData(CollectionGenreID.Shop, data, isEquipment: false, _monitorId);
			return;
		case -2:
			card.SetPartnerRoomCardVisable(visable: true);
			card.SetShopCardVisable(visable: false);
			card.SetShopItemDisable(disable: false);
			card.SetNetCardVisable(visable: false);
			card.SetFrameImageCardVisable(visable: false);
			card.SetPartsData(CollectionGenreID.Shop, data, isEquipment: false, _monitorId);
			return;
		}
		card.SetNetCardVisable(visable: false);
		card.SetPartnerRoomCardVisable(visable: false);
		card.SetFrameImageCardVisable(visable: true);
		CollectionProcess.CannotBuyItemReason cannotBuyItemReason = CollectionProcess.CannotBuyItemReason.None;
		bool flag = _process.CanBuyItem(monitorId, index, out cannotBuyItemReason);
		card.SetShopItemDisable(!flag);
		switch (cannotBuyItemReason)
		{
		case CollectionProcess.CannotBuyItemReason.NotEnoughMaiMaile:
			card.SetShopDisableText(CommonMessageID.ShopNotEnoughMaiMaile.GetName());
			break;
		case CollectionProcess.CannotBuyItemReason.ZeroItemStock:
			card.SetShopDisableText(CommonMessageID.ShopZeroItemStock.GetName());
			break;
		case CollectionProcess.CannotBuyItemReason.UserMaxStock:
			card.SetShopDisableText(CommonMessageID.ShopUserMaxStock.GetName());
			break;
		}
		ShopItemData shopItem = Singleton<DataManager>.Instance.GetShopItem(iD);
		int itemId = shopItem.itemId;
		Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		switch (data.Genre.id)
		{
		case 1:
		{
			TicketData ticket = Singleton<DataManager>.Instance.GetTicket(itemId);
			Texture2D ticketDetailParts = Resources.Load<Sprite>("Common/Sprites/Ticket/" + ticket.filename)?.texture;
			if (card != null)
			{
				card.SetShopCardVisable(visable: false);
				card.SetShopDetailVisable(visable: true);
				card.SetCollectionNameVisable(visable: false);
				card.SetPartsData(CollectionGenreID.Shop, data, isEquipment: false, _monitorId);
				card.SetTicketDetailParts(ticketDetailParts);
				card.SetShopItemDetailTitle(shopItem.name.str);
				card.SetShopItemDetailPrice(shopItem.itemCost);
				int userItemStock2 = _process.GetUserItemStock(iD, monitorId);
				card.SetShopItemDetailRemaining(userItemStock2);
				card.SetShopItemDetailRemainingVisable(shopItem.stockVisable);
				card.SetShopTicketVisable();
			}
			break;
		}
		case 2:
		{
			Texture2D partnerTexture2D = _assetManager.GetPartnerTexture2D(itemId);
			if (card != null)
			{
				card.SetShopCardVisable(visable: false);
				card.SetShopDetailVisable(visable: true);
				card.SetCollectionNameVisable(visable: false);
				card.SetPartsData(CollectionGenreID.Partner, data, isEquipment: false, _monitorId);
				card.SetDetailParts(partnerTexture2D, CollectionGenreID.Partner);
				card.SetShopItemDetailTitle(shopItem.name.str);
				card.SetShopItemDetailPrice(shopItem.itemCost);
				int userItemStock4 = _process.GetUserItemStock(iD, monitorId);
				card.SetShopItemDetailRemaining(userItemStock4);
				card.SetShopItemDetailRemainingVisable(shopItem.stockVisable);
			}
			break;
		}
		case 3:
		{
			Texture2D iconTexture2D = _assetManager.GetIconTexture2D(_monitorId, itemId);
			if (card != null)
			{
				card.SetShopCardVisable(visable: false);
				card.SetShopDetailVisable(visable: true);
				card.SetCollectionNameVisable(visable: false);
				card.SetPartsData(CollectionGenreID.Icon, data, isEquipment: false, _monitorId);
				card.SetDetailParts(iconTexture2D, CollectionGenreID.Icon);
				card.SetShopItemDetailTitle(shopItem.name.str);
				card.SetShopItemDetailPrice(shopItem.itemCost);
				int userItemStock6 = _process.GetUserItemStock(iD, monitorId);
				card.SetShopItemDetailRemaining(userItemStock6);
				card.SetShopItemDetailRemainingVisable(shopItem.stockVisable);
			}
			break;
		}
		case 4:
		{
			Texture2D plateTexture2D = _assetManager.GetPlateTexture2D(itemId);
			if (card != null)
			{
				card.SetShopCardVisable(visable: false);
				card.SetShopDetailVisable(visable: true);
				card.SetCollectionNameVisable(visable: false);
				card.SetPartsData(CollectionGenreID.Plate, data, isEquipment: false, _monitorId);
				card.SetDetailParts(plateTexture2D, CollectionGenreID.Plate);
				card.SetShopItemDetailTitle(shopItem.name.str);
				card.SetShopItemDetailPrice(shopItem.itemCost);
				int userItemStock3 = _process.GetUserItemStock(iD, monitorId);
				card.SetShopItemDetailRemaining(userItemStock3);
				card.SetShopItemDetailRemainingVisable(shopItem.stockVisable);
			}
			break;
		}
		case 5:
		{
			Texture2D frameThumbTexture2D = _assetManager.GetFrameThumbTexture2D(itemId);
			if (card != null)
			{
				card.SetShopCardVisable(visable: false);
				card.SetShopDetailVisable(visable: true);
				card.SetCollectionNameVisable(visable: false);
				card.SetPartsData(CollectionGenreID.Frame, data, isEquipment: false, _monitorId);
				card.SetDetailParts(frameThumbTexture2D, CollectionGenreID.Frame);
				card.SetShopItemDetailTitle(shopItem.name.str);
				card.SetShopItemDetailPrice(shopItem.itemCost);
				int userItemStock7 = _process.GetUserItemStock(iD, monitorId);
				card.SetShopItemDetailRemaining(userItemStock7);
				card.SetShopItemDetailRemainingVisable(shopItem.stockVisable);
			}
			break;
		}
		case 6:
		{
			TrophyRareType trophyRareType = data.TrophyRareType;
			Sprite titleBaseSprite = _trophyTypeSprites[trophyRareType];
			string nameStr = data.NameStr;
			if (card != null)
			{
				card.SetShopCardVisable(visable: false);
				card.SetShopDetailVisable(visable: true);
				card.SetCollectionNameVisable(visable: false);
				card.SetPartsData(CollectionGenreID.Title, data, isEquipment: false, _monitorId);
				card.SetDetailParts(nameStr, titleBaseSprite);
				card.SetShopItemDetailTitle(shopItem.name.str);
				card.SetShopItemDetailPrice(shopItem.itemCost);
				int userItemStock5 = _process.GetUserItemStock(iD, monitorId);
				card.SetShopItemDetailRemaining(userItemStock5);
				card.SetShopItemDetailRemainingVisable(shopItem.stockVisable);
			}
			break;
		}
		case 7:
		{
			if (!(card != null))
			{
				break;
			}
			card.SetShopCardVisable(visable: false);
			card.SetShopDetailVisable(visable: true);
			card.SetCollectionNameVisable(visable: false);
			card.SetPartsData(CollectionGenreID.Partner, data, isEquipment: false, _monitorId);
			int[] array = new int[3] { 1, 10, 100 };
			for (int i = 0; i < array.Length; i++)
			{
				if (shopItem.exchangeNum == array[i])
				{
					card.SetIntimateItemDetailParts(i);
					break;
				}
			}
			card.SetShopItemDetailTitle(shopItem.name.str);
			card.SetShopItemDetailPrice(shopItem.itemCost);
			int userItemStock = _process.GetUserItemStock(iD, monitorId);
			card.SetShopItemDetailRemaining(userItemStock);
			card.SetShopItemDetailRemainingVisable(shopItem.stockVisable);
			card.SetShopIntimateItemVisable();
			break;
		}
		}
	}

	private bool IsBoundary(int index, out int overCount)
	{
		switch (_currentCollectionType)
		{
		case CollectionGenreID.Icon:
			return _process.IsIconBoundary(_monitorId, index, out overCount);
		case CollectionGenreID.Title:
			return _process.IsTitleBoundary(_monitorId, index, out overCount);
		case CollectionGenreID.Plate:
			return _process.IsPlateBoundary(_monitorId, index, out overCount);
		case CollectionGenreID.Partner:
			return _process.IsPartnerBoundary(_monitorId, index, out overCount);
		case CollectionGenreID.Frame:
			return _process.IsFrameBoundary(_monitorId, index, out overCount);
		case CollectionGenreID.Shop:
			return _process.IsShopItemBoundary(_monitorId, index, out overCount);
		default:
			overCount = -999;
			return false;
		}
	}

	private void LoadSprite()
	{
		foreach (TrophyRareType value2 in Enum.GetValues(typeof(TrophyRareType)))
		{
			Sprite value = Resources.Load<Sprite>("Process/Common/Sprites/UpperMonitor/UI_CMN_Shougou_" + value2);
			_trophyTypeSprites[value2] = value;
		}
	}
}
