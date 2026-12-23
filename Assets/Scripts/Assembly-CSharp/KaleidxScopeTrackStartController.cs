using System.Collections.Generic;
using UI;
using UnityEngine;

public class KaleidxScopeTrackStartController : MonoBehaviour
{
	public enum AnimState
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
	private Animator animator;

	[SerializeField]
	private Animator lifeGaugeAnimator;

	[SerializeField]
	private SpriteCounter lifeNum;

	[SerializeField]
	private MultipleImage trackNum;

	private List<int> animHashList = new List<int>();

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("Youth"));
		animHashList.Add(Animator.StringToHash("Heaven"));
		animHashList.Add(Animator.StringToHash("BlackRose"));
		animHashList.Add(Animator.StringToHash("Dragon"));
		animHashList.Add(Animator.StringToHash("Metro"));
		animHashList.Add(Animator.StringToHash("Beginning"));
		animHashList.Add(Animator.StringToHash("TS07"));
		animHashList.Add(Animator.StringToHash("TS08"));
		animHashList.Add(Animator.StringToHash("TS09"));
		animHashList.Add(Animator.StringToHash("TS10"));
		animHashList.Add(Animator.StringToHash("TS11"));
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.Kaleidx_01 && (int)animState < animHashList.Count)
		{
			if (!animator.gameObject.activeSelf)
			{
				animator.gameObject.SetActive(value: true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void SetAnimSpeed(float speed)
	{
		animator.speed = speed;
	}

	public bool PlayEnded()
	{
		return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;
	}

	public void SetTrackNum(uint num)
	{
		num--;
		if (num < trackNum.MultiSprites.Count)
		{
			trackNum.ChangeSprite((int)num);
		}
	}

	public void SetLife(int life)
	{
		lifeGaugeAnimator.SetTrigger("TS_normal_Loop");
		string text = life.ToString("D000");
		if (life > 999)
		{
			text = "999";
		}
		lifeNum.ChangeText(text);
		if (life < 100)
		{
			lifeNum.FrameList[2].Scale = 0f;
			lifeNum.FrameList[0].RelativePosition.x = 52f;
			lifeNum.FrameList[1].RelativePosition.x = 24f;
			if (life < 10)
			{
				lifeNum.FrameList[1].Scale = 0f;
				lifeNum.FrameList[0].RelativePosition.x = 74f;
			}
		}
	}
}
