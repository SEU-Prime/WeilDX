using DB;
using TMPro;
using UnityEngine;

public class MaiMaileAcquisitionPlate : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI maiMaileText;

	[SerializeField]
	private TextMeshProUGUI numText;

	private void Start()
	{
		maiMaileText.SetText(ShopTextID.MaiMaile.GetName());
	}

	public void SetMaiMaileNum(int num)
	{
		numText.text = num.ToString();
	}
}
