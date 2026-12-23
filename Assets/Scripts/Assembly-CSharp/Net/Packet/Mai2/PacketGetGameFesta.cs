using System;
using AMDaemon.Allnet;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetGameFesta : Packet
	{
		private readonly Action<GameFestaResponseData> _onDone;

		private readonly Action<PacketStatus> _onError;

		private GameFestaResponseData responseData;

		public PacketGetGameFesta(Action<GameFestaResponseData> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<GameFestaRequestVO, GameFestaResponseVO> netQuery = new NetQuery<GameFestaRequestVO, GameFestaResponseVO>("GetGameFestaApi", 0uL);
			netQuery.Request.placeId = (int)Auth.LocationId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<GameFestaRequestVO, GameFestaResponseVO> netQuery = base.Query as NetQuery<GameFestaRequestVO, GameFestaResponseVO>;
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

		private void SetResponseData(GameFestaResponseVO src)
		{
			responseData.gameFestaData.eventId = src.gameFestaData.eventId;
			responseData.gameFestaData.isRallyPeriod = src.gameFestaData.isRallyPeriod;
			responseData.gameFestaData.isCircleJoinNotAllowed = src.gameFestaData.isCircleJoinNotAllowed;
			responseData.gameFestaData.jackingFestaSideId = src.gameFestaData.jackingFestaSideId;
			responseData.gameFestaData.festaSideDataList = src.gameFestaData.festaSideDataList;
			if (responseData.gameFestaData.festaSideDataList == null)
			{
				responseData.gameFestaData.festaSideDataList = Array.Empty<FestaSideData>();
			}
			responseData.gameResultFestaData.eventId = src.gameResultFestaData.eventId;
			responseData.gameResultFestaData.resultFestaSideDataList = src.gameResultFestaData.resultFestaSideDataList;
			if (responseData.gameResultFestaData.resultFestaSideDataList == null)
			{
				responseData.gameResultFestaData.resultFestaSideDataList = Array.Empty<ResultFestaSideData>();
			}
		}
	}
}
