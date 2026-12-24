using System;
using System.Collections.Generic;
using System.Diagnostics;
using DB;
using IO;
using MAI2.Util;
using MAI2System;
using Manager;
using Manager.MaiStudio;
using Manager.Party.Party;
using Mecha;
using Monitor;
using PartyLink;
using UnityEngine;
using UnityEngine.Scripting;

namespace Process
{
	public class GameProcess : ProcessBase
	{
		private enum GameSequence
		{
			Init,
			Sync,
			Start,
			StartWait,
			Play,
			PlayEnd,
			Result,
			ResultEnd,
			FinalWait,
			Release
		}

		private enum MovieType
		{
			Music,
			Max
		}

		private GameSequence _sequence;

		private GameMonitor[] _monitors;

		private MessageGamePlayData[] _playDatas;

		private MessageGamePlayData[] _prevPlayData;

		private Message[] _message;

		private bool _startMusic;

		private const int GamePlayWaitTime = 1000;

		public const int SoundPlayWaitTime = 91;

		private const int GameEndWaitTime = 6000;

		private const int GameTrackSkipWaitTime = 2250;

		private long WaitLastShotTiming = 3500L;

		private readonly Stopwatch _startWait = new Stopwatch();

		private readonly Stopwatch _endWait = new Stopwatch();

		private readonly Stopwatch _trackSkipWait = new Stopwatch();

		private MovieController _gameMovie;

		private PhotoManager _photoManager = new PhotoManager();

		private ClientPlayInfo _clientInfo = new ClientPlayInfo();

		private int _clientSendCount;

		private int[] _lastCombo = new int[2];

		private int[] _lastMiss = new int[2];

		private int[] _skipPhase = new int[2] { -1, -1 };

		private int[] _retryPhase = new int[2] { -1, -1 };

		private bool _isPauseGame;

		private bool _isStartGame;
		private float _autoPlayStart;
		private bool _autoPlaySkip;
		private float _autoResultTimer;
		private float _autoFinalTimer;

		private int _gcCount;

		public GameProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20050, true));
		}

		public override void OnStart()
		{
			SystemConfig.unloadUnusedAndGC();
			_gcCount = GC.CollectionCount(0);
			if (!GameManager.IsNoteCheckMode && !GameManager.IsMovieCheckMode)
			{
				try { GarbageCollector.GCMode = GarbageCollector.Mode.Disabled; } catch (System.InvalidOperationException) { }
			}
			WebCamManager.ClearGamePhotoBuffer();
			GameObject prefs = Resources.Load<GameObject>("Process/Game/GameProcess");
			_monitors = new GameMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<GameMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<GameMonitor>()
			};
			_playDatas = new MessageGamePlayData[_monitors.Length];
			_prevPlayData = new MessageGamePlayData[_monitors.Length];
			_message = new Message[_monitors.Length];
			if (Singleton<GamePlayManager>.Instance.IsPauseGame())
			{
				Singleton<GamePlayManager>.Instance.SetPauseGame(flag: false);
			}
			if (Singleton<GamePlayManager>.Instance.IsWaitStartGame())
			{
				Singleton<GamePlayManager>.Instance.SetWaitStartGame(flag: false);
			}
			if (Singleton<GamePlayManager>.Instance.IsSkipGame())
			{
				Singleton<GamePlayManager>.Instance.SetSkipGame(flag: false);
			}
			if (Singleton<GamePlayManager>.Instance.IsQuickRetry())
			{
				Singleton<GamePlayManager>.Instance.SetQuickRetryFrag(flag: false);
			}
			else
			{
				Singleton<GamePlayManager>.Instance.AddPlayLog();
				for (int i = 0; i < _monitors.Length; i++)
				{
					GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(i, (int)(GameManager.MusicTrackNumber - 1));
					gameScore.RandomSelect = GameManager.RandomSelect;
					gameScore.IsLongMusic = GameManager.IsLongMusic;
				}
			}
			Singleton<SpecialEffectManager>.Instance.Initialize();
			for (int j = 0; j < _monitors.Length; j++)
			{
				Singleton<GamePlayManager>.Instance.GetGameScore(j, (int)(GameManager.MusicTrackNumber - 1)).IsSpecialMusic = Singleton<KaleidxScopeManager>.Instance.IsSpecialMusicTrack();
			}
			if (GameManager.IsKaleidxScopeMode && (Singleton<KaleidxScopeManager>.Instance.IsSpecialMusicTrack() || Singleton<KaleidxScopeManager>.Instance.IsExTrack))
			{
				Singleton<SpecialEffectManager>.Instance.SetIsInitializeSpecialEffect(isInitializeSpecialEffect: true);
			}
			Singleton<GamePlayManager>.Instance.Initialize(IsPartyPlay());
			for (int k = 0; k < _monitors.Length; k++)
			{
				bool isEntry = Singleton<UserDataManager>.Instance.GetUserData(k).IsEntry;
				_monitors[k].Initialize(k, isEntry);
				_playDatas[k] = new MessageGamePlayData(0u, 1u, 0u, 0, utageDoublePlayerScore: false);
				_prevPlayData[k] = new MessageGamePlayData(0u, 1u, 0u, 0, utageDoublePlayerScore: false);
				_message[k] = new Message(ProcessType.CommonProcess, 20003, k, _playDatas[k]);
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, k, false));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50012));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50006, k, false));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20020, k, false));
				SoundManager.StopBGM(k);
				if (isEntry)
				{
					UpdateSubbMonitorData(k);
					container.processManager.SendMessage(_message[k]);
				}
			}
			MusicData music = Singleton<DataManager>.Instance.GetMusic(GameManager.SelectMusicID[0]);
			SoundManager.MusicPrepare(music.cueName.id);
			_gameMovie = UnityEngine.Object.Instantiate(CommonPrefab.GetMovieCtrlObject());
			_gameMovie.CreateMoviePlayer(1);
			_gameMovie.SetMusicMovie(0, music.movieName.id);
			for (int l = 0; l < _monitors.Length; l++)
			{
				_monitors[l].SetMovieMaterial(_gameMovie.GetMaterial(0));
				if (Singleton<MAI2System.SystemConfig>.Instance.config.IsAutoPlay && !_gameMovie.IsMoviePrepare(0)) _monitors[l].SetMovieMaterial(null);
			}
			List<Jvs.LedPwmFadeParam> list = new List<Jvs.LedPwmFadeParam>();
			List<Color> list2 = new List<Color>
			{
				Color.red,
				new Color32(239, 129, 15, byte.MaxValue),
				Color.yellow,
				Color.green,
				Color.cyan,
				Color.blue,
				new Color32(167, 87, 168, byte.MaxValue)
			};
			for (int m = 0; m < list2.Count; m++)
			{
				list.Add(new Jvs.LedPwmFadeParam
				{
					StartFadeColor = list2[m],
					EndFadeColor = list2[(m + 1) % list2.Count],
					FadeTime = 1000L,
					NextIndex = (m + 1) % list2.Count
				});
			}
			List<long> photoTiming = new List<long>();
			SetPhotoTiming(ref photoTiming);
			_photoManager.Initialize(photoTiming);
			if (GameManager.IsPhotoAgree)
			{
				WebCamManager.PlayOnly();
			}
			if (IsPartyPlay())
			{
				_clientInfo.IpAddress = PartyLink.Util.MyIpAddress().ToNetworkByteOrderU32();
				_clientInfo.Count = 0;
				for (int n = 0; n < _monitors.Length; n++)
				{
					bool isEntry2 = Singleton<UserDataManager>.Instance.GetUserData(n).IsEntry;
					_clientInfo.IsValids[n] = isEntry2;
					_clientInfo.Achieves[n] = 0;
					_clientInfo.Combos[n] = 0;
					_clientInfo.MissNums[n] = 0;
					_clientInfo.Miss[n] = false;
					_clientInfo.GameOvers[n] = false;
					_clientInfo.FullCombos[n] = 0;
					_clientInfo.NowFullCombos[n] = 0;
					_lastCombo[n] = 0;
					_lastMiss[n] = 0;
				}
				_clientSendCount = 0;
			}
			MusicData music2 = Singleton<DataManager>.Instance.GetMusic(GameManager.SelectMusicID[0]);
			if (Singleton<DataManager>.Instance.IsLong(music2.longMusic))
			{
				GameManager.PlayedLongMusicNum++;
				GameManager.SetMaxTrack();
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20031));
				if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
				{
					for (int num = 0; num < _monitors.Length; num++)
					{
						MechaManager.Jvs.SetPwmOutput((byte)num, CommonScriptable.GetLedSetting().BillboardLastColor);
					}
				}
			}
			_isPauseGame = false;
			GameManager.IsSafeLife = false;
			GameManager.DebugAchievement = 0;
			GameManager.AutoPlay = GameManager.AutoPlayMode.None;
			if (GameManager.IsNoteCheckMode || Singleton<MAI2System.SystemConfig>.Instance.config.IsAutoPlay)
			{
				GameManager.AutoPlay = GameManager.AutoPlayMode.Critical;
			}
			GameManager.IsInGame = true;
		}

		public void UpdateNotes()
		{
			NotesManager.UpdateTimer();
			for (int i = 0; i < 4; i++)
			{
				NotesManager.Instance(i).updateNotes();
			}
		}

		public void SetPause(bool isPause)
		{
			NotesManager.Pause(isPause);
		}

		private bool SkipGameMode()
		{
			bool result = true;
			bool[] array = new bool[_monitors.Length];
			bool[] array2 = new bool[_monitors.Length];
			uint[] array3 = new uint[_monitors.Length];
			for (int i = 0; i < _monitors.Length; i++)
			{
				array[i] = Singleton<GamePlayManager>.Instance.GetGameScore(i).IsChallenge;
				array2[i] = Singleton<GamePlayManager>.Instance.GetGameScore(i).IsCourse;
				array3[i] = Singleton<GamePlayManager>.Instance.GetGameScore(i).Life;
			}
			for (int j = 0; j < _monitors.Length; j++)
			{
				if (!Singleton<UserDataManager>.Instance.GetUserData(j).IsEntry)
				{
					continue;
				}
				Singleton<GamePlayManager>.Instance.GetGameScore(j).IsChallenge = array[j];
				Singleton<GamePlayManager>.Instance.GetGameScore(j).IsCourse = array2[j];
				Singleton<GamePlayManager>.Instance.GetGameScore(j).SetLife(array3[j]);
				int num = GameManager.SelectMusicID[j];
				if (num > 0)
				{
					NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[num];
					if (array[j])
					{
						for (int k = 0; k < notesWrapper.ChallengeDetail.Length; k++)
						{
							if (notesWrapper.ChallengeDetail[k].isEnable && notesWrapper.ChallengeDetail[k].startLife > 0)
							{
								array3[j] = (uint)notesWrapper.ChallengeDetail[k].startLife;
								Singleton<GamePlayManager>.Instance.GetGameScore(j).SetLife(array3[j]);
								break;
							}
						}
					}
					else if (array2[j] && Singleton<CourseManager>.Instance.GetCourseData() != null && Singleton<CourseManager>.Instance.GetRestLife(j) > 0)
					{
						array3[j] = (uint)Singleton<CourseManager>.Instance.GetRestLife(j);
						Singleton<GamePlayManager>.Instance.GetGameScore(j).SetLife(array3[j]);
					}
				}
				int index = ((j == 0) ? 1 : 0);
				Singleton<GamePlayManager>.Instance.GetGameScore(j).FinishPlay(Singleton<GamePlayManager>.Instance.GetGameScore(index));
				uint num2 = 0u;
				if (array[j])
				{
					uint greatNum = Singleton<GamePlayManager>.Instance.GetGameScore(j).GreatNum;
					uint goodNum = Singleton<GamePlayManager>.Instance.GetGameScore(j).GoodNum;
					uint missNum = Singleton<GamePlayManager>.Instance.GetGameScore(j).MissNum;
					uint num3 = 1u;
					num2 = (greatNum + goodNum + missNum) * num3;
				}
				else if (array2[j])
				{
					CourseData courseData = Singleton<CourseManager>.Instance.GetCourseData();
					if (courseData != null)
					{
						uint perfectNum = Singleton<GamePlayManager>.Instance.GetGameScore(j).PerfectNum;
						uint greatNum2 = Singleton<GamePlayManager>.Instance.GetGameScore(j).GreatNum;
						uint goodNum2 = Singleton<GamePlayManager>.Instance.GetGameScore(j).GoodNum;
						uint missNum2 = Singleton<GamePlayManager>.Instance.GetGameScore(j).MissNum;
						uint num4 = perfectNum * (uint)courseData.perfectDamage;
						uint num5 = greatNum2 * (uint)courseData.greatDamage;
						uint num6 = goodNum2 * (uint)courseData.goodDamage;
						uint num7 = missNum2 * (uint)courseData.missDamage;
						num2 = num4 + num5 + num6 + num7;
					}
				}
				if (num2 != 0)
				{
					if (num2 > array3[j])
					{
						array3[j] = 0u;
					}
					else
					{
						array3[j] -= num2;
					}
				}
				Singleton<GamePlayManager>.Instance.GetGameScore(j).SetLife(array3[j]);
			}
			return result;
		}

		public override void OnUpdate()
		{
			if (UnityEngine.Time.frameCount % 120 == 0) UnityEngine.Debug.Log("[SDGBDEBUG] Game seq=" + _sequence + " sound=" + SoundManager.IsMusicPrepare() + " movie=" + _gameMovie.IsMoviePrepare(0) + " m0=" + _monitors[0].IsReady() + " m1=" + _monitors[1].IsReady() + " auto=" + GameManager.AutoPlay);
			Singleton<GamePlayManager>.Instance.PlayHeadUpdate();
			switch (_sequence)
			{
			case GameSequence.Init:
			{
				bool auto = Singleton<MAI2System.SystemConfig>.Instance.config.IsAutoPlay;
				if (!SoundManager.IsMusicPrepare() || !_gameMovie.IsMoviePrepare(0) || (!auto && (!_monitors[0].IsReady() || !_monitors[1].IsReady())))
				{
					break;
				}
				container.processManager.NotificationFadeIn();
				_sequence = GameSequence.Sync;
				_trackSkipWait.Reset();
				_trackSkipWait.Stop();
				for (int num11 = 0; num11 < _monitors.Length; num11++)
				{
					bool isEntry = Singleton<UserDataManager>.Instance.GetUserData(num11).IsEntry;
					_monitors[num11].SetMovieMaterial(_gameMovie.GetMaterial(0));
					_monitors[num11].SetMovieSize(_gameMovie.GetMovieHeight(0), _gameMovie.GetMovieWidth(0));
					if (isEntry)
					{
						bool flag5 = Singleton<UserDataManager>.Instance.GetUserData(num11).IsTrial() || Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutSpecialPlay() == 1;
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20001, num11, isEntry, flag5));
						UpdateSubbMonitorData(num11);
						container.processManager.SendMessage(_message[num11]);
					}
				}
				if (IsPartyPlay())
				{
					Manager.Party.Party.Party.Get().Ready();
				}
				break;
			}
			case GameSequence.Sync:
				if (!IsPartyPlay())
				{
					_sequence = GameSequence.Start;
				}
				else if (Manager.Party.Party.Party.Get().IsPlay())
				{
					_sequence = GameSequence.Start;
				}
				if (GameSequence.Start == _sequence)
				{
					_startWait.Reset();
					_startWait.Start();
				}
				break;
			case GameSequence.Start:
				if (Singleton<GamePlayManager>.Instance.IsWaitStartGame())
				{
					if (Singleton<SpecialEffectManager>.Instance.GetEffectSequenceType() == SpecialEffectManager.EffectSequenceType.ExTrack)
					{
						Singleton<SpecialEffectManager>.Instance.IsFinishedKaleidxSpecialEffect();
					}
					break;
				}
				if (!_isStartGame)
				{
					_startWait.Reset();
					_startWait.Start();
					_isStartGame = true;
				}
				if (_startWait.ElapsedMilliseconds > 1000)
				{
					_sequence = GameSequence.StartWait;
					NotesManager.StartPlay(0f);
					MusicData music = Singleton<DataManager>.Instance.GetMusic(GameManager.SelectMusicID[0]);
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 61000, music.bpm));
					GameMonitor[] monitors = _monitors;
					for (int m = 0; m < monitors.Length; m++)
					{
						monitors[m].PlayStart();
					}
					_startWait.Reset();
					_startWait.Start();
				}
				break;
			case GameSequence.StartWait:
				UpdateNotes();
				if (_startWait.ElapsedMilliseconds > 91)
				{
					_sequence = GameSequence.Play;
					_gameMovie.Play(0);
					foreach (var panel in _monitors)
						if (panel != null) panel.SetMovieMaterial(_gameMovie.GetMaterial(0));
					SoundManager.StartMusic();
					_startMusic = true;
				}
				break;
			case GameSequence.Play:
			{
				UpdateNotes();
				if (GameManager.IsAutoPlay())
				{
					if (!_autoPlaySkip) { _autoPlaySkip = true; _autoPlayStart = UnityEngine.Time.unscaledTime; }
					if (UnityEngine.Time.unscaledTime - _autoPlayStart > 30f)
					{
						UnityEngine.Debug.Log("[SDGBDEBUG] AutoPlay skip to PlayEnd");
						_sequence = GameSequence.PlayEnd;
						_autoPlaySkip = false;
						break;
					}
				}
				if (IsPartyPlay())
				{
					foreach (MemberPlayInfo item in Manager.Party.Party.Party.Get().GetPartyPlayInfo().GetJoinMembersWithoutMe())
					{
						for (int i = 0; i < 2; i++)
						{
							int index = i + 2;
							int chain = 0;
							int num = 0;
							ChainHistory[] chainHistory = Manager.Party.Party.Party.Get().GetPartyPlayInfo().ChainHistory;
							for (int j = 0; j < chainHistory.Length; j++)
							{
								if (chainHistory[j].PacketNo != 0)
								{
									chain = chainHistory[j].Chain;
									if (num < chainHistory[j].Chain)
									{
										num = chainHistory[j].Chain;
									}
								}
							}
							Singleton<GamePlayManager>.Instance.GetGameScore(index).OverridePartyScore(item.Achieves[i], item.Rankings[i], chain, num, item.FullCombos[i], item.NowFullCombos[i], item.GameOvers[i]);
						}
					}
				}
				for (int k = 0; k < _monitors.Length; k++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(k).IsEntry)
					{
						UpdateSubbMonitorData(k);
						if (_playDatas[k] != _prevPlayData[k])
						{
							container.processManager.SendMessage(_message[k]);
						}
						_prevPlayData[k].SetData(_playDatas[k]);
					}
				}
				GameMonitor[] monitors;
				if (GameManager.IsCourseMode)
				{
					bool flag = true;
					for (int l = 0; l < _monitors.Length; l++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(l).IsEntry && Singleton<GamePlayManager>.Instance.GetGameScore(l).Life != 0)
						{
							flag = false;
						}
					}
					if (flag)
					{
						monitors = _monitors;
						for (int m = 0; m < monitors.Length; m++)
						{
							monitors[m].SetForceShutter();
						}
					}
				}
				if (GameManager.IsKaleidxScopeMode)
				{
					bool flag2 = true;
					for (int n = 0; n < _monitors.Length; n++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(n).IsEntry && Singleton<GamePlayManager>.Instance.GetGameScore(n).Life != 0)
						{
							flag2 = false;
						}
					}
					if (flag2)
					{
						monitors = _monitors;
						for (int m = 0; m < monitors.Length; m++)
						{
							monitors[m].SetForceShutter();
						}
					}
				}
				bool flag3 = true;
				monitors = _monitors;
				for (int m = 0; m < monitors.Length; m++)
				{
					if (!monitors[m].IsAllJudged())
					{
						flag3 = false;
					}
				}
				if (!flag3)
				{
					flag3 = IsTrackSkip();
				}
				if (!flag3)
				{
					flag3 = Singleton<GamePlayManager>.Instance.IsQuickRetry();
				}
				if (IsPartyPlay())
				{
					int num2 = Mathf.FloorToInt(NotesManager.GetCurrentMsec()) / PartyLink.Party.c_clientSendInfoIntervalMSec;
					if (_clientSendCount < num2)
					{
						UpdateClientPlayInfo((uint)num2);
						Manager.Party.Party.Party.Get().SendClientPlayInfo(_clientInfo);
						_clientSendCount = num2;
					}
				}
				if (flag3)
				{
					if (IsPartyPlay())
					{
						int dataCount = Mathf.FloorToInt(NotesManager.GetCurrentMsec()) / PartyLink.Party.c_clientSendInfoIntervalMSec;
						UpdateClientPlayInfo((uint)dataCount);
						Manager.Party.Party.Party.Get().SendClientPlayInfo(_clientInfo);
						Manager.Party.Party.Party.Get().FinishPlay();
					}
					_sequence = GameSequence.PlayEnd;
				}
				break;
			}
			case GameSequence.PlayEnd:
			{
				UpdateNotes();
				if (!IsPartyPlay())
				{
					for (int num3 = 0; num3 < _monitors.Length; num3++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(num3).IsEntry)
						{
							if (Singleton<GamePlayManager>.Instance.GetGameScore(num3).SessionInfo.isUtageCoop && Singleton<UserDataManager>.Instance.IsDoubleUser())
							{
								int index2 = ((num3 == 0) ? 1 : 0);
								Singleton<GamePlayManager>.Instance.GetGameScore(num3).CalcUpdateUtageSpecial(Singleton<GamePlayManager>.Instance.GetGameScore(index2));
							}
							else
							{
								Singleton<GamePlayManager>.Instance.GetGameScore(num3).CalcUpdate();
							}
						}
					}
					for (int num4 = 0; num4 < _monitors.Length; num4++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(num4).IsEntry)
						{
							Singleton<GamePlayManager>.Instance.SetSyncResult(num4);
						}
					}
					_sequence = GameSequence.Result;
				}
				else
				{
					foreach (MemberPlayInfo item2 in Manager.Party.Party.Party.Get().GetPartyPlayInfo().GetJoinMembersWithoutMe())
					{
						for (int num5 = 0; num5 < 2; num5++)
						{
							int index3 = num5 + 2;
							int chain2 = 0;
							int num6 = 0;
							ChainHistory[] chainHistory2 = Manager.Party.Party.Party.Get().GetPartyPlayInfo().ChainHistory;
							for (int num7 = 0; num7 < chainHistory2.Length; num7++)
							{
								if (chainHistory2[num7].PacketNo != 0)
								{
									chain2 = chainHistory2[num7].Chain;
									if (num6 < chainHistory2[num7].Chain)
									{
										num6 = chainHistory2[num7].Chain;
									}
								}
							}
							Singleton<GamePlayManager>.Instance.GetGameScore(index3).OverridePartyScore(item2.Achieves[num5], item2.Rankings[num5], chain2, num6, item2.FullCombos[num5], item2.NowFullCombos[num5], item2.GameOvers[num5]);
						}
					}
					if (Manager.Party.Party.Party.Get().IsNews())
					{
						for (int num8 = 0; num8 < _monitors.Length; num8++)
						{
							if (Singleton<UserDataManager>.Instance.GetUserData(num8).IsEntry)
							{
								if (Singleton<GamePlayManager>.Instance.GetGameScore(num8).SessionInfo.isUtageCoop && Singleton<UserDataManager>.Instance.IsDoubleUser())
								{
									int index4 = ((num8 == 0) ? 1 : 0);
									Singleton<GamePlayManager>.Instance.GetGameScore(num8).CalcUpdateUtageSpecial(Singleton<GamePlayManager>.Instance.GetGameScore(index4));
								}
								else
								{
									Singleton<GamePlayManager>.Instance.GetGameScore(num8).CalcUpdate();
								}
							}
						}
						for (int num9 = 0; num9 < _monitors.Length; num9++)
						{
							if (Singleton<UserDataManager>.Instance.GetUserData(num9).IsEntry)
							{
								Singleton<GamePlayManager>.Instance.SetSyncResult(num9);
							}
						}
						_sequence = GameSequence.Result;
					}
				}
				for (int num10 = 0; num10 < _monitors.Length; num10++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(num10).IsEntry)
					{
						UpdateSubbMonitorData(num10);
						if (_playDatas[num10] != _prevPlayData[num10])
						{
							container.processManager.SendMessage(_message[num10]);
						}
						_prevPlayData[num10].SetData(_playDatas[num10]);
					}
				}
				if (GameSequence.Result != _sequence)
				{
					break;
				}
				_endWait.Reset();
				_endWait.Start();
				bool flag4 = false;
				GameMonitor[] monitors = _monitors;
				foreach (GameMonitor gameMonitor in monitors)
				{
					flag4 |= gameMonitor.PlayResult();
				}
				if (GameManager.IsPhotoAgree && !IsTrackSkip() && !Singleton<GamePlayManager>.Instance.IsQuickRetry())
				{
					PhotoTiming value = _photoManager._pictureTimingList[0];
					value.TakeTime = GetNowNoteTime() + WaitLastShotTiming;
					_photoManager._pictureTimingList[0] = value;
					WebCamManager.Play();
					monitors = _monitors;
					for (int m = 0; m < monitors.Length; m++)
					{
						monitors[m].PlayPhoto();
					}
				}
				break;
			}
			case GameSequence.Result:
				UpdateNotes();
				if (GameManager.IsAutoPlay())
				{
					if (_autoResultTimer == 0f) _autoResultTimer = UnityEngine.Time.unscaledTime;
					if (UnityEngine.Time.unscaledTime - _autoResultTimer > 5f) { _sequence = GameSequence.ResultEnd; _autoResultTimer = 0f; break; }
				}
				if (_monitors[0].IsPlayEnd() && _monitors[1].IsPlayEnd())
				{
					if (!IsPartyPlay())
					{
						_sequence = GameSequence.ResultEnd;
						break;
					}
					_sequence = GameSequence.ResultEnd;
					Manager.Party.Party.Party.Get().FinishNews(gaugeClear0: true, 0u, gaugeClear1: true, 0u);
				}
				break;
			case GameSequence.ResultEnd:
				UpdateNotes();
				if (!IsPartyPlay())
				{
					_sequence = GameSequence.FinalWait;
				}
				else if (Manager.Party.Party.Party.Get().IsResult())
				{
					_sequence = GameSequence.FinalWait;
				}
				break;
			case GameSequence.FinalWait:
				UpdateNotes();
				if (GameManager.IsAutoPlay())
				{
					if (_autoFinalTimer == 0f) _autoFinalTimer = UnityEngine.Time.unscaledTime;
					if (UnityEngine.Time.unscaledTime - _autoFinalTimer > 5f)
					{
						UnityEngine.Debug.Log("[SDGBDEBUG] AutoPlay final release");
						SetRelease();
					}
				}
				break;
			}
			bool flag6 = false;
			if (((_startMusic && SoundManager.IsEndMusic() && _monitors[0].IsPlayEnd() && _monitors[1].IsPlayEnd() && _sequence != GameSequence.Release && _endWait.ElapsedMilliseconds > 6000) || IsTrackSkipWaitEnd() || Singleton<GamePlayManager>.Instance.IsQuickRetry()) && _sequence == GameSequence.FinalWait)
			{
				SetRelease();
				flag6 = true;
			}
			if (_sequence >= GameSequence.Play && _sequence < GameSequence.Release && !GameManager.IsNoteCheckMode)
			{
				if (Singleton<GamePlayManager>.Instance.IsPauseGame() && !_isPauseGame)
				{
					_isPauseGame = true;
					SoundManager.PauseMusic(_isPauseGame);
					_gameMovie.Pause(0, _isPauseGame);
					SetPause(_isPauseGame);
				}
				else if (_isPauseGame && !Singleton<GamePlayManager>.Instance.IsPauseGame())
				{
					_isPauseGame = false;
					SoundManager.PauseMusic(_isPauseGame);
					_gameMovie.Pause(0, _isPauseGame);
					SetPause(_isPauseGame);
				}
				if (Singleton<SpecialEffectManager>.Instance.GetEffectSequenceType() == SpecialEffectManager.EffectSequenceType.KaleidxLoseEvent)
				{
					if (Singleton<SpecialEffectManager>.Instance.IsFinishedKaleidxSpecialEffect() || Singleton<GamePlayManager>.Instance.IsSkipGame())
					{
						Singleton<GamePlayManager>.Instance._isLoseEventClear = true;
						SetRelease();
					}
				}
				else if (Singleton<SpecialEffectManager>.Instance.GetEffectSequenceType() == SpecialEffectManager.EffectSequenceType.KaleidxLastBoss && _isPauseGame)
				{
					Singleton<SpecialEffectManager>.Instance.IsFinishedKaleidxSpecialEffect();
				}
			}
			if (flag6)
			{
				bool[] array = new bool[_monitors.Length];
				uint[] array2 = new uint[_monitors.Length];
				for (int num12 = 0; num12 < _monitors.Length; num12++)
				{
					array[num12] = Singleton<GamePlayManager>.Instance.GetGameScore(num12).IsChallenge;
					array2[num12] = Singleton<GamePlayManager>.Instance.GetGameScore(num12).Life;
				}
				for (int num13 = 0; num13 < _monitors.Length; num13++)
				{
					if (!Singleton<UserDataManager>.Instance.GetUserData(num13).IsEntry)
					{
						continue;
					}
					Singleton<GamePlayManager>.Instance.GetGameScore(num13).IsChallenge = array[num13];
					Singleton<GamePlayManager>.Instance.GetGameScore(num13).SetLife(array2[num13]);
					int num14 = GameManager.SelectMusicID[num13];
					if (num14 > 0)
					{
						NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[num14];
						for (int num15 = 0; num15 < notesWrapper.ChallengeDetail.Length; num15++)
						{
							if (notesWrapper.ChallengeDetail[num15].isEnable && notesWrapper.ChallengeDetail[num15].startLife > 0)
							{
								array2[num13] = (uint)notesWrapper.ChallengeDetail[num15].startLife;
								break;
							}
						}
					}
					else
					{
						array2[num13] = 0u;
						Singleton<GamePlayManager>.Instance.GetGameScore(num13).SetLife(array2[num13]);
					}
					uint criticalNum = Singleton<GamePlayManager>.Instance.GetGameScore(num13).CriticalNum;
					uint perfectNum = Singleton<GamePlayManager>.Instance.GetGameScore(num13).PerfectNum;
					uint greatNum = Singleton<GamePlayManager>.Instance.GetGameScore(num13).GreatNum;
					uint goodNum = Singleton<GamePlayManager>.Instance.GetGameScore(num13).GoodNum;
					uint missNum = Singleton<GamePlayManager>.Instance.GetGameScore(num13).MissNum;
					uint num16 = 1u;
					uint num17 = (greatNum + goodNum + missNum) * num16;
					uint num18 = criticalNum + perfectNum + greatNum + goodNum + missNum;
					if (num17 != 0)
					{
						if (num17 > array2[num13])
						{
							array2[num13] = 0u;
						}
						else
						{
							array2[num13] -= num17;
						}
					}
					if (array2[num13] != 0 && num18 == 0)
					{
						array2[num13] = 0u;
						Singleton<GamePlayManager>.Instance.GetGameScore(num13).SetLife(array2[num13]);
					}
				}
			}
			for (int num19 = 0; num19 < _monitors.Length; num19++)
			{
				if (Singleton<GamePlayManager>.Instance.GetGameScore(num19).IsTrackSkip || Singleton<GamePlayManager>.Instance.IsQuickRetry())
				{
					for (int num20 = 0; num20 < 35; num20++)
					{
						InputManager.SetUsedThisFrame(num19, (InputManager.TouchPanelArea)num20);
					}
				}
				_monitors[num19].ViewUpdate();
				if (!Singleton<UserDataManager>.Instance.GetUserData(num19).IsEntry)
				{
					continue;
				}
				if (_skipPhase[num19] != _monitors[num19].GetPushPhase())
				{
					_skipPhase[num19] = _monitors[num19].GetPushPhase();
					switch (_skipPhase[num19])
					{
					case -1:
						container.processManager.ForcedCloseWindow(num19);
						break;
					case 0:
						container.processManager.EnqueueMessage(num19, WindowMessageID.TrackSkip3Second, WindowPositionID.Middle);
						break;
					case 1:
						container.processManager.EnqueueMessage(num19, WindowMessageID.TrackSkip2Second, WindowPositionID.Middle);
						break;
					case 2:
						container.processManager.EnqueueMessage(num19, WindowMessageID.TrackSkip1Second, WindowPositionID.Middle);
						break;
					case 3:
						container.processManager.CloseWindow(num19);
						break;
					}
				}
				if (_retryPhase[num19] != _monitors[num19].GetPushPhaseRetry())
				{
					_retryPhase[num19] = _monitors[num19].GetPushPhaseRetry();
					switch (_retryPhase[num19])
					{
					case -1:
						container.processManager.ForcedCloseWindow(num19);
						break;
					case 0:
						container.processManager.EnqueueMessage(num19, WindowMessageID.QuickRetry2Second, WindowPositionID.Middle);
						break;
					case 1:
						container.processManager.EnqueueMessage(num19, WindowMessageID.QuickRetry1Second, WindowPositionID.Middle);
						break;
					case 2:
						container.processManager.CloseWindow(num19);
						break;
					}
				}
			}
			_photoManager.Update(GetNowNoteTime());
			Singleton<GamePlayManager>.Instance.PlayLastUpdate();
		}

		private void SetRelease()
		{
			GameManager.IsInGame = false;
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
				{
					MechaManager.LedIf[i].ButtonLedReset();
					MechaManager.LedIf[i].SetColorMultiFet(Bd15070_4IF.BodyBrightInGame);
				}
				if (GameManager.IsKaleidxScopeMode && Singleton<KaleidxScopeManager>.Instance.IsLoseEventWatched())
				{
					MechaManager.Jvs.SetPwmOutput((byte)i, CommonScriptable.GetLedSetting().BillboardLastColor);
				}
			}
			if (Singleton<GamePlayManager>.Instance.IsQuickRetry())
			{
				container.processManager.AddProcess(new FadeProcess(container, this, new RetryWaitProcess(container), FadeProcess.FadeType.Type3), 50);
			}
			else if (GameManager.IsKaleidxScopeMode && Singleton<KaleidxScopeManager>.Instance.IsLoseEventWatched())
			{
				Singleton<KaleidxScopeManager>.Instance.IsBlackOutFade = true;
				container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new PhotoEditProcess(container)), 50);
			}
			else if (GameManager.IsKaleidxScopeMode)
			{
				container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new ResultProcess(container)), 50);
			}
			else
			{
				container.processManager.AddProcess(new FadeProcess(container, this, new ResultProcess(container), FadeProcess.FadeType.Type3), 50);
			}
			SoundManager.StopMusic();
			_sequence = GameSequence.Release;
			_gameMovie.Stop(0);
			NotesManager.StopPlay();
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20050, false));
			GameMonitor[] monitors = _monitors;
			for (int j = 0; j < monitors.Length; j++)
			{
				monitors[j].PlayStop();
			}
			if (IsPartyPlay())
			{
				Manager.Party.Party.Party.Get().Wait();
			}
			for (int k = 0; k < _monitors.Length; k++)
			{
				int index = ((k == 0) ? 1 : 0);
				Singleton<GamePlayManager>.Instance.GetGameScore(k).FinishPlay(Singleton<GamePlayManager>.Instance.GetGameScore(index));
			}
			if (Singleton<GamePlayManager>.Instance.IsGhostFlag())
			{
				Singleton<GamePlayManager>.Instance.GetGhostScore().FinishPlayGhost();
			}
			for (int l = 0; l < _monitors.Length; l++)
			{
				Singleton<CourseManager>.Instance.SetLifeCalc(l, Singleton<GamePlayManager>.Instance.GetGameScore(l));
			}
			if (GameManager.IsKaleidxScopeMode && !Singleton<KaleidxScopeManager>.Instance.IsLoseEventWatched())
			{
				for (int m = 0; m < _monitors.Length; m++)
				{
					Singleton<KaleidxScopeManager>.Instance.SetLifeCalc(m, Singleton<GamePlayManager>.Instance.GetGameScore(m));
				}
			}
			for (int n = 0; n < 6; n++)
			{
				Singleton<SpecialEffectManager>.Instance.DeleteEffectObject((SpecialEffectManager.EffectType)n);
			}
		}

		public override void OnLateUpdate()
		{
		}

		public override void OnRelease()
		{
			if (Singleton<SystemConfig>.Instance.config.IsMovieSupervision)
			{
				Singleton<GamePlayManager>.Instance.ClaerLog();
			}
			if (GameManager.IsPhotoAgree)
			{
				WebCamManager.Pause();
				WebCamManager.OutputPhotoData();
			}
			if (_monitors != null)
			{
				for (int i = 0; i < _monitors.Length; i++)
				{
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20001, i, false, false));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, i, true));
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50003, i, 0));
				}
			}
			UnityEngine.Object.Destroy(_gameMovie?.gameObject);
			_gameMovie = null;
			if (_monitors != null)
			{
				for (int j = 0; j < _monitors.Length; j++)
				{
					if (_monitors[j] != null)
					{
						UnityEngine.Object.Destroy(_monitors[j].gameObject);
					}
				}
			}
			int num = GC.CollectionCount(0);
			_ = _gcCount;
			if (!GameManager.IsNoteCheckMode && !GameManager.IsMovieCheckMode)
			{
				try { GarbageCollector.GCMode = GarbageCollector.Mode.Enabled; } catch (System.InvalidOperationException) { }
			}
			GC.Collect();
		}

		private void ForceGC()
		{
			if (!GameManager.IsNoteCheckMode && !GameManager.IsMovieCheckMode)
			{
				int num = GC.CollectionCount(0);
				_ = _gcCount;
				try { GarbageCollector.GCMode = GarbageCollector.Mode.Enabled; } catch (System.InvalidOperationException) { }
				GC.Collect();
				num = GC.CollectionCount(0);
				_gcCount = num;
				try { GarbageCollector.GCMode = GarbageCollector.Mode.Disabled; } catch (System.InvalidOperationException) { }
			}
		}

		private long GetNowNoteTime()
		{
			long result = 0L;
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
				{
					float currentMsec = NotesManager.GetCurrentMsec();
					if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && currentMsec > 0f)
					{
						result = (long)currentMsec;
					}
				}
			}
			return result;
		}

		private void SetPhotoTiming(ref List<long> photoTiming)
		{
			photoTiming = new List<long> { 0L };
			photoTiming[0] = long.MaxValue;
		}

		private bool IsTrackSkip()
		{
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && !Singleton<GamePlayManager>.Instance.GetGameScore(i).IsTrackSkip)
				{
					return false;
				}
			}
			if (IsPartyPlay())
			{
				foreach (MemberPlayInfo item in Manager.Party.Party.Party.Get().GetPartyPlayInfo().GetJoinMembersWithoutMe())
				{
					_ = item;
					for (int j = 0; j < 2; j++)
					{
						int num = j + 2;
						if (Singleton<UserDataManager>.Instance.GetUserData(num).IsEntry && !Singleton<GamePlayManager>.Instance.GetGameScore(num).IsTrackSkip)
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		private bool IsTrackSkipWaitEnd()
		{
			if (!IsTrackSkip())
			{
				return false;
			}
			if (!_trackSkipWait.IsRunning)
			{
				_trackSkipWait.Restart();
				_trackSkipWait.Start();
			}
			if (_trackSkipWait.ElapsedMilliseconds > 2250)
			{
				return true;
			}
			return false;
		}

		private void UpdateSubbMonitorData(int i)
		{
			// Use the game's existing 101% loss calculation for the guest upper monitor.
			// Signed-in players keep their selected display; scoring and results are unchanged.
			var play = Singleton<GamePlayManager>.Instance;
			bool countdown = Singleton<UserDataManager>.Instance.GetUserData(i).IsGuest()
				|| play.GetGameScore(i).UserOption.SubmonitorAchive == OptionSubmonAchiveID.AchiveMinus
				|| GameManager.IsEventMode;
			uint displayed = countdown ? play.GetDecTheoryAchivement(i) : play.GetAchivement(i);
			_playDatas[i].SetData(displayed, Singleton<GamePlayManager>.Instance.GetVsRank(i), Singleton<GamePlayManager>.Instance.GetMaxChainCount(i), GameManager.IsEventMode ? ((int)(Singleton<GamePlayManager>.Instance.GetVsAchieve(i) * 10000m)) : 0, Singleton<GamePlayManager>.Instance.GetGameScore(i).SessionInfo.isUtageCoop);
		}

		private bool IsPartyPlay()
		{
			IManager manager = Manager.Party.Party.Party.Get();
			if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.MachineGroupID != MachineGroupID.OFF && manager != null && manager.IsJoinAndActive())
			{
				return true;
			}
			return false;
		}

		private void UpdateClientPlayInfo(uint dataCount)
		{
			_clientInfo.Count = (int)dataCount;
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
				{
					GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(i);
					_clientInfo.Achieves[i] = (int)Singleton<GamePlayManager>.Instance.GetAchivement(i);
					if (_lastMiss[i] == (int)gameScore.MissNum)
					{
						_clientInfo.Miss[i] = false;
						_clientInfo.Combos[i] = (int)Singleton<GamePlayManager>.Instance.GetCombo(i) - _lastCombo[i];
					}
					else
					{
						_clientInfo.Miss[i] = true;
						_clientInfo.Combos[i] = (int)Singleton<GamePlayManager>.Instance.GetCombo(i);
					}
					_lastCombo[i] = (int)Singleton<GamePlayManager>.Instance.GetCombo(i);
					_lastMiss[i] = (int)gameScore.MissNum;
					_clientInfo.MissNums[i] = (int)gameScore.MissNum;
					_clientInfo.FullCombos[i] = (int)Singleton<GamePlayManager>.Instance.GetComboType(i);
					_clientInfo.NowFullCombos[i] = (int)Singleton<GamePlayManager>.Instance.GetNowComboType(i);
					_clientInfo.GameOvers[i] = gameScore.IsTrackSkip;
				}
			}
		}
	}
}
