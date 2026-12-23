using System.Collections.Generic;
using UnityEngine;

public class KaleidxScopeFirstInfoController : MonoBehaviour
{
	public enum AnimState
	{
		In,
		Out
	}

	[SerializeField]
	private Animator animator;

	private List<int> animHashList = new List<int>();

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("In"));
		animHashList.Add(Animator.StringToHash("Out"));
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			if (!base.gameObject.activeSelf)
			{
				base.gameObject.SetActive(value: true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public bool PlayEnded()
	{
		return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;
	}
}
