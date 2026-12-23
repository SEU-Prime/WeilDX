using System;
using System.Collections.Generic;
using System.Linq;
using Net.VO.Mai2;

namespace Manager
{
	public class NetUserData
	{
		public ulong UserId;

		public UserDetail Detail;

		public UserCard[] CardList;

		public UserCharacter[] CharacterList;

		public readonly Dictionary<ItemKind, UserItem[]> ItemLists;

		public readonly Dictionary<ItemKind, UserFavorite> FavoriteList;

		public readonly Dictionary<FavoriteItemKind, UserFavoriteItem[]> FavoriteItemLists;

		public UserRivalData[] UserRivalDataList;

		public Dictionary<ulong, UserRivalMusic[]> UserRivalMusicLists;

		public UserWeeklyData WeeklyData;

		public UserFriendBonus FriendBonusData;

		public UserMissionData[] MissionList;

		public UserMap[] MapList;

		public Net.VO.Mai2.UserLoginBonus[] LoginBonusList;

		public UserOption Option;

		public UserExtend Extend;

		public UserRating Rating;

		public UserMusicDetail[] MusicDetailList;

		public UserCourse[] CourseList;

		public UserCharge[] ChargeList;

		public UserActivity Activity;

		public UserScoreRanking[] ScoreRanking;

		public UserFriendSeasonRanking[] FriendSeasonRankingList;

		public UserIntimate[] UserPartnerClosenessDataList;

		public UserShopStock[] UserShopStockDataList;

		public UserKaleidxScope[] UserKaleidxScopeDataList;

		public UserCircleDataResult CircleDataResult;

		public UserCirclePointRankingResult CirclePointRankingResult;

		public UserCirclePointDataResult CirclePointDataResult;

		public UserFestaResponseData FestaResponseData;

		public UserFestaUpdateData FestaPointData;

		public UserGhost[] GhostList;

		public UserRegion[] RegionList;

		public UserRecommendRateMusic[] RateMusicList;

		public int[] SelectionMusicList;

		public NetUserData()
		{
			ItemLists = new Dictionary<ItemKind, UserItem[]>();
			FavoriteList = new Dictionary<ItemKind, UserFavorite>();
			FavoriteItemLists = new Dictionary<FavoriteItemKind, UserFavoriteItem[]>();
			UserRivalMusicLists = new Dictionary<ulong, UserRivalMusic[]>();
			Clear();
		}

		public void Clear()
		{
			UserId = 0uL;
			CardList = Array.Empty<UserCard>();
			CharacterList = Array.Empty<UserCharacter>();
			ItemLists.Clear();
			FavoriteList.Clear();
			FavoriteItemLists.Clear();
			GhostList = Array.Empty<UserGhost>();
			MapList = Array.Empty<UserMap>();
			LoginBonusList = Array.Empty<Net.VO.Mai2.UserLoginBonus>();
			MusicDetailList = Array.Empty<UserMusicDetail>();
			CourseList = Array.Empty<UserCourse>();
			ChargeList = Array.Empty<UserCharge>();
			RegionList = Array.Empty<UserRegion>();
			RateMusicList = Array.Empty<UserRecommendRateMusic>();
			SelectionMusicList = Array.Empty<int>();
			ScoreRanking = Array.Empty<UserScoreRanking>();
			FriendSeasonRankingList = Array.Empty<UserFriendSeasonRanking>();
			UserPartnerClosenessDataList = Array.Empty<UserIntimate>();
			UserShopStockDataList = Array.Empty<UserShopStock>();
			UserKaleidxScopeDataList = Array.Empty<UserKaleidxScope>();
			UserRivalDataList = Array.Empty<UserRivalData>();
			MissionList = Array.Empty<UserMissionData>();
			CircleDataResult = default(UserCircleDataResult);
			CirclePointRankingResult = default(UserCirclePointRankingResult);
			CirclePointDataResult = default(UserCirclePointDataResult);
			CirclePointDataResult.userCirclePointDataList = new UserCirclePointData[2];
			Detail = default(UserDetail);
			Option = default(UserOption);
			Extend = default(UserExtend);
			Rating = default(UserRating);
			Activity = default(UserActivity);
		}

		public UserItem[] ExportUserItems()
		{
			return ItemLists.SelectMany((KeyValuePair<ItemKind, UserItem[]> d) => d.Value).ToArray();
		}

		public UserFavorite[] ExportUserFavorites()
		{
			return FavoriteList.Select((KeyValuePair<ItemKind, UserFavorite> d) => d.Value).ToArray();
		}

		public UserFavoriteItem[] ExportUserFavoriteItems()
		{
			return FavoriteItemLists.SelectMany((KeyValuePair<FavoriteItemKind, UserFavoriteItem[]> d) => d.Value).ToArray();
		}

		public UserRivalMusic[] ExportUserRivalMusic()
		{
			return UserRivalMusicLists.SelectMany((KeyValuePair<ulong, UserRivalMusic[]> d) => d.Value).ToArray();
		}
	}
}
