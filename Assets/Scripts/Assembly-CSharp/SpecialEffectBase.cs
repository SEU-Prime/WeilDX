using Manager;
using UnityEngine;

public class SpecialEffectBase
{
	private SpecialEffectManager.EffectType _effectType;

	private SpecialEffectObjBase[] _effect = new SpecialEffectObjBase[2];

	public virtual void initialize(SpecialEffectManager.EffectType effectType, SpecialEffectObjBase effect, int monitorIndex)
	{
		_effectType = effectType;
		effect.Initialize();
		AddEffect(effect, monitorIndex);
	}

	public virtual void initialize(SpecialEffectManager.EffectType effectType, GameObject gameObject, int monitorIndex)
	{
		_effectType = effectType;
	}

	public virtual void initialize(SpecialEffectManager.EffectType effectType, int monitorIndex)
	{
		_effectType = effectType;
	}

	public virtual void AddEffect(SpecialEffectObjBase effect, int monitorIndex)
	{
		_effect[monitorIndex] = effect;
	}

	public virtual void SetActive(bool isActive)
	{
		for (int i = 0; i < _effect.Length; i++)
		{
			if (_effect[i] != null && _effect[i].IsActive != isActive)
			{
				_effect[i].SetActive(isActive);
			}
		}
	}

	public virtual void DeleteEffect()
	{
		for (int i = 0; i < _effect.Length; i++)
		{
			if (_effect[i] != null)
			{
				_effect[i].DeleteEffect();
				Object.Destroy(_effect[i].gameObject);
				_effect[i] = null;
			}
		}
	}

	public virtual bool IsEnd()
	{
		bool result = true;
		for (int i = 0; i < _effect.Length; i++)
		{
			if (_effect[i] != null && !_effect[i].IsEnd)
			{
				return false;
			}
		}
		return result;
	}

	public SpecialEffectObjBase[] GetEffect()
	{
		return _effect;
	}
}
