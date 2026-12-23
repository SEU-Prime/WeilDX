using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class FestaSideData : AccessorBase
	{
		public StringID name { get; private set; }

		public Color24 color { get; private set; }

		public Color24 colorLed { get; private set; }

		public RewardItemType rewardType { get; private set; }

		public int rewardId { get; private set; }

		public StringID festaRankingRewardList { get; private set; }

		public int priority { get; private set; }

		public string dataName { get; private set; }

		public FestaSideData()
		{
			name = new StringID();
			color = new Color24();
			colorLed = new Color24();
			rewardType = RewardItemType.Partner;
			rewardId = 0;
			festaRankingRewardList = new StringID();
			priority = 0;
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.FestaSideData sz)
		{
			name = (StringID)sz.name;
			color = (Color24)sz.color;
			colorLed = (Color24)sz.colorLed;
			rewardType = sz.rewardType;
			rewardId = sz.rewardId;
			festaRankingRewardList = (StringID)sz.festaRankingRewardList;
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
