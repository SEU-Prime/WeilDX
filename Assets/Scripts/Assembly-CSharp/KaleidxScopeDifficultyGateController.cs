using System.Collections.Generic;
using UI;
using UnityEngine;

public class KaleidxScopeDifficultyGateController : MonoBehaviour
{
	public enum SpriteType
	{
		Youth,
		Heaven,
		BlackRose,
		Dragon,
		Metro,
		Beginning,
		SevensRef,
		LoseEvent,
		Hope,
		LastEvent,
		Cleared
	}

	public enum AnimState
	{
		In,
		Out
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private GameObject originGateObject;

	[SerializeField]
	[Header("マルチプルイメージ")]
	private MultipleImage multipleGate;

	[SerializeField]
	private MultipleImage multipleIcon;

	[SerializeField]
	private MultipleImage multipleIconEffect;

	[SerializeField]
	private KaleidxScopeCenterTitleController centerObject;

	private List<int> animHashList = new List<int>();

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("In"));
		animHashList.Add(Animator.StringToHash("Out"));
		originGateObject.SetActive(value: false);
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			if (!originGateObject.activeSelf)
			{
				originGateObject.SetActive(value: true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public bool PlayEnded()
	{
		return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;
	}

	public void ChangeSprite(SpriteType spriteType)
	{
		if (spriteType >= SpriteType.Youth && (int)spriteType < multipleGate.MultiSprites.Count)
		{
			multipleGate.ChangeSprite((int)spriteType);
		}
		if (spriteType >= SpriteType.Youth && (int)spriteType < multipleIcon.MultiSprites.Count)
		{
			multipleIcon.ChangeSprite((int)spriteType);
		}
		if (spriteType >= SpriteType.Youth && (int)spriteType < multipleIconEffect.MultiSprites.Count)
		{
			multipleIconEffect.ChangeSprite((int)spriteType);
		}
		switch (spriteType)
		{
		case SpriteType.LoseEvent:
			centerObject.PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_07);
			break;
		case SpriteType.LastEvent:
			centerObject.PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_09);
			break;
		case SpriteType.Cleared:
			centerObject.PlayAnimation(KaleidxScopeCenterTitleController.AnimState.Loop_08);
			break;
		}
	}
}
