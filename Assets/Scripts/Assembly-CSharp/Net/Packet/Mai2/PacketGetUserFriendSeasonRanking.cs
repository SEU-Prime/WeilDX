using System;
using System.Collections.Generic;
using System.Linq;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketGetUserFriendSeasonRanking : Packet
	{
		private readonly Action<UserFriendSeasonRanking[]> _onDone;

		private readonly Action<PacketStatus> _onError;

		private readonly List<UserFriendSeasonRankingResponseVO> _responseVOs;

		public PacketGetUserFriendSeasonRanking(ulong userId, Action<UserFriendSeasonRanking[]> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			_responseVOs = new List<UserFriendSeasonRankingResponseVO>();
			ResetRetryCountAtStart();
			Create(GetNetQuery(userId, 0L));
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				if (IsRetryCountOverAtDownload())
				{
					AddUserDataDownloadError();
					_onError?.Invoke(PacketStatus.ErrorTimeout);
					break;
				}
				NetQuery<UserFriendSeasonRankingRequestVO, UserFriendSeasonRankingResponseVO> netQuery = base.Query as NetQuery<UserFriendSeasonRankingRequestVO, UserFriendSeasonRankingResponseVO>;
				SafeNullMember(netQuery.Response);
				_responseVOs.Add(netQuery.Response);
				if (netQuery.Response.nextIndex != 0L)
				{
					Create(GetNetQuery(netQuery.Response.userId, netQuery.Response.nextIndex));
					break;
				}
				_onDone(_responseVOs.SelectMany((UserFriendSeasonRankingResponseVO i) => i.userFriendSeasonRankingList).ToArray());
				break;
			}
			case PacketState.Error:
				_onError?.Invoke(base.Status);
				break;
			}
			return base.State;
		}

		private NetQuery<UserFriendSeasonRankingRequestVO, UserFriendSeasonRankingResponseVO> GetNetQuery(ulong userId, long nextIndex)
		{
			NetQuery<UserFriendSeasonRankingRequestVO, UserFriendSeasonRankingResponseVO> netQuery = new NetQuery<UserFriendSeasonRankingRequestVO, UserFriendSeasonRankingResponseVO>("GetUserFriendSeasonRankingApi", userId);
			netQuery.Request.userId = userId;
			netQuery.Request.nextIndex = nextIndex;
			return netQuery;
		}

		private static void SafeNullMember(UserFriendSeasonRankingResponseVO src)
		{
			if (src.userFriendSeasonRankingList == null)
			{
				src.userFriendSeasonRankingList = Array.Empty<UserFriendSeasonRanking>();
			}
		}
	}
}
