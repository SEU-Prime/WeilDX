using System;
using MAI2.Util;
using Manager;
using Net.Packet;
using Process.MapCore;
using Process.UserDataNet.State;
using Process.UserDataNet.State.UserDataDLState.Exist;

namespace Process
{
	public class UserNewItemListDLProcess : MapProcess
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
			InheritMusicDownload = 20
		}

		private readonly ProcessContext<UserNewItemListDLProcess> _context;

		private int _userIndex;

		private readonly Action _state;

		public bool IsDone { get; private set; }

		public bool IsError { get; private set; }

		public UserNewItemListDLProcess(ProcessDataContainer container, bool isInherit = false)
			: base(container, ProcessType.NetworkProcess)
		{
			_context = new ProcessContext<UserNewItemListDLProcess>(this);
			_context.AddState(10, new StateUserNewItemListDownload());
			_context.AddState(20, new StateUserNewItemListDownload());
			_state = StateUserDataCheck;
		}

		public override void OnStart()
		{
			if (!Singleton<OperationManager>.Instance.IsAliveServer)
			{
				TerminateProcess();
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
				ToNextUser();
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

		public void ToNextUser()
		{
			if (++_userIndex >= 2)
			{
				TerminateProcess();
			}
			else
			{
				State = _state;
			}
		}

		public void OnError(PacketStatus err)
		{
			TerminateProcess();
			IsDone = false;
			IsError = true;
		}

		private void TerminateProcess()
		{
			SetStateTerminate();
			IsDone = true;
		}

		public override object HandleMessage(Message message)
		{
			switch ((MessageID)message.Id)
			{
			case MessageID.Kill:
				container.processManager.ReleaseProcess(this);
				break;
			case MessageID.IsDone:
				return IsDone;
			case MessageID.IsError:
				return IsError;
			}
			return null;
		}

		public void Kill()
		{
			container.processManager.ReleaseProcess(this);
		}
	}
}
