using System;
using System.Collections.Generic;
using Manager;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Timeline
{
	public class AchievementCounterObject : TimeControlBaseObject
	{
		[SerializeField]
		private float _fromAchievement;

		[SerializeField]
		private float _toAchievement;

		[SerializeField]
		[Header("達成率")]
		[Tooltip("達成率\u3000整数部")]
		private SpriteCounter[] _rateIntegerCounter;

		[SerializeField]
		[Tooltip("達成率\u3000少数1位２位")]
		private SpriteCounter[] _rateDecimal12Counter;

		[SerializeField]
		[Tooltip("達成率\u3000少数３位４位")]
		private SpriteCounter[] _rateDecimal34Counter;

		[SerializeField]
		[Header("数字")]
		private List<Sprite[]> _achievementTypeSprites;

		[SerializeField]
		private AchievementFontData[] _fontDatas;

		[SerializeField]
		private Animator _activeAnimator;

		[SerializeField]
		[Header("パーセント")]
		private MultipleImage _parsentImage;

		[SerializeField]
		private Image _parsentShadowImage;

		private bool _utageDoublePlayerScore;

		private int _state = -1;

		private static readonly int Active = Animator.StringToHash("Active");

		private void OnValidate()
		{
		}

		public void ResultInitialize()
		{
			// Bind before the first state transition, even for D -> D results.
			RestoreUpperCounter();
			_state = -1;
			UpdateScore(0f, _utageDoublePlayerScore);
			ChangeCounter();
		}

		public override void OnBehaviourPlay()
		{
			UpdateScore(0f, _utageDoublePlayerScore);
		}

		public override void OnClipPlay()
		{
			UpdateScore(0f, _utageDoublePlayerScore);
		}

		public override void OnClipTailEnd()
		{
			UpdateScore(1f, _utageDoublePlayerScore);
		}

		public override void OnClipHeadEnd()
		{
			UpdateScore(0f, _utageDoublePlayerScore);
		}

		public override void OnGraphStop()
		{
			UpdateScore(0f, _utageDoublePlayerScore);
		}

		public override void PrepareFrame(double normalizeTime)
		{
			UpdateScore((float)normalizeTime, _utageDoublePlayerScore);
		}

		// Source-only installs can be paired with a prefab lacking serialized references.
		private void RestoreUpperCounter()
		{
			if (name != "UI_AchivementCounter" || (_rateIntegerCounter != null && _rateIntegerCounter.Length > 0)) return;
			SpriteCounter[] Layers(string suffix)
			{
				string main = suffix == "12" ? "Num_Original_Integer12" : "NUM_Original_Integer" + suffix;
				return new[] {
					transform.Find("UI_Shadow/NUM_Base01_Shadow" + suffix)?.GetComponent<SpriteCounter>(),
					transform.Find("UI_Outline/NUM_Base01_Decimal" + suffix)?.GetComponent<SpriteCounter>(),
					transform.Find("UI_Number/" + main)?.GetComponent<SpriteCounter>()
				};
			}
			var integers = Layers("");
			var first = Layers("12");
			var second = Layers("34");
			if (!integers[2] || !first[2] || !second[2]) return;
			_rateIntegerCounter = integers;
			_rateDecimal12Counter = first;
			_rateDecimal34Counter = second;
		}

		public void SetAchievement(uint from, uint to)
		{
			RestoreUpperCounter();
			if (from > 1010000u) from = 1010000u;
			if (to > 1010000u) to = 1010000u;
			_fromAchievement = from;
			_toAchievement = to;
		}

		public void SetUtageDoublePLayerScore(bool utageDoublePlayerScore)
		{
			_utageDoublePlayerScore = utageDoublePlayerScore;
		}

		private void UpdateScore(float normalize, bool utageDoublePlayerScore)
		{
			if (_rateIntegerCounter == null || _rateDecimal12Counter == null || _rateDecimal34Counter == null)
			{
				return;
			}
			uint num = (uint)Mathf.Lerp(_fromAchievement, _toAchievement, normalize);
			MusicClearrankID clearRank = GameManager.GetClearRank(num, utageDoublePlayerScore);
			if (clearRank < MusicClearrankID.Rank_A)
			{
				if (_state != 0)
				{
					_state = 0;
					ChangeCounter();
				}
			}
			else if (clearRank < MusicClearrankID.Rank_S)
			{
				if (_state != 1)
				{
					_state = 1;
					ChangeCounter();
					if (Application.isPlaying && _activeAnimator != null)
					{
						_activeAnimator.SetTrigger(Active);
					}
				}
			}
			else if (_state != 2)
			{
				_state = 2;
				ChangeCounter();
				if (Application.isPlaying && _activeAnimator != null)
				{
					_activeAnimator.SetTrigger(Active);
				}
			}
			string text = Convert.ToString(num).PadLeft(7, '0');
			string text2 = $"{num / 10000,3}" + ".";
			string text3 = text.Substring(3, 2);
			string text4 = text.Substring(5, 2);
			SpriteCounter[] rateIntegerCounter = _rateIntegerCounter;
			for (int i = 0; i < rateIntegerCounter.Length; i++)
			{
				rateIntegerCounter[i]?.ChangeText(text2);
			}
			rateIntegerCounter = _rateDecimal12Counter;
			for (int i = 0; i < rateIntegerCounter.Length; i++)
			{
				rateIntegerCounter[i]?.ChangeText(text3);
			}
			rateIntegerCounter = _rateDecimal34Counter;
			for (int i = 0; i < rateIntegerCounter.Length; i++)
			{
				rateIntegerCounter[i]?.ChangeText(text4);
			}
		}

		private void ChangeCounter()
		{
			// Exported three-layer counters have no fourth font layer or serialized palette.
			if (_rateIntegerCounter?.Length == 3 && _rateDecimal12Counter?.Length == 3 &&
				_rateDecimal34Counter?.Length == 3 && _state >= 0 && _state <= 2)
			{
				if (!_parsentImage) _parsentImage = transform.Find("IMG_Parsent")?.GetComponent<MultipleImage>();
				if (_parsentImage && _parsentImage.MultiSprites.Count > _state) _parsentImage.ChangeSprite(_state);
				var integers = CommonPrefab.GetAchieveIntSprites(_state);
				var decimals = CommonPrefab.GetAchieveDecimalSprites(_state);
				if (integers != null && integers.Length > 0) _rateIntegerCounter[2]?.SetSpriteSheet(integers);
				if (decimals != null && decimals.Length > 0)
				{
					_rateDecimal12Counter[2]?.SetSpriteSheet(decimals);
					_rateDecimal34Counter[2]?.SetSpriteSheet(decimals);
				}
				return;
			}
			if (_parsentImage == null || _fontDatas == null || _state < 0 || _state >= _fontDatas.Length ||
				_rateIntegerCounter == null || _rateIntegerCounter.Length < 4 || _rateDecimal12Counter == null ||
				_rateDecimal12Counter.Length < 4 || _rateDecimal34Counter == null || _rateDecimal34Counter.Length < 4)
			{
				return;
			}
			_parsentImage.ChangeSprite(_state);
			if (_parsentShadowImage != null)
			{
				_parsentShadowImage.color = _fontDatas[_state].ShadowColor;
			}
			_rateIntegerCounter[0]?.SetColor(_fontDatas[_state].ShadowColor);
			_rateIntegerCounter[1]?.SetColor(_fontDatas[_state].Base01Color);
			_rateIntegerCounter[2]?.SetColor(_fontDatas[_state].Base02Color);
			_rateIntegerCounter[3]?.SetSpriteSheet(CommonPrefab.GetAchieveIntSprites(_state));
			_rateDecimal12Counter[0]?.SetColor(_fontDatas[_state].ShadowColor);
			_rateDecimal12Counter[1]?.SetColor(_fontDatas[_state].Base01Color);
			_rateDecimal12Counter[2]?.SetColor(_fontDatas[_state].Base02Color);
			_rateDecimal12Counter[3]?.SetSpriteSheet(CommonPrefab.GetAchieveDecimalSprites(_state));
			_rateDecimal34Counter[0]?.SetColor(_fontDatas[_state].ShadowColor);
			_rateDecimal34Counter[1]?.SetColor(_fontDatas[_state].Base01Color);
			_rateDecimal34Counter[2]?.SetColor(_fontDatas[_state].Base02Color);
			_rateDecimal34Counter[3]?.SetSpriteSheet(CommonPrefab.GetAchieveDecimalSprites(_state));
		}
	}
}
