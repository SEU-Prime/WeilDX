using DB;
using TMPro;
using UnityEngine;

public class ShopCard : MonoBehaviour
{
	[SerializeField]
	private bool mainCard;

	[SerializeField]
	private TextMeshProUGUI caption;

	private void Start()
	{
		if (mainCard)
		{
			caption.SetText(ShopTextID.ShopCaption.GetName());
		}
		else
		{
			caption.SetText(ShopTextID.ShopCaptionMini.GetName());
		}
	}

	private void Update()
	{
	}

	public void SetVisable(bool visable)
	{
		base.gameObject.SetActive(visable);
	}
}
