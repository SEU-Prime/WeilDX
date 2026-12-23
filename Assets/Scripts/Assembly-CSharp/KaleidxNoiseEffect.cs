using DB;
using IO;
using MAI2.Util;
using Manager;
using UnityEngine;

public class KaleidxNoiseEffect : SpecialEffectBase
{
	private KaleidxNoiseEffectObject _noiseEffect;

	private bool _isStartNoiseEffect;

	private bool _isEndNoiseEffect;

	private bool _isStartBlackOutAnimation;

	public override void initialize(SpecialEffectManager.EffectType effectType, SpecialEffectObjBase effect, int monitorIndex)
	{
		base.initialize(effectType, effect, monitorIndex);
		BlackOutObject blackOutObject = effect as BlackOutObject;
		if (blackOutObject != null)
		{
			blackOutObject.Initialize(StartBlackOut, monitorIndex);
		}
		if (_noiseEffect == null)
		{
			_noiseEffect = Camera.main.gameObject.AddComponent<KaleidxNoiseEffectObject>();
			_noiseEffect.Initialize();
			_noiseEffect.SetMonitorIndex(monitorIndex);
		}
		Singleton<SpecialEffectManager>.Instance.SetEffectSequenceType(SpecialEffectManager.EffectSequenceType.KaleidxLoseEvent);
	}

	public override void AddEffect(SpecialEffectObjBase effect, int monitorIndex)
	{
		BlackOutObject blackOutObject = effect as BlackOutObject;
		if (blackOutObject != null)
		{
			blackOutObject.Initialize(StartBlackOut, monitorIndex);
		}
		base.AddEffect(effect, monitorIndex);
	}

	public override void DeleteEffect()
	{
		base.DeleteEffect();
		if (_noiseEffect != null)
		{
			Object.Destroy(_noiseEffect);
			_noiseEffect = null;
		}
	}

	public override void SetActive(bool isActive)
	{
		if (!_isStartNoiseEffect && isActive)
		{
			_isStartNoiseEffect = true;
			_noiseEffect.SetActive(isActive);
			Singleton<GamePlayManager>.Instance.SetPauseGame(flag: true);
		}
		else if (_isStartNoiseEffect && _isEndNoiseEffect)
		{
			base.SetActive(isActive: true);
		}
	}

	public override bool IsEnd()
	{
		bool isEnd = _noiseEffect.IsEnd;
		if (!isEnd)
		{
			return false;
		}
		if (isEnd && !_isEndNoiseEffect)
		{
			_isEndNoiseEffect = true;
			SetActive(isActive: true);
		}
		return base.IsEnd();
	}

	private void StartBlackOut()
	{
		if (!_isStartBlackOutAnimation)
		{
			_isStartBlackOutAnimation = true;
			LedBlockID.Billboard_1P.SetColor(Color.black);
			LedBlockID.Billboard_2P.SetColor(Color.black);
			MechaManager.SetAllLEDOff();
		}
	}
}
