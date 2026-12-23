using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class FestaRankingRewardExData : SerializeBase
	{
		public int rankLimit;

		public RewardItemType rewardType;

		public int rewardId;

		public int num;

		public bool rewardOnWin;

		public bool noDuplicateReceipt;

		public FestaRankingRewardExData()
		{
			rankLimit = 0;
			rewardType = RewardItemType.Partner;
			rewardId = 0;
			num = 0;
			rewardOnWin = false;
			noDuplicateReceipt = false;
		}

		public static explicit operator Manager.MaiStudio.FestaRankingRewardExData(FestaRankingRewardExData sz)
		{
			Manager.MaiStudio.FestaRankingRewardExData festaRankingRewardExData = new Manager.MaiStudio.FestaRankingRewardExData();
			festaRankingRewardExData.Init(sz);
			return festaRankingRewardExData;
		}

		public override void AddPath(string parentPath)
		{
		}
	}
}
