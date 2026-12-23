using System;
using System.Collections.Generic;
using Manager;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketUpsertClientPlayTime : Packet
	{
		private readonly Action<int> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly Queue<DailyLog> _dailyLogs;

		public PacketUpsertClientPlayTime(Queue<DailyLog> dailyLogs, Action<int> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			_dailyLogs = dailyLogs;
			NetQuery<ClientPlayTimeRequestVO, UpsertResponseVO> netQuery = new NetQuery<ClientPlayTimeRequestVO, UpsertResponseVO>("UpsertClientPlayTimeApi", 0uL);
			_dailyLogs.Peek().Export(ref netQuery.Request.clientPlayTime);
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<ClientPlayTimeRequestVO, UpsertResponseVO> netQuery = base.Query as NetQuery<ClientPlayTimeRequestVO, UpsertResponseVO>;
				if (_dailyLogs.Count > 0)
				{
					_dailyLogs.Peek().Export(ref netQuery.Request.clientPlayTime);
					Create(netQuery);
				}
				else
				{
					_onDone(netQuery.Response.returnCode);
				}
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
