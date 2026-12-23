using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class MissionMusicConditionData : AccessorBase
	{
		public StringID name { get; private set; }

		public int RatingUnder { get; private set; }

		public int RatingMax { get; private set; }

		public StringID musicLevelID { get; private set; }

		public RankID RankID { get; private set; }

		public string dataName { get; private set; }

		public MissionMusicConditionData()
		{
			name = new StringID();
			RatingUnder = 0;
			RatingMax = 0;
			musicLevelID = new StringID();
			RankID = RankID.D;
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.MissionMusicConditionData sz)
		{
			name = (StringID)sz.name;
			RatingUnder = sz.RatingUnder;
			RatingMax = sz.RatingMax;
			musicLevelID = (StringID)sz.musicLevelID;
			RankID = sz.RankID;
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
