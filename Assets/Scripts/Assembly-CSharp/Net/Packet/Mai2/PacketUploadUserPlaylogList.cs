using System;
using System.Collections.Generic;
using AMDaemon.Allnet;
using Manager;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketUploadUserPlaylogList : Packet
	{
		private readonly Action<int> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketUploadUserPlaylogList(int index, UserData src, int maxTrackNo, Action<int> onDone, Action<PacketStatus> onError = null)
			: this(UserID.IsGuest(src.Detail.UserID) ? UserID.GuestID(Auth.LocationId) : src.Detail.UserID, Convert(index, src, maxTrackNo), onDone, onError)
		{
		}

		public PacketUploadUserPlaylogList(ulong userId, List<UserPlaylog> userPlaylogList, Action<int> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserPlaylogListRequestVO, UpsertResponseVO> netQuery = new NetQuery<UserPlaylogListRequestVO, UpsertResponseVO>("UploadUserPlaylogListApi", userId);
			netQuery.Request.userPlaylogList = userPlaylogList.ToArray();
			netQuery.Request.userId = userId;
			Create(netQuery);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserPlaylogListRequestVO, UpsertResponseVO> netQuery = base.Query as NetQuery<UserPlaylogListRequestVO, UpsertResponseVO>;
				_onDone(netQuery.Response.returnCode);
				break;
			}
			case PacketState.Error:
				_onError?.Invoke(base.Status);
				break;
			}
			return base.State;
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
