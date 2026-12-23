using System.Collections.Generic;
using UI;
using UnityEngine;

public class FestaSelectorController : MonoBehaviour
{
	public enum AnimState
	{
		In,
		Out,
		Loop,
		Disabled,
		InSelect,
		OutSelect,
		OutBack,
		Max
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private CustomTextScroll _scrollText;

	[SerializeField]
	private CustomIndicator _indicator;

	private List<int> animHashList = new List<int>();

	[SerializeField]
	[Header("背景色関連")]
	private ImageColorGroup backgroundColorGroup;

	private void Awake()
	{
		animHashList.Add(AnimDefine.AnimInHash);
		animHashList.Add(AnimDefine.AnimOutHash);
		animHashList.Add(AnimDefine.AnimLoopHash);
		animHashList.Add(Animator.StringToHash("Disabled"));
		animHashList.Add(Animator.StringToHash("InSelect"));
		animHashList.Add(Animator.StringToHash("OutSelect"));
		animHashList.Add(Animator.StringToHash("OutBack"));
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

	public void SetBackgroundColor(int index)
	{
		backgroundColorGroup.SetColor(index);
	}

	public void SetBackgroundColor(Color color)
	{
		backgroundColorGroup.SetColor(color);
	}
}
