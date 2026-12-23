using System.Collections.Generic;
using UnityEngine;

public class KaleidxScopeCenterTitleController : MonoBehaviour
{
	public enum AnimState
	{
		Loop_01,
		Loop_02,
		Loop_03,
		Loop_04,
		Loop_05,
		Loop_06,
		Loop_07,
		Loop_08,
		Loop_09,
		Enable_01,
		Enable_02,
		Enable_03,
		Enable_04,
		Disable_01,
		Disable_02,
		Disable_03,
		Disable_04,
		GetKey_In,
		Spiral_In_01,
		Spiral_In_02,
		Clear
	}

	[SerializeField]
	private Animator animator;

	private List<int> animHashList = new List<int>();

	[SerializeField]
	private Animator CHN_AC_animator;

	private void Awake()
	{
		animator.gameObject.SetActive(value: false);
		animHashList.Add(Animator.StringToHash("Loop_01"));
		animHashList.Add(Animator.StringToHash("Loop_02"));
		animHashList.Add(Animator.StringToHash("Loop_03"));
		animHashList.Add(Animator.StringToHash("Loop_04"));
		animHashList.Add(Animator.StringToHash("Loop_05"));
		animHashList.Add(Animator.StringToHash("Loop_06"));
		animHashList.Add(Animator.StringToHash("Loop_07"));
		animHashList.Add(Animator.StringToHash("Loop_08"));
		animHashList.Add(Animator.StringToHash("Loop_09"));
		animHashList.Add(Animator.StringToHash("Enable_01"));
		animHashList.Add(Animator.StringToHash("Enable_02"));
		animHashList.Add(Animator.StringToHash("Enable_03"));
		animHashList.Add(Animator.StringToHash("Enable_04"));
		animHashList.Add(Animator.StringToHash("Disable_01"));
		animHashList.Add(Animator.StringToHash("Disable_02"));
		animHashList.Add(Animator.StringToHash("Disable_03"));
		animHashList.Add(Animator.StringToHash("Disable_04"));
		animHashList.Add(Animator.StringToHash("GetKey_In"));
		animHashList.Add(Animator.StringToHash("Spiral_In_01"));
		animHashList.Add(Animator.StringToHash("Spiral_In_02"));
		animHashList.Add(Animator.StringToHash("Clear"));
		CHN_AC_animator.gameObject.SetActive(value: false);
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState < AnimState.Loop_01 || (int)animState >= animHashList.Count)
		{
			return;
		}
		if (!animator.gameObject.activeSelf)
		{
			animator.gameObject.SetActive(value: true);
		}
		animator.SetTrigger(animHashList[(int)animState]);
		if (animState == AnimState.Clear)
		{
			if (!CHN_AC_animator.gameObject.activeSelf)
			{
				CHN_AC_animator.gameObject.SetActive(value: true);
			}
			CHN_AC_animator.SetTrigger(animHashList[20]);
		}
	}

	public bool IsEndAnim(AnimState animState)
	{
		if (animState < AnimState.Loop_01 || (int)animState >= animHashList.Count)
		{
			return true;
		}
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.shortNameHash == animHashList[(int)animState])
		{
			return currentAnimatorStateInfo.normalizedTime >= 1f;
		}
		return false;
	}
}
