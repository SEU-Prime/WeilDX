using TMPro;
using UnityEngine;

public class ShopDisable : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI shopDisableText;

	public void SetShopDisableVisable(bool visable)
	{
		base.gameObject.SetActive(visable);
	}

	public void SetShopDisableText(string text)
	{
		shopDisableText.text = text;
	}
}
