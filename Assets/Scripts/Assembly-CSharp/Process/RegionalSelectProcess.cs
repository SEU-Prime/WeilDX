using System.Collections.Generic;
using DB;
using IO;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Manager;
using Manager.MaiStudio;
using Process.ModeSelect;
using UnityEngine;
using Util;

namespace Process
{
	public class RegionalSelectProcess : ProcessBase, IRegionalSelectProcess
	{
		public enum RegionSelectState
		{
			Initialize,
			Update,
			ToRelease,
			Release
		}

		public enum RegionSelectIndividualState
		{
			Initialize,
			FirstInformation,
			FirstInfoWait,
			Discover,
			ToUpdate,
			ToUpdateWait,
			Update,
			Setting,
			Mission,
			FocusRegionList,
			ToDecide,
			RewardWait,
			InfinityInfoWait,
			Decide,
			ToWait,
			Wait,
			Release
		}

		private int[] _selectCursolIndex;

		private RegionSelectState _state;

		private RegionSelectIndividualState[] _subStates;

		private UserData[] _userDatas;

		private RegionalSelectMonitor[] _monitors;

		private List<UserMapData>[] _userMapDataList;

		private Queue<int>[] _discoverList;

		private Queue<FirstInformationData>[] _messageQueue;

		private int[] _normalRegionIndex;

		private int[] _eventBannerIndex;

		private float[] _timer;

		private float[] _skipBorderTime;

		private bool[] _isEventOpen;

		private bool[] _isShowToggleButton;

		private bool[] _isgotoCharaSelect;

		public ModeSelectProcess.ProccessActiveMode _active_mode;

		public RegionalSelectProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public RegionalSelectProcess(ProcessDataContainer dataContainer, ProcessType type)
			: base(dataContainer, type)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			Singleton<MapMaster>.Instance.CreateMapData();
			GameObject prefs = Resources.Load<GameObject>("Process/RegionSelect/RegionSelectProcess");
			_monitors = new RegionalSelectMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<RegionalSelectMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<RegionalSelectMonitor>()
			};
			_subStates = new RegionSelectIndividualState[2];
			_userDatas = new UserData[2];
			_userMapDataList = new List<UserMapData>[2];
			_discoverList = new Queue<int>[2];
			_messageQueue = new Queue<FirstInformationData>[2];
			_normalRegionIndex = new int[2];
			_selectCursolIndex = new int[2];
			_eventBannerIndex = new int[2];
			_timer = new float[2];
			_skipBorderTime = new float[2];
			_isShowToggleButton = new bool[2];
			_isgotoCharaSelect = new bool[2];
			_isEventOpen = new bool[2];
			for (int i = 0; i < _monitors.Length; i++)
			{
				int num = 0;
				_discoverList[i] = new Queue<int>();
				_timer[i] = 0f;
				_skipBorderTime[i] = 0f;
				_userDatas[i] = Singleton<UserDataManager>.Instance.GetUserData(i);
				_subStates[i] = ((!_userDatas[i].IsEntry || _userDatas[i].IsGuest()) ? RegionSelectIndividualState.ToWait : RegionSelectIndividualState.Initialize);
				if (_subStates[i] == RegionSelectIndividualState.Initialize)
				{
					_isgotoCharaSelect[i] = _userDatas[i].Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.GotoCharaSelect);
					_userMapDataList[i] = SortUserMapData(Singleton<MapMaster>.Instance.RefUserMapList[i], out _normalRegionIndex[i], out _isEventOpen[i]);
					_isShowToggleButton[i] = false;
					_discoverList[i] = GenerateDiscoverList(_userMapDataList[i], Singleton<MapMaster>.Instance.RefExistMapIDList[i]);
					if (0 < _discoverList[i].Count)
					{
						foreach (UserMapData item in _userMapDataList[i])
						{
							if (_discoverList[i].Contains(item.ID))
							{
								_userDatas[i].Activity.MapFound(item.ID);
								item.IsFinishedOpening = true;
								item.IsLock = false;
							}
						}
					}
					_eventBannerIndex[i] = -1;
					num = FirstFocusIndex(_userDatas[i], _userMapDataList[i], _discoverList[i], out _eventBannerIndex[i]);
					if (num < 0 || _userMapDataList[i].Count == 0)
					{
						num = 0;
					}
					_selectCursolIndex[i] = num;
					if (0 <= _eventBannerIndex[i])
					{
						int iD = _userMapDataList[i][_eventBannerIndex[i]].ID;
						Sprite mapBgSprite = container.assetManager.GetMapBgSprite(iD, "UI_EventBanner");
						_monitors[i].SetActiveEventBanner(!_userMapDataList[i][_selectCursolIndex[i]].IsEvent);
						_monitors[i].SetEventBanner(mapBgSprite);
					}
					else
					{
						_monitors[i].SetActiveEventBanner(isActive: false);
					}
					_messageQueue[i] = new Queue<FirstInformationData>();
					if (!_userDatas[i].Detail.ContentBit.IsFlagOn(ContentBitID.FirstMapSelect))
					{
						_messageQueue[i].Enqueue(new FirstInformationData(WindowMessageID.MapSelectFirst, Mai2.Voice_000001.Cue.VO_000063, 3000));
						_userDatas[i].Detail.ContentBit.SetFlag(ContentBitID.FirstMapSelect, flag: true);
					}
					int num2 = 999000;
					if (_userDatas[i].Detail.MapStock > num2)
					{
						_userDatas[i].Detail.MapStock = num2;
					}
					int mapStock = _userDatas[i].Detail.MapStock;
					_monitors[i].Initialize(this, i, num, _userDatas[i].IsEntry && !_userDatas[i].IsGuest(), _isEventOpen[i], container.assetManager, mapStock);
					_monitors[i].Discover.Initialize(i, 0 < _discoverList[i].Count, container.assetManager);
					_userDatas[i].Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.GotoCodeRead);
					bool state = _userDatas[i].Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.GotoIconPhotoShoot);
					bool state2 = _userDatas[i].Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.PhotoAgree);
					bool state3 = _userDatas[i].Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.GotoCharaSelect);
					OptionHeadphonevolumeID headPhoneVolume = _userDatas[i].Option.HeadPhoneVolume;
					SoundManager.SetHeadPhoneVolume(i, headPhoneVolume.GetValue());
					Singleton<UserDataManager>.Instance.GetUserData(i).Option.HeadPhoneVolume = headPhoneVolume;
					_monitors[i].SetVolume(headPhoneVolume);
					_monitors[i].SetSettingState(0, state: false, isActive: false, nextTime: false);
					if (Singleton<OperationManager>.Instance.IsIconPhotoDisable())
					{
						_monitors[i].SetSettingState(1, state: false, isActive: false, nextTime: false);
					}
					else
					{
						_monitors[i].SetSettingState(1, state, isActive: true, nextTime: true);
					}
					_monitors[i].SetSettingState(2, state3, !_userDatas[i].IsGuest(), nextTime: false);
					if (Singleton<OperationManager>.Instance.IsUploadPhotoDisable())
					{
						_monitors[i].SetSettingState(3, state: false, isActive: false, nextTime: false);
					}
					else
					{
						_monitors[i].SetSettingState(3, state2, isActive: true, nextTime: false);
					}
				}
				else
				{
					_isgotoCharaSelect[i] = false;
					_monitors[i].Disabled();
				}
			}
			if (_subStates[0] == RegionSelectIndividualState.ToWait && _subStates[1] == RegionSelectIndividualState.ToWait)
			{
				_state = RegionSelectState.ToRelease;
			}
			SoundManager.PlayBGM(Singleton<FestaManager>.Instance.GetEntryBgmEnum(), 2);
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_state)
			{
			case RegionSelectState.Initialize:
				container.processManager.NotificationFadeIn();
				_state = RegionSelectState.Update;
				break;
			case RegionSelectState.Update:
			{
				for (int i = 0; i < _monitors.Length; i++)
				{
					switch (_subStates[i])
					{
					case RegionSelectIndividualState.Initialize:
						_monitors[i].SetActiveSettingIndicator(isActive: false);
						if (0 < _messageQueue[i].Count)
						{
							_subStates[i] = RegionSelectIndividualState.FirstInformation;
							break;
						}
						_monitors[i].SetVisibleButton(false, 3, 7);
						if (0 < _discoverList[i].Count)
						{
							_monitors[i].Discover.Play(_discoverList[i]);
							_subStates[i] = RegionSelectIndividualState.Discover;
						}
						else
						{
							_subStates[i] = RegionSelectIndividualState.ToUpdate;
						}
						break;
					case RegionSelectIndividualState.FirstInformation:
					{
						if (!(_timer[i] <= 0f))
						{
							break;
						}
						if (0 < _messageQueue[i].Count)
						{
							ShowFirstMessage(i, _messageQueue[i].Dequeue());
							_subStates[i] = RegionSelectIndividualState.FirstInfoWait;
							break;
						}
						_monitors[i].SetVisibleButton(false, 3, 7);
						container.processManager.CloseWindow(i);
						UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
						if (0 < _discoverList[i].Count && !userData.IsNewUser())
						{
							_monitors[i].Discover.Play(_discoverList[i]);
							_subStates[i] = RegionSelectIndividualState.Discover;
						}
						else
						{
							_subStates[i] = RegionSelectIndividualState.ToUpdate;
						}
						break;
					}
					case RegionSelectIndividualState.FirstInfoWait:
						if (_timer[i] <= _skipBorderTime[i])
						{
							_monitors[i].SetVisibleButton(true, 3);
						}
						_timer[i] -= GameManager.GetGameMSecAdd();
						if (_timer[i] <= 0f)
						{
							_subStates[i] = RegionSelectIndividualState.FirstInformation;
						}
						break;
					case RegionSelectIndividualState.Discover:
						if (_monitors[i].Discover.IsDone())
						{
							SetRegionButton(i);
							_subStates[i] = RegionSelectIndividualState.ToUpdate;
						}
						else if (_monitors[i].Discover.IsSkippable())
						{
							if (!_monitors[i].Discover.IsShowSkipButton)
							{
								_monitors[i].Discover.IsShowSkipButton = true;
								_monitors[i].SetVisibleButton(true, 3);
							}
						}
						else if (_monitors[i].Discover.IsShowSkipButton)
						{
							_monitors[i].Discover.IsShowSkipButton = false;
							_monitors[i].SetVisibleButton(false, 3);
						}
						break;
					case RegionSelectIndividualState.ToUpdate:
						_monitors[i].Play();
						_timer[i] = 750f;
						SetInputLockInfo(i, 1000f);
						_monitors[i].SetVisibleButton(false, 3);
						_subStates[i] = RegionSelectIndividualState.ToUpdateWait;
						break;
					case RegionSelectIndividualState.ToUpdateWait:
						if (_timer[i] <= 0f)
						{
							_monitors[i].ChangeDecisionButton();
							_monitors[i].SetVisibleButton(true, 2, 5, 7);
							if (_monitors[i].IsActiveMission())
							{
								_monitors[i].SetVisibleButton(true, default(int));
								_monitors[i].SetActiveMissionNoticeObject(_monitors[i].IsViewMissionNotice());
							}
							int num = ((i == 0) ? 1 : 0);
							if (_subStates[num] > RegionSelectIndividualState.Discover)
							{
								container.processManager.PrepareTimer(30, 0, isEntry: false, TimeUp);
								if (_subStates[num] >= RegionSelectIndividualState.Wait)
								{
									container.processManager.SetVisibleTimer(num, isVisible: false);
								}
							}
							UserMapData userMapData = _userMapDataList[i][_selectCursolIndex[i]];
							_monitors[i].InitRegionButton(userMapData.IsEvent);
							_subStates[i] = RegionSelectIndividualState.Update;
						}
						else
						{
							_timer[i] -= GameManager.GetGameMSecAdd();
						}
						break;
					case RegionSelectIndividualState.FocusRegionList:
						if (_timer[i] <= 0f)
						{
							RegionSelectDecide(i);
						}
						else
						{
							_timer[i] -= GameManager.GetGameMSecAdd();
						}
						break;
					case RegionSelectIndividualState.InfinityInfoWait:
						if (_timer[i] <= _skipBorderTime[i])
						{
							_monitors[i].SetVisibleButton(true, 3);
						}
						_timer[i] -= GameManager.GetGameMSecAdd();
						if (_timer[i] <= 0f)
						{
							container.processManager.CloseWindow(i);
							container.processManager.PrepareTimer(30, 0, isEntry: false, TimeUp);
							_monitors[i].CloseInfoWindow();
							_monitors[i].ChangeDecisionButton();
							_monitors[i].SetVisibleButton(true, 2, 5, 7);
							if (_isEventOpen[i])
							{
								_monitors[i].SetVisibleButton(true, 1);
							}
							if (_monitors[i].IsActiveMission())
							{
								_monitors[i].SetVisibleButton(true, default(int));
								_monitors[i].SetActiveMissionNoticeObject(_monitors[i].IsViewMissionNotice());
							}
							_subStates[i] = RegionSelectIndividualState.Update;
						}
						break;
					case RegionSelectIndividualState.ToDecide:
						_subStates[i] = RegionSelectIndividualState.Decide;
						break;
					case RegionSelectIndividualState.Decide:
						Decide(i);
						break;
					case RegionSelectIndividualState.ToWait:
						if (_userDatas[i].IsEntry && _userDatas[i].IsGuest())
						{
							container.processManager.EnqueueMessage(i, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
						}
						_subStates[i] = RegionSelectIndividualState.Wait;
						break;
					}
				}
				break;
			}
			case RegionSelectState.ToRelease:
				if (500f <= _timer[0])
				{
					Finish();
					_state = RegionSelectState.Release;
				}
				else
				{
					_timer[0] += GameManager.GetGameMSecAdd();
				}
				break;
			}
			for (int j = 0; j < _monitors.Length; j++)
			{
				_monitors[j].ViewUpdate();
			}
		}

		protected override void UpdateInput(int id)
		{
			base.UpdateInput(id);
			if (_state == RegionSelectState.Update)
			{
				switch (_subStates[id])
				{
				case RegionSelectIndividualState.FirstInfoWait:
					InputFirstState(id);
					break;
				case RegionSelectIndividualState.Discover:
					InputDiscover(id);
					break;
				case RegionSelectIndividualState.Update:
					InputUpdateState(id);
					break;
				case RegionSelectIndividualState.InfinityInfoWait:
					InputFirstState(id);
					break;
				case RegionSelectIndividualState.Setting:
					InputSettingState(id);
					break;
				case RegionSelectIndividualState.Mission:
					InputMissionState(id);
					break;
				case RegionSelectIndividualState.ToUpdate:
				case RegionSelectIndividualState.ToUpdateWait:
				case RegionSelectIndividualState.FocusRegionList:
				case RegionSelectIndividualState.ToDecide:
				case RegionSelectIndividualState.RewardWait:
					break;
				}
			}
		}

		private void InputFirstState(int id)
		{
			if (_timer[id] <= _skipBorderTime[id] && InputManager.GetButtonDown(id, InputManager.ButtonSetting.Button04))
			{
				_monitors[id].PushButton(3);
				_timer[id] = 0f;
			}
		}

		private void InputDiscover(int id)
		{
			if (_monitors[id].Discover.IsSkippable() && InputManager.GetButtonDown(id, InputManager.ButtonSetting.Button04))
			{
				_monitors[id].PushButton(3);
				_monitors[id].SetVisibleButton(true, 3);
				_monitors[id].Discover.Skip();
				SetInputLockInfo(id, 500f);
			}
		}

		private void InputUpdateState(int id)
		{
			if (InputManager.GetInputDown(id, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(id, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
			{
				if (_selectCursolIndex[id] + 1 < _userMapDataList[id].Count)
				{
					_selectCursolIndex[id]++;
				}
				else
				{
					_selectCursolIndex[id] = 0;
				}
				SetRegionButton(id);
				_monitors[id].PushButton(2);
				SetShowDecideButton(id);
				_monitors[id].ListScroll(_selectCursolIndex[id]);
				SetInputLockInfo(id, 100f);
			}
			else if (InputManager.GetInputDown(id, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(id, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
			{
				if (0 <= _selectCursolIndex[id] - 1)
				{
					_selectCursolIndex[id]--;
				}
				else
				{
					_selectCursolIndex[id] = _userMapDataList[id].Count - 1;
				}
				SetRegionButton(id);
				_monitors[id].PushButton(5);
				SetShowDecideButton(id);
				_monitors[id].ListScroll(_selectCursolIndex[id]);
				SetInputLockInfo(id, 100f);
			}
			else if (_isEventOpen[id] && InputManager.GetButtonDown(id, InputManager.ButtonSetting.Button02))
			{
				if (IsCursorPositionCollabo(id))
				{
					if (_normalRegionIndex[id] < _userMapDataList[id].Count)
					{
						_selectCursolIndex[id] = _normalRegionIndex[id];
						SetInputLockInfo(id, 200f);
						_monitors[id].ListScroll(_selectCursolIndex[id]);
					}
				}
				else
				{
					_selectCursolIndex[id] = 0;
					SetInputLockInfo(id, 200f);
					_monitors[id].ListScroll(_selectCursolIndex[id]);
				}
				SetRegionButton(id);
				_monitors[id].PushButton(1);
				SetShowDecideButton(id);
			}
			else if (0 <= _eventBannerIndex[id] && !_userMapDataList[id][_selectCursolIndex[id]].IsEvent && InputManager.GetInputDown(id, InputManager.ButtonSetting.Button07, InputManager.TouchPanelArea.A7))
			{
				if (_eventBannerIndex[id] < _userMapDataList[id].Count)
				{
					_selectCursolIndex[id] = _eventBannerIndex[id];
					SetRegionButton(id);
					SetInputLockInfo(id, 200f);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, id);
					_monitors[id].ListScroll(_selectCursolIndex[id]);
				}
			}
			else if (CanVisitRegion(id, _selectCursolIndex[id]) && InputManager.GetButtonDown(id, InputManager.ButtonSetting.Button04))
			{
				_monitors[id].PushButton(3);
				if (IsInfinityRegion(id, _selectCursolIndex[id]) && !IsCompAllRegion(id) && !_userDatas[id].Detail.ContentBit.IsFlagOn(ContentBitID.FirstInfinityRegion))
				{
					_monitors[id].SetVisibleButton(false, 1, 2, 3, 5, 7);
					if (_monitors[id].IsActiveMission())
					{
						_monitors[id].SetVisibleButton(false, default(int));
						if (_monitors[id].IsViewMissionNotice())
						{
							_monitors[id].SetActiveMissionNoticeObject(isActive: false);
						}
					}
					container.processManager.SetVisibleTimer(id, isVisible: false);
					_userDatas[id].Detail.ContentBit.SetFlag(ContentBitID.FirstInfinityRegion, flag: true);
					container.processManager.EnqueueMessage(id, WindowMessageID.InfinityRegionFirst);
					_timer[id] = 10000f;
					_skipBorderTime[id] = _timer[id] - 3000f;
					_monitors[id].OpenInfoWindow();
					_subStates[id] = RegionSelectIndividualState.InfinityInfoWait;
				}
				else
				{
					SetInputLockInfo(id, 550f);
					RegionSelectDecide(id);
				}
			}
			else if (InputManager.GetInputDown(id, InputManager.ButtonSetting.Button08, InputManager.TouchPanelArea.A8))
			{
				_monitors[id].PushButton(7);
				_monitors[id].OpenSettingWindow();
				_subStates[id] = RegionSelectIndividualState.Setting;
				_monitors[id].SetVisibleButton(false, 1, 2, 3, 5);
				if (_monitors[id].IsActiveMission())
				{
					_monitors[id].SetVisibleButton(false, default(int));
					if (_monitors[id].IsViewMissionNotice())
					{
						_monitors[id].SetActiveMissionNoticeObject(isActive: false);
					}
				}
				_monitors[id].ChangeSettingButton(state: false);
			}
			else if (InputManager.GetInputDown(id, InputManager.ButtonSetting.Button01, InputManager.TouchPanelArea.A1) && _monitors[id].IsActiveMission())
			{
				_monitors[id].PushButton(0);
				_monitors[id].OpenMissionWindow();
				_subStates[id] = RegionSelectIndividualState.Mission;
				_monitors[id].SetVisibleButton(false, 1, 2, 3, 5, 7);
				_monitors[id].ChangeMissionButton(state: false);
			}
		}

		private void InputSettingState(int id)
		{
			if (InputManager.GetInputDown(id, InputManager.ButtonSetting.Button08, InputManager.TouchPanelArea.A8))
			{
				SetShowDecideButton(id);
				_monitors[id].SetVisibleButton(true, 2, 5);
				if (_isEventOpen[id])
				{
					_monitors[id].SetVisibleButton(true, 1);
				}
				if (_monitors[id].IsActiveMission())
				{
					_monitors[id].SetVisibleButton(true, default(int));
					_monitors[id].SetActiveMissionNoticeObject(_monitors[id].IsViewMissionNotice());
				}
				_monitors[id].ChangeSettingButton(state: true);
				_monitors[id].PushButton(7);
				_monitors[id].CloseSettingWindow();
				_subStates[id] = RegionSelectIndividualState.Update;
			}
			else if (InputManager.GetTouchPanelAreaDown(id, InputManager.TouchPanelArea.E2))
			{
				if (!Singleton<OperationManager>.Instance.IsIconPhotoDisable())
				{
					bool flag = !Singleton<UserDataManager>.Instance.GetUserData(id).Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.GotoIconPhotoShoot);
					_monitors[id].PressedToggle(1, flag);
					Singleton<UserDataManager>.Instance.GetUserData(id).Extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoIconPhotoShoot, flag);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, id);
				}
			}
			else if (InputManager.GetTouchPanelAreaDown(id, InputManager.TouchPanelArea.B2))
			{
				bool flag2 = !Singleton<UserDataManager>.Instance.GetUserData(id).Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.GotoCharaSelect);
				_monitors[id].PressedToggle(2, flag2);
				Singleton<UserDataManager>.Instance.GetUserData(id).Extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCharaSelect, flag2);
				_isgotoCharaSelect[id] = flag2;
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, id);
			}
			else if (InputManager.GetTouchPanelAreaDown(id, InputManager.TouchPanelArea.B3))
			{
				if (!Singleton<OperationManager>.Instance.IsUploadPhotoDisable())
				{
					bool flag3 = !Singleton<UserDataManager>.Instance.GetUserData(id).Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.PhotoAgree);
					_monitors[id].PressedToggle(3, flag3);
					Singleton<UserDataManager>.Instance.GetUserData(id).Extend.ExtendContendBit.SetFlag(ExtendContentBitID.PhotoAgree, flag3);
					GameManager.IsPhotoAgree = flag3;
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, id);
				}
			}
			else if (InputManager.GetTouchPanelAreaDown(id, InputManager.TouchPanelArea.E6) || InputManager.GetTouchPanelAreaLongPush(id, InputManager.TouchPanelArea.E6, 500L))
			{
				OptionHeadphonevolumeID headPhoneVolume = Singleton<UserDataManager>.Instance.GetUserData(id).Option.HeadPhoneVolume;
				if (headPhoneVolume - 1 >= OptionHeadphonevolumeID.Vol1)
				{
					headPhoneVolume--;
					_monitors[id].SetVolume(headPhoneVolume);
					SoundManager.SetHeadPhoneVolume(id, headPhoneVolume.GetValue());
					Singleton<UserDataManager>.Instance.GetUserData(id).Option.HeadPhoneVolume = headPhoneVolume;
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, id);
					SetInputLockInfo(id, 100f);
				}
				if (InputManager.GetTouchPanelAreaLongPush(id, InputManager.TouchPanelArea.E6, 500L))
				{
					_monitors[id].HoldMinusButton();
				}
				else
				{
					_monitors[id].PressedMinusButton();
				}
			}
			else if (InputManager.GetTouchPanelAreaDown(id, InputManager.TouchPanelArea.E4) || InputManager.GetTouchPanelAreaLongPush(id, InputManager.TouchPanelArea.E4, 500L))
			{
				OptionHeadphonevolumeID headPhoneVolume2 = Singleton<UserDataManager>.Instance.GetUserData(id).Option.HeadPhoneVolume;
				if (headPhoneVolume2 + 1 < OptionHeadphonevolumeID.End)
				{
					headPhoneVolume2++;
					_monitors[id].SetVolume(headPhoneVolume2);
					SoundManager.SetHeadPhoneVolume(id, headPhoneVolume2.GetValue());
					Singleton<UserDataManager>.Instance.GetUserData(id).Option.HeadPhoneVolume = headPhoneVolume2;
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_CURSOR, id);
					SetInputLockInfo(id, 100f);
				}
				if (InputManager.GetTouchPanelAreaLongPush(id, InputManager.TouchPanelArea.E4, 500L))
				{
					_monitors[id].HoldPlusButton();
				}
				else
				{
					_monitors[id].PressedPlusButton();
				}
			}
		}

		private void InputMissionState(int id)
		{
			if (InputManager.GetInputDown(id, InputManager.ButtonSetting.Button01, InputManager.TouchPanelArea.A1))
			{
				SetShowDecideButton(id);
				_monitors[id].SetVisibleButton(true, 2, 5, 7);
				if (_isEventOpen[id])
				{
					_monitors[id].SetVisibleButton(true, 1);
				}
				_monitors[id].ChangeMissionButton(state: true);
				_monitors[id].PushButton(0);
				_monitors[id].CloseMissionWindow();
				_subStates[id] = RegionSelectIndividualState.Update;
			}
		}

		private bool IsCursorPositionCollabo(int id)
		{
			return _selectCursolIndex[id] < _normalRegionIndex[id];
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
						Object.Destroy(_monitors[i].gameObject);
					}
				}
			}
			_monitors = null;
		}

		private List<UserMapData> SortUserMapData(List<UserMapData> userMapList, out int normalRegionIndex, out bool isEvent)
		{
			List<UserMapData> list = new List<UserMapData>();
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			List<int> list4 = new List<int>();
			List<int> list5 = new List<int>();
			foreach (UserMapData userMap in userMapList)
			{
				MapData mapData = Singleton<DataManager>.Instance.GetMapData(userMap.ID);
				if (!Singleton<EventManager>.Instance.IsOpenEvent(mapData.OpenEventId.id))
				{
					continue;
				}
				bool flag = false;
				for (int i = 0; i < mapData.TreasureExDatas.Count; i++)
				{
					int id = mapData.TreasureExDatas[i].TreasureId.id;
					if (Singleton<DataManager>.Instance.GetMapTreasureData(id) == null)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					if (userMap.IsEvent)
					{
						list2.Add(userMap.ID);
					}
					else if (userMap.IsInfinity)
					{
						list4.Add(userMap.ID);
					}
					else
					{
						list3.Add(userMap.ID);
					}
				}
			}
			normalRegionIndex = list2.Count;
			isEvent = 0 < list2.Count;
			list2.Sort((int a, int b) => b - a);
			list3.Sort((int a, int b) => b - a);
			list4.Sort();
			list5.AddRange(list2);
			list5.AddRange(list3);
			list5.AddRange(list4);
			foreach (int item in list5)
			{
				foreach (UserMapData userMap2 in userMapList)
				{
					if (userMap2.ID == item)
					{
						list.Add(userMap2);
						break;
					}
				}
			}
			return list;
		}

		private Queue<int> GenerateDiscoverList(List<UserMapData> userMapList, List<int> existIDList)
		{
			Queue<int> queue = new Queue<int>(userMapList.Count);
			foreach (UserMapData mapData in userMapList)
			{
				if (mapData.IsLock || mapData.IsFinishedOpening || 0 < mapData.Distance || (mapData.IsEvent && !GameManager.IsSpecialMap(mapData.ID)) || (mapData.IsEvent && mapData.IsFinishedOpening))
				{
					if (mapData.IsEvent && !GameManager.IsSpecialMap(mapData.ID))
					{
						mapData.IsFinishedOpening = true;
					}
				}
				else if (existIDList.FindIndex((int n) => n == mapData.ID) < 0)
				{
					queue.Enqueue(mapData.ID);
					mapData.IsFinishedOpening = true;
				}
			}
			return queue;
		}

		private int FirstFocusIndex(UserData userData, List<UserMapData> userMapList, Queue<int> discoverList, out int eventIndex)
		{
			eventIndex = -1;
			int num = -1;
			long num2 = 0L;
			long num3 = 0L;
			UserMapData userMapData = null;
			for (int i = 0; i < userMapList.Count; i++)
			{
				UserMapData userMapData2 = userMapList[i];
				if (!userMapData2.IsEvent || userMapData2.IsLock || userMapData2.IsComplete)
				{
					continue;
				}
				MapData mapData = Singleton<DataManager>.Instance.GetMapData(userMapData2.ID);
				if (mapData == null || !Singleton<EventManager>.Instance.IsNewEvent(mapData.OpenEventId.id))
				{
					continue;
				}
				long eventStartUnixTime = Singleton<EventManager>.Instance.GetEventStartUnixTime(mapData.OpenEventId.id);
				if (num2 > eventStartUnixTime)
				{
					continue;
				}
				num2 = eventStartUnixTime;
				if (num3 != eventStartUnixTime || userMapData == null || userMapData.ID <= userMapData2.ID)
				{
					long unixTime = TimeManager.GetUnixTime(userData.Detail.EventWatchedDate);
					if (Singleton<EventManager>.Instance.IsDateNewAndOpen(mapData.OpenEventId.id, unixTime))
					{
						num = i;
					}
					if (!GameManager.IsSpecialMap(userMapData2.ID))
					{
						eventIndex = i;
						userMapData = userMapData2;
						num3 = num2;
					}
				}
			}
			if (0 < discoverList.Count)
			{
				foreach (int id2 in discoverList)
				{
					if (GameManager.IsSpecialMap(id2))
					{
						int num4 = userMapList.FindIndex((UserMapData n) => n.ID == id2);
						if (num4 >= 0 && !userMapList[num4].IsLock && !userMapList[num4].IsComplete)
						{
							return num4;
						}
					}
				}
			}
			if (num >= 0)
			{
				return num;
			}
			if (0 < discoverList.Count)
			{
				if (userData.Detail.SelectMapID > 0)
				{
					int num5 = userMapList.FindIndex((UserMapData n) => n.ID == userData.Detail.SelectMapID);
					if (num5 >= 0 && !userMapList[num5].IsLock && !userMapList[num5].IsComplete)
					{
						return num5;
					}
				}
				foreach (int id in discoverList)
				{
					int num6 = userMapList.FindIndex((UserMapData n) => n.ID == id);
					if (num6 >= 0 && !userMapList[num6].IsLock && !userMapList[num6].IsComplete)
					{
						return num6;
					}
				}
			}
			int num7 = userMapList.FindIndex((UserMapData n) => n.ID == userData.Detail.SelectMapID);
			if (num7 >= 0 && !userMapList[num7].IsLock && !userMapList[num7].IsComplete)
			{
				return num7;
			}
			for (int j = 0; j < userMapList.Count; j++)
			{
				if (!userMapList[j].IsEvent && !userMapList[j].IsInfinity && !userMapList[j].IsLock && !userMapList[j].IsComplete)
				{
					return j;
				}
			}
			for (int k = 0; k < userMapList.Count; k++)
			{
				if (!userMapList[k].IsEvent && userMapList[k].IsInfinity && !userMapList[k].IsLock && !userMapList[k].IsComplete)
				{
					return k;
				}
			}
			return num;
		}

		private void ShowFirstMessage(int id, FirstInformationData message)
		{
			container.processManager.EnqueueMessage(id, message.MessageID);
			_timer[id] = 10000f;
			_skipBorderTime[id] = _timer[id] - (float)message.SkipButtonTime;
			SoundManager.PlayVoice(message.VoiceCue, id);
			_monitors[id].SetVisibleButton(false, 3, 7);
		}

		private bool CanVisitRegion(int id, int cursorIndex)
		{
			UserMapData userMapData = _userMapDataList[id][cursorIndex];
			if (!userMapData.IsLock)
			{
				return !userMapData.IsComplete;
			}
			return false;
		}

		private bool IsInfinityRegion(int id, int cursorIndex)
		{
			return _userMapDataList[id][cursorIndex].IsInfinity;
		}

		private bool IsCompAllRegion(int id)
		{
			bool result = true;
			foreach (UserMapData item in _userMapDataList[id])
			{
				if (!item.IsInfinity && !item.IsComplete)
				{
					result = false;
					break;
				}
			}
			return result;
		}

		private void SetShowDecideButton(int id)
		{
			if (CanVisitRegion(id, _selectCursolIndex[id]))
			{
				_monitors[id].SetVisibleButton(true, 3);
			}
			else
			{
				_monitors[id].SetVisibleButton(false, 3);
			}
		}

		private void RegionSelectDecide(int id)
		{
			UserMapData userMapData = _userMapDataList[id][_selectCursolIndex[id]];
			container.processManager.SetVisibleTimer(id, isVisible: false);
			_monitors[id].SetVisibleButton(false, 1, 2, 3, 5, 7);
			if (_monitors[id].IsActiveMission())
			{
				_monitors[id].SetVisibleButton(false, default(int));
				if (_monitors[id].IsViewMissionNotice())
				{
					_monitors[id].SetActiveMissionNoticeObject(isActive: false);
				}
			}
			_monitors[id].Decide();
			if (userMapData.Distance == 0)
			{
				MapData mapData = Singleton<DataManager>.Instance.GetMapData(userMapData.ID);
				if (mapData?.TreasureExDatas[0] != null && mapData.TreasureExDatas[0].Distance == 0)
				{
					_subStates[id] = RegionSelectIndividualState.RewardWait;
					MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(mapData.TreasureExDatas[0].TreasureId.id);
					switch (mapTreasureData.TreasureType)
					{
					case MapTreasureType.Character:
					{
						Singleton<UserDataManager>.Instance.GetUserData(id).AddCollections(UserData.Collection.Chara, mapTreasureData.CharacterId.id);
						SoundManager.PlayVoice(mapTreasureData.CharacterId.id switch
						{
							102 => Mai2.Voice_000001.Cue.VO_000239, 
							103 => Mai2.Voice_000001.Cue.VO_000241, 
							104 => Mai2.Voice_000001.Cue.VO_000240, 
							105 => Mai2.Voice_000001.Cue.VO_000242, 
							_ => Mai2.Voice_000001.Cue.VO_000145, 
						}, id);
						CharaData chara = Singleton<DataManager>.Instance.GetChara(mapTreasureData.CharacterId.id);
						Texture2D characterTexture2D = container.assetManager.GetCharacterTexture2D(mapTreasureData.CharacterId.id);
						Sprite chara2 = Sprite.Create(characterTexture2D, new Rect(0f, 0f, characterTexture2D.width, characterTexture2D.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
						_monitors[id].RewardCharaGetWindow(chara2, chara.name.str, OnCallbackReward);
						break;
					}
					case MapTreasureType.MusicNew:
					{
						Singleton<UserDataManager>.Instance.GetUserData(id).AddUnlockMusic(UserData.MusicUnlock.Base, mapTreasureData.MusicId.id);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, id);
						MusicData music = Singleton<DataManager>.Instance.GetMusic(mapTreasureData.MusicId.id);
						Texture2D jacketTexture2D = container.assetManager.GetJacketTexture2D(mapTreasureData.MusicId.id);
						Sprite jacket = Sprite.Create(jacketTexture2D, new Rect(0f, 0f, jacketTexture2D.width, jacketTexture2D.height), new Vector2(0.5f, 0.5f));
						_monitors[id].RewardMusicGetWindow(jacket, music.dataName, OnCallbackReward);
						break;
					}
					case MapTreasureType.NamePlate:
					{
						Singleton<UserDataManager>.Instance.GetUserData(id).AddCollections(UserData.Collection.Plate, mapTreasureData.NamePlate.id);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET_02, id);
						Texture2D plateTexture2D = container.assetManager.GetPlateTexture2D(mapTreasureData.NamePlate.id);
						Sprite plate = Sprite.Create(plateTexture2D, new Rect(0f, 0f, plateTexture2D.width, plateTexture2D.height), new Vector2(0.5f, 0.5f));
						_monitors[id].RewardNamePlateGetWindow(plate, mapTreasureData.NamePlate.str, OnCallbackReward);
						break;
					}
					case MapTreasureType.Frame:
					{
						Singleton<UserDataManager>.Instance.GetUserData(id).AddCollections(UserData.Collection.Frame, mapTreasureData.Frame.id);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET_02, id);
						Texture2D frameTexture2D = container.assetManager.GetFrameTexture2D(mapTreasureData.Frame.id);
						Sprite frame = Sprite.Create(frameTexture2D, new Rect(0f, 0f, frameTexture2D.width, frameTexture2D.height), new Vector2(0.5f, 0.5f));
						_monitors[id].RewardFrameGetWindow(frame, mapTreasureData.Frame.str, OnCallbackReward);
						break;
					}
					case MapTreasureType.Title:
					{
						Singleton<UserDataManager>.Instance.GetUserData(id).AddCollections(UserData.Collection.Title, mapTreasureData.Title.id);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET_02, id);
						int id3 = mapTreasureData.Title.id;
						TitleData title = Singleton<DataManager>.Instance.GetTitle(id3);
						if (title != null)
						{
							id3 = title.GetID();
						}
						else
						{
							id3 = -1;
						}
						Sprite icon2 = Resources.Load<Sprite>("Common/Sprites/Thumb/UI_CMN_Usertitle_Thumb");
						_monitors[id].RewardIconGetWindow(icon2, mapTreasureData.Title.str, OnCallbackReward);
						break;
					}
					case MapTreasureType.Icon:
					{
						Singleton<UserDataManager>.Instance.GetUserData(id).AddCollections(UserData.Collection.Icon, mapTreasureData.Icon.id);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET_02, id);
						int id2 = mapTreasureData.Icon.id;
						id2 = Singleton<DataManager>.Instance.GetIcon(id2)?.GetID() ?? (-1);
						Texture2D iconTexture2D = container.assetManager.GetIconTexture2D(id, id2);
						Sprite icon = Sprite.Create(iconTexture2D, new Rect(0f, 0f, iconTexture2D.width, iconTexture2D.height), new Vector2(0.5f, 0.5f));
						_monitors[id].RewardIconGetWindow(icon, mapTreasureData.Icon.str, OnCallbackReward);
						break;
					}
					case MapTreasureType.LevelUpAll:
					case MapTreasureType.Otomodachi:
					case MapTreasureType.MapTaskMusic:
					case MapTreasureType.Challenge:
						break;
					}
				}
				else
				{
					_subStates[id] = RegionSelectIndividualState.ToDecide;
				}
			}
			else
			{
				_subStates[id] = RegionSelectIndividualState.ToDecide;
			}
		}

		private void OnCallbackReward(int id)
		{
			_subStates[id] = RegionSelectIndividualState.ToDecide;
			int num = ((id == 0) ? 1 : 0);
			if (_subStates[num] <= RegionSelectIndividualState.RewardWait)
			{
				container.processManager.EnqueueMessage(id, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
			}
		}

		private int GetRegionDivertIndex(int id)
		{
			int num = -1;
			foreach (UserMapData item in _userMapDataList[id])
			{
				num++;
				if (!item.IsEvent && !item.IsLock && !item.IsComplete)
				{
					return num;
				}
			}
			num = -1;
			foreach (UserMapData item2 in _userMapDataList[id])
			{
				num++;
				if (item2.IsEvent && !item2.IsLock && !item2.IsComplete)
				{
					return num;
				}
			}
			return GetDefaultRegionIndex(id);
		}

		private int GetDefaultRegionIndex(int id)
		{
			for (int i = 0; i < _userMapDataList[id].Count; i++)
			{
				if (_userMapDataList[id][i].ID == 250005)
				{
					return i;
				}
			}
			return -1;
		}

		private void Decide(int id)
		{
			_userDatas[id].Detail.SelectMapID = _userMapDataList[id][_selectCursolIndex[id]].ID;
			SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000065, id);
			int num = ((id == 0) ? 1 : 0);
			if (_subStates[num] <= RegionSelectIndividualState.RewardWait)
			{
				container.processManager.EnqueueMessage(id, WindowMessageID.PlayPreparationWait, WindowPositionID.Middle);
			}
			_subStates[id] = RegionSelectIndividualState.Wait;
			if (_subStates[id] == RegionSelectIndividualState.Wait && _subStates[num] == RegionSelectIndividualState.Wait)
			{
				_subStates[id] = RegionSelectIndividualState.Release;
				_subStates[num] = RegionSelectIndividualState.Release;
				_timer[0] = 0f;
				_state = RegionSelectState.ToRelease;
			}
		}

		public void TimeUp()
		{
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_subStates[i] <= RegionSelectIndividualState.Mission)
				{
					if (!CanVisitRegion(i, _selectCursolIndex[i]))
					{
						_selectCursolIndex[i] = GetRegionDivertIndex(i);
						_monitors[i].ListScroll(_selectCursolIndex[i]);
						_timer[i] = 500f;
						_subStates[i] = RegionSelectIndividualState.FocusRegionList;
					}
					else
					{
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, _monitors[i].MonitorIndex);
						RegionSelectDecide(i);
					}
				}
			}
		}

		private void Finish()
		{
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_userDatas[i].IsNewUser())
				{
					_isgotoCharaSelect[i] = false;
				}
			}
			GameManager.IsGotoCharacterSelect = _isgotoCharaSelect[0] || _isgotoCharaSelect[1];
			bool isSkipProcess = !GameManager.IsGotoCharacterSelect;
			container.processManager.ClearTimeoutAction();
			for (int j = 0; j < _monitors.Length; j++)
			{
				container.processManager.CloseWindow(j);
				Singleton<MapMaster>.Instance.CreateUserDataMapList(j);
				if (_userDatas[j].IsEntry)
				{
					GameManager.IsPhotoAgree |= Singleton<UserDataManager>.Instance.GetUserData(j).Extend.ExtendContendBit.IsFlagOn(ExtendContentBitID.PhotoAgree);
				}
				_monitors[j].SetVisibleButton(false, 3, 5, 7);
				if (_monitors[j].IsActiveMission())
				{
					_monitors[j].SetVisibleButton(false, default(int));
					if (_monitors[j].IsViewMissionNotice())
					{
						_monitors[j].SetActiveMissionNoticeObject(isActive: false);
					}
				}
				MechaManager.LedIf[j].ButtonLedReset();
			}
			if ((_userDatas[0].IsEntry && !_userDatas[0].IsGuest()) || (_userDatas[1].IsEntry && !_userDatas[1].IsGuest()))
			{
				container.processManager.AddProcess(new FadeProcess(container, this, new CharacterSelectProces(container, isSkipProcess)), 50);
				return;
			}
			container.processManager.AddProcess(new GetMusicProcess(container), 50);
			container.processManager.ReleaseProcess(this);
		}

		private void SetToggleButton(int id)
		{
			UserMapData userMapData = _userMapDataList[id][_selectCursolIndex[id]];
			if (userMapData.IsLock || userMapData.IsComplete)
			{
				if (_isShowToggleButton[id])
				{
					_isShowToggleButton[id] = false;
					_monitors[id].SetActiveToggleButton(isActive: false, _isgotoCharaSelect[id]);
				}
			}
			else if (!_isShowToggleButton[id])
			{
				_isShowToggleButton[id] = true;
				_monitors[id].SetActiveToggleButton(isActive: true, _isgotoCharaSelect[id]);
			}
		}

		private void SetRegionButton(int id)
		{
			UserMapData userMapData = _userMapDataList[id][_selectCursolIndex[id]];
			_monitors[id].ChangeRegionButtonState(userMapData.IsEvent);
			if (0 <= _eventBannerIndex[id])
			{
				_monitors[id].SetActiveEventBanner(!userMapData.IsEvent);
			}
		}

		private bool IsTravel(int id)
		{
			foreach (UserMapData item in _userMapDataList[id])
			{
				if (item.IsLock || item.IsComplete)
				{
					return true;
				}
			}
			return false;
		}

		public List<UserMapData> GetUserMapDatas(int index)
		{
			return _userMapDataList[index];
		}

		public int SelectCursolIndex(int index)
		{
			return _selectCursolIndex[index];
		}
	}
}
