using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketUpsertUserPlaceCircleRegist : Packet
	{
		private readonly Action<UserPlaceCircleRegistData> _onDone;

		private readonly Action<PacketStatus> _onError;

		private UserPlaceCircleRegistData responseData;

		public PacketUpsertUserPlaceCircleRegist(ulong userId, long circleId, Action<UserPlaceCircleRegistData> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserPlaceCircleRegistRequestVO, UserPlaceCircleRegistResponseVO> netQuery = new NetQuery<UserPlaceCircleRegistRequestVO, UserPlaceCircleRegistResponseVO>("UpsertUserPlaceCircleRegistApi", userId);
			netQuery.Request.userId = (long)userId;
			netQuery.Request.circleId = circleId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserPlaceCircleRegistRequestVO, UserPlaceCircleRegistResponseVO> netQuery = base.Query as NetQuery<UserPlaceCircleRegistRequestVO, UserPlaceCircleRegistResponseVO>;
				SetResponseData(netQuery.Response);
				_onDone(responseData);
				break;
			}
			case PacketState.Error:
				_onError?.Invoke(base.Status);
				break;
			}
			return base.State;
		}

		private void SetResponseData(UserPlaceCircleRegistResponseVO src)
		{
			responseData.returnCode = src.returnCode;
			responseData.apiName = src.apiName;
		}
	}
}
