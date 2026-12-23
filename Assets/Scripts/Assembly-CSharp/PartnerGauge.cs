using TMPro;
using UnityEngine;

public class PartnerGauge : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI intimateNum;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SetIntimateNum(int intimate)
	{
		intimate = Mathf.Clamp(intimate, 0, 99999);
		intimateNum.text = intimate.ToString();
	}
}
