using UnityEngine;

public class BonusObject : MonoBehaviour
{
	[SerializeField]
	private GameObject _numBonusObject;

	public GameObject GetNumBonusObject()
	{
		return _numBonusObject;
	}
}
