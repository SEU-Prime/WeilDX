using System.Collections.Generic;
using System.Collections.ObjectModel;
using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class FestaRankingRewardData : AccessorBase
	{
		public StringID name { get; private set; }

		public ReadOnlyCollection<FestaRankingRewardExData> FestaRankingRewardExDatas { get; private set; }

		public int priority { get; private set; }

		public string dataName { get; private set; }

		public FestaRankingRewardData()
		{
			name = new StringID();
			FestaRankingRewardExDatas = new ReadOnlyCollection<FestaRankingRewardExData>(new List<FestaRankingRewardExData>());
			priority = 0;
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.FestaRankingRewardData sz)
		{
			name = (StringID)sz.name;
			List<FestaRankingRewardExData> list = new List<FestaRankingRewardExData>();
			foreach (Manager.MaiStudio.Serialize.FestaRankingRewardExData festaRankingRewardExData in sz.FestaRankingRewardExDatas)
			{
				list.Add((FestaRankingRewardExData)festaRankingRewardExData);
			}
			FestaRankingRewardExDatas = new ReadOnlyCollection<FestaRankingRewardExData>(list);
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
