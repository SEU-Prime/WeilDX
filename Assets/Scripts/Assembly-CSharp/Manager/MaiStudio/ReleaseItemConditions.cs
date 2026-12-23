using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class ReleaseItemConditions : AccessorBase
	{
		public ReleaseConditionTrackKind kindTrack { get; private set; }

		public ReleaseConditionCreditKind kindCredit { get; private set; }

		public ReleaseConditionTotalKind kindTotal { get; private set; }

		public StringID partnerId { get; private set; }

		public StringID titleId { get; private set; }

		public StringID plateId { get; private set; }

		public StringID iconId { get; private set; }

		public StringID frameId { get; private set; }

		public StringID charaId { get; private set; }

		public StringID mapId { get; private set; }

		public StringID musicId { get; private set; }

		public StringID musicGroupId { get; private set; }

		public StringID musicGenreId { get; private set; }

		public HiSpeedTapTouchID hiSpeedTapTouchId { get; private set; }

		public HiSpeedSlideID hiSpeedSlideId { get; private set; }

		public MirrorModeID mirrorModeId { get; private set; }

		public OldGradeID oldGradeId { get; private set; }

		public GradeID gradeId { get; private set; }

		public RankID rankId { get; private set; }

		public SatelliteID satelliteId { get; private set; }

		public DifficultyID difficultyId { get; private set; }

		public TodohukenID todohukenId { get; private set; }

		public int param { get; private set; }

		public FcID fcId { get; private set; }

		public SyncID syncId { get; private set; }

		public DeluxeScoreID deluxeScoreId { get; private set; }

		public MoviebrightnessID moviebrightnessID { get; private set; }

		public StringsCollection allEquipTitles { get; private set; }

		public StringID matchingUserTitle { get; private set; }

		public bool boolParam { get; private set; }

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

		public void Init(Manager.MaiStudio.Serialize.ReleaseItemConditions sz)
		{
			kindTrack = sz.kindTrack;
			kindCredit = sz.kindCredit;
			kindTotal = sz.kindTotal;
			partnerId = (StringID)sz.partnerId;
			titleId = (StringID)sz.titleId;
			plateId = (StringID)sz.plateId;
			iconId = (StringID)sz.iconId;
			frameId = (StringID)sz.frameId;
			charaId = (StringID)sz.charaId;
			mapId = (StringID)sz.mapId;
			musicId = (StringID)sz.musicId;
			musicGroupId = (StringID)sz.musicGroupId;
			musicGenreId = (StringID)sz.musicGenreId;
			hiSpeedTapTouchId = sz.hiSpeedTapTouchId;
			hiSpeedSlideId = sz.hiSpeedSlideId;
			mirrorModeId = sz.mirrorModeId;
			oldGradeId = sz.oldGradeId;
			gradeId = sz.gradeId;
			rankId = sz.rankId;
			satelliteId = sz.satelliteId;
			difficultyId = sz.difficultyId;
			todohukenId = sz.todohukenId;
			param = sz.param;
			fcId = sz.fcId;
			syncId = sz.syncId;
			deluxeScoreId = sz.deluxeScoreId;
			moviebrightnessID = sz.moviebrightnessID;
			allEquipTitles = (StringsCollection)sz.allEquipTitles;
			matchingUserTitle = (StringID)sz.matchingUserTitle;
			boolParam = sz.boolParam;
		}
	}
}
