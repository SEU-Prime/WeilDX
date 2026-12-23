using System;
using System.Collections;
using System.IO;
using DB;
using Datas.DebugData;
using IO;
using MAI2;
using MAI2.Util;
using MAI2System;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Mecha;
using Monitor;
using Net.VO.Mai2;
using UI.DaisyChainList;
using UnityEngine;

namespace Process
{
	public class PhotoEditProcess : ProcessBase, IPhotoEditProcess
	{
		private enum EditSequence
		{
			Initialize,
			Staging,
			ReleaseWait,
			Release,
			End
		}

		private enum SubSequence
		{
			Init,
			FirstInfoInit,
			FirstInformation,
			Staging,
			Update,
			TimerWait,
			Release
		}

		public enum SelectMode
		{
			Unregistered,
			MainMenu,
			CustomEdit,
			ZoomPreview,
			Confirmation,
			UploadWait,
			Complete
		}

		private const int SinglePhotoShiftPosition = 160;

		private const string CustomTitlePath = "Process/PhotoEdit/Sprites/Txt_Option/";

		private EditSequence _sequence;

		private SelectMode[] _selectModes;

		private PhotoEditMonitor[] _monitors;

		private float _timer;

		private float[] _userTimer;

		private bool[] _isShowSkipButton;

		private bool[] _isUploadeds;

		private int[,] _settingSelectValues;

		private PhotoeditSettingID[] _currentSettingIndexs;

		private PhotoeditStampID[] _currentStampIndex;

		private int[] _undoStampPosIndex;

		private int[] _undoCurrentStampIndex;

		private MusicData[] _musicDatas;

		private Notes[,] _notesDatas;

		private UserData[] _userDatas;

		private Texture2D[,] _textureBuffers;

		private Rect[,][] _faceDetections;

		private UserScore[,] _userScores;

		private GameScoreList[,] _gameScoreLists;

		private uint _trackCount;

		private SubSequence[] _subSequences;

		private int[,] _difficulties;

		private int[] _currentTrackNumbers;

		private int[] _currentPhotoIndexs;

		private bool[] _isShowPhots;

		private bool[] _isRegisterMessage;

		private bool _isSinglePlay;

		private Coroutine _writeCoroutine;

		private Sprite[] _customTitleSprites;

		private UserNewItemListDLProcess _uploader;

		private float _newItemAPITimer;

		private bool _isViewWaitWindow;

		public PhotoEditProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/PhotoEdit/PhotoEditProcess");
			_monitors = new PhotoEditMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<PhotoEditMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<PhotoEditMonitor>()
			};
			_currentSettingIndexs = new PhotoeditSettingID[_monitors.Length];
			_selectModes = new SelectMode[_monitors.Length];
			_subSequences = new SubSequence[2];
			_currentTrackNumbers = new int[_monitors.Length];
			_currentPhotoIndexs = new int[_monitors.Length];
			_currentStampIndex = new PhotoeditStampID[_monitors.Length];
			_undoStampPosIndex = new int[_monitors.Length];
			_undoCurrentStampIndex = new int[_monitors.Length];
			_isShowPhots = new bool[_monitors.Length];
			_isShowSkipButton = new bool[_monitors.Length];
			_isUploadeds = new bool[2];
			_isRegisterMessage = new bool[_monitors.Length];
			_userTimer = new float[2];
			_settingSelectValues = new int[_monitors.Length, PhotoeditSettingID.End.GetEnd()];
			if (GameManager.IsCourseMode)
			{
				_trackCount = (uint)Singleton<GamePlayManager>.Instance.GetScoreListCount();
			}
			else if (GameManager.IsKaleidxScopeMode)
			{
				_trackCount = (uint)Singleton<GamePlayManager>.Instance.GetScoreListCount();
				if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Boss) && _trackCount >= 3)
				{
					Singleton<GamePlayManager>.Instance.RemoveScoreList(2);
					_trackCount = (uint)Singleton<GamePlayManager>.Instance.GetScoreListCount();
					for (int i = 0; i < 2; i++)
					{
						UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
						if (!userData.IsEntry)
						{
							continue;
						}
						Manager.UserDatas.UserKaleidxScope userKaleidxScope = Singleton<KaleidxScopeManager>.Instance.GetValidKaleidxScopeList(userData).Find((Manager.UserDatas.UserKaleidxScope a) => a.gateId == Singleton<KaleidxScopeManager>.Instance.gateId);
						if (userKaleidxScope == null || Singleton<KaleidxScopeManager>.Instance.IsEntryBanUser())
						{
							continue;
						}
						userKaleidxScope.lastPlayDate = TimeManager.GetNowDateString();
						if (userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound)
						{
							uint num = 0u;
							int num2 = 0;
							int totalRestLife = Singleton<KaleidxScopeManager>.Instance.restLifeList[i];
							for (int j = 0; j < _trackCount; j++)
							{
								num += Singleton<GamePlayManager>.Instance.GetAchivement(i, j);
								num2 += (int)Singleton<GamePlayManager>.Instance.GetDeluxeScore(i, j);
							}
							bool isClear = userKaleidxScope.isClear;
							bool flag = Singleton<KaleidxScopeManager>.Instance.IsLoseEventWatched(i);
							bool flag2 = userKaleidxScope.totalAchievement < num;
							bool flag3 = false;
							if (!isClear && flag)
							{
								flag3 = true;
							}
							else if (flag && flag2)
							{
								flag3 = true;
							}
							else if (!isClear && !flag && flag2)
							{
								flag3 = true;
							}
							if (flag3)
							{
								userKaleidxScope.totalAchievement = (int)num;
								userKaleidxScope.totalDeluxscore = num2;
								userKaleidxScope.totalRestLife = totalRestLife;
							}
							if (userKaleidxScope.bestAchievement < num)
							{
								userKaleidxScope.bestAchievement = (int)num;
								userKaleidxScope.bestAchievementDate = TimeManager.GetNowDateString();
							}
							if (userKaleidxScope.bestDeluxscore < num2)
							{
								userKaleidxScope.bestDeluxscore = num2;
								userKaleidxScope.bestDeluxscoreDate = TimeManager.GetNowDateString();
							}
							userKaleidxScope.playCount++;
							if (!isClear && flag)
							{
								userKaleidxScope.isClear = true;
								userKaleidxScope.clearDate = TimeManager.GetNowDateString();
							}
						}
					}
				}
			}
			else
			{
				_trackCount = GameManager.GetMaxTrackCount();
			}
			_difficulties = new int[_monitors.Length, _trackCount];
			_gameScoreLists = new GameScoreList[_monitors.Length, _trackCount];
			_userScores = new UserScore[_monitors.Length, _trackCount];
			_userDatas = new UserData[_monitors.Length];
			_musicDatas = new MusicData[_trackCount];
			_notesDatas = new Notes[_monitors.Length, _trackCount];
			_textureBuffers = new Texture2D[_trackCount, 1];
			_faceDetections = new Rect[_trackCount, 1][];
			int num3 = 4;
			PhotoeditSettingID photoeditSettingID = PhotoeditSettingID.Layout;
			_customTitleSprites = new Sprite[num3];
			for (int k = 0; k < num3; k++)
			{
				_customTitleSprites[k] = Resources.Load<Sprite>(System.IO.Path.Combine("Process/PhotoEdit/Sprites/Txt_Option/", "UI_TTR_Option_" + photoeditSettingID++.GetEnumName()));
			}
			_isSinglePlay = false;
			for (int l = 0; l < _monitors.Length; l++)
			{
				MechaManager.LedIf[l].SetColorMultiFet(Bd15070_4IF.BodyBrightOutGame);
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50015, l));
				_currentTrackNumbers[l] = 0;
				_currentPhotoIndexs[l] = 0;
				_undoStampPosIndex[l] = 0;
				_undoCurrentStampIndex[l] = 0;
				_currentSettingIndexs[l] = PhotoeditSettingID.Layout;
				_isShowPhots[l] = true;
				_selectModes[l] = SelectMode.MainMenu;
				for (int m = 0; m < PhotoeditSettingID.End.GetEnd(); m++)
				{
					if (m == 0)
					{
						if (Singleton<UserDataManager>.Instance.IsSingleUser())
						{
							if (GameManager.IsPhotoAgree)
							{
								_settingSelectValues[l, m] = 0;
							}
							else
							{
								_settingSelectValues[l, m] = 1;
							}
						}
						else
						{
							_settingSelectValues[l, m] = 2;
						}
					}
					else
					{
						_settingSelectValues[l, m] = 0;
					}
				}
				_userDatas[l] = Singleton<UserDataManager>.Instance.GetUserData(l);
				bool isEntry = _userDatas[l].IsEntry;
				_monitors[l].Initialize(l, isEntry);
				_monitors[l].AdvancedInitialize(this, Singleton<OperationManager>.Instance.ShopData.ShopNickName, MAI2.DateTime.Now.ToShortDateString(), (PhotoeditLayoutID)_settingSelectValues[l, 0]);
				if (!isEntry)
				{
					_isSinglePlay = true;
					_selectModes[l] = SelectMode.UploadWait;
					continue;
				}
				if (!_userDatas[l].IsGuest() && !_userDatas[l].Detail.ContentBit.IsFlagOn(ContentBitID.FirstTotalResult))
				{
					_subSequences[l] = SubSequence.FirstInfoInit;
					Singleton<UserDataManager>.Instance.GetUserData(l).Detail.ContentBit.SetFlag(ContentBitID.FirstTotalResult, flag: true);
				}
				_isRegisterMessage[l] = _userDatas[l].Detail.IsNetMember != 0;
				DebugGameScoreList debugGameScore = Singleton<GamePlayManager>.Instance.GetDebugGameScore(l);
				if (debugGameScore == null)
				{
					for (int n = 0; n < _trackCount; n++)
					{
						_gameScoreLists[l, n] = Singleton<GamePlayManager>.Instance.GetGameScore(l, n);
						_musicDatas[n] = Singleton<DataManager>.Instance.GetMusic(_gameScoreLists[l, n].SessionInfo.musicId);
						_notesDatas[l, n] = _gameScoreLists[l, n].SessionInfo.notesData;
						_difficulties[l, n] = _gameScoreLists[l, n].SessionInfo.difficulty;
						_userScores[l, n] = new UserScore(_musicDatas[n].GetID())
						{
							achivement = Singleton<GamePlayManager>.Instance.GetAchivement(l, n),
							combo = Singleton<GamePlayManager>.Instance.GetComboType(l, n),
							sync = Singleton<GamePlayManager>.Instance.GetSyncType(l, n),
							deluxscore = Singleton<GamePlayManager>.Instance.GetDeluxeScore(l, n),
							scoreRank = Singleton<GamePlayManager>.Instance.GetClearRank(l, _musicDatas[n].utagePlayStyle == UtagePlayStyle.DoublePlayerScore, n)
						};
						_currentStampIndex[l] = PhotoeditStampID.Stamp00;
					}
				}
				else
				{
					for (int num4 = 0; num4 < _trackCount; num4++)
					{
						_gameScoreLists[l, num4] = debugGameScore.GetGameScoreList(l, num4);
						_musicDatas[num4] = Singleton<DataManager>.Instance.GetMusic(debugGameScore.GameScoreData[num4].Score.id);
						DebugGameScoreListData debugGameScoreListData = debugGameScore.GameScoreData[num4];
						_difficulties[l, num4] = (int)debugGameScoreListData.Difficulty;
						_notesDatas[l, num4] = Singleton<DataManager>.Instance.GetMusic(debugGameScoreListData.Score.id).notesData[_difficulties[l, num4]];
						_userScores[l, num4] = debugGameScore.GameScoreData[num4].Score;
						_currentStampIndex[l] = PhotoeditStampID.Stamp00;
					}
				}
				_monitors[l].SetPhotoData(LoadPhotoData(0, 0), (l == 0) ? (-160) : 160);
				int num5 = ((_currentTrackNumbers[l] - 1 < 0) ? ((int)(_trackCount - 1)) : (_currentTrackNumbers[l] - 1));
				int num6 = ((_currentTrackNumbers[l] + 1 < (int)_trackCount) ? (_currentTrackNumbers[l] + 1) : 0);
				_monitors[l].SetTrackNumber(num5 + 1, _currentTrackNumbers[l] + 1, num6 + 1, _currentPhotoIndexs[l] + 1, WebCamManager.GetTakePictureNum(_currentTrackNumbers[l]));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50003, l, 1));
			}
			for (int num7 = 0; num7 < _monitors.Length; num7++)
			{
				if (_userDatas[num7].IsEntry)
				{
					FirstSetData(num7);
					SetViewData(num7, 0, jacketImmediate: true);
				}
			}
			container.processManager.PrepareTimer(60, 0, isEntry: false, OnTimeUp);
			NetworkInitialize();
			if (!_isSinglePlay)
			{
				container.processManager.SetCompleteOneSide(OnTimerComplete);
			}
			container.processManager.NotificationFadeIn();
		}

		private void NetworkInitialize()
		{
			_uploader = new UserNewItemListDLProcess(container);
			container.processManager.AddProcess(_uploader, 50);
			_newItemAPITimer = 0f;
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_sequence)
			{
			case EditSequence.Initialize:
			{
				_timer += GameManager.GetGameMSecAdd();
				_sequence = EditSequence.Staging;
				for (int l = 0; l < _monitors.Length; l++)
				{
					if (Singleton<UserDataManager>.Instance.GetUserData(l).IsEntry)
					{
						container.processManager.IsTimeCounting(l, isTimeCount: false);
						container.processManager.SetVisibleTimer(l, isVisible: false);
						_subSequences[l] = SubSequence.Staging;
						CheckButton(l);
						_monitors[l].Play();
						_monitors[l].SetMonitorTimer(30);
					}
				}
				_timer = 0f;
				break;
			}
			case EditSequence.Staging:
			{
				for (int m = 0; m < _monitors.Length; m++)
				{
					switch (_subSequences[m])
					{
					case SubSequence.FirstInfoInit:
						_subSequences[m] = SubSequence.Staging;
						break;
					case SubSequence.FirstInformation:
						_subSequences[m] = SubSequence.Staging;
						break;
					case SubSequence.Staging:
						UpdateStaging(m);
						break;
					case SubSequence.Update:
						if (!_monitors[m]._isCallLoopAnim && _monitors[m].isTimerZero())
						{
							_monitors[m].PlayLoopAnim();
							_monitors[m]._isCallLoopAnim = true;
							_monitors[m].SetMonitorTimer(60);
						}
						break;
					}
				}
				break;
			}
			case EditSequence.ReleaseWait:
				if (!_isViewWaitWindow)
				{
					_newItemAPITimer += Time.deltaTime;
					if (_newItemAPITimer > 5f)
					{
						_isViewWaitWindow = true;
						_newItemAPITimer = 0f;
						for (int k = 0; k < _monitors.Length; k++)
						{
							if (_userDatas[k].IsEntry)
							{
								container.processManager.EnqueueMessage(k, WindowMessageID.PlayPreparationWait);
							}
						}
					}
				}
				if (_uploader.IsDone)
				{
					_sequence = EditSequence.Release;
				}
				else if (_uploader.IsError)
				{
					_sequence = EditSequence.Release;
				}
				break;
			case EditSequence.Release:
			{
				bool flag = false;
				for (int i = 0; i < _monitors.Length; i++)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
					foreach (Manager.UserDatas.UserItem newItem in userData.NewItemList)
					{
						Singleton<DataManager>.Instance.ConvertPresentID2Item(newItem.itemId, out var _, out var itemType);
						if (itemType == ItemKind.KaleidxScopeKey)
						{
							flag = true;
							break;
						}
					}
					foreach (Manager.UserDatas.UserItem present in userData.PresentList)
					{
						if (present.stock != 0 && present.isValid)
						{
							Singleton<DataManager>.Instance.ConvertPresentID2Item(present.itemId, out var _, out var itemType2);
							if (itemType2 == ItemKind.KaleidxScopeKey)
							{
								flag = true;
								break;
							}
						}
					}
				}
				if (GameManager.IsEventMode)
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new DataSaveProcess(container)), 50);
				}
				else if (flag)
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new KaleidxScopeUnlockKeyProcess(container)), 50);
				}
				else
				{
					container.processManager.AddProcess(new FadeProcess(container, this, new UnlockMusicProcess(container)), 50);
				}
				_uploader?.Kill();
				for (int j = 0; j < _monitors.Length; j++)
				{
					_subSequences[j] = SubSequence.Release;
					container.processManager.CloseWindow(j);
				}
				_sequence = EditSequence.End;
				break;
			}
			}
			PhotoEditMonitor[] monitors = _monitors;
			for (int n = 0; n < monitors.Length; n++)
			{
				monitors[n].ViewUpdate();
			}
		}

		protected override void UpdateInput(int monitorId)
		{
			if (_sequence != EditSequence.Staging)
			{
				return;
			}
			if (_subSequences[monitorId] != SubSequence.Update)
			{
				if (_subSequences[monitorId] == SubSequence.FirstInformation)
				{
					InputFirstInformation(monitorId);
				}
				return;
			}
			switch (_selectModes[monitorId])
			{
			case SelectMode.MainMenu:
				if (_monitors[monitorId]._isCallLoopAnim && _monitors[monitorId].isTimerZero())
				{
					MainMenuUpdate(monitorId);
				}
				break;
			case SelectMode.CustomEdit:
				EditUpdate(monitorId);
				break;
			case SelectMode.ZoomPreview:
				ZoomPreviewUpdate(monitorId);
				break;
			case SelectMode.Confirmation:
				ConfirmationUpdate(monitorId);
				break;
			case SelectMode.Unregistered:
				UnregisteredUpdate(monitorId);
				break;
			case SelectMode.Complete:
				CompleteUpdate(monitorId);
				break;
			case SelectMode.UploadWait:
				break;
			}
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
			container.processManager.SetVisibleTimers(isVisible: false);
		}

		private void OnTimeUp()
		{
			if (_sequence != EditSequence.ReleaseWait)
			{
				_sequence = EditSequence.ReleaseWait;
			}
		}

		private void OnTimerComplete(int playerIndex)
		{
			container.processManager.EnqueueMessage(playerIndex, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
			_monitors[playerIndex].SetTimeUpWait();
			_subSequences[playerIndex] = SubSequence.TimerWait;
		}

		private void MainMenuUpdate(int i)
		{
			if (InputManager.GetInputDown(i, InputManager.ButtonSetting.Button02, InputManager.TouchPanelArea.A2))
			{
				if (_currentTrackNumbers[i] + 1 < _trackCount)
				{
					_currentTrackNumbers[i]++;
					_currentPhotoIndexs[i] = 0;
					SetStamp(i);
					_monitors[i].SetButtonPressed(InputManager.ButtonSetting.Button02);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, i);
					int num = ((_currentTrackNumbers[i] - 1 < 0) ? ((int)(_trackCount - 1)) : (_currentTrackNumbers[i] - 1));
					int num2 = ((_currentTrackNumbers[i] + 1 < (int)_trackCount) ? (_currentTrackNumbers[i] + 1) : 0);
					_monitors[i].SetTrackNumber(num + 1, _currentTrackNumbers[i] + 1, num2 + 1, _currentPhotoIndexs[i] + 1, WebCamManager.GetTakePictureNum(_currentTrackNumbers[i]));
					SetViewData(i, _currentTrackNumbers[i]);
					_monitors[i].CardViewScroll(Direction.Right);
					CheckButton(i);
					int shiftPosition = ((i == 0) ? (-160) : 160);
					_monitors[i].SetPhotoData(LoadPhotoData(_currentTrackNumbers[i], _currentPhotoIndexs[i]), shiftPosition);
				}
				SetInputLockInfo(i, 200f);
			}
			else if (InputManager.GetInputDown(i, InputManager.ButtonSetting.Button07, InputManager.TouchPanelArea.A7))
			{
				if (_currentTrackNumbers[i] - 1 >= 0)
				{
					_currentTrackNumbers[i]--;
					_currentPhotoIndexs[i] = 0;
					_monitors[i].SetButtonPressed(InputManager.ButtonSetting.Button07);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, i);
					int num3 = ((_currentTrackNumbers[i] - 1 < 0) ? ((int)(_trackCount - 1)) : (_currentTrackNumbers[i] - 1));
					int num4 = ((_currentTrackNumbers[i] + 1 < (int)_trackCount) ? (_currentTrackNumbers[i] + 1) : 0);
					_monitors[i].SetTrackNumber(num3 + 1, _currentTrackNumbers[i] + 1, num4 + 1, _currentPhotoIndexs[i] + 1, WebCamManager.GetTakePictureNum(_currentTrackNumbers[i]));
					SetViewData(i, _currentTrackNumbers[i]);
					_monitors[i].CardViewScroll(Direction.Left);
					CheckButton(i);
					int shiftPosition2 = ((i == 0) ? (-160) : 160);
					_monitors[i].SetPhotoData(LoadPhotoData(_currentTrackNumbers[i], _currentPhotoIndexs[i]), shiftPosition2);
				}
				SetInputLockInfo(i, 200f);
			}
			else if (InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
			{
				container.processManager.DecrementTime(i, 60);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_SKIP, i);
				_monitors[i].SetButtonPressed(InputManager.ButtonSetting.Button04);
			}
			else if (InputManager.GetTouchPanelAreaDown(i, InputManager.TouchPanelArea.B5, InputManager.TouchPanelArea.E6))
			{
				_selectModes[i] = SelectMode.ZoomPreview;
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, i);
				_monitors[i].SetZoomMode();
				SetInputLockInfo(i, 750f);
			}
			else if (InputManager.GetTouchPanelAreaDown(i, InputManager.TouchPanelArea.B4, InputManager.TouchPanelArea.E4))
			{
				if (_isRegisterMessage[i] || _userDatas[i].Detail.IsNetMember != 0)
				{
					_selectModes[i] = SelectMode.CustomEdit;
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000224, i);
					_monitors[i].SetCustomEditMode(_userDatas[i].Detail.IsNetMember != 0 && !GameManager.IsUploadPhoto[i]);
					_monitors[i].SetVisibleButton(_currentSettingIndexs[i] != PhotoeditSettingID.Layout, InputManager.ButtonSetting.Button06);
					_monitors[i].SetVisibleButton(_currentSettingIndexs[i] != PhotoeditSettingID.Date, InputManager.ButtonSetting.Button03);
				}
				else
				{
					container.processManager.EnqueueMessage(i, WindowMessageID.PhotoNotRegistNet);
					_selectModes[i] = SelectMode.Unregistered;
					_monitors[i].SetUnregisterd();
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000225, i);
					_isRegisterMessage[i] = true;
				}
				_userTimer[i] = 0f;
				SetInputLockInfo(i, 800f);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, i);
			}
		}

		private void EditUpdate(int i)
		{
			if (InputManager.GetInputDown(i, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3))
			{
				int end = PhotoeditSettingID.End.GetEnd();
				if ((int)(_currentSettingIndexs[i] + 1) < end)
				{
					_currentSettingIndexs[i]++;
					_monitors[i].Scroll(Direction.Left);
					_monitors[i].SetButtonPressed(InputManager.ButtonSetting.Button03);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, i);
					if (_currentSettingIndexs[i] + 1 >= PhotoeditSettingID.End)
					{
						_monitors[i].SetVisibleButton(false, InputManager.ButtonSetting.Button03);
					}
					if (_currentSettingIndexs[i] - 2 < PhotoeditSettingID.Layout)
					{
						_monitors[i].SetVisibleButton(true, InputManager.ButtonSetting.Button06);
					}
				}
			}
			else if (_userDatas[i].Detail.IsNetMember != 0 && !GameManager.IsUploadPhoto[i] && InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
			{
				container.processManager.EnqueueMessage(i, WindowMessageID.PhotoUploadConfirm);
				container.processManager.EnqueueMessage(i, WindowMessageID.PhotoUploadContract);
				_selectModes[i] = SelectMode.Confirmation;
				_monitors[i].SetConfirmationMode();
				_userTimer[i] = 0f;
				_monitors[i].SetButtonPressed(InputManager.ButtonSetting.Button04);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, i);
				SetInputLockInfo(i, 700f);
			}
			else if (InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button05))
			{
				_selectModes[i] = SelectMode.MainMenu;
				_monitors[i].SetCustom2MainMenu();
				_monitors[i].SetButtonPressed(InputManager.ButtonSetting.Button05);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CANCEL, i);
				SetInputLockInfo(i, 1000f);
				CheckButton(i);
			}
			else if (InputManager.GetInputDown(i, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6))
			{
				if (_currentSettingIndexs[i] - 1 >= PhotoeditSettingID.Layout)
				{
					_currentSettingIndexs[i]--;
					_monitors[i].Scroll(Direction.Right);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, i);
					_monitors[i].SetButtonPressed(InputManager.ButtonSetting.Button06);
					if (_currentSettingIndexs[i] + 2 >= PhotoeditSettingID.End)
					{
						_monitors[i].SetVisibleButton(true, InputManager.ButtonSetting.Button03);
					}
					if (_currentSettingIndexs[i] - 1 < PhotoeditSettingID.Layout)
					{
						_monitors[i].SetVisibleButton(false, InputManager.ButtonSetting.Button06);
					}
				}
			}
			else if (InputManager.GetTouchPanelAreaDown(i, InputManager.TouchPanelArea.B4))
			{
				int num = (int)_currentSettingIndexs[i];
				int switchValueLength = GetSwitchValueLength((PhotoeditSettingID)num);
				if (_settingSelectValues[i, num] + 1 < switchValueLength)
				{
					_settingSelectValues[i, num]++;
					_monitors[i].SetValue(Direction.Right, GetSwitchValueName((PhotoeditSettingID)num, _settingSelectValues[i, num]));
					ChangeDetailsShow(i);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, i);
					_monitors[i].PressedTouchButton(Direction.Right, isLongTouch: false, _settingSelectValues[i, num] + 1 >= switchValueLength);
					if (_settingSelectValues[i, num] + 1 >= switchValueLength)
					{
						_monitors[i].SetVisibleCardButton(isVisible: false, Direction.Right);
					}
					if (_settingSelectValues[i, num] < switchValueLength)
					{
						_monitors[i].SetVisibleCardButton(isVisible: true, Direction.Left);
					}
				}
			}
			else
			{
				if (!InputManager.GetTouchPanelAreaDown(i, InputManager.TouchPanelArea.B5))
				{
					return;
				}
				int num2 = (int)_currentSettingIndexs[i];
				if (_settingSelectValues[i, num2] - 1 >= 0)
				{
					_settingSelectValues[i, num2]--;
					_monitors[i].SetValue(Direction.Left, GetSwitchValueName((PhotoeditSettingID)num2, _settingSelectValues[i, num2]));
					ChangeDetailsShow(i);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, i);
					_monitors[i].PressedTouchButton(Direction.Left, isLongTouch: false, _settingSelectValues[i, num2] - 1 < 0);
					if (_settingSelectValues[i, num2] - 1 < 0)
					{
						_monitors[i].SetVisibleCardButton(isVisible: false, Direction.Left);
					}
					if (0 <= _settingSelectValues[i, num2])
					{
						_monitors[i].SetVisibleCardButton(isVisible: true, Direction.Right);
					}
				}
			}
		}

		private void ZoomPreviewUpdate(int i)
		{
			if (InputManager.IsButtonDown(i) || InputManager.IsTouchPanelDown(i))
			{
				_selectModes[i] = SelectMode.MainMenu;
				_monitors[i].SetMonitorTimer(120);
				_monitors[i].SetZoom2Main();
				CheckButton(i);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, i);
				SetInputLockInfo(i, 500f);
			}
		}

		private void ConfirmationUpdate(int i)
		{
			if (InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
			{
				container.processManager.CloseWindow(i);
				if (_writeCoroutine == null)
				{
					_writeCoroutine = container.monoBehaviour.StartCoroutine(TakePhotograph(i, delegate
					{
						container.processManager.EnqueueMessage(i, WindowMessageID.PhotoUploadDone);
						_isUploadeds[i] = true;
						_monitors[i].SetVisibleButton(true, InputManager.ButtonSetting.Button04);
						_monitors[i].SetCompleteMode();
						_selectModes[i] = SelectMode.Complete;
						_userTimer[i] = 0f;
						GameManager.IsUploadPhoto[i] = true;
						GameManager.PhotoTrackNo[i] = _currentTrackNumbers[i] + 1;
					}));
					_monitors[i].SetVisibleButton(false, InputManager.ButtonSetting.Button04, InputManager.ButtonSetting.Button05);
					_selectModes[i] = SelectMode.UploadWait;
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, i);
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000226, i);
					_monitors[i].SetButtonPressed(InputManager.ButtonSetting.Button04);
					SetInputLockInfo(i, 200f);
				}
			}
			else if (InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button05))
			{
				container.processManager.CloseWindow(i);
				_monitors[i].SetConfirmation2Edit();
				_selectModes[i] = SelectMode.CustomEdit;
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CANCEL, i);
				_monitors[i].SetButtonPressed(InputManager.ButtonSetting.Button05);
				_monitors[i].SetVisibleButton(_currentSettingIndexs[i] != PhotoeditSettingID.Layout, InputManager.ButtonSetting.Button06);
				_monitors[i].SetVisibleButton(_currentSettingIndexs[i] != PhotoeditSettingID.Date, InputManager.ButtonSetting.Button03);
			}
		}

		private void CompleteUpdate(int i)
		{
			if (_userTimer[i] >= 10000f || InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
			{
				_selectModes[i] = SelectMode.MainMenu;
				if (_userTimer[i] < 10000f)
				{
					_monitors[i].SetButtonPressed(InputManager.ButtonSetting.Button04);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, i);
					SetInputLockInfo(i, 2000f);
				}
				_monitors[i].SetVisibleButton(false, InputManager.ButtonSetting.Button04);
				container.processManager.CloseWindow(i);
				_monitors[i].SetConfirmation2Main();
				CheckButton(i);
			}
			_userTimer[i] += GameManager.GetGameMSecAdd();
		}

		private void UnregisteredUpdate(int i)
		{
			if (_userTimer[i] >= 10000f || InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
			{
				_selectModes[i] = SelectMode.CustomEdit;
				if (_userTimer[i] < 10000f)
				{
					_monitors[i].SetButtonPressed(InputManager.ButtonSetting.Button04);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, i);
					SetInputLockInfo(i, 200f);
				}
				_monitors[i].SetCustomEditMode(isUpload: false);
				_monitors[i].SetVisibleButton(_currentSettingIndexs[i] != PhotoeditSettingID.Layout, InputManager.ButtonSetting.Button06);
				_monitors[i].SetVisibleButton(_currentSettingIndexs[i] != PhotoeditSettingID.Date, InputManager.ButtonSetting.Button03);
				SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000224, i);
				container.processManager.ForcedCloseWindow(i);
			}
			_userTimer[i] += GameManager.GetGameMSecAdd();
		}

		private void UpdateFirstInformation(int i)
		{
			if (_userTimer[i] >= 10000f)
			{
				container.processManager.CloseWindow(i);
				_subSequences[i] = SubSequence.Staging;
				CheckButton(i);
				_userTimer[i] = 0f;
			}
			if (!_isShowSkipButton[i] && _userTimer[i] >= 3000f)
			{
				_isShowSkipButton[i] = true;
				_monitors[i].SetFirstInformationSkip(isActive: true);
			}
			_userTimer[i] += GameManager.GetGameMSecAdd();
		}

		private void UpdateStaging(int i)
		{
			if (_userTimer[i] >= 750f)
			{
				container.processManager.IsTimeCounting(i, isTimeCount: true);
				container.processManager.SetVisibleTimer(i, isVisible: true);
				SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000154, i);
				_monitors[i].AfterPlay();
				_subSequences[i] = SubSequence.Update;
			}
			_userTimer[i] += GameManager.GetGameMSecAdd();
		}

		private void InputFirstInformation(int i)
		{
			if (_userTimer[i] >= 3000f && InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
			{
				_monitors[i].SetButtonPressed(InputManager.ButtonSetting.Button04);
				_monitors[i].SetFirstInformationSkip(isActive: false);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, i);
				_userTimer[i] = 10000f;
			}
		}

		private void ChangeDetailsShow(int i)
		{
			PhotoeditSettingID photoeditSettingID = _currentSettingIndexs[i];
			int num = _settingSelectValues[i, (int)photoeditSettingID];
			switch (photoeditSettingID)
			{
			case PhotoeditSettingID.PlayerInfo:
				_monitors[i].SetVisibleUserInfomation(num == 0);
				break;
			case PhotoeditSettingID.Date:
				_monitors[i].SetVisibleShootingDate(num == 0);
				break;
			case PhotoeditSettingID.Stamp:
				_currentStampIndex[i] = (PhotoeditStampID)num;
				SetStamp(i);
				break;
			case PhotoeditSettingID.Layout:
				_monitors[i].ChangeLayout((PhotoeditLayoutID)num);
				break;
			}
		}

		private void SetStamp(int i)
		{
			_monitors[i].SetStamp(_currentStampIndex[i]);
		}

		private void FirstSetData(int playerIndex)
		{
			int num = ((playerIndex == 0) ? 1 : 0);
			Manager.UserDatas.UserDetail detail = _userDatas[playerIndex].Detail;
			Manager.UserDatas.UserOption option = _userDatas[playerIndex].Option;
			Manager.UserDatas.UserDetail detail2 = _userDatas[num].Detail;
			Manager.UserDatas.UserOption option2 = _userDatas[num].Option;
			GameManager.TargetID player = ((playerIndex == 0) ? GameManager.TargetID.Right : GameManager.TargetID.Left);
			GameManager.TargetID player2 = ((playerIndex != 0) ? GameManager.TargetID.Right : GameManager.TargetID.Left);
			_monitors[playerIndex].SetUserData(player, container.assetManager, detail, option, isMyself: true);
			_monitors[playerIndex].SetUserData(player2, container.assetManager, detail2, option2, isMyself: false);
		}

		private void SetData(int playerIndex, int targetIndex, int trackNumber, GameManager.TargetID player, bool isMyself)
		{
			GameScoreList gameScoreList = _gameScoreLists[targetIndex, trackNumber];
			UserScore userScore = _userScores[targetIndex, trackNumber];
			Notes notes = _notesDatas[targetIndex, trackNumber];
			int level = notes.level;
			MusicLevelID musicLevelID = (MusicLevelID)notes.musicLevelID;
			bool isUtage = userScore.id >= 100000;
			MusicDifficultyID difficulty = (MusicDifficultyID)_difficulties[targetIndex, trackNumber];
			_monitors[playerIndex].SetDifficulty(player, difficulty, isMyself, isUtage);
			_monitors[playerIndex].SetLevel(player, level, musicLevelID, difficulty, isMyself, isUtage);
			MusicClearrankID clearRank = GameManager.GetClearRank((int)userScore.achivement, gameScoreList.SessionInfo.isUtageCoop);
			_monitors[playerIndex].SetClearRank(player, clearRank, isMyself);
			_monitors[playerIndex].SetUtageDoublePlayerScoreFlag(gameScoreList.SessionInfo.isUtageCoop);
			_monitors[playerIndex].SetAchievement(player, userScore.achivement, isMyself);
			CharaData chara = Singleton<DataManager>.Instance.GetChara(Singleton<UserDataManager>.Instance.GetUserData(targetIndex).Detail.CharaSlot[0]);
			Sprite character = null;
			if (!chara.name.IsValid())
			{
				chara = Singleton<DataManager>.Instance.GetChara(101);
			}
			int equipPartnerID = Singleton<UserDataManager>.Instance.GetUserData(targetIndex).Detail.EquipPartnerID;
			if (chara.isCopyright)
			{
				Texture2D partnerResultTexture2D = container.assetManager.GetPartnerResultTexture2D(equipPartnerID);
				if (partnerResultTexture2D != null)
				{
					character = Sprite.Create(partnerResultTexture2D, new Rect(0f, 0f, partnerResultTexture2D.width, partnerResultTexture2D.height), new Vector2(0.5f, 0.5f));
				}
			}
			else
			{
				string imageFile = chara.imageFile;
				Texture2D characterTexture2D = container.assetManager.GetCharacterTexture2D(imageFile);
				character = Sprite.Create(characterTexture2D, new Rect(0f, 0f, characterTexture2D.width, characterTexture2D.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
			}
			_monitors[playerIndex].SetCharacterImage(player, character, isMyself);
			_monitors[playerIndex].SetMedal(player, userScore.combo, userScore.sync, isMyself);
			ConstParameter.ScoreKind scoreKind = GameManager.GetScoreKind(gameScoreList.SessionInfo.musicId);
			_monitors[playerIndex].SetGameScoreType(player, scoreKind, isMyself, isUtage, gameScoreList.SessionInfo.utageKanjiText);
			_monitors[playerIndex].SetLongMusicIcon(isMyself, gameScoreList.SessionInfo.longMusic);
			_monitors[playerIndex].SetPerfectChallenge(player, gameScoreList.IsChallenge, (int)gameScoreList.Life, gameScoreList.Life != 0, isMyself);
			_monitors[playerIndex].SetPlayerRank(player, (gameScoreList.VsRank != 0) ? (gameScoreList.VsRank - 1) : 0u, isMyself);
		}

		private void SetViewData(int playerIndex, int trackNumber, bool jacketImmediate = false)
		{
			GameScoreList gameScoreList = _gameScoreLists[playerIndex, trackNumber];
			UserScore userScore = _userScores[playerIndex, trackNumber];
			Notes notes = _notesDatas[playerIndex, trackNumber];
			string str = _musicDatas[trackNumber].name.str;
			Texture2D jacketThumbTexture2D = container.assetManager.GetJacketThumbTexture2D(_musicDatas[trackNumber].thumbnailName);
			MusicClearrankID clearRank = GameManager.GetClearRank((int)userScore.achivement, gameScoreList.SessionInfo.isUtageCoop);
			_monitors[playerIndex].SetDetails(str, notes.notesType, clearRank >= MusicClearrankID.Rank_A, jacketThumbTexture2D, jacketImmediate);
			if (_userDatas[0].IsEntry)
			{
				SetData(playerIndex, 0, trackNumber, GameManager.TargetID.Right, playerIndex == 0);
			}
			if (_userDatas[1].IsEntry)
			{
				SetData(playerIndex, 1, trackNumber, GameManager.TargetID.Left, playerIndex == 1);
			}
			uint deluxscore = userScore.deluxscore;
			int theoryDxScore = (int)Singleton<GamePlayManager>.Instance.GetGameScore(playerIndex, trackNumber).TheoryDxScore;
			int percent = 0;
			if (theoryDxScore > 0)
			{
				percent = (int)(_userScores[playerIndex, trackNumber].deluxscore * 100) / theoryDxScore;
			}
			int deluxcoreRank = (int)GameManager.GetDeluxcoreRank(percent);
			_monitors[playerIndex].SetDxScore(deluxscore, (uint)theoryDxScore, deluxcoreRank);
			bool visibleCriticalPerfect = _gameScoreLists[playerIndex, trackNumber].UserOption.DispJudge.IsCritical();
			_monitors[playerIndex].SetVisibleCriticalPerfect(visibleCriticalPerfect);
			_monitors[playerIndex].SetVisibleFastLate(isVisible: true);
			_monitors[playerIndex].SetScore(gameScoreList.CriticalNum, gameScoreList.PerfectNum, gameScoreList.GreatNum, gameScoreList.GoodNum, gameScoreList.MissNum);
			DebugGameScoreList debugGameScore = Singleton<GamePlayManager>.Instance.GetDebugGameScore(playerIndex);
			NoteScore.EScoreType[] array = (NoteScore.EScoreType[])Enum.GetValues(typeof(NoteScore.EScoreType));
			foreach (NoteScore.EScoreType eScoreType in array)
			{
				if (eScoreType != NoteScore.EScoreType.End)
				{
					uint num = 0u;
					num = ((!gameScoreList.SessionInfo.isUtageCoop) ? gameScoreList.GetJudgeTotalNum(eScoreType) : gameScoreList.GetJudgeTotalNumUtageDoublePlayer(eScoreType));
					uint num2 = gameScoreList.GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Critical);
					uint num3 = gameScoreList.GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Perfect);
					uint num4 = gameScoreList.GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Great);
					uint num5 = gameScoreList.GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Good);
					uint miss = gameScoreList.GetJudgeNum(eScoreType, NoteJudge.JudgeBox.Miss);
					float perfect = 0f;
					float critical = 0f;
					float great = 0f;
					float good = 0f;
					if (0 < num)
					{
						perfect = (float)(num2 + num3) / (float)num;
						critical = (float)num2 / (float)num;
						great = (float)num4 / (float)num;
						good = (float)num5 / (float)num;
					}
					if (debugGameScore != null)
					{
						DebugGameScoreListData obj = debugGameScore.GameScoreData[trackNumber];
						critical = obj.GetNoteScore(eScoreType, NoteJudge.ETiming.Critical);
						perfect = obj.GetNoteScore(eScoreType, NoteJudge.ETiming.LatePerfect);
						great = obj.GetNoteScore(eScoreType, NoteJudge.ETiming.LateGreat);
						good = obj.GetNoteScore(eScoreType, NoteJudge.ETiming.LateGood);
						num = obj.GetCount(eScoreType);
						num2 = obj.GetScore(eScoreType, NoteJudge.JudgeBox.Critical);
						num3 = obj.GetScore(eScoreType, NoteJudge.JudgeBox.Perfect);
						num4 = obj.GetScore(eScoreType, NoteJudge.JudgeBox.Great);
						num5 = obj.GetScore(eScoreType, NoteJudge.JudgeBox.Good);
						miss = obj.GetScore(eScoreType, NoteJudge.JudgeBox.Miss);
					}
					if (eScoreType == NoteScore.EScoreType.Break)
					{
						num2 = gameScoreList.GetJudgeBreakNum(NoteJudge.JudgeBox.Critical);
						num3 = gameScoreList.GetJudgeBreakNum(NoteJudge.JudgeBox.Perfect);
					}
					_monitors[playerIndex].SetScoreData(eScoreType, num2, num3, num4, num5, miss);
					_monitors[playerIndex].SetScoreGauge(eScoreType, perfect, critical, great, good, num);
				}
			}
			uint achivement = _userScores[playerIndex, trackNumber].achivement;
			decimal preAchivement = _gameScoreLists[playerIndex, trackNumber].PreAchivement;
			decimal num6 = preAchivement;
			_monitors[playerIndex].SetMyBestRecord(num6 < (decimal)achivement, (int)num6, (int)((decimal)achivement - preAchivement));
			_monitors[playerIndex].SetComboSyncData(gameScoreList.MaxCombo, gameScoreList.MaxChain);
			_monitors[playerIndex].SetVisibleSync(1 < Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutSpecialPlay(trackNumber));
			_monitors[playerIndex].SetFastRate(_gameScoreLists[playerIndex, trackNumber].Fast, _gameScoreLists[playerIndex, trackNumber].Late);
		}

		private void CheckButton(int i)
		{
			_monitors[i].SetVisibleButton(_currentTrackNumbers[i] - 1 >= 0, InputManager.ButtonSetting.Button07);
			_monitors[i].SetVisibleButton(_currentTrackNumbers[i] + 1 < _trackCount, InputManager.ButtonSetting.Button02);
		}

		private Texture2D LoadPhotoData(int trackNumber, int photoIndex)
		{
			if (_textureBuffers[trackNumber, photoIndex] != null)
			{
				return _textureBuffers[trackNumber, photoIndex];
			}
			return _textureBuffers[trackNumber, photoIndex] = WebCamManager.GetTakePicture(trackNumber, photoIndex);
		}

		public IEnumerator TakePhotograph(int i, Action completeAction)
		{
			yield return new WaitForSeconds(0.5f);
			yield return new WaitForEndOfFrame();
			Rect photoRect = _monitors[i].GetPhotoRect();
			RenderTexture.active = _monitors[i].OverlayCamera.targetTexture;
			Texture2D texture2D = new Texture2D((int)photoRect.size.x, (int)photoRect.size.y, TextureFormat.ARGB32, mipChain: false);
			texture2D.ReadPixels(new Rect(Vector2.zero, photoRect.size), 0, 0, recalculateMipMaps: false);
			texture2D.Apply();
			Write(texture2D, i, 100);
			_writeCoroutine = null;
			completeAction();
		}

		private void Write(Texture2D tex, int i, int quality)
		{
			byte[] buffer = tex.EncodeToJPG(quality);
			using (FileStream output = new FileStream(System.IO.Path.Combine(WebCamManager.GetUploadDataPath(), "UserGamePhoto_" + i + ".jpg"), FileMode.Create, FileAccess.Write))
			{
				using BinaryWriter binaryWriter = new BinaryWriter(output);
				binaryWriter.Write(buffer);
			}
			GameManager.PhotoTexture[i] = tex;
		}

		public Sprite GetSettingNameSprite(int playerIndex, int diff)
		{
			if (_selectModes[playerIndex] == SelectMode.CustomEdit)
			{
				int num = (int)(_currentSettingIndexs[playerIndex] + diff);
				int end = PhotoeditSettingID.End.GetEnd();
				while (num >= end)
				{
					num -= end;
				}
				while (num < 0)
				{
					num = end + num;
				}
				return _customTitleSprites[num];
			}
			int num2 = (int)(_currentStampIndex[playerIndex] + diff);
			int num3 = 13;
			while (num2 >= num3)
			{
				num2 -= num3;
			}
			while (num2 < 0)
			{
				num2 = num3 + num2;
			}
			return null;
		}

		public void IsCheckCategory(int playerIndex, int diff, out bool isLeftActive, out bool isRightActive)
		{
			int num = (int)(_currentSettingIndexs[playerIndex] + diff);
			int end = PhotoeditSettingID.End.GetEnd();
			while (num >= end)
			{
				num -= end;
			}
			while (num < 0)
			{
				num = end + num;
			}
			int switchValueLength = GetSwitchValueLength((PhotoeditSettingID)num);
			isLeftActive = _settingSelectValues[playerIndex, num] - 1 >= 0;
			isRightActive = _settingSelectValues[playerIndex, num] + 1 < switchValueLength;
		}

		public int GetSettingSwitchValue(int playerIndex, int diff, out string switchName)
		{
			int num = (int)(_currentSettingIndexs[playerIndex] + diff);
			if (_selectModes[playerIndex] == SelectMode.CustomEdit)
			{
				int end = PhotoeditSettingID.End.GetEnd();
				while (num >= end)
				{
					num -= end;
				}
				while (num < 0)
				{
					num = end + num;
				}
				int num2 = _settingSelectValues[playerIndex, num];
				switchName = GetSwitchValueName((PhotoeditSettingID)num, num2);
				return num2;
			}
			while (num >= PhotoeditStampID.End.GetEnd())
			{
				num -= PhotoeditStampID.End.GetEnd();
			}
			while (num < 0)
			{
				num = PhotoeditStampID.End.GetEnd() + num;
			}
			switchName = ((_currentStampIndex[playerIndex] == (PhotoeditStampID)num) ? "ON" : "OFF");
			return 0;
		}

		private static string GetSwitchValueName(PhotoeditSettingID id, int index)
		{
			return id switch
			{
				PhotoeditSettingID.PlayerInfo => ((PhotoeditPlayerinfoID)Enum.ToObject(typeof(PhotoeditPlayerinfoID), index)).GetName(), 
				PhotoeditSettingID.Date => ((PhotoeditDateID)Enum.ToObject(typeof(PhotoeditDateID), index)).GetName(), 
				PhotoeditSettingID.Stamp => ((PhotoeditStampID)Enum.ToObject(typeof(PhotoeditStampID), index)).GetName(), 
				PhotoeditSettingID.Layout => ((PhotoeditLayoutID)Enum.ToObject(typeof(PhotoeditLayoutID), index)).GetName(), 
				_ => null, 
			};
		}

		private int GetSwitchValueLength(PhotoeditSettingID id)
		{
			switch (id)
			{
			case PhotoeditSettingID.PlayerInfo:
				return PhotoeditPlayerinfoID.End.GetEnd();
			case PhotoeditSettingID.Date:
				return PhotoeditDateID.End.GetEnd();
			case PhotoeditSettingID.Stamp:
				return PhotoeditStampID.End.GetEnd();
			case PhotoeditSettingID.Layout:
				if (_isSinglePlay)
				{
					return PhotoeditLayoutID.End.GetEnd() - 1;
				}
				return PhotoeditLayoutID.End.GetEnd();
			default:
				return 0;
			}
		}

		public bool GetUploaded(int playerIndex)
		{
			return _isUploadeds[playerIndex];
		}

		public Rect[] GetCurrentFaceRects(int playerIndex)
		{
			return _faceDetections[_currentTrackNumbers[playerIndex], 0];
		}

		public PhotoeditSettingID GetCurrentSettingIndex(int playerIndex)
		{
			return _currentSettingIndexs[playerIndex];
		}
	}
}
