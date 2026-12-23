using DB;
using UnityEngine;

public class CircleEffectController : MonoBehaviour
{
	[SerializeField]
	private ToggleChildController rainbow;

	[SerializeField]
	private ToggleChildController gold;

	private ToggleChildController current;

	public void SetCircleClass(CircleClassID classId)
	{
		rainbow.gameObject.SetActive(value: false);
		gold.gameObject.SetActive(value: false);
		switch (classId)
		{
		case CircleClassID.Rainbow:
			current = rainbow;
			break;
		case CircleClassID.Gold:
			current = gold;
			break;
		default:
			current = null;
			break;
		}
		if (current != null)
		{
			current.gameObject.SetActive(value: true);
		}
	}

	public void SetAnimationActive(bool isActive)
	{
		if (!(current == null))
		{
			current.SetActiveChild(0, isActive);
			current.SetActiveChild(1, !isActive);
		}
	}
}
