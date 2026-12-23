using System.Collections.Generic;
using UnityEngine;

public class EffIconEmotionController : MonoBehaviour
{
	public enum AnimState
	{
		Up,
		Down,
		SuperUp
	}

	[SerializeField]
	private Animator animator;

	private List<int> animHashList = new List<int>();

	public void Initalize()
	{
		animHashList.Add(Animator.StringToHash("Up"));
		animHashList.Add(Animator.StringToHash("Down"));
		animHashList.Add(Animator.StringToHash("SuperUp"));
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.Up && (int)animState < animHashList.Count)
		{
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}
}
