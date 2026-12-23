using Mai2.Mai2Cue;
using Manager;
using UnityEngine;

public class KaleidxNoiseEffectObject : SpecialEffectObjBase
{
	private float _lineThickness;

	private float _speed;

	private float _totalTime;

	private AnimationCurve _noiseValue;

	private float _time;

	private GlitchNoiseEffect _glithNoiseEffect;

	public override void Initialize()
	{
		SpecialEffectParamTable.KaleidGlitchNoise_BlackOut kaleidGlitchNoise_BlackOutParam = CommonScriptable.GetSpecialEffectParamTable().KaleidGlitchNoise_BlackOutParam;
		_lineThickness = kaleidGlitchNoise_BlackOutParam._lineThickness;
		_speed = kaleidGlitchNoise_BlackOutParam._speed;
		_totalTime = kaleidGlitchNoise_BlackOutParam._totalTime;
		_noiseValue = kaleidGlitchNoise_BlackOutParam._noiseCurvce;
		_glithNoiseEffect = Camera.main.gameObject.AddComponent<GlitchNoiseEffect>();
		_glithNoiseEffect.Initialize(kaleidGlitchNoise_BlackOutParam._angleGlitchShader, _lineThickness, _speed);
		_glithNoiseEffect.SetActive(base.IsActive);
		SetIsEnd(isEnd: false);
	}

	public override void SetActive(bool isActive)
	{
		base.SetActive(isActive);
		_glithNoiseEffect.SetActive(isActive);
		if (isActive)
		{
			for (int i = 0; i < 2; i++)
			{
				SoundManager.PlaySE(Cue.SE_KALEID_INTERRUPT, i);
			}
		}
	}

	public override void DeleteEffect()
	{
		if (_glithNoiseEffect != null)
		{
			Object.Destroy(_glithNoiseEffect);
			_glithNoiseEffect = null;
		}
	}

	public override void SetIsEnd(bool isEnd)
	{
		base.SetIsEnd(isEnd);
		_glithNoiseEffect.SetIsEnd(isEnd);
	}

	private void Update()
	{
		if (!base.IsEnd)
		{
			if (base.IsActive)
			{
				_time += Time.deltaTime / _totalTime;
				_glithNoiseEffect.SetNoiseValue(_noiseValue.Evaluate(_time));
			}
			if (_time > 1f)
			{
				_glithNoiseEffect.SetActive(isActive: false);
				SetIsEnd(isEnd: true);
			}
		}
	}
}
