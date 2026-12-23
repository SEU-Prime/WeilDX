using System;
using DB;
using IO;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_Partner_000001;
using Manager;
using Manager.MaiStudio;
using Manager.Party.Party;
using Manager.UserDatas;
using Monitor;
using UI;
using UI.DaisyChainList;
using UnityEngine;

namespace Process.SubSequence
{
	public class MenuSelectSequence : SequenceBase
	{
		public Action GameStart;

		private bool _startConfirm;

		private bool isHost;

		private bool _isBackEnable = true;

		private bool _courseFirstFadeIn;

		private int SEQUENCE_MOVE_TIME = 1200;

		private int RECRUIT_DECIDE_TIME = 100;

		public MenuSelectSequence(int index, bool isValidity, IMusicSelectProcessProcessing processing, Action gameStart)
			: base(index, isValidity, processing)
		{
			GameStart = gameStart;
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
			if (IsTrialImpossible())
			{
				ProcessProcessing.TrialPlayIndex = 0;
				ProcessProcessing.CheckTrialInfo();
			}
			_startConfirm = false;
			MusicSelectMonitor musicSelectMonitor = ProcessProcessing.MonitorArray[PlayerIndex];
			musicSelectMonitor.OnStartMenuSelect(ButtonCheck);
			UserOption option = Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).Option;
			musicSelectMonitor.SetSpeed(option.GetNoteSpeed.GetName());
			musicSelectMonitor.SetDetils(option.MirrorMode.GetName(), option.TrackSkip.GetName());
			musicSelectMonitor.SetVisibleButton(isVisible: false, InputManager.ButtonSetting.Button02);
			musicSelectMonitor.SetVisibleButton(isVisible: false, InputManager.ButtonSetting.Button07);
			if (GameManager.IsKaleidxScopeMode)
			{
				if (!Singleton<KaleidxScopeManager>.Instance.IsSpecialMusicTrack() && (!Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Hope) || !Singleton<KaleidxScopeManager>.Instance.IsLastTrack()))
				{
					SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000101, PlayerIndex);
				}
			}
			else
			{
				SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000101, PlayerIndex);
			}
			musicSelectMonitor.SetConnectMember();
			ProcessProcessing.SetInputLockInfo(PlayerIndex, SEQUENCE_MOVE_TIME);
			musicSelectMonitor.SetChallengeBGDiffSeq();
			musicSelectMonitor.SetUtageSelecterBGDiffSeq();
			if (IsExtraInfoView())
			{
				musicSelectMonitor.ActiveGhostData(isActive: true);
			}
			if (ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.GameStart)
			{
				ProcessProcessing.SetTargetRate(PlayerIndex);
			}
			else
			{
				ProcessProcessing.SetTargetRateActive(PlayerIndex, active: false);
			}
			CourseData courseData = Singleton<CourseManager>.Instance.GetCourseData();
			if (courseData != null)
			{
				_isBackEnable = false;
				CourseCardData courseInfo = new CourseCardData(Resources.Load<Sprite>(Singleton<CourseManager>.Instance.GetCourseImage(CourseManager.ImageType.Title)), life: Singleton<CourseManager>.Instance.GetBeforeRestLife(PlayerIndex), courseMode: courseData.courseMode.id, level: MusicLevelID.None, recover: courseData.recover, greatDamage: courseData.greatDamage, goodDamage: courseData.goodDamage, missDamage: courseData.missDamage, achievement: 0, restLife: 0, isPlay: false);
				musicSelectMonitor.SetCourseInfo(courseInfo);
				musicSelectMonitor.ActiveCourseInfo(isActive: true);
				if (!_courseFirstFadeIn)
				{
					_courseFirstFadeIn = true;
					musicSelectMonitor.SetCourseFadeIn(courseData.courseMode.id);
				}
				musicSelectMonitor.UpdateRivalScore();
			}
			musicSelectMonitor.SetActiveRivalData(ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.GameStart && musicSelectMonitor.IsViewRivalScore());
			musicSelectMonitor.SetActiveMissionWindowOpenButton(isActive: false);
			if (musicSelectMonitor.IsOpenMissionWindow())
			{
				musicSelectMonitor.SetMissionWindowAnim("Out");
			}
			UtageUICheck(musicSelectMonitor);
			if (!GameManager.IsKaleidxScopeMode)
			{
				return;
			}
			_isBackEnable = false;
			if (musicSelectMonitor.IsActive())
			{
				KaleidxScopeManager instance = Singleton<KaleidxScopeManager>.Instance;
				KaleidxScopeMessageInfoController kaleidxScopeMessageInfoController = musicSelectMonitor.GetKaleidxScopeMessageInfoController();
				int restLife = instance.GetRestLife(PlayerIndex);
				kaleidxScopeMessageInfoController.SetLife(restLife);
				kaleidxScopeMessageInfoController.ChangeSprite(instance.messageInfoSpriteType);
				kaleidxScopeMessageInfoController.SetNowLifeText();
				kaleidxScopeMessageInfoController.SetPlaySpeed(10000f);
				kaleidxScopeMessageInfoController.PlayAnimation(KaleidxScopeMessageInfoController.AnimState.In);
				if (restLife <= 0)
				{
					ProcessProcessing.IsPreparationCompletes[PlayerIndex] = true;
				}
			}
		}

		public override bool Update()
		{
			if (!base.IsValidity)
			{
				return false;
			}
			if (ProcessProcessing.ConnectMusicAllDecide)
			{
				GameStart();
				ProcessProcessing.SetTargetRateActive(active: false);
			}
			MusicSelectMonitor musicSelectMonitor = ProcessProcessing.MonitorArray[PlayerIndex];
			if (ProcessProcessing.IsForceMusicBack)
			{
				ProcessProcessing.ReturnRandomIndex();
				musicSelectMonitor.OnBackMenuSelect();
				musicSelectMonitor.SetVisibleOptionSummary(isVisible: false);
				ProcessProcessing.CurrentSelectMenu[PlayerIndex] = MusicSelectProcess.MenuType.GameStart;
				musicSelectMonitor.SetVisibleButton(isVisible: true, InputManager.ButtonSetting.Button04);
				musicSelectMonitor.ChangeButtonImage(InputManager.ButtonSetting.Button04, 5);
				musicSelectMonitor.OnStartMusicSelect();
				musicSelectMonitor.ActiveGhostData(isActive: true);
				musicSelectMonitor.ExtraInfoReset();
				musicSelectMonitor.FadeOutTrialInfoView();
				ProcessProcessing.SetInputLockInfo(PlayerIndex, 500f);
				ProcessProcessing.DifficultySelectIndex[PlayerIndex] = -1;
				ProcessProcessing.SetTargetRate(PlayerIndex);
				Next(PlayerIndex, MusicSelectProcess.SubSequence.Music);
				return false;
			}
			if (isHost != Party.Get().IsHost())
			{
				isHost = Party.Get().IsHost();
				if (!ProcessProcessing.IsPreparationCompletes[PlayerIndex])
				{
					ButtonCheck(musicSelectMonitor);
				}
			}
			if (ProcessProcessing.IsInputLocking(PlayerIndex))
			{
				Timer += GameManager.GetGameMSecAdd();
				musicSelectMonitor.AnimationUpdate(Timer / 100f);
				if (Timer > 100f)
				{
					Timer = 0f;
				}
			}
			else if (_startConfirm)
			{
				if (InputManager.GetButtonDown(PlayerIndex, InputManager.ButtonSetting.Button04))
				{
					ProcessProcessing.PrepareFinish = true;
					ProcessProcessing.CloseWindow(PlayerIndex);
					musicSelectMonitor.CloseForceStartWarning();
					musicSelectMonitor.OnGameStartWait();
				}
				else if (InputManager.GetButtonDown(PlayerIndex, InputManager.ButtonSetting.Button05))
				{
					_startConfirm = false;
					ProcessProcessing.CloseWindow(PlayerIndex);
					musicSelectMonitor.CloseForceStartWarning();
					ProcessProcessing.IsPreparationCompletes[PlayerIndex] = false;
					MechaManager.LedIf[PlayerIndex].SetColor(2, CommonButtonObject.LedColors32(CommonButtonObject.LedColors.White));
					MechaManager.LedIf[PlayerIndex].SetColor(5, CommonButtonObject.LedColors32(CommonButtonObject.LedColors.White));
					MechaManager.LedIf[PlayerIndex].SetColor(3, CommonButtonObject.LedColors32(CommonButtonObject.LedColors.Red));
					MechaManager.LedIf[PlayerIndex].SetColor(4, CommonButtonObject.LedColors32(CommonButtonObject.LedColors.Blue));
				}
			}
			else
			{
				if (ProcessProcessing.IsPreparationCompletes[PlayerIndex])
				{
					return false;
				}
				if (InputManager.GetButtonDown(PlayerIndex, InputManager.ButtonSetting.Button04))
				{
					switch (ProcessProcessing.CurrentSelectMenu[PlayerIndex])
					{
					case MusicSelectProcess.MenuType.Matching:
						if (IsMatchingEnable() && !Party.Get().IsHost() && !Party.Get().IsClient())
						{
							ProcessProcessing.RecruitActive = true;
							musicSelectMonitor.SetConnectMember();
							ProcessProcessing.SetInputLockInfo(PlayerIndex, RECRUIT_DECIDE_TIME);
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, PlayerIndex);
						}
						break;
					case MusicSelectProcess.MenuType.GameStart:
						if (Singleton<UserDataManager>.Instance.GetUserData(0L).IsEntry && Singleton<UserDataManager>.Instance.GetUserData(1L).IsEntry)
						{
							ProcessProcessing.IsPreparationCompletes[PlayerIndex] = true;
							if (ProcessProcessing.IsPreparationCompletes[0] && ProcessProcessing.IsPreparationCompletes[1])
							{
								if (ProcessProcessing.IsClientFinishSetting())
								{
									ProcessProcessing.PrepareFinish = true;
									musicSelectMonitor.OnGameStartWait();
									break;
								}
								_startConfirm = true;
								MechaManager.LedIf[PlayerIndex].SetColor(2, CommonButtonObject.LedColors32(CommonButtonObject.LedColors.Black));
								MechaManager.LedIf[PlayerIndex].SetColor(5, CommonButtonObject.LedColors32(CommonButtonObject.LedColors.Black));
								musicSelectMonitor.SetForceStartWarning();
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_INFO_ATTENTION, PlayerIndex);
								ProcessProcessing.CallMessage(PlayerIndex, WindowMessageID.MusicSelectConfirmTrackStart);
							}
							else
							{
								ProcessProcessing.CallWaitMessage(PlayerIndex);
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, PlayerIndex);
								musicSelectMonitor.OnGameStartWait();
							}
						}
						else
						{
							ProcessProcessing.IsPreparationCompletes[PlayerIndex] = true;
							if (ProcessProcessing.IsClientFinishSetting())
							{
								ProcessProcessing.PrepareFinish = true;
								musicSelectMonitor.OnGameStartWait();
								break;
							}
							_startConfirm = true;
							musicSelectMonitor.SetForceStartWarning();
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_INFO_ATTENTION, PlayerIndex);
							ProcessProcessing.CallMessage(PlayerIndex, WindowMessageID.MusicSelectConfirmTrackStart);
						}
						break;
					case MusicSelectProcess.MenuType.Option:
						if (Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).Option.OptionKind == OptionKindID.Custom)
						{
							Next(PlayerIndex, MusicSelectProcess.SubSequence.Option);
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, PlayerIndex);
							ProcessProcessing.SetInputLockInfo(PlayerIndex, SEQUENCE_MOVE_TIME);
						}
						break;
					}
				}
				else if (InputManager.GetButtonDown(PlayerIndex, InputManager.ButtonSetting.Button05) && !GameManager.IsCourseMode && !GameManager.IsKaleidxScopeMode)
				{
					musicSelectMonitor.OnBackMenuSelect();
					musicSelectMonitor.SetVisibleOptionSummary(isVisible: false);
					musicSelectMonitor.FadeOutTrialInfoView();
					ProcessProcessing.CurrentSelectMenu[PlayerIndex] = MusicSelectProcess.MenuType.GameStart;
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CANCEL, PlayerIndex);
					musicSelectMonitor.SetVisibleButton(isVisible: true, InputManager.ButtonSetting.Button04);
					ProcessProcessing.SetInputLockInfo(PlayerIndex, SEQUENCE_MOVE_TIME);
					if (ProcessProcessing.IsUtageMusicFolder())
					{
						Next(PlayerIndex, MusicSelectProcess.SubSequence.UtageDifficulty);
					}
					else
					{
						Next(PlayerIndex, MusicSelectProcess.SubSequence.Difficulty);
					}
				}
				else if (InputManager.GetButtonDown(PlayerIndex, InputManager.ButtonSetting.Button03) || InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.A3))
				{
					if (ProcessProcessing.CurrentSelectMenu[PlayerIndex] + 1 < MusicSelectProcess.MenuType.Max)
					{
						ProcessProcessing.CurrentSelectMenu[PlayerIndex]++;
						musicSelectMonitor.ScrollLeft();
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, PlayerIndex);
						ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
						ButtonCheck(musicSelectMonitor);
						VoiceCheck();
						UtageUICheck(musicSelectMonitor);
						KaleidxScopeUICheck(musicSelectMonitor);
						CheckLongMusicCaution(musicSelectMonitor);
					}
					musicSelectMonitor.SetActiveRivalData(ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.GameStart && musicSelectMonitor.IsViewRivalScore());
					if (IsExtraInfoView())
					{
						musicSelectMonitor.ActiveGhostData(ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.GameStart);
					}
					if (ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.GameStart)
					{
						ProcessProcessing.SetTargetRate(PlayerIndex);
					}
					else
					{
						ProcessProcessing.SetTargetRateActive(PlayerIndex, active: false);
					}
					if (GameManager.IsCourseMode)
					{
						musicSelectMonitor.ActiveCourseInfo(ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.GameStart);
					}
					else
					{
						_ = GameManager.IsKaleidxScopeMode;
					}
					if (IsTrialView())
					{
						musicSelectMonitor.FadeInTrialInfoView();
					}
					else
					{
						musicSelectMonitor.FadeOutTrialInfoView();
					}
				}
				else if (InputManager.GetButtonDown(PlayerIndex, InputManager.ButtonSetting.Button06) || InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.A6))
				{
					if (ProcessProcessing.CurrentSelectMenu[PlayerIndex] - 1 >= MusicSelectProcess.MenuType.Matching)
					{
						ProcessProcessing.CurrentSelectMenu[PlayerIndex]--;
						musicSelectMonitor.ScrollRight();
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, PlayerIndex);
						ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
						ButtonCheck(musicSelectMonitor);
						VoiceCheck();
						UtageUICheck(musicSelectMonitor);
						KaleidxScopeUICheck(musicSelectMonitor);
						CheckLongMusicCaution(musicSelectMonitor);
					}
					musicSelectMonitor.SetActiveRivalData(ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.GameStart && musicSelectMonitor.IsViewRivalScore());
					if (IsExtraInfoView())
					{
						musicSelectMonitor.ActiveGhostData(ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.GameStart);
					}
					if (ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.GameStart)
					{
						ProcessProcessing.SetTargetRate(PlayerIndex);
					}
					else
					{
						ProcessProcessing.SetTargetRateActive(PlayerIndex, active: false);
					}
					if (GameManager.IsCourseMode)
					{
						musicSelectMonitor.ActiveCourseInfo(ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.GameStart);
					}
					if (IsTrialView())
					{
						musicSelectMonitor.FadeInTrialInfoView();
					}
					else
					{
						musicSelectMonitor.FadeOutTrialInfoView();
					}
				}
				else if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.E6))
				{
					musicSelectMonitor.ChangeRivalScoreType();
				}
				else
				{
					switch (ProcessProcessing.CurrentSelectMenu[PlayerIndex])
					{
					case MusicSelectProcess.MenuType.TrialPlay:
					{
						if (IsTrialImpossible())
						{
							break;
						}
						bool flag = false;
						Direction direction = Direction.Left;
						if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.B4))
						{
							if (ProcessProcessing.TrialPlayIndex < 2)
							{
								direction = Direction.Right;
								ProcessProcessing.TrialPlayIndex++;
								flag = true;
							}
							musicSelectMonitor.PressedTouchPanel(InputManager.TouchPanelArea.B4);
						}
						else if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.B5))
						{
							if (ProcessProcessing.TrialPlayIndex > 0)
							{
								direction = Direction.Left;
								ProcessProcessing.TrialPlayIndex--;
								flag = true;
							}
							musicSelectMonitor.PressedTouchPanel(InputManager.TouchPanelArea.B5);
						}
						if (flag)
						{
							bool flag2 = ProcessProcessing.TrialPlayIndex > 0;
							bool flag3 = ProcessProcessing.TrialPlayIndex < 2;
							musicSelectMonitor.SetTrialData(ProcessProcessing.TrialPlayIndex, flag2, flag3);
							bool toOut = !flag2 || !flag3;
							musicSelectMonitor.PressedTrialButton(direction, toOut);
							ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, PlayerIndex);
							ProcessProcessing.CheckTrialInfo();
							if (Party.Get().IsHost() || Party.Get().IsClient())
							{
								ProcessProcessing.ChangeUserInfo();
							}
						}
						break;
					}
					case MusicSelectProcess.MenuType.Option:
						if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.B4))
						{
							UserOption option = Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).Option;
							if (option.OptionKind + 1 < OptionKindID.End)
							{
								option.OptionKind++;
								musicSelectMonitor.ChangeOptionCard(option.OptionKind);
								musicSelectMonitor.SetSpeed(option.GetNoteSpeed.GetName());
								musicSelectMonitor.SetDetils(option.MirrorMode.GetName(), option.TrackSkip.GetName());
								if (option.OptionKind == OptionKindID.Custom)
								{
									musicSelectMonitor.SetOptionSummary(option);
									musicSelectMonitor.ChangeButtonImage(InputManager.ButtonSetting.Button04, 13);
									musicSelectMonitor.SetVisibleButton(isVisible: true, InputManager.ButtonSetting.Button04);
									VoiceCheck();
									musicSelectMonitor.SetVisibleOptionSummary(isVisible: true);
								}
								ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, PlayerIndex);
								musicSelectMonitor.PressedTouchPanel(InputManager.TouchPanelArea.B4);
							}
							musicSelectMonitor.UpdateActiveSuggestOption();
						}
						else
						{
							if (!InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.B5))
							{
								break;
							}
							UserOption option2 = Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).Option;
							if (option2.OptionKind - 1 >= OptionKindID.Basic)
							{
								Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).Option.OptionKind--;
								musicSelectMonitor.SetSpeed(option2.GetNoteSpeed.GetName());
								musicSelectMonitor.SetDetils(option2.MirrorMode.GetName(), option2.TrackSkip.GetName());
								musicSelectMonitor.ChangeOptionCard(option2.OptionKind);
								if (option2.OptionKind <= OptionKindID.Expert)
								{
									musicSelectMonitor.SetVisibleButton(isVisible: false, InputManager.ButtonSetting.Button04);
									musicSelectMonitor.SetVisibleOptionSummary(isVisible: false);
								}
								ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, PlayerIndex);
								musicSelectMonitor.PressedTouchPanel(InputManager.TouchPanelArea.B5);
							}
							musicSelectMonitor.UpdateActiveSuggestOption();
						}
						break;
					case MusicSelectProcess.MenuType.Volume:
						if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.B4) || InputManager.GetTouchPanelAreaLongPush(PlayerIndex, InputManager.TouchPanelArea.B4, 200L))
						{
							OptionHeadphonevolumeID headPhoneVolume = Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).Option.HeadPhoneVolume;
							if (headPhoneVolume + 1 < OptionHeadphonevolumeID.End)
							{
								headPhoneVolume++;
								musicSelectMonitor.SetVolume(headPhoneVolume, headPhoneVolume.GetValue());
								SoundManager.SetHeadPhoneVolume(PlayerIndex, headPhoneVolume.GetValue());
								Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).Option.HeadPhoneVolume = headPhoneVolume;
								ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, PlayerIndex);
								musicSelectMonitor.PressedTouchPanel(InputManager.TouchPanelArea.B4);
							}
						}
						else if (InputManager.GetTouchPanelAreaDown(PlayerIndex, InputManager.TouchPanelArea.B5) || InputManager.GetTouchPanelAreaLongPush(PlayerIndex, InputManager.TouchPanelArea.B5, 200L))
						{
							OptionHeadphonevolumeID headPhoneVolume2 = Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).Option.HeadPhoneVolume;
							if (headPhoneVolume2 - 1 >= OptionHeadphonevolumeID.Vol1)
							{
								headPhoneVolume2--;
								musicSelectMonitor.SetVolume(headPhoneVolume2, headPhoneVolume2.GetValue());
								SoundManager.SetHeadPhoneVolume(PlayerIndex, headPhoneVolume2.GetValue());
								Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).Option.HeadPhoneVolume = headPhoneVolume2;
								ProcessProcessing.SetInputLockInfo(PlayerIndex, 100f);
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, PlayerIndex);
								musicSelectMonitor.PressedTouchPanel(InputManager.TouchPanelArea.B5);
							}
						}
						break;
					}
				}
			}
			return false;
		}

		private void ButtonCheck(MusicSelectMonitor monitor)
		{
			if (GameManager.IsKaleidxScopeMode && Singleton<KaleidxScopeManager>.Instance.GetRestLife(PlayerIndex) <= 0)
			{
				monitor.OnGameStartWait();
				ProcessProcessing.CallWaitMessage(PlayerIndex);
				return;
			}
			monitor.SetVisibleButton(_isBackEnable, InputManager.ButtonSetting.Button05);
			monitor.SetVisibleButton(ProcessProcessing.CurrentSelectMenu[PlayerIndex] != MusicSelectProcess.MenuType.Matching, InputManager.ButtonSetting.Button06);
			monitor.SetVisibleButton(ProcessProcessing.CurrentSelectMenu[PlayerIndex] != MusicSelectProcess.MenuType.Volume, InputManager.ButtonSetting.Button03);
			switch (ProcessProcessing.CurrentSelectMenu[PlayerIndex])
			{
			case MusicSelectProcess.MenuType.Matching:
				if (IsMatchingEnable())
				{
					monitor.ChangeButtonImage(InputManager.ButtonSetting.Button04, 2);
				}
				monitor.SetVisibleButton(IsMatchingEnable(), InputManager.ButtonSetting.Button04);
				break;
			case MusicSelectProcess.MenuType.TrialPlay:
				monitor.SetVisibleButton(isVisible: false, InputManager.ButtonSetting.Button04);
				break;
			case MusicSelectProcess.MenuType.GameStart:
				monitor.ChangeButtonImage(InputManager.ButtonSetting.Button04, 14);
				monitor.SetVisibleButton(isVisible: true, InputManager.ButtonSetting.Button04);
				monitor.SetVisibleOptionSummary(isVisible: false);
				break;
			case MusicSelectProcess.MenuType.Option:
			{
				monitor.SetVisibleOptionSummary(Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).Option.OptionKind == OptionKindID.Custom);
				bool flag = Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).Option.OptionKind == OptionKindID.Custom;
				if (flag)
				{
					monitor.ChangeButtonImage(InputManager.ButtonSetting.Button04, 13);
				}
				monitor.SetVisibleButton(flag, InputManager.ButtonSetting.Button04);
				break;
			}
			case MusicSelectProcess.MenuType.Volume:
				monitor.SetVisibleOptionSummary(isVisible: false);
				monitor.SetVisibleButton(isVisible: false, InputManager.ButtonSetting.Button04);
				break;
			}
		}

		private void VoiceCheck()
		{
			switch (ProcessProcessing.CurrentSelectMenu[PlayerIndex])
			{
			case MusicSelectProcess.MenuType.Matching:
				IsMatchingEnable();
				break;
			case MusicSelectProcess.MenuType.GameStart:
				if (GameManager.IsKaleidxScopeMode)
				{
					if (!Singleton<KaleidxScopeManager>.Instance.IsSpecialMusicTrack() && (!Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Hope) || !Singleton<KaleidxScopeManager>.Instance.IsLastTrack()))
					{
						SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000101, PlayerIndex);
					}
				}
				else
				{
					SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000101, PlayerIndex);
				}
				break;
			case MusicSelectProcess.MenuType.TrialPlay:
			case MusicSelectProcess.MenuType.Option:
			case MusicSelectProcess.MenuType.Volume:
				break;
			}
		}

		private void UtageUICheck(MusicSelectMonitor monitor)
		{
			if (ProcessProcessing.IsUtageMusicFolder() && ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.GameStart)
			{
				MusicData musicData = ProcessProcessing.GetMusic(0).MusicData;
				monitor.ShowUtageCommentView();
				monitor.ResetUtageCommentPosition();
				monitor.ShowUtageFixedOption(musicData.fixedOptions);
			}
			else
			{
				monitor.HideUtageCommentView();
				monitor.HideUtageFixedOption();
			}
		}

		private void KaleidxScopeUICheck(MusicSelectMonitor monitor)
		{
			KaleidxScopeMessageInfoController kaleidxScopeMessageInfoController = monitor.GetKaleidxScopeMessageInfoController();
			if (GameManager.IsKaleidxScopeMode && ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.GameStart)
			{
				kaleidxScopeMessageInfoController.gameObject.SetActive(value: true);
				kaleidxScopeMessageInfoController.PlayAnimation(KaleidxScopeMessageInfoController.AnimState.In);
			}
			else
			{
				kaleidxScopeMessageInfoController.gameObject.SetActive(value: false);
			}
		}

		private void CheckLongMusicCaution(MusicSelectMonitor monitor)
		{
			LongMusicCautionController longMusicCautionController = monitor.GetLongMusicCautionController();
			if (GameManager.IsKaleidxScopeMode)
			{
				longMusicCautionController.SetVisable(visable: false);
				return;
			}
			switch (ProcessProcessing.CurrentSelectMenu[PlayerIndex])
			{
			case MusicSelectProcess.MenuType.Matching:
			case MusicSelectProcess.MenuType.TrialPlay:
			case MusicSelectProcess.MenuType.Option:
			case MusicSelectProcess.MenuType.Volume:
				longMusicCautionController.SetVisable(visable: false);
				break;
			case MusicSelectProcess.MenuType.GameStart:
			{
				MusicSelectProcess.MusicSelectData music = ProcessProcessing.GetMusic(0);
				if (Singleton<DataManager>.Instance.IsLong(music.MusicData.longMusic))
				{
					longMusicCautionController.SetVisable(visable: true);
					longMusicCautionController.PlayAnimation(LongMusicCautionController.AnimState.In);
				}
				break;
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

		private bool IsMatchingEnable()
		{
			if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.MachineGroupID != MachineGroupID.OFF && !Party.Get().IsHost() && !Party.Get().IsClient() && !GameManager.IsFreedomMode && !GameManager.IsCourseMode && !GameManager.IsKaleidxScopeMode && !ProcessProcessing.IsGhostFolder(0) && !ProcessProcessing.IsChallengeFolder())
			{
				return !ProcessProcessing.IsUtageMusicFolder();
			}
			return false;
		}

		private bool IsExtraInfoView()
		{
			if ((ProcessProcessing.IsGhostFolder(0) && !Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).IsGuest()) || ProcessProcessing.IsChallengeFolder() || ProcessProcessing.IsTournamentFolder())
			{
				return true;
			}
			return false;
		}

		private bool IsTrialView()
		{
			if (IsTrialImpossible())
			{
				return false;
			}
			if (ProcessProcessing.CurrentSelectMenu[PlayerIndex] == MusicSelectProcess.MenuType.TrialPlay)
			{
				return true;
			}
			return false;
		}

		private bool IsTrialImpossible()
		{
			bool flag = Singleton<UserDataManager>.Instance.GetUserData(0L).IsEntry && Singleton<UserDataManager>.Instance.GetUserData(1L).IsEntry;
			bool flag2 = Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).IsGuest();
			bool flag3 = Singleton<UserDataManager>.Instance.GetUserData(PlayerIndex).IsPlayedTrialToday();
			bool flag4 = ProcessProcessing.IsUtageMusicFolder();
			return GameManager.IsEventMode || flag || flag2 || GameManager.IsCourseMode || GameManager.IsFreedomMode || GameManager.IsKaleidxScopeMode || flag3 || flag4;
		}

		public int GetCurrentCharactorListMax()
		{
			return 0;
		}

		public int GetCurrentCharactorIndex()
		{
			return 0;
		}
	}
}
