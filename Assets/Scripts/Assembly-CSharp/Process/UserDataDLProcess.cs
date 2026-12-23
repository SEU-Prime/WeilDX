using System;
using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Net.Packet;
using Net.Packet.Helper;
using Net.Packet.Mai2;
using Net.VO.Mai2;
using Process.MapCore;
using Process.UserDataNet.State;
using Process.UserDataNet.State.UserDataDLState.Exist;
using Process.UserDataNet.State.UserDataDLState.Inherit;

namespace Process
{
	public class UserDataDLProcess : MapProcess
	{
		public enum MessageID
		{
			Kill = 100,
			IsDone = 200,
			IsError = 300
		}

		private enum StateType
		{
			ExistUserDownload = 10,
			ExistUserStore = 11,
			InheritMusicDownload = 20,
			InheritMusicStore = 21
		}

		private readonly ProcessContext<UserDataDLProcess> _context;

		private int _userIndex;

		private bool _isDone;

		private bool _isError;

		private readonly Action _state;

		protected Queue<Action> _actions;

		public bool _isFriendRegist;

		public UserDataDLProcess(ProcessDataContainer container, bool isInherit = false, bool isFriendRegist = false)
			: base(container, ProcessType.NetworkProcess)
		{
			_context = new ProcessContext<UserDataDLProcess>(this);
			_isFriendRegist = isFriendRegist;
			_context.AddState(10, new StateUserDownload());
			_context.AddState(11, new StateUserStore());
			_context.AddState(20, new StateInheritDownload());
			_context.AddState(21, new StateUserInheritStore());
			_state = StateUserDataCheck;
		}

		public override void OnStart()
		{
			if (Singleton<OperationManager>.Instance.NetIconStatus == OperationManager.NetStatus.Offline)
			{
				OnError(PacketStatus.ErrorConnection);
			}
			else
			{
				State = _state;
			}
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			_context?.Execute((float)GameManager.GetGameMSecAdd() / 1000f);
		}

		private void StateUserDataCheck()
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_userIndex);
			if (!userData.IsEntry)
			{
				ToNextUser();
				return;
			}
			switch (userData.UserType)
			{
			case UserData.UserIDType.Guest:
			case UserData.UserIDType.New:
				if (_isFriendRegist)
				{
					SetStateTerminate();
					_context.SetState(10, _userIndex);
				}
				else
				{
					ToNextUser();
				}
				break;
			case UserData.UserIDType.Exist:
				SetStateTerminate();
				_context.SetState(10, _userIndex);
				break;
			case UserData.UserIDType.InheritFromFiNALE:
				SetStateTerminate();
				_context.SetState(20, _userIndex);
				break;
			default:
				TerminateProcess();
				break;
			}
		}

		private void GetUserFriendCheck()
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(0L);
			UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(1L);
			if (userData.Detail.FriendRegistSkip == 1 || userData2.Detail.FriendRegistSkip == 1)
			{
				_actions.Dequeue()();
				return;
			}
			PacketHelper.StartPacket(new PacketGetUserFriendCheck(userData.Detail.UserID, userData2.Detail.UserID, delegate(UserFriendCheckResponseVO data)
			{
				GameManager.FriendRegistReturnCode = data.returnCode;
				_actions.Dequeue()();
			}, OnError));
		}

		public void ToNextUser()
		{
			if (++_userIndex >= 2)
			{
				if (_actions == null)
				{
					_actions = new Queue<Action>();
				}
				if (Singleton<UserDataManager>.Instance.IsDoubleAimeUser())
				{
					State = _state;
					_actions.Enqueue(GetUserFriendCheck);
				}
				_actions.Enqueue(TerminateProcess);
				_actions.Dequeue()();
			}
			else
			{
				State = _state;
			}
		}

		public void OnError(PacketStatus err)
		{
			TerminateProcess();
			_isDone = false;
			_isError = true;
		}

		private void TerminateProcess()
		{
			SetStateTerminate();
			_isDone = true;
		}

		public override object HandleMessage(Message message)
		{
			switch ((MessageID)message.Id)
			{
			case MessageID.Kill:
				container.processManager.ReleaseProcess(this);
				break;
			case MessageID.IsDone:
				return _isDone;
			case MessageID.IsError:
				return _isError;
			}
			return null;
		}
	}
}
