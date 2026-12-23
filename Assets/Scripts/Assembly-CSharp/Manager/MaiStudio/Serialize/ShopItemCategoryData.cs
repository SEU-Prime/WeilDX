using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class ShopItemCategoryData : SerializeBase, ISerialize
	{
		public StringID name;

		public string genreName;

		public string genreNameTwoLine;

		public Color24 color;

		public string fileName;

		public int priority;

		public string dataName;

		public ShopItemCategoryData()
		{
			name = new StringID();
			genreName = "";
			genreNameTwoLine = "";
			color = new Color24();
			fileName = "";
			priority = 0;
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.ShopItemCategoryData(ShopItemCategoryData sz)
		{
			Manager.MaiStudio.ShopItemCategoryData shopItemCategoryData = new Manager.MaiStudio.ShopItemCategoryData();
			shopItemCategoryData.Init(sz);
			return shopItemCategoryData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			color.AddPath(parentPath);
		}

		public int GetID()
		{
			return name.id;
		}

		public void SetPriority(int pri)
		{
			priority = pri;
		}

		public bool IsDisable()
		{
			return false;
		}
	}
}
