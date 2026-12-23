using UI;
using UnityEngine;

public class KaleidxScopeResultGateController : MonoBehaviour
{
	public enum GateSpriteType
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
	private MultipleImage door00;

	[SerializeField]
	private MultipleImage door01;

	[SerializeField]
	private MultipleImage door02;

	[SerializeField]
	private MultipleImage door03;

	[SerializeField]
	private MultipleImage door04;

	public void ChangeSprite(GateSpriteType gateSpriteType)
	{
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < door00.MultiSprites.Count)
		{
			door00.ChangeSprite((int)gateSpriteType);
		}
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < door01.MultiSprites.Count)
		{
			door01.ChangeSprite((int)gateSpriteType);
		}
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < door02.MultiSprites.Count)
		{
			door02.ChangeSprite((int)gateSpriteType);
		}
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < door03.MultiSprites.Count)
		{
			door03.ChangeSprite((int)gateSpriteType);
		}
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < door04.MultiSprites.Count)
		{
			door04.ChangeSprite((int)gateSpriteType);
		}
	}
}
