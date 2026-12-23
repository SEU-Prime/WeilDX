using DB;
using IO;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Monitor;
using UI;

namespace Process.SubSequence
{
	public class UtageDifficultySelectSequence : SequenceBase
	{
		private int MUSICSELECT_OUT_TIME = 500;

		private bool _isLocalMusicBackConfirmFlag;

		private int MENU_OUT_TIME = 1200;

		private MusicDifficultyID difficultyIndex;

		public UtageDifficultySelectSequence(int index, bool isValidity, IMusicSelectProcessProcessing processing)
			: base(index, isValidity, processing)
		{
		}

		public override void Initialize()
		{
		}

		public override void OnStartSequence()
		{
			if (base.IsValidity)
			{
				MusicSelectMonitor obj = ProcessProcessing.MonitorArray[PlayerIndex];
				difficultyIndex = ProcessProcessing.CurrentDifficulty[PlayerIndex];
				obj.OnStartUtageDifficultySelect(difficultyIndex, CheckButton);
				obj.SetUtageSelecterBGDiffSeq();
				obj.SetSideMessage(CommonMessageID.Scroll_Level_Select_Utage.GetName());
				CheckLongMusicCaution();
			}
		}

		public override bool Update()
		{
			if (!base.IsValidity)
			{
				return false;
			}
			MusicSelectMonitor musicSelectMonitor = ProcessProcessing.MonitorArray[PlayerIndex];
			if (ProcessProcessing.GetCombineMusic(0).GetID(ProcessProcessing.ScoreType) == 2)
			{
				ProcessProcessing.IsForceMusicBack = true;
			}
			if (ProcessProcessing.IsForceMusicBack)
			{
				ProcessProcessing.NotificationCharacterSelectProcess();
				if (!ProcessProcessing.IsLevelTab())
				{
					int num = 0;
					for (int i = 0; i < 2; i++)
					{
						if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
						{
							num++;
						}
					}
					if (num == 2)
					{
						if (PlayerIndex == 0)
						{
							ProcessProcessing.ReCalcLevelSortData(deployList: false);
						}
					}
					else
					{
						ProcessProcessing.ReCalcLevelSortData(deployList: false);
					}
				}
				ProcessProcessing.ReturnRandomIndex();
				musicSelectMonitor.OnStartMusicSelect();
				SoundManager.PlaySE(Cue.SE_SYS_CANCEL, PlayerIndex);
				musicSelectMonitor.OnBackUtageDifficultySelect();
				musicSelectMonitor.ChangeButtonImage(InputManager.ButtonSetting.Button04, 5);
				musicSelectMonitor.SetVisibleButton(isVisible: true, InputManager.ButtonSetting.Button04);
				ProcessProcessing.CallCancelMessage(ProcessProcessing.IsForceMusicBackPlayer);
				ProcessProcessing.DifficultySelectIndex[PlayerIndex] = -1;
				ProcessProcessing.SetTargetRate(PlayerIndex);
				ProcessProcessing.SetInputLockInfo(PlayerIndex, MUSICSELECT_OUT_TIME);
				Next(PlayerIndex, MusicSelectProcess.SubSequence.Music);
				if (ProcessProcessing.IsForceMusicBackConfirm[PlayerIndex])
				{
					musicSelectMonitor.CloseConnectCancelWarning();
				}
				return false;
			}
			if (ProcessProcessing.IsInputLocking(PlayerIndex))
			{
				Timer += GameManager.GetGameMSecAdd();
				musicSelectMonitor.AnimationUpdate(Timer / 100f);
				if (Timer > 100f)
				{
					Timer = 0f;
				}
				return false;
			}
			if (_isLocalMusicBackConfirmFlag != ProcessProcessing.IsForceMusicBackConfirm[PlayerIndex])
			{
				_isLocalMusicBackConfirmFlag = ProcessProcessing.IsForceMusicBackConfirm[PlayerIndex];
				if (_isLocalMusicBackConfirmFlag)
				{
					MechaManager.LedIf[PlayerIndex].SetColor(2, CommonButtonObject.LedColors32(CommonButtonObject.LedColors.Black));
					MechaManager.LedIf[PlayerIndex].SetColor(5, CommonButtonObject.LedColors32(CommonButtonObject.LedColors.Black));
				}
				else
				{
					CheckButton(musicSelectMonitor);
					MechaManager.LedIf[PlayerIndex].SetColor(3, CommonButtonObject.LedColors32(CommonButtonObject.LedColors.Red));
					MechaManager.LedIf[PlayerIndex].SetColor(4, CommonButtonObject.LedColors32(CommonButtonObject.LedColors.Blue));
				}
			}
			if (ProcessProcessing.IsForceMusicBackConfirm[PlayerIndex])
			{
				return false;
			}
			if (InputManager.GetButtonDown(PlayerIndex, InputManager.ButtonSetting.Button04))
			{
				ProcessProcessing.DifficultySelectIndex[PlayerIndex] = (int)difficultyIndex;
				ProcessProcessing.SetInputLockInfo(PlayerIndex, MENU_OUT_TIME);
				HideLongMusicCaution();
				SoundManager.PlaySE(Cue.SE_SYS_FIX, PlayerIndex);
				Next(PlayerIndex, MusicSelectProcess.SubSequence.Menu);
			}
			else if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.E6))
			{
				musicSelectMonitor.ChangeRivalScoreType();
			}
			return false;
		}

		private void CheckLongMusicCaution()
		{
			MusicSelectMonitor[] monitorArray = ProcessProcessing.MonitorArray;
			for (int i = 0; i < monitorArray.Length; i++)
			{
				if (!monitorArray[i].IsActive())
				{
					continue;
				}
				LongMusicCautionController longMusicCautionController = monitorArray[i].GetLongMusicCautionController();
				if (GameManager.IsKaleidxScopeMode)
				{
					longMusicCautionController.SetVisable(visable: false);
					break;
				}
				if (ProcessProcessing.CanPlayMusic())
				{
					MusicSelectProcess.MusicSelectData music = ProcessProcessing.GetMusic(0);
					if (Singleton<DataManager>.Instance.IsLong(music.MusicData.longMusic))
					{
						if (!longMusicCautionController.Visable())
						{
							longMusicCautionController.SetVisable(visable: true);
							longMusicCautionController.PlayAnimation(LongMusicCautionController.AnimState.In);
						}
					}
					else
					{
						longMusicCautionController.SetVisable(visable: false);
					}
				}
				else
				{
					longMusicCautionController.SetVisable(visable: false);
				}
			}
		}

		private void HideLongMusicCaution()
		{
			MusicSelectMonitor[] monitorArray = ProcessProcessing.MonitorArray;
			for (int i = 0; i < monitorArray.Length; i++)
			{
				if (monitorArray[i].IsActive())
				{
					monitorArray[i].GetLongMusicCautionController().SetVisable(visable: false);
				}
			}
		}

		private void CheckButton(MusicSelectMonitor monitor)
		{
		}
	}
}
