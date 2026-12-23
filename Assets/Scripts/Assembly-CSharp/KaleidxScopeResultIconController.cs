using UI;
using UnityEngine;

public class KaleidxScopeResultIconController : MonoBehaviour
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
		Kaleidx_10,
		Kaleidx_11
	}

	[SerializeField]
	private MultipleImage icon;

	public void ChangeSprite(SpriteType spriteType)
	{
		if (spriteType >= SpriteType.Kaleidx_01 && (int)spriteType < icon.MultiSprites.Count)
		{
			icon.ChangeSprite((int)spriteType);
		}
	}
}
