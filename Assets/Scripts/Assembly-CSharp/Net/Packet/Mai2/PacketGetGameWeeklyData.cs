using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetGameWeeklyData : Packet
	{
		private readonly Action<GameWeeklyData> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetGameWeeklyData(Action<GameWeeklyData> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<GameWeeklyRequestVO, GameWeeklyResponseVO> query = new NetQuery<GameWeeklyRequestVO, GameWeeklyResponseVO>("GetGameWeeklyDataApi", 0uL);
			Create(query);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<GameWeeklyRequestVO, GameWeeklyResponseVO> netQuery = base.Query as NetQuery<GameWeeklyRequestVO, GameWeeklyResponseVO>;
				_onDone(netQuery.Response.gameWeeklyData);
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
