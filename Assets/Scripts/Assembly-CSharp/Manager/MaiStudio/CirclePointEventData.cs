using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class CirclePointEventData : AccessorBase
	{
		public StringID name { get; private set; }

		public StringID circlePointRewardName { get; private set; }

		public int year { get; private set; }

		public int month { get; private set; }

		public int priority { get; private set; }

		public string dataName { get; private set; }

		public CirclePointEventData()
		{
			name = new StringID();
			circlePointRewardName = new StringID();
			year = 0;
			month = 0;
			priority = 0;
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.CirclePointEventData sz)
		{
			name = (StringID)sz.name;
			circlePointRewardName = (StringID)sz.circlePointRewardName;
			year = sz.year;
			month = sz.month;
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
