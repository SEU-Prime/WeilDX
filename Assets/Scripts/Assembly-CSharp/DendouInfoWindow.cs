using System;
using UnityEngine;
using UnityEngine.UI;

public class DendouInfoWindow : EventWindowBase
{
	[SerializeField]
	private Image _jacket;

	protected int HashCodeLoop = Animator.StringToHash("Loop");

	private bool _in;

	private bool _loop;

	public void Set(Sprite jacket)
	{
		_jacket.sprite = jacket;
	}

	private void Update()
	{
		if (_in && !(1f > _animator.GetCurrentAnimatorStateInfo(0).normalizedTime) && !_isCallSkip && !_loop)
		{
			_in = false;
			_loop = true;
			_animator.Play(HashCodeLoop, 0, 0f);
		}
	}

	public override void Play(Action onAction)
	{
		base.Play(onAction);
		_in = true;
	}
}
