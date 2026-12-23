using System;
using AMDaemon.Allnet;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetPlaceCircle : Packet
	{
		private readonly Action<PlaceCircleResponseData> _onDone;

		private readonly Action<PacketStatus> _onError;

		private PlaceCircleResponseData responseData;

		public PacketGetPlaceCircle(Action<PlaceCircleResponseData> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<PlaceCircleRequestVO, PlaceCircleResponseVO> netQuery = new NetQuery<PlaceCircleRequestVO, PlaceCircleResponseVO>("GetPlaceCircleDataApi", 0uL);
			netQuery.Request.placeId = (int)Auth.LocationId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<PlaceCircleRequestVO, PlaceCircleResponseVO> netQuery = base.Query as NetQuery<PlaceCircleRequestVO, PlaceCircleResponseVO>;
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

		private void SetResponseData(PlaceCircleResponseVO src)
		{
			responseData.returnCode = src.returnCode;
			responseData.circleId = src.circleId;
			responseData.aggrDate = src.aggrDate;
		}
	}
}
