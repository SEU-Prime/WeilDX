using System;
using DB;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class CollectionGetCard : MonoBehaviour
{
	public enum CardType
	{
		Blank,
		NamePlate,
		Icon,
		Title,
		Partner,
		Frame,
		Ticket,
		Mile,
		Present
	}

	public enum MileType
	{
		Mission,
		FriendBonus,
		Present
	}

	[Serializable]
	public class MileData
	{
		[SerializeField]
		private GameObject _parent;

		[SerializeField]
		private MultipleImage _mileType;

		[SerializeField]
		private TextMeshProUGUI _rewardNumText;

		public void SetActive(bool isActive)
		{
			_parent.SetActive(isActive);
		}

		public void SetMileType(int type)
		{
			_mileType.ChangeSprite(type);
		}

		public void SetRewardNum(int num)
		{
			_rewardNumText.SetText(num.ToString());
		}
	}

	[SerializeField]
	private MultipleImage _baseImage;

	[SerializeField]
	private RectMask2D _mask;

	[SerializeField]
	private Image _mainImage;

	[SerializeField]
	private GameObject _plateSetObj;

	[SerializeField]
	private Image _frameImage;

	[SerializeField]
	private Image _partnerPresentImage;

	[SerializeField]
	private MultiImage _multiImage;

	[SerializeField]
	private MileData _mileData;

	[SerializeField]
	private TextMeshProUGUI _presentText;

	private Animator _animator;

	private CardType _cardType;

	public bool IsBlank => _cardType == CardType.Blank;

	private void Awake()
	{
		_animator = GetComponent<Animator>();
	}

	public void SetCard(CardType cardType, Sprite sprite)
	{
		_cardType = cardType;
		ChangeBase(_cardType);
		if (_cardType == CardType.NamePlate)
		{
			_multiImage.Image2 = sprite;
			_mainImage.gameObject.SetActive(value: false);
			_frameImage.gameObject.SetActive(value: false);
			_partnerPresentImage.gameObject.SetActive(value: false);
			_mileData.SetActive(isActive: false);
		}
		else if (_cardType == CardType.Frame)
		{
			_frameImage.sprite = sprite;
			_mainImage.gameObject.SetActive(value: false);
			_partnerPresentImage.gameObject.SetActive(value: false);
			_plateSetObj.SetActive(value: false);
			_mileData.SetActive(isActive: false);
		}
		else if (_cardType == CardType.Mile)
		{
			_mainImage.gameObject.SetActive(value: false);
			_plateSetObj.SetActive(value: false);
			_frameImage.gameObject.SetActive(value: false);
			_partnerPresentImage.gameObject.SetActive(value: false);
		}
		else if (_cardType == CardType.Present)
		{
			_mainImage.gameObject.SetActive(value: false);
			_plateSetObj.SetActive(value: false);
			_frameImage.gameObject.SetActive(value: false);
			_mileData.SetActive(isActive: false);
			_partnerPresentImage.gameObject.SetActive(value: true);
			ChangeBase(CardType.Partner);
		}
		else
		{
			_mainImage.sprite = sprite;
			_mainImage.SetNativeSize();
			_plateSetObj.SetActive(value: false);
			_frameImage.gameObject.SetActive(value: false);
			_partnerPresentImage.gameObject.SetActive(value: false);
			_mask.enabled = false;
			_mileData.SetActive(isActive: false);
		}
		_animator.Play("Idle");
	}

	public void SetMileData(int mileType, int rewardNum)
	{
		_mileData.SetMileType(mileType);
		_mileData.SetRewardNum(rewardNum);
	}

	public void SetPresentData(int presentNum)
	{
		_presentText.text = string.Format(CollectionGetID.PresentNumText.GetName(), presentNum);
	}

	public void BlankSet()
	{
		ChangeBase(CardType.Blank);
		_plateSetObj.SetActive(value: false);
		_frameImage.gameObject.SetActive(value: false);
		_mainImage.gameObject.SetActive(value: false);
		_mileData.SetActive(isActive: false);
		_partnerPresentImage.gameObject.SetActive(value: false);
	}

	public void Play()
	{
		_animator.Play("In");
	}

	private void ChangeBase(CardType cardType)
	{
		_baseImage.ChangeSprite((int)cardType);
	}
}
