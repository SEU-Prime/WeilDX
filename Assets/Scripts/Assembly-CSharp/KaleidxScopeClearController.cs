using System.Collections.Generic;
using UI;
using UnityEngine;

public class KaleidxScopeClearController : MonoBehaviour
{
	public enum SpriteType
	{
		Kaleidx_01,
		Kaleidx_02,
		Kaleidx_03,
		Kaleidx_04,
		Kaleidx_05,
		Kaleidx_06,
		Kaleidx_07,
		Kaleidx_08,
		Kaleidx_09,
		Kaleidx_10
	}

	[SerializeField]
	private List<ImageColorGroup> circleDotEffList = new List<ImageColorGroup>();

	[SerializeField]
	private MultipleImage areaIcon;

	[SerializeField]
	private ImageColorGroup areaColor;

	[SerializeField]
	private List<MultipleImage> stoneAreaColorList = new List<MultipleImage>();

	public void SetSpriteType(SpriteType spriteType)
	{
		foreach (ImageColorGroup circleDotEff in circleDotEffList)
		{
			circleDotEff.SetColor((int)spriteType);
		}
		if (areaIcon != null && (int)spriteType < areaIcon.MultiSprites.Count)
		{
			areaIcon.ChangeSprite((int)spriteType);
		}
		areaColor?.SetColor((int)spriteType);
		foreach (MultipleImage stoneAreaColor in stoneAreaColorList)
		{
			if ((int)spriteType < stoneAreaColor.MultiSprites.Count)
			{
				stoneAreaColor.ChangeSprite((int)spriteType);
			}
		}
	}
}
