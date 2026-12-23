using IO;
using Mai2.Mai2Cue;
using Mai2.Voice_Partner_000001;
using Manager;
using Monitor;
using UnityEngine;

namespace Process.SubSequence
{
	public class GenreSelectSequence : SequenceBase
	{
		private const int CATEGORY_OUT_TIME = 750;

		private int _inCategoryIndex;

		private bool _isButtonActive;

		public override void Initialize()
		{
		}

		public GenreSelectSequence(int index, bool isValidity, IMusicSelectProcessProcessing processing)
			: base(index, isValidity, processing)
		{
		}

		public override void OnStartSequence()
		{
			if (base.IsValidity)
			{
				MechaManager.LedIf[PlayerIndex].SetColor(2, Color.white);
				MechaManager.LedIf[PlayerIndex].SetColor(5, Color.white);
				MusicSelectMonitor obj = ProcessProcessing.MonitorArray[PlayerIndex];
				obj.OnStartGenreSelect();
				obj.SetChallengeBGHide();
				obj.HideUtageBG();
				_inCategoryIndex = ProcessProcessing.CurrentCategorySelect;
				MusicSelectMonitor[] monitorArray = ProcessProcessing.MonitorArray;
				CheckButton(monitorArray);
				SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000182, PlayerIndex);
				obj.SetActiveRivalData(isActive: false);
				obj.SetActiveMissionWindowOpenButton(isActive: true);
			}
		}

		public override bool Update()
		{
			if (!base.IsValidity)
			{
				return false;
			}
			MusicSelectMonitor[] monitorArray = ProcessProcessing.MonitorArray;
			bool result = false;
			bool flag = false;
			for (int i = 0; i < monitorArray.Length; i++)
			{
				if (monitorArray[i].IsButtonActive())
				{
					flag = true;
					break;
				}
			}
			if (!_isButtonActive && flag)
			{
				CheckButton(monitorArray);
			}
			_isButtonActive = flag;
			for (int j = 0; j < monitorArray.Length; j++)
			{
				if (!ProcessProcessing.IsUtageMusicFolder())
				{
					monitorArray[j].UpdateGenreBackground();
					monitorArray[j].ChangeGenreBackground();
				}
			}
			if (ProcessProcessing.SharedIsInputLock)
			{
				MusicSelectMonitor[] array = monitorArray;
				for (int k = 0; k < array.Length; k++)
				{
					array[k].AnimationUpdate(Timer / 100f);
				}
				Timer += GameManager.GetGameMSecAdd();
				if (Timer > 100f - ProcessProcessing.SharedSlideScrollTime)
				{
					Timer = 0f;
					if (0 < ProcessProcessing.SharedSlideScrollCount)
					{
						ProcessProcessing.SharedSlideScrollCount--;
						ScrollUpdate(monitorArray);
					}
					else
					{
						ProcessProcessing.SharedSlideScrollTime = 0f;
						ProcessProcessing.SharedIsInputLock = false;
						IsChange = true;
					}
					monitorArray[0].AnimationUpdate(1f);
					monitorArray[1].AnimationUpdate(1f);
				}
				return true;
			}
			if (ProcessProcessing.IsInputLocking(PlayerIndex))
			{
				return false;
			}
			if (!monitorArray[PlayerIndex].IsOpenMissionWindow())
			{
				if (InputManager.GetButtonDown(PlayerIndex, InputManager.ButtonSetting.Button04))
				{
					if (IsNextEnable())
					{
						if (_inCategoryIndex != ProcessProcessing.CurrentCategorySelect)
						{
							ProcessProcessing.CurrentMusicSelect = 0;
						}
						ProcessProcessing.ClampMusicIndex();
						for (int l = 0; l < monitorArray.Length; l++)
						{
							if (base.IsValidity)
							{
								ProcessProcessing.MonitorArray[l].OnStartMusicSelect();
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, l);
								monitorArray[l].SetScrollGenreCard(isVisible: false);
								ProcessProcessing.SetInputLockInfo(l, 750f);
							}
						}
						SoundManager.StopBGM(2);
						SyncNext(MusicSelectProcess.SubSequence.Music);
						result = true;
					}
				}
				else if (InputManager.GetInputDown(PlayerIndex, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(PlayerIndex, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
				{
					int num = ProcessProcessing.CombineMusicDataList.Count;
					if (!GameManager.IsFreedomMode)
					{
						num--;
					}
					if (ProcessProcessing.CurrentCategorySelect + 1 < num)
					{
						bool cameFromUtage = ProcessProcessing.IsUtageMusicFolder();
						ProcessProcessing.CurrentCategorySelect++;
						for (int m = 0; m < monitorArray.Length; m++)
						{
							if (base.IsValidity)
							{
								monitorArray[m].ScrollGenreCategoryLeft(cameFromUtage);
								monitorArray[m].SetScrollGenreCard(InputManager.GetInputLongPush(PlayerIndex, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 1000L));
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, m);
								CheckButton(monitorArray);
							}
						}
						ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
						ProcessProcessing.SharedIsInputLock = true;
						result = true;
					}
				}
				else if (InputManager.GetInputDown(PlayerIndex, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(PlayerIndex, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
				{
					if (ProcessProcessing.CurrentCategorySelect - 1 >= 0)
					{
						bool cameFromUtage2 = ProcessProcessing.IsUtageMusicFolder();
						ProcessProcessing.CurrentCategorySelect--;
						for (int n = 0; n < monitorArray.Length; n++)
						{
							if (base.IsValidity)
							{
								monitorArray[n].ScrollGenreCategoryRight(cameFromUtage2);
								monitorArray[n].SetScrollGenreCard(InputManager.GetInputLongPush(PlayerIndex, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 1000L));
								CheckButton(monitorArray);
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, n);
							}
						}
						ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
						ProcessProcessing.SharedIsInputLock = true;
						result = true;
					}
				}
				else if (monitorArray[PlayerIndex].IsActiveMission() && InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.A2) && monitorArray[PlayerIndex].IsEndMissionWindowAnim())
				{
					monitorArray[PlayerIndex].SetMissionWindowAnim("In");
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, PlayerIndex);
					monitorArray[PlayerIndex].SetMissionWindowOpenButtonAnim("Pressed", isOpenWindow: true);
				}
				else if (InputManager.GetInputDown(PlayerIndex, InputManager.ButtonSetting.Button01, InputManager.TouchPanelArea.A1))
				{
					AddDifficulty(monitorArray);
				}
				else if (InputManager.GetInputDown(PlayerIndex, InputManager.ButtonSetting.Button08, InputManager.TouchPanelArea.A8))
				{
					SubDifficulty(monitorArray);
				}
				else if (InputManager.GetButtonDown(PlayerIndex, InputManager.ButtonSetting.Select))
				{
					for (int num2 = 0; num2 < monitorArray.Length; num2++)
					{
						if (base.IsValidity)
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, num2);
							monitorArray[num2].SetScrollGenreCard(isVisible: false);
						}
					}
					ProcessProcessing.SetInputLockInfo(PlayerIndex, 200f);
					SyncNext(MusicSelectProcess.SubSequence.SortSetting);
					result = true;
				}
				else if (InputManager.SlideAreaLr(PlayerIndex))
				{
					if (ProcessProcessing.CurrentCategorySelect > 0)
					{
						ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
						ProcessProcessing.SharedIsInputLock = true;
						ProcessProcessing.SharedSlideScrollToRight = true;
						result = true;
						ProcessProcessing.SharedSlideScrollTime = 50f;
						ProcessProcessing.IsMaiListFromCategoryIndex(-1);
						ProcessProcessing.SharedSlideScrollCount++;
						while (ProcessProcessing.CurrentCategorySelect - ProcessProcessing.SharedSlideScrollCount > 0 && ProcessProcessing.IsMaiListFromCategoryIndex(-ProcessProcessing.SharedSlideScrollCount) == ProcessProcessing.IsMaiListFromCategoryIndex(-ProcessProcessing.SharedSlideScrollCount - 1))
						{
							ProcessProcessing.SharedSlideScrollCount++;
							if (ProcessProcessing.SharedSlideScrollCount >= 10)
							{
								break;
							}
						}
						ProcessProcessing.SharedSlideScrollCount--;
						ScrollUpdate(monitorArray);
					}
				}
				else if (InputManager.SlideAreaRl(PlayerIndex))
				{
					int num3 = ProcessProcessing.CombineMusicDataList.Count;
					if (!GameManager.IsFreedomMode)
					{
						num3--;
					}
					if (ProcessProcessing.CurrentCategorySelect + 1 < num3)
					{
						ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
						ProcessProcessing.SharedIsInputLock = true;
						ProcessProcessing.SharedSlideScrollToRight = false;
						result = true;
						ProcessProcessing.SharedSlideScrollCount++;
						while (ProcessProcessing.CurrentCategorySelect + 1 + ProcessProcessing.SharedSlideScrollCount < num3 && ProcessProcessing.IsMaiListFromCategoryIndex(ProcessProcessing.SharedSlideScrollCount - 1) == ProcessProcessing.IsMaiListFromCategoryIndex(ProcessProcessing.SharedSlideScrollCount))
						{
							ProcessProcessing.SharedSlideScrollCount++;
							if (ProcessProcessing.SharedSlideScrollCount >= 10)
							{
								break;
							}
						}
						ProcessProcessing.SharedSlideScrollTime = 50f;
						ProcessProcessing.SharedSlideScrollCount--;
						ScrollUpdate(monitorArray);
					}
				}
				else if (IsChange)
				{
					for (int num4 = 0; num4 < monitorArray.Length; num4++)
					{
						monitorArray[num4].SetScrollGenreCard(isVisible: false);
					}
					IsChange = false;
				}
			}
			else if (monitorArray[PlayerIndex].IsOpenMissionWindow())
			{
				if ((InputManager.IsButtonDown(PlayerIndex) || InputManager.GetTouchPanelAreaAnyDown(PlayerIndex)) && monitorArray[PlayerIndex].IsEndMissionWindowAnim())
				{
					monitorArray[PlayerIndex].SetMissionWindowAnim("Out");
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, PlayerIndex);
					monitorArray[PlayerIndex].SetMissionWindowOpenButtonAnim("Pressed", isOpenWindow: false);
				}
			}
			else if (IsChange)
			{
				for (int num5 = 0; num5 < monitorArray.Length; num5++)
				{
					monitorArray[num5].SetScrollGenreCard(isVisible: false);
				}
				IsChange = false;
			}
			return result;
		}

		private void ScrollUpdate(MusicSelectMonitor[] monitorArray)
		{
			bool cameFromUtage = ProcessProcessing.IsUtageMusicFolder();
			if (ProcessProcessing.SharedSlideScrollToRight)
			{
				ProcessProcessing.CurrentCategorySelect--;
			}
			else
			{
				ProcessProcessing.CurrentCategorySelect++;
			}
			for (int i = 0; i < monitorArray.Length; i++)
			{
				if (ProcessProcessing.SharedSlideScrollToRight)
				{
					monitorArray[i].ScrollGenreCategoryRight(cameFromUtage);
				}
				else
				{
					monitorArray[i].ScrollGenreCategoryLeft(cameFromUtage);
				}
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, i);
			}
			CheckButton(monitorArray);
		}

		private void AddDifficulty(MusicSelectMonitor[] monitorArray)
		{
			if (ProcessProcessing.CurrentDifficulty[PlayerIndex] + 1 <= MusicDifficultyID.ReMaster)
			{
				ProcessProcessing.CurrentDifficulty[PlayerIndex]++;
				bool flag = ProcessProcessing.IsMaiList();
				ProcessProcessing.ReCalcGenreSelectData();
				ProcessProcessing.MonitorArray[PlayerIndex].AddChategoryDifficulty(ProcessProcessing.CurrentDifficulty[PlayerIndex], InputManager.ButtonSetting.Button01);
				SoundManager.PlaySE(MusicSelectProcess.DifficultySe[(int)ProcessProcessing.CurrentDifficulty[PlayerIndex]], PlayerIndex);
				if (ProcessProcessing.SortDecidePlayer == PlayerIndex && monitorArray[PlayerIndex].isRankSort())
				{
					if (flag)
					{
						ProcessProcessing.CurrentCategorySelect = 0;
						ProcessProcessing.CurrentMusicSelect = 0;
						int count = ProcessProcessing.CombineMusicDataList.Count;
						for (int i = 0; i < count; i++)
						{
							int categoryIndex = i - ProcessProcessing.CurrentCategorySelect;
							if (ProcessProcessing.IsMaiListFromCategoryIndex(categoryIndex))
							{
								ProcessProcessing.CurrentCategorySelect = i;
								break;
							}
						}
					}
					for (int j = 0; j < monitorArray.Length; j++)
					{
						monitorArray[j].OnStartGenreSelect();
						monitorArray[j].SetChallengeBGHide();
					}
					CheckButton(monitorArray);
				}
			}
			ProcessProcessing.SetInputLockInfo(PlayerIndex, 50f);
		}

		private void SubDifficulty(MusicSelectMonitor[] monitorArray)
		{
			if (ProcessProcessing.CurrentDifficulty[PlayerIndex] - 1 >= MusicDifficultyID.Basic)
			{
				ProcessProcessing.CurrentDifficulty[PlayerIndex]--;
				bool flag = ProcessProcessing.IsMaiList();
				ProcessProcessing.ReCalcGenreSelectData();
				ProcessProcessing.MonitorArray[PlayerIndex].SubCategoryDifficulty(ProcessProcessing.CurrentDifficulty[PlayerIndex], InputManager.ButtonSetting.Button08);
				SoundManager.PlaySE(MusicSelectProcess.DifficultySe[(int)ProcessProcessing.CurrentDifficulty[PlayerIndex]], PlayerIndex);
				if (ProcessProcessing.SortDecidePlayer == PlayerIndex && monitorArray[PlayerIndex].isRankSort())
				{
					if (flag)
					{
						ProcessProcessing.CurrentCategorySelect = 0;
						ProcessProcessing.CurrentMusicSelect = 0;
						int count = ProcessProcessing.CombineMusicDataList.Count;
						for (int i = 0; i < count; i++)
						{
							int categoryIndex = i - ProcessProcessing.CurrentCategorySelect;
							if (ProcessProcessing.IsMaiListFromCategoryIndex(categoryIndex))
							{
								ProcessProcessing.CurrentCategorySelect = i;
								break;
							}
						}
					}
					for (int j = 0; j < monitorArray.Length; j++)
					{
						monitorArray[j].OnStartGenreSelect();
						monitorArray[j].SetChallengeBGHide();
					}
					CheckButton(monitorArray);
				}
			}
			ProcessProcessing.SetInputLockInfo(PlayerIndex, 50f);
		}

		private bool IsNextEnable()
		{
			if (!ProcessProcessing.CanUnlockUtage())
			{
				return !ProcessProcessing.IsUtageMusicFolder();
			}
			return true;
		}

		private void CheckButton(MusicSelectMonitor[] monitorArray)
		{
			int num = ProcessProcessing.CombineMusicDataList.Count;
			if (!GameManager.IsFreedomMode)
			{
				num--;
			}
			for (int i = 0; i < monitorArray.Length; i++)
			{
				monitorArray[i].SetVisibleButton(ProcessProcessing.CurrentCategorySelect + 1 != num, InputManager.ButtonSetting.Button03);
				monitorArray[i].SetVisibleButton(IsNextEnable(), InputManager.ButtonSetting.Button04);
				monitorArray[i].SetVisibleButton(ProcessProcessing.CurrentCategorySelect != 0, InputManager.ButtonSetting.Button06);
			}
		}
	}
}
