using System.Collections.Generic;
using System.Collections.ObjectModel;
using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class CirclePointRewardData : AccessorBase
	{
		public StringID name { get; private set; }

		public ReadOnlyCollection<CirclePointRewardExData> CirclePointRewardExDatas { get; private set; }

		public int priority { get; private set; }

		public string dataName { get; private set; }

		public CirclePointRewardData()
		{
			name = new StringID();
			CirclePointRewardExDatas = new ReadOnlyCollection<CirclePointRewardExData>(new List<CirclePointRewardExData>());
			priority = 0;
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.CirclePointRewardData sz)
		{
			name = (StringID)sz.name;
			List<CirclePointRewardExData> list = new List<CirclePointRewardExData>();
			foreach (Manager.MaiStudio.Serialize.CirclePointRewardExData circlePointRewardExData in sz.CirclePointRewardExDatas)
			{
				list.Add((CirclePointRewardExData)circlePointRewardExData);
			}
			CirclePointRewardExDatas = new ReadOnlyCollection<CirclePointRewardExData>(list);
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
