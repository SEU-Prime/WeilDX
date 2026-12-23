using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class ReleaseItemConditions : SerializeBase
	{
		public ReleaseConditionTrackKind kindTrack;

		public ReleaseConditionCreditKind kindCredit;

		public ReleaseConditionTotalKind kindTotal;

		public StringID partnerId;

		public StringID titleId;

		public StringID plateId;

		public StringID iconId;

		public StringID frameId;

		public StringID charaId;

		public StringID mapId;

		public StringID musicId;

		public StringID musicGroupId;

		public StringID musicGenreId;

		public HiSpeedTapTouchID hiSpeedTapTouchId;

		public HiSpeedSlideID hiSpeedSlideId;

		public MirrorModeID mirrorModeId;

		public OldGradeID oldGradeId;

		public GradeID gradeId;

		public RankID rankId;

		public SatelliteID satelliteId;

		public DifficultyID difficultyId;

		public TodohukenID todohukenId;

		public int param;

		public FcID fcId;

		public SyncID syncId;

		public DeluxeScoreID deluxeScoreId;

		public MoviebrightnessID moviebrightnessID;

		public StringsCollection allEquipTitles;

		public StringID matchingUserTitle;

		public bool boolParam;

		public ReleaseItemConditions()
		{
			kindTrack = ReleaseConditionTrackKind.None;
			kindCredit = ReleaseConditionCreditKind.None;
			kindTotal = ReleaseConditionTotalKind.None;
			partnerId = new StringID();
			titleId = new StringID();
			plateId = new StringID();
			iconId = new StringID();
			frameId = new StringID();
			charaId = new StringID();
			mapId = new StringID();
			musicId = new StringID();
			musicGroupId = new StringID();
			musicGenreId = new StringID();
			hiSpeedTapTouchId = HiSpeedTapTouchID.SPEED_10;
			hiSpeedSlideId = HiSpeedSlideID.SPEED_m10;
			mirrorModeId = MirrorModeID.NORMAL;
			oldGradeId = OldGradeID.SHOSINSHA;
			gradeId = GradeID.SHOSINSHA;
			rankId = RankID.D;
			satelliteId = SatelliteID.LEFT;
			difficultyId = DifficultyID.ANY;
			todohukenId = TodohukenID.AICHI;
			param = 0;
			fcId = FcID.None;
			syncId = SyncID.None;
			deluxeScoreId = DeluxeScoreID.STAR_0;
			moviebrightnessID = MoviebrightnessID.Bright_0;
			allEquipTitles = new StringsCollection();
			matchingUserTitle = new StringID();
			boolParam = false;
		}

		public static explicit operator Manager.MaiStudio.ReleaseItemConditions(ReleaseItemConditions sz)
		{
			Manager.MaiStudio.ReleaseItemConditions releaseItemConditions = new Manager.MaiStudio.ReleaseItemConditions();
			releaseItemConditions.Init(sz);
			return releaseItemConditions;
		}

		public override void AddPath(string parentPath)
		{
			partnerId.AddPath(parentPath);
			titleId.AddPath(parentPath);
			plateId.AddPath(parentPath);
			iconId.AddPath(parentPath);
			frameId.AddPath(parentPath);
			charaId.AddPath(parentPath);
			mapId.AddPath(parentPath);
			musicId.AddPath(parentPath);
			musicGroupId.AddPath(parentPath);
			musicGenreId.AddPath(parentPath);
			allEquipTitles.AddPath(parentPath);
			matchingUserTitle.AddPath(parentPath);
		}
	}
}
