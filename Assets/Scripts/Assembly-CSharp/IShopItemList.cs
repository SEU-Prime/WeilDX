public interface IShopItemList
{
	bool IsShopItemBoundary(int monitorId, int diffIndex, out int overCount);

	CollectionData GetShopItemById(int monitorId, int targetId);

	CollectionData GetShopItem(int monitorId, int diffIndex);

	bool CanBuyItem(int monitorId, int index, out CollectionProcess.CannotBuyItemReason cannotBuyItemReason);

	int GetShopItemStock(int id, int monitorId);

	int GetUserItemStock(int id, int monitorId);
}
