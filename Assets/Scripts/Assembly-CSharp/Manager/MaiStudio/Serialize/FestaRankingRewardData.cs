using System;
using System.Collections.Generic;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class FestaRankingRewardData : SerializeBase, ISerialize
	{
		public StringID name;

		public List<FestaRankingRewardExData> FestaRankingRewardExDatas;

		public int priority;

		public string dataName;

		public FestaRankingRewardData()
		{
			name = new StringID();
			FestaRankingRewardExDatas = new List<FestaRankingRewardExData>();
			priority = 0;
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.FestaRankingRewardData(FestaRankingRewardData sz)
		{
			Manager.MaiStudio.FestaRankingRewardData festaRankingRewardData = new Manager.MaiStudio.FestaRankingRewardData();
			festaRankingRewardData.Init(sz);
			return festaRankingRewardData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			foreach (FestaRankingRewardExData festaRankingRewardExData in FestaRankingRewardExDatas)
			{
				festaRankingRewardExData.AddPath(parentPath);
			}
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
