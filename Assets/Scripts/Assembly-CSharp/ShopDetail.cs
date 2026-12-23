using DB;
using TMPro;
using UnityEngine;

public class ShopDetail : MonoBehaviour
{
	[SerializeField]
	private CustomTextScroll title;

	[SerializeField]
	private TextMeshProUGUI price;

	[SerializeField]
	[Header("MainCardのみ")]
	private TextMeshProUGUI remaining;

	private void Start()
	{
	}

	private void Update()
	{
		if ((bool)title)
		{
			title.ViewUpdate();
		}
	}

	public void SetVisable(bool visable)
	{
		base.gameObject.SetActive(visable);
	}

	public void SetTitle(string text)
	{
		if ((bool)title)
		{
			title.ResetPosition();
			title.SetData(text);
		}
	}

	public void SetPrice(int num)
	{
		if ((bool)price)
		{
			price.text = num.ToString();
		}
	}

	public void SetRemaining(int num)
	{
		if ((bool)remaining)
		{
			remaining.text = ShopTextID.Possession.GetName() + num;
		}
	}

	public void SetRemainingVisable(bool visable)
	{
		if ((bool)remaining)
		{
			remaining.gameObject.SetActive(visable);
		}
	}
}
