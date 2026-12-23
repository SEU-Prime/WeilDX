using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserFriendCheck : Packet
	{
		private readonly Action<UserFriendCheckResponseVO> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetUserFriendCheck(ulong userId1, ulong userId2, Action<UserFriendCheckResponseVO> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserFriendCheckRequestVO, UserFriendCheckResponseVO> netQuery = new NetQuery<UserFriendCheckRequestVO, UserFriendCheckResponseVO>("GetUserFriendCheckApi", userId1);
			netQuery.Request.userId1 = userId1;
			netQuery.Request.userId2 = userId2;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserFriendCheckRequestVO, UserFriendCheckResponseVO> netQuery = base.Query as NetQuery<UserFriendCheckRequestVO, UserFriendCheckResponseVO>;
				_onDone(netQuery.Response);
				break;
			}
			case PacketState.Error:
				_onError?.Invoke(base.Status);
				break;
			}
			return base.State;
		}
	}
}
