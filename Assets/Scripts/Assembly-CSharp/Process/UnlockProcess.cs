using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Monitor;
using UnityEngine;

namespace Process
{
	public class UnlockProcess : ProcessBase
	{
		public enum UnlockSequence
		{
			Init,
			GotoEnd,
			Wait,
			Disp,
			DispEnd,
			Release
		}

		private UnlockSequence _state = UnlockSequence.Wait;

		private UnlockMonitor[] _monitors;

		private int _timer;

		public UnlockProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/Unlock/UnlockProcess");
			_monitors = new UnlockMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<UnlockMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<UnlockMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].SetAssetManager(container.assetManager);
				_monitors[i].Initialize(i, Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry);
			}
			bool flag = false;
			for (int j = 0; j < _monitors.Length; j++)
			{
				flag |= _monitors[j].IsUnlock();
			}
			if (!flag)
			{
				_state = UnlockSequence.GotoEnd;
			}
			else
			{
				container.processManager.NotificationFadeIn();
			}
		}

		public override void OnUpdate()
		{
			switch (_state)
			{
			case UnlockSequence.GotoEnd:
				_state = UnlockSequence.DispEnd;
				break;
			case UnlockSequence.Init:
				_state = UnlockSequence.Wait;
				break;
			case UnlockSequence.Wait:
			{
				_state = UnlockSequence.Disp;
				for (int k = 0; k < _monitors.Length; k++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(k).IsEntry && !_monitors[k].IsUnlock())
					{
						container.processManager.EnqueueMessage(k, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
					}
				}
				break;
			}
			case UnlockSequence.Disp:
			{
				for (int l = 0; l < _monitors.Length; l++)
				{
					if (_monitors[l].IsEnableSkip() && InputManager.GetButtonDown(l, InputManager.ButtonSetting.Button04))
					{
						_monitors[l].SkipAnime();
						container.processManager.EnqueueMessage(l, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
					}
				}
				if (!_monitors[0].IsPlaying() && !_monitors[1].IsPlaying())
				{
					_state = UnlockSequence.DispEnd;
					for (int m = 0; m < _monitors.Length; m++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(m).IsEntry)
						{
							container.processManager.CloseWindow(m);
						}
					}
				}
				_timer++;
				break;
			}
			case UnlockSequence.DispEnd:
			{
				bool flag = true;
				for (int i = 0; i < _monitors.Length; i++)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
					if (userData.MapList.Count != 0 && userData.IsEntry && !userData.IsGuest())
					{
						flag = false;
						break;
					}
				}
				if (GameManager.IsFreedomMapSkip())
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (GameManager.IsCourseMode)
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (GameManager.IsKaleidxScopeMode)
				{
					if (Singleton<KaleidxScopeManager>.Instance.IsExTrack)
					{
						container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new PhotoEditProcess(container)), 50);
						SoundManager.PlayBGM(Cue.BGM_KALEID_RESULT, 2);
					}
					else if (Singleton<KaleidxScopeManager>.Instance.IsGameOver())
					{
						container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new KaleidxScopeTotalResultProcess(container)), 50);
					}
					else
					{
						GameManager.MusicTrackNumber++;
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20031));
						KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(Singleton<KaleidxScopeManager>.Instance.gateId);
						bool flag2 = false;
						if (kaleidxScopeGate != null)
						{
							_ = kaleidxScopeGate.gateType;
							if (kaleidxScopeGate.gateType == GateTypeID.Hope)
							{
								for (int j = 0; j < 2; j++)
								{
									UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(j);
									if (Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData2) == KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate && !Singleton<KaleidxScopeManager>.Instance.IsLifeGameOver(j))
									{
										flag2 = true;
										break;
									}
								}
							}
						}
						if (Singleton<KaleidxScopeManager>.Instance.IsLastTrack() && flag2)
						{
							container.processManager.AddProcess(new InputtableFadeProcess(container, this, new MusicSelectProcess(container)), 50);
						}
						else
						{
							container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new MusicSelectProcess(container)), 50);
						}
					}
				}
				else if (!GameManager.IsFinalTrack(GameManager.MusicTrackNumber) && GameManager.CategoryIndex != 196 && GameManager.CategoryIndex != 195)
				{
					container.processManager.AddProcess(new NextTrackProcess(container, this), 50);
				}
				else if (flag)
				{
					container.processManager.AddProcess(new MapResultProcess(container), 50);
					container.processManager.ReleaseProcess(this);
				}
				else
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new MapResultProcess(container)), 50);
				}
				_state = UnlockSequence.Release;
				break;
			}
			case UnlockSequence.Release:
				return;
			}
			UnlockMonitor[] monitors = _monitors;
			for (int n = 0; n < monitors.Length; n++)
			{
				monitors[n].ViewUpdate();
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
					Object.Destroy(_monitors[i].gameObject);
				}
			}
		}
	}
}
