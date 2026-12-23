using System;
using System.Collections.Generic;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class CirclePointRewardData : SerializeBase, ISerialize
	{
		public StringID name;

		public List<CirclePointRewardExData> CirclePointRewardExDatas;

		public int priority;

		public string dataName;

		public CirclePointRewardData()
		{
			name = new StringID();
			CirclePointRewardExDatas = new List<CirclePointRewardExData>();
			priority = 0;
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.CirclePointRewardData(CirclePointRewardData sz)
		{
			Manager.MaiStudio.CirclePointRewardData circlePointRewardData = new Manager.MaiStudio.CirclePointRewardData();
			circlePointRewardData.Init(sz);
			return circlePointRewardData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			foreach (CirclePointRewardExData circlePointRewardExData in CirclePointRewardExDatas)
			{
				circlePointRewardExData.AddPath(parentPath);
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
