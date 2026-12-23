using UnityEngine;
using UnityEngine.UI;

public class KiraFrameImage : Image
{
	[SerializeField]
	private Texture2D _subTexture;

	[SerializeField]
	private Texture2D _patternTexture;

	private readonly int SubTextureID = Shader.PropertyToID("_SubTex");

	private readonly int PatternTextureID = Shader.PropertyToID("_PatternTex");

	public void SetSourceImage(Texture2D tex)
	{
		if (tex != null)
		{
			base.sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), Vector2.zero);
		}
	}

	private void UpdateKira()
	{
		if (material != null)
		{
			material.SetTexture(SubTextureID, _subTexture);
		}
	}

	public void SetSubTexImage(Texture2D tex)
	{
		if (tex != null)
		{
			_subTexture = tex;
			UpdateKira();
		}
	}

	private void UpdatePattern()
	{
		if (material != null)
		{
			material.SetTexture(PatternTextureID, _patternTexture);
		}
	}

	public void SetPatternTexImage(Texture2D tex)
	{
		if (tex != null)
		{
			_patternTexture = tex;
			UpdatePattern();
		}
	}
}
