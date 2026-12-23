using TMPro;
using UnityEngine;

public class PresentTarget : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI targetNum;

	public void SetTargetNum(int num)
	{
		targetNum.text = num.ToString();
	}
}
