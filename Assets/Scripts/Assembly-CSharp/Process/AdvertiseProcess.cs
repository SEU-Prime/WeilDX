using System;
using System.Collections.Generic;
using System.Linq;
using AMDaemon;
using DB;
using IO;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Manager;
using Mecha;
using Monitor;
using Monitor.Common;
using PartyLink;
using UnityEngine;

namespace Process
{
	public class AdvertiseProcess : ProcessBase
	{
		public enum AdvertiseSequence
		{
			Wait,
			Logo,
			TransitionIn,
			TransitionOut,
			Title,
			SyncTitle,
			Release
		}

		protected enum CanvasTarget
		{
			Main,
			Sub,
			End
		}

		private AdvertiseSequence _state;

		private float _timeCounter;

		private float _syncTimer;

		private float _rebootTimer = -1f;

		private int _counter;

		protected GameObject[] fadeObject = new GameObject[2];

		protected GameObject[,] canvasObject = new GameObject[2, 2];

		protected Animator[,] animator = new Animator[2, 2];

		private FestaAdvertiseSubState stateMachine = new FestaAdvertiseSubState();

		private AdvertiseMonitor[] _monitors;

		private int _frameCount;

		public AdvertiseProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			GameManager.Initialize();
			GameManager.UsedTicketID[0] = 0;
			GameManager.UsedTicketID[1] = 0;
			GameManager.SelectedModeID = 0;
			Singleton<SpecialEffectManager>.Instance.Initialize();
			UpdateGamePeriod();
			Singleton<MusicRankingManager>.Instance.Initialize();
			Singleton<FestaManager>.Instance.Initalize();
			Singleton<ScoreRankingManager>.Instance.UpdateData();
			SoundManager.SetMasterVolume(SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.AdvVol.GetVolume());
			GameObject prefs = Resources.Load<GameObject>("Process/Advertise/AdvertiseProcess");
			_monitors = new AdvertiseMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<AdvertiseMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<AdvertiseMonitor>()
			};
			for (int i = 0; i < 4; i++)
			{
				Singleton<UserDataManager>.Instance.GetUserData(i).Initialize();
				Singleton<UserDataManager>.Instance.SetDefault(i);
			}
			for (int j = 0; j < _monitors.Length; j++)
			{
				_monitors[j].Initialize(j, active: true);
				SoundManager.SetHeadPhoneVolume(j, Singleton<UserDataManager>.Instance.GetUserData(j).Option.HeadPhoneVolume.GetValue());
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30000));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50003, j, 1));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50002, CommonMonitor.SkyDaylight.MorningNow));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50017, j, Singleton<FestaManager>.Instance.IsFestaAppearance()));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50005, j, false));
			}
			container.processManager.NotificationFadeIn();
			for (int k = 0; k < _monitors.Length; k++)
			{
				SoundManager.StopBGM(k);
			}
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, 60));
			GC.Collect();
			List<IO.Jvs.LedPwmFadeParam> list = new List<IO.Jvs.LedPwmFadeParam>();
			List<Color> list2 = new List<Color>();
			if (Singleton<FestaManager>.Instance.isOpenFesta && !Singleton<FestaManager>.Instance.isDraw)
			{
				list2.Add(Singleton<FestaManager>.Instance.jackingFestaColor);
				list2.Add(CommonScriptable.GetLedSetting().ButtonFestaSubColor);
			}
			else
			{
				list2.Add(CommonScriptable.GetLedSetting().ButtonMainColor);
				list2.Add(CommonScriptable.GetLedSetting().ButtonSubColor);
			}
			for (int l = 0; l < list2.Count; l++)
			{
				list.Add(new IO.Jvs.LedPwmFadeParam
				{
					StartFadeColor = list2[l],
					EndFadeColor = list2[(l + 1) % list2.Count],
					FadeTime = 4000L,
					NextIndex = (l + 1) % list2.Count
				});
			}
			for (int m = 0; m < 2; m++)
			{
				if (Singleton<FestaManager>.Instance.isOpenFesta && !Singleton<FestaManager>.Instance.isDraw)
				{
					MechaManager.Jvs.SetPwmOutput((byte)m, Singleton<FestaManager>.Instance.jackingFestaColor);
				}
				else
				{
					MechaManager.Jvs.SetPwmOutput((byte)m, CommonScriptable.GetLedSetting().BillboardMainColor);
				}
				MechaManager.LedIf[m].SetColorMultiFet(Bd15070_4IF.BodyBrightOutGame);
			}
			Bd15070_4IF[] ledIf = MechaManager.LedIf;
			for (int n = 0; n < ledIf.Length; n++)
			{
				ledIf[n].SetColorMultiAutoFade(list);
			}
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.SetCoinCostInit();
			Singleton<OperationManager>.Instance.AutomaticDownload = true;
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 45001, true));
			if (!Singleton<OperationManager>.Instance.IsCoinAcceptable())
			{
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 60001));
			}
			else
			{
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 60000));
			}
			GameManager.CanCheckNetwork = true;
			Singleton<OperationManager>.Instance.ResetCookie();
			Singleton<OperationManager>.Instance.ResetToken();
			stateMachine.manualUpdate = true;
			stateMachine.Initalize(_monitors.ToList(), container);
			InitFade();
		}

		public void InitFade()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/Fade/FadeProcess");
			fadeObject[0] = CreateInstanceAndSetParent(prefs, container.LeftMonitor);
			fadeObject[1] = CreateInstanceAndSetParent(prefs, container.RightMonitor);
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			gameObject = Resources.Load<GameObject>("Process/ChangeScreen/Prefabs/ChangeScreen_01");
			gameObject2 = Resources.Load<GameObject>("Process/ChangeScreen/Prefabs/Sub_ChangeScreen");
			for (int i = 0; i < 2; i++)
			{
				canvasObject[i, 0] = CreateInstanceAndSetParent(gameObject, fadeObject[i].transform.Find("Canvas/Main"));
				canvasObject[i, 1] = CreateInstanceAndSetParent(gameObject2, fadeObject[i].transform.Find("Canvas/Sub"));
				for (int j = 0; j < 2; j++)
				{
					animator[i, j] = canvasObject[i, j].GetComponent<Animator>();
				}
				fadeObject[i].SetActive(value: false);
			}
		}

		public override void OnUpdate()
		{
			_syncTimer -= Time.deltaTime;
			bool num = UpdateCheckReboot();
			bool flag = false;
			bool flag2 = CheckButtonOrAime();
			if (num)
			{
				GameManager.IsGotoReboot = true;
				return;
			}
			if (!flag && flag2)
			{
				_ = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.IsEventMode;
				container.processManager.AddProcess(new FadeProcess(container, this, new EntryProcess(container)), 50);
				LeaveAdvertise();
				SoundManager.PlayAdvertiseVoice(Mai2.Voice_000001.Cue.VO_000005);
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 45001, false));
				for (int i = 0; i < _monitors.Length; i++)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 40000, i, OperationInformationController.InformationType.Hide));
				}
				return;
			}
			animator[1, 0].GetCurrentAnimatorStateInfo(0);
			switch (_state)
			{
			case AdvertiseSequence.Wait:
				_timeCounter += Time.deltaTime;
				if (_timeCounter >= 1f)
				{
					_timeCounter = 0f;
					for (int j = 0; j < _monitors.Length; j++)
					{
						_monitors[j].PlayLogo();
					}
					_state = AdvertiseSequence.Logo;
				}
				break;
			case AdvertiseSequence.Logo:
				if (_monitors[0].IsLogoAnimationEnd())
				{
					_state = AdvertiseSequence.TransitionIn;
				}
				break;
			case AdvertiseSequence.TransitionIn:
			{
				_state = AdvertiseSequence.TransitionOut;
				for (int k = 0; k < _monitors.Length; k++)
				{
					_monitors[k].PlayTitleLogo();
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000003, k);
					SoundManager.PlayJingle(Mai2.Mai2Cue.Cue.JINGLE_TITLE, k);
				}
				break;
			}
			case AdvertiseSequence.TransitionOut:
			{
				for (int l = 0; l < 2; l++)
				{
					fadeObject[l].SetActive(value: false);
					_monitors[l].SetAnimeBPM(142);
				}
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, 142));
				_state = AdvertiseSequence.Title;
				Advertise.get()?.terminate();
				_syncTimer = 30f;
				break;
			}
			case AdvertiseSequence.Title:
				if (_monitors[0].IsTitleAnimationEnd())
				{
					_state = AdvertiseSequence.SyncTitle;
				}
				break;
			case AdvertiseSequence.SyncTitle:
				if (GameManager.IsEventMode || Singleton<MusicRankingManager>.Instance.Rankings.Count == 0)
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new AdvertiseProcess(container)), 50);
				}
				else
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new AdvDemoProcess(container)), 50);
				}
				LeaveAdvertise();
				break;
			case AdvertiseSequence.Release:
				return;
			}
			if (Singleton<FestaManager>.Instance.IsFestaAppearance())
			{
				stateMachine.ManualUpdate();
			}
			UpdateOperationInfomation();
			CheckNetworkDelivery();
			UpdateSetting();
		}

		public override void OnLateUpdate()
		{
		}

		public override void OnRelease()
		{
			if (_monitors != null)
			{
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (_monitors[i] != null)
					{
						UnityEngine.Object.Destroy(_monitors[i].gameObject);
					}
				}
			}
			for (int j = 0; j < 2; j++)
			{
				if (fadeObject[j] != null)
				{
					UnityEngine.Object.Destroy(fadeObject[j]);
				}
			}
		}

		private static float _sdgbNextLog;

		public static bool IsGotoEntry()
		{
			if (Singleton<MAI2System.SystemConfig>.Instance.config.IsAutoPlay) return true;
			if (UnityEngine.Input.GetKey(UnityEngine.KeyCode.W)) UnityEngine.Debug.Log("[SDGBDEBUG] W down debug=" + DebugInput.GetKey(UnityEngine.KeyCode.W) + " jvs=" + IO.MechaManager.Jvs.GetRawState(DB.JvsButtonID.Button1_1P) + " trig=" + IO.MechaManager.Jvs.GetTriggerOn(DB.JvsButtonID.Button1_1P));
			if (Time.unscaledTime >= _sdgbNextLog || UnityEngine.Input.GetKey(UnityEngine.KeyCode.W))
			{
				_sdgbNextLog = Time.unscaledTime + 1f;
				UnityEngine.Debug.Log("[SDGBDEBUG] IsGotoEntry credit=" + SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsGameCostEnough() + " button=" + InputManager.IsButtonDown() + " select0=" + InputManager.GetButtonDown(0, InputManager.ButtonSetting.Select) + " select1=" + InputManager.GetButtonDown(1, InputManager.ButtonSetting.Select) + " loginDisable=" + Singleton<OperationManager>.Instance.IsLoginDisable() + " mecha=" + IO.MechaManager.IsInitialized);
			}
			if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsGameCostEnough() && InputManager.IsButtonDown())
			{
				_ = 1;
			}
			else
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsAddCoinNow();
			bool flag = InputManager.GetButtonDown(0, InputManager.ButtonSetting.Select) || InputManager.GetButtonLongPush(0, InputManager.ButtonSetting.Select, 500L) || InputManager.GetButtonDown(1, InputManager.ButtonSetting.Select) || InputManager.GetButtonLongPush(1, InputManager.ButtonSetting.Select, 500L);
			if (!Singleton<OperationManager>.Instance.IsCoinAcceptable() && flag)
			{
				flag = false;
			}
			bool num = (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsGameCostEnough() && InputManager.IsButtonDown()) || SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsAddCoinNow() || flag;
			bool flag2 = !Singleton<OperationManager>.Instance.IsLoginDisable();
			if (num && flag2)
			{
				return true;
			}
			return false;
		}

		private bool CheckButtonOrAime()
		{
			if (IsGotoEntry() && _state != AdvertiseSequence.Release)
			{
				return true;
			}
			return false;
		}

		private bool UpdateCheckReboot()
		{
			bool result = false;
			if (_rebootTimer < 0f)
			{
				if (Singleton<OperationManager>.Instance.IsRebootNeeded())
				{
					_rebootTimer = 5f;
				}
			}
			else if (Singleton<OperationManager>.Instance.IsRebootNeeded())
			{
				_rebootTimer -= Time.deltaTime;
				if (_rebootTimer < 0f)
				{
					result = true;
				}
			}
			else
			{
				_rebootTimer = -1f;
			}
			return result;
		}

		private static void UpdateGamePeriod()
		{
			Singleton<OperationManager>.Instance.UpdateGamePeriod();
		}

		private void UpdateOperationInfomation()
		{
			if (_state == AdvertiseSequence.Release)
			{
				return;
			}
			if (Singleton<OperationManager>.Instance.IsCoinAcceptable())
			{
				bool flag = Singleton<OperationManager>.Instance.IsUnderServerMaintenance();
				bool flag2 = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsGameCostEnough();
				bool flag3 = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.Remain != 0 || SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.NowCredit != 0;
				bool flag4 = Singleton<OperationManager>.Instance.IsAimeOffline();
				for (int i = 0; i < 2; i++)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 40001, i, flag2, flag3, false, flag4, flag));
				}
			}
			else
			{
				for (int j = 0; j < 2; j++)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 40000, j, OperationInformationController.InformationType.Hide));
				}
			}
		}

		private void CheckNetworkDelivery()
		{
			DeliveryChecker.IManager manager = DeliveryChecker.get();
			if (manager != null && manager.isError())
			{
				manager.getErrorID();
				_ = 2;
			}
		}

		private void UpdateSetting()
		{
			Setting.IManager manager = Setting.get();
			if (manager == null)
			{
				return;
			}
			if (manager.isStandardSettingMachine)
			{
				if (manager.isDuplicate())
				{
					manager.terminate();
					AMDaemon.Error.Set(3201);
				}
			}
			else if (!manager.isBusy() && manager.isDataValid())
			{
				Setting.Data data = manager.getData();
				BackupGameSetting gameSetting = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting;
				if (data.isEventModeSettingAvailable != gameSetting.IsEventMode || data.eventModeMusicCount != (int)gameSetting.EventModeTrack)
				{
					gameSetting.IsEventMode = data.isEventModeSettingAvailable;
					gameSetting.EventModeTrack = (EventModeMusicCountID)data.eventModeMusicCount;
				}
			}
		}

		private void LeaveAdvertise()
		{
			Advertise.get()?.exit();
			_state = AdvertiseSequence.Release;
			SoundManager.StopBGM(2);
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].AllStop();
				SoundManager.StopJingle(i);
			}
			GameManager.CanCheckNetwork = false;
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, 60));
		}
	}
}
