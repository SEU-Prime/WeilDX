using System.Collections.Generic;
using UnityEngine;

public class FestaFinalResultFestaSideListController : MonoBehaviour
{
	[SerializeField]
	private List<FestaFinalResultFestaSideController> festaSideControllerList = new List<FestaFinalResultFestaSideController>();

	public void SetFestaSideColor(int index, Color color)
	{
		if (index >= 0 && index < festaSideControllerList.Count)
		{
			festaSideControllerList[index].SetFestaSideColor(color);
		}
	}

	public void SetFestaSideName(int index, string text)
	{
		if (index >= 0 && index < festaSideControllerList.Count)
		{
			festaSideControllerList[index].SetFestaSideName(text);
		}
	}

	public void ChangeRankSprite(int index, FestaFinalResultFestaSideController.RankSpriteType spriteType)
	{
		if (index >= 0 && index < festaSideControllerList.Count)
		{
			festaSideControllerList[index].ChangeRankSprite(spriteType);
		}
	}

	public void SetFestaSideRate(int index, int num)
	{
		if (index >= 0 && index < festaSideControllerList.Count)
		{
			festaSideControllerList[index].SetFestaSideRate(num);
		}
	}

	public void SetWinImageVisable(int index, bool visable)
	{
		if (index >= 0 && index < festaSideControllerList.Count)
		{
			festaSideControllerList[index].SetWinImageVisable(visable);
		}
	}

	public void SetYourTeamVisable(int index, bool visable)
	{
		if (index >= 0 && index < festaSideControllerList.Count)
		{
			festaSideControllerList[index].SetYourTeamVisable(visable);
		}
	}
}
