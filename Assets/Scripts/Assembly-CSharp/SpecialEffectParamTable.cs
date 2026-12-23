using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Mai2Data/SpecialEffectParamTable", fileName = "SpecialEffectParamTable")]
public class SpecialEffectParamTable : ScriptableObject
{
	[Serializable]
	public struct KaleidGlitchNoise_BlackOut
	{
		public Shader _angleGlitchShader;

		public AnimationCurve _noiseCurvce;

		[Range(0f, 1000f)]
		public float _lineThickness;

		[Range(0f, 10f)]
		public float _speed;

		[Range(0f, 10f)]
		public float _totalTime;
	}

	[SerializeField]
	[Header("KaleidxScope：グリッチノイズ⇨ブラックアウト演出")]
	private KaleidGlitchNoise_BlackOut _kaleidGlitchNoise_BlackOutParam;

	public KaleidGlitchNoise_BlackOut KaleidGlitchNoise_BlackOutParam => _kaleidGlitchNoise_BlackOutParam;
}
