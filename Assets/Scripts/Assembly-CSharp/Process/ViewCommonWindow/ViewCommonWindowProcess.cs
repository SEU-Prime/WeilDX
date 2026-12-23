using DB;
using MAI2.Util;
using Manager;
using Monitor.ViewCommonWindow;
using Process.CourseSelect;
using UnityEngine;

namespace Process.ViewCommonWindow
{
	public class ViewCommonWindowProcess : ProcessBase
	{
		private enum ViewCommonWindowState : byte
		{
			Wait,
			Disp,
			Released
		}

		private ViewCommonWindowMonitor[] _monitors;

		private ViewCommonWindowState _state;

		public ViewCommonWindowProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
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
					Object.Destroy(_monitors[i].gameObject);
				}
			}
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/ViewCommonWindow/ViewCommonWindowProcess");
			_monitors = new ViewCommonWindowMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<ViewCommonWindowMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<ViewCommonWindowMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].Initialize(i, active: true);
			}
			container.processManager.NotificationFadeIn();
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_state)
			{
			case ViewCommonWindowState.Wait:
				_state = ViewCommonWindowState.Disp;
				break;
			case ViewCommonWindowState.Disp:
			{
				if (_monitors[0].IsEnd() && _monitors[1].IsEnd())
				{
					_state = ViewCommonWindowState.Released;
					int monitorIndex = -1;
					if (GameManager.IsEventMode)
					{
						if (GameManager.IsCourseMode)
						{
							container.processManager.AddProcess(new FadeProcess(container, this, new CourseSelectProcess(container), monitorIndex), 50);
						}
						else if (GameManager.IsKaleidxScopeMode)
						{
							container.processManager.AddProcess(new FadeProcess(container, this, new KaleidxScopeProcess(container), monitorIndex), 50);
						}
						else
						{
							container.processManager.AddProcess(new FadeProcess(container, this, new MusicSelectProcess(container), monitorIndex), 50);
						}
					}
				}
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && _monitors[i]._isRequest)
					{
						container.processManager.EnqueueMessage(i, (WindowMessageID)_monitors[i]._MessageID, WindowPositionID.Middle);
						_monitors[i]._isRequest = false;
					}
				}
				for (int j = 0; j < _monitors.Length; j++)
				{
					_ = _monitors[j];
					_monitors[j].ViewUpdate();
				}
				break;
			}
			case ViewCommonWindowState.Released:
				break;
			}
		}

		protected override void UpdateInput(int monitorId)
		{
			if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
			{
				_monitors[monitorId].BackButtonAnim(InputManager.ButtonSetting.Button05);
			}
			else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
			{
				_monitors[monitorId].RightButtonAnim(InputManager.ButtonSetting.Button03);
			}
			else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
			{
				_monitors[monitorId].LeftButtonAnim(InputManager.ButtonSetting.Button06);
			}
		}

		public override void OnLateUpdate()
		{
		}
	}
}
