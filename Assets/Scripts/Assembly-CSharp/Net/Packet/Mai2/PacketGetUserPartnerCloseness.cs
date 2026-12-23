using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserPartnerCloseness : Packet
	{
		private readonly Action<UserIntimate[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetUserPartnerCloseness(ulong userId, Action<UserIntimate[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserIntimateRequestVO, UserIntimateResponseVO> netQuery = new NetQuery<UserIntimateRequestVO, UserIntimateResponseVO>("GetUserIntimateApi", userId);
			netQuery.Request.userId = userId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserIntimateRequestVO, UserIntimateResponseVO> netQuery = base.Query as NetQuery<UserIntimateRequestVO, UserIntimateResponseVO>;
				_onDone(netQuery.Response.userIntimateList ?? Array.Empty<UserIntimate>());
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
