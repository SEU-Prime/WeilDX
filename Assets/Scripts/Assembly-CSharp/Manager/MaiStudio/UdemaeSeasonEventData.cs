using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class UdemaeSeasonEventData : AccessorBase
	{
		public StringID name { get; private set; }

		public int seasonNo { get; private set; }

		public StringID openEventId { get; private set; }

		public StringID resultEventId { get; private set; }

		public StringID netOpenName { get; private set; }

		public string dataName { get; private set; }

		public UdemaeSeasonEventData()
		{
			name = new StringID();
			seasonNo = 0;
			openEventId = new StringID();
			resultEventId = new StringID();
			netOpenName = new StringID();
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.UdemaeSeasonEventData sz)
		{
			name = (StringID)sz.name;
			seasonNo = sz.seasonNo;
			openEventId = (StringID)sz.openEventId;
			resultEventId = (StringID)sz.resultEventId;
			netOpenName = (StringID)sz.netOpenName;
			dataName = sz.dataName;
		}

		public int GetID()
		{
			return name.id;
		}

		public void SetPriority(int pri)
		{
		}

		public bool IsDisable()
		{
			return false;
		}
	}
}
