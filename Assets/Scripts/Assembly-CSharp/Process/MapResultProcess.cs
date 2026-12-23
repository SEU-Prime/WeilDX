using DB;
using MAI2.Util;
using Manager;
using Monitor;
using UnityEngine;

namespace Process
{
	public class MapResultProcess : ProcessBase
	{
		private enum ProcessState : byte
		{
			Wait,
			Disp,
			Released
		}

		private MapResultMonitor[] _monitors;

		private ProcessState _state;

		private bool _isExistReleaseMap;

		private bool _isExistNewCharacter;

		public MapResultProcess(ProcessDataContainer dataContainer)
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
			if (GameManager.IsFreedomMode)
			{
				GameManager.PauseFreedomModeTimer(isPause: true);
			}
			GameObject prefs = Resources.Load<GameObject>("Process/MapResult/MapResultProcess");
			_monitors = new MapResultMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<MapResultMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<MapResultMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				bool flag = false;
				flag = Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry;
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsTrial())
				{
					flag = false;
				}
				_monitors[i].SetAssetManager(container.assetManager);
				_monitors[i].Initialize(i, flag);
				if (_monitors[i].IsSpecialMap)
				{
					SoundManager.StopBGM(i);
				}
			}
			bool flag2 = false;
			for (int j = 0; j < _monitors.Length; j++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(j);
				if (userData.IsEntry && !userData.IsGuest() && !userData.IsTrial())
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				for (int k = 0; k < _monitors.Length; k++)
				{
					UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(k);
					if (userData2.IsEntry && userData2.IsGuest())
					{
						container.processManager.EnqueueMessage(k, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
					}
				}
			}
			container.processManager.NotificationFadeIn();
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_state)
			{
			case ProcessState.Wait:
				_state = ProcessState.Disp;
				if (GameManager.IsFreedomMode)
				{
					container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20003, true));
					if (!GameManager.IsFreedomTimeUp)
					{
						container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20002, true));
					}
				}
				break;
			case ProcessState.Disp:
			{
				if (_monitors[0].IsEnd() && _monitors[1].IsEnd())
				{
					_state = ProcessState.Released;
					for (int i = 0; i < _monitors.Length; i++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
						{
							Singleton<UserDataManager>.Instance.GetUserData(i).UpdateTotalAwake();
						}
					}
					for (int j = 0; j < _monitors.Length; j++)
					{
						SoundManager.StopLoopSe(j);
						if (Singleton<UserDataManager>.Instance.GetUserData(j).IsEntry && !Singleton<UserDataManager>.Instance.GetUserData(j).IsGuest() && !Singleton<UserDataManager>.Instance.GetUserData(j).IsTrial())
						{
							if (_monitors[j].IsReleaseNewMap())
							{
								_isExistReleaseMap = true;
								break;
							}
							if (_monitors[j].IsGetNewCharacter())
							{
								_isExistNewCharacter = true;
							}
						}
					}
					for (int k = 0; k < _monitors.Length; k++)
					{
						UserData userData = Singleton<UserDataManager>.Instance.GetUserData(k);
						if (userData.IsEntry && userData.IsGuest())
						{
							container.processManager.CloseWindow(k);
						}
						else if (container.processManager.IsOpening(k, WindowPositionID.Middle))
						{
							container.processManager.CloseWindow(k);
						}
					}
					if (_isExistReleaseMap || _isExistNewCharacter)
					{
						if (_isExistReleaseMap)
						{
							GameManager.NextMapSelect = true;
						}
						else if (_isExistNewCharacter)
						{
							GameManager.NextCharaSelect = true;
						}
						container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
					}
					else
					{
						container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
					}
					break;
				}
				for (int l = 0; l < _monitors.Length; l++)
				{
					if (_monitors[l].IsEnd() && !container.processManager.IsOpening(l, WindowPositionID.Middle))
					{
						UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(l);
						if (userData2.IsEntry && !userData2.IsGuest() && !userData2.IsTrial())
						{
							_monitors[l].SetLastBlur();
							container.processManager.EnqueueMessage(l, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
						}
						else if (userData2.IsEntry && !userData2.IsGuest() && userData2.IsTrial())
						{
							container.processManager.EnqueueMessage(l, WindowMessageID.AimeUseNotice, WindowPositionID.Middle);
						}
					}
				}
				break;
			}
			}
			for (int m = 0; m < _monitors.Length; m++)
			{
				MapResultMonitor mapResultMonitor = _monitors[m];
				if (mapResultMonitor._isDispInfoWindow1 || mapResultMonitor._isDispInfoWindow2)
				{
					if (mapResultMonitor._info_timer != 0)
					{
						mapResultMonitor._info_timer--;
					}
					WindowMessageID messageId = WindowMessageID.CharaAwakeFirst;
					uint info_timer = 180u;
					uint info_timer2 = 420u;
					if (mapResultMonitor._isDispInfoWindow1)
					{
						messageId = WindowMessageID.MapCounterStop;
						info_timer = 120u;
						info_timer2 = 420u;
					}
					if (mapResultMonitor._isDispInfoWindow2)
					{
						messageId = WindowMessageID.CharaAwakeFirst;
						info_timer = 180u;
						info_timer2 = 420u;
					}
					switch (mapResultMonitor._info_state)
					{
					case MapResultMonitor.InfoWindowState.None:
						mapResultMonitor.SetBlur();
						mapResultMonitor.ResetSkipStart();
						if (!container.processManager.IsOpening(m, WindowPositionID.Middle))
						{
							container.processManager.EnqueueMessage(m, messageId, WindowPositionID.Middle);
							mapResultMonitor._info_state = MapResultMonitor.InfoWindowState.Open;
						}
						break;
					case MapResultMonitor.InfoWindowState.Open:
						mapResultMonitor._info_state = MapResultMonitor.InfoWindowState.OpenWait;
						mapResultMonitor._info_timer = info_timer;
						if (!mapResultMonitor._isInfoWindowVoice)
						{
							mapResultMonitor._isInfoWindowVoice = true;
						}
						break;
					case MapResultMonitor.InfoWindowState.OpenWait:
						if (mapResultMonitor._info_timer == 0)
						{
							mapResultMonitor.SkipStart();
							mapResultMonitor._info_state = MapResultMonitor.InfoWindowState.Wait;
							mapResultMonitor._info_timer = info_timer2;
						}
						break;
					case MapResultMonitor.InfoWindowState.Wait:
						if (mapResultMonitor._isSkip)
						{
							mapResultMonitor.ResetSkipStart();
							mapResultMonitor._info_timer = 0u;
						}
						if (mapResultMonitor._info_timer == 0)
						{
							mapResultMonitor._info_state = MapResultMonitor.InfoWindowState.Close;
						}
						break;
					case MapResultMonitor.InfoWindowState.Close:
						container.processManager.CloseWindow(m);
						if (mapResultMonitor._isEntry && !mapResultMonitor._isGuest && mapResultMonitor._isDispInfoWindow2)
						{
							Singleton<UserDataManager>.Instance.GetUserData(mapResultMonitor.MonitorIndex).Detail.ContentBit.SetFlag(ContentBitID.FirstCharaAwake, flag: true);
						}
						mapResultMonitor._info_state = MapResultMonitor.InfoWindowState.CloseWait;
						break;
					case MapResultMonitor.InfoWindowState.CloseWait:
						mapResultMonitor._info_state = MapResultMonitor.InfoWindowState.End;
						if (mapResultMonitor._isDispInfoWindow1)
						{
							mapResultMonitor._isDispInfoWindow1 = false;
						}
						if (mapResultMonitor._isDispInfoWindow2)
						{
							mapResultMonitor._isDispInfoWindow2 = false;
						}
						mapResultMonitor.ResetBlur();
						break;
					}
				}
				_monitors[m].ViewUpdate();
			}
		}

		protected override void UpdateInput(int monitorId)
		{
			if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
			{
				_monitors[monitorId].SkipAnim(InputManager.ButtonSetting.Button04);
			}
		}

		public override void OnLateUpdate()
		{
		}
	}
}
