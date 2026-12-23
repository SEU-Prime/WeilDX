using System;
using System.Collections.Generic;
using AMDaemon.Allnet;
using MAI2.Util;
using MAI2System;
using Manager;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserNewItemList : Packet
	{
		private readonly Action<UserItem[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetUserNewItemList(int index, UserData userData, int maxTrackNo, Action<UserItem[]> onDone, Action<PacketStatus> onError = null)
			: this(UserID.IsGuest(userData.Detail.UserID) ? UserID.GuestID(Auth.LocationId) : userData.Detail.UserID, userData, Convert(index, userData, maxTrackNo), onDone, onError)
		{
		}

		public PacketGetUserNewItemList(ulong userId, UserData userData, List<UserPlaylog> userPlaylogList, Action<UserItem[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			Create(GetNetQuery(userId, (int)Singleton<SystemConfig>.Instance.config.romVersionInfo.versionNo.versionCode, userData, userPlaylogList));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				UserItem[] obj = SafeNullMember((base.Query as NetQuery<UserNewItemListRequestVO, UserNewItemListResponseVO>).Response);
				_onDone(obj);
				break;
			}
			case PacketState.Error:
				_onError?.Invoke(base.Status);
				break;
			}
			return base.State;
		}

		private NetQuery<UserNewItemListRequestVO, UserNewItemListResponseVO> GetNetQuery(ulong userId, int romVersion, UserData userData, List<UserPlaylog> userPlaylogList)
		{
			NetQuery<UserNewItemListRequestVO, UserNewItemListResponseVO> netQuery = new NetQuery<UserNewItemListRequestVO, UserNewItemListResponseVO>("GetUserNewItemListApi", userId);
			List<UserDetail> list = new List<UserDetail> { userData.Detail.Export() };
			netQuery.Request.userId = userId;
			netQuery.Request.version = romVersion;
			netQuery.Request.userData = list.ToArray();
			netQuery.Request.userPlaylogList = userPlaylogList.ToArray();
			return netQuery;
		}

		private static UserItem[] SafeNullMember(UserNewItemListResponseVO src)
		{
			UserItem[] array = new UserItem[src.userItemList.Length];
			for (int i = 0; i < src.userItemList.Length; i++)
			{
				array[i].itemKind = src.userItemList[i].itemKind;
				array[i].itemId = src.userItemList[i].itemId;
				array[i].stock = 1;
				array[i].isValid = true;
			}
			return array;
		}

		private static List<UserPlaylog> Convert(int index, UserData src, int maxTrackNo)
		{
			List<UserPlaylog> list = new List<UserPlaylog>();
			for (int i = 0; i < maxTrackNo; i++)
			{
				list.Add(src.ExportUserPlaylog(index, i));
			}
			return list;
		}
	}
}
