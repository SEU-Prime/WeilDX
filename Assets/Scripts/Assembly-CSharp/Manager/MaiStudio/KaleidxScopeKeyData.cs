using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class KaleidxScopeKeyData : AccessorBase
	{
		public StringID name { get; private set; }

		public StringID gateName { get; private set; }

		public StringID eventName { get; private set; }

		public StringID releaseTagName { get; private set; }

		public StringID netOpenName { get; private set; }

		public int priority { get; private set; }

		public string dataName { get; private set; }

		public KaleidxScopeKeyData()
		{
			name = new StringID();
			gateName = new StringID();
			eventName = new StringID();
			releaseTagName = new StringID();
			netOpenName = new StringID();
			priority = 0;
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.KaleidxScopeKeyData sz)
		{
			name = (StringID)sz.name;
			gateName = (StringID)sz.gateName;
			eventName = (StringID)sz.eventName;
			releaseTagName = (StringID)sz.releaseTagName;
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
