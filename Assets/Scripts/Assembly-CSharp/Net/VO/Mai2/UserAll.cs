using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserAll
	{
		public UserDetail[] userData;

		public UserExtend[] userExtend;

		public UserOption[] userOption;

		public UserCharacter[] userCharacterList;

		public UserGhost[] userGhost;

		public UserMap[] userMapList;

		public UserLoginBonus[] userLoginBonusList;

		public UserRating[] userRatingList;

		public UserItem[] userItemList;

		public UserMusicDetail[] userMusicDetailList;

		public UserCourse[] userCourseList;

		public UserFriendSeasonRanking[] userFriendSeasonRankingList;

		public UserCharge[] userChargeList;

		public UserFavorite[] userFavoriteList;

		public UserActivity[] userActivityList;

		public UserMissionData[] userMissionDataList;

		public UserWeeklyData userWeeklyData;

		public UserGamePlaylog[] userGamePlaylogList;

		public User2pPlaylog user2pPlaylog;

		public UserIntimate[] userIntimateList;

		public UserShopStock[] userShopItemStockList;

		public UserGetPoint[] userGetPointList;

		public UserTradeItem[] userTradeItemList;

		public UserFavoriteItem[] userFavoritemusicList;

		public UserKaleidxScope[] userKaleidxScopeList;

		public UserCircleData userCircleData;

		public UserCirclePointData[] userCirclePointDataList;

		public UserFestaUpdateData userFestaUpdateData;

		public UserResultFestaUpdateData userResultFestaUpdateData;

		public string isNewCharacterList;

		public string isNewMapList;

		public string isNewLoginBonusList;

		public string isNewItemList;

		public string isNewMusicDetailList;

		public string isNewCourseList;

		public string isNewFavoriteList;

		public string isNewFriendSeasonRankingList;

		public string isNewUserIntimateList;

		public string isNewFavoritemusicList;

		public string isNewKaleidxScopeList;

		public string isNewCirclePointDataList;
	}
}
