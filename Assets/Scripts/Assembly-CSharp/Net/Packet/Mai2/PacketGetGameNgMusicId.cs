using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetGameNgMusicId : Packet
	{
		private readonly Action<int[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetGameNgMusicId(Action<int[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<GameNgMusicIdRequestVO, GameNgMusicIdResponseVO> query = new NetQuery<GameNgMusicIdRequestVO, GameNgMusicIdResponseVO>("GetGameNgMusicIdApi", 0uL);
			Create(query);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<GameNgMusicIdRequestVO, GameNgMusicIdResponseVO> netQuery = base.Query as NetQuery<GameNgMusicIdRequestVO, GameNgMusicIdResponseVO>;
				_onDone(netQuery.Response.musicIdList ?? Array.Empty<int>());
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
