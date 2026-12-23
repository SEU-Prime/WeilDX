using MAI2.Util;
using Manager;
using Net.Packet.Helper;
using Net.Packet.Mai2;
using Net.VO.Mai2;
using UnityEngine;

namespace Process.UserDataNet.State.UserDataULState
{
	public class StateULUserLogout : ProcessState<UserDataULProcess>
	{
		private ulong _userId;

		private int _index;

		public override void Init(params object[] args)
		{
			_index = (int)args[0];
			_userId = Singleton<UserDataManager>.Instance.GetUserData(_index).Detail.UserID;
			RequestUserLogout();
		}

		private void RequestUserLogout()
		{
			PacketHelper.StartPacket(new PacketUserLogout(_index, _userId, LogoutType.Logout, Singleton<UserDataManager>.Instance.GetUserData(_index).Detail.AccessCode, delegate(UserLogoutResponseVO vo)
			{
				Singleton<OperationManager>.Instance.SetToken(_userId, vo.token);
				Process.NextUserIndex();
			}, delegate
			{
				UnityEngine.Debug.LogError("PacketUserLogout is Error.");
				Process.NextUserIndex();
			}));
		}
	}
}
