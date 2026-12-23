using System.Collections.Generic;
using UnityEngine;

public class BonusParts : MonoBehaviour
{
	[SerializeField]
	private Animator _animator;

	[SerializeField]
	private List<BonusObject> _bonusObjectList;

	[SerializeField]
	private GameObject _effectObject;

	public BonusObject GetBonusObject(int index)
	{
		return _bonusObjectList[index];
	}

	public GameObject GetNumBonusObject(int index)
	{
		return _bonusObjectList[index].GetNumBonusObject();
	}

	public void SetActiveBonusObjectChild(bool isActive)
	{
		for (int i = 0; i < _bonusObjectList.Count; i++)
		{
			_bonusObjectList[i].gameObject.SetActive(isActive);
		}
	}

	public void SetActiveBonusObject(bool isActive, int index)
	{
		_bonusObjectList[index].gameObject.SetActive(isActive);
	}

	public void SetActiveEffect(bool isActive)
	{
		_effectObject.SetActive(isActive);
	}

	public void PlayBonusParts(string key, int layer, float normalizedTime)
	{
		_animator.Play(key, layer, normalizedTime);
	}
}
