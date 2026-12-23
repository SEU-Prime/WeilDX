using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Manager.UserDatas;
using Net.VO.Mai2;

namespace Process.UserDataNet.State.UserDataDLState.Exist
{
	public class StateUserStore : ProcessState<UserDataDLProcess>
	{
		public override void Init(params object[] args)
		{
			int num = (int)args[0];
			NetUserData netUserData = Singleton<NetDataManager>.Instance.GetNetUserData(num);
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(num);
			if (!Process._isFriendRegist)
			{
				Init(netUserData, userData);
			}
			else
			{
				InitFriendRegist(netUserData, userData);
			}
			Process.ToNextUser();
		}

		private void Init(NetUserData src, UserData dst)
		{
			dst.Detail = src.Detail.Export(src.UserId);
			dst.CardList = src.CardList.Export();
			dst.Option = src.Option.Export();
			dst.Extend = src.Extend.Export();
			dst.RatingList = src.Rating.Export(src.MusicDetailList);
			dst.PlayRegionList = src.RegionList.Export();
			dst.PlateList = src.ItemLists[ItemKind.Plate].Export();
			dst.TitleList = src.ItemLists[ItemKind.Title].Export();
			dst.IconList = src.ItemLists[ItemKind.Icon].Export();
			dst.PartnerList = src.ItemLists[ItemKind.Partner].Export();
			dst.PresentList = src.ItemLists[ItemKind.Present].Export();
			dst.FrameList = src.ItemLists[ItemKind.Frame].Export();
			dst.TicketList = src.ItemLists[ItemKind.Ticket].Export();
			dst.MusicUnlockList = src.ItemLists[ItemKind.Music].ExportToIntList();
			dst.MusicUnlockMasterList = src.ItemLists[ItemKind.MusicMas].ExportToIntList();
			dst.MusicUnlockReMasterList = src.ItemLists[ItemKind.MusicRem].ExportToIntList();
			dst.MusicUnlockStrongList = src.ItemLists[ItemKind.MusicSrg].ExportToIntList();
			dst.FavoriteIconList = (src.FavoriteList.ContainsKey(ItemKind.Icon) ? src.FavoriteList[ItemKind.Icon].Export() : new List<int>());
			dst.FavoritePlateList = (src.FavoriteList.ContainsKey(ItemKind.Plate) ? src.FavoriteList[ItemKind.Plate].Export() : new List<int>());
			dst.FavoriteTitleList = (src.FavoriteList.ContainsKey(ItemKind.Title) ? src.FavoriteList[ItemKind.Title].Export() : new List<int>());
			dst.FavoriteCharaList = (src.FavoriteList.ContainsKey(ItemKind.Partner) ? src.FavoriteList[ItemKind.Partner].Export() : new List<int>());
			dst.FavoriteFrameList = (src.FavoriteList.ContainsKey(ItemKind.Frame) ? src.FavoriteList[ItemKind.Frame].Export() : new List<int>());
			for (int i = 0; i < src.MusicDetailList.Length; i++)
			{
				int num = 10;
				if (src.MusicDetailList[i].level == (MusicDifficultyID)num)
				{
					src.MusicDetailList[i].level = MusicDifficultyID.Basic;
				}
			}
			dst.ScoreDic = src.MusicDetailList.ExportScoreDictionary();
			dst.PlayRegionList = src.RegionList.Export();
			dst.UserRivalList = src.UserRivalDataList.Export();
			for (int j = 0; j < dst.UserRivalList.Count; j++)
			{
				UserRival userRival = dst.UserRivalList[j];
				dst.UserRivalMusicList[userRival.RivalID] = src.UserRivalMusicLists[userRival.RivalID].ExportScoreList();
			}
			dst.FavoriteItemMusicList = src.FavoriteItemLists[FavoriteItemKind.FavoriteMusic].ExportFavouriteMusic();
			foreach (int favoriteItemMusic in dst.FavoriteItemMusicList)
			{
				dst.NewFavoriteMusicList.Add(favoriteItemMusic);
			}
			dst.WeeklyData = src.WeeklyData.Export();
			dst.FriendBonusData = src.FriendBonusData.Export();
			dst.MissionList = src.MissionList.Export();
			dst.UpdateMissionActive();
			dst.PartnerClosenesses = src.UserPartnerClosenessDataList.Export();
			dst.IntimateItemList = src.ItemLists[ItemKind.IntimateItem].Export();
			dst.ShopStockList = src.UserShopStockDataList.Export();
			dst.CheckDisableCollection(CollectionGenreID.Icon);
			dst.CheckDisableCollection(CollectionGenreID.Plate);
			dst.CheckDisableCollection(CollectionGenreID.Frame);
			dst.CheckDisableCollection(CollectionGenreID.Title);
			dst.CheckDisableFavoriteCollection(CollectionGenreID.Icon);
			dst.CheckDisableFavoriteCollection(CollectionGenreID.Plate);
			dst.CheckDisableFavoriteCollection(CollectionGenreID.Frame);
			dst.CheckDisableFavoriteCollection(CollectionGenreID.Title);
			dst.Option.CheckOverParam();
			dst.CheckInitUserMission();
			dst.SetCollectionID(CollectionGenreID.Icon, dst.Detail.EquipIconID);
			dst.SetCollectionID(CollectionGenreID.Plate, dst.Detail.EquipPlateID);
			dst.SetCollectionID(CollectionGenreID.Frame, dst.Detail.EquipFrameID);
			dst.SetCollectionID(CollectionGenreID.Title, dst.Detail.EquipTitleID);
			dst.userKaleidxScopeList = src.UserKaleidxScopeDataList.Export();
			dst.userCircleDataResult = src.CircleDataResult.Convert();
			dst.userCircleData.lastLoginDate = dst.userCircleDataResult.lastLoginDate;
			dst.userCirclePointRankingResult = src.CirclePointRankingResult.Convert();
			dst.aggrDate = src.CirclePointDataResult.aggrDate;
			dst.userCirclePointDataList = src.CirclePointDataResult.userCirclePointDataList.Export();
			dst.JudgeProvisionalCircle();
			dst.userFestaData = src.FestaResponseData.userFestaData.Convert();
			dst.userFestaUpdateData.participationRewardGet = dst.userFestaData.participationRewardGet;
			dst.userFestaUpdateData.receivedRewardBorder = dst.userFestaData.receivedRewardBorder;
			dst.userResultFestaData = src.FestaResponseData.userResultFestaData.Convert();
			dst.userResultFestaUpdateData.receivedRewardBorder = dst.userResultFestaData.receivedRewardBorder;
			dst.userResultFestaUpdateData.resultRewardGet = dst.userResultFestaData.resultRewardGet;
		}

		private void InitFriendRegist(NetUserData src, UserData dst)
		{
			dst.UserRivalList = src.UserRivalDataList.Export();
			for (int i = 0; i < dst.UserRivalList.Count; i++)
			{
				UserRival userRival = dst.UserRivalList[i];
				dst.UserRivalMusicList[userRival.RivalID] = src.UserRivalMusicLists[userRival.RivalID].ExportScoreList();
			}
		}
	}
}
