using DB;
using MAI2.Util;
using MAI2System;
using Mai2.Mai2Cue;
using Manager;
using Manager.Achieve;
using Manager.MaiStudio;
using Monitor;
using Process.CourseResult;
using Process.FriendSeasonRanking;
using Process.MusicSelectInfo;
using UI;
using UnityEngine;
using Util;

namespace Process
{
	public class NextTrackProcess : FadeProcess
	{
		public enum NextTrackMode
		{
			NextTrack,
			CourseNextTrack,
			KaleidxScopeNextTrack,
			FreedomTimeup,
			NeedAwake,
			GotoEnd
		}

		public new enum FadeID
		{
			Main,
			Sub,
			Festa,
			Max
		}

		private NextTrackMode _mode;

		private NextTrackMonitor[] _monitors;

		private float _nextTrackWaitTime = 0.1f;

		private float _freedomWaitTime = 4f;

		private float _timeCounter;

		private bool isAddAnim;

		private bool _isCallCheckAchieveCreditTotal;

		private FriendSeasonRankingProcess _parent;

		public NextTrackProcess(ProcessDataContainer dataContainer, ProcessBase from)
			: base(dataContainer, from)
		{
			fromProcess = from;
			toProcess = null;
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			if (GameManager.IsFreedomMode)
			{
				GameManager.PauseFreedomModeTimer(isPause: true);
			}
			if (GameManager.IsFreedomMode)
			{
				fadeType = ((!GameManager.IsFreedomTimeUp) ? FadeType.Type1 : FadeType.Type3);
			}
			else
			{
				fadeType = ((!GameManager.IsFinalTrack(GameManager.MusicTrackNumber + 1)) ? FadeType.Type1 : FadeType.Type3);
			}
			CheckAchieveTrack();
			GameManager.UpdateRandom();
			GameObject prefs = Resources.Load<GameObject>("Process/NextTrack/NextTrackProcess");
			_monitors = new NextTrackMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<NextTrackMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<NextTrackMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				fadeObject[i] = _monitors[i].gameObject;
			}
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			gameObject = ((!Singleton<FestaManager>.Instance.IsFestaAppearance()) ? Resources.Load<GameObject>("Process/ChangeScreen/Prefabs/ChangeScreen_01") : Resources.Load<GameObject>("Process/ChangeScreen/Prefabs/ChangeScreen_03"));
			gameObject2 = Resources.Load<GameObject>("Process/ChangeScreen/Prefabs/Sub_ChangeScreen");
			for (int j = 0; j < 2; j++)
			{
				canvasObject[j, 0] = CreateInstanceAndSetParent(gameObject, _monitors[j].MainFadeRoot.transform);
				canvasObject[j, 1] = CreateInstanceAndSetParent(gameObject2, fadeObject[j].transform.Find("Canvas/Sub"));
				if (Singleton<FestaManager>.Instance.IsFestaAppearance())
				{
					canvasObject[j, 1].transform.GetChild(0).GetComponent<MultipleImage>().ChangeSprite(2);
				}
				for (int k = 0; k < 2; k++)
				{
					animator[j, k] = canvasObject[j, k].GetComponent<Animator>();
					animator[j, k].Play("In");
				}
			}
			isFadeing = true;
			isAddAnim = false;
			for (int l = 0; l < _monitors.Length; l++)
			{
				_monitors[l].Initialize(l, Singleton<UserDataManager>.Instance.GetUserData(l).IsEntry);
			}
			for (int m = 0; m < 2; m++)
			{
				GameManager.SelectGhostID[m] = GhostManager.GhostTarget.End;
			}
			if (GameManager.IsTrialPlay)
			{
				for (int n = 0; n < _monitors.Length; n++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(n).IsTrial())
					{
						int num = ((n == 0) ? 1 : 0);
						UserData userData = Singleton<UserDataManager>.Instance.GetUserData(num);
						Singleton<UserDataManager>.Instance.GetUserData(n).Initialize();
						SoundManager.SetHeadPhoneVolume(n, Singleton<UserDataManager>.Instance.GetUserData(n).Option.HeadPhoneVolume.GetValue());
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30008, num, userData.Option.SubmonitorAppeal));
						ushort messageId = (ushort)((n == 0) ? 20005 : 20006);
						container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, messageId));
						userData.Detail.LastTrialPlayDate = TimeManager.GetDateString(TimeManager.PlayBaseTime);
						break;
					}
				}
			}
			for (int num2 = 2; num2 < 4; num2++)
			{
				Singleton<UserDataManager>.Instance.GetUserData(num2).Initialize();
				Singleton<UserDataManager>.Instance.SetDefault(num2);
			}
			_mode = NextTrackMode.NextTrack;
			if (GameManager.IsFreedomMode)
			{
				if (GameManager.IsFreedomTimeUp)
				{
					_mode = NextTrackMode.FreedomTimeup;
					NextTrackMonitor[] monitors = _monitors;
					for (int num3 = 0; num3 < monitors.Length; num3++)
					{
						monitors[num3].SetFreedomTimeOut();
					}
					bool flag = false;
					for (int num4 = 0; num4 < _monitors.Length; num4++)
					{
						UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(num4);
						if (userData2.IsEntry && !userData2.IsGuest() && Singleton<MapMaster>.Instance.IsCallAwake != null && Singleton<MapMaster>.Instance.IsNeedAwake != null && !Singleton<MapMaster>.Instance.IsCallAwake[num4] && !Singleton<MapMaster>.Instance.IsNeedAwake[num4])
						{
							Singleton<MapMaster>.Instance.IsNeedAwake[num4] = true;
							flag = true;
						}
					}
					if (flag)
					{
						_mode = NextTrackMode.NeedAwake;
					}
				}
			}
			else if (GameManager.IsCourseMode)
			{
				if (Singleton<CourseManager>.Instance.IsGameOver())
				{
					_mode = NextTrackMode.GotoEnd;
					NextTrackMonitor[] monitors = _monitors;
					for (int num3 = 0; num3 < monitors.Length; num3++)
					{
						monitors[num3].SetGoToEnd();
					}
				}
				else
				{
					_mode = NextTrackMode.CourseNextTrack;
					NextTrackMonitor[] monitors = _monitors;
					for (int num3 = 0; num3 < monitors.Length; num3++)
					{
						monitors[num3].SetGoToEnd();
					}
				}
			}
			else if (GameManager.IsKaleidxScopeMode)
			{
				if (Singleton<KaleidxScopeManager>.Instance.IsGameOver())
				{
					_mode = NextTrackMode.GotoEnd;
					NextTrackMonitor[] monitors = _monitors;
					for (int num3 = 0; num3 < monitors.Length; num3++)
					{
						monitors[num3].SetGoToEnd();
					}
				}
				else
				{
					_mode = NextTrackMode.KaleidxScopeNextTrack;
					NextTrackMonitor[] monitors = _monitors;
					for (int num3 = 0; num3 < monitors.Length; num3++)
					{
						monitors[num3].SetGoToEnd();
					}
				}
			}
			else if (GameManager.IsGotoGameOver())
			{
				_mode = NextTrackMode.GotoEnd;
				NextTrackMonitor[] monitors = _monitors;
				for (int num3 = 0; num3 < monitors.Length; num3++)
				{
					monitors[num3].SetGoToEnd();
				}
			}
			if (_mode == NextTrackMode.NextTrack)
			{
				NextTrackMonitor[] monitors = _monitors;
				for (int num3 = 0; num3 < monitors.Length; num3++)
				{
					monitors[num3].SetNextTrack(GameManager.MusicTrackNumber + 1);
				}
				if (GameManager.NextMapSelect && !GameManager.IsFreedomMapSkip())
				{
					toProcess = new RegionalSelectProcess(container);
				}
				else if (GameManager.NextCharaSelect && !GameManager.IsFreedomMapSkip())
				{
					bool flag2 = true;
					for (int num5 = 0; num5 < _monitors.Length; num5++)
					{
						UserData userData3 = Singleton<UserDataManager>.Instance.GetUserData(num5);
						if (userData3.IsEntry)
						{
							flag2 = userData3.IsNewUser() || !userData3.Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.GotoCharaSelect);
							if (!flag2)
							{
								break;
							}
						}
					}
					toProcess = new CharacterSelectProces(container, flag2);
				}
				else
				{
					ConstParameter.ResultOfUnlockUtageJudgement[] array = new ConstParameter.ResultOfUnlockUtageJudgement[2];
					GameManager.CanUnlockUtageTotalJudgement(out array[0], out array[1]);
					bool flag3 = false;
					for (int num6 = 0; num6 < 2; num6++)
					{
						if (array[num6] == ConstParameter.ResultOfUnlockUtageJudgement.UnlockBySelf || array[num6] == ConstParameter.ResultOfUnlockUtageJudgement.UnlockWithHelp)
						{
							flag3 = true;
							break;
						}
					}
					bool flag4 = false;
					for (int num7 = 0; num7 < 2; num7++)
					{
						if (GameManager.ShowedUtageInformation[num7])
						{
							flag4 = true;
							break;
						}
					}
					if (flag3 && !flag4)
					{
						toProcess = new MusicSelectInfoProcess(container);
					}
					else
					{
						toProcess = new MusicSelectProcess(container);
					}
				}
			}
			else if (_mode == NextTrackMode.CourseNextTrack)
			{
				toProcess = new MusicSelectProcess(container);
			}
			else if (_mode == NextTrackMode.KaleidxScopeNextTrack)
			{
				toProcess = new MusicSelectProcess(container);
			}
			else if (_mode == NextTrackMode.NeedAwake)
			{
				toProcess = null;
			}
			else if (GameManager.IsCourseMode)
			{
				toProcess = new CourseResultProcess(container);
			}
			else if (GameManager.IsKaleidxScopeMode)
			{
				if (Singleton<GamePlayManager>.Instance.IsPlayLog())
				{
					toProcess = new FriendSeasonRankingProcess(container);
				}
			}
			else if (Singleton<GamePlayManager>.Instance.IsPlayLog())
			{
				if (Singleton<FestaManager>.Instance.isOpenFesta && (Singleton<FestaManager>.Instance.CanAttendFesta(0) || Singleton<FestaManager>.Instance.CanAttendFesta(1)) && GameManager.IsNormalMode)
				{
					toProcess = new FestaPlayResultProcess(container);
				}
				else
				{
					_parent = new FriendSeasonRankingProcess(container);
					toProcess = _parent;
				}
			}
			else if (GameManager.IsEventMode)
			{
				toProcess = new DataSaveProcess(container);
			}
			else
			{
				toProcess = new UnlockMusicProcess(container);
			}
			GameManager.NextMapSelect = false;
			GameManager.NextCharaSelect = false;
		}

		public override void OnLateUpdate()
		{
			if (!isFadeing || !(animator[0, 0].GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f))
			{
				return;
			}
			if (state == FadeState.DoFadeOut)
			{
				ProcessingProcess();
				return;
			}
			if (_parent != null)
			{
				_parent.SetBeforeReleaseFlag();
			}
			container.processManager.ReleaseProcess(this);
			isFadeing = false;
		}

		public override void ProcessingProcess()
		{
			if (isAddProcess)
			{
				return;
			}
			if (!isAddAnim)
			{
				switch (_mode)
				{
				case NextTrackMode.NextTrack:
				{
					_timeCounter = _nextTrackWaitTime;
					if (GameManager.IsFreedomMode && GameManager.IsFreedomMapSkip())
					{
						container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20003, true));
						if (!GameManager.IsFreedomTimeUp)
						{
							container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20002, true));
						}
					}
					for (int j = 0; j < _monitors.Length; j++)
					{
						_ = Singleton<UserDataManager>.Instance.GetUserData(j).IsEntry;
					}
					break;
				}
				case NextTrackMode.CourseNextTrack:
					_timeCounter = 0f;
					break;
				case NextTrackMode.KaleidxScopeNextTrack:
					_timeCounter = 0f;
					break;
				case NextTrackMode.FreedomTimeup:
				{
					_timeCounter = _freedomWaitTime;
					int num = ((!Singleton<UserDataManager>.Instance.GetUserData(0L).IsEntry) ? 1 : 0);
					_monitors[num].PlayAnimIn();
					for (int k = 0; k < _monitors.Length; k++)
					{
						SoundManager.PlaySE(Cue.SE_FREEDOM_TIMEUP, k);
					}
					container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20001));
					if (!_isCallCheckAchieveCreditTotal)
					{
						CheckAchieveCreditTotal();
						_isCallCheckAchieveCreditTotal = true;
					}
					break;
				}
				case NextTrackMode.NeedAwake:
					_timeCounter = 0f;
					break;
				case NextTrackMode.GotoEnd:
				{
					_timeCounter = 0f;
					if (!_isCallCheckAchieveCreditTotal)
					{
						CheckAchieveCreditTotal();
						_isCallCheckAchieveCreditTotal = true;
					}
					for (int i = 0; i < _monitors.Length; i++)
					{
						container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20020, i, false, false));
					}
					break;
				}
				}
				if (_mode == NextTrackMode.NextTrack || _mode == NextTrackMode.CourseNextTrack || _mode == NextTrackMode.KaleidxScopeNextTrack)
				{
					GameManager.MusicTrackNumber++;
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20031));
				}
				if (_mode == NextTrackMode.NeedAwake)
				{
					if (fromProcess != null)
					{
						container.processManager.ReleaseProcess(fromProcess);
					}
					toProcess = null;
					container.processManager.AddProcess(new MusicSelectProcess(container), 20);
				}
				else
				{
					NextTrackMonitor[] monitors = _monitors;
					for (int l = 0; l < monitors.Length; l++)
					{
						_ = monitors[l];
					}
				}
				isAddAnim = true;
				return;
			}
			_timeCounter -= Time.deltaTime;
			if (_timeCounter <= 0f)
			{
				if (fromProcess != null)
				{
					container.processManager.ReleaseProcess(fromProcess);
				}
				if (toProcess != null)
				{
					container.processManager.AddProcess(toProcess, 20);
				}
				isAddProcess = true;
				isFadeing = false;
			}
		}

		public override void StartFadeIn()
		{
			state = FadeState.DoFadeIn;
			isFadeing = true;
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					if (animator[i, j] != null)
					{
						animator[i, j].Play("Out");
					}
				}
				_monitors[i].PlayAnimOut();
			}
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
					_monitors[i].Release();
					Object.Destroy(_monitors[i].gameObject);
				}
				if (fadeObject[i] != null)
				{
					Object.Destroy(fadeObject[i]);
				}
			}
		}

		private void CheckAchieveTrack()
		{
			CheckAchieve(ReleaseConditionCategory.Track);
		}

		private void CheckAchieveCreditTotal()
		{
			CheckAchieve(ReleaseConditionCategory.Credit);
			CheckAchieve(ReleaseConditionCategory.Total);
			CheckTicketGetData();
		}

		private void CheckAchieve(ReleaseConditionCategory type)
		{
			if (GameManager.IsEventMode)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData.IsEntry && !userData.IsGuest())
				{
					Singleton<CollectionAchieve>.Instance.BuildParameter(i, type);
					int[] array = Singleton<CollectionAchieve>.Instance.CheckNewPlate(type);
					int[] array2 = Singleton<CollectionAchieve>.Instance.CheckNewTitle(type);
					int[] array3 = Singleton<CollectionAchieve>.Instance.CheckNewIcon(type);
					int[] array4 = Singleton<CollectionAchieve>.Instance.CheckNewPartner(type);
					int[] array5 = Singleton<CollectionAchieve>.Instance.CheckNewFrame(type);
					int[] array6 = array;
					foreach (int id in array6)
					{
						userData.AddCollections(UserData.Collection.Plate, id, addNewGet: true);
					}
					array6 = array2;
					foreach (int id2 in array6)
					{
						userData.AddCollections(UserData.Collection.Title, id2, addNewGet: true);
					}
					array6 = array3;
					foreach (int id3 in array6)
					{
						userData.AddCollections(UserData.Collection.Icon, id3, addNewGet: true);
					}
					array6 = array4;
					foreach (int id4 in array6)
					{
						userData.AddCollections(UserData.Collection.Partner, id4, addNewGet: true);
					}
					array6 = array5;
					foreach (int id5 in array6)
					{
						userData.AddCollections(UserData.Collection.Frame, id5, addNewGet: true);
					}
				}
			}
		}

		private void CheckTicketGetData()
		{
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData.IsEntry && !userData.IsGuest())
				{
					if (GameManager.IsFreedomMode && Singleton<TicketManager>.Instance.GetFreedomPlayTicketId(i) != -1)
					{
						Singleton<TicketManager>.Instance.SaveFreedomTicketGet(i);
					}
					if (GameManager.IsClearedTrial && Singleton<TicketManager>.Instance.GetTrialPlayTicketId(i) != -1)
					{
						Singleton<TicketManager>.Instance.SaveTrialTicketGet(i);
					}
				}
			}
		}
	}
}
