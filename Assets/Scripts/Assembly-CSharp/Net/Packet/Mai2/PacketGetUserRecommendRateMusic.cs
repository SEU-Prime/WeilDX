using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserRecommendRateMusic : Packet
	{
		private readonly Action<UserRecommendRateMusic[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetUserRecommendRateMusic(ulong userId, Action<UserRecommendRateMusic[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserRecommendRateMusicRequestVO, UserRecommendRateMusicResponseVO> netQuery = new NetQuery<UserRecommendRateMusicRequestVO, UserRecommendRateMusicResponseVO>("GetUserRecommendRateMusicApi", userId);
			netQuery.Request.userId = userId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserRecommendRateMusicRequestVO, UserRecommendRateMusicResponseVO> netQuery = base.Query as NetQuery<UserRecommendRateMusicRequestVO, UserRecommendRateMusicResponseVO>;
				_onDone(netQuery.Response.userRecommendRateMusicIdList ?? Array.Empty<UserRecommendRateMusic>());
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
