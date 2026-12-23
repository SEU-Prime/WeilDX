using System.Collections.Generic;
using UnityEngine;

public class KaleidxScopeDecoBG : MonoBehaviour
{
	public enum AnimState
	{
		In,
		Out,
		Loop,
		Disabled,
		InSelect,
		OutSelect,
		OutBack
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private CustomTextScroll _scrollText;

	[SerializeField]
	private CustomIndicator _indicator;

	private List<int> animHashList = new List<int>();

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("In"));
		animHashList.Add(Animator.StringToHash("Out"));
		animHashList.Add(Animator.StringToHash("Loop"));
		animHashList.Add(Animator.StringToHash("Disabled"));
		animHashList.Add(Animator.StringToHash("In_Select"));
		animHashList.Add(Animator.StringToHash("Out_Select"));
		animHashList.Add(Animator.StringToHash("Out_Back"));
	}

	private void Update()
	{
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void SetScrollMessage(string message)
	{
		if (_scrollText != null)
		{
			_scrollText.SetData(message);
			_scrollText.ResetPosition();
		}
	}

	public void UpdateScroll()
	{
		if (_scrollText != null)
		{
			_scrollText.ViewUpdate();
		}
	}

	public void PrepareIndicator(int collectionIndex, int collectionNum)
	{
		if (_indicator != null)
		{
			_indicator.Preapre(collectionIndex + 1, collectionNum);
		}
	}

	public void UpdateIndicator(int index)
	{
		if (_indicator != null && _indicator.gameObject.activeSelf)
		{
			_indicator.ViewUpdate(index, index + 1);
		}
	}

	public void SetActiveIndicator(bool isActive)
	{
		if (_indicator != null)
		{
			_indicator.gameObject.SetActive(isActive);
		}
	}
}
