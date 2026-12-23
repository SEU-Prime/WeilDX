using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class MissionData : AccessorBase
	{
		public StringID name { get; private set; }

		public MissionTypeID MissionType { get; private set; }

		public MissionLevelID MissionLevel { get; private set; }

		public PresentTypeID PresentType { get; private set; }

		public int Count { get; private set; }

		public StringID eventName { get; private set; }

		public string dataName { get; private set; }

		public MissionData()
		{
			name = new StringID();
			MissionType = MissionTypeID.Login;
			MissionLevel = MissionLevelID.Level1;
			PresentType = (PresentTypeID)0;
			Count = 0;
			eventName = new StringID();
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.MissionData sz)
		{
			name = (StringID)sz.name;
			MissionType = sz.MissionType;
			MissionLevel = sz.MissionLevel;
			PresentType = sz.PresentType;
			Count = sz.Count;
			eventName = (StringID)sz.eventName;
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
