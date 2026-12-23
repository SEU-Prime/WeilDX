using System.Collections.Generic;
using UnityEngine;

public class FestaPointIconListController : MonoBehaviour
{
	public enum Index
	{
		MusicClear,
		Rally,
		Daliy,
		Bonus2P,
		Ticket,
		Max
	}

	[SerializeField]
	private List<GameObject> festaPointIconObjList;

	[SerializeField]
	private List<FestaPointIconController> festaPointIconList;

	public void PlayAnimation(Index indexType, FestaPointIconController.AnimState state)
	{
		if (indexType >= Index.MusicClear && (int)indexType < festaPointIconList.Count)
		{
			festaPointIconList[(int)indexType].PlayAnimation(state);
		}
	}

	public void ChangeIconSprite(Index indexType, FestaPointIconController.IconSpriteType spriteType)
	{
		if (indexType >= Index.MusicClear && (int)indexType < festaPointIconList.Count)
		{
			festaPointIconList[(int)indexType].ChangeIconSprite(spriteType);
		}
	}

	public void ChangeTicketSprite(Index indexType, FestaPointIconController.TicketSpriteType spriteType)
	{
		if (indexType >= Index.MusicClear && (int)indexType < festaPointIconList.Count)
		{
			festaPointIconList[(int)indexType].ChangeTicketSprite(spriteType);
		}
	}

	public void UpdateTicketShowState(Index indexType, FestaPointIconController.IconSpriteType spriteType)
	{
		if (indexType >= Index.MusicClear && (int)indexType < festaPointIconList.Count)
		{
			festaPointIconList[(int)indexType].UpdateTicketShowState(spriteType);
		}
	}

	public void UpdatePointAndBonusShowState(Index indexType, FestaPointIconController.IconSpriteType spriteType)
	{
		if (indexType >= Index.MusicClear && (int)indexType < festaPointIconList.Count)
		{
			festaPointIconList[(int)indexType].UpdatePointAndBonusShowState(spriteType);
		}
	}

	public void SetPointNum(Index indexType, int num)
	{
		if (indexType >= Index.MusicClear && (int)indexType < festaPointIconList.Count)
		{
			festaPointIconList[(int)indexType].SetPointNum(num);
		}
	}

	public void SetBonusNum(Index indexType, int num)
	{
		if (indexType >= Index.MusicClear && (int)indexType < festaPointIconList.Count)
		{
			festaPointIconList[(int)indexType].SetBonusNum(num);
		}
	}

	public void SetVisable(Index indexType, bool visable)
	{
		if (indexType >= Index.MusicClear && (int)indexType < festaPointIconList.Count)
		{
			festaPointIconObjList[(int)indexType].SetActive(visable);
		}
	}

	public void SetEffectObjectVisable(Index indexType, bool visable)
	{
		if (indexType >= Index.MusicClear && (int)indexType < festaPointIconList.Count)
		{
			festaPointIconList[(int)indexType].SetEffectObjectVisable(visable);
		}
	}
}
