using Manager.MaiStudio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FestaFinalResultAssetController : MonoBehaviour
{
	[SerializeField]
	private Image festaImage;

	[SerializeField]
	private Image festaRightsImage;

	[SerializeField]
	private TextMeshProUGUI festaTitle;

	public void SetFestaImage(FestaData festaData)
	{
		Texture2D festaTexture2D = AssetManager.Instance().GetFestaTexture2D(festaData.finalResultFile);
		Sprite sprite = Sprite.Create(festaTexture2D, new Rect(0f, 0f, festaTexture2D.width, festaTexture2D.height), new Vector2(0.5f, 0.5f));
		festaImage.sprite = sprite;
	}

	public void SetFestaRightsImage(FestaData festaData)
	{
		Texture2D festaRightsTexture2D = AssetManager.Instance().GetFestaRightsTexture2D(festaData.rightFile);
		if (!(festaRightsTexture2D == null))
		{
			Sprite sprite = Sprite.Create(festaRightsTexture2D, new Rect(0f, 0f, festaRightsTexture2D.width, festaRightsTexture2D.height), new Vector2(0.5f, 0.5f));
			festaRightsImage.sprite = sprite;
		}
	}

	public void SetFestaTitle(string title)
	{
		festaTitle.SetText(title);
	}
}
