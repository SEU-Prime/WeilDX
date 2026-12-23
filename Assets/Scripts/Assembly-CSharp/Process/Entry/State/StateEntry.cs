using System.Collections.Generic;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Manager;
using Monitor.Common;
using Monitor.Entry;
using Monitor.Entry.Parts;
using Monitor.Entry.Util;
using UI;
using UnityEngine;

namespace Process.Entry.State
{
	public abstract class StateEntry : State
	{
		protected EntryProcess Process;

		protected List<EntryMonitor> Monitors;

		protected List<EntrySubProcess> SubProcesses;

		protected new ContextEntry Context;

		protected EntryMonitor[] _entryMonitor = new EntryMonitor[2];

		protected ButtonManager[] _buttonManager = new ButtonManager[2];

		protected EntryButton[] _buttonYes = new EntryButton[2];

		protected CommonButtonObject.LedColors[] _colorYes = new CommonButtonObject.LedColors[2]
		{
			CommonButtonObject.LedColors.Black,
			CommonButtonObject.LedColors.Black
		};

		protected EntryButton[] _buttonNo = new EntryButton[2];

		protected CommonButtonObject.LedColors[] _colorNo = new CommonButtonObject.LedColors[2]
		{
			CommonButtonObject.LedColors.Black,
			CommonButtonObject.LedColors.Black
		};

		protected EntryButton[] _buttonAccessCode = new EntryButton[2];

		protected CommonButtonObject.LedColors[] _colorAccessCode = new CommonButtonObject.LedColors[2]
		{
			CommonButtonObject.LedColors.Black,
			CommonButtonObject.LedColors.Black
		};

		protected bool[] _isDispPartnerWait = new bool[2];

		public void Setup(ContextEntry context, EntryProcess process, EntryMonitor monitor0, EntryMonitor monitor1)
		{
			Process = process;
			Monitors = new List<EntryMonitor> { monitor0, monitor1 };
			SubProcesses = new List<EntrySubProcess>();
			Context = context;
		}

		public override void Exec(float deltaTime)
		{
			SubProcesses.ForEach(delegate(EntrySubProcess p)
			{
				p.Execute();
			});
			SubProcesses.RemoveAll((EntrySubProcess p) => p.IsFinish);
		}

		public override void Term()
		{
		}

		protected void OpenMonitorScreens(ScreenType type, params object[] args)
		{
			foreach (EntryMonitor monitor in Monitors)
			{
				monitor.OpenScreen(type, args);
			}
		}

		protected EntryMonitor.Response InputResponse()
		{
			foreach (EntryMonitor monitor in Monitors)
			{
				if (monitor.InputResponse != 0)
				{
					return monitor.InputResponse;
				}
			}
			return EntryMonitor.Response.None;
		}

		protected void ResetResponse()
		{
			Monitors.ForEach(delegate(EntryMonitor m)
			{
				m.ResetResponse();
			});
		}

		protected EntryMonitor MainSatellite()
		{
			foreach (EntryMonitor monitor in Monitors)
			{
				if (monitor.InputResponse != 0)
				{
					return monitor;
				}
			}
			return null;
		}

		protected EntryMonitor SubSatellite()
		{
			EntryMonitor entryMonitor = MainSatellite();
			if (!(entryMonitor != null))
			{
				return null;
			}
			return PartnerSatellite(entryMonitor);
		}

		protected EntryMonitor PartnerSatellite(EntryMonitor monitor)
		{
			return Monitors[(monitor.MonitorIndex + 1) & 1];
		}

		public virtual int GetProcMode()
		{
			return -1;
		}

		protected void PlaySE(Mai2.Mai2Cue.Cue cue, bool force = false)
		{
			foreach (EntryMonitor monitor in Monitors)
			{
				if (force || !monitor.IsDecide)
				{
					Singleton<SeManager>.Instance.PlaySE(cue, monitor.MonitorIndex);
				}
			}
		}

		protected void PlayVoice(Mai2.Voice_000001.Cue cue, bool force = false)
		{
			foreach (EntryMonitor monitor in Monitors)
			{
				if (force || !monitor.IsDecide)
				{
					SoundManager.PlayVoice(cue, monitor.MonitorIndex);
				}
			}
		}

		protected EntryMonitor GetEntryMonitor(int id)
		{
			int num = id;
			if (id < 0)
			{
				num = 0;
			}
			if (Monitors != null && Monitors.Count > num)
			{
				return Monitors[num];
			}
			return null;
		}

		public void SetVisibleTimer(bool isVisible)
		{
			for (int i = 0; i < 2; i++)
			{
				_entryMonitor[i] = GetEntryMonitor(i);
				if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide)
				{
					Process.SetVisibleTimer(i, isVisible);
				}
			}
		}

		public void InitDispPartnerWait()
		{
			for (int i = 0; i < 2; i++)
			{
				_isDispPartnerWait[i] = false;
			}
		}

		public void SetDispPartnerWait(int id, bool wait)
		{
			_isDispPartnerWait[id] = false;
			_entryMonitor[id] = GetEntryMonitor(id);
			if (_entryMonitor[id] != null && !_entryMonitor[id].IsDecide)
			{
				_isDispPartnerWait[id] = wait;
			}
		}

		public void LinkConfirmEntryButton(bool isInitColor = false)
		{
			for (int i = 0; i < 2; i++)
			{
				_entryMonitor[i] = GetEntryMonitor(i);
				if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide)
				{
					_buttonManager[i] = _entryMonitor[i].GetButtonManager();
					SetConfirmEntryButton(i);
					if (isInitColor)
					{
						if (_buttonYes[i] != null)
						{
							_colorYes[i] = _buttonYes[i].LedColor;
						}
						if (_buttonAccessCode[i] != null)
						{
							_colorAccessCode[i] = _buttonAccessCode[i].LedColor;
						}
					}
				}
				else
				{
					_buttonManager[i] = null;
					_buttonYes[i] = null;
					_buttonAccessCode[i] = null;
				}
			}
		}

		public void UnlinkConfirmEntryButton(bool isUnlinkManager = true)
		{
			for (int i = 0; i < 2; i++)
			{
				if (_entryMonitor[i] != null)
				{
					if (isUnlinkManager)
					{
						_buttonManager[i] = null;
					}
					_buttonYes[i] = null;
					_buttonAccessCode[i] = null;
				}
			}
		}

		public void SetConfirmEntryButton(int id)
		{
			int num = id;
			if (num < 0)
			{
				num = 0;
			}
			else if (num > 1)
			{
				num = 1;
			}
			if (!(_buttonManager[num] != null))
			{
				return;
			}
			switch (_buttonManager[num].GetEntryButtonCount())
			{
			case 1:
				_buttonYes[num] = _buttonManager[num].GetEntryButton(0);
				return;
			case 2:
				_buttonYes[num] = _buttonManager[num].GetEntryButton(1);
				return;
			}
			int num2 = _buttonManager[num].GetEntryButtonCount() / 2;
			num2--;
			if (num2 >= 0)
			{
				_buttonYes[num] = _buttonManager[num].GetEntryButton(2 * num2);
			}
		}

		public void SetActiveConfirmEntryButton(bool isActive = true)
		{
			if (isActive)
			{
				for (int i = 0; i < 2; i++)
				{
					if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide)
					{
						SetConfirmEntryButton(i);
						if (_buttonYes[i] != null)
						{
							_buttonYes[i].Activate();
							_buttonYes[i].ChangeButtonColor(_colorYes[i]);
						}
						if (_buttonAccessCode[i] != null)
						{
							_buttonAccessCode[i].Activate();
							_buttonAccessCode[i].ChangeButtonColor(_colorAccessCode[i]);
						}
					}
				}
				return;
			}
			for (int j = 0; j < 2; j++)
			{
				if (_entryMonitor[j] != null && !_entryMonitor[j].IsDecide)
				{
					if (_buttonYes[j] != null)
					{
						_buttonYes[j].Deactivate(isDestroy: false);
					}
					if (_buttonAccessCode[j] != null)
					{
						_buttonAccessCode[j].Deactivate(isDestroy: false);
					}
				}
			}
		}

		public void StartConfirmEntryResponse()
		{
			for (int i = 0; i < 2; i++)
			{
				if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide)
				{
					if (_buttonYes[i] != null)
					{
						_buttonYes[i].IsLock = false;
					}
					if (_buttonAccessCode[i] != null)
					{
						_buttonAccessCode[i].IsLock = false;
					}
				}
			}
		}

		public void LinkYesNoButton(bool isInitColor = false, bool isNewAime = false)
		{
			for (int i = 0; i < 2; i++)
			{
				_entryMonitor[i] = GetEntryMonitor(i);
				if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide)
				{
					_buttonManager[i] = _entryMonitor[i].GetButtonManager();
					SetYesNoButton(i, isNewAime);
					if (isInitColor)
					{
						if (_buttonYes[i] != null)
						{
							_colorYes[i] = _buttonYes[i].LedColor;
						}
						if (_buttonNo[i] != null)
						{
							_colorNo[i] = _buttonNo[i].LedColor;
						}
					}
				}
				else
				{
					_buttonManager[i] = null;
					_buttonYes[i] = null;
					_buttonNo[i] = null;
				}
			}
		}

		public void UnlinkYesNoButton(bool isUnlinkManager = true)
		{
			for (int i = 0; i < 2; i++)
			{
				if (_entryMonitor[i] != null)
				{
					if (isUnlinkManager)
					{
						_buttonManager[i] = null;
					}
					_buttonYes[i] = null;
					_buttonNo[i] = null;
				}
			}
		}

		public void SetYesNoButton(int id, bool isNewAime = false)
		{
			int num = id;
			if (num < 0)
			{
				num = 0;
			}
			else if (num > 1)
			{
				num = 1;
			}
			if (!(_buttonManager[num] != null))
			{
				return;
			}
			if (isNewAime)
			{
				switch (_buttonManager[num].GetEntryButtonCount())
				{
				case 2:
					_buttonYes[num] = _buttonManager[num].GetEntryButton(0);
					_buttonNo[num] = _buttonManager[num].GetEntryButton(1);
					return;
				case 3:
					_buttonYes[num] = _buttonManager[num].GetEntryButton(1);
					_buttonNo[num] = _buttonManager[num].GetEntryButton(2);
					return;
				}
				int entryButtonCount = _buttonManager[num].GetEntryButtonCount();
				if (entryButtonCount >= 2)
				{
					_buttonYes[num] = _buttonManager[num].GetEntryButton(entryButtonCount - 2);
					_buttonNo[num] = _buttonManager[num].GetEntryButton(entryButtonCount - 1);
				}
				return;
			}
			switch (_buttonManager[num].GetEntryButtonCount())
			{
			case 2:
				_buttonYes[num] = _buttonManager[num].GetEntryButton(0);
				_buttonNo[num] = _buttonManager[num].GetEntryButton(1);
				return;
			case 3:
				_buttonYes[num] = _buttonManager[num].GetEntryButton(1);
				_buttonNo[num] = _buttonManager[num].GetEntryButton(2);
				return;
			}
			int entryButtonCount2 = _buttonManager[num].GetEntryButtonCount();
			if (entryButtonCount2 >= 3)
			{
				_buttonYes[num] = _buttonManager[num].GetEntryButton(entryButtonCount2 - 3);
				_buttonNo[num] = _buttonManager[num].GetEntryButton(entryButtonCount2 - 2);
			}
		}

		public void SetActiveYesNoButton(bool isActive = true, bool isNewAime = false)
		{
			if (isActive)
			{
				for (int i = 0; i < 2; i++)
				{
					if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide)
					{
						SetYesNoButton(i, isNewAime);
						if (_buttonYes[i] != null)
						{
							_buttonYes[i].Activate();
							_buttonYes[i].ChangeButtonColor(_colorYes[i]);
						}
						if (_buttonNo[i] != null)
						{
							_buttonNo[i].Activate();
							_buttonNo[i].ChangeButtonColor(_colorNo[i]);
						}
					}
				}
				return;
			}
			for (int j = 0; j < 2; j++)
			{
				if (_buttonYes[j] != null)
				{
					_buttonYes[j].Deactivate(isDestroy: false);
				}
				if (_buttonNo[j] != null)
				{
					_buttonNo[j].Deactivate(isDestroy: false);
				}
			}
		}

		public void LockYesNoButton(bool isLock = true)
		{
			for (int i = 0; i < 2; i++)
			{
				if (!(_entryMonitor[i] != null) || _entryMonitor[i].IsDecide)
				{
					continue;
				}
				if (isLock)
				{
					if (_buttonYes[i] != null)
					{
						_buttonYes[i].IsLock = true;
					}
					if (_buttonNo[i] != null)
					{
						_buttonNo[i].IsLock = true;
					}
				}
				else
				{
					if (_buttonYes[i] != null)
					{
						_buttonYes[i].IsLock = false;
					}
					if (_buttonNo[i] != null)
					{
						_buttonNo[i].IsLock = false;
					}
				}
			}
		}

		public void StartYesNoResponse()
		{
			LockYesNoButton(isLock: false);
		}

		public void ChangeYesButtonSprite(Sprite sprite)
		{
			for (int i = 0; i < 2; i++)
			{
				if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide && _buttonYes[i] != null)
				{
					_buttonYes[i].ChangeButtonSprite(sprite);
				}
			}
		}

		public void ChangeNoButtonSprite(Sprite sprite)
		{
			for (int i = 0; i < 2; i++)
			{
				if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide && _buttonNo[i] != null)
				{
					_buttonNo[i].ChangeButtonSprite(sprite);
				}
			}
		}

		public bool IsLinkConfirmPlayButton(bool isActive = true, bool isNewAime = false)
		{
			int id = 2;
			int id2 = 3;
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				_entryMonitor[i] = GetEntryMonitor(i);
				if (!(_entryMonitor[i] != null) || _entryMonitor[i].IsDecide)
				{
					continue;
				}
				_buttonManager[i] = _entryMonitor[i].GetButtonManager();
				if (!(_buttonManager[i] != null))
				{
					continue;
				}
				if (isNewAime)
				{
					switch (_buttonManager[i].GetEntryButtonCount())
					{
					case 2:
						id = 0;
						id2 = 1;
						break;
					case 3:
						id = 1;
						id2 = 2;
						break;
					default:
					{
						int entryButtonCount = _buttonManager[i].GetEntryButtonCount();
						if (entryButtonCount >= 2)
						{
							id = entryButtonCount - 2;
							id2 = entryButtonCount - 1;
						}
						break;
					}
					}
				}
				else
				{
					switch (_buttonManager[i].GetEntryButtonCount())
					{
					case 2:
						id = 0;
						id2 = 1;
						break;
					case 3:
						id = 1;
						id2 = 2;
						break;
					default:
					{
						int entryButtonCount2 = _buttonManager[i].GetEntryButtonCount();
						if (entryButtonCount2 >= 3)
						{
							id = entryButtonCount2 - 3;
							id2 = entryButtonCount2 - 2;
						}
						break;
					}
					}
				}
				if (!(_buttonManager[i].GetEntryButton(id) != null) || !(_buttonManager[i].GetEntryButton(id2) != null))
				{
					continue;
				}
				if (isActive)
				{
					if (_buttonManager[i].GetEntryButton(id).IsCallActivate && _buttonManager[i].GetEntryButton(id).IsFinishedActivate && _buttonManager[i].GetEntryButton(id2).IsCallActivate && _buttonManager[i].GetEntryButton(id2).IsFinishedActivate)
					{
						num++;
					}
				}
				else if (!_buttonManager[i].GetEntryButton(id).IsCallActivate && !_buttonManager[i].GetEntryButton(id).IsFinishedActivate && _buttonManager[i].GetEntryButton(id).IsFinishedDeactivate && !_buttonManager[i].GetEntryButton(id2).IsCallActivate && !_buttonManager[i].GetEntryButton(id2).IsFinishedActivate && _buttonManager[i].GetEntryButton(id2).IsFinishedDeactivate)
				{
					num++;
				}
				else if (!_buttonManager[i].GetEntryButton(id).IsCallActivate && !_buttonManager[i].GetEntryButton(id).IsFinishedActivate && !_buttonManager[i].GetEntryButton(id).IsFinishedDeactivate && !_buttonManager[i].GetEntryButton(id2).IsCallActivate && !_buttonManager[i].GetEntryButton(id2).IsFinishedActivate && !_buttonManager[i].GetEntryButton(id2).IsFinishedDeactivate)
				{
					num++;
				}
			}
			if (num > 0)
			{
				return true;
			}
			return false;
		}

		public void LinkConfirmPlayButton(bool isInitColor = false, bool isNewAime = false)
		{
			LinkYesNoButton(isInitColor, isNewAime);
			LinkAccessCodeButton(isInitColor, isNewAime);
		}

		public void LinkAccessCodeButton(bool isInitColor = false, bool isNewAime = false)
		{
			for (int i = 0; i < 2; i++)
			{
				_entryMonitor[i] = GetEntryMonitor(i);
				if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide)
				{
					_buttonManager[i] = _entryMonitor[i].GetButtonManager();
					if (isInitColor && _buttonAccessCode[i] != null)
					{
						_colorAccessCode[i] = _buttonAccessCode[i].LedColor;
					}
				}
				else
				{
					_buttonManager[i] = null;
					_buttonAccessCode[i] = null;
				}
			}
		}

		public void UnlinkAccessCodeButton(bool isUnlinkManager = true)
		{
			for (int i = 0; i < 2; i++)
			{
				if (_entryMonitor[i] != null)
				{
					if (isUnlinkManager)
					{
						_buttonManager[i] = null;
					}
					_buttonAccessCode[i] = null;
				}
			}
		}

		public void SetAccessCodeButton(int id, bool isNewAime = false)
		{
			int num = id;
			if (num < 0)
			{
				num = 0;
			}
			else if (num > 1)
			{
				num = 1;
			}
			if (!(_buttonManager[num] != null))
			{
				return;
			}
			if (isNewAime)
			{
				switch (_buttonManager[num].GetEntryButtonCount())
				{
				case 4:
					_buttonAccessCode[num] = _buttonManager[num].GetEntryButton(1);
					return;
				case 2:
					return;
				}
				int entryButtonCount = _buttonManager[num].GetEntryButtonCount();
				if (entryButtonCount >= 3)
				{
					_buttonAccessCode[num] = _buttonManager[num].GetEntryButton(entryButtonCount - 3);
				}
				return;
			}
			switch (_buttonManager[num].GetEntryButtonCount())
			{
			case 3:
				_buttonAccessCode[num] = _buttonManager[num].GetEntryButton(2);
				return;
			case 5:
				_buttonAccessCode[num] = _buttonManager[num].GetEntryButton(4);
				return;
			}
			int entryButtonCount2 = _buttonManager[num].GetEntryButtonCount();
			if (entryButtonCount2 >= 3)
			{
				_buttonAccessCode[num] = _buttonManager[num].GetEntryButton(entryButtonCount2 - 1);
			}
		}

		public void SetActiveAccessCodeButton(bool isActive = true, bool isNewAime = false)
		{
			if (isActive)
			{
				for (int i = 0; i < 2; i++)
				{
					if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide && _buttonAccessCode[i] != null)
					{
						_buttonAccessCode[i].Activate();
						_buttonAccessCode[i].ChangeButtonColor(_colorAccessCode[i]);
					}
				}
				return;
			}
			for (int j = 0; j < 2; j++)
			{
				if (_entryMonitor[j] != null && !_entryMonitor[j].IsDecide && _buttonAccessCode[j] != null)
				{
					_buttonAccessCode[j].Deactivate(isDestroy: false);
				}
			}
		}

		public void LockAccessCodeButton(bool isLock = true)
		{
			for (int i = 0; i < 2; i++)
			{
				if (!(_entryMonitor[i] != null) || _entryMonitor[i].IsDecide)
				{
					continue;
				}
				if (isLock)
				{
					if (_buttonAccessCode[i] != null)
					{
						_buttonAccessCode[i].IsLock = true;
						_buttonAccessCode[i].ChangeButtonColor(CommonButtonObject.LedColors.Black);
					}
				}
				else if (_buttonAccessCode[i] != null)
				{
					_buttonAccessCode[i].IsLock = false;
					_buttonAccessCode[i].ChangeButtonColor(_colorAccessCode[i]);
				}
			}
		}

		public void CloseWindow()
		{
			for (int i = 0; i < 2; i++)
			{
				if (_entryMonitor[i] != null && !_isDispPartnerWait[i])
				{
					_entryMonitor[i].GetScreenManager().CloseWindow();
				}
			}
		}

		public void OpenWindow(WindowMessageID windowMessageID, WindowParam param = null)
		{
			for (int i = 0; i < 2; i++)
			{
				if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide && !_isDispPartnerWait[i])
				{
					_entryMonitor[i].GetScreenManager().OpenWindow(windowMessageID, param);
				}
			}
		}

		public void SetActiveInfoWindow(bool isActive)
		{
			float num = 1f;
			num = ((!isActive) ? 0f : 1f);
			for (int i = 0; i < 2; i++)
			{
				if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide && !_isDispPartnerWait[i])
				{
					_entryMonitor[i]._infoWindow.SetInfoWindowAlpha(num);
				}
			}
		}

		public void SetActiveScreen(bool isActive)
		{
			for (int i = 0; i < 2; i++)
			{
				if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide && !_isDispPartnerWait[i])
				{
					_entryMonitor[i].GetScreenManager().gameObject.SetActive(isActive);
				}
			}
		}

		public void HideOperationInfo()
		{
			for (int i = 0; i < 2; i++)
			{
				if (_entryMonitor[i] != null && !_entryMonitor[i].IsDecide && !_isDispPartnerWait[i])
				{
					Process.Container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 40000, i, OperationInformationController.InformationType.Hide));
				}
			}
		}

		public void OpenWindowWarningAimeState01()
		{
			OpenWindow(WindowMessageID.BanWarning);
		}

		public void OpenWindowWarningAimeState02()
		{
			OpenWindow(WindowMessageID.BanExecution);
		}

		public void OpenWindowAgreePlayRules()
		{
			OpenWindow(WindowMessageID.PlayRulesMessage);
		}
	}
}
