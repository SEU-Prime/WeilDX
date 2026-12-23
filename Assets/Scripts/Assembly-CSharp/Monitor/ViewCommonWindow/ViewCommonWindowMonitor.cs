using MAI2.Util;
using Manager;
using UnityEngine;

namespace Monitor.ViewCommonWindow
{
	public class ViewCommonWindowMonitor : MonitorBase
	{
		private enum MonitorState
		{
			None,
			Init,
			PreWait,
			Wait,
			MoveRight,
			MoveLeft,
			PreExit,
			Exit,
			Finish,
			End
		}

		[SerializeField]
		public ViewCommonWindowButtonController _buttonController;

		private MonitorState _state = MonitorState.End;

		private int _timer;

		private int _sub_count;

		private int _monitorID;

		public bool _isEntry;

		public bool _isGuest;

		private bool _isCheckLR;

		private bool _isRight = true;

		private bool _isLeft = true;

		public bool _isCheckBack;

		public bool _isBack;

		private bool _isEnableBack;

		public int _MessageID;

		public bool _isRequest;

		public void BackButtonAnim(InputManager.ButtonSetting button)
		{
			int animationActive = 0;
			if (_isCheckBack && !_isBack)
			{
				_buttonController.SetAnimationActive(animationActive);
				_isBack = true;
			}
		}

		public void RightButtonAnim(InputManager.ButtonSetting button)
		{
			int animationActive = 1;
			if (_isCheckLR && !_isRight && !_isLeft)
			{
				_buttonController.SetAnimationActive(animationActive);
				_isRight = true;
			}
		}

		public void LeftButtonAnim(InputManager.ButtonSetting button)
		{
			int animationActive = 2;
			if (_isCheckLR && !_isRight && !_isLeft)
			{
				_buttonController.SetAnimationActive(animationActive);
				_isLeft = true;
			}
		}

		public void BackStart()
		{
			if (!_isEnableBack)
			{
				_isEnableBack = true;
				_buttonController.SetVisible(true, default(int));
				_isCheckBack = true;
			}
		}

		public void ResetBackStart()
		{
			if (_isEnableBack)
			{
				_buttonController.SetVisible(false, default(int));
			}
			_isEnableBack = false;
			_isCheckBack = false;
			_isBack = false;
		}

		public override void Initialize(int monIndex, bool active)
		{
			_monitorID = monIndex;
			base.Initialize(monIndex, active);
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
			_isEntry = userData.IsEntry;
			_isGuest = userData.IsGuest();
			if (!_isEntry)
			{
				_state = MonitorState.End;
				return;
			}
			_buttonController.Initialize(_monitorID);
			_buttonController.SetVisible(false, default(int));
			_buttonController.SetVisibleImmediate(false, 1);
			_buttonController.SetVisibleImmediate(false, 2);
			_MessageID = 0;
			_isRequest = false;
			_state = MonitorState.None;
		}

		public override void ViewUpdate()
		{
			if (_timer > 0)
			{
				_timer--;
			}
			switch (_state)
			{
			case MonitorState.None:
				_state = MonitorState.Init;
				break;
			case MonitorState.Init:
				_isCheckBack = true;
				_buttonController.SetVisible(true, default(int));
				_isCheckLR = true;
				_buttonController.SetVisibleImmediate(true, 1);
				_buttonController.SetVisibleImmediate(true, 2);
				_state = MonitorState.PreWait;
				BackStart();
				_timer = 6;
				break;
			case MonitorState.PreWait:
				if (_timer == 0)
				{
					_state = MonitorState.Wait;
				}
				break;
			case MonitorState.Wait:
				if (_isBack)
				{
					_state = MonitorState.PreExit;
				}
				else if (_isRight)
				{
					_MessageID++;
					_MessageID %= 182;
					_isRequest = true;
					_state = MonitorState.MoveRight;
				}
				else if (_isLeft)
				{
					_MessageID--;
					_MessageID += 182;
					_MessageID %= 182;
					_isRequest = true;
					_state = MonitorState.MoveLeft;
				}
				break;
			case MonitorState.MoveRight:
				_isRight = false;
				_state = MonitorState.Wait;
				break;
			case MonitorState.MoveLeft:
				_isLeft = false;
				_state = MonitorState.Wait;
				break;
			case MonitorState.PreExit:
				ResetBackStart();
				_isCheckBack = false;
				_isCheckLR = false;
				_state = MonitorState.Exit;
				_timer = 6;
				break;
			case MonitorState.Exit:
				if (_timer == 0)
				{
					_buttonController.SetVisible(false, default(int));
					_buttonController.SetVisibleImmediate(false, 1);
					_buttonController.SetVisibleImmediate(false, 2);
					_state = MonitorState.Finish;
					_timer = 6;
				}
				break;
			case MonitorState.Finish:
				if (_timer == 0)
				{
					_state = MonitorState.End;
				}
				break;
			}
		}

		public bool IsEnd()
		{
			return _state == MonitorState.End;
		}
	}
}
