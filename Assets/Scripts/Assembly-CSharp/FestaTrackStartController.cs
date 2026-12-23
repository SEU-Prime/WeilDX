using System.Collections.Generic;
using UnityEngine;

public class FestaTrackStartController : MonoBehaviour
{
	public enum AnimState
	{
		TrackStart,
		Max
	}

	[SerializeField]
	private Animator animator;

	private List<int> animHashList = new List<int>();

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("TrackStart"));
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.TrackStart && (int)animState < animHashList.Count)
		{
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}
}
