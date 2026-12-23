using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserCirclePointData : Packet
	{
		private readonly Action<UserCirclePointDataResult> _onDone;

		private readonly Action<PacketStatus> _onError;

		private UserCirclePointDataResult responseData;

		public PacketGetUserCirclePointData(ulong userId, long circleId, Action<UserCirclePointDataResult> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserCirclePointDataRequestVO, UserCirclePointDataResponseVO> netQuery = new NetQuery<UserCirclePointDataRequestVO, UserCirclePointDataResponseVO>("GetUserCirclePointDataApi", userId);
			netQuery.Request.userId = userId;
			netQuery.Request.circleId = circleId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserCirclePointDataRequestVO, UserCirclePointDataResponseVO> netQuery = base.Query as NetQuery<UserCirclePointDataRequestVO, UserCirclePointDataResponseVO>;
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

		private void SetResponseData(UserCirclePointDataResponseVO src)
		{
			responseData.userId = src.userId;
			responseData.aggrDate = src.aggrDate;
			responseData.userCirclePointDataList = src.userCirclePointDataList;
			if (responseData.userCirclePointDataList == null)
			{
				responseData.userCirclePointDataList = Array.Empty<UserCirclePointData>();
			}
		}
	}
}
