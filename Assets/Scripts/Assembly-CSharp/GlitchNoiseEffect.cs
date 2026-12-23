using UnityEngine;

[ExecuteInEditMode]
public class GlitchNoiseEffect : MonoBehaviour
{
	private Material glitchMaterial;

	private float _lineThickness;

	private float _speed;

	private float _noiseValue;

	private bool _isEnd;

	public bool _isActive;

	protected void OnDestroy()
	{
		if (glitchMaterial != null)
		{
			Object.Destroy(glitchMaterial);
			glitchMaterial = null;
		}
	}

	public void Initialize(Shader shader, float lineThickness, float speed)
	{
		if (shader == null)
		{
			base.enabled = false;
			return;
		}
		glitchMaterial = new Material(shader);
		_lineThickness = lineThickness;
		_speed = speed;
	}

	public void SetActive(bool isActive)
	{
		if (_isActive != isActive)
		{
			_isActive = isActive;
		}
	}

	public void SetIsEnd(bool isEnd)
	{
		if (_isEnd != isEnd)
		{
			_isEnd = isEnd;
		}
	}

	public void SetNoiseValue(float noiseValue)
	{
		if (_noiseValue != noiseValue)
		{
			_noiseValue = noiseValue;
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!_isActive || _isEnd)
		{
			Graphics.Blit(source, destination);
		}
		else if (glitchMaterial != null)
		{
			if (_noiseValue < 0f)
			{
				_noiseValue = 0f;
			}
			glitchMaterial.SetFloat("_LineThickness", _lineThickness);
			glitchMaterial.SetFloat("_Intensity", _noiseValue);
			glitchMaterial.SetFloat("_Speed", _speed);
			Graphics.Blit(source, destination, glitchMaterial);
		}
	}
}
