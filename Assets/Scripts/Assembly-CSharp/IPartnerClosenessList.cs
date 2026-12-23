using Manager.UserDatas;

public interface IPartnerClosenessList
{
	bool HasPartnerClosenessData(int monitorId, int partnerId, out UserPartnerCloseness outPartnerClosenessesData);

	void UpdatePresentRoomButtonVisable(int monitorId);

	void InitializePartnerPresent(int monitorId);

	bool HasNextReward(int monitorId, int partnerId, out int presentTargetIntimate);
}
