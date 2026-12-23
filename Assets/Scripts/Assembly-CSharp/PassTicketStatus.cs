using Manager;
using Manager.MaiStudio;
using Manager.MaiStudio.CardTypeName;
using Monitor;
using TMPro;
using UI;
using UnityEngine;

public class PassTicketStatus : MonoBehaviour
{
	public enum BaseKind
	{
		Distance,
		TaskMusic,
		Challenge
	}

	public enum TicketKind
	{
		NoUse,
		Free,
		Pay1Credit,
		Pay2Credit,
		Pay3Credit,
		Pay4Credit,
		Pay5Credit,
		Event,
		Link,
		ShopWeekly,
		ShopChara
	}

	public enum PassKind
	{
		NoUse,
		Gold,
		Freedom,
		Omake
	}

	[SerializeField]
	[Header("背景の種類")]
	private MultipleImage _baseKind;

	[SerializeField]
	[Header("チケットの種類")]
	private MultipleImage _ticketKind;

	[SerializeField]
	[Header("パスの種類")]
	private MultipleImage _passKind;

	[SerializeField]
	[Header("残り距離")]
	private TextMeshProUGUI _restDistance;

	[SerializeField]
	[Header("無限ちほーの???")]
	private GameObject _unknownDist;

	[SerializeField]
	[Header("kmテキストのオブジェクト")]
	private GameObject _kmText;

	[SerializeField]
	[Header("距離ストック")]
	private GameObject _mapStock;

	private Animator _mainAnim;

	private bool _isFadeIn;

	public void Initialize()
	{
		base.gameObject.SetActive(value: false);
		_mainAnim = base.gameObject.GetComponent<Animator>();
		RectTransform component = _baseKind.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.sizeDelta.x - 64f, component.sizeDelta.y);
		_passKind.enabled = false;
		_ticketKind.transform.Translate(36f, 0f, 0f);
		_unknownDist.transform.Translate(20f, 0f, 0f);
		_mapStock.transform.Translate(36f, 0f, 0f);
	}

	public void SetTicketData(Manager.TicketKind managerTicketKind, int creditNum, Table cardType, int restDist, MapTreasureType treasureType, bool isInfinity, bool isFreedom, int mapStock)
	{
		TicketKind index = TicketKind.NoUse;
		switch (managerTicketKind)
		{
		case Manager.TicketKind.None:
			index = TicketKind.NoUse;
			break;
		case Manager.TicketKind.Paid:
			switch (creditNum)
			{
			case 1:
				index = TicketKind.Pay1Credit;
				break;
			case 2:
				index = TicketKind.Pay2Credit;
				break;
			case 3:
				index = TicketKind.Pay3Credit;
				break;
			case 4:
				index = TicketKind.Pay4Credit;
				break;
			case 5:
				index = TicketKind.Pay5Credit;
				break;
			}
			break;
		case Manager.TicketKind.Free:
			index = TicketKind.Free;
			break;
		case Manager.TicketKind.Event:
			index = TicketKind.Event;
			break;
		case Manager.TicketKind.Link:
			index = TicketKind.Link;
			break;
		case Manager.TicketKind.ShopWeekly:
			index = TicketKind.ShopWeekly;
			break;
		case Manager.TicketKind.ShopChara:
			index = TicketKind.ShopChara;
			break;
		}
		_ticketKind.ChangeSprite((int)index);
		PassKind index2 = PassKind.NoUse;
		switch (cardType)
		{
		case Table.None:
			index2 = PassKind.NoUse;
			break;
		case Table.GoldPass:
			index2 = PassKind.Gold;
			break;
		case Table.FreedomPass:
			index2 = PassKind.Freedom;
			break;
		case Table.OutOfEffect:
			index2 = PassKind.Omake;
			break;
		}
		_passKind.ChangeSprite((int)index2);
		_restDistance.SetText(restDist.ToString());
		if (isFreedom)
		{
			_restDistance.gameObject.SetActive(value: false);
			_unknownDist.gameObject.SetActive(value: false);
			_kmText.gameObject.SetActive(value: false);
		}
		else if (isInfinity)
		{
			_restDistance.gameObject.SetActive(value: false);
			_unknownDist.gameObject.SetActive(value: true);
			_kmText.gameObject.SetActive(value: true);
		}
		else
		{
			_unknownDist.gameObject.SetActive(value: false);
			BaseKind baseKind = BaseKind.Distance;
			switch (treasureType)
			{
			case MapTreasureType.MapTaskMusic:
				_restDistance.gameObject.SetActive(value: false);
				_kmText.gameObject.SetActive(value: false);
				baseKind = BaseKind.TaskMusic;
				break;
			case MapTreasureType.Challenge:
				_restDistance.gameObject.SetActive(value: false);
				_kmText.gameObject.SetActive(value: false);
				baseKind = BaseKind.Challenge;
				break;
			default:
				_restDistance.gameObject.SetActive(value: true);
				_kmText.gameObject.SetActive(value: true);
				baseKind = BaseKind.Distance;
				break;
			}
			_baseKind.ChangeSprite((int)baseKind);
		}
		if (mapStock == 0)
		{
			_mapStock.SetActive(value: false);
			return;
		}
		_mapStock.SetActive(value: true);
		MapStockController component = _mapStock.GetComponent<MapStockController>();
		component.Init();
		component.SetDownArrowActive(active: true);
		component.SetNumber((uint)mapStock);
	}

	public void FadeIn()
	{
		if (!_isFadeIn)
		{
			_mainAnim.Play("In");
			_mapStock.GetComponent<MapStockController>().SetLoopAnime();
			_isFadeIn = true;
		}
	}

	public void FadeOut()
	{
		if (_isFadeIn)
		{
			_mainAnim.Play("Out");
			_isFadeIn = false;
		}
	}
}
