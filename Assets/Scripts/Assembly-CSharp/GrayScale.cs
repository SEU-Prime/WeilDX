using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(Image))]
public class GrayScale : UIBehaviour, IMaterialModifier
{
	private const string ShaderName = "WR/GrayScale";

	[SerializeField]
	private bool _isEnable;

	[SerializeField]
	private Image _image;

	private Graphic _graphic;

	public Graphic graphic => _graphic ?? (_graphic = GetComponent<Graphic>());

	static GrayScale()
	{
	}

	protected override void Start()
	{
		base.Start();
		_image = GetComponent<Image>();
		_image.material = new Material(Shader.Find("WR/GrayScale"));
		_image.material.SetTexture("_MainTex", _image.sprite.texture);
		GetModifiedMaterial(_image.material);
		ApplyGradient();
	}

	public void ApplyGradient()
	{
		_image.material.SetFloat(UIShaderPropertyID.On, _isEnable ? 1f : 0f);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		_image.material = null;
	}

	public Material GetModifiedMaterial(Material baseMaterial)
	{
		baseMaterial.SetFloat(UIShaderPropertyID.On, _isEnable ? 1f : 0f);
		return baseMaterial;
	}

	protected override void OnDidApplyAnimationProperties()
	{
		ApplyGradient();
		base.OnDidApplyAnimationProperties();
	}
}
