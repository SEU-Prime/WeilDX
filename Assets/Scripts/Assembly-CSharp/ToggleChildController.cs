using UnityEngine;

public class ToggleChildController : MonoBehaviour
{
	[SerializeField]
	private GameObject[] childObjects;

	public void SetActiveAll(bool isActive)
	{
		GameObject[] array = childObjects;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(isActive);
		}
	}

	public void SetActiveChild(int index, bool isActive)
	{
		if (index >= 0 && index < childObjects.Length)
		{
			childObjects[index].SetActive(isActive);
		}
	}
}
