using DB;
using TMPro;
using UI;
using UnityEngine;

public class CircleRankController : MonoBehaviour
{
	[SerializeField]
	private MultipleImage circleRankPlate;

	[SerializeField]
	private TextMeshProUGUI circleNameText;

	public void SetCircleClassColor(CircleClassID circleClassID)
	{
		if (!(circleRankPlate == null))
		{
			circleRankPlate.ChangeSprite(circleClassID.GetEnumValue());
		}
	}

	public void SetCircleName(string circleName)
	{
		circleNameText.text = circleName;
	}
}
