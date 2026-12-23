using System.Collections.Generic;
using MAI2.Util;
using UnityEngine;

namespace Manager
{
	public class SpecialEffectManager : Singleton<SpecialEffectManager>
	{
		public enum EffectType
		{
			UI_KLD_Timer,
			TimerEnd,
			UI_KLD_bluescreen,
			ChangeKaleidxLife,
			AllMiss,
			UI_KLD_ExtraTrack,
			End
		}

		public enum EffectSequenceType
		{
			None,
			KaleidxLoseEvent,
			KaleidxLastBoss,
			ExTrack,
			End
		}

		private EffectSequenceType _effectSequenceType;

		private Dictionary<EffectType, SpecialEffectBase> _specialEffectDic = new Dictionary<EffectType, SpecialEffectBase>();

		private bool _isInitializeSpecialEffect;

		public EffectSequenceType effectSequenceType => _effectSequenceType;

		public void Initialize()
		{
			_isInitializeSpecialEffect = false;
			_effectSequenceType = EffectSequenceType.None;
			_specialEffectDic.Clear();
		}

		public void SetIsInitializeSpecialEffect(bool isInitializeSpecialEffect)
		{
			_isInitializeSpecialEffect = isInitializeSpecialEffect;
		}

		public bool IsInitializeSpecialEffect()
		{
			return _isInitializeSpecialEffect;
		}

		public void SetEffectSequenceType(EffectSequenceType effectSequenceType)
		{
			_effectSequenceType = effectSequenceType;
		}

		public EffectSequenceType GetEffectSequenceType()
		{
			return _effectSequenceType;
		}

		public bool IsFinishedKaleidxSpecialEffect()
		{
			bool flag = true;
			if (!_isInitializeSpecialEffect)
			{
				return false;
			}
			switch (_effectSequenceType)
			{
			case EffectSequenceType.KaleidxLoseEvent:
				flag = _specialEffectDic[EffectType.UI_KLD_bluescreen].IsEnd();
				break;
			case EffectSequenceType.KaleidxLastBoss:
				flag = _specialEffectDic[EffectType.ChangeKaleidxLife].IsEnd();
				if (flag)
				{
					Singleton<GamePlayManager>.Instance.SetPauseGame(flag: false);
					DeleteEffectObject(EffectType.UI_KLD_Timer);
				}
				break;
			case EffectSequenceType.ExTrack:
				flag = _specialEffectDic[EffectType.UI_KLD_ExtraTrack].IsEnd();
				if (flag)
				{
					Singleton<GamePlayManager>.Instance.SetWaitStartGame(flag: false);
				}
				break;
			default:
				flag = false;
				break;
			}
			return flag;
		}

		public void InitializeEffect(EffectType effectType, int PlayerID, GameObject parent, GameObject parent2 = null)
		{
			SpecialEffectBase value = null;
			bool flag = true;
			if (!_specialEffectDic.TryGetValue(effectType, out value))
			{
				flag = false;
			}
			GameObject specialEffectPrefab = AssetManager.Instance().GetSpecialEffectPrefab(effectType.ToString());
			if (specialEffectPrefab != null && parent != null)
			{
				SpecialEffectObjBase component = Object.Instantiate(specialEffectPrefab, parent.transform).GetComponent<SpecialEffectObjBase>();
				if (!(component != null))
				{
					return;
				}
				if (!flag)
				{
					SpecialEffectBase specialEffectBase = null;
					switch (effectType)
					{
					case EffectType.UI_KLD_Timer:
						specialEffectBase = new KaleidxTimer();
						break;
					case EffectType.UI_KLD_bluescreen:
						specialEffectBase = new KaleidxNoiseEffect();
						break;
					case EffectType.UI_KLD_ExtraTrack:
						specialEffectBase = new KaleidxExTrack();
						break;
					}
					if (specialEffectBase != null)
					{
						specialEffectBase.initialize(effectType, component, PlayerID);
						_specialEffectDic.Add(effectType, specialEffectBase);
					}
				}
				else
				{
					value.AddEffect(component, PlayerID);
				}
			}
			else if (!flag)
			{
				SpecialEffectBase specialEffectBase2 = null;
				if (effectType == EffectType.ChangeKaleidxLife)
				{
					specialEffectBase2 = new ChangeLifeGauge();
					specialEffectBase2.initialize(effectType, parent, PlayerID);
				}
				if (specialEffectBase2 != null)
				{
					_specialEffectDic.Add(effectType, specialEffectBase2);
				}
			}
			else if (effectType == EffectType.ChangeKaleidxLife)
			{
				value.initialize(effectType, parent, PlayerID);
			}
		}

		public void SetActiveEffect(EffectType effectType, int monitorIndex, bool isActive)
		{
			switch (effectType)
			{
			case EffectType.UI_KLD_bluescreen:
				if (Singleton<KaleidxScopeManager>.Instance.IsEnableLoseEventWatch())
				{
					if (_specialEffectDic.TryGetValue(effectType, out var value3))
					{
						value3.SetActive(isActive);
					}
				}
				else
				{
					Singleton<GamePlayManager>.Instance.SetSkipGame(flag: true);
				}
				break;
			case EffectType.AllMiss:
				GameManager.AutoPlay = GameManager.AutoPlayMode.Miss;
				GameManager.IsSafeLife = true;
				break;
			case EffectType.ChangeKaleidxLife:
			{
				if (_specialEffectDic.TryGetValue(effectType, out var value2))
				{
					value2.SetActive(isActive);
				}
				break;
			}
			default:
			{
				if (_specialEffectDic.TryGetValue(effectType, out var value))
				{
					value.SetActive(isActive);
				}
				break;
			}
			case EffectType.UI_KLD_ExtraTrack:
				break;
			}
		}

		public void DeleteEffectObject(EffectType effectType)
		{
			if (_specialEffectDic.TryGetValue(effectType, out var value))
			{
				value.DeleteEffect();
				_specialEffectDic.Remove(effectType);
			}
		}
	}
}
