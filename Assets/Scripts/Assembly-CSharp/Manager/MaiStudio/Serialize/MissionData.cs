using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class MissionData : SerializeBase, ISerialize
	{
		public StringID name;

		public MissionTypeID MissionType;

		public MissionLevelID MissionLevel;

		public PresentTypeID PresentType;

		public int Count;

		public StringID eventName;

		public string dataName;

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

		public static explicit operator Manager.MaiStudio.MissionData(MissionData sz)
		{
			Manager.MaiStudio.MissionData missionData = new Manager.MaiStudio.MissionData();
			missionData.Init(sz);
			return missionData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			eventName.AddPath(parentPath);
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
