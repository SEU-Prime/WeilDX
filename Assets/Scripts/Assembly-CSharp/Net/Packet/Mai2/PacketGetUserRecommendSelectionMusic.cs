using System;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserRecommendSelectionMusic : Packet
	{
		private readonly Action<int[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketGetUserRecommendSelectionMusic(ulong userId, Action<int[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserRecommendSelectionMusicRequestVO, UserRecommendSelectionMusicResponseVO> netQuery = new NetQuery<UserRecommendSelectionMusicRequestVO, UserRecommendSelectionMusicResponseVO>("GetUserRecommendSelectMusicApi", userId);
			netQuery.Request.userId = userId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserRecommendSelectionMusicRequestVO, UserRecommendSelectionMusicResponseVO> netQuery = base.Query as NetQuery<UserRecommendSelectionMusicRequestVO, UserRecommendSelectionMusicResponseVO>;
				_onDone(netQuery.Response.userRecommendSelectionMusicIdList ?? Array.Empty<int>());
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
