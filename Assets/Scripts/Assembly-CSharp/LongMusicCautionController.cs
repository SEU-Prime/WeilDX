using System.Collections.Generic;
using UnityEngine;

public class LongMusicCautionController : MonoBehaviour
{
	public enum AnimState
	{
		In,
		Out
	}

	[SerializeField]
	private Animator animator;

	private List<int> animHashList = new List<int>();

	public void Initialize()
	{
		animHashList.Add(Animator.StringToHash("In"));
		animHashList.Add(Animator.StringToHash("Out"));
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void SetVisable(bool visable)
	{
		base.gameObject.SetActive(visable);
	}

	public bool Visable()
	{
		return base.gameObject.activeSelf;
	}
}
