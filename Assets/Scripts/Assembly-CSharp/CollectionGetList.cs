using System;
using System.Collections.Generic;
using System.Linq;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using UnityEngine;
using UnityEngine.UI;

public class CollectionGetList : MonoBehaviour
{
	private const int MaxOneLineConstraintCount = 5;

	private const int MaxItemNum = 10;

	private const float DelayTime = 0.05f;

	[SerializeField]
	private GameObject _cardObj;

	[SerializeField]
	private Transform _cardRootTran;

	[SerializeField]
	private GridLayoutGroup _layoutGroup;

	[SerializeField]
	private AnimationParts _getMore;

	[SerializeField]
	private Sprite _titleReplaceSp;

	private List<CollectionGetCard> _cardList = new List<CollectionGetCard>();

	private Action _next;

	private bool _isAnimation;

	private int _currentIndex;

	private float _delayCounter;

	private int _monitorIndex;

	private AssetManager _assetManager;

	private bool _isGetMore;

	public bool Prepare(int monitorIndex, AssetManager assetManager)
	{
		_monitorIndex = monitorIndex;
		_assetManager = assetManager;
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
		List<CirclePointRewardExData> circlePointRewardList = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).CirclePointRewardList;
		int num = 0;
		int newMissionAchieveMile = userData.NewMissionAchieveMile;
		if (newMissionAchieveMile > 0)
		{
			AddCard(CollectionGetCard.CardType.Mile, null);
			SetMileData(CollectionGetCard.MileType.Mission, newMissionAchieveMile);
			num++;
		}
		int newFriendBonusMile = userData.NewFriendBonusMile;
		if (newFriendBonusMile > 0)
		{
			AddCard(CollectionGetCard.CardType.Mile, null);
			SetMileData(CollectionGetCard.MileType.FriendBonus, newFriendBonusMile);
			num++;
		}
		int newPresentMile = userData.NewPresentMile;
		if (newPresentMile > 0)
		{
			AddCard(CollectionGetCard.CardType.Mile, null);
			SetMileData(CollectionGetCard.MileType.Present, newPresentMile);
			num++;
		}
		int num2 = 0;
		for (int i = 0; i < userData.NewItemList.Count; i++)
		{
			if (userData.NewItemList[i].itemId == 14)
			{
				num2++;
			}
		}
		if (num2 > 0 && 10 > num)
		{
			AddCard(CollectionGetCard.CardType.Present, null);
			SetPresentData(num2);
			num++;
		}
		List<int> newIconList = userData.NewIconList;
		for (int j = 0; j < newIconList.Count; j++)
		{
			int id = newIconList[j];
			if (!circlePointRewardList.Any((CirclePointRewardExData reward) => reward.rewardType == RewardItemType.Icon && reward.rewardId == id))
			{
				if (10 > num)
				{
					Texture2D iconTexture2D = _assetManager.GetIconTexture2D(_monitorIndex, id);
					Sprite sprite = Sprite.Create(iconTexture2D, new Rect(0f, 0f, iconTexture2D.width, iconTexture2D.height), Vector2.zero);
					AddCard(CollectionGetCard.CardType.Icon, sprite);
				}
				num++;
			}
		}
		List<int> newPlateList = userData.NewPlateList;
		for (int k = 0; k < newPlateList.Count; k++)
		{
			int id2 = newPlateList[k];
			if (!circlePointRewardList.Any((CirclePointRewardExData reward) => reward.rewardType == RewardItemType.Plate && reward.rewardId == id2))
			{
				if (10 > num)
				{
					Texture2D plateTexture2D = _assetManager.GetPlateTexture2D(id2);
					Sprite sprite2 = Sprite.Create(plateTexture2D, new Rect(0f, 0f, plateTexture2D.width, plateTexture2D.height), Vector2.zero);
					AddCard(CollectionGetCard.CardType.NamePlate, sprite2);
				}
				num++;
			}
		}
		List<int> newTitleList = userData.NewTitleList;
		for (int l = 0; l < newTitleList.Count; l++)
		{
			int id3 = newTitleList[l];
			if (!circlePointRewardList.Any((CirclePointRewardExData reward) => reward.rewardType == RewardItemType.Title && reward.rewardId == id3))
			{
				if (10 > num)
				{
					AddCard(CollectionGetCard.CardType.Title, null);
				}
				num++;
			}
		}
		List<int> newPartnerList = userData.NewPartnerList;
		for (int m = 0; m < newPartnerList.Count; m++)
		{
			int id4 = newPartnerList[m];
			if (!circlePointRewardList.Any((CirclePointRewardExData reward) => reward.rewardType == RewardItemType.Partner && reward.rewardId == id4))
			{
				if (10 > num)
				{
					Texture2D partnerTexture2D = _assetManager.GetPartnerTexture2D(id4);
					Sprite sprite3 = Sprite.Create(partnerTexture2D, new Rect(0f, 0f, partnerTexture2D.width, partnerTexture2D.height), Vector2.zero);
					AddCard(CollectionGetCard.CardType.Partner, sprite3);
				}
				num++;
			}
		}
		List<int> newFrameList = userData.NewFrameList;
		for (int n = 0; n < newFrameList.Count; n++)
		{
			int id5 = newFrameList[n];
			if (!circlePointRewardList.Any((CirclePointRewardExData reward) => reward.rewardType == RewardItemType.Frame && reward.rewardId == id5))
			{
				if (10 > num)
				{
					Texture2D frameThumbTexture2D = _assetManager.GetFrameThumbTexture2D(id5);
					Sprite sprite4 = Sprite.Create(frameThumbTexture2D, new Rect(0f, 0f, frameThumbTexture2D.width, frameThumbTexture2D.height), Vector2.zero);
					AddCard(CollectionGetCard.CardType.Frame, sprite4);
				}
				num++;
			}
		}
		List<int> newTicketList = userData.NewTicketList;
		for (int num3 = 0; num3 < newTicketList.Count; num3++)
		{
			int id6 = newTicketList[num3];
			UserItem userItem = userData.TicketList.Find((UserItem t) => t.itemId == id6);
			if (userItem == null || userItem.stock == 0)
			{
				continue;
			}
			if (10 > num)
			{
				Sprite sprite5 = Resources.Load<Sprite>(Singleton<TicketManager>.Instance.GetCollectionFileName(id6));
				if (sprite5 != null)
				{
					Texture2D texture = sprite5.texture;
					Sprite sprite6 = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), Vector2.zero);
					AddCard(CollectionGetCard.CardType.Ticket, sprite6);
				}
			}
			num++;
		}
		_isGetMore = 10 < num;
		int count = _cardList.Count;
		if (5 < count && count <= 10)
		{
			int num4 = 10 - count;
			for (int num5 = 0; num5 < num4; num5++)
			{
				AddCard(CollectionGetCard.CardType.Blank, null);
			}
		}
		SetGridLayoutGroup(_cardList.Count);
		_getMore.Play("Idle");
		return 0 < num;
	}

	public bool PrepareCircleReward(int monitorIndex, List<CirclePointRewardExData> circlePointRewardExDatas)
	{
		_monitorIndex = monitorIndex;
		_assetManager = AssetManager.Instance();
		int num = 0;
		int newCirclePointRewardMile = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).NewCirclePointRewardMile;
		if (newCirclePointRewardMile > 0)
		{
			AddCard(CollectionGetCard.CardType.Mile, null);
			SetMileData(CollectionGetCard.MileType.Present, newCirclePointRewardMile);
			num++;
		}
		int num2 = 0;
		foreach (CirclePointRewardExData circlePointRewardExData in circlePointRewardExDatas)
		{
			if (circlePointRewardExData.rewardType == RewardItemType.Present)
			{
				num2 += circlePointRewardExData.num;
			}
		}
		if (num2 > 0 && num < 10)
		{
			AddCard(CollectionGetCard.CardType.Present, null);
			SetPresentData(num2);
			num++;
		}
		foreach (CirclePointRewardExData circlePointRewardExData2 in circlePointRewardExDatas)
		{
			if (circlePointRewardExData2.rewardType != RewardItemType.MaiMile && circlePointRewardExData2.rewardType != RewardItemType.Present)
			{
				if (num < 10)
				{
					AddCirclePointRewardCard(circlePointRewardExData2);
				}
				num++;
			}
		}
		_isGetMore = num > 10;
		int count = _cardList.Count;
		if (5 < count && count <= 10)
		{
			int num3 = 10 - count;
			for (int i = 0; i < num3; i++)
			{
				AddCard(CollectionGetCard.CardType.Blank, null);
			}
		}
		SetGridLayoutGroup(_cardList.Count);
		_getMore.Play("Idle");
		return num > 0;
	}

	private void AddCirclePointRewardCard(CirclePointRewardExData reward)
	{
		CollectionGetCard.CardType cardType = CollectionGetCard.CardType.Blank;
		int rewardId = reward.rewardId;
		Texture2D texture2D = null;
		Sprite sprite = null;
		switch (reward.rewardType)
		{
		case RewardItemType.Partner:
			cardType = CollectionGetCard.CardType.Partner;
			texture2D = _assetManager.GetPartnerTexture2D(rewardId);
			break;
		case RewardItemType.Character:
			cardType = CollectionGetCard.CardType.Blank;
			break;
		case RewardItemType.Title:
			cardType = CollectionGetCard.CardType.Title;
			break;
		case RewardItemType.Plate:
			cardType = CollectionGetCard.CardType.NamePlate;
			texture2D = _assetManager.GetPlateTexture2D(rewardId);
			break;
		case RewardItemType.Icon:
			cardType = CollectionGetCard.CardType.Icon;
			texture2D = _assetManager.GetIconTexture2D(_monitorIndex, rewardId);
			break;
		case RewardItemType.Frame:
			cardType = CollectionGetCard.CardType.Frame;
			texture2D = _assetManager.GetFrameThumbTexture2D(rewardId);
			break;
		case RewardItemType.Ticket:
		{
			cardType = CollectionGetCard.CardType.Ticket;
			Sprite sprite2 = Resources.Load<Sprite>(Singleton<TicketManager>.Instance.GetCollectionFileName(rewardId));
			if (sprite2 != null)
			{
				texture2D = sprite2.texture;
			}
			break;
		}
		case RewardItemType.MaiMile:
			return;
		case RewardItemType.Present:
			cardType = CollectionGetCard.CardType.Present;
			break;
		case RewardItemType.MusicNew:
			cardType = CollectionGetCard.CardType.Blank;
			break;
		default:
			cardType = CollectionGetCard.CardType.Blank;
			break;
		}
		if (sprite == null && texture2D != null)
		{
			sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
		}
		AddCard(cardType, sprite);
	}

	private void PlayGetMoreAnim()
	{
		if (_isGetMore)
		{
			_getMore.Play("In");
		}
	}

	private void AddCard(CollectionGetCard.CardType type, Sprite sprite)
	{
		CollectionGetCard component = UnityEngine.Object.Instantiate(_cardObj, _cardRootTran).GetComponent<CollectionGetCard>();
		switch (type)
		{
		case CollectionGetCard.CardType.Icon:
			component.SetCard(CollectionGetCard.CardType.Icon, sprite);
			break;
		case CollectionGetCard.CardType.NamePlate:
			component.SetCard(CollectionGetCard.CardType.NamePlate, sprite);
			break;
		case CollectionGetCard.CardType.Title:
			component.SetCard(CollectionGetCard.CardType.Title, _titleReplaceSp);
			break;
		case CollectionGetCard.CardType.Partner:
			component.SetCard(CollectionGetCard.CardType.Partner, sprite);
			break;
		case CollectionGetCard.CardType.Frame:
			component.SetCard(CollectionGetCard.CardType.Frame, sprite);
			break;
		case CollectionGetCard.CardType.Ticket:
			component.SetCard(CollectionGetCard.CardType.Ticket, sprite);
			break;
		case CollectionGetCard.CardType.Blank:
			component.BlankSet();
			break;
		case CollectionGetCard.CardType.Mile:
			component.SetCard(CollectionGetCard.CardType.Mile, sprite);
			break;
		case CollectionGetCard.CardType.Present:
			component.SetCard(CollectionGetCard.CardType.Present, sprite);
			break;
		}
		_cardList.Add(component);
	}

	private void SetMileData(CollectionGetCard.MileType type, int rewardNum)
	{
		_cardList[_cardList.Count - 1].SetMileData((int)type, rewardNum);
	}

	private void SetPresentData(int presentNum)
	{
		_cardList[_cardList.Count - 1].SetPresentData(presentNum);
	}

	public void PrepareAddAnimation(Action next)
	{
		_next = next;
		_isAnimation = true;
		_cardList[_currentIndex].Play();
		_delayCounter = 0f;
		if (!_cardList[_currentIndex].IsBlank)
		{
			SoundManager.PlaySE(Cue.SE_COLLECTION_ALLGET_APPEAR, _monitorIndex);
		}
	}

	public void PlayAddAnimation(float deltaTime)
	{
		if (!_isAnimation)
		{
			return;
		}
		if (0.05f < _delayCounter)
		{
			_delayCounter = 0f;
			_currentIndex++;
			if (10 < _cardList.Count || _cardList.Count <= _currentIndex)
			{
				_isAnimation = false;
				_next?.Invoke();
				PlayGetMoreAnim();
				_next = null;
				return;
			}
			_cardList[_currentIndex].Play();
			if (!_cardList[_currentIndex].IsBlank)
			{
				SoundManager.PlaySE(Cue.SE_COLLECTION_ALLGET_APPEAR, _monitorIndex);
			}
		}
		_delayCounter += deltaTime;
	}

	private void SetGridLayoutGroup(int collectionNum)
	{
		if (collectionNum != 0)
		{
			_layoutGroup.constraintCount = ((5 <= collectionNum) ? 5 : collectionNum);
		}
	}
}
