using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class KaleidxScopeCourseData : AccessorBase
	{
		public StringID name { get; private set; }

		public StringID gateName { get; private set; }

		public StringID keyName { get; private set; }

		public StringID musicGroup01Name { get; private set; }

		public StringID musicGroup02Name { get; private set; }

		public StringID musicGroup03Name { get; private set; }

		public StringID getMusicName { get; private set; }

		public string clearMessage { get; private set; }

		public StringID iconName { get; private set; }

		public StringID eventName { get; private set; }

		public StringID netOpenName { get; private set; }

		public int priority { get; private set; }

		public string dataName { get; private set; }

		public KaleidxScopeCourseData()
		{
			name = new StringID();
			gateName = new StringID();
			keyName = new StringID();
			musicGroup01Name = new StringID();
			musicGroup02Name = new StringID();
			musicGroup03Name = new StringID();
			getMusicName = new StringID();
			clearMessage = "";
			iconName = new StringID();
			eventName = new StringID();
			netOpenName = new StringID();
			priority = 0;
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.KaleidxScopeCourseData sz)
		{
			name = (StringID)sz.name;
			gateName = (StringID)sz.gateName;
			keyName = (StringID)sz.keyName;
			musicGroup01Name = (StringID)sz.musicGroup01Name;
			musicGroup02Name = (StringID)sz.musicGroup02Name;
			musicGroup03Name = (StringID)sz.musicGroup03Name;
			getMusicName = (StringID)sz.getMusicName;
			clearMessage = sz.clearMessage;
			iconName = (StringID)sz.iconName;
			eventName = (StringID)sz.eventName;
			netOpenName = (StringID)sz.netOpenName;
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
