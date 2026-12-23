using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class FestaSideData : SerializeBase, ISerialize
	{
		public StringID name;

		public Color24 color;

		public Color24 colorLed;

		public RewardItemType rewardType;

		public int rewardId;

		public StringID festaRankingRewardList;

		public int priority;

		public string dataName;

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

		public static explicit operator Manager.MaiStudio.FestaSideData(FestaSideData sz)
		{
			Manager.MaiStudio.FestaSideData festaSideData = new Manager.MaiStudio.FestaSideData();
			festaSideData.Init(sz);
			return festaSideData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			color.AddPath(parentPath);
			colorLed.AddPath(parentPath);
			festaRankingRewardList.AddPath(parentPath);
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
