using UnityEngine;

namespace Monitor.AdvertiseCommercial
{
	public class AdvertiseCommercialMonitor : MonitorBase
	{
		[SerializeField]
		[Header("ムービーマスク")]
		private GameObject _movieMaskObj;

		private SpriteRenderer _movieMaskSprite;

		private float _movieMaskAlpha;

		[SerializeField]
		private SpriteRenderer _movieSprite;

		public override void Initialize(int monIndex, bool active)
		{
			base.Initialize(monIndex, active);
			_movieMaskSprite = _movieMaskObj.GetComponent<SpriteRenderer>();
			_movieMaskSprite.color = new Color(0f, 0f, 0f, 0f);
		}

		public override void ViewUpdate()
		{
		}

		public void SetMovieSize(uint height, uint width)
		{
			_movieSprite.size = new Vector2(width, height);
		}

		public void SetMovieMaterial(Material material)
		{
			_movieSprite.material = material;
		}
	}
}
