using UI;
using UnityEngine;

public class KaleidxScopeResultCharaController : MonoBehaviour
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
	private MultipleImage chara;

	[SerializeField]
	private GameObject charaExtraObject;

	public void ChangeSprite(SpriteType spriteType)
	{
		if (spriteType >= SpriteType.Kaleidx_01 && (int)spriteType < chara.MultiSprites.Count)
		{
			chara.gameObject.SetActive(value: true);
			charaExtraObject.SetActive(value: false);
			chara.ChangeSprite((int)spriteType);
		}
		if (spriteType == SpriteType.Kaleidx_06)
		{
			chara.gameObject.SetActive(value: false);
			charaExtraObject.SetActive(value: true);
		}
	}
}
