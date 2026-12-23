using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserFesta : Packet
	{
		private readonly Action<UserFestaResponseData> _onDone;

		private readonly Action<PacketStatus> _onError;

		private UserFestaResponseData responseData;

		public PacketGetUserFesta(ulong userId, Action<UserFestaResponseData> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserFestaRequestVO, UserFestaResponseVO> netQuery = new NetQuery<UserFestaRequestVO, UserFestaResponseVO>("GetUserFestaApi", userId);
			netQuery.Request.userId = (long)userId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserFestaRequestVO, UserFestaResponseVO> netQuery = base.Query as NetQuery<UserFestaRequestVO, UserFestaResponseVO>;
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

		private void SetResponseData(UserFestaResponseVO src)
		{
			responseData.userFestaData.eventId = src.userFestaData.eventId;
			responseData.userFestaData.circleId = src.userFestaData.circleId;
			responseData.userFestaData.festaSideId = src.userFestaData.festaSideId;
			responseData.userFestaData.circleTotalFestaPoint = src.userFestaData.circleTotalFestaPoint;
			responseData.userFestaData.currentTotalFestaPoint = src.userFestaData.currentTotalFestaPoint;
			responseData.userFestaData.circleRankInFestaSide = src.userFestaData.circleRankInFestaSide;
			responseData.userFestaData.circleRecordDate = src.userFestaData.circleRecordDate;
			responseData.userFestaData.isDailyBonus = src.userFestaData.isDailyBonus;
			responseData.userFestaData.participationRewardGet = src.userFestaData.participationRewardGet;
			responseData.userFestaData.receivedRewardBorder = src.userFestaData.receivedRewardBorder;
			responseData.userResultFestaData.eventId = src.userResultFestaData.eventId;
			responseData.userResultFestaData.circleId = src.userResultFestaData.circleId;
			responseData.userResultFestaData.circleName = src.userResultFestaData.circleName;
			responseData.userResultFestaData.festaSideId = src.userResultFestaData.festaSideId;
			responseData.userResultFestaData.circleRankInFestaSide = src.userResultFestaData.circleRankInFestaSide;
			responseData.userResultFestaData.circleTotalFestaPoint = src.userResultFestaData.circleTotalFestaPoint;
			responseData.userResultFestaData.receivedRewardBorder = src.userResultFestaData.receivedRewardBorder;
			responseData.userResultFestaData.resultRewardGet = src.userResultFestaData.resultRewardGet;
		}
	}
}
