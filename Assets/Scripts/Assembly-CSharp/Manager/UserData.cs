using System.Collections.Generic;
using System.Linq;
using System.Text;
using AMDaemon;
using DB;
using MAI2.Util;
using Manager.MaiStudio;
using Manager.UserDatas;
using Net.VO.Mai2;
using UnityEngine;

namespace Manager
{
	public class UserData
	{
		public enum Collection
		{
			Chara,
			Icon,
			Plate,
			Title,
			Partner,
			Frame,
			Ticket,
			End
		}

		public enum NetMember
		{
			None,
			NoCharge,
			Standard,
			Premium
		}

		public enum MusicUnlock
		{
			Base,
			Master,
			ReMaster,
			Strong,
			End
		}

		public enum UserIDType
		{
			Guest,
			New,
			InheritFromFiNALE,
			Exist,
			Trial,
			Ghost,
			Npc,
			Boss
		}

		public enum MaiMileGetKind
		{
			Mission = 1,
			FriendBonus,
			Present
		}

		private const long RatingListMax = 30L;

		public Manager.UserDatas.UserWeeklyData WeeklyData = new Manager.UserDatas.UserWeeklyData();

		public Manager.UserDatas.UserFriendBonus FriendBonusData = new Manager.UserDatas.UserFriendBonus();

		public DelayLog NetDelayLog = new DelayLog();

		public bool IsEntry { get; private set; }

		public bool IsActiveUser { get; private set; }

		public bool IsSave { get; set; }

		public UserIDType UserType { get; set; }

		public bool IsColorInherit { get; set; }

		public AimeId AimeId
		{
			get
			{
				if (IsGuest())
				{
					return AimeId.Invalid;
				}
				return new AimeId((uint)(Detail.UserID & 0xFFFFFFFFu));
			}
		}

		public string OfflineId { get; set; }

		public int IsNetMember { get; set; }

		public Manager.UserDatas.UserDetail Detail { get; set; } = new Manager.UserDatas.UserDetail();


		public Manager.UserDatas.UserExtend Extend { get; set; } = new Manager.UserDatas.UserExtend();


		public Manager.UserDatas.UserOption Option { get; set; } = new Manager.UserDatas.UserOption();


		public UserSort SortFilter { get; set; } = new UserSort();


		public Dictionary<int, UserScore>[] ScoreDic { get; set; } = new Dictionary<int, UserScore>[6];


		public List<Manager.UserDatas.UserCourse> CourseList { get; set; } = new List<Manager.UserDatas.UserCourse>();


		public List<Manager.UserDatas.UserCharge> ChargeList { get; set; } = new List<Manager.UserDatas.UserCharge>();


		public List<UserChara> CharaList { get; set; } = new List<UserChara>();


		public Manager.UserDatas.UserRating RatingList { get; set; } = new Manager.UserDatas.UserRating();


		public List<Manager.UserDatas.UserItem> IconList { get; set; } = new List<Manager.UserDatas.UserItem>();


		public List<Manager.UserDatas.UserItem> PlateList { get; set; } = new List<Manager.UserDatas.UserItem>();


		public List<Manager.UserDatas.UserItem> TitleList { get; set; } = new List<Manager.UserDatas.UserItem>();


		public List<Manager.UserDatas.UserItem> PartnerList { get; set; } = new List<Manager.UserDatas.UserItem>();


		public List<Manager.UserDatas.UserItem> PresentList { get; set; } = new List<Manager.UserDatas.UserItem>();


		public List<Manager.UserDatas.UserItem> FestaBorderRewardList { get; set; } = new List<Manager.UserDatas.UserItem>();


		public List<Manager.UserDatas.UserItem> FrameList { get; set; } = new List<Manager.UserDatas.UserItem>();


		public List<Manager.UserDatas.UserItem> TicketList { get; set; } = new List<Manager.UserDatas.UserItem>();


		public List<Manager.UserDatas.UserItem> IntimateItemList { get; set; } = new List<Manager.UserDatas.UserItem>();


		public List<int> MusicUnlockList { get; set; } = new List<int>();


		public List<int> MusicUnlockMasterList { get; set; } = new List<int>();


		public List<int> MusicUnlockReMasterList { get; set; } = new List<int>();


		public List<int> MusicUnlockStrongList { get; set; } = new List<int>();


		public List<int> FavoriteIconList { get; set; } = new List<int>();


		public List<int> FavoriteTitleList { get; set; } = new List<int>();


		public List<int> FavoritePlateList { get; set; } = new List<int>();


		public List<int> FavoriteCharaList { get; set; } = new List<int>();


		public List<int> FavoriteFrameList { get; set; } = new List<int>();


		public Manager.UserDatas.UserActivity Activity { get; set; } = new Manager.UserDatas.UserActivity();


		public List<UserMapData> MapList { get; set; } = new List<UserMapData>();


		public List<UserLoginBonus> LoginBonusList { get; set; } = new List<UserLoginBonus>();


		public List<Manager.UserDatas.UserFriendSeasonRanking> FriendSeasonRankingList { get; set; } = new List<Manager.UserDatas.UserFriendSeasonRanking>();


		public List<Manager.UserDatas.UserCard> CardList { get; set; } = new List<Manager.UserDatas.UserCard>();


		public Manager.UserDatas.UserGhost MyGhost { get; set; } = new Manager.UserDatas.UserGhost();


		public UserUpdate Update { get; set; } = new UserUpdate();


		public List<Manager.UserDatas.UserRegion> PlayRegionList { get; set; } = new List<Manager.UserDatas.UserRegion>();


		public List<Manager.UserDatas.UserScoreRanking> ScoreRankingList { get; set; } = new List<Manager.UserDatas.UserScoreRanking>();


		public List<UserRival> UserRivalList { get; set; } = new List<UserRival>();


		public Dictionary<ulong, List<Manager.UserDatas.UserRivalMusic>[]> UserRivalMusicList { get; set; } = new Dictionary<ulong, List<Manager.UserDatas.UserRivalMusic>[]>();


		public List<int> FavoriteItemMusicList { get; set; } = new List<int>();


		public List<int> NewFavoriteMusicList { get; set; } = new List<int>();


		public List<UserPartnerCloseness> PartnerClosenesses { get; set; } = new List<UserPartnerCloseness>();


		public List<Manager.UserDatas.UserShopStock> ShopStockList { get; set; } = new List<Manager.UserDatas.UserShopStock>();


		public List<Manager.UserDatas.UserGetPoint> userGetPointList { get; set; } = new List<Manager.UserDatas.UserGetPoint>();


		public List<Manager.UserDatas.UserTradeItem> userTradeItemList { get; set; } = new List<Manager.UserDatas.UserTradeItem>();


		public List<Manager.UserDatas.UserKaleidxScope> userKaleidxScopeList { get; set; } = new List<Manager.UserDatas.UserKaleidxScope>();


		public Manager.UserDatas.UserCircleData userCircleData { get; set; } = new Manager.UserDatas.UserCircleData();


		public Manager.UserDatas.UserCircleDataResult userCircleDataResult { get; set; } = new Manager.UserDatas.UserCircleDataResult();


		public string aggrDate { get; set; }

		public Manager.UserDatas.UserCirclePointRankingResult userCirclePointRankingResult { get; set; } = new Manager.UserDatas.UserCirclePointRankingResult();


		public List<Manager.UserDatas.UserCirclePointData> userCirclePointDataList { get; set; } = new List<Manager.UserDatas.UserCirclePointData>();


		public bool isGetCircleRewardInThisCredit { get; set; }

		public Manager.UserDatas.UserFestaData userFestaData { get; set; } = new Manager.UserDatas.UserFestaData();


		public Manager.UserDatas.UserResultFestaData userResultFestaData { get; set; } = new Manager.UserDatas.UserResultFestaData();


		public Manager.UserDatas.UserFestaUpdateData userFestaUpdateData { get; set; } = new Manager.UserDatas.UserFestaUpdateData();


		public Manager.UserDatas.UserResultFestaUpdateData userResultFestaUpdateData { get; set; } = new Manager.UserDatas.UserResultFestaUpdateData();


		public List<int> NewIconList { get; set; } = new List<int>();


		public List<int> NewPlateList { get; set; } = new List<int>();


		public List<int> NewTitleList { get; set; } = new List<int>();


		public List<int> NewPartnerList { get; set; } = new List<int>();


		public List<int> NewCharaList { get; set; } = new List<int>();


		public List<int> NewFrameList { get; set; } = new List<int>();


		public List<int> NewTicketList { get; set; } = new List<int>();


		public List<Manager.UserDatas.UserItem> NewItemList { get; set; } = new List<Manager.UserDatas.UserItem>();


		public List<CirclePointRewardExData> CirclePointRewardList { get; set; } = new List<CirclePointRewardExData>();


		public Dictionary<int, List<Manager.UserDatas.UserMissionData>> MissionList { get; set; } = new Dictionary<int, List<Manager.UserDatas.UserMissionData>>();


		public UserRivalScoreDataList SelectMusicRivalScoreDataList { get; set; } = new UserRivalScoreDataList();


		public bool isProvisionalCircle { get; private set; }

		public int NewMissionAchieveMile { get; private set; }

		public int NewFriendBonusMile { get; private set; }

		public int NewPresentMile { get; private set; }

		public int NewCirclePointRewardMile { get; private set; }

		public static bool IsGuest(UserIDType type)
		{
			return type == UserIDType.Guest;
		}

		public static bool IsNewUser(UserIDType type)
		{
			return type == UserIDType.New;
		}

		public static bool IsGhost(UserIDType type)
		{
			return type == UserIDType.Ghost;
		}

		public static bool IsNpc(UserIDType type)
		{
			return type == UserIDType.Npc;
		}

		public static bool IsBoss(UserIDType type)
		{
			return type == UserIDType.Boss;
		}

		public static bool IsHuman(UserIDType type)
		{
			if (!IsGhost(type) && !IsNpc(type))
			{
				return !IsBoss(type);
			}
			return false;
		}

		public static bool IsTrial(UserIDType type)
		{
			return type == UserIDType.Trial;
		}

		public void SetEntry(bool isEntry)
		{
			IsEntry = isEntry;
		}

		public void SetActiveUser(bool isActiveUser)
		{
			IsActiveUser = isActiveUser;
		}

		public bool IsGuest()
		{
			return IsGuest(UserType);
		}

		public bool IsNewUser()
		{
			return IsNewUser(UserType);
		}

		public bool IsGhost()
		{
			return IsGhost(UserType);
		}

		public bool IsNpc()
		{
			return IsNpc(UserType);
		}

		public bool IsBoss()
		{
			return IsBoss(UserType);
		}

		public bool IsHuman()
		{
			return IsHuman(UserType);
		}

		public bool IsTrial()
		{
			return IsTrial(UserType);
		}

		public bool IsAimeUser()
		{
			if (IsActiveUser)
			{
				return !IsGuest();
			}
			return false;
		}

		public bool Is2ndPlayUser()
		{
			return Detail.PlayCount == 1;
		}

		public bool EqualsFavoriteMusicList()
		{
			return FavoriteItemMusicList.OrderBy((int e) => e).SequenceEqual(NewFavoriteMusicList.OrderBy((int e) => e));
		}

		public bool IsGetMile()
		{
			if (NewMissionAchieveMile <= 0 && NewFriendBonusMile <= 0)
			{
				return NewPresentMile > 0;
			}
			return true;
		}

		private void AddMilePointLog(int num, MaiMileGetKind kind)
		{
			bool flag = false;
			for (int i = 0; i < userGetPointList.Count; i++)
			{
				if (userGetPointList[i].getKind == (int)kind)
				{
					userGetPointList[i].point += num;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				Manager.UserDatas.UserGetPoint userGetPoint = new Manager.UserDatas.UserGetPoint();
				userGetPoint.getKind = (int)kind;
				userGetPoint.point = num;
				userGetPointList.Add(userGetPoint);
			}
		}

		public void AddMissionAchieveMile(int num)
		{
			NewMissionAchieveMile += num;
			Detail.AddMile(num);
			AddMissionPointLog(num);
		}

		public void AddMissionPointLog(int num)
		{
			AddMilePointLog(num, MaiMileGetKind.Mission);
		}

		public void AddFriendBonusMile(int num)
		{
			NewFriendBonusMile += num;
			Detail.AddMile(num);
			AddFriendBonusPointLog(num);
		}

		public void AddFriendBonusPointLog(int num)
		{
			AddMilePointLog(num, MaiMileGetKind.FriendBonus);
		}

		public void AddPresentMile(int num)
		{
			NewPresentMile += num;
			Detail.AddMile(num);
			AddPresentPointLog(num);
		}

		public void AddPresentPointLog(int num)
		{
			AddMilePointLog(num, MaiMileGetKind.Present);
		}

		public void AddCirclePointRewardMile(int num)
		{
			NewCirclePointRewardMile += num;
			Detail.AddMile(num);
		}

		public UserData()
		{
			for (int i = 0; i < ScoreDic.Length; i++)
			{
				ScoreDic[i] = new Dictionary<int, UserScore>();
			}
			Initialize();
		}

		public void Initialize()
		{
			IsEntry = false;
			IsActiveUser = false;
			IsSave = false;
			UserType = UserIDType.Guest;
			IsColorInherit = false;
			OfflineId = "";
			IsNetMember = 0;
			NewMissionAchieveMile = 0;
			NewFriendBonusMile = 0;
			NewPresentMile = 0;
			NewCirclePointRewardMile = 0;
			Detail.Initialize();
			Extend.Initialize();
			Option.Initialize();
			SortFilter.Initialize();
			CharaList.Clear();
			RatingList.Clear();
			IconList.Clear();
			PlateList.Clear();
			TitleList.Clear();
			PartnerList.Clear();
			PresentList.Clear();
			FestaBorderRewardList.Clear();
			FrameList.Clear();
			TicketList.Clear();
			NewIconList.Clear();
			NewPlateList.Clear();
			NewTitleList.Clear();
			NewPartnerList.Clear();
			NewFrameList.Clear();
			NewTicketList.Clear();
			NewCharaList.Clear();
			NewItemList.Clear();
			MusicUnlockList.Clear();
			MusicUnlockMasterList.Clear();
			MusicUnlockReMasterList.Clear();
			MusicUnlockStrongList.Clear();
			FavoriteIconList.Clear();
			FavoritePlateList.Clear();
			FavoriteTitleList.Clear();
			FavoriteCharaList.Clear();
			FavoriteFrameList.Clear();
			MapList.Clear();
			LoginBonusList.Clear();
			CardList.Clear();
			PlayRegionList.Clear();
			ScoreRankingList.Clear();
			CourseList.Clear();
			FriendSeasonRankingList.Clear();
			ChargeList.Clear();
			MissionList.Clear();
			WeeklyData.Clear();
			FriendBonusData.Clear();
			PartnerClosenesses.Clear();
			ShopStockList.Clear();
			userGetPointList.Clear();
			userTradeItemList.Clear();
			IntimateItemList.Clear();
			userKaleidxScopeList.Clear();
			userCircleData.Initialize();
			userCircleDataResult.Initialize();
			aggrDate = "";
			userCirclePointRankingResult.Initialize();
			userCirclePointDataList.Clear();
			isGetCircleRewardInThisCredit = false;
			userFestaData.Initialize();
			userResultFestaData.Initialize();
			userFestaUpdateData.Initalize();
			userResultFestaUpdateData.Initalize();
			isProvisionalCircle = false;
			SelectMusicRivalScoreDataList.Clear();
			NetDelayLog.Clear();
			Activity.Clear();
			MyGhost.Clear();
			for (int i = 0; i < ScoreDic.Length; i++)
			{
				ScoreDic[i].Clear();
			}
			UserRivalList.Clear();
			UserRivalMusicList.Clear();
			FavoriteItemMusicList.Clear();
			NewFavoriteMusicList.Clear();
			Detail.ContentBit.Clear();
			Extend.ExtendContendBit.Clear();
			Update.Clear();
		}

		public void CreateGhost(int index)
		{
			MyGhost.CreateGhost(Detail.UserID, Manager.UserDatas.UserGhost.GhostType.Player, index, Detail.UserName, Detail.ViewIconID, Detail.ViewPlateID, Detail.ViewTitleID, (int)Detail.Rating, RatingList.Udemae.ClassValue, Detail.CourseRank);
		}

		public void GhostEntry(Manager.UserDatas.UserGhost ghost)
		{
			Initialize();
			IsEntry = true;
			Detail.UserID = ghost.Id;
			Detail.UserName = ghost.Name;
			Detail.EquipIconID = ghost.IconId;
			Detail.EquipPlateID = ghost.PlateId;
			Detail.EquipTitleID = ghost.TitleId;
			Detail.Rating = (uint)ghost.Rate;
			Detail.CourseRank = ghost.CourseRank;
			Detail.EquipFrameID = 1;
			RatingList.Udemae.SetClassValue(ghost.ClassValue);
			switch (ghost.Type)
			{
			case Manager.UserDatas.UserGhost.GhostType.MapNpc:
				UserType = UserIDType.Npc;
				break;
			case Manager.UserDatas.UserGhost.GhostType.Player:
				UserType = UserIDType.Ghost;
				break;
			case Manager.UserDatas.UserGhost.GhostType.Boss:
			case Manager.UserDatas.UserGhost.GhostType.Relief:
				UserType = UserIDType.Boss;
				break;
			}
		}

		public void TrialEntry(OptionHeadphonevolumeID vol)
		{
			Initialize();
			IsEntry = true;
			UserType = UserIDType.Trial;
			Option.OptionKind = (OptionKindID)(GameManager.TrialPlayIndex - 1);
			Option.HeadPhoneVolume = vol;
			Option.TrackSkip = OptionTrackskipID.Push;
			Option.DispChain = OptionDispchainID.Off;
		}

		public void PartyEntry(ulong userId, string name, int icon, int rating, int classVal, int maxClassVal, int userType)
		{
			Initialize();
			IsEntry = true;
			Detail.UserID = userId;
			Detail.UserName = name;
			Detail.EquipIconID = icon;
			UserType = (UserIDType)userType;
			Detail.Rating = (uint)rating;
			RatingList.Udemae.SetClassValue(classVal);
			RatingList.Udemae.SetMaxClassValue(maxClassVal);
		}

		public bool AddCollections(Collection type, int id, bool addNewGet = false)
		{
			if (type == Collection.Chara)
			{
				if (CharaList.FirstOrDefault((UserChara c) => c.ID == id) == null)
				{
					CharaList.Add(new UserChara(id));
					NewCharaList.Add(id);
					return true;
				}
				return false;
			}
			List<Manager.UserDatas.UserItem> list = null;
			List<int> list2 = null;
			switch (type)
			{
			case Collection.Icon:
				list = IconList;
				list2 = NewIconList;
				break;
			case Collection.Plate:
				list = PlateList;
				list2 = NewPlateList;
				break;
			case Collection.Title:
				list = TitleList;
				list2 = NewTitleList;
				break;
			case Collection.Partner:
				list = PartnerList;
				list2 = NewPartnerList;
				break;
			case Collection.Frame:
				list = FrameList;
				list2 = NewFrameList;
				break;
			case Collection.Ticket:
				list = TicketList;
				list2 = NewTicketList;
				break;
			}
			if (list == null || list2 == null)
			{
				return false;
			}
			if (list.Select((Manager.UserDatas.UserItem s) => s).All((Manager.UserDatas.UserItem x) => x.itemId != id))
			{
				list.Add(new Manager.UserDatas.UserItem(id));
				if (addNewGet && !list2.Contains(id))
				{
					list2.Add(id);
				}
				return true;
			}
			if (type == Collection.Ticket)
			{
				list.Find((Manager.UserDatas.UserItem x) => x.itemId == id).stock++;
				if (addNewGet)
				{
					list2.Add(id);
				}
				return true;
			}
			Manager.UserDatas.UserItem userItem = list.Find((Manager.UserDatas.UserItem x) => x.itemId == id);
			if (userItem.stock == 0)
			{
				userItem.stock++;
				if (addNewGet)
				{
					list2.Add(id);
				}
			}
			return false;
		}

		public bool IsUnlockMap(int id)
		{
			for (int i = 0; i < MapList.Count; i++)
			{
				if (MapList[i].ID == id)
				{
					return true;
				}
			}
			return false;
		}

		public void AddUserMapData(int id)
		{
			if (Singleton<DataManager>.Instance.GetMapData(id) == null)
			{
				return;
			}
			for (int i = 0; i < MapList.Count; i++)
			{
				if (MapList[i].ID == id)
				{
					return;
				}
			}
			UserMapData userMapData = new UserMapData(id);
			userMapData.IsFinishedOpening = true;
			MapList.Add(userMapData);
		}

		private List<int> GetMusicUnlockList(MusicUnlock type)
		{
			return type switch
			{
				MusicUnlock.Base => MusicUnlockList, 
				MusicUnlock.Master => MusicUnlockMasterList, 
				MusicUnlock.ReMaster => MusicUnlockReMasterList, 
				MusicUnlock.Strong => MusicUnlockStrongList, 
				_ => null, 
			};
		}

		public bool IsUnlockMusic(MusicUnlock type, int id)
		{
			return GetMusicUnlockList(type)?.Contains(id) ?? false;
		}

		public bool AddUnlockMusic(MusicUnlock type, int id)
		{
			List<int> musicUnlockList = GetMusicUnlockList(type);
			if (musicUnlockList == null)
			{
				return false;
			}
			if (!musicUnlockList.Contains(id))
			{
				musicUnlockList.Add(id);
				if (type == MusicUnlock.Base && !GameManager.IsFreedomMode)
				{
					Extend.SelectMusicID = id;
					GameManager.IsForceChangeMusic = true;
				}
				return true;
			}
			return false;
		}

		public void UpdateScore(int musicid, int difficulty, uint achive, uint romVersion, PlayComboflagID comboflagID)
		{
			RatingList.UpdateScore(musicid, difficulty, achive, romVersion, comboflagID);
			UpdateUserRate();
		}

		private List<int> GetFavoriteList(Collection fav)
		{
			return fav switch
			{
				Collection.Chara => FavoriteCharaList, 
				Collection.Icon => FavoriteIconList, 
				Collection.Plate => FavoritePlateList, 
				Collection.Title => FavoriteTitleList, 
				Collection.Frame => FavoriteFrameList, 
				_ => null, 
			};
		}

		public bool IsMaxFavoriteItem(Collection fav)
		{
			bool result = false;
			switch (fav)
			{
			case Collection.Chara:
				result = FavoriteCharaList.Count >= 30;
				break;
			case Collection.Icon:
				result = FavoriteIconList.Count >= 30;
				break;
			case Collection.Plate:
				result = FavoritePlateList.Count >= 30;
				break;
			case Collection.Title:
				result = FavoriteTitleList.Count >= 30;
				break;
			case Collection.Frame:
				result = FavoriteFrameList.Count >= 30;
				break;
			}
			return result;
		}

		public bool IsFavorite(Collection fav, int id)
		{
			return GetFavoriteList(fav)?.Contains(id) ?? false;
		}

		public bool IsEqualFavoriteListNum(Collection fav, int num)
		{
			List<int> favoriteList = GetFavoriteList(fav);
			if (favoriteList == null)
			{
				return false;
			}
			return favoriteList.Count == num;
		}

		public bool SetFavorite(Collection fav, int id, bool flg)
		{
			List<int> favoriteList = GetFavoriteList(fav);
			if (favoriteList == null)
			{
				return false;
			}
			if (flg)
			{
				if (favoriteList.Count >= 30)
				{
					return false;
				}
				favoriteList.Add(id);
			}
			else
			{
				favoriteList.RemoveAll((int x) => x == id);
			}
			return favoriteList.Contains(id);
		}

		public bool FlipFavorite(Collection fav, int id)
		{
			List<int> favoriteList = GetFavoriteList(fav);
			if (favoriteList == null)
			{
				return false;
			}
			return SetFavorite(fav, id, !favoriteList.Contains(id));
		}

		public uint UpdateUserRate()
		{
			Manager.UserDatas.UserRating ratingList = RatingList;
			Detail.MusicRating = 0u;
			Detail.GradeRating = 0u;
			Detail.OldRating = 0u;
			Detail.NewRating = 0u;
			foreach (Manager.UserDatas.UserRate rating in ratingList.RatingList)
			{
				Detail.OldRating += rating.SingleRate;
			}
			foreach (Manager.UserDatas.UserRate newRating in ratingList.NewRatingList)
			{
				Detail.NewRating += newRating.SingleRate;
			}
			Detail.MusicRating = Detail.OldRating + Detail.NewRating;
			Detail.Rating = Detail.MusicRating;
			if (Detail.Rating > Detail.HighestRating)
			{
				Detail.HighestRating = Detail.Rating;
			}
			Detail.ClassRank = (uint)ratingList.Udemae.ClassID;
			return Detail.Rating;
		}

		public void AddPlayCount()
		{
			Detail.PlayCount++;
			Detail.CurrentPlayCount++;
		}

		public void UpdateTotalAwake()
		{
			Detail.TotalAwake = CharaList.Select((UserChara x) => (int)x.Awakening).Sum();
		}

		public void CheckUserData()
		{
			Extend.EncountMapNpcList.RemoveAll((Manager.UserDatas.MapEncountNpc s) => s.NpcId == 0 || s.MusicId == 0);
			Option.NoteSize = Option.NoteSize.GetDefault();
			Option.TouchSize = Option.TouchSize.GetDefault();
			Option.SlideSize = Option.SlideSize.GetDefault();
			Option.SubmonitorAnimation = Option.SubmonitorAnimation.GetDefault();
			CalcTotalValue();
		}

		public void CalcTotalValue()
		{
			Dictionary<int, UserScore>[] scoreDic = ScoreDic;
			Detail.TotalAchievement = 0L;
			Detail.TotalDeluxscore = 0L;
			Detail.TotalSync = 0;
			for (int i = 0; i < Detail.TotalAchieves.Length; i++)
			{
				Detail.TotalAchieves[i] = 0L;
			}
			for (int j = 0; j < Detail.TotalDeluxScores.Length; j++)
			{
				Detail.TotalDeluxScores[j] = 0L;
			}
			for (int k = 0; k < Detail.TotalSyncs.Length; k++)
			{
				Detail.TotalSyncs[k] = 0;
			}
			if (scoreDic != null)
			{
				for (int l = 0; l < 6; l++)
				{
					Dictionary<int, UserScore> dictionary = scoreDic[l];
					if (dictionary != null)
					{
						foreach (KeyValuePair<int, UserScore> item in dictionary)
						{
							if (Singleton<DataManager>.Instance.GetMusics().ContainsKey(item.Key) && item.Key < 100000 && !Singleton<OperationManager>.Instance.IsGameNgMusicId(item.Key) && Singleton<DataManager>.Instance.GetMusic(item.Key).eventName.id != 0)
							{
								Detail.TotalAchieves[l] += item.Value.achivement;
								Detail.TotalDeluxScores[l] += item.Value.deluxscore;
								Detail.TotalSyncs[l] += item.Value.sync.GetPoint();
							}
						}
					}
					Detail.TotalAchievement += Detail.TotalAchieves[l];
					Detail.TotalDeluxscore += Detail.TotalDeluxScores[l];
					Detail.TotalSync += Detail.TotalSyncs[l];
				}
			}
			UpdateTotalAwake();
		}

		public bool IsPlayedTrialToday()
		{
			if (TimeManager.GetUnixTime(Detail.LastTrialPlayDate) == TimeManager.PlayBaseTime)
			{
				return false;
			}
			return !TimeManager.IsAnotherLogDay(TimeManager.GetUnixTime(Detail.LastTrialPlayDate), TimeManager.PlayBaseTime);
		}

		public bool IsActiveRivalData()
		{
			return UserRivalList.Count > 0;
		}

		public bool IsActiveRivalUser(ulong rivalID)
		{
			for (int i = 0; i < UserRivalList.Count; i++)
			{
				if (UserRivalList[i].RivalID == rivalID)
				{
					return true;
				}
			}
			return false;
		}

		public void SetSelectMusicRivalScoreData(ref UserRivalScoreDataList selectRivalScoreDataList)
		{
			SelectMusicRivalScoreDataList.Clear();
			for (int i = 0; i < selectRivalScoreDataList.Count; i++)
			{
				SelectMusicRivalScoreDataList.Add(selectRivalScoreDataList[i]);
			}
		}

		public void UpdateUserRivalMusic(ulong rivalID, int musicID, int difficulty, int achivement, int dxScore)
		{
			if (!IsActiveRivalUser(rivalID))
			{
				return;
			}
			List<Manager.UserDatas.UserRivalMusic> list = UserRivalMusicList[rivalID][difficulty];
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].MusicId == musicID)
				{
					if (list[i].Achievement < achivement)
					{
						list[i].Achievement = achivement;
					}
					if (list[i].DeluxscoreMax < dxScore)
					{
						list[i].DeluxscoreMax = dxScore;
					}
					return;
				}
			}
			list.Add(new Manager.UserDatas.UserRivalMusic(musicID)
			{
				Level = difficulty,
				Achievement = achivement,
				DeluxscoreMax = dxScore
			});
		}

		public Manager.UserDatas.UserRivalMusic GetUserRivalMusic(ulong rivalID, int musicID, int difficulty)
		{
			List<Manager.UserDatas.UserRivalMusic> list = UserRivalMusicList[rivalID][difficulty];
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].MusicId == musicID)
				{
					return list[i];
				}
			}
			return new Manager.UserDatas.UserRivalMusic(musicID)
			{
				Level = difficulty,
				Achievement = -1,
				DeluxscoreMax = -1
			};
		}

		public UserRivalScoreDataList CreateUserRivalScoreData(int musicID, int difficulty, int achivement, int dxScore)
		{
			UserRivalScoreDataList userRivalScoreDataList = new UserRivalScoreDataList();
			int num = Singleton<DataManager>.Instance.GetMusic(musicID).notesData[difficulty].maxNotes * 3;
			int percent = 0;
			int num2 = ((dxScore >= 0) ? dxScore : 0);
			if (num > 0)
			{
				percent = num2 * 100 / num;
			}
			UserRivalScoreData item = new UserRivalScoreData
			{
				Rank = 0,
				UserID = Detail.UserID,
				UserName = Detail.UserName,
				Achievement = achivement,
				Deluxscore = dxScore,
				DeluxcoreRankRate = GameManager.GetDeluxcoreRank(percent),
				isMyScore = true,
				isDummy = false,
				isView = (UserRivalList.Count > 0)
			};
			userRivalScoreDataList.Add(item);
			for (int i = 0; i < 3; i++)
			{
				if (UserRivalList.Count <= i)
				{
					userRivalScoreDataList.Add(UserRivalScoreData.GetDummyUserRivalScoreData());
					continue;
				}
				ulong rivalID = UserRivalList[i].RivalID;
				difficulty = ((musicID >= 100000) ? 10 : difficulty);
				Manager.UserDatas.UserRivalMusic userRivalMusic = GetUserRivalMusic(rivalID, musicID, difficulty);
				int percent2 = 0;
				int num3 = ((userRivalMusic.DeluxscoreMax >= 0) ? userRivalMusic.DeluxscoreMax : 0);
				if (num > 0)
				{
					percent2 = num3 * 100 / num;
				}
				UserRivalScoreData item2 = new UserRivalScoreData
				{
					Rank = 0,
					UserID = UserRivalList[i].RivalID,
					UserName = UserRivalList[i].RivalName,
					Achievement = userRivalMusic.Achievement,
					Deluxscore = userRivalMusic.DeluxscoreMax,
					DeluxcoreRankRate = GameManager.GetDeluxcoreRank(percent2),
					isMyScore = false,
					isDummy = false,
					isView = true
				};
				userRivalScoreDataList.Add(item2);
			}
			return userRivalScoreDataList;
		}

		public bool IsFavoriteItemMusic(int id)
		{
			int item = ((id < 10000) ? (id + 10000) : id);
			int item2 = ((id < 10000) ? id : (id % 10000));
			if (!NewFavoriteMusicList.Contains(item))
			{
				return NewFavoriteMusicList.Contains(item2);
			}
			return true;
		}

		public bool IsMaxFavoriteMusic()
		{
			return NewFavoriteMusicList.Count >= 30;
		}

		public bool UpdateFavoriteItemMusic(int id)
		{
			if (id >= 100000)
			{
				return false;
			}
			bool flag = false;
			int num = ((id < 10000) ? (id + 10000) : id);
			int num2 = ((id < 10000) ? id : (id % 10000));
			Singleton<DataManager>.Instance.GetMusic(num);
			if (Singleton<DataManager>.Instance.GetMusic(num2) != null)
			{
				if (NewFavoriteMusicList.Contains(num))
				{
					NewFavoriteMusicList.Remove(num);
					return false;
				}
				if (NewFavoriteMusicList.Contains(num2))
				{
					NewFavoriteMusicList.Remove(num2);
					return false;
				}
				NewFavoriteMusicList.Add(num2);
				return true;
			}
			if (NewFavoriteMusicList.Contains(num))
			{
				NewFavoriteMusicList.Remove(num);
				return false;
			}
			if (NewFavoriteMusicList.Contains(num2))
			{
				NewFavoriteMusicList.Remove(num2);
				return false;
			}
			NewFavoriteMusicList.Add(num);
			return true;
		}

		public void CheckInitUserMission()
		{
			GameWeeklyData gameWeeklyData = Singleton<OperationManager>.Instance.GetGameWeeklyData();
			long unixTime = TimeManager.GetUnixTime(gameWeeklyData.updateDate);
			long unixTime2 = TimeManager.GetUnixTime(WeeklyData.LastLoginWeek);
			if (unixTime > unixTime2)
			{
				WeeklyData.BeforeLoginWeek = WeeklyData.LastLoginWeek;
				WeeklyData.LastLoginWeek = gameWeeklyData.updateDate;
				WeeklyData.FriendBonusFlag = false;
				InitUserMission();
			}
		}

		public void InitUserMission()
		{
			MissionList.Clear();
			foreach (KeyValuePair<int, MissionData> mission in Singleton<DataManager>.Instance.GetMissions())
			{
				MissionData value = mission.Value;
				MissionMusicConditionData missionMusicConditionData = null;
				if (value.MissionType == MissionTypeID.MusicPlay && value.MissionLevel == Manager.MaiStudio.MissionLevelID.Level2)
				{
					missionMusicConditionData = Singleton<DataManager>.Instance.GetMissionMusicConditionData(Detail.HighestRating);
				}
				Manager.UserDatas.UserMissionData userMissionData = new Manager.UserDatas.UserMissionData
				{
					Type = (int)value.MissionType,
					Difficulty = (int)value.MissionLevel,
					TargetGenreId = ((missionMusicConditionData != null) ? 1 : 0),
					ConditionGenreId = ((missionMusicConditionData != null) ? 1 : 0),
					ConditionGenreTableId = (int)(missionMusicConditionData?.RankID ?? RankID.D),
					ClearFlag = false,
					IsActive = (value.MissionLevel == Manager.MaiStudio.MissionLevelID.Level1)
				};
				if (value.MissionType == MissionTypeID.Login)
				{
					userMissionData.TargetGenreTableId = 0;
				}
				else if (missionMusicConditionData != null)
				{
					userMissionData.TargetGenreTableId = missionMusicConditionData.musicLevelID.id;
				}
				else
				{
					userMissionData.TargetGenreTableId = Singleton<OperationManager>.Instance.GetWeeklyMissionCategory();
				}
				if (!MissionList.ContainsKey(userMissionData.Type))
				{
					MissionList.Add(userMissionData.Type, new List<Manager.UserDatas.UserMissionData>());
				}
				MissionList[userMissionData.Type].Add(userMissionData);
			}
		}

		public void UpdateMissionActive()
		{
			bool flag = false;
			if (MissionList.ContainsKey(0))
			{
				foreach (Manager.UserDatas.UserMissionData item in MissionList[0])
				{
					if (item.Difficulty == 0)
					{
						item.IsActive = true;
						flag = item.ClearFlag;
					}
					if (item.Difficulty == 1 && flag)
					{
						item.IsActive = true;
					}
				}
			}
			flag = false;
			if (MissionList.ContainsKey(1))
			{
				foreach (Manager.UserDatas.UserMissionData item2 in MissionList[1])
				{
					if (item2.Difficulty == 0)
					{
						item2.IsActive = true;
						flag = item2.ClearFlag;
					}
					if (item2.Difficulty == 1 && flag)
					{
						item2.IsActive = true;
					}
				}
			}
			flag = false;
			if (!MissionList.ContainsKey(2))
			{
				return;
			}
			foreach (Manager.UserDatas.UserMissionData item3 in MissionList[2])
			{
				if (item3.Difficulty == 0)
				{
					item3.IsActive = true;
					flag = item3.ClearFlag;
				}
				if (item3.Difficulty == 1 && flag)
				{
					item3.IsActive = true;
				}
			}
		}

		public bool IsMissionComplete()
		{
			foreach (KeyValuePair<int, List<Manager.UserDatas.UserMissionData>> mission in MissionList)
			{
				foreach (Manager.UserDatas.UserMissionData item in mission.Value)
				{
					if (!item.ClearFlag)
					{
						return false;
					}
				}
			}
			return true;
		}

		public bool IsActiveMission()
		{
			if (MissionList.Count <= 0 || IsNewUser())
			{
				return false;
			}
			foreach (KeyValuePair<int, List<Manager.UserDatas.UserMissionData>> mission in MissionList)
			{
				foreach (Manager.UserDatas.UserMissionData item in mission.Value)
				{
					MissionData missionData = Singleton<DataManager>.Instance.GetMissionData(item);
					if (missionData == null)
					{
						return false;
					}
					if (!DataManager.IsActiveMissionData(missionData))
					{
						return false;
					}
				}
			}
			return true;
		}

		public void CheckDisableCollection(CollectionGenreID type)
		{
			switch (type)
			{
			case CollectionGenreID.Icon:
			{
				IconData icon = Singleton<DataManager>.Instance.GetIcon(Detail.EquipIconID);
				bool flag2 = Detail.EquipIconID == 2 || Detail.EquipIconID == 3 || IconList.Find((Manager.UserDatas.UserItem item) => item.itemId == Detail.EquipIconID) != null;
				if (icon == null || (icon != null && icon.disable) || !flag2)
				{
					Detail.EquipIconID = 1;
				}
				break;
			}
			case CollectionGenreID.Plate:
			{
				PlateData plate = Singleton<DataManager>.Instance.GetPlate(Detail.EquipPlateID);
				bool flag3 = Detail.EquipPlateID == 2 || Detail.EquipPlateID == 3 || PlateList.Find((Manager.UserDatas.UserItem item) => item.itemId == Detail.EquipPlateID) != null;
				if (plate == null || (plate != null && plate.disable) || !flag3)
				{
					Detail.EquipPlateID = 1;
				}
				break;
			}
			case CollectionGenreID.Frame:
			{
				FrameData frame = Singleton<DataManager>.Instance.GetFrame(Detail.EquipFrameID);
				bool flag4 = Detail.EquipFrameID == 2 || Detail.EquipFrameID == 3 || FrameList.Find((Manager.UserDatas.UserItem item) => item.itemId == Detail.EquipFrameID) != null;
				if (frame == null || (frame != null && frame.disable) || !flag4)
				{
					Detail.EquipFrameID = 1;
				}
				break;
			}
			case CollectionGenreID.Title:
			{
				TitleData title = Singleton<DataManager>.Instance.GetTitle(Detail.EquipTitleID);
				bool flag = Detail.EquipTitleID == 2 || Detail.EquipTitleID == 3 || TitleList.Find((Manager.UserDatas.UserItem item) => item.itemId == Detail.EquipTitleID) != null;
				if (title == null || (title != null && title.disable) || !flag)
				{
					Detail.EquipTitleID = 1;
				}
				break;
			}
			}
		}

		public void CheckDisableFavoriteCollection(CollectionGenreID type)
		{
			switch (type)
			{
			case CollectionGenreID.Icon:
			{
				List<int> favoriteIconList = FavoriteIconList;
				for (int num4 = favoriteIconList.Count - 1; num4 >= 0; num4--)
				{
					IconData d4 = Singleton<DataManager>.Instance.GetIcon(favoriteIconList[num4]);
					if (d4 == null || (d4 != null && d4.disable) || IconList.Find((Manager.UserDatas.UserItem x) => x.itemId == d4.GetID()) == null)
					{
						favoriteIconList.RemoveAt(num4);
					}
				}
				break;
			}
			case CollectionGenreID.Plate:
			{
				List<int> favoritePlateList = FavoritePlateList;
				for (int num2 = favoritePlateList.Count - 1; num2 >= 0; num2--)
				{
					PlateData d2 = Singleton<DataManager>.Instance.GetPlate(favoritePlateList[num2]);
					if (d2 == null || (d2 != null && d2.disable) || PlateList.Find((Manager.UserDatas.UserItem x) => x.itemId == d2.GetID()) == null)
					{
						favoritePlateList.RemoveAt(num2);
					}
				}
				break;
			}
			case CollectionGenreID.Frame:
			{
				List<int> favoriteFrameList = FavoriteFrameList;
				for (int num3 = favoriteFrameList.Count - 1; num3 >= 0; num3--)
				{
					FrameData d3 = Singleton<DataManager>.Instance.GetFrame(favoriteFrameList[num3]);
					if (d3 == null || (d3 != null && d3.disable) || FrameList.Find((Manager.UserDatas.UserItem x) => x.itemId == d3.GetID()) == null)
					{
						favoriteFrameList.RemoveAt(num3);
					}
				}
				break;
			}
			case CollectionGenreID.Title:
			{
				List<int> favoriteTitleList = FavoriteTitleList;
				for (int num = favoriteTitleList.Count - 1; num >= 0; num--)
				{
					TitleData d = Singleton<DataManager>.Instance.GetTitle(favoriteTitleList[num]);
					if (d == null || (d != null && d.disable) || TitleList.Find((Manager.UserDatas.UserItem x) => x.itemId == d.GetID()) == null)
					{
						favoriteTitleList.RemoveAt(num);
					}
				}
				break;
			}
			}
		}

		public void SetCollectionID(CollectionGenreID type, int ID)
		{
			switch (type)
			{
			case CollectionGenreID.Icon:
				switch (ID)
				{
				case 2:
				{
					List<Manager.UserDatas.UserItem> list2 = new List<Manager.UserDatas.UserItem>();
					for (int j = 0; j < IconList.Count; j++)
					{
						if (IconList[j].itemId != 10)
						{
							list2.Add(IconList[j]);
						}
					}
					Detail.ViewIconID = GetCollectionRandomID(list2);
					break;
				}
				case 3:
				{
					List<int> list = new List<int>();
					for (int i = 0; i < FavoriteIconList.Count; i++)
					{
						if (FavoriteIconList[i] != 10)
						{
							list.Add(FavoriteIconList[i]);
						}
					}
					if (IsEqualFavoriteListNum(Collection.Icon, 0))
					{
						Detail.EquipIconID = 1;
					}
					else
					{
						Detail.ViewIconID = GetFavoriteCollectionRandomID(list);
					}
					break;
				}
				default:
					Detail.ViewIconID = ID;
					break;
				}
				break;
			case CollectionGenreID.Plate:
				switch (ID)
				{
				case 2:
					Detail.ViewPlateID = GetCollectionRandomID(PlateList);
					break;
				case 3:
					if (IsEqualFavoriteListNum(Collection.Plate, 0))
					{
						Detail.EquipPlateID = 1;
					}
					else
					{
						Detail.ViewPlateID = GetFavoriteCollectionRandomID(FavoritePlateList);
					}
					break;
				default:
					Detail.ViewPlateID = ID;
					break;
				}
				break;
			case CollectionGenreID.Frame:
				switch (ID)
				{
				case 2:
					Detail.ViewFrameID = GetCollectionRandomID(FrameList);
					break;
				case 3:
					if (IsEqualFavoriteListNum(Collection.Frame, 0))
					{
						Detail.EquipFrameID = 1;
					}
					else
					{
						Detail.ViewFrameID = GetFavoriteCollectionRandomID(FavoriteFrameList);
					}
					break;
				default:
					Detail.ViewFrameID = ID;
					break;
				}
				break;
			case CollectionGenreID.Title:
				switch (ID)
				{
				case 2:
					Detail.ViewTitleID = GetCollectionRandomID(TitleList);
					break;
				case 3:
					if (IsEqualFavoriteListNum(Collection.Title, 0))
					{
						Detail.EquipTitleID = 1;
					}
					else
					{
						Detail.ViewTitleID = GetFavoriteCollectionRandomID(FavoriteTitleList);
					}
					break;
				default:
					Detail.ViewTitleID = ID;
					break;
				}
				break;
			}
		}

		public int GetCollectionRandomID(List<Manager.UserDatas.UserItem> list)
		{
			int index = Random.Range(0, list.Count);
			return list[index].itemId;
		}

		public int GetFavoriteCollectionRandomID(List<int> list)
		{
			int index = Random.Range(0, list.Count);
			return list[index];
		}

		public void AddIntimateItem(int num, bool addNewGet = false)
		{
			if (IntimateItemList.Count == 0)
			{
				Manager.UserDatas.UserItem userItem = new Manager.UserDatas.UserItem(10001);
				userItem.stock = 0;
				IntimateItemList.Add(userItem);
			}
			int stock = IntimateItemList[0].stock;
			IntimateItemList[0].stock += num;
			if (IntimateItemList[0].stock > 9999)
			{
				IntimateItemList[0].stock = 9999;
			}
			if (addNewGet)
			{
				int num2 = IntimateItemList[0].stock - stock;
				for (int i = 0; i < num2; i++)
				{
					NewItemList.Add(new Manager.UserDatas.UserItem(14));
				}
			}
		}

		public bool IsClearSelectKaleidxScopeGate(int gateId)
		{
			foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope in userKaleidxScopeList)
			{
				if (userKaleidxScope.gateId == gateId)
				{
					return userKaleidxScope.isClear;
				}
			}
			return false;
		}

		public void AddKaleidxScopeGate(int gateId)
		{
			bool flag = false;
			foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope2 in userKaleidxScopeList)
			{
				if (userKaleidxScope2.gateId == gateId)
				{
					userKaleidxScope2.isGateFound = true;
					flag = true;
				}
			}
			if (!flag)
			{
				Manager.UserDatas.UserKaleidxScope userKaleidxScope = new Manager.UserDatas.UserKaleidxScope();
				userKaleidxScope.gateId = gateId;
				userKaleidxScope.isGateFound = true;
				userKaleidxScopeList.Add(userKaleidxScope);
			}
		}

		public void AddKaleidxScopeKey(int keyId)
		{
			bool flag = false;
			KaleidxScopeCourseData kaleidxScopeCourseByKeyId = Singleton<DataManager>.Instance.GetKaleidxScopeCourseByKeyId(keyId);
			foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope2 in userKaleidxScopeList)
			{
				if (userKaleidxScope2.gateId == kaleidxScopeCourseByKeyId.gateName.id)
				{
					userKaleidxScope2.isKeyFound = true;
					flag = true;
				}
			}
			if (!flag)
			{
				Manager.UserDatas.UserKaleidxScope userKaleidxScope = new Manager.UserDatas.UserKaleidxScope();
				userKaleidxScope.gateId = kaleidxScopeCourseByKeyId.gateName.id;
				userKaleidxScope.isKeyFound = true;
				userKaleidxScopeList.Add(userKaleidxScope);
			}
		}

		public void ForceAddMasterKey()
		{
			int num = 7;
			bool flag = false;
			foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope2 in userKaleidxScopeList)
			{
				if (userKaleidxScope2.gateId == num)
				{
					userKaleidxScope2.isKeyFound = true;
					flag = true;
				}
			}
			if (!flag)
			{
				Manager.UserDatas.UserKaleidxScope userKaleidxScope = new Manager.UserDatas.UserKaleidxScope();
				userKaleidxScope.gateId = num;
				userKaleidxScope.isKeyFound = true;
				userKaleidxScopeList.Add(userKaleidxScope);
			}
		}

		public void AddSpecialKaleidxScope(int kaleidxScopeId, bool isGateFound, bool isKeyFound, bool isInfoWatched)
		{
			bool flag = false;
			KaleidxScopeCourseData kaleidxScopeCourse = Singleton<DataManager>.Instance.GetKaleidxScopeCourse(kaleidxScopeId);
			foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope2 in userKaleidxScopeList)
			{
				if (userKaleidxScope2.gateId == kaleidxScopeCourse.gateName.id)
				{
					userKaleidxScope2.isGateFound = isGateFound;
					userKaleidxScope2.isKeyFound = isKeyFound;
					userKaleidxScope2.isInfoWatched = isInfoWatched;
					flag = true;
				}
			}
			if (!flag)
			{
				Manager.UserDatas.UserKaleidxScope userKaleidxScope = new Manager.UserDatas.UserKaleidxScope();
				userKaleidxScope.gateId = kaleidxScopeCourse.gateName.id;
				userKaleidxScope.isGateFound = isGateFound;
				userKaleidxScope.isKeyFound = isKeyFound;
				userKaleidxScope.isInfoWatched = isInfoWatched;
				userKaleidxScopeList.Add(userKaleidxScope);
			}
		}

		public Manager.UserDatas.UserKaleidxScope GetUserKaleidxScopeData(int gateId)
		{
			foreach (Manager.UserDatas.UserKaleidxScope userKaleidxScope in userKaleidxScopeList)
			{
				if (userKaleidxScope.gateId == gateId)
				{
					return userKaleidxScope;
				}
			}
			return null;
		}

		public void AddCirclePoint(int addPoint)
		{
			if (IsEntry && !IsGuest() && !IsNewUser() && userCircleDataResult.circleId != 0L && aggrDate != "" && !userCirclePointDataList.Any((Manager.UserDatas.UserCirclePointData userCirclePointData) => userCirclePointData.aggrDate == aggrDate))
			{
				Manager.UserDatas.UserCirclePointData userCirclePointData2 = new Manager.UserDatas.UserCirclePointData();
				userCirclePointData2.circleId = userCircleDataResult.circleId;
				userCirclePointData2.userName = Detail.UserName;
				userCirclePointData2.aggrDate = aggrDate;
				userCirclePointDataList.Add(userCirclePointData2);
			}
			foreach (Manager.UserDatas.UserCirclePointData userCirclePointData3 in userCirclePointDataList)
			{
				if (userCirclePointData3.aggrDate == aggrDate)
				{
					userCirclePointData3.point += addPoint;
					userCirclePointData3.recordDate = TimeManager.GetNowDateString();
					break;
				}
			}
		}

		public bool IsGetCirclePointRewardThisCredit()
		{
			if (isGetCircleRewardInThisCredit)
			{
				return true;
			}
			string resultAggrDate = userCirclePointRankingResult.aggrDate;
			if (resultAggrDate == "" || isProvisionalCircle)
			{
				return false;
			}
			Manager.UserDatas.UserCirclePointData userCirclePointData2 = userCirclePointDataList.Find((Manager.UserDatas.UserCirclePointData userCirclePointData) => userCirclePointData.aggrDate == resultAggrDate);
			if (userCirclePointData2 != null)
			{
				return !userCirclePointData2.rewardGet;
			}
			return true;
		}

		public void SetCirclePointRewardGet(string setAggrDate, bool newRewardGet)
		{
			Manager.UserDatas.UserCirclePointData userCirclePointData2 = userCirclePointDataList.Find((Manager.UserDatas.UserCirclePointData userCirclePointData) => userCirclePointData.aggrDate == setAggrDate);
			if (IsEntry && !IsGuest() && !IsNewUser() && userCircleDataResult.circleId != 0L && setAggrDate != "" && userCirclePointData2 == null)
			{
				userCirclePointData2 = new Manager.UserDatas.UserCirclePointData();
				userCirclePointData2.circleId = userCircleDataResult.circleId;
				userCirclePointData2.userName = Detail.UserName;
				userCirclePointData2.aggrDate = setAggrDate;
				userCirclePointData2.recordDate = TimeManager.GetNowDateString();
				userCirclePointDataList.Add(userCirclePointData2);
			}
			if (!userCirclePointData2.rewardGet && newRewardGet)
			{
				isGetCircleRewardInThisCredit = newRewardGet;
			}
			userCirclePointData2.rewardGet = newRewardGet;
		}

		public bool IsJoinProvisionalCircle()
		{
			if (GameManager.IsEventMode)
			{
				return false;
			}
			if (IsGuest())
			{
				return false;
			}
			if (IsNewUser())
			{
				return false;
			}
			if (userCircleDataResult.circleId != 0L)
			{
				return false;
			}
			GameFestaData gameFestaData = Singleton<OperationManager>.Instance.GetGameFesta().gameFestaData;
			if (Singleton<FestaManager>.Instance.isOpenFesta && gameFestaData.isCircleJoinNotAllowed)
			{
				return false;
			}
			if (Singleton<OperationManager>.Instance.GetPlaceCircle().returnCode == 0)
			{
				return false;
			}
			return true;
		}

		public void JudgeProvisionalCircle()
		{
			if (IsJoinProvisionalCircle())
			{
				Net.VO.Mai2.PlaceCircleResponseData placeCircle = Singleton<OperationManager>.Instance.GetPlaceCircle();
				userCircleDataResult.circleId = placeCircle.circleId;
				userCircleDataResult.isPlace = true;
				aggrDate = placeCircle.aggrDate;
				isProvisionalCircle = true;
			}
		}

		public string Dump()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("IsEntry:\t" + IsEntry);
			stringBuilder.AppendLine("IsGuest:\t" + IsGuest());
			stringBuilder.AppendLine("UserID:\t" + Detail.UserID);
			stringBuilder.AppendLine("UserName:\t" + Detail.UserName);
			stringBuilder.AppendLine("Rating:\t" + Detail.Rating);
			stringBuilder.AppendLine("SelectMapID:\t" + Detail.SelectMapID);
			stringBuilder.AppendLine("LastLoginDate:\t" + Detail.LastLoginDate);
			stringBuilder.AppendLine($"CardList\t{CardList.Count}");
			stringBuilder.AppendLine($"MapList\t{MapList.Count}");
			stringBuilder.AppendLine($"CharaList\t{CharaList.Count}");
			return stringBuilder.ToString();
		}
	}
}
