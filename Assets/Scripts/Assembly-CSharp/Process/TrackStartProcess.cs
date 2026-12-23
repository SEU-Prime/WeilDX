using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.Party.Party;
using Monitor;
using Monitor.ModeSelect;
using UnityEngine;

namespace Process
{
	public class TrackStartProcess : ProcessBase
	{
		public enum TrackStartSequence
		{
			Init,
			Wait,
			Disp,
			DispEnd,
			Release
		}

		private CommonValue _volumeFadeIn = new CommonValue();

		private TrackStartSequence _state = TrackStartSequence.Wait;

		private TrackStartMonitor[] _monitors;

		private float _timeCounter;

		public TrackStartProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/TrackStart/TrackStartProcess");
			_monitors = new TrackStartMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<TrackStartMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<TrackStartMonitor>()
			};
			if (GameManager.IsTrialPlay)
			{
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (!Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
					{
						int num = ((i == 0) ? 1 : 0);
						UserData userData = Singleton<UserDataManager>.Instance.GetUserData(num);
						if (userData != null)
						{
							OptionHeadphonevolumeID headPhoneVolume = userData.Option.HeadPhoneVolume;
							Singleton<UserDataManager>.Instance.GetUserData(i).TrialEntry(headPhoneVolume);
							GameManager.SelectDifficultyID[i] = GameManager.TrialPlayIndex - 1;
							ushort messageId = (ushort)((i == 0) ? 20005 : 20006);
							container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, messageId));
						}
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30008, num, OptionAppealID.OFF));
						break;
					}
				}
			}
			for (int j = 0; j < _monitors.Length; j++)
			{
				_monitors[j].Initialize(j, Singleton<UserDataManager>.Instance.GetUserData(j).IsEntry);
				_monitors[j].SetAssetManager(container.assetManager);
				if (Singleton<UserDataManager>.Instance.GetUserData(j).IsEntry)
				{
					int num2 = GameManager.SelectMusicID[j];
					int num3 = GameManager.SelectDifficultyID[j];
					MusicData music = Singleton<DataManager>.Instance.GetMusic(num2);
					Notes notes = null;
					MusicDifficultyID musicDifficultyID = (MusicDifficultyID)num3;
					MessageMusicData messageMusicData = new MessageMusicData(level: (((uint)musicDifficultyID > 4u) ? Singleton<DataManager>.Instance.GetMusic(num2).notesData[0] : Singleton<DataManager>.Instance.GetMusic(num2).notesData[num3]).musicLevelID, jacket: container.assetManager.GetJacketTexture2D(music.jacketFile), name: music.name.str, utageKanji: music.utageKanjiName, utagePlayStyle: music.utagePlayStyle, musicId: music.GetID(), difficulty: num3, kind: GameManager.GetScoreKind(num2), longMusic: Singleton<DataManager>.Instance.IsLong(music.longMusic));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20002, j, messageMusicData));
				}
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50016, j));
			}
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30001));
			if (IsPartyPlay())
			{
				Party.Get().BeginPlay();
			}
		}

		public override void OnUpdate()
		{
			switch (_state)
			{
			case TrackStartSequence.Init:
				_state = TrackStartSequence.Wait;
				break;
			case TrackStartSequence.Wait:
			{
				_timeCounter += Time.deltaTime;
				if (!(_timeCounter >= 1f))
				{
					break;
				}
				_timeCounter = 0f;
				_state = TrackStartSequence.Disp;
				for (int j = 0; j < _monitors.Length; j++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(j).IsEntry)
					{
						if (_monitors[j]._isChallenge)
						{
							_monitors[j].SetTrackStart(TrackStartMonitor.TrackStartType.Challenge);
						}
						else if (_monitors[j]._isCourse)
						{
							_monitors[j].SetTrackStart(TrackStartMonitor.TrackStartType.Course);
						}
						else if (GameManager.IsKaleidxScopeMode)
						{
							_monitors[j].SetTrackStart(TrackStartMonitor.TrackStartType.KaleidxScope);
						}
						else if (GameManager.SelectGhostID[j] == GhostManager.GhostTarget.BossGhost_1P || GameManager.SelectGhostID[j] == GhostManager.GhostTarget.BossGhost_2P)
						{
							_monitors[j].SetTrackStart(TrackStartMonitor.TrackStartType.BossBattle);
						}
						else if (GameManager.SelectGhostID[j] != GhostManager.GhostTarget.End)
						{
							_monitors[j].SetTrackStart(TrackStartMonitor.TrackStartType.Versus);
						}
						else if (GameManager.IsUtage)
						{
							_monitors[j].SetTrackStart(TrackStartMonitor.TrackStartType.Utage);
						}
						else
						{
							_monitors[j].SetTrackStart(TrackStartMonitor.TrackStartType.Normal);
						}
					}
				}
				for (int k = 0; k < _monitors.Length; k++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(k).IsTrial())
					{
						_volumeFadeIn.start = 0.05f;
						_volumeFadeIn.current = 0.05f;
						_volumeFadeIn.end = Singleton<UserDataManager>.Instance.GetUserData(k).Option.HeadPhoneVolume.GetValue();
						_volumeFadeIn.diff = (_volumeFadeIn.end - _volumeFadeIn.start) / 60f;
					}
				}
				container.processManager.NotificationFadeIn();
				break;
			}
			case TrackStartSequence.Disp:
			{
				if (_monitors[0].IsEnd() && _monitors[1].IsEnd())
				{
					if (IsPartyPlay())
					{
						if (Party.Get().IsAllBeginPlay())
						{
							_state = TrackStartSequence.DispEnd;
						}
					}
					else
					{
						_state = TrackStartSequence.DispEnd;
					}
				}
				for (int l = 0; l < _monitors.Length; l++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(l).IsTrial() && !_volumeFadeIn.UpdateValue())
					{
						SoundManager.SetHeadPhoneVolume(l, _volumeFadeIn.current);
					}
				}
				break;
			}
			case TrackStartSequence.DispEnd:
			{
				if (GameManager.IsKaleidxScopeMode)
				{
					container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new GameProcess(container)), 50);
				}
				else
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new GameProcess(container), FadeProcess.FadeType.Type3), 50);
				}
				if (GameManager.IsFreedomMode)
				{
					container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20003, false));
				}
				for (int i = 0; i < _monitors.Length; i++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(i).IsTrial())
					{
						SoundManager.SetHeadPhoneVolume(i, _volumeFadeIn.end);
					}
				}
				_state = TrackStartSequence.Release;
				break;
			}
			case TrackStartSequence.Release:
				return;
			}
			TrackStartMonitor[] monitors = _monitors;
			for (int m = 0; m < monitors.Length; m++)
			{
				monitors[m].ViewUpdate();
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

		private bool IsPartyPlay()
		{
			IManager manager = Party.Get();
			if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.MachineGroupID != MachineGroupID.OFF && manager != null && manager.IsJoinAndActive())
			{
				return true;
			}
			return false;
		}
	}
}
