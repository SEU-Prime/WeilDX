using System.Collections.Generic;
using UnityEngine;

public class BonusWindow : MonoBehaviour
{
	[SerializeField]
	private Animator _Animator;

	[SerializeField]
	private List<BonusParts> _BonusPartsObjList;

	public int GetBonusPartsCount()
	{
		return _BonusPartsObjList.Count;
	}

	public Animator GetAnimater()
	{
		return _Animator;
	}

	public BonusObject GetBonusObject(int index, int type)
	{
		return _BonusPartsObjList[index].GetBonusObject(type);
	}

	public GameObject GetNumBonusObject(int index, int NumBonusObjIndex)
	{
		return _BonusPartsObjList[index].GetNumBonusObject(NumBonusObjIndex);
	}

	public void Play(string key, int layer, float normalizedTime)
	{
		_Animator.Play(key, layer, normalizedTime);
	}

	public void SetActiveBonusObjectChild(bool isActive, int index)
	{
		_BonusPartsObjList[index].SetActiveBonusObjectChild(isActive);
	}

	public void SetActiveBonusObject(bool isActive, int index)
	{
		_BonusPartsObjList[index].SetActiveBonusObject(isActive, index);
	}

	public void SetActiveEffect(bool isActive, int index)
	{
		_BonusPartsObjList[index].SetActiveEffect(isActive);
	}

	public void PlayAnimationBonusParts(int index, string key, int layer, float normalizedTime)
	{
		_BonusPartsObjList[index].PlayBonusParts(key, layer, normalizedTime);
	}
}
