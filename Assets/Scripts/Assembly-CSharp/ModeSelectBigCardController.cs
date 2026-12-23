using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using TMPro;
using UI;
using UnityEngine;

public class ModeSelectBigCardController : MonoBehaviour
{
	public enum UIType
	{
		Freedom,
		Normal,
		Dani,
		KaleidxScope
	}

	public enum KaleidxModeUIType
	{
		Normal,
		AllClear
	}

	[SerializeField]
	private GameObject commonObject;

	[SerializeField]
	private GameObject kaleidxScopeObject;

	[SerializeField]
	private MultipleImage kaleidxScopeModeImage;

	[SerializeField]
	private TextMeshProUGUI kaleidxScopeCreditText;

	[SerializeField]
	private List<ModeSelectKaleidxScopeIconController> kaleidxScopeIconControllerList;

	[SerializeField]
	private GameObject openFestaObject;

	public void SetUIType(UIType type, UserData userData, bool cursorNormal)
	{
		switch (type)
		{
		case UIType.Freedom:
			commonObject.SetActive(value: true);
			kaleidxScopeObject.SetActive(value: false);
			openFestaObject.SetActive(value: false);
			break;
		case UIType.Normal:
			commonObject.SetActive(value: true);
			kaleidxScopeObject.SetActive(value: false);
			openFestaObject.SetActive(ShowOpenFesta(userData, cursorNormal));
			break;
		case UIType.Dani:
			commonObject.SetActive(value: true);
			kaleidxScopeObject.SetActive(value: false);
			openFestaObject.SetActive(value: false);
			break;
		case UIType.KaleidxScope:
			commonObject.SetActive(value: false);
			kaleidxScopeObject.SetActive(value: true);
			openFestaObject.SetActive(value: false);
			break;
		}
	}

	public void SetUIDetail(UIType type, int credit, UserData userData)
	{
		switch (type)
		{
		case UIType.KaleidxScope:
			SetKaledxScopeDetail(credit, userData);
			break;
		case UIType.Freedom:
		case UIType.Normal:
		case UIType.Dani:
			break;
		}
	}

	private void SetKaledxScopeDetail(int credit, UserData userData)
	{
		kaleidxScopeCreditText.SetText(credit.ToString());
		if (Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData) >= KaleidxScopeManager.KaleidxScopePhase.AllClear)
		{
			kaleidxScopeModeImage.ChangeSprite(1);
		}
		else
		{
			kaleidxScopeModeImage.ChangeSprite(0);
		}
		foreach (ModeSelectKaleidxScopeIconController kaleidxScopeIconController in kaleidxScopeIconControllerList)
		{
			kaleidxScopeIconController.SetIconType(ModeSelectKaleidxScopeIconController.IconType.None);
		}
		foreach (UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
		{
			int gateId = userKaleidxScope.gateId;
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate == null || !Singleton<EventManager>.Instance.IsOpenEvent(kaleidxScopeGate.eventName.id))
			{
				continue;
			}
			int num = ConvertPositionIdToIconControllerListIndex(kaleidxScopeGate.positionIdModeSelect);
			if (num >= 0 && num < kaleidxScopeIconControllerList.Count)
			{
				ModeSelectKaleidxScopeIconController.SpriteType spriteType = ConvertGateIdToSpriteType(gateId);
				ModeSelectKaleidxScopeIconController modeSelectKaleidxScopeIconController = kaleidxScopeIconControllerList[num];
				modeSelectKaleidxScopeIconController.SetSpriteType(spriteType);
				if (!userKaleidxScope.isGateFound || !userKaleidxScope.isKeyFound)
				{
					modeSelectKaleidxScopeIconController.SetIconType(ModeSelectKaleidxScopeIconController.IconType.None);
				}
				else if (!userKaleidxScope.isClear)
				{
					modeSelectKaleidxScopeIconController.SetIconType(ModeSelectKaleidxScopeIconController.IconType.Discover);
				}
				else
				{
					modeSelectKaleidxScopeIconController.SetIconType(ModeSelectKaleidxScopeIconController.IconType.Clear);
				}
			}
		}
	}

	private int ConvertPositionIdToIconControllerListIndex(int positionId)
	{
		return positionId - 1;
	}

	private ModeSelectKaleidxScopeIconController.SpriteType ConvertGateIdToSpriteType(int gateId)
	{
		ModeSelectKaleidxScopeIconController.SpriteType result = ModeSelectKaleidxScopeIconController.SpriteType.Kaleidx_01;
		KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
		if (kaleidxScopeGate != null)
		{
			result = (ModeSelectKaleidxScopeIconController.SpriteType)kaleidxScopeGate.designDataId;
		}
		return result;
	}

	private bool ShowOpenFesta(UserData userData, bool cursorNormal)
	{
		if (!Singleton<FestaManager>.Instance.IsFestaAppearance())
		{
			return false;
		}
		if (userData.IsGuest())
		{
			return false;
		}
		if (userData.IsNewUser())
		{
			return false;
		}
		return cursorNormal;
	}
}
