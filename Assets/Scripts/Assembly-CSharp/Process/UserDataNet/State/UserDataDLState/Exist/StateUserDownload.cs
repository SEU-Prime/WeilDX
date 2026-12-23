using System;
using System.Collections.Generic;
using System.Diagnostics;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Net;
using Net.Packet;
using Net.Packet.Helper;
using Net.Packet.Mai2;
using Net.VO.Mai2;
using UnityEngine;
using Util;

namespace Process.UserDataNet.State.UserDataDLState.Exist
{
	public class StateUserDownload : ProcessState<UserDataDLProcess>
	{
		protected Queue<Action> _actions;

		protected int _index;

		protected ulong _userId;

		protected NetUserData _dst;

		protected int _rivalIdIndex;

		protected string _accessCode;

		protected Stopwatch sw = new Stopwatch();

		protected int _retryCount;

		public override void Init(params object[] args)
		{
			_index = (int)args[0];
			_userId = Singleton<UserDataManager>.Instance.GetUserData(_index).Detail.UserID;
			_dst = Singleton<NetDataManager>.Instance.GetNetUserData(_index);
			_accessCode = Singleton<UserDataManager>.Instance.GetUserData(_index).Detail.AccessCode;
			sw.Reset();
			sw.Start();
			_retryCount = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.GetErrorNum(BackupNetworkInformationRecord.ErrorKind.Packet_Retry);
			if (_actions == null)
			{
				_actions = new Queue<Action>();
			}
			if (!Process._isFriendRegist)
			{
				Init();
			}
			else
			{
				InitFriendRegist();
			}
			_actions.Enqueue(GotoNextState);
			CheckNextQueue();
		}

		private void Init()
		{
			_actions.Enqueue(GetUserData);
			_actions.Enqueue(GetUserCharacter);
			_actions.Enqueue(GetUserItemPlate);
			_actions.Enqueue(GetUserItemTitle);
			_actions.Enqueue(GetUserItemPartner);
			_actions.Enqueue(GetUserItemIcon);
			_actions.Enqueue(GetUserPresent);
			_actions.Enqueue(GetUserItemFrame);
			_actions.Enqueue(GetUserItemTicket);
			_actions.Enqueue(GetUserMusicUnlock);
			_actions.Enqueue(GetUserMusicUnlockMaster);
			_actions.Enqueue(GetUserMusicUnlockReMaster);
			_actions.Enqueue(GetUserMusicUnlockStrong);
			_actions.Enqueue(GetUserCourse);
			_actions.Enqueue(GetUserCharge);
			_actions.Enqueue(GetUserFavoriteIcon);
			_actions.Enqueue(GetUserFavoritePlate);
			_actions.Enqueue(GetUserFavoriteTitle);
			_actions.Enqueue(GetUserFavoriteChara);
			_actions.Enqueue(GetUserFavoriteFrame);
			_actions.Enqueue(GetUserGhost);
			_actions.Enqueue(GetUserMap);
			_actions.Enqueue(GetUserLoginBonus);
			_actions.Enqueue(GetUserRegion);
			_actions.Enqueue(GetUserRecommendRateMusic);
			_actions.Enqueue(GetUserRecommendSelectionMusic);
			_actions.Enqueue(GetUserOption);
			_actions.Enqueue(GetUserExtend);
			_actions.Enqueue(GetUserRating);
			_actions.Enqueue(GetUserMusic);
			_actions.Enqueue(GetUserActivity);
			_actions.Enqueue(GetUserRival);
			_actions.Enqueue(GetUserRivalData);
			_actions.Enqueue(GetUserRivalMusic);
			_actions.Enqueue(GetUserFavoriteMusic);
			_actions.Enqueue(GetUserMission);
			_actions.Enqueue(GetUserFriendBonus);
			_actions.Enqueue(GetUserPartnerCloseness);
			_actions.Enqueue(GetUserIntimateItem);
			_actions.Enqueue(GetUserShopStock);
			_actions.Enqueue(GetUserKaleidxScope);
			_actions.Enqueue(GetUserCircleData);
			_actions.Enqueue(GetUserCirclePointRanking);
			_actions.Enqueue(GetUserCirclePointData);
			_actions.Enqueue(GetUserFesta);
			if (Singleton<ScoreRankingManager>.Instance.ScoreRankings.Count != 0)
			{
				_actions.Enqueue(GetUserScoreRanking);
			}
		}

		private void InitFriendRegist()
		{
			_actions.Enqueue(GetUserRival);
			_actions.Enqueue(GetUserRivalData);
			_actions.Enqueue(GetUserRivalMusic);
		}

		private void CheckNextQueue()
		{
			int errorNum = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.GetErrorNum(BackupNetworkInformationRecord.ErrorKind.Packet_Retry);
			if (sw.ElapsedMilliseconds > NetConfig.TimeOutMSecToErrorWithDownload || errorNum - _retryCount >= NetConfig.RetryCountToErrorWithDownload)
			{
				sw.Stop();
				_actions.Clear();
				Process.OnError(PacketStatus.ErrorTimeout);
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.UserDataDownloadError);
			}
			else
			{
				_actions.Dequeue()();
			}
		}

		private void GetUserData()
		{
			PacketHelper.StartPacket(new PacketGetUserData(_userId, delegate(UserDetail data, int banState)
			{
				_dst.Detail = data;
				_dst.Detail.accessCode = _accessCode;
				_dst.Detail.banState = banState;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserCard()
		{
			PacketHelper.StartPacket(new PacketGetUserCard(_userId, delegate(UserCard[] data)
			{
				_dst.CardList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserCharacter()
		{
			PacketHelper.StartPacket(new PacketGetUserCharacter(_userId, delegate(UserCharacter[] data)
			{
				_dst.CharacterList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		protected void GetUserItemPlate()
		{
			GetUserItem(ItemKind.Plate);
		}

		protected void GetUserItemTitle()
		{
			GetUserItem(ItemKind.Title);
		}

		protected void GetUserItemIcon()
		{
			GetUserItem(ItemKind.Icon);
		}

		private void GetUserItemPartner()
		{
			GetUserItem(ItemKind.Partner);
		}

		private void GetUserPresent()
		{
			GetUserItem(ItemKind.Present);
		}

		private void GetUserItemFrame()
		{
			GetUserItem(ItemKind.Frame);
		}

		private void GetUserItemTicket()
		{
			GetUserItem(ItemKind.Ticket);
		}

		private void GetUserMusicUnlock()
		{
			GetUserItem(ItemKind.Music);
		}

		private void GetUserMusicUnlockMaster()
		{
			GetUserItem(ItemKind.MusicMas);
		}

		private void GetUserMusicUnlockReMaster()
		{
			GetUserItem(ItemKind.MusicRem);
		}

		private void GetUserMusicUnlockStrong()
		{
			GetUserItem(ItemKind.MusicSrg);
		}

		private void GetUserIntimateItem()
		{
			GetUserItem(ItemKind.IntimateItem);
		}

		private void GetUserItem(ItemKind kind)
		{
			PacketHelper.StartPacket(new PacketGetUserItem(_userId, (long)kind, delegate(UserItem[] data)
			{
				_dst.ItemLists[kind] = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserFavoriteIcon()
		{
			PacketHelper.StartPacket(new PacketGetUserFavorite(_userId, 3, delegate(UserFavorite data)
			{
				_dst.FavoriteList[(ItemKind)data.itemKind] = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserFavoritePlate()
		{
			PacketHelper.StartPacket(new PacketGetUserFavorite(_userId, 1, delegate(UserFavorite data)
			{
				_dst.FavoriteList[(ItemKind)data.itemKind] = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserFavoriteTitle()
		{
			PacketHelper.StartPacket(new PacketGetUserFavorite(_userId, 2, delegate(UserFavorite data)
			{
				_dst.FavoriteList[(ItemKind)data.itemKind] = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserFavoriteChara()
		{
			PacketHelper.StartPacket(new PacketGetUserFavorite(_userId, 10, delegate(UserFavorite data)
			{
				_dst.FavoriteList[(ItemKind)data.itemKind] = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserFavoriteFrame()
		{
			PacketHelper.StartPacket(new PacketGetUserFavorite(_userId, 11, delegate(UserFavorite data)
			{
				_dst.FavoriteList[(ItemKind)data.itemKind] = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserGhost()
		{
			PacketHelper.StartPacket(new PacketGetUserGhost(_userId, delegate(UserGhost[] data)
			{
				_dst.GhostList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserMap()
		{
			PacketHelper.StartPacket(new PacketGetUserMap(_userId, delegate(UserMap[] data)
			{
				_dst.MapList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserLoginBonus()
		{
			PacketHelper.StartPacket(new PacketGetUserLoginBonus(_userId, delegate(Net.VO.Mai2.UserLoginBonus[] data)
			{
				_dst.LoginBonusList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserRegion()
		{
			PacketHelper.StartPacket(new PacketGetUserRegion(_userId, delegate(UserRegion[] data)
			{
				_dst.RegionList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserRecommendRateMusic()
		{
			PacketHelper.StartPacket(new PacketGetUserRecommendRateMusic(_userId, delegate(UserRecommendRateMusic[] data)
			{
				_dst.RateMusicList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserRecommendSelectionMusic()
		{
			PacketHelper.StartPacket(new PacketGetUserRecommendSelectionMusic(_userId, delegate(int[] data)
			{
				_dst.SelectionMusicList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserOption()
		{
			PacketHelper.StartPacket(new PacketGetUserOption(_userId, delegate(UserOption data)
			{
				_dst.Option = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserExtend()
		{
			PacketHelper.StartPacket(new PacketGetUserExtend(_userId, delegate(UserExtend data)
			{
				_dst.Extend = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserScoreRanking()
		{
			PacketHelper.StartPacket(new PacketGetUserScoreRanking(_userId, delegate(UserScoreRanking[] data)
			{
				_dst.ScoreRanking = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		protected void GetUserFriendSeasonRanking()
		{
			PacketHelper.StartPacket(new PacketGetUserFriendSeasonRanking(_userId, delegate(UserFriendSeasonRanking[] data)
			{
				_dst.FriendSeasonRankingList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserRating()
		{
			PacketHelper.StartPacket(new PacketGetUserRating(_userId, delegate(UserRating data)
			{
				_dst.Rating = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		protected void GetUserMusic()
		{
			PacketHelper.StartPacket(new PacketGetUserMusic(_userId, delegate(UserMusicDetail[] data)
			{
				_dst.MusicDetailList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		protected void GetUserCourse()
		{
			PacketHelper.StartPacket(new PacketGetUserCourse(_userId, delegate(UserCourse[] data)
			{
				_dst.CourseList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		protected void GetUserCharge()
		{
			PacketHelper.StartPacket(new PacketGetUserCharge(_userId, delegate(UserCharge[] data)
			{
				_dst.ChargeList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserPortrait()
		{
			PacketHelper.StartPacket(new PacketGetUserPortrait(_userId, delegate(UserPortrait[] _, byte[] bytes)
			{
				if (bytes.Length != 0)
				{
					Texture2D texture2D = new Texture2D(256, 256);
					texture2D.LoadImage(bytes);
					GameManager.FaceIconTexture[_index] = texture2D;
				}
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserActivity()
		{
			PacketHelper.StartPacket(new PacketGetUserActivity(_userId, delegate(UserActivity data)
			{
				_dst.Activity = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserRival()
		{
			GetUserFavoriteItem(FavoriteItemKind.RivalScore, isAllFavoriteItem: false);
		}

		private void GetUserFavoriteItem(FavoriteItemKind kind, bool isAllFavoriteItem)
		{
			PacketHelper.StartPacket(new PacketGetUserFavoriteItem(_userId, (int)kind, isAllFavoriteItem, delegate(UserFavoriteItem[] data)
			{
				_dst.FavoriteItemLists[kind] = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserRivalData()
		{
			if (_dst.FavoriteItemLists[FavoriteItemKind.RivalScore].Length == 0)
			{
				CheckNextQueue();
				return;
			}
			PacketHelper.StartPacket(new PacketGetUserRivalData(_userId, _dst.FavoriteItemLists[FavoriteItemKind.RivalScore], delegate(UserRivalData[] data)
			{
				_dst.UserRivalDataList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserRivalMusic()
		{
			if (_dst.FavoriteItemLists[FavoriteItemKind.RivalScore].Length == 0)
			{
				CheckNextQueue();
				return;
			}
			PacketHelper.StartPacket(new PacketGetUserRivalMusic(_userId, _dst.UserRivalDataList, delegate(Dictionary<ulong, UserRivalMusic[]> data)
			{
				_dst.UserRivalMusicLists = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserFavoriteMusic()
		{
			PacketHelper.StartPacket(new PacketGetUserFavoriteItem(_userId, 1, isAllFavoriteItem: false, delegate(UserFavoriteItem[] data)
			{
				_dst.FavoriteItemLists[FavoriteItemKind.FavoriteMusic] = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserMission()
		{
			PacketHelper.StartPacket(new PacketGetUserMissionData(_userId, delegate(UserMissionResponseData data)
			{
				_dst.WeeklyData = data.userWeeklyData;
				_dst.MissionList = data.userMissionDataList;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserFriendBonus()
		{
			PacketHelper.StartPacket(new PacketGetUserFriendBonus(_userId, delegate(UserFriendBonus data)
			{
				_dst.FriendBonusData = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserPartnerCloseness()
		{
			PacketHelper.StartPacket(new PacketGetUserPartnerCloseness(_userId, delegate(UserIntimate[] data)
			{
				_dst.UserPartnerClosenessDataList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserShopStock()
		{
			Safe.ReadonlySortedDictionary<int, ShopItemData> shopItems = Singleton<DataManager>.Instance.GetShopItems();
			List<long> list = new List<long>();
			foreach (KeyValuePair<int, ShopItemData> item in shopItems)
			{
				list.Add(item.Value.name.id);
			}
			PacketHelper.StartPacket(new PacketGetUserShopStock(_userId, list, delegate(UserShopStock[] data)
			{
				_dst.UserShopStockDataList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserKaleidxScope()
		{
			PacketHelper.StartPacket(new PacketGetUserKaleidxScope(_userId, delegate(UserKaleidxScope[] data)
			{
				_dst.UserKaleidxScopeDataList = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserCircleData()
		{
			PacketHelper.StartPacket(new PacketGetUserCircleData(_userId, delegate(UserCircleDataResult data)
			{
				_dst.CircleDataResult = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserCirclePointRanking()
		{
			PacketHelper.StartPacket(new PacketGetUserCirclePointRanking(_userId, _dst.CircleDataResult.circleId, delegate(UserCirclePointRankingResult data)
			{
				_dst.CirclePointRankingResult = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserCirclePointData()
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_index);
			long circleId = _dst.CircleDataResult.circleId;
			userData.userCircleDataResult.circleId = _dst.CircleDataResult.circleId;
			if (userData.IsJoinProvisionalCircle())
			{
				circleId = Singleton<OperationManager>.Instance.GetPlaceCircle().circleId;
				userData.userCircleDataResult.circleId = 0L;
			}
			PacketHelper.StartPacket(new PacketGetUserCirclePointData(_userId, circleId, delegate(UserCirclePointDataResult data)
			{
				_dst.CirclePointDataResult = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		private void GetUserFesta()
		{
			PacketHelper.StartPacket(new PacketGetUserFesta(_userId, delegate(UserFestaResponseData data)
			{
				_dst.FestaResponseData = data;
				CheckNextQueue();
			}, Process.OnError));
		}

		protected void GotoNextState()
		{
			_dst.UserId = _userId;
			Context.NextState(_index);
		}
	}
}
