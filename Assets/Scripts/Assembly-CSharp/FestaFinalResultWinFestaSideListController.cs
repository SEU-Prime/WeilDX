using System.Collections.Generic;
using UnityEngine;

public class FestaFinalResultWinFestaSideListController : MonoBehaviour
{
	[SerializeField]
	private List<FestaFinalResultWinFestaSideController> winFestaSideControllerList = new List<FestaFinalResultWinFestaSideController>();

	public void SetFestaSideColor(int index, Color color)
	{
		if (index >= 0 && index < winFestaSideControllerList.Count)
		{
			winFestaSideControllerList[index].SetFestaSideColor(color);
		}
	}

	public void SetFestaSideName(int index, string text)
	{
		if (index >= 0 && index < winFestaSideControllerList.Count)
		{
			winFestaSideControllerList[index].SetFestaSideName(text);
		}
	}

	public void SetFestaSideVisable(int index, bool visable)
	{
		if (index >= 0 && index < winFestaSideControllerList.Count)
		{
			winFestaSideControllerList[index].gameObject.SetActive(visable);
		}
	}
}
