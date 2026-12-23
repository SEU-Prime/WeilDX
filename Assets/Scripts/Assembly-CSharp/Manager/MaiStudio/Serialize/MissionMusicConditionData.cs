using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class MissionMusicConditionData : SerializeBase, ISerialize
	{
		public StringID name;

		public int RatingUnder;

		public int RatingMax;

		public StringID musicLevelID;

		public RankID RankID;

		public string dataName;

		public MissionMusicConditionData()
		{
			name = new StringID();
			RatingUnder = 0;
			RatingMax = 0;
			musicLevelID = new StringID();
			RankID = RankID.D;
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.MissionMusicConditionData(MissionMusicConditionData sz)
		{
			Manager.MaiStudio.MissionMusicConditionData missionMusicConditionData = new Manager.MaiStudio.MissionMusicConditionData();
			missionMusicConditionData.Init(sz);
			return missionMusicConditionData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			musicLevelID.AddPath(parentPath);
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
