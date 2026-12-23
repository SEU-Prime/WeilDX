using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserKaleidxScope : Packet
	{
		private readonly Action<UserKaleidxScope[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetUserKaleidxScope(ulong userId, Action<UserKaleidxScope[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserKaleidxScopeRequestVO, UserKaleidxScopeResponseVO> netQuery = new NetQuery<UserKaleidxScopeRequestVO, UserKaleidxScopeResponseVO>("GetUserKaleidxScopeApi", userId);
			netQuery.Request.userId = userId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserKaleidxScopeRequestVO, UserKaleidxScopeResponseVO> netQuery = base.Query as NetQuery<UserKaleidxScopeRequestVO, UserKaleidxScopeResponseVO>;
				_onDone(netQuery.Response.userKaleidxScopeList ?? Array.Empty<UserKaleidxScope>());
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
