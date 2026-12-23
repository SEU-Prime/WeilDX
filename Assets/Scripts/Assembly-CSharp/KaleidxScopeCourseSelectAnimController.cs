using System.Collections.Generic;
using UnityEngine;

public class KaleidxScopeCourseSelectAnimController : MonoBehaviour
{
	public enum AnimState
	{
		In
	}

	[SerializeField]
	private Animator animator;

	private List<int> animHashList = new List<int>();

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("In"));
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}
}
