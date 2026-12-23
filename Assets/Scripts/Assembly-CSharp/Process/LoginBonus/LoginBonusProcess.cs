using DB;
using MAI2.Util;
using Manager;
using Monitor.LoginBonus;
using Process.CodeRead;
using UnityEngine;

namespace Process.LoginBonus
{
	public class LoginBonusProcess : ProcessBase
	{
		private enum LoginBonusState : byte
		{
			Wait,
			Disp,
			Released
		}

		private LoginBonusMonitor[] _monitors;

		private LoginBonusState _state;

		public bool[] _isMajorVersionUp = new bool[2];

		public LoginBonusProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public LoginBonusProcess(ProcessDataContainer dataContainer, params object[] args)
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
			GameObject prefs = Resources.Load<GameObject>("Process/LoginBonus/LoginBonusProcess");
			_monitors = new LoginBonusMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<LoginBonusMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<LoginBonusMonitor>()
			};
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			for (int i = 0; i < _monitors.Length; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData.IsEntry)
				{
					if (userData.IsGuest())
					{
						num2++;
					}
					switch (userData.UserType)
					{
					case UserData.UserIDType.New:
						num3++;
						break;
					}
					num++;
				}
			}
			for (int j = 0; j < _monitors.Length; j++)
			{
				_monitors[j]._isEntryNum = num;
			}
			for (int k = 0; k < _monitors.Length; k++)
			{
				_monitors[k].SetAssetManager(container.assetManager);
				_monitors[k]._isMajorVersionUp = _isMajorVersionUp[k];
				_monitors[k].Initialize(k, Singleton<UserDataManager>.Instance.GetUserData(k).IsEntry);
			}
			for (int l = 0; l < _monitors.Length; l++)
			{
				UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(l);
				if (userData2.IsEntry && userData2.IsGuest())
				{
					container.processManager.EnqueueMessage(l, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
				}
			}
			bool flag = false;
			for (int m = 0; m < _monitors.Length; m++)
			{
				if (_monitors[m]._isEntry && !_monitors[m]._isGuest && _monitors[m]._isEnableLoginBonus && !_monitors[m]._isSetCurrentCard && (!_monitors[m]._isLastOne || _monitors[m]._isExistGroup1 || _monitors[m]._isExistGroup2 || !_monitors[m]._isExistGroup3))
				{
					flag = true;
					break;
				}
			}
			bool flag2 = false;
			if (flag)
			{
				container.processManager.PrepareTimer(60, 0, isEntry: false, TimeUp);
				for (int n = 0; n < _monitors.Length; n++)
				{
					if (_monitors[n]._isEntry && !_monitors[n]._isGuest)
					{
						if (_monitors[n]._isEnableLoginBonus)
						{
							if (_monitors[n]._isSetCurrentCard)
							{
								container.processManager.SetVisibleTimer(n, isVisible: false);
								continue;
							}
							if (_monitors[n]._isLastOne && !_monitors[n]._isExistGroup1 && !_monitors[n]._isExistGroup2 && _monitors[n]._isExistGroup3)
							{
								container.processManager.SetVisibleTimer(n, isVisible: false);
								continue;
							}
							_monitors[n]._isEnableTimer = true;
							_monitors[n]._isTimerVisible = true;
							_monitors[n]._isBothDecideOK = false;
						}
						else if (flag2)
						{
							_monitors[n]._isEnableTimer = true;
							_monitors[n]._isTimerVisible = true;
							_monitors[n]._isBothDecideOK = true;
						}
						else
						{
							container.processManager.SetVisibleTimer(n, isVisible: false);
						}
					}
					else if (flag2)
					{
						_monitors[n]._isEnableTimer = true;
						_monitors[n]._isTimerVisible = true;
						_monitors[n]._isBothDecideOK = true;
					}
					else
					{
						container.processManager.SetVisibleTimer(n, isVisible: false);
					}
				}
			}
			if (!_monitors[0].IsEnd() || !_monitors[1].IsEnd())
			{
				container.processManager.NotificationFadeIn();
			}
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_state)
			{
			case LoginBonusState.Wait:
				_state = LoginBonusState.Disp;
				break;
			case LoginBonusState.Disp:
			{
				if (_monitors[0].IsEnd() && _monitors[1].IsEnd())
				{
					_state = LoginBonusState.Released;
					bool flag = false;
					for (int i = 0; i < _monitors.Length; i++)
					{
						if (!_monitors[i]._isSetCurrentCard)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						container.processManager.ClearTimeoutAction();
						container.processManager.IsTimeCounting(isTimeCount: false);
						container.processManager.SetVisibleTimers(isVisible: false);
					}
					ProcessBase processBase = null;
					processBase = (GameManager.IsKaleidxScopeMode ? new KaleidxScopeProcess(container) : (GameManager.IsGotoCodeRead ? new CodeReadProcess(container) : (GameManager.IsGotoPhotoShoot ? new PhotoShootProcess(container) : ((GameManager.IsCourseMode || GameManager.IsFreedomMode) ? ((ProcessBase)new GetPresentProcess(container, GetPresentProcess.GetPresentType.Music)) : ((ProcessBase)new RegionalSelectProcess(container))))));
					if (_monitors[0].IsEnd() && _monitors[1].IsEnd())
					{
						bool flag2 = false;
						for (int j = 0; j < _monitors.Length; j++)
						{
							if (_monitors[j]._isEnableLoginBonus)
							{
								flag2 = true;
								break;
							}
						}
						if (flag2)
						{
							container.processManager.AddProcess(new FadeProcess(container, this, processBase), 50);
							break;
						}
						container.processManager.AddProcess(processBase, 50);
						container.processManager.ReleaseProcess(this);
					}
					else
					{
						container.processManager.AddProcess(new FadeProcess(container, this, processBase), 50);
					}
					break;
				}
				for (int k = 0; k < _monitors.Length; k++)
				{
					if (_monitors[k].IsEnd() && !container.processManager.IsOpening(k, WindowPositionID.Middle))
					{
						UserData userData = Singleton<UserDataManager>.Instance.GetUserData(k);
						if (userData.IsEntry && !userData.IsGuest())
						{
							_monitors[k].SetLastBlur();
							container.processManager.EnqueueMessage(k, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
						}
					}
				}
				break;
			}
			}
			for (int l = 0; l < _monitors.Length; l++)
			{
				LoginBonusMonitor loginBonusMonitor = _monitors[l];
				if (loginBonusMonitor._isDispInfoWindow)
				{
					int num = 0;
					if (loginBonusMonitor._info_timer != 0)
					{
						loginBonusMonitor._info_timer--;
					}
					WindowMessageID messageId = WindowMessageID.LoginBonusFirst01;
					uint info_timer = 180u;
					uint info_timer2 = 420u;
					if (loginBonusMonitor._isDispInfoWindow)
					{
						if (loginBonusMonitor._info_count == 0)
						{
							messageId = WindowMessageID.LoginBonusFirst03;
						}
						info_timer = 120u;
						info_timer2 = 420u;
					}
					switch (loginBonusMonitor._info_state)
					{
					case LoginBonusMonitor.InfoWindowState.None:
					{
						GameObject blurObject2 = loginBonusMonitor.GetBlurObject();
						num = blurObject2.transform.GetSiblingIndex();
						blurObject2.transform.SetSiblingIndex(num - 1);
						loginBonusMonitor._isChangeSibling = true;
						loginBonusMonitor.SetBlur();
						loginBonusMonitor.ResetOKStart();
						if (!container.processManager.IsOpening(l, WindowPositionID.Middle))
						{
							container.processManager.EnqueueMessage(l, messageId, WindowPositionID.Middle);
							loginBonusMonitor._info_state = LoginBonusMonitor.InfoWindowState.Open;
						}
						break;
					}
					case LoginBonusMonitor.InfoWindowState.Judge:
						loginBonusMonitor.ResetOKStart();
						if (!container.processManager.IsOpening(l, WindowPositionID.Middle))
						{
							container.processManager.EnqueueMessage(l, messageId, WindowPositionID.Middle);
							loginBonusMonitor._info_state = LoginBonusMonitor.InfoWindowState.Open;
						}
						break;
					case LoginBonusMonitor.InfoWindowState.Open:
						loginBonusMonitor._info_state = LoginBonusMonitor.InfoWindowState.OpenWait;
						loginBonusMonitor._info_timer = info_timer;
						if (!loginBonusMonitor._isInfoWindowVoice)
						{
							loginBonusMonitor._isInfoWindowVoice = true;
						}
						break;
					case LoginBonusMonitor.InfoWindowState.OpenWait:
						if (loginBonusMonitor._info_timer == 0)
						{
							loginBonusMonitor.OKStart();
							loginBonusMonitor._info_state = LoginBonusMonitor.InfoWindowState.Wait;
							loginBonusMonitor._info_timer = info_timer2;
						}
						break;
					case LoginBonusMonitor.InfoWindowState.Wait:
						if (loginBonusMonitor._isOK)
						{
							loginBonusMonitor._info_timer = 0u;
						}
						if (loginBonusMonitor._info_timer == 0)
						{
							loginBonusMonitor.ResetOKStart();
							loginBonusMonitor._info_state = LoginBonusMonitor.InfoWindowState.Close;
						}
						break;
					case LoginBonusMonitor.InfoWindowState.Close:
						container.processManager.CloseWindow(l);
						if (loginBonusMonitor._info_count >= 0)
						{
							if (loginBonusMonitor._isEntry && !loginBonusMonitor._isGuest && loginBonusMonitor._isDispInfoWindow)
							{
								Singleton<UserDataManager>.Instance.GetUserData(loginBonusMonitor.MonitorIndex).Detail.ContentBit.SetFlag(ContentBitID.FirstLoginBonus, flag: true);
							}
							loginBonusMonitor._info_state = LoginBonusMonitor.InfoWindowState.CloseWait;
						}
						else
						{
							loginBonusMonitor._info_count++;
							loginBonusMonitor._info_state = LoginBonusMonitor.InfoWindowState.Judge;
						}
						break;
					case LoginBonusMonitor.InfoWindowState.CloseWait:
					{
						loginBonusMonitor._info_state = LoginBonusMonitor.InfoWindowState.End;
						if (loginBonusMonitor._isDispInfoWindow)
						{
							loginBonusMonitor._isDispInfoWindow = false;
						}
						loginBonusMonitor.ResetBlur();
						GameObject blurObject = loginBonusMonitor.GetBlurObject();
						num = blurObject.transform.GetSiblingIndex();
						blurObject.transform.SetSiblingIndex(num + 1);
						loginBonusMonitor._isChangeSibling = false;
						break;
					}
					}
				}
				int num2 = 0;
				switch (loginBonusMonitor._dialog_state)
				{
				case LoginBonusMonitor.InfoDialogState.Open:
				{
					GameObject dialogBlurObject2 = loginBonusMonitor.GetDialogBlurObject();
					num2 = dialogBlurObject2.transform.GetSiblingIndex();
					dialogBlurObject2.transform.SetSiblingIndex(num2 - 2);
					loginBonusMonitor._isChangeSibling = true;
					loginBonusMonitor.SetDialogBlur();
					loginBonusMonitor._dialog_state = LoginBonusMonitor.InfoDialogState.Wait;
					break;
				}
				case LoginBonusMonitor.InfoDialogState.Close:
				{
					loginBonusMonitor.ResetDialogBlur();
					GameObject dialogBlurObject = loginBonusMonitor.GetDialogBlurObject();
					num2 = dialogBlurObject.transform.GetSiblingIndex();
					dialogBlurObject.transform.SetSiblingIndex(num2 + 2);
					loginBonusMonitor._isChangeSibling = false;
					loginBonusMonitor._dialog_state = LoginBonusMonitor.InfoDialogState.None;
					break;
				}
				}
				_monitors[l].ViewUpdate();
				if (!_monitors[l]._isEnableTimer || !_monitors[l]._isDecidedOK || !_monitors[l]._isTimerVisible)
				{
					continue;
				}
				if (_monitors[l]._isStayTimer)
				{
					if (_monitors[l]._isCallRestartTimer)
					{
						container.processManager.SetTimerSecurity(60, 0, TimeUp);
						container.processManager.IsTimeCounting(l, isTimeCount: true);
						container.processManager.SetVisibleTimer(l, isVisible: true);
						_monitors[l]._isTimerVisible = true;
						_monitors[l]._isCallRestartTimer = false;
						_monitors[l]._isStayTimer = false;
						_monitors[l]._isDecidedOK = false;
					}
					else if (!_monitors[l]._isCallRestartTimer && _monitors[l]._isCallHideTimer)
					{
						container.processManager.IsTimeCounting(l, isTimeCount: false);
						container.processManager.SetVisibleTimer(l, isVisible: false);
						_monitors[l]._isTimerVisible = false;
						_monitors[l]._isCallHideTimer = false;
					}
				}
				else
				{
					container.processManager.IsTimeCounting(l, isTimeCount: false);
					container.processManager.SetVisibleTimer(l, isVisible: false);
					_monitors[l]._isTimerVisible = false;
				}
			}
			for (int m = 0; m < _monitors.Length; m++)
			{
				if (!_monitors[m]._isBothDecideOK || _monitors[m]._isDecidedOK)
				{
					continue;
				}
				for (int n = 0; n < _monitors.Length; n++)
				{
					if (m != n && !_monitors[n]._isBothDecideOK && _monitors[n]._isDecidedOK)
					{
						_monitors[m]._isDecidedOK = true;
						break;
					}
				}
			}
			for (int num3 = 0; num3 < _monitors.Length; num3++)
			{
				if (_monitors[num3]._isEnableTimer && _monitors[num3]._isDecidedOK && !_monitors[num3]._isTimeUp && !_monitors[num3]._isStayTimer)
				{
					container.processManager.ForceTimeUp(num3);
					_monitors[num3]._isTimeUp = true;
				}
			}
		}

		protected override void UpdateInput(int monitorId)
		{
			if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
			{
				_monitors[monitorId].CheckOKButton(InputManager.ButtonSetting.Button04);
			}
			else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button02) || InputManager.GetButtonLongPush(monitorId, InputManager.ButtonSetting.Button02, 500L))
			{
				if (!_monitors[monitorId]._isCategory && !_monitors[monitorId]._isLeft && !_monitors[monitorId]._isRight && !_monitors[monitorId]._isOneGroup)
				{
					_monitors[monitorId].CategoryButtonAnim(InputManager.ButtonSetting.Button02);
				}
			}
			else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
			{
				if (!_monitors[monitorId]._isCategory && !_monitors[monitorId]._isLeft && !_monitors[monitorId]._isRight)
				{
					_monitors[monitorId].RightButtonAnim(InputManager.ButtonSetting.Button03);
				}
			}
			else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
			{
				if (!_monitors[monitorId]._isCategory && !_monitors[monitorId]._isLeft && !_monitors[monitorId]._isRight)
				{
					_monitors[monitorId].LeftButtonAnim(InputManager.ButtonSetting.Button06);
				}
			}
			else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
			{
				_monitors[monitorId].BackButtonAnim(InputManager.ButtonSetting.Button05);
			}
		}

		public override void OnLateUpdate()
		{
		}

		private void TimeUp()
		{
			for (int i = 0; i < _monitors.Length; i++)
			{
				_ = _monitors[i];
				_monitors[i]._isTimeUp = true;
				_monitors[i]._isDecidedOK = true;
			}
		}
	}
}
