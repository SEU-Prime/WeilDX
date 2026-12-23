using System.Collections.Generic;
using DB;
using TMPro;
using UI;
using UnityEngine;

public class KaleidxScopeMessageInfoController : MonoBehaviour
{
	public enum AnimState
	{
		In,
		Out
	}

	public enum SpriteType
	{
		Basic,
		Advanced,
		Expert,
		Master,
		ReMaster
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private GameObject originObject;

	[SerializeField]
	private SpriteCounter life;

	[SerializeField]
	private MultipleImage multipleDifficulty;

	[SerializeField]
	private TextMeshProUGUI mainRuleText;

	[SerializeField]
	private TextMeshProUGUI nowRuleText;

	[SerializeField]
	private TextMeshProUGUI gameOverText;

	private List<int> animHashList = new List<int>();

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("In"));
		animHashList.Add(Animator.StringToHash("Out"));
		mainRuleText.SetText(KaleidxscopeID.MainRuleText.GetName());
		nowRuleText.SetText(KaleidxscopeID.NowRuleText.GetName());
		gameOverText.SetText(KaleidxscopeID.GameOverText.GetName());
		originObject.SetActive(value: false);
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			if (!originObject.activeSelf && animState != AnimState.Out)
			{
				originObject.SetActive(value: true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public bool PlayEnded()
	{
		return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;
	}

	public void SetPlaySpeed(float speed)
	{
		animator.speed = speed;
	}

	public void SetLife(int num)
	{
		if (num < 100)
		{
			life.FrameList[2].Scale = 0f;
			life.FrameList[0].RelativePosition.x = 23f;
			life.FrameList[1].RelativePosition.x = 11f;
			if (num < 10)
			{
				life.FrameList[1].Scale = 0f;
				life.FrameList[0].RelativePosition.x = 34f;
			}
			else
			{
				life.FrameList[1].Scale = life.FrameList[0].Scale;
			}
		}
		else
		{
			life.FrameList[1].Scale = life.FrameList[0].Scale;
			life.FrameList[2].Scale = life.FrameList[0].Scale;
			life.FrameList[0].RelativePosition.x = 12f;
			life.FrameList[1].RelativePosition.x = 0f;
			life.FrameList[2].RelativePosition.x = -12f;
		}
		life.ChangeText(num.ToString());
	}

	public void ChangeSprite(SpriteType spriteType)
	{
		if (spriteType >= SpriteType.Basic && (int)spriteType < multipleDifficulty.MultiSprites.Count)
		{
			multipleDifficulty.ChangeSprite((int)spriteType);
		}
	}

	public void SetNowLifeText()
	{
		nowRuleText.SetText(KaleidxscopeID.NowLifeText.GetName());
	}
}
