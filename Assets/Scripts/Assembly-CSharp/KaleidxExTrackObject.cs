using UnityEngine;

public class KaleidxExTrackObject : SpecialEffectObjBase
{
	[SerializeField]
	private Animator _exTrackAnim;

	private int _inAnimHash;

	private int _outAnimHash;

	private bool _isEndAnim;

	private bool _isEntry;

	public bool IsEntry => _isEntry;

	public override void Initialize()
	{
		base.Initialize();
		_inAnimHash = Animator.StringToHash("In");
		_outAnimHash = Animator.StringToHash("Out");
	}

	public void SetIsEntry(bool isEntry)
	{
		_isEntry = isEntry;
	}

	public override void SetActive(bool isActive)
	{
		if (isActive != base.IsActive)
		{
			base.SetActive(isActive);
			if (isActive)
			{
				_exTrackAnim.SetTrigger(_inAnimHash);
			}
		}
	}

	public override void DeleteEffect()
	{
		base.DeleteEffect();
	}

	public override void SetIsEnd(bool isEnd)
	{
		base.SetIsEnd(isEnd);
	}

	private void Update()
	{
		AnimatorStateInfo currentAnimatorStateInfo = _exTrackAnim.GetCurrentAnimatorStateInfo(0);
		if (!_isEndAnim && currentAnimatorStateInfo.shortNameHash == _outAnimHash && currentAnimatorStateInfo.normalizedTime >= 1f)
		{
			_isEndAnim = true;
			SetIsEnd(isEnd: true);
		}
	}
}
