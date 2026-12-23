namespace Manager
{
	public class GameCommonSetting
	{
		public const float FadeTime = 30f;

		public const byte ProcessDefaultPriority = 50;

		public const float ProcessWaitTime = 1f;

		public const int CountDownSecond = 99;

		public const int CountDownSecondShort = 10;

		public const int CountDownSecondEntry = 99;

		public const int CountDownSecondPhotoIcon = 99;

		public const int CountDownSecondMapSelect = 30;

		public const int CountDownSecondCharaSelect = 60;

		public const int CountDownSecondNameEntry = 99;

		public const int CountDownSecondCodeRead = 60;

		public const int CountDownSecondTutorialSelect = 10;

		public const int CountDownSecondMusicSelect = 99;

		public const int CountDownSecondAddMusicSelect = 10;

		public const int CountDownSecondGhostResult = 10;

		public const int CountDownSecondMusicResult = 20;

		public const int CountDownSecondMusicResultForFreedom = 60;

		public const int CountDownSecondPhotoEdit = 60;

		public const int CountDownSecondCollection = 60;

		public const int CountDownSecondContinue = 5;

		public const int CountDownAddFriend = 15;

		public const int CountDownKaleidxScopeSelect = 30;

		public const int CountDownKaleidxScopeSelectDifficulty = 20;

		public const int CountDownKaleidxScopeSelectMenu = 60;

		public const int CountDownCourseSelectMenu = 60;

		public const int CountDownFestaPlayResult = 30;

		public const int CountDownFestaFinalResult = 30;

		public const int Infinity = 65535;

		public const int ButtonSkipSec = 30;

		public const int InputLongPushTime = 500;

		public const int InputLockTime_Scroll = 100;

		public const int InputLockTimer_ScrollShort = 50;

		public const int SlideScrollNum = 10;

		public const int InputLockTime_SortInOut = 200;

		public const int MusicSelectBackTime = 500;

		public const int DifficultyChangeTime = 50;

		public const int InputLockTime_Category = 200;

		public const int InputLockTime_Sequence = 550;

		public const int InputLockTime_Favorite = 350;

		public const int InputLockTime_PhotoZoom = 750;

		public const int InputLockTime_PartnerRoom = 2000;

		public const int InputLockTime_PartnerRoomBack = 1500;

		public const int InputLockTime_PartnerRoomGivingPresent = 1500;

		public const int InputLockTime_BuyItem = 500;

		public const int InputLockTime_BuyPartner = 1500;

		public const int InputLockTime_KaleidTrackAnim = 4500;

		public const int BaseMapId = 1;

		public const int BackgroundDefaultMapId = 1;

		public const int EventIdBase = 10000;

		public const int RainbowColorGroupId = 3;

		public const int CharaFlag = 1;

		public const int ReleaseFlag = 2;

		public const int ClearFlag = 3;

		public const int ErrorId = -999;

		public const int MaxCharaNum = 5;

		public const int QuestionDistance = 100000;

		public const int WeekdayBonusEventID = 10;

		public const int WeekdayBonusStartHour = 7;

		public const int TutorialCount = 3;

		public const int MusicInformation = 1;

		public const int ClctGenreDefault = 1;

		public const int ClctGenreNewGet = 2;

		public const int ClctGenreFavorite = 100;

		public const int ClctGenreRandom = 101;

		public const int DefaultIcon = 1;

		public const int DefaultPlate = 1;

		public const int DefaultTitle = 1;

		public const int DefaultPartner = 1;

		public const int DefaultFrame = 1;

		public const int CollectionRandomId = 2;

		public const int CollectionFavoriteRandomId = 3;

		public const int RandomIcon = 2;

		public const int RandomPlate = 2;

		public const int RandomTitle = 2;

		public const int RandomFrame = 2;

		public const int PhotoIcon = 10;

		public const int IconSize = 256;

		public const int PreviewMapID = 3;

		public const UdemaeID LegendGrade = UdemaeID.Class_LEGEND;

		public const string UserColor1 = "1P<sprite name=left_arrow>";

		public const string UserColor2 = "2P<sprite name=right_arrow>";

		public static bool IsRandom(int id)
		{
			if (id != 2)
			{
				return id == 3;
			}
			return true;
		}
	}
}
