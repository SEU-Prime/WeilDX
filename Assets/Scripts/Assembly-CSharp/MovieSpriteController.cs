using UnityEngine;

public class MovieSpriteController : MonoBehaviour
{
	[SerializeField]
	private GameObject _movieMaskObj;

	private SpriteRenderer _movieMaskSprite;

	[SerializeField]
	private SpriteRenderer _movieSprite;

	private void Awake()
	{
		_movieMaskSprite = _movieMaskObj.GetComponent<SpriteRenderer>();
		_movieMaskSprite.color = new Color(0f, 0f, 0f, 0f);
	}

	public void SetMovieSize(uint height, uint width)
	{
		_movieSprite.size = new Vector2(width, height);
		_movieSprite.transform.localScale = new Vector3(1080f / (float)width, 1080f / (float)height, 1f);
	}

	public void SetMaterial(Material material)
	{
		_movieSprite.material = material;
	}
}
