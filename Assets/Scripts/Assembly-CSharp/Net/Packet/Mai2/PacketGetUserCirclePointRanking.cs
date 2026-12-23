using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserCirclePointRanking : Packet
	{
		private readonly Action<UserCirclePointRankingResult> _onDone;

		private readonly Action<PacketStatus> _onError;

		private UserCirclePointRankingResult responseData;

		public PacketGetUserCirclePointRanking(ulong userId, long circleId, Action<UserCirclePointRankingResult> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserCirclePointRankingRequestVO, UserCirclePointRankingResponseVO> netQuery = new NetQuery<UserCirclePointRankingRequestVO, UserCirclePointRankingResponseVO>("GetUserCirclePointRankingApi", userId);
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
				NetQuery<UserCirclePointRankingRequestVO, UserCirclePointRankingResponseVO> netQuery = base.Query as NetQuery<UserCirclePointRankingRequestVO, UserCirclePointRankingResponseVO>;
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

		private void SetResponseData(UserCirclePointRankingResponseVO src)
		{
			responseData.circleId = src.circleId;
			responseData.circleName = src.circleName;
			responseData.aggrDate = src.aggrDate;
			responseData.lastMonthCircleRank = src.lastMonthCircleRank;
			responseData.lastMonthPoint = src.lastMonthPoint;
		}
	}
}
