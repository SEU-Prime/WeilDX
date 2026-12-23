using System.Collections;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Monitor.Game;
using UnityEngine;

public class ChangeLifeGauge : SpecialEffectBase
{
	private GameAchiveNum[] _gaugeObject = new GameAchiveNum[2];

	private Animator[] _gaugeAnimator = new Animator[2];

	private bool _isActive;

	private bool _isEnd;

	private int _animInHash;

	private Coroutine _coroutine;

	public override void initialize(SpecialEffectManager.EffectType effectType, GameObject gameObject, int monitorIndex)
	{
		base.initialize(effectType, monitorIndex);
		_animInHash = Animator.StringToHash("In");
		_isActive = false;
		_gaugeObject[monitorIndex] = gameObject.GetComponent<GameAchiveNum>();
		_gaugeAnimator[monitorIndex] = _gaugeObject[monitorIndex].GetKaleidxScopeLifeGauge().GetComponent<Animator>();
		Singleton<SpecialEffectManager>.Instance.SetEffectSequenceType(SpecialEffectManager.EffectSequenceType.KaleidxLastBoss);
	}

	public override void SetActive(bool isActive)
	{
		if (!isActive || _isActive)
		{
			return;
		}
		_isActive = true;
		Singleton<GamePlayManager>.Instance.SetPauseGame(flag: true);
		for (int i = 0; i < 2; i++)
		{
			if (_gaugeAnimator[i] != null)
			{
				_gaugeAnimator[i].SetTrigger(_animInHash);
			}
			SoundManager.PlaySE(Cue.SE_KALEID_LIFE_RECOVERY, i);
		}
		_coroutine = CoroutineHandler.StartStaticCoroutine(WaitAnimatorEnd());
	}

	private IEnumerator WaitAnimatorEnd()
	{
		yield return null;
		yield return new WaitUntil(() => isEndAnim(0.75f));
		Singleton<KaleidxScopeManager>.Instance.SetChallengeExLifePhase(isChallengeExLife: true);
		KaleidxScopeGateExLifePhaseExData exLifePhase = Singleton<KaleidxScopeManager>.Instance.GetExLifePhase();
		for (int i = 0; i < 2; i++)
		{
			if (!Singleton<KaleidxScopeManager>.Instance.IsLifeGameOver(i) && _gaugeObject[i] != null)
			{
				Singleton<KaleidxScopeManager>.Instance.SetLife(i, exLifePhase.life);
				_gaugeObject[i].SetKaleidxScopeLife(exLifePhase.life, exLifePhase.life, i);
				_gaugeObject[i].SetKaleidxScopeLife();
			}
		}
		yield return new WaitUntil(() => isEndAnim(1f));
		_isEnd = true;
		CoroutineHandler.StopStaticCoroutine(_coroutine);
	}

	private bool isEndAnim(float normalizedTime)
	{
		for (int i = 0; i < 2; i++)
		{
			if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
			{
				AnimatorStateInfo currentAnimatorStateInfo = _gaugeAnimator[i].GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.shortNameHash == _animInHash && currentAnimatorStateInfo.normalizedTime < normalizedTime)
				{
					return false;
				}
			}
		}
		return true;
	}

	public override bool IsEnd()
	{
		return _isEnd;
	}
}
