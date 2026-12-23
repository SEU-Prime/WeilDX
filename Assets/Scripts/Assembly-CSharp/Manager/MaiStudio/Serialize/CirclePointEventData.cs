using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class CirclePointEventData : SerializeBase, ISerialize
	{
		public StringID name;

		public StringID circlePointRewardName;

		public int year;

		public int month;

		public int priority;

		public string dataName;

		public CirclePointEventData()
		{
			name = new StringID();
			circlePointRewardName = new StringID();
			year = 0;
			month = 0;
			priority = 0;
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.CirclePointEventData(CirclePointEventData sz)
		{
			Manager.MaiStudio.CirclePointEventData circlePointEventData = new Manager.MaiStudio.CirclePointEventData();
			circlePointEventData.Init(sz);
			return circlePointEventData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			circlePointRewardName.AddPath(parentPath);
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
