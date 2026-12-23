using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using UnityEngine;

public class KaleidxScopeGateListController : MonoBehaviour
{
	[SerializeField]
	private List<KaleidxScopeGateController> kaleidxScopeGateControllerList = new List<KaleidxScopeGateController>();

	public void SetGateVisable(int gateIndex, bool visable)
	{
		if (gateIndex >= 0 && gateIndex < kaleidxScopeGateControllerList.Count)
		{
			kaleidxScopeGateControllerList[gateIndex].gameObject.SetActive(visable);
		}
	}

	public void SetGateSprite(int gateIndex, KaleidxScopeGateController.GateSpriteType gateSpriteType)
	{
		if (gateIndex >= 0 && gateIndex < kaleidxScopeGateControllerList.Count)
		{
			kaleidxScopeGateControllerList[gateIndex].ChangeSprite(gateSpriteType);
		}
	}

	public void SetGateAnimation(int gateIndex, KaleidxScopeGateController.AnimState animState)
	{
		if (gateIndex >= 0 && gateIndex < kaleidxScopeGateControllerList.Count)
		{
			kaleidxScopeGateControllerList[gateIndex].PlayAnimation(animState);
		}
	}

	public int GetGateListLength()
	{
		return kaleidxScopeGateControllerList.Count;
	}

	public void SetGateControllerInitalizedState(int gateIndex, bool initalized)
	{
		if (gateIndex >= 0 && gateIndex < kaleidxScopeGateControllerList.Count)
		{
			kaleidxScopeGateControllerList[gateIndex].initalized = initalized;
		}
	}

	public bool GetGateControllerInitalizedState(int gateIndex)
	{
		if (gateIndex < 0 || gateIndex >= kaleidxScopeGateControllerList.Count)
		{
			return true;
		}
		return kaleidxScopeGateControllerList[gateIndex].initalized;
	}

	public void SetGateBaseType(int gateIndex, KaleidxScopeGateController.BaseType baseType)
	{
		if (gateIndex >= 0 && gateIndex < kaleidxScopeGateControllerList.Count)
		{
			kaleidxScopeGateControllerList[gateIndex].SetBaseType(baseType);
		}
	}

	public void SetGateEffectType(int gateIndex, KaleidxScopeGateController.EffectType effectType)
	{
		if (gateIndex >= 0 && gateIndex < kaleidxScopeGateControllerList.Count)
		{
			kaleidxScopeGateControllerList[gateIndex].SetEffectType(effectType);
		}
	}

	public void SetGateState(int gateIndex, KaleidxScopeGateController.GateState gateState)
	{
		if (gateIndex >= 0 && gateIndex < kaleidxScopeGateControllerList.Count)
		{
			kaleidxScopeGateControllerList[gateIndex].gateState = gateState;
		}
	}

	public KaleidxScopeGateController.GateState GetGateState(int gateIndex)
	{
		if (gateIndex < 0 || gateIndex >= kaleidxScopeGateControllerList.Count)
		{
			return KaleidxScopeGateController.GateState.None;
		}
		return kaleidxScopeGateControllerList[gateIndex].gateState;
	}

	public KaleidxScopeGateController.AnimState GetgateAnimStateFromUserData(int gateId, UserData userData, bool touchUI)
	{
		KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
		if (kaleidxScopeGate == null)
		{
			return KaleidxScopeGateController.AnimState.None;
		}
		if (!Singleton<EventManager>.Instance.IsOpenEvent(kaleidxScopeGate.eventName.id))
		{
			return KaleidxScopeGateController.AnimState.None;
		}
		foreach (UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
		{
			if (userKaleidxScope.gateId != gateId)
			{
				continue;
			}
			KaleidxScopeManager.KaleidxScopePhase userKaleidxScopePhase = Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData);
			GateTypeID gateType = kaleidxScopeGate.gateType;
			switch (userKaleidxScopePhase)
			{
			case KaleidxScopeManager.KaleidxScopePhase.AfterLoseEvent:
				if (gateType == GateTypeID.CenterTower || gateType == GateTypeID.Boss || gateType == GateTypeID.LastBoss)
				{
					return KaleidxScopeGateController.AnimState.None;
				}
				break;
			case KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate:
			case KaleidxScopeManager.KaleidxScopePhase.ClearHopeGate:
				if (gateType == GateTypeID.Boss || gateType == GateTypeID.LastBoss)
				{
					return KaleidxScopeGateController.AnimState.None;
				}
				break;
			case KaleidxScopeManager.KaleidxScopePhase.LastBoss:
				if (gateType == GateTypeID.Boss)
				{
					return KaleidxScopeGateController.AnimState.None;
				}
				break;
			}
			if (!userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound)
			{
				return KaleidxScopeGateController.AnimState.None;
			}
			if (userKaleidxScope.isGateFound && !userKaleidxScope.isKeyFound)
			{
				return KaleidxScopeGateController.AnimState.Close;
			}
			if (userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && !userKaleidxScope.isClear)
			{
				return touchUI ? KaleidxScopeGateController.AnimState.Open : KaleidxScopeGateController.AnimState.OpenNoTouchUI;
			}
			if (userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound && userKaleidxScope.isClear)
			{
				return touchUI ? KaleidxScopeGateController.AnimState.Clear : KaleidxScopeGateController.AnimState.ClearNoTouchUI;
			}
		}
		return KaleidxScopeGateController.AnimState.None;
	}

	public KaleidxScopeGateController.BaseType GetGateBaseTypeFromUserData(int gateId, UserData userData)
	{
		KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
		if (kaleidxScopeGate == null)
		{
			return KaleidxScopeGateController.BaseType.Dummy;
		}
		KaleidxScopeManager.KaleidxScopePhase userKaleidxScopePhase = Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData);
		GateTypeID gateType = kaleidxScopeGate.gateType;
		bool flag = userKaleidxScopePhase == KaleidxScopeManager.KaleidxScopePhase.FoundCenterTower || userKaleidxScopePhase == KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared;
		if (!Singleton<EventManager>.Instance.IsOpenEvent(kaleidxScopeGate.eventName.id))
		{
			return gateType switch
			{
				GateTypeID.Normal => KaleidxScopeGateController.BaseType.Dummy, 
				GateTypeID.CenterTower => KaleidxScopeGateController.BaseType.None, 
				GateTypeID.Boss => KaleidxScopeGateController.BaseType.None, 
				_ => KaleidxScopeGateController.BaseType.Dummy, 
			};
		}
		foreach (UserKaleidxScope userKaleidxScope in userData.userKaleidxScopeList)
		{
			if (userKaleidxScope.gateId != gateId || !userKaleidxScope.isGateFound)
			{
				continue;
			}
			switch (gateType)
			{
			case GateTypeID.Normal:
				return KaleidxScopeGateController.BaseType.Normal;
			case GateTypeID.CenterTower:
				if (flag)
				{
					return KaleidxScopeGateController.BaseType.CenterTowerPositionCenter;
				}
				return KaleidxScopeGateController.BaseType.Normal;
			default:
				return KaleidxScopeGateController.BaseType.Normal;
			}
		}
		return gateType switch
		{
			GateTypeID.Normal => KaleidxScopeGateController.BaseType.Dummy, 
			GateTypeID.CenterTower => KaleidxScopeGateController.BaseType.None, 
			_ => KaleidxScopeGateController.BaseType.Dummy, 
		};
	}

	public KaleidxScopeGateController.EffectType GetEffectTypeFromUserData(int gateId, UserData userData)
	{
		KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
		if (kaleidxScopeGate == null)
		{
			return KaleidxScopeGateController.EffectType.Normal;
		}
		if (kaleidxScopeGate.gateType != GateTypeID.CenterTower)
		{
			return KaleidxScopeGateController.EffectType.Normal;
		}
		return Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData) switch
		{
			KaleidxScopeManager.KaleidxScopePhase.Normal => KaleidxScopeGateController.EffectType.Normal, 
			KaleidxScopeManager.KaleidxScopePhase.FoundCenterTower => KaleidxScopeGateController.EffectType.CenterTowerPositionCenter, 
			KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared => KaleidxScopeGateController.EffectType.Normal, 
			_ => KaleidxScopeGateController.EffectType.Normal, 
		};
	}
}
