using System.Collections.Generic;
using UnityEngine;

public class FestaAdvertiseSubTransitionController : MonoBehaviour
{
	public enum AnimState
	{
		Play,
		Max
	}

	[SerializeField]
	private Animator animator;

	private List<int> animHashList = new List<int>();

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("Play"));
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.Play && (int)animState < animHashList.Count)
		{
			if (!animator.gameObject.activeSelf)
			{
				animator.gameObject.SetActive(value: true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}
}
