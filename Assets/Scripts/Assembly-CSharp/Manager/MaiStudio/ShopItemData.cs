using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class ShopItemData : AccessorBase
	{
		public StringID name { get; private set; }

		public StringID shopItemCategoryName { get; private set; }

		public int itemId { get; private set; }

		public StringID releaseTagName { get; private set; }

		public int itemCost { get; private set; }

		public int itemStock { get; private set; }

		public int exchangeNum { get; private set; }

		public StringID eventName { get; private set; }

		public bool inGameVisable { get; private set; }

		public bool stockVisable { get; private set; }

		public StringID netOpenName { get; private set; }

		public int priority { get; private set; }

		public string dataName { get; private set; }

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

		public void Init(Manager.MaiStudio.Serialize.ShopItemData sz)
		{
			name = (StringID)sz.name;
			shopItemCategoryName = (StringID)sz.shopItemCategoryName;
			itemId = sz.itemId;
			releaseTagName = (StringID)sz.releaseTagName;
			itemCost = sz.itemCost;
			itemStock = sz.itemStock;
			exchangeNum = sz.exchangeNum;
			eventName = (StringID)sz.eventName;
			inGameVisable = sz.inGameVisable;
			stockVisable = sz.stockVisable;
			netOpenName = (StringID)sz.netOpenName;
			priority = sz.priority;
			dataName = sz.dataName;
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
