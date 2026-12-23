using UnityEngine;

namespace UI
{
	public class FavoriteMusicButtonObject : CommonButtonObject
	{
		public enum SpriteType
		{
			OFF,
			ON
		}

		[SerializeField]
		private MultipleImage _multipleImage;

		private SpriteType _type;

		public SpriteType Type
		{
			get
			{
				return _type;
			}
			private set
			{
				_type = value;
				LedColors ledColor = ((_type == SpriteType.OFF) ? LedColors.Blue : LedColors.Advanced);
				ChangeColor(ledColor);
				_multipleImage.ChangeSprite((int)_type);
			}
		}

		public void UpdateFavoriteMusic(SpriteType spriteType)
		{
			Type = spriteType;
		}
	}
}
