using System;
using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Manager.UserDatas;
using Net.Packet.Helper;
using Net.Packet.Mai2;
using Net.VO.Mai2;

namespace Process.UserDataNet.State.UserDataDLState.Exist
{
	public class StateUserNewItemDownload : ProcessState<UserNewItemDLProcess>
	{
		protected Queue<Action> _actions;

		protected int _index;

		protected UserData _userData;

		protected int _maxTrackNo;

		protected List<UserPlaylog> userPlaylogList;

		public override void Init(params object[] args)
		{
			_index = (int)args[0];
			_userData = Singleton<UserDataManager>.Instance.GetUserData(_index);
			_maxTrackNo = Singleton<GamePlayManager>.Instance.GetScoreListCount();
			if (_actions == null)
			{
				_actions = new Queue<Action>();
			}
			_actions.Enqueue(GetUserNewItem);
			_actions.Enqueue(GotoNextState);
			_actions.Dequeue()();
		}

		private void GetUserNewItem()
		{
			PacketHelper.StartPacket(new PacketGetUserNewItem(_index, _userData, _maxTrackNo, delegate(Net.VO.Mai2.UserItem data)
			{
				AddNewItem(data);
				_actions.Dequeue()();
			}, Process.OnError));
		}

		private void AddNewItem(Net.VO.Mai2.UserItem userItem)
		{
			if (Singleton<DataManager>.Instance.ConvertItem2PresentID((ItemKind)userItem.itemKind, userItem.itemId, out var presentId))
			{
				_userData.NewItemList.Add(new Manager.UserDatas.UserItem(presentId));
			}
		}

		protected void GotoNextState()
		{
			Process.ToNextUser();
		}
	}
}
