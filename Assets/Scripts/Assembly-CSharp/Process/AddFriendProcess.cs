using System;
using System.Collections.Generic;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Monitor;
using Net.Packet;
using Net.Packet.Helper;
using Net.Packet.Mai2;
using Net.VO.Mai2;
using Process.FriendSeasonRanking;
using Process.LoginBonus;
using UnityEngine;

namespace Process
{
	public class AddFriendProcess : ProcessBase
	{
		public enum MessageID
		{
			Kill = 100,
			IsDone = 200,
			IsError = 300
		}

		public enum AddFriendSequence
		{
			Init,
			Wait,
			Disp,
			AddFriendInit,
			AddFriendPacket,
			RivalScorePacket,
			AddFriendPacketFinish,
			AddFriendDisp,
			DispEnd,
			Error,
			Release
		}

		private AddFriendSequence _state;

		private AddFriendMonitor[] _monitors;

		private bool _isTimeUp;

		public bool[] _isMajorVersionUp = new bool[2];

		protected Queue<Action> _actions;

		private float _timeCounter;

		private bool _isDone;

		private bool _isError;

		private int[] _returnCode = new int[2];

		public AddFriendProcess(ProcessDataContainer dataContainer, params object[] args)
			: base(dataContainer)
		{
			if (args == null)
			{
				return;
			}
			uint num = (uint)args.Length;
			if (num == 2)
			{
				for (int i = 0; i < 2; i++)
				{
					_isMajorVersionUp[i] = (bool)args[i];
				}
			}
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/AddFriend/AddFriendProcess");
			_monitors = new AddFriendMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<AddFriendMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<AddFriendMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].SetAssetManager(container.assetManager);
				_monitors[i].Initialize(i, isActive: true);
			}
			container.processManager.PrepareTimer(15, 0, isEntry: false, TimeUp);
			container.processManager.NotificationFadeIn();
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_state)
			{
			case AddFriendSequence.Init:
				_state = AddFriendSequence.Wait;
				break;
			case AddFriendSequence.Wait:
				if (_monitors[0].IsEndAnimation() && _monitors[1].IsEndAnimation())
				{
					_state = AddFriendSequence.Disp;
					for (int i = 0; i < _monitors.Length; i++)
					{
						_monitors[i].SetState(_state);
					}
				}
				break;
			case AddFriendSequence.Disp:
			{
				for (int k = 0; k < _monitors.Length; k++)
				{
					if (_monitors[k].IsInputStateNone() && InputManager.GetButtonDown(k, InputManager.ButtonSetting.Button04))
					{
						_monitors[k].PressedButton(InputManager.ButtonSetting.Button04);
						container.processManager.SetVisibleTimer(k, isVisible: false);
						_monitors[k].SetActiveButton(isActive: false);
						_monitors[0].SetActiveDecideObject(k, isActive: true);
						_monitors[1].SetActiveDecideObject(k, isActive: true);
					}
					else if (_monitors[k].IsInputStateNone() && InputManager.GetButtonDown(k, InputManager.ButtonSetting.Button05))
					{
						_monitors[k].PressedButton(InputManager.ButtonSetting.Button05);
					}
				}
				if (_monitors[0].IsAddFriendCancel() || _monitors[1].IsAddFriendCancel() || _isTimeUp)
				{
					_state = AddFriendSequence.DispEnd;
					for (int l = 0; l < _monitors.Length; l++)
					{
						container.processManager.SetVisibleTimer(l, isVisible: false);
						_monitors[l].SetActiveButton(isActive: false);
					}
				}
				if (_monitors[0].IsAddFriend() && _monitors[1].IsAddFriend())
				{
					_state = AddFriendSequence.AddFriendInit;
					for (int m = 0; m < _monitors.Length; m++)
					{
						container.processManager.SetVisibleTimer(m, isVisible: false);
						_monitors[m].SetActiveButton(isActive: false);
					}
				}
				break;
			}
			case AddFriendSequence.AddFriendInit:
				if (_actions == null)
				{
					_actions = new Queue<Action>();
				}
				_actions.Enqueue(UserFriendRegist);
				_actions.Enqueue(FinishUserFriendRegist);
				_actions.Dequeue()();
				_state = AddFriendSequence.AddFriendPacket;
				break;
			case AddFriendSequence.RivalScorePacket:
				if ((bool)container.processManager.SendMessage(new Message(ProcessType.NetworkProcess, 300)))
				{
					OnError(PacketStatus.ErrorInternal);
				}
				if ((bool)container.processManager.SendMessage(new Message(ProcessType.NetworkProcess, 200)))
				{
					_isDone = true;
					_state = AddFriendSequence.AddFriendPacketFinish;
				}
				break;
			case AddFriendSequence.AddFriendPacketFinish:
			{
				for (int j = 0; j < _monitors.Length; j++)
				{
					container.processManager.ForcedCloseWindow(j);
					_monitors[j].UpdateDialogText();
				}
				_state = AddFriendSequence.AddFriendDisp;
				break;
			}
			case AddFriendSequence.AddFriendDisp:
				if (_monitors[0].IsEndAnimation() && _monitors[1].IsEndAnimation())
				{
					_state = AddFriendSequence.DispEnd;
				}
				break;
			case AddFriendSequence.DispEnd:
				_state = AddFriendSequence.Release;
				if (GameManager.IsKaleidxScopeMode)
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new LoginBonusProcess(container, _isMajorVersionUp[0], _isMajorVersionUp[1])), 50);
				}
				else if (Singleton<FestaManager>.Instance.isOpenFestaResult && Singleton<FestaManager>.Instance.CanAnyUserWatchFestaResult() && GameManager.IsNormalMode && !GameManager.IsEventMode)
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new FestaFinalResultProcess(container, _isMajorVersionUp[0], _isMajorVersionUp[1])), 50);
				}
				else
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new FriendSeasonRankingProcess(container, _isMajorVersionUp[0], _isMajorVersionUp[1])), 50);
				}
				break;
			case AddFriendSequence.Error:
				_timeCounter += Time.deltaTime;
				if (3f < _timeCounter)
				{
					_timeCounter = 0f;
					container.processManager.ForcedCloseWindow(0);
					container.processManager.ForcedCloseWindow(1);
					_state = AddFriendSequence.DispEnd;
				}
				break;
			case AddFriendSequence.AddFriendPacket:
			case AddFriendSequence.Release:
				break;
			}
		}

		public override void OnLateUpdate()
		{
		}

		public override void OnRelease()
		{
			if (_monitors == null)
			{
				return;
			}
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i] != null)
				{
					UnityEngine.Object.Destroy(_monitors[i].gameObject);
				}
			}
		}

		private void UserFriendRegist()
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(0L);
			PacketHelper.StartPacket(new PacketGetUserFriendRegist(userId2: Singleton<UserDataManager>.Instance.GetUserData(1L).Detail.UserID, userId1: userData.Detail.UserID, onDone: delegate(UserFriendRegistResponseVO data)
			{
				_returnCode[0] = data.returnCode1;
				_returnCode[1] = data.returnCode2;
				_actions.Dequeue()();
			}, onError: OnError));
		}

		private void FinishUserFriendRegist()
		{
			if (_returnCode[0] == 2 || _returnCode[1] == 2)
			{
				container.processManager.AddProcess(new UserDataDLProcess(container, isInherit: false, isFriendRegist: true), 50);
				_state = AddFriendSequence.RivalScorePacket;
			}
			else
			{
				_state = AddFriendSequence.AddFriendPacketFinish;
			}
		}

		private void TimeUp()
		{
			_isTimeUp = true;
		}

		public void OnError(PacketStatus err)
		{
			_isDone = false;
			_isError = true;
			container.processManager.EnqueueMessage(0, WindowMessageID.NetworkError);
			SoundManager.PlaySE(Cue.SE_ENTRY_AIME_ERROR, 0);
			container.processManager.EnqueueMessage(1, WindowMessageID.NetworkError);
			SoundManager.PlaySE(Cue.SE_ENTRY_AIME_ERROR, 1);
			_state = AddFriendSequence.Error;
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
