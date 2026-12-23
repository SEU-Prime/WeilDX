using MAI2.Util;
using Manager;
using UnityEngine;

public class KaleidxTimerObject : SpecialEffectObjBase
{
	[SerializeField]
	private Animator _animator;

	[SerializeField]
	private SpriteCounter _minutesCounter;

	[SerializeField]
	private SpriteCounter _secondCounter;

	private static readonly int hashIn = Animator.StringToHash("In");

	private static readonly int hashNoiseStart = Animator.StringToHash("NoiseStart");

	private static readonly int hashNoiseStop = Animator.StringToHash("NoiseStop");

	private float _timerMSec;

	private int _minutes;

	private int _second;

	public override void Initialize()
	{
		base.Initialize();
		SetTimerMSec();
	}

	public void SetTimerMSec()
	{
		_animator.SetTrigger(hashIn);
		_timerMSec = Singleton<KaleidxScopeManager>.Instance.GetTimerMSec();
		CalcTimer(_timerMSec);
	}

	private void CalcTimer(float mSec)
	{
		float num = mSec / 1000f;
		int num2 = (int)num / 60;
		int num3 = (int)num % 60;
		if (_minutes != num2)
		{
			_minutesCounter.ChangeText(num2.ToString());
			_minutes = num2;
		}
		if (_second != num3)
		{
			_secondCounter.ChangeText(num3.ToString("00"));
			_second = num3;
		}
	}

	private void Update()
	{
		if (!base.IsEnd && base.IsActive)
		{
			float num = _timerMSec - NotesManager.GetCurrentMsec();
			if (num <= 0f)
			{
				_animator.SetTrigger(hashNoiseStart);
				SetIsEnd(isEnd: true);
			}
			else
			{
				CalcTimer(num);
			}
		}
	}
}
