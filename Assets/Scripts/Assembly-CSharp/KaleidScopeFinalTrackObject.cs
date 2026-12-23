using System;
using UnityEngine;

public class KaleidScopeFinalTrackObject : MonoBehaviour
{
	[SerializeField]
	[Header("KaleidScope 3トラック目演出")]
	private Animator _kaleidThirdTrackAnimator;

	[SerializeField]
	private GameObject _kaleidThirdTrackObject;

	[SerializeField]
	private GameObject _kaleidThirdTrackSpecialObject;

	private Action _playSEAction;

	private Action _playPreviewAction;

	public void initialize(bool isSpecial)
	{
		_kaleidThirdTrackObject.SetActive(!isSpecial);
		_kaleidThirdTrackSpecialObject.SetActive(isSpecial);
	}

	public void SetActiveKaleidThirdTrackAnim(bool isActive)
	{
		base.gameObject.SetActive(isActive);
	}

	public void StartKaleidThirdTrackAnim(string name, Action playPreviewAction, Action playSEAction)
	{
		if (_kaleidThirdTrackAnimator != null)
		{
			_kaleidThirdTrackAnimator.Play(name);
		}
		_playPreviewAction = playPreviewAction;
		_playSEAction = playSEAction;
	}

	public void PlaySESpecialAnimation()
	{
		_playSEAction();
	}

	public void SetActiveIsPlayPreviewTimingKaleidScope()
	{
		_playPreviewAction();
	}
}
