using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserFriendRegist : Packet
	{
		private readonly Action<UserFriendRegistResponseVO> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetUserFriendRegist(ulong userId1, ulong userId2, Action<UserFriendRegistResponseVO> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserFriendRegistRequestVO, UserFriendRegistResponseVO> netQuery = new NetQuery<UserFriendRegistRequestVO, UserFriendRegistResponseVO>("UserFriendRegistApi", userId1);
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
				NetQuery<UserFriendRegistRequestVO, UserFriendRegistResponseVO> netQuery = base.Query as NetQuery<UserFriendRegistRequestVO, UserFriendRegistResponseVO>;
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
