using System.Diagnostics;
using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.Party.Party;
using Monitor.MovieTrackStart;
using UnityEngine;

namespace Process.MovieTrackStart
{
	public class MovieTrackStartProcess : ProcessBase
	{
		private enum ProcessState : byte
		{
			Init,
			StartWait,
			Start,
			End,
			Release,
			Released
		}

		private enum MovieType
		{
			Music,
			Max
		}

		private MovieTrackStartMonitor[] _monitors;

		private ProcessState _state;

		private MovieController _gameMovie;

		private readonly Stopwatch _startWait = new Stopwatch();

		private const int StartWaitTime = 1000;

		public MovieTrackStartProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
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
						Object.Destroy(_monitors[i].gameObject);
					}
				}
			}
			if (null != _gameMovie)
			{
				Object.Destroy(_gameMovie.gameObject);
			}
			_gameMovie = null;
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/MovieTrackStart/MovieTrackStartProcess");
			_monitors = new MovieTrackStartMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<MovieTrackStartMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<MovieTrackStartMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].Initialize(i, active: true);
			}
			if (GameManager.IsKaleidxScopeMode)
			{
				for (int j = 0; j < 2; j++)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, j, false));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50006, j, false));
				}
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50012));
			}
			_gameMovie = Object.Instantiate(CommonPrefab.GetMovieCtrlObject());
			_gameMovie.CreateMoviePlayer(1);
			for (int k = 0; k < _monitors.Length; k++)
			{
				_monitors[k].SetMovieMaterial(_gameMovie.GetMaterial(0));
			}
			if (GameManager.IsKaleidxScopeMode)
			{
				_gameMovie.SetSpecialMovieFile(0, Singleton<KaleidxScopeManager>.Instance.LastBossMovieFileName);
				SoundManager.MusicPrepareForFileName(Singleton<OptionDataManager>.Instance.GetSoundDataPath(Singleton<KaleidxScopeManager>.Instance.LastBossSoundFileName));
			}
			else
			{
				_gameMovie.SetSpecialMovieFile(0, Singleton<SpecialRomManager>.Instance.GetMovieFileName(SpecialRomManager.MovieType.Left));
			}
			for (int l = 0; l < _monitors.Length; l++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(l).IsEntry)
				{
					int num = GameManager.SelectMusicID[l];
					int num2 = GameManager.SelectDifficultyID[l];
					MusicData music = Singleton<DataManager>.Instance.GetMusic(num);
					Notes notes = null;
					MusicDifficultyID musicDifficultyID = (MusicDifficultyID)num2;
					MessageMusicData messageMusicData = new MessageMusicData(level: (((uint)musicDifficultyID > 4u) ? Singleton<DataManager>.Instance.GetMusic(num).notesData[0] : Singleton<DataManager>.Instance.GetMusic(num).notesData[num2]).musicLevelID, jacket: container.assetManager.GetJacketTexture2D(music.jacketFile), name: music.name.str, utageKanji: music.utageKanjiName, utagePlayStyle: music.utagePlayStyle, musicId: music.GetID(), difficulty: num2, kind: GameManager.GetScoreKind(num), longMusic: Singleton<DataManager>.Instance.IsLong(music.longMusic));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20002, l, messageMusicData));
				}
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50016, l));
			}
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30001));
			if (IsPartyPlay())
			{
				Party.Get().BeginPlay();
			}
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_state)
			{
			case ProcessState.Init:
				if (SoundManager.IsMusicPrepare() && _gameMovie.IsMoviePrepare(0))
				{
					container.processManager.NotificationFadeIn();
					_startWait.Reset();
					_startWait.Start();
					for (int i = 0; i < _monitors.Length; i++)
					{
						_monitors[i].SetMovieSize(_gameMovie.GetMovieHeight(0), _gameMovie.GetMovieWidth(0));
					}
					_state = ProcessState.StartWait;
				}
				break;
			case ProcessState.StartWait:
				if (_startWait.ElapsedMilliseconds > 1000)
				{
					_gameMovie.Play(0);
					SoundManager.StartMusic();
					_state = ProcessState.Start;
				}
				break;
			case ProcessState.Start:
				if (SoundManager.IsEndMusic() && _gameMovie.IsEnd(0))
				{
					_state = ProcessState.End;
				}
				break;
			case ProcessState.End:
				if (IsPartyPlay())
				{
					if (Party.Get().IsAllBeginPlay())
					{
						_state = ProcessState.Release;
						_gameMovie.Stop(0);
						SoundManager.StopMusic();
					}
				}
				else
				{
					_state = ProcessState.Release;
					_gameMovie.Stop(0);
					SoundManager.StopMusic();
				}
				_state = ProcessState.Release;
				break;
			case ProcessState.Release:
				_state = ProcessState.Released;
				if (GameManager.IsKaleidxScopeMode)
				{
					container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new GameProcess(container)), 50);
				}
				else
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new GameProcess(container), FadeProcess.FadeType.Type3), 50);
				}
				container.processManager.SetVisibleTimers(isVisible: false);
				break;
			case ProcessState.Released:
				break;
			}
		}

		protected override void UpdateInput(int monitorId)
		{
		}

		public override void OnLateUpdate()
		{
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
