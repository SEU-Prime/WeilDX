using MAI2.Util;
using Manager;
using Monitor.Entry;
using Monitor.Entry.Parts;

namespace Process.Entry.State
{
	public class ConfirmGuest : StateEntry
	{
		private enum ProcMode
		{
			Confirm,
			Suspend
		}

		private readonly ProcEnum<ProcMode> _mode;

		public ConfirmGuest()
		{
			_mode = new ProcEnum<ProcMode>(base.ResetResponse);
		}

		public override void Init(params object[] args)
		{
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.AimeReader.EnableRead(flag: false);
			EntryMonitor entryMonitor = (EntryMonitor)args[0];
			entryMonitor.OpenScreen(ScreenType.ConfirmGuest);
			PartnerSatellite(entryMonitor).OpenScreen(ScreenType.DisplayPleaseWait);
			_mode.Mode = ProcMode.Confirm;
		}

		public override void Exec(float deltaTime)
		{
			if (_mode.Mode == ProcMode.Confirm)
			{
				if (Singleton<MAI2System.SystemConfig>.Instance.config.IsAutoPlay && Monitors.Count > 0)
				{
					UnityEngine.Debug.Log("[SDGBDEBUG] AutoPlay ConfirmGuest yes");
					Monitors[0].ResponseYes();
				}
				#if UNITY_EDITOR
                if (UnityEditor.SessionState.GetBool("SDGB.TempGuest", false) && Monitors.Count > 0 &&
                    (UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.Return) || UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.KeypadEnter)))
                    Monitors[0].ResponseYes();
#endif
                switch (InputResponse())
				{
				case EntryMonitor.Response.Yes:
					SubProcesses.Add(new TryEntry(MainSatellite(), null, isFreedom: false, UserData.UserIDType.Guest, isContinue: false, GameManager.IsEventMode ? 1 : 0, delegate(EntryMonitor m)
					{
						m.DecideEntry();
						m.OpenScreen(ScreenType.WaitPartner);
#if UNITY_EDITOR
                        if (UnityEditor.SessionState.GetBool("SDGB.TempGuest", false))
                        {
                            UnityEngine.Debug.Log("[LOCAL] Guest registered; manual flow");
                            Context.SetState(StateType.DoneEntry);
                            return;
                        }
#endif
						if (Singleton<MAI2System.SystemConfig>.Instance.config.IsAutoPlay) { UnityEngine.Debug.Log("[SDGBDEBUG] AutoPlay DoneEntry"); Context.SetState(StateType.DoneEntry); }
						else Context.SetState(StateType.ConfirmEntry, true);
					}, delegate
					{
						Context.SetState(StateType.ConfirmEntry, true);
					}, delegate(EntryMonitor _, bool f)
					{
						Process.IsTimeCounting(!f);
					}));
					_mode.Mode = ProcMode.Suspend;
					break;
				case EntryMonitor.Response.No:
					Context.SetState(StateType.ConfirmEntry, true);
					break;
				}
			}
			base.Exec(deltaTime);
		}

		public override string ToString()
		{
			return base.ToString() + $" {_mode.Mode}";
		}

		public override int GetProcMode()
		{
			return (int)_mode.Mode;
		}
	}
}
