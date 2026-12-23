using System.Collections.Generic;
using UI;
using UnityEngine;

public class ModeSelectKaleidxScopeIconController : MonoBehaviour
{
	public enum IconType
	{
		None,
		Discover,
		Clear
	}

	public enum SpriteType
	{
		Kaleidx_01,
		Kaleidx_02,
		Kaleidx_03,
		Kaleidx_04,
		Kaleidx_05,
		Kaleidx_06
	}

	[SerializeField]
	private List<GameObject> iconObjectList;

	[SerializeField]
	[Header("マルチプルイメージ")]
	private MultipleImage multipleImageDiscover;

	[SerializeField]
	private MultipleImage multipleImageClear;

	public void SetIconType(IconType type)
	{
		if (type < IconType.None || (int)type >= iconObjectList.Count)
		{
			return;
		}
		for (int i = 0; i < iconObjectList.Count; i++)
		{
			if (i == (int)type)
			{
				iconObjectList[i].SetActive(value: true);
			}
			else
			{
				iconObjectList[i].SetActive(value: false);
			}
		}
	}

	public void SetSpriteType(SpriteType type)
	{
		if (type >= SpriteType.Kaleidx_01 || (int)type < multipleImageDiscover.MultiSprites.Count)
		{
			multipleImageDiscover.ChangeSprite((int)type);
		}
		if (type >= SpriteType.Kaleidx_01 || (int)type < multipleImageClear.MultiSprites.Count)
		{
			multipleImageClear.ChangeSprite((int)type);
		}
	}
}
