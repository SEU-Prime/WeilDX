using System;
using DB;
using MAI2.Util;
using Manager;
using TMPro;
using UI;
using UnityEngine;

public class TicketDisplayMini : MonoBehaviour
{
	public enum TicketImageType
	{
		NotUse,
		Free,
		Event,
		Paidx2,
		Paidx3,
		Paidx4,
		Paidx5,
		Paidx6,
		Link,
		ShopWeekly,
		ShopChara
	}

	public enum Percentage
	{
		_x1_5 = 150,
		_x2 = 200,
		_x3 = 300,
		_x4 = 400,
		_x5 = 500,
		_x6 = 600
	}

	[Header("▼プログラム制御するオブジェクト▼")]
	[SerializeField]
	private MultipleImage _baseImage;

	[SerializeField]
	private TextMeshProUGUI _ticketNameText;

	[SerializeField]
	private MultipleImage _ticketImage;

	[SerializeField]
	private TextMeshProUGUI _infoText;

	[Header("有料チケット用")]
	[SerializeField]
	private TextMeshProUGUI _paidCreditNumText;

	[Header("使えません表示")]
	[SerializeField]
	private GameObject _Disable;

	public void SetDisuseTicket()
	{
		SetActiveChildren(base.transform, active: false);
		_baseImage.gameObject.SetActive(value: true);
		_baseImage.ChangeSprite(0);
	}

	public void SetFreeTicket(int num, int areaPercent)
	{
		string ratioString = GetRatioString(areaPercent);
		ResetActiveObject();
		_baseImage.ChangeSprite(3);
		_ticketNameText.text = string.Format(CommonMessageID.TicketMiniFree.GetName(), ratioString);
		_ticketImage.ChangeSprite(1);
		_infoText.text = string.Format(CommonMessageID.TicketMiniFreeConditions.GetName(), num);
		int num2 = 1256433;
		_ticketNameText.color = new Color((float)((num2 >> 16) & 0xFF) / 255f, (float)((num2 >> 8) & 0xFF) / 255f, (float)(num2 & 0xFF) / 255f);
	}

	public void SetEventTicket(long expirationUnixTime)
	{
		int expirationDays = GetExpirationDays(expirationUnixTime);
		SetEventTicket(expirationDays);
	}

	public void SetEventTicket(int days)
	{
		ResetActiveObject();
		_baseImage.ChangeSprite(2);
		_ticketNameText.text = "";
		_ticketImage.ChangeSprite(2);
		_infoText.text = string.Format(CommonMessageID.TicketMiniEventConditions.GetName(), days);
	}

	public void SetPaidTicket(int creditNum, int areaPercent, int festaPointPercent, bool isCenter)
	{
		string ratioString = GetRatioString(areaPercent);
		TicketImageType paidTicketImageType = GetPaidTicketImageType(areaPercent);
		ResetActiveObject();
		ChageSpriteBaseImage(festaPointPercent, isCenter);
		_ticketNameText.text = string.Format(CommonMessageID.TicketMiniPaid01.GetName(), ratioString);
		int num = 13697092;
		_ticketNameText.color = new Color((float)((num >> 16) & 0xFF) / 255f, (float)((num >> 8) & 0xFF) / 255f, (float)(num & 0xFF) / 255f);
		_ticketImage.ChangeSprite((int)paidTicketImageType);
		_infoText.text = "";
		_paidCreditNumText.gameObject.SetActive(value: true);
		_paidCreditNumText.text = creditNum.ToString() ?? "";
	}

	public void SetLinkTicket()
	{
		ResetActiveObject();
		_baseImage.ChangeSprite(4);
		_ticketNameText.text = "";
		_ticketImage.ChangeSprite(8);
		_infoText.text = "";
	}

	public void SetShopWeeklyTicket(int num, int areaPercent)
	{
		string ratioString = GetRatioString(areaPercent);
		ResetActiveObject();
		_baseImage.ChangeSprite(3);
		_ticketNameText.text = string.Format(CommonMessageID.TicketMiniFree.GetName(), ratioString);
		_ticketImage.ChangeSprite(9);
		_infoText.text = string.Format(CommonMessageID.TicketMiniFreeConditions.GetName(), num);
		int num2 = 1256433;
		_ticketNameText.color = new Color((float)((num2 >> 16) & 0xFF) / 255f, (float)((num2 >> 8) & 0xFF) / 255f, (float)(num2 & 0xFF) / 255f);
	}

	public void SetShopCharaTicket(int num, int charaMagnification)
	{
		string ratioString = GetRatioString(charaMagnification);
		ResetActiveObject();
		_baseImage.ChangeSprite(3);
		_ticketNameText.text = string.Format(CommonMessageID.TicketMiniChara.GetName(), ratioString);
		_ticketImage.ChangeSprite(10);
		_infoText.text = string.Format(CommonMessageID.TicketMiniFreeConditions.GetName(), num);
		int num2 = 1256433;
		_ticketNameText.color = new Color((float)((num2 >> 16) & 0xFF) / 255f, (float)((num2 >> 8) & 0xFF) / 255f, (float)(num2 & 0xFF) / 255f);
	}

	public void ChageSpriteBaseImage(int festaPointPercent, bool isCenter)
	{
		bool flag = false;
		if (TicketFeatureController.PercentToTimesTable.ContainsKey(festaPointPercent))
		{
			flag = TicketFeatureController.PercentToTimesTable[festaPointPercent] != TicketFeatureController.TimesSpriteType.Disable;
		}
		if (Singleton<FestaManager>.Instance.isOpenFesta && flag && !isCenter)
		{
			_baseImage.ChangeSprite(5);
		}
		else
		{
			_baseImage.ChangeSprite(1);
		}
	}

	public void DispDisable()
	{
		_Disable.SetActive(value: true);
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
		_paidCreditNumText.gameObject.SetActive(value: false);
		_Disable.SetActive(value: false);
	}

	private string GetRatioString(int percent)
	{
		return ((float)percent / 100f).ToString((percent % 100 == 0) ? "" : "F1");
	}

	private TicketImageType GetPaidTicketImageType(int percent)
	{
		TicketImageType result = TicketImageType.NotUse;
		switch (percent)
		{
		case 200:
			result = TicketImageType.Paidx2;
			break;
		case 300:
			result = TicketImageType.Paidx3;
			break;
		case 400:
			result = TicketImageType.Paidx4;
			break;
		case 500:
			result = TicketImageType.Paidx5;
			break;
		case 600:
			result = TicketImageType.Paidx6;
			break;
		}
		return result;
	}

	private int GetExpirationDays(long expirationUnixTime)
	{
		int num = 0;
		DateTime dateTime = TimeManager.GetDateTime(expirationUnixTime);
		DateTime dateTime2 = TimeManager.GetDateTime(TimeManager.PlayBaseTime);
		TimeSpan timeSpan = dateTime - dateTime2;
		if (timeSpan.Days >= 0)
		{
			bool flag = false;
			bool flag2 = false;
			if (timeSpan.Minutes > 0)
			{
				flag = true;
			}
			if (timeSpan.Hours > 0)
			{
				flag2 = true;
			}
			num = timeSpan.Days;
			if (!flag2 && flag)
			{
				flag2 = true;
			}
			if (flag2)
			{
				num++;
			}
		}
		if (num >= 99)
		{
			num = 99;
		}
		return num;
	}
}
