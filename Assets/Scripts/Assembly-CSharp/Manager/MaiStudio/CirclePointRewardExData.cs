using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class CirclePointRewardExData : AccessorBase
	{
		public int circlePoint { get; private set; }

		public RewardItemType rewardType { get; private set; }

		public int rewardId { get; private set; }

		public int num { get; private set; }

		public CirclePointRewardExData()
		{
			circlePoint = 0;
			rewardType = RewardItemType.Partner;
			rewardId = 0;
			num = 0;
		}

		public void Init(Manager.MaiStudio.Serialize.CirclePointRewardExData sz)
		{
			circlePoint = sz.circlePoint;
			rewardType = sz.rewardType;
			rewardId = sz.rewardId;
			num = sz.num;
		}
	}
}
