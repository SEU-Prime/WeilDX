using System.Collections.Generic;
using UnityEngine;

public class KaleidxScopeShutterController : MonoBehaviour
{
	public enum AnimState
	{
		Shutter_01,
		Loop_01
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private GameObject origin;

	[SerializeField]
	[Header("中国版Object")]
	private GameObject CHNObject;

	private List<int> animHashList = new List<int>();

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("Shutter_01"));
		animHashList.Add(Animator.StringToHash("Loop_01"));
		origin.SetActive(value: false);
		CHNObject.SetActive(value: false);
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.Shutter_01 && (int)animState < animHashList.Count)
		{
			if (!origin.activeSelf)
			{
				origin.SetActive(value: true);
			}
			if (!CHNObject.activeSelf)
			{
				CHNObject.SetActive(value: true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}
}
