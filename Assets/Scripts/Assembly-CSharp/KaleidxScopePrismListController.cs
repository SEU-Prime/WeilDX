using System.Collections.Generic;
using UnityEngine;

public class KaleidxScopePrismListController : MonoBehaviour
{
	[SerializeField]
	private List<KaleidxScopePrismController> kaleidxScopePrismControllerList = new List<KaleidxScopePrismController>();

	public void SetPrismSprite(int prismIndex, KaleidxScopePrismController.PrismSpriteType prismSpriteType)
	{
		if (prismIndex >= 0 && prismIndex < kaleidxScopePrismControllerList.Count)
		{
			kaleidxScopePrismControllerList[prismIndex].ChangeSprite(prismSpriteType);
		}
	}

	public void SetPrismAnimation(int prismIndex, KaleidxScopePrismController.AnimState animState)
	{
		if (prismIndex >= 0 && prismIndex < kaleidxScopePrismControllerList.Count)
		{
			kaleidxScopePrismControllerList[prismIndex].PlayAnimation(animState);
		}
	}

	public int GetPrismListLength()
	{
		return kaleidxScopePrismControllerList.Count;
	}

	public void SetPrismControllerInitalizedState(int prismIndex, bool initalized)
	{
		if (prismIndex >= 0 && prismIndex < kaleidxScopePrismControllerList.Count)
		{
			kaleidxScopePrismControllerList[prismIndex].initalized = initalized;
		}
	}

	public bool GetPrismControllerInitalizedState(int prismIndex)
	{
		if (prismIndex < 0 || prismIndex >= kaleidxScopePrismControllerList.Count)
		{
			return true;
		}
		return kaleidxScopePrismControllerList[prismIndex].initalized;
	}
}
