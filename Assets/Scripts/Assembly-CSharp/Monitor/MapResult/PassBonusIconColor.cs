using UnityEngine;

namespace Monitor.MapResult
{
	public class PassBonusIconColor
	{
		public enum PassBonusIconColorType
		{
			Bronze,
			Gold,
			Omake,
			Platinum,
			Silver,
			Common
		}

		public Color circle01 = new Color(1f, 0.82353f, 0.43922f);

		public Color circle02 = new Color(1f, 1f, 1f);

		public Color circle03 = new Color(1f, 0.9451f, 0.55686f);

		public Color star01 = new Color(1f, 0.8784314f, 0f);

		public Color star02 = new Color(1f, 57f / 85f, 0f);

		public PassBonusIconColorType colorType = PassBonusIconColorType.Common;

		public PassBonusIconColor()
		{
			circle01.r = 1f;
			circle01.g = 0.82353f;
			circle01.b = 0.43922f;
			circle02.r = 1f;
			circle02.g = 1f;
			circle02.b = 1f;
			circle03.r = 1f;
			circle03.g = 0.9451f;
			circle03.b = 0.55686f;
			star01.r = 1f;
			star01.g = 0.8784314f;
			star01.b = 0f;
			star02.r = 1f;
			star02.g = 0.8784314f;
			star02.b = 0f;
			colorType = PassBonusIconColorType.Common;
		}
	}
}
