using System;
using System.Collections.Generic;
using DB;
using Manager;
using TMPro;
using UI;
using UnityEngine;

public class TicketDisplay : MonoBehaviour
{
	[Header("▼プログラム制御するオブジェクト▼")]
	[SerializeField]
	private MultipleImage _baseImage;

	[SerializeField]
	private TextMeshProUGUI _ticketNameText;

	[SerializeField]
	private TextMeshProUGUI _ticketInfoText;

	[SerializeField]
	private TicketFeatureListController ticketFeatureListController;

	[Header("注釈用")]
	[SerializeField]
	private TextMeshProUGUI _notesText;

	[Header("イベントチケット用")]
	[SerializeField]
	private TextMeshProUGUI _eventYearText;

	[SerializeField]
	private TextMeshProUGUI _eventMonthDayText;

	[Header("有料チケット用")]
	[SerializeField]
	private TextMeshProUGUI _paidCreditNumText;

	public static readonly Dictionary<TicketKind, CommonMessageID> TicketKindToTicketTitleTable = new Dictionary<TicketKind, CommonMessageID>
	{
		{
			TicketKind.Free,
			CommonMessageID.TicketBigFree
		},
		{
			TicketKind.Paid,
			CommonMessageID.TicketBigPaid01
		},
		{
			TicketKind.Event,
			CommonMessageID.TicketBigEvent
		},
		{
			TicketKind.Link,
			CommonMessageID.TicketBigLink
		},
		{
			TicketKind.ShopWeekly,
			CommonMessageID.TicketBigShopWeekly
		},
		{
			TicketKind.ShopChara,
			CommonMessageID.TicketBigShopChara
		}
	};

	public static readonly Dictionary<TicketKind, CommonMessageID> TicketKindToTicketInfoTable = new Dictionary<TicketKind, CommonMessageID>
	{
		{
			TicketKind.Free,
			CommonMessageID.TicketBigFreeInfo
		},
		{
			TicketKind.Paid,
			CommonMessageID.TicketBigPaidInfo
		},
		{
			TicketKind.Event,
			CommonMessageID.TicketBigEventInfo
		},
		{
			TicketKind.Link,
			CommonMessageID.TicketBigEventInfo
		},
		{
			TicketKind.ShopWeekly,
			CommonMessageID.TicketBigShopWeeklyInfo
		},
		{
			TicketKind.ShopChara,
			CommonMessageID.TicketBigShopCharaInfo
		}
	};

	public static readonly Dictionary<TicketKind, CommonMessageID> TicketKindToConditionsTable = new Dictionary<TicketKind, CommonMessageID>
	{
		{
			TicketKind.Free,
			CommonMessageID.TicketBigFreeConditions
		},
		{
			TicketKind.Link,
			CommonMessageID.TicketBigLinkConditions
		},
		{
			TicketKind.ShopWeekly,
			CommonMessageID.TicketBigShopWeeklyConditions
		},
		{
			TicketKind.ShopChara,
			CommonMessageID.TicketBigShopCharaConditions
		}
	};

	public void Animation(int anim_type)
	{
		switch (anim_type)
		{
		case 1:
			GetComponent<Animator>().Play("In", 0, 0f);
			break;
		case 2:
			GetComponent<Animator>().Play("Out", 0, 0f);
			break;
		}
	}

	public void SetDisuseTicket()
	{
		SetActiveChildren(base.transform, active: false);
		_baseImage.gameObject.SetActive(value: true);
		_baseImage.ChangeSprite(0);
	}

	public void SetTicket(TicketSelectData ticketSelectData)
	{
		TicketKind ticketKind = ticketSelectData.ticketKind;
		int percent;
		switch (ticketKind)
		{
		case TicketKind.Paid:
		case TicketKind.Event:
		case TicketKind.Free:
		case TicketKind.Link:
		case TicketKind.ShopWeekly:
			percent = ticketSelectData.areaPercent;
			break;
		case TicketKind.ShopChara:
			percent = ticketSelectData.charaMagnification;
			break;
		default:
			SetDisuseTicket();
			return;
		}
		string ratioString = GetRatioString(percent);
		ResetActiveObject();
		_baseImage.ChangeSprite((int)ticketSelectData.ticketKind);
		CommonMessageID self = CommonMessageID.TicketBigFree;
		if (TicketKindToTicketTitleTable.ContainsKey(ticketKind))
		{
			self = TicketKindToTicketTitleTable[ticketKind];
		}
		_ticketNameText.text = string.Format(self.GetName(), ratioString);
		CommonMessageID self2 = CommonMessageID.TicketBigFreeInfo;
		if (TicketKindToTicketInfoTable.ContainsKey(ticketKind))
		{
			self2 = TicketKindToTicketInfoTable[ticketKind];
		}
		_ticketInfoText.text = self2.GetName();
		ticketFeatureListController.SetTicketFeatures(ticketSelectData);
		if (TicketKindToConditionsTable.ContainsKey(ticketKind))
		{
			CommonMessageID commonMessageID = CommonMessageID.TicketBigFreeConditions;
			commonMessageID = TicketKindToConditionsTable[ticketKind];
			_notesText.gameObject.SetActive(value: true);
			_notesText.text = commonMessageID.GetName();
		}
		switch (ticketKind)
		{
		case TicketKind.Paid:
		{
			int creditNum = ticketSelectData.creditNum;
			_paidCreditNumText.gameObject.SetActive(value: true);
			_paidCreditNumText.text = $"{creditNum}";
			break;
		}
		case TicketKind.Event:
		{
			DateTime dateTime = TimeManager.GetDateTime(ticketSelectData.expirationUnixTime);
			TimeSpan timeSpan = new TimeSpan(0, 7, 0, 0);
			DateTime dateTime2 = DateTime.Parse((dateTime - timeSpan).ToShortDateString() + " 0:00:00");
			_eventYearText.gameObject.SetActive(value: true);
			_eventMonthDayText.gameObject.SetActive(value: true);
			_eventYearText.text = dateTime2.Year.ToString("0000") + "年";
			_eventMonthDayText.text = dateTime2.Month.ToString("00") + "月" + dateTime2.Day.ToString("00") + "日";
			break;
		}
		}
	}

	private void SetActiveChildren(Transform trs, bool active)
	{
		foreach (Transform tr in trs)
		{
			tr.gameObject.SetActive(active);
			SetActiveChildren(tr.transform, active);
		}
	}

	private void Awake()
	{
	}

	private void ResetActiveObject()
	{
		SetActiveChildren(base.transform, active: true);
		_notesText.gameObject.SetActive(value: false);
		_eventYearText.gameObject.SetActive(value: false);
		_eventMonthDayText.gameObject.SetActive(value: false);
		_paidCreditNumText.gameObject.SetActive(value: false);
	}

	private string GetRatioString(int percent)
	{
		return ((float)percent / 100f).ToString((percent % 100 == 0) ? "" : "F1");
	}
}
