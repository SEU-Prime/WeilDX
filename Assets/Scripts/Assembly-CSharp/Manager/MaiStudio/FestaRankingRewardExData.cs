using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class FestaRankingRewardExData : AccessorBase
	{
		public int rankLimit { get; private set; }

		public RewardItemType rewardType { get; private set; }

		public int rewardId { get; private set; }

		public int num { get; private set; }

		public bool rewardOnWin { get; private set; }

		public bool noDuplicateReceipt { get; private set; }

		public FestaRankingRewardExData()
		{
			rankLimit = 0;
			rewardType = RewardItemType.Partner;
			rewardId = 0;
			num = 0;
			rewardOnWin = false;
			noDuplicateReceipt = false;
		}

		public void Init(Manager.MaiStudio.Serialize.FestaRankingRewardExData sz)
		{
			rankLimit = sz.rankLimit;
			rewardType = sz.rewardType;
			rewardId = sz.rewardId;
			num = sz.num;
			rewardOnWin = sz.rewardOnWin;
			noDuplicateReceipt = sz.noDuplicateReceipt;
		}
	}
}
