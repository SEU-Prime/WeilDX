using System.Collections.Generic;
using DB;
using Manager.MaiStudio;
using TMPro;
using UI;
using UnityEngine;

public class FestaPointIconController : MonoBehaviour
{
	public enum IconSpriteType
	{
		MusicClear,
		Rally,
		Daliy,
		Ticket,
		Bonus2P,
		GrayMusicClear,
		GrayRally,
		GrayDaliy,
		GrayTicket,
		GrayBonus2P,
		Max
	}

	public enum TicketSpriteType
	{
		NoTicket,
		Free,
		Event,
		Paid01,
		Paid02,
		Paid03,
		Paid04,
		Paid05,
		Link,
		Free02,
		FreeLvUp01,
		Max
	}

	public enum AnimState
	{
		In,
		Max
	}

	[SerializeField]
	private Animator animator;

	private List<int> animHashList = new List<int>();

	[SerializeField]
	private MultipleImage iconImage;

	[SerializeField]
	private MultipleImage ticketImage;

	[SerializeField]
	private TextMeshProUGUI pointText;

	[SerializeField]
	private TextMeshProUGUI bonusText;

	[SerializeField]
	private GameObject effectObj;

	private void Awake()
	{
		animHashList.Add(AnimDefine.AnimInHash);
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			if (!animator.gameObject.activeSelf)
			{
				animator.gameObject.SetActive(value: true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void ChangeIconSprite(IconSpriteType spriteType)
	{
		if (spriteType >= IconSpriteType.MusicClear && (int)spriteType < iconImage.MultiSprites.Count)
		{
			iconImage.ChangeSprite((int)spriteType);
		}
	}

	public void UpdateTicketShowState(IconSpriteType spriteType)
	{
		if (spriteType == IconSpriteType.Ticket)
		{
			ticketImage.gameObject.SetActive(value: true);
		}
		else
		{
			ticketImage.gameObject.SetActive(value: false);
		}
	}

	public void UpdatePointAndBonusShowState(IconSpriteType spriteType)
	{
		switch (spriteType)
		{
		case IconSpriteType.MusicClear:
		case IconSpriteType.Rally:
		case IconSpriteType.Daliy:
		case IconSpriteType.Bonus2P:
			pointText.gameObject.SetActive(value: true);
			bonusText.gameObject.SetActive(value: false);
			break;
		case IconSpriteType.Ticket:
			pointText.gameObject.SetActive(value: false);
			bonusText.gameObject.SetActive(value: true);
			break;
		default:
			pointText.gameObject.SetActive(value: false);
			bonusText.gameObject.SetActive(value: false);
			break;
		}
	}

	public void ChangeTicketSprite(TicketSpriteType spriteType)
	{
		if (spriteType >= TicketSpriteType.NoTicket && (int)spriteType < ticketImage.MultiSprites.Count)
		{
			ticketImage.ChangeSprite((int)spriteType);
		}
	}

	public void SetPointNum(int num)
	{
		string text = string.Format(CirclefestaID.PointIconNumPoint.GetName(), num.ToString("N0"));
		pointText.SetText(text);
	}

	public void SetBonusNum(int num)
	{
		string text = string.Format(CirclefestaID.PointIconNumBonus.GetName(), num.ToString("N0"));
		bonusText.SetText(text);
	}

	public void SetEffectObjectVisable(bool visable)
	{
		effectObj.SetActive(visable);
	}

	public static TicketSpriteType GetTicketSpriteTypeFromTicketData(TicketData ticketData)
	{
		TicketSpriteType result = TicketSpriteType.NoTicket;
		switch (ticketData.ticketKind.id)
		{
		case 0:
			result = TicketSpriteType.NoTicket;
			break;
		case 1:
			result = ConvertCreditNumToTicketSpriteType(ticketData.creditNum);
			break;
		case 2:
			result = TicketSpriteType.Event;
			break;
		case 3:
			result = TicketSpriteType.Free;
			break;
		case 4:
			result = TicketSpriteType.Link;
			break;
		case 5:
			result = TicketSpriteType.Free02;
			break;
		case 6:
			result = TicketSpriteType.FreeLvUp01;
			break;
		}
		return result;
	}

	private static TicketSpriteType ConvertCreditNumToTicketSpriteType(int creditNum)
	{
		return creditNum switch
		{
			1 => TicketSpriteType.Paid01, 
			2 => TicketSpriteType.Paid02, 
			3 => TicketSpriteType.Paid03, 
			4 => TicketSpriteType.Paid04, 
			5 => TicketSpriteType.Paid05, 
			_ => TicketSpriteType.NoTicket, 
		};
	}
}
