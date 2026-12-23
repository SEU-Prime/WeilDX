using System.Collections.Generic;
using UI;
using UnityEngine;

public class KaleidxScopePrismController : MonoBehaviour
{
	public enum PrismSpriteType
	{
		Kaleidx_01,
		Kaleidx_02,
		Kaleidx_03,
		Kaleidx_04,
		Kaleidx_05,
		Kaleidx_06
	}

	public enum AnimState
	{
		None,
		On,
		OnLoop
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	[Header("マルチプルイメージ")]
	private MultipleImage multipleImagePrism;

	private List<int> animHashList = new List<int>();

	public bool initalized { get; set; }

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("None"));
		animHashList.Add(Animator.StringToHash("On"));
		animHashList.Add(Animator.StringToHash("OnLoop"));
	}

	public void ChangeSprite(PrismSpriteType prismSpriteType)
	{
		if (prismSpriteType >= PrismSpriteType.Kaleidx_01 && (int)prismSpriteType < multipleImagePrism.MultiSprites.Count)
		{
			multipleImagePrism.ChangeSprite((int)prismSpriteType);
		}
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.None && (int)animState < animHashList.Count)
		{
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}
}
