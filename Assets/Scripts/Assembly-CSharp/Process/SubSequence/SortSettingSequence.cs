using System;
using DB;
using Mai2.Mai2Cue;
using Mai2.Voice_Partner_000001;
using Manager;
using Monitor;

namespace Process.SubSequence
{
	public class SortSettingSequence : SequenceBase
	{
		private float _waitTimer;

		private bool _isInputLock;

		private readonly Action<int, bool> _onSortChange;

		public SortSettingSequence(int index, bool isValidity, IMusicSelectProcessProcessing processing, Action<int, bool> onSortChange)
			: base(index, isValidity, processing)
		{
			_onSortChange = onSortChange;
		}

		public override void Initialize()
		{
		}

		public override void OnStartSequence()
		{
			if (!base.IsValidity)
			{
				return;
			}
			SortRootID currentSortRootID = ProcessProcessing.CurrentSortRootID;
			MusicSelectMonitor[] monitorArray = ProcessProcessing.MonitorArray;
			foreach (MusicSelectMonitor musicSelectMonitor in monitorArray)
			{
				musicSelectMonitor.SetOptionHide();
				musicSelectMonitor.SetSortSetting(currentSortRootID, ProcessProcessing.GetBeforeSubSeq());
				musicSelectMonitor.SetVisibleCardTouchButton(isVisible: true, InputManager.TouchPanelArea.B4);
				musicSelectMonitor.SetVisibleCardTouchButton(isVisible: true, InputManager.TouchPanelArea.B5);
				musicSelectMonitor.SetVisibleButton(isVisible: false, InputManager.ButtonSetting.Button06);
				musicSelectMonitor.SetVisibleButton(isVisible: true, InputManager.ButtonSetting.Button03);
				if (ProcessProcessing.GetSortValueIndex(currentSortRootID) == 0)
				{
					musicSelectMonitor.SetVisibleCardTouchButton(isVisible: false, InputManager.TouchPanelArea.B5);
				}
				if (ProcessProcessing.GetSortValueIndex(currentSortRootID) >= ProcessProcessing.GetSortMax(currentSortRootID) - 1)
				{
					musicSelectMonitor.SetVisibleCardTouchButton(isVisible: false, InputManager.TouchPanelArea.B4);
				}
				musicSelectMonitor.SetSideMessage(CommonMessageID.Scroll_Category_Sort_Setting.GetName());
				musicSelectMonitor.SetChallengeBGHide();
				musicSelectMonitor.SetActiveRivalData(isActive: false);
				musicSelectMonitor.SetActiveMissionWindowOpenButton(isActive: false);
				if (musicSelectMonitor.IsOpenMissionWindow())
				{
					musicSelectMonitor.SetMissionWindowAnim("Out");
				}
			}
			SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000189, PlayerIndex);
		}

		public override bool Update()
		{
			if (!base.IsValidity)
			{
				return false;
			}
			bool result = false;
			SortRootID sortRootID = ProcessProcessing.CurrentSortRootID;
			SortRootID sortRootID2 = sortRootID;
			MusicSelectMonitor[] monitorArray = ProcessProcessing.MonitorArray;
			ProcessProcessing.IsInputLocking(PlayerIndex);
			if (_isInputLock)
			{
				Timer += GameManager.GetGameMSecAdd();
				for (int i = 0; i < monitorArray.Length; i++)
				{
					monitorArray[i].AnimationUpdate(Timer / 100f);
				}
				if (Timer > _waitTimer)
				{
					Timer = 0f;
					IsChange = true;
					_isInputLock = false;
				}
			}
			else
			{
				int playerIndex = PlayerIndex;
				if (InputManager.GetButtonDown(playerIndex, InputManager.ButtonSetting.Button04))
				{
					_onSortChange(playerIndex, arg2: false);
					ProcessProcessing.SortDecidePlayer = playerIndex;
					for (int j = 0; j < monitorArray.Length; j++)
					{
						switch (ProcessProcessing.GetBeforeSubSeq())
						{
						case MusicSelectProcess.SubSequence.Music:
							monitorArray[j].OnStartMusicSelect();
							break;
						case MusicSelectProcess.SubSequence.Genre:
							monitorArray[j].OnStartGenreSelect();
							break;
						}
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, j);
						ProcessProcessing.SetInputLockInfo(j, 200f);
					}
					result = true;
					ProcessProcessing.OnSortChangeDifficultyButton(deployList: false);
					SyncNext(ProcessProcessing.GetBeforeSubSeq());
					ProcessProcessing.CurrentSortRootID = SortRootID.Tab;
				}
				else if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.B4))
				{
					if (ProcessProcessing.GetSortValueIndex(sortRootID) + 1 >= ProcessProcessing.GetSortMax(sortRootID))
					{
						return true;
					}
					ProcessProcessing.AddSort(sortRootID);
					for (int k = 0; k < monitorArray.Length; k++)
					{
						if (!ProcessProcessing.IsEntry(k))
						{
							continue;
						}
						monitorArray[k].SetVisibleCardTouchButton(isVisible: true, InputManager.TouchPanelArea.B5);
						monitorArray[k].SetSortValueChange(sortRootID);
						monitorArray[k].PressedTouchPanel(InputManager.TouchPanelArea.B4);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, k);
						switch (sortRootID)
						{
						case SortRootID.Tab:
							switch ((SortTabID)ProcessProcessing.GetSortValueIndex(sortRootID))
							{
							case SortTabID.Genre:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000190, k);
								break;
							case SortTabID.All:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000194, k);
								break;
							case SortTabID.Version:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000191, k);
								break;
							case SortTabID.Level:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000192, k);
								break;
							case SortTabID.Name:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000193, k);
								break;
							case SortTabID.Rank:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000193, k);
								break;
							}
							break;
						case SortRootID.Music:
							switch ((SortMusicID)ProcessProcessing.GetSortValueIndex(sortRootID))
							{
							case SortMusicID.ID:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000195, k);
								break;
							case SortMusicID.Level:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000196, k);
								break;
							case SortMusicID.Rank:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000243, k);
								break;
							case SortMusicID.ApFc:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000197, k);
								break;
							case SortMusicID.Sync:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000198, k);
								break;
							case SortMusicID.Name:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000199, k);
								break;
							}
							break;
						}
						if (ProcessProcessing.GetSortValueIndex(sortRootID) + 1 >= ProcessProcessing.GetSortMax(sortRootID))
						{
							monitorArray[k].SetVisibleCardTouchButton(isVisible: false, InputManager.TouchPanelArea.B4);
						}
						ProcessProcessing.SetInputLockInfo(k, 100f);
					}
					_waitTimer = 200f;
					_isInputLock = true;
					result = true;
				}
				else if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.B5))
				{
					if (ProcessProcessing.GetSortValueIndex(sortRootID) - 1 < 0)
					{
						return true;
					}
					ProcessProcessing.SubSort(sortRootID);
					for (int l = 0; l < monitorArray.Length; l++)
					{
						if (!ProcessProcessing.IsEntry(l))
						{
							continue;
						}
						monitorArray[l].SetVisibleCardTouchButton(isVisible: true, InputManager.TouchPanelArea.B4);
						monitorArray[l].SetSortValueChange(sortRootID);
						monitorArray[l].PressedTouchPanel(InputManager.TouchPanelArea.B5);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, l);
						switch (sortRootID)
						{
						case SortRootID.Tab:
							switch ((SortTabID)ProcessProcessing.GetSortValueIndex(sortRootID))
							{
							case SortTabID.Genre:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000190, l);
								break;
							case SortTabID.All:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000194, l);
								break;
							case SortTabID.Version:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000191, l);
								break;
							case SortTabID.Level:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000192, l);
								break;
							case SortTabID.Name:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000193, l);
								break;
							case SortTabID.Rank:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000193, l);
								break;
							}
							break;
						case SortRootID.Music:
							switch ((SortMusicID)ProcessProcessing.GetSortValueIndex(sortRootID))
							{
							case SortMusicID.ID:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000195, l);
								break;
							case SortMusicID.Level:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000196, l);
								break;
							case SortMusicID.Rank:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000243, l);
								break;
							case SortMusicID.ApFc:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000197, l);
								break;
							case SortMusicID.Sync:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000198, l);
								break;
							case SortMusicID.Name:
								SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000199, l);
								break;
							}
							break;
						}
						if (ProcessProcessing.GetSortValueIndex(sortRootID) - 1 < 0)
						{
							monitorArray[l].SetVisibleCardTouchButton(isVisible: false, InputManager.TouchPanelArea.B5);
						}
						ProcessProcessing.SetInputLockInfo(l, 100f);
					}
					_waitTimer = 200f;
					_isInputLock = true;
					result = true;
				}
				else if (InputManager.GetInputDown(PlayerIndex, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3))
				{
					if (sortRootID + 1 < SortRootID.End)
					{
						sortRootID++;
						for (int m = 0; m < monitorArray.Length; m++)
						{
							if (ProcessProcessing.IsEntry(m))
							{
								monitorArray[m].ScrollLeft();
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, m);
								monitorArray[m].SetVisibleCardTouchButton(isVisible: true, InputManager.TouchPanelArea.B4);
								monitorArray[m].SetVisibleCardTouchButton(isVisible: true, InputManager.TouchPanelArea.B5);
								if (ProcessProcessing.GetSortValueIndex(sortRootID) == 0)
								{
									monitorArray[m].SetVisibleCardTouchButton(isVisible: false, InputManager.TouchPanelArea.B5);
								}
								if (ProcessProcessing.GetSortValueIndex(sortRootID) >= ProcessProcessing.GetSortMax(sortRootID) - 1)
								{
									monitorArray[m].SetVisibleCardTouchButton(isVisible: false, InputManager.TouchPanelArea.B4);
								}
								ProcessProcessing.SetInputLockInfo(m, 100f);
							}
						}
						_waitTimer = 100f;
						_isInputLock = true;
						result = true;
						ProcessProcessing.CurrentSortRootID = sortRootID;
					}
				}
				else if (InputManager.GetInputDown(PlayerIndex, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) && sortRootID - 1 >= SortRootID.Tab)
				{
					sortRootID--;
					for (int n = 0; n < monitorArray.Length; n++)
					{
						if (ProcessProcessing.IsEntry(n))
						{
							monitorArray[n].ScrollRight();
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, n);
							monitorArray[n].SetVisibleCardTouchButton(isVisible: true, InputManager.TouchPanelArea.B4);
							monitorArray[n].SetVisibleCardTouchButton(isVisible: true, InputManager.TouchPanelArea.B5);
							if (ProcessProcessing.GetSortValueIndex(sortRootID) == 0)
							{
								monitorArray[n].SetVisibleCardTouchButton(isVisible: false, InputManager.TouchPanelArea.B5);
							}
							if (ProcessProcessing.GetSortValueIndex(sortRootID) >= ProcessProcessing.GetSortMax(sortRootID) - 1)
							{
								monitorArray[n].SetVisibleCardTouchButton(isVisible: false, InputManager.TouchPanelArea.B4);
							}
							ProcessProcessing.SetInputLockInfo(n, 100f);
						}
					}
					_waitTimer = 100f;
					_isInputLock = true;
					result = true;
					ProcessProcessing.CurrentSortRootID = sortRootID;
				}
				if (sortRootID != sortRootID2)
				{
					for (int num = 0; num < monitorArray.Length; num++)
					{
						monitorArray[num].SetVisibleButton(isVisible: true, InputManager.ButtonSetting.Button06);
						monitorArray[num].SetVisibleButton(isVisible: true, InputManager.ButtonSetting.Button03);
						switch (sortRootID)
						{
						case SortRootID.Tab:
							monitorArray[num].SetVisibleButton(isVisible: false, InputManager.ButtonSetting.Button06);
							break;
						case SortRootID.PlayStatus:
							monitorArray[num].SetVisibleButton(isVisible: false, InputManager.ButtonSetting.Button03);
							break;
						}
					}
				}
			}
			return result;
		}
	}
}
