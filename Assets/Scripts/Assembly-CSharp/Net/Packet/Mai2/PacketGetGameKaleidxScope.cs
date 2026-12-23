using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetGameKaleidxScope : Packet
	{
		private readonly Action<GameKaleidxScope[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetGameKaleidxScope(Action<GameKaleidxScope[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<GameKaleidxScopeRequestVO, GameKaleidxScopeResponseVO> query = new NetQuery<GameKaleidxScopeRequestVO, GameKaleidxScopeResponseVO>("GetGameKaleidxScopeApi", 0uL);
			Create(query);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<GameKaleidxScopeRequestVO, GameKaleidxScopeResponseVO> netQuery = base.Query as NetQuery<GameKaleidxScopeRequestVO, GameKaleidxScopeResponseVO>;
				_onDone(netQuery.Response.gameKaleidxScopeList ?? Array.Empty<GameKaleidxScope>());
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
