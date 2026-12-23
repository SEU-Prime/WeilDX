using System;
using System.Collections.Generic;
using AMDaemon.Allnet;
using MAI2.Util;
using Manager;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketUpsertUserAll : Packet
	{
		private readonly Action<int> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketUpsertUserAll(int index, UserData src, int maxTrackNo, Action<int> onDone, Action<PacketStatus> onError = null)
			: this(index, UserID.IsGuest(src.Detail.UserID) ? UserID.GuestID(Auth.LocationId) : src.Detail.UserID, ToUserAll(index, src), Convert(index, src, maxTrackNo), onDone, onError)
		{
		}

		public PacketUpsertUserAll(int index, ulong userId, UserAll src, List<UserPlaylog> userPlaylogList, Action<int> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserAllRequestVO, UpsertResponseVO> netQuery = new NetQuery<UserAllRequestVO, UpsertResponseVO>("UpsertUserAllApi", userId);
			netQuery.Request.userId = userId;
			netQuery.Request.playlogId = Singleton<NetDataManager>.Instance.GetLoginVO(index)?.loginId ?? Singleton<NetDataManager>.Instance.GetGuestLogId(index);
			netQuery.Request.isEventMode = GameManager.IsEventMode;
			netQuery.Request.isFreePlay = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsFreePlay();
			netQuery.Request.loginDateTime = Singleton<NetDataManager>.Instance.GetLoginVO(index)?.loginDateTime ?? userPlaylogList[0].loginDate;
			netQuery.Request.userPlaylogList = userPlaylogList.ToArray();
			netQuery.Request.upsertUserAll = src;
			Create(netQuery, NetConfig.TimeOutInMSecLong);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserAllRequestVO, UpsertResponseVO> netQuery = base.Query as NetQuery<UserAllRequestVO, UpsertResponseVO>;
				_onDone(netQuery.Response.returnCode);
				break;
			}
			case PacketState.Error:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketUpsertUserAll);
				_onError?.Invoke(base.Status);
				break;
			}
			return base.State;
		}

		private static UserAll ToUserAll(int index, UserData src)
		{
			UserAll dst = new UserAll();
			src.ExportUserAll(index, ref dst);
			return dst;
		}

		private static List<UserPlaylog> Convert(int index, UserData src, int maxTrackNo)
		{
			List<UserPlaylog> list = new List<UserPlaylog>();
			for (int i = 0; i < maxTrackNo; i++)
			{
				list.Add(src.ExportUserPlaylog(index, i));
			}
			return list;
		}
	}
}
