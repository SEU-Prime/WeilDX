using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class ShopItemData : SerializeBase, ISerialize
	{
		public StringID name;

		public StringID shopItemCategoryName;

		public int itemId;

		public StringID releaseTagName;

		public int itemCost;

		public int itemStock;

		public int exchangeNum;

		public StringID eventName;

		public bool inGameVisable;

		public bool stockVisable;

		public StringID netOpenName;

		public int priority;

		public string dataName;

		public ShopItemData()
		{
			name = new StringID();
			shopItemCategoryName = new StringID();
			itemId = 0;
			releaseTagName = new StringID();
			itemCost = 0;
			itemStock = 0;
			exchangeNum = 0;
			eventName = new StringID();
			inGameVisable = false;
			stockVisable = false;
			netOpenName = new StringID();
			priority = 0;
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.ShopItemData(ShopItemData sz)
		{
			Manager.MaiStudio.ShopItemData shopItemData = new Manager.MaiStudio.ShopItemData();
			shopItemData.Init(sz);
			return shopItemData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			shopItemCategoryName.AddPath(parentPath);
			releaseTagName.AddPath(parentPath);
			eventName.AddPath(parentPath);
			netOpenName.AddPath(parentPath);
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
