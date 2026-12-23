using System;
using Mai2.Mai2Cue;
using Manager;
using UnityEngine;

public class BlackOutObject : SpecialEffectObjBase
{
	[SerializeField]
	private Animator _animator;

	private static readonly int hashInout = Animator.StringToHash("inout");

	private Action _blackOutStartAction;

	public void Initialize(Action action, int monitorIndex)
	{
		_blackOutStartAction = action;
		SetMonitorIndex(monitorIndex);
	}

	public override void SetActive(bool isActive)
	{
		base.SetActive(isActive);
		StartAnimation();
	}

	private void StartAnimation()
	{
		_blackOutStartAction();
		SoundManager.PlaySE(Cue.SE_KALEID_INTERRUPT_2, base.MonitorIndex);
		_animator.SetTrigger(Animator.StringToHash("In"));
	}

	private void Update()
	{
		if (!base.IsEnd)
		{
			AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.shortNameHash == hashInout && currentAnimatorStateInfo.normalizedTime >= 1f)
			{
				SetIsEnd(isEnd: true);
			}
		}
	}
}
