using MAI2.Util;
using Manager;
using Monitor.Entry;
using Monitor.Entry.Parts;

namespace Process.Entry.State
{
	public class ConfirmNewUser : StateEntry
	{
		private enum ProcMode
		{
			Confirm,
			ConfirmClose,
			ConfirmCloseWait,
			Agree01Open,
			Agree01OpenWait,
			Agree01,
			Entry,
			Suspend
		}

		private readonly ProcEnum<ProcMode> _mode;

		private ulong _userId;

		private string _accessCode;

		private string _offlineId;

		private EntryMonitor _monitor;

		private int _buttonAnimWait = 10;

		private int _agreeStartWait = 60;

		private int _timer;

		private bool _isConfirmNewUser;

		private EntryMonitor _responseMonitor;

		public ConfirmNewUser()
		{
			_mode = new ProcEnum<ProcMode>(base.ResetResponse);
		}

		public override void Init(params object[] args)
		{
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.AimeReader.EnableRead(flag: false);
			_userId = (ulong)args[0];
			_accessCode = (string)args[1];
			_offlineId = (string)args[2];
			_monitor = (EntryMonitor)args[3];
			InitDispPartnerWait();
			if (_monitor == null)
			{
				OpenMonitorScreens(ScreenType.ConfirmNewUser);
			}
			else
			{
				_monitor.OpenScreen(ScreenType.ConfirmNewUser);
				PartnerSatellite(_monitor).OpenScreen(ScreenType.DisplayPleaseWait);
				SetDispPartnerWait(PartnerSatellite(_monitor).MonitorIndex, wait: true);
			}
			_buttonAnimWait = 10;
			_timer = 0;
			_isConfirmNewUser = true;
			_responseMonitor = null;
			_mode.Mode = ProcMode.Confirm;
		}

		public override void Exec(float deltaTime)
		{
			if (_timer > 0)
			{
				_timer--;
			}
			switch (_mode.Mode)
			{
			case ProcMode.Confirm:
				switch (InputResponse())
				{
				case EntryMonitor.Response.Yes:
					if (_monitor == null && _responseMonitor == null)
					{
						_responseMonitor = MainSatellite();
					}
					LinkYesNoButton(isInitColor: true, _isConfirmNewUser);
					CloseWindow();
					_mode.Mode = ProcMode.ConfirmClose;
					if (_responseMonitor != null)
					{
						PartnerSatellite(_responseMonitor).OpenScreen(ScreenType.DisplayPleaseWait);
						SetDispPartnerWait(PartnerSatellite(_responseMonitor).MonitorIndex, wait: true);
					}
					break;
				case EntryMonitor.Response.No:
					Context.SetState(StateType.ConfirmEntry, true);
					break;
				}
				break;
			case ProcMode.ConfirmClose:
				SetActiveYesNoButton(isActive: false, _isConfirmNewUser);
				_timer = _buttonAnimWait;
				_mode.Mode = ProcMode.ConfirmCloseWait;
				break;
			case ProcMode.ConfirmCloseWait:
				HideOperationInfo();
				if (_timer == 0 && IsLinkConfirmPlayButton(isActive: false, _isConfirmNewUser))
				{
					SetActiveInfoWindow(isActive: false);
					UnlinkAccessCodeButton(isUnlinkManager: false);
					OpenWindowAgreePlayRules();
					_timer = _agreeStartWait;
					_mode.Mode = ProcMode.Agree01Open;
				}
				break;
			case ProcMode.Agree01Open:
				HideOperationInfo();
				if (_timer == 0)
				{
					LockYesNoButton();
					SetActiveYesNoButton(isActive: true, _isConfirmNewUser);
					ChangeYesButtonSprite(ButtonControllerBase.GetFlatButtonParam(ButtonControllerBase.FlatButtonType.Agree).Image);
					ChangeNoButtonSprite(ButtonControllerBase.GetFlatButtonParam(ButtonControllerBase.FlatButtonType.Disagree).Image);
					_timer = _buttonAnimWait;
					_mode.Mode = ProcMode.Agree01OpenWait;
				}
				break;
			case ProcMode.Agree01OpenWait:
				HideOperationInfo();
				if (_timer == 0 && IsLinkConfirmPlayButton(isActive: true, _isConfirmNewUser))
				{
					StartYesNoResponse();
					_mode.Mode = ProcMode.Agree01;
				}
				break;
			case ProcMode.Agree01:
				HideOperationInfo();
				switch (InputResponse())
				{
				case EntryMonitor.Response.Yes:
					UnlinkYesNoButton();
					_monitor = MainSatellite();
					_mode.Mode = ProcMode.Entry;
					break;
				case EntryMonitor.Response.No:
					UnlinkYesNoButton();
					Context.SetState(StateType.ConfirmEntry, true);
					break;
				}
				break;
			case ProcMode.Entry:
				_monitor.SetNewUserData(_userId, _accessCode, _offlineId);
				SubProcesses.Add(new TryEntry(_monitor, null, isFreedom: false, UserData.UserIDType.New, isContinue: false, GameManager.IsEventMode ? 1 : 0, delegate(EntryMonitor m)
				{
					m.DecideEntry();
					m.OpenScreen(ScreenType.WaitPartner);
					Context.SetState(StateType.ConfirmEntry, true);
				}, delegate
				{
					Context.SetState(StateType.ConfirmEntry, true);
				}, delegate(EntryMonitor _, bool f)
				{
					Process.IsTimeCounting(!f);
				}));
				_mode.Mode = ProcMode.Suspend;
				break;
			}
			base.Exec(deltaTime);
		}

		public override string ToString()
		{
			return base.ToString() + $" {_mode.Mode}";
		}
	}
}
