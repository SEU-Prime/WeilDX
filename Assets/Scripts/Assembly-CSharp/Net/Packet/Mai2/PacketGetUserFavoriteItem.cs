using System;
using System.Collections.Generic;
using System.Linq;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserFavoriteItem : Packet
	{
		private readonly Action<UserFavoriteItem[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly List<UserFavoriteItemResponseVO> _responseVOs;

		private bool _isAllFavoriteItem;

		public PacketGetUserFavoriteItem(ulong userId, int kind, bool isAllFavoriteItem, Action<UserFavoriteItem[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			_isAllFavoriteItem = isAllFavoriteItem;
			_responseVOs = new List<UserFavoriteItemResponseVO>();
			Create(GetNetQuery(userId, kind, 0uL, _isAllFavoriteItem));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserFavoriteItemRequestVO, UserFavoriteItemResponseVO> netQuery = base.Query as NetQuery<UserFavoriteItemRequestVO, UserFavoriteItemResponseVO>;
				SafeNullMember(netQuery.Response);
				_responseVOs.Add(netQuery.Response);
				if (netQuery.Response.nextIndex != 0L)
				{
					Create(GetNetQuery(netQuery.Response.userId, netQuery.Response.kind, 0uL, _isAllFavoriteItem));
					break;
				}
				_onDone(_responseVOs.SelectMany((UserFavoriteItemResponseVO i) => i.userFavoriteItemList).ToArray());
				break;
			}
			case PacketState.Error:
				_onError?.Invoke(base.Status);
				break;
			}
			return base.State;
		}

		private NetQuery<UserFavoriteItemRequestVO, UserFavoriteItemResponseVO> GetNetQuery(ulong userId, int kind, ulong nextIndex, bool isAllFavoriteItem)
		{
			NetQuery<UserFavoriteItemRequestVO, UserFavoriteItemResponseVO> netQuery = new NetQuery<UserFavoriteItemRequestVO, UserFavoriteItemResponseVO>("GetUserFavoriteItemApi", userId);
			netQuery.Request.userId = userId;
			netQuery.Request.kind = kind;
			netQuery.Request.nextIndex = nextIndex;
			netQuery.Request.isAllFavoriteItem = isAllFavoriteItem;
			return netQuery;
		}

		private static void SafeNullMember(UserFavoriteItemResponseVO src)
		{
			if (src.userFavoriteItemList == null)
			{
				src.userFavoriteItemList = Array.Empty<UserFavoriteItem>();
			}
		}
	}
}
