using DB;
using Mai2.Voice_000001;
using Manager;
using UnityEngine;

namespace MAI2System
{
	public static class ConstParameter
	{
		public enum ErrorID
		{
			None = 0,
			CameraNotFill = 3100,
			CodeReader_InitializeFailed = 3101,
			PhotoCamera_NotFound = 3102,
			GroupRole_DuplicateParent = 3201,
			TouchPanel_Left_OpenError = 3300,
			TouchPanel_Left_InitError = 3301,
			TouchPanel_Right_OpenError = 3302,
			TouchPanel_Right_InitError = 3303,
			GraphicBoard_RenderError = 912,
			AimeConnectError = 6501,
			AimeFiruUpdateError = 6506
		}

		public enum ScoreKind
		{
			Standard,
			Deluxe,
			Max
		}

		public enum ResultOfUnlockUtageJudgement
		{
			Lock,
			UnlockBySelf,
			UnlockWithHelp,
			Unlocked,
			Max
		}

		public const float ScreenOneWidth = 1080f;

		public const float ScreenWidth = 2160f;

		public const float ScreenHeight = 1920f;

		public static readonly Vector2 ScreenSize = new Vector2(2160f, 1920f);

		public const long GuestUserIDBase = 281474976710657L;

		public const long ItemKindConvert = 10000000000L;

		public static int PresentKindConvert = 1000000;

		public const uint GameID = 4343620u;

		public const string GameIDStr = "SDGB";

		public const uint CardVersionID = 12u;

		public const uint NowGameVersion = 26000u;

		public const uint AdjustGameVersion = 500u;

		public const bool MajorVersion = true;

		public const int DxGameVersionNumberDiff = 500;

		private const int MasterUnlockVersionIdDiff = 4;

		public const int MasterUnlockVersion = 24000;

		public const int MaxCardRequestCount = 50;

		public const int MaxCharacterRequestCount = 50;

		public const int MaxMusicRequestCount = 50;

		public static readonly Vector2Int PhotoSize = new Vector2Int(1056, 594);

		public const int PhotoQuality = 100;

		public const int GamePhotoJpgQuality = 100;

		public const int IconJpgQuality = 50;

		public const int MaxFavoriteCount = 30;

		public const int MaxRivalScoreCount = 3;

		public static readonly string TestString_Good = CommonMessageID.SystemGood.GetName();

		public static readonly string TestString_Bad = CommonMessageID.SystemBad.GetName();

		public static readonly string TestString_Check = CommonMessageID.SystemCheck.GetName();

		public static readonly string TestString_NA = CommonMessageID.SystemNa.GetName();

		public static readonly string TestString_Warn = CommonMessageID.SystemWarn.GetName();

		public const string AnimIdleName = "Idle";

		public const string AnimInName = "In";

		public const string AnimLoopName = "Loop";

		public const string AnimOutName = "Out";

		public const int Login_Error = -1;

		public const int Login_None = 0;

		public const int Login_Success = 1;

		public const int MusicIdEx_NewTutorial = 0;

		public const int MusicIdEx_BasicTutorial = 1;

		public const int MusicIdEx_WaitConnect = 2;

		public const int MusicIdEx_Random = 3;

		public const int MusicIdEx_End = 7;

		public const int DxRatingActivity = 1000;

		public const int ScoreBaseID = 0;

		public const int ScoreConstNum = 10000;

		public const int DxScoreBaseID = 10000;

		public const int StrongScoreBaseID = 20000;

		public const int EndScoreBaseID = 30000;

		public const int UtageScoreBaseID = 100000;

		public const int UtageDifficultyId = 10;

		public const int UtageSelectorColorID = 9;

		public const int DefaultCharaID = 101;

		public const int HoldCourseIdMax = 10;

		public const MusicDifficultyID NormalDifficultyMax = MusicDifficultyID.ReMaster;

		public const int BorderOfRatingToUnlockUtage = 10000;

		public const int GenreBaseUp = 1000;

		public const int TournamentBaseUp = 10000;

		public const int CategorySortColumn = 1000;

		public const int MinPartnerCloseness = 0;

		public const int MaxPartnerCloseness = 99999;

		public const int MaxIntimateItemNum = 9999;

		public const int ShopItemRemainingHideNum = 9999;

		public const int ShopNetCardId = -1;

		public const int ShopPartnerRoomCardId = -2;

		public const int IntimateItemId = 10001;

		public const int MaxMileNum = 99999;

		public const MusicDifficultyID KaleidxScopeDifficultyMax = MusicDifficultyID.Master;

		public const int MaxMapStockNum = 999000;

		public const Cue CommonDialogVoice = Cue.VO_000228;

		public const int RhythmTestMusicID = 854;

		public const int RhythmTestMusicDifficulty = 3;

		public const OptionDispjudgeID RhythmTestDispJudgeType = OptionDispjudgeID.Type2A;

		public static readonly string SymboleChar_End = CharlistSymboleID.SymboleChar_End.GetName();

		public static readonly string SymboleChar_Space = CharlistSymboleID.SymboleChar_Space.GetName();

		public static string KaleidxScopeMovieFileName01 { get; } = "KALEID_BG_240412";


		public static string KaleidxScopeMovieFileName02 { get; } = "KALEID_BG_BK";


		public static string KaleidxScopeMovieFileName03 { get; } = "KALEID_WT_BK";


		public static string KaleidxScopeMovieFileName04 { get; } = "KALEID_BK_WT";


		public static string KaleidxScopeMovieLastBossReMAS { get; } = "KALEID_MV_REMAS";


		public static string KaleidxScopeMovieLastBoss { get; } = "KALEID_MV_MAS";


		public static string KaleidxScopeSoundLastBossReMAS { get; } = "KALEID_MV_REMAS";


		public static string KaleidxScopeSoundLastBoss { get; } = "KALEID_MV_MAS";

	}
}
