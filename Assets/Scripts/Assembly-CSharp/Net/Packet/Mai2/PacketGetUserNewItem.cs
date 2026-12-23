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
	public class PacketGetUserNewItem : Packet
	{
		private readonly Action<UserItem> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetUserNewItem(int index, UserData src, int maxTrackNo, Action<UserItem> onDone, Action<PacketStatus> onError = null)
			: this(UserID.IsGuest(src.Detail.UserID) ? UserID.GuestID(Auth.LocationId) : src.Detail.UserID, Convert(index, src, maxTrackNo), onDone, onError)
		{
		}

		public PacketGetUserNewItem(ulong userId, List<UserPlaylog> userPlaylogList, Action<UserItem> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			Create(GetNetQuery(userId, (int)Singleton<SystemConfig>.Instance.config.romVersionInfo.versionNo.versionCode, userPlaylogList));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				UserItem obj = SafeNullMember((base.Query as NetQuery<UserNewItemRequestVO, UserNewItemResponseVO>).Response);
				_onDone(obj);
				break;
			}
			case PacketState.Error:
				_onError?.Invoke(base.Status);
				break;
			}
			return base.State;
		}

		private NetQuery<UserNewItemRequestVO, UserNewItemResponseVO> GetNetQuery(ulong userId, int romVersion, List<UserPlaylog> userPlaylogList)
		{
			NetQuery<UserNewItemRequestVO, UserNewItemResponseVO> netQuery = new NetQuery<UserNewItemRequestVO, UserNewItemResponseVO>("GetUserNewItemApi", userId);
			netQuery.Request.userId = userId;
			netQuery.Request.version = romVersion;
			netQuery.Request.userPlaylogList = userPlaylogList.ToArray();
			return netQuery;
		}

		private static UserItem SafeNullMember(UserNewItemResponseVO src)
		{
			UserItem result = default(UserItem);
			result.itemKind = src.itemKind;
			result.itemId = src.itemId;
			result.stock = 1;
			result.isValid = true;
			return result;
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
