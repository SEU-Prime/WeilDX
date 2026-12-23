using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class CirclePointRewardExData : SerializeBase
	{
		public int circlePoint;

		public RewardItemType rewardType;

		public int rewardId;

		public int num;

		public CirclePointRewardExData()
		{
			circlePoint = 0;
			rewardType = RewardItemType.Partner;
			rewardId = 0;
			num = 0;
		}

		public static explicit operator Manager.MaiStudio.CirclePointRewardExData(CirclePointRewardExData sz)
		{
			Manager.MaiStudio.CirclePointRewardExData circlePointRewardExData = new Manager.MaiStudio.CirclePointRewardExData();
			circlePointRewardExData.Init(sz);
			return circlePointRewardExData;
		}

		public override void AddPath(string parentPath)
		{
		}
	}
}
