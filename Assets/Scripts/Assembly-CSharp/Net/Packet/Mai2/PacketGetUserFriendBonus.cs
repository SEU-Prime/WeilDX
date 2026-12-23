using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserFriendBonus : Packet
	{
		private readonly Action<UserFriendBonus> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetUserFriendBonus(ulong userId, Action<UserFriendBonus> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			Create(GetNetQuery(userId));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserFriendBonusRequestVO, UserFriendBonusResponseVO> netQuery = base.Query as NetQuery<UserFriendBonusRequestVO, UserFriendBonusResponseVO>;
				UserFriendBonus obj = CreateFriendBonus(netQuery.Response);
				_onDone(obj);
				break;
			}
			case PacketState.Error:
				_onError?.Invoke(base.Status);
				break;
			}
			return base.State;
		}

		private NetQuery<UserFriendBonusRequestVO, UserFriendBonusResponseVO> GetNetQuery(ulong userId)
		{
			NetQuery<UserFriendBonusRequestVO, UserFriendBonusResponseVO> netQuery = new NetQuery<UserFriendBonusRequestVO, UserFriendBonusResponseVO>("GetUserFriendBonusApi", userId);
			netQuery.Request.userId = userId;
			return netQuery;
		}

		private UserFriendBonus CreateFriendBonus(UserFriendBonusResponseVO response)
		{
			UserFriendBonus result = default(UserFriendBonus);
			result.returnCode = response.returnCode;
			result.getMiles = response.getMiles;
			return result;
		}
	}
}
