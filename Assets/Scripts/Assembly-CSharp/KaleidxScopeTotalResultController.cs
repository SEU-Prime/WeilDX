using System.Collections.Generic;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using UnityEngine;

public class KaleidxScopeTotalResultController : MonoBehaviour
{
	public enum AnimState
	{
		In,
		InClear,
		Out
	}

	public enum LifeAnimState
	{
		Result_In,
		Special_Result_In
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private Animator lifeAnimator;

	[SerializeField]
	private GameObject frameObject;

	[SerializeField]
	private KaleidxScopeResultListController kaleidxScopeResultListController;

	[SerializeField]
	private KaleidxScopeResultTextController kaleidxScopeResultTextController;

	[SerializeField]
	private KaleidxScopeResultGateController kaleidxScopeResultGateController;

	[SerializeField]
	private KaleidxScopeResultCharaController kaleidxScopeResultCharaController;

	[SerializeField]
	private KaleidxScopeResultIconController kaleidxScopeResultIconController;

	private List<int> animHashList = new List<int>();

	private List<int> lifeAnimHashList = new List<int>();

	public int monitorIndex { get; set; }

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("In"));
		animHashList.Add(Animator.StringToHash("InClear"));
		animHashList.Add(Animator.StringToHash("Out"));
		lifeAnimHashList.Add(Animator.StringToHash("Result_In"));
		lifeAnimHashList.Add(Animator.StringToHash("Special_Result_In"));
		animator.gameObject.SetActive(value: false);
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			if (!animator.gameObject.activeSelf)
			{
				animator.gameObject.SetActive(value: true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void PlayLifeAnimation(LifeAnimState animState)
	{
		if (animState >= LifeAnimState.Result_In && (int)animState < lifeAnimHashList.Count)
		{
			if (!lifeAnimator.gameObject.activeSelf)
			{
				lifeAnimator.gameObject.SetActive(value: true);
			}
			lifeAnimator.SetTrigger(lifeAnimHashList[(int)animState]);
		}
	}

	public void SetAnimSpeed(float speed)
	{
		animator.speed = speed;
	}

	public void SetVisibleFrame(bool isVisible)
	{
		frameObject.SetActive(isVisible);
	}

	public bool PlayEnded()
	{
		return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;
	}

	public KaleidxScopeResultListController GetResultListController()
	{
		return kaleidxScopeResultListController;
	}

	public KaleidxScopeResultTextController GetResultTextController()
	{
		return kaleidxScopeResultTextController;
	}

	public KaleidxScopeResultGateController GetResultGateController()
	{
		return kaleidxScopeResultGateController;
	}

	public KaleidxScopeResultCharaController GetResultCharaController()
	{
		return kaleidxScopeResultCharaController;
	}

	public KaleidxScopeResultIconController GetResultIconController()
	{
		return kaleidxScopeResultIconController;
	}

	public void PlayResultPlateSEUseAnimationEvent(int trackNum)
	{
		int scoreListCount = Singleton<GamePlayManager>.Instance.GetScoreListCount();
		if (trackNum <= scoreListCount)
		{
			SoundManager.PlaySE(Cue.SE_KALEID_SCORE_PLATE, monitorIndex);
		}
	}

	public void PlayResultPlate02SEUseAnimationEvent()
	{
		SoundManager.PlaySE(Cue.SE_KALEID_SCORE_PLATE_2, monitorIndex);
	}
}
