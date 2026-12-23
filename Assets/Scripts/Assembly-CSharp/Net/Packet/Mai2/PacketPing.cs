using System;
using System.Diagnostics;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketPing : Packet
	{
		private Stopwatch sw = new Stopwatch();

		private int _timeout = 4000;

		private readonly Action<int> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketPing(Action<int> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<PingRequestVO, PingResponseVO> query = new NetQuery<PingRequestVO, PingResponseVO>("Ping", 0uL);
			Create(query, _timeout, 0, 0);
			sw.Reset();
			sw.Start();
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
				sw.Stop();
				_onDone((int)sw.ElapsedMilliseconds);
				break;
			case PacketState.Error:
				_onError?.Invoke(base.Status);
				break;
			}
			return base.State;
		}
	}
}
