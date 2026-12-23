using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Mai2.Voice_Partner_000001;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Monitor.LoginBonus;
using Process;
using Process.CardMakerInfo;
using UnityEngine;
using Util;

public class CollectionProcess : ProcessBase, ICollectionProcess, ICollectionGenreIDList, ITitleList, IIconList, INamePlateList, IPartnerList, IPartnerClosenessList, IFrameList, IShopItemList
{
	private enum Sequence : byte
	{
		Init,
		Start,
		Update,
		GuestWait,
		Released,
		EndWait
	}

	public enum SubSequence : byte
	{
		SelectCollectionType,
		Title,
		Icon,
		NamePlate,
		Frame,
		Prtner,
		Shop,
		ShopPartnerGetWindow,
		ShopPartnerSetDialog,
		PartnerPresent,
		PartnerPresentConfirm,
		PartnerPresentReward,
		Exit,
		ExitLeft,
		Information,
		AimeInfo,
		Max
	}

	private enum PresentChangeNum
	{
		Change1 = 1,
		Change10 = 10
	}

	public enum CannotBuyItemReason
	{
		None,
		Invalid,
		PartnerRoomCard,
		NotEnoughMaiMaile,
		ZeroItemStock,
		UserMaxStock
	}

	public class ShopItemStock
	{
		public int id;

		public int stock;

		public ShopItemStock(int _id, int _stock)
		{
			id = _id;
			stock = _stock;
		}
	}

	private CollectionMonitor[] _monitors;

	private Sequence _sequence;

	private SubSequence[] _subSequence;

	private CollectionGenreID[] _currentCollectionType;

	private bool[] _isEntry;

	private CollectionInfo[] _icon;

	private CollectionInfo[] _title;

	private CollectionInfo[] _plate;

	private CollectionInfo[] _partner;

	private CollectionInfo[] _frame;

	private CollectionInfo[] _shopItem;

	private Stopwatch[] _timer;

	private int[] _totalCollectionNum;

	private float _timeCounter;

	private float[] SlideScrollTimer;

	protected int[] SlideScrollCount;

	protected bool[] SlideScrollToRight;

	protected float[] SlideScrollTime;

	private bool[] _isScrollInputLock;

	public const uint WindowTimeOut = 10000u;

	public const uint WindowInputWait = 3000u;

	private bool[] _isTrialSetting;

	private bool[] _isGuest;

	private bool _gotoNextProcessCalled;

	private bool[] _waitMessageShowed;

	private int[] _tempCollectionId;

	private ShopPartnerGetWindow.State[] shopGetPartnerWindowState = new ShopPartnerGetWindow.State[2];

	private int[] presentNum = new int[2];

	private int[] longPushCount = new int[2];

	private const int longPushCountMax = 5;

	private float[] presentRoomButtonUiInWaitTime = new float[2];

	private const float partnerRoomPlayEntryVoiceWaitTime = 0.8f;

	private bool[] buttonFadeIn = new bool[2];

	private int[] touchCounter = new int[2];

	private const int needTouchNum = 2;

	private float[] touchWaitTimer = new float[2];

	private const float touchWaitTime = 2.5f;

	private const string TITLE_SPRITE_PATH = "Common/Sprites/Thumb/UI_CMN_Usertitle_Thumb";

	private const long rewardAnimTimeMax = 14000L;

	private const long rewardAnimTimeSkip = 1000L;

	private long rewardAnimTimer;

	private bool canSkip;

	private float[] closeWindowTimer = new float[2];

	private const float windowTimeOut = 1f;

	private const float shopPartnerGetWindowWaitTime = 1.45f;

	private bool[] forceDisableAllButton = new bool[2];

	private List<ShopItemStock> shopItemStocks = new List<ShopItemStock>();

	private ShopSetPartnerDialog.State[] shopSetPartnerDialogState = new ShopSetPartnerDialog.State[2];

	private int[] shopSetPartnerDialogPartnerId = new int[2];

	private bool[] changePartner = new bool[2];

	private const int MaxNewCollectionNum = 10;

	private const int MaxFavoriteCollectionNum = 30;

	private const string NewGetGenreName = "新規獲得";

	public int CurrentIconIndex(int monitorId)
	{
		return _icon[monitorId].Index;
	}

	public int CurrentTitleIndex(int monitorId)
	{
		return _title[monitorId].Index;
	}

	public int CurrentPlateIndex(int monitorId)
	{
		return _plate[monitorId].Index;
	}

	public int CurrentPartnerIndex(int monitorId)
	{
		return _partner[monitorId].Index;
	}

	public int CurrentFrameIndex(int monitorId)
	{
		return _frame[monitorId].Index;
	}

	public int CurrentShopItemIndex(int monitorId)
	{
		return _shopItem[monitorId].Index;
	}

	public CollectionGenreID CurrentColletionType(int monitorId)
	{
		return _currentCollectionType[monitorId];
	}

	public SubSequence CurrentSubSequence(int monitorId)
	{
		return _subSequence[monitorId];
	}

	public int GetTotalCollectionNum(int monitorId)
	{
		return _totalCollectionNum[monitorId];
	}

	public CollectionProcess(ProcessDataContainer dataContainer)
		: base(dataContainer)
	{
	}

	public override void OnAddProcess()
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
				UnityEngine.Object.Destroy(_monitors[i].gameObject);
			}
		}
	}

	public override void OnStart()
	{
		GameObject prefs = Resources.Load<GameObject>("Process/Collection/CollectionProcess");
		_monitors = new CollectionMonitor[2]
		{
			CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<CollectionMonitor>(),
			CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<CollectionMonitor>()
		};
		_sequence = Sequence.Init;
		_subSequence = new SubSequence[_monitors.Length];
		_currentCollectionType = new CollectionGenreID[_monitors.Length];
		_isEntry = new bool[_monitors.Length];
		_totalCollectionNum = new int[_monitors.Length];
		_icon = new CollectionInfo[2]
		{
			new CollectionInfo(),
			new CollectionInfo()
		};
		_title = new CollectionInfo[2]
		{
			new CollectionInfo(),
			new CollectionInfo()
		};
		_plate = new CollectionInfo[2]
		{
			new CollectionInfo(),
			new CollectionInfo()
		};
		_partner = new CollectionInfo[2]
		{
			new CollectionInfo(),
			new CollectionInfo()
		};
		_frame = new CollectionInfo[2]
		{
			new CollectionInfo(),
			new CollectionInfo()
		};
		_shopItem = new CollectionInfo[2]
		{
			new CollectionInfo(),
			new CollectionInfo()
		};
		_timer = new Stopwatch[2]
		{
			new Stopwatch(),
			new Stopwatch()
		};
		SlideScrollTimer = new float[2];
		SlideScrollCount = new int[2];
		SlideScrollToRight = new bool[2];
		SlideScrollTime = new float[2];
		_isScrollInputLock = new bool[2];
		_isTrialSetting = new bool[2];
		_isGuest = new bool[2];
		_gotoNextProcessCalled = false;
		_waitMessageShowed = new bool[2];
		_tempCollectionId = new int[2] { -1, -1 };
		LoadCollectionData();
		LoadShopItemData();
		bool flag = false;
		for (int i = 0; i < _monitors.Length; i++)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
			_monitors[i].PrevInit(this, container.assetManager);
			_isEntry[i] = userData.IsEntry && userData.UserType != UserData.UserIDType.Guest;
			if (_isEntry[i])
			{
				if (userData.Detail.ContentBit.IsFlagOn(ContentBitID.FirstCollecitonCustom))
				{
					_subSequence[i] = SubSequence.SelectCollectionType;
					SetInputLockInfo(i, 2000f);
				}
				else
				{
					_subSequence[i] = SubSequence.Information;
					EnqueueMessage(i, WindowMessageID.CollectionCustomFirst);
					_timer[i].Restart();
					SetInputLockInfo(i, 3000f);
					userData.Detail.ContentBit.SetFlag(ContentBitID.FirstCollecitonCustom, flag: true);
				}
				flag = true;
				CollectionGenreID collectionGenreID = (IsHaveNewTitle(i) ? CollectionGenreID.Title : (IsHaveNewIcon(i) ? CollectionGenreID.Icon : (IsHaveNewNamePlate(i) ? CollectionGenreID.Plate : (IsHaveNewFrame(i) ? CollectionGenreID.Frame : (IsHaveNewPartner(i) ? CollectionGenreID.Partner : (Singleton<MissionManager>.Instance.IsMissionClear[i] ? CollectionGenreID.Shop : CollectionGenreID.Exit))))));
				_currentCollectionType[i] = collectionGenreID;
				if (Singleton<KaleidxScopeManager>.Instance.IsLoseEventWatched())
				{
					_currentCollectionType[i] = CollectionGenreID.Title;
				}
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50012));
				container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20030, i, false));
			}
			else
			{
				_subSequence[i] = SubSequence.Max;
				_isGuest[i] = true;
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && Singleton<UserDataManager>.Instance.GetUserData(i).UserType == UserData.UserIDType.Guest)
				{
					_monitors[i].SetVisibleBlur(isActive: true);
					container.processManager.EnqueueMessage(i, WindowMessageID.AimeUseNotice, WindowPositionID.Middle);
					if (GameManager.IsKaleidxScopeMode)
					{
						if (!Singleton<KaleidxScopeManager>.Instance.IsLoseEventWatched())
						{
							SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000163, i);
						}
					}
					else
					{
						SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000163, i);
					}
				}
				else if (GameManager.IsPlayedTrial)
				{
					if (!_isTrialSetting[i])
					{
						switch (i)
						{
						case 0:
							container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20009));
							break;
						case 1:
							container.processManager.SendMessage(new Message(ProcessType.PleaseWaitProcess, 20010));
							break;
						}
						_isTrialSetting[i] = true;
					}
					container.processManager.EnqueueMessage(i, WindowMessageID.AimeUseNotice, WindowPositionID.Middle);
				}
			}
			_monitors[i].Initialize(i, _isEntry[i], _subSequence[i]);
			if (_currentCollectionType[i] != CollectionGenreID.Exit && _currentCollectionType[i] != 0)
			{
				_monitors[i].SetVisibleExitImage(isActive: true);
			}
		}
		GC.Collect();
		container.processManager.NotificationFadeIn();
		if (!flag)
		{
			_sequence = Sequence.GuestWait;
		}
		else
		{
			for (int j = 0; j < _monitors.Length; j++)
			{
				if (_isGuest[j])
				{
					_monitors[j].timeUp = true;
				}
			}
		}
		_timeCounter = 0f;
		for (int k = 0; k < _monitors.Length; k++)
		{
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30012, k, false));
		}
	}

	private void LoadCollectionData(int monitorId)
	{
		CreateTitleData(monitorId);
		CreateIconData(monitorId);
		CreatePlateData(monitorId);
		CreatePartnerData(monitorId);
		CreateFrameData(monitorId);
		_totalCollectionNum[monitorId] = 0;
		_totalCollectionNum[monitorId] += GetAllTitleNum(monitorId);
		_totalCollectionNum[monitorId] += GetAllIconNum(monitorId);
		_totalCollectionNum[monitorId] += GetAllPlateNum(monitorId);
		_totalCollectionNum[monitorId] += GetAllPartnerNum(monitorId);
		_totalCollectionNum[monitorId] += GetAllFrameNum(monitorId);
	}

	private void LoadCollectionDataSelectable(int monitorId, bool createTitle, bool createIcon, bool createPlate, bool createPartner, bool createFrame)
	{
		if (createTitle)
		{
			CreateTitleData(monitorId);
		}
		if (createIcon)
		{
			CreateIconData(monitorId);
		}
		if (createPlate)
		{
			CreatePlateData(monitorId);
		}
		if (createPartner)
		{
			CreatePartnerData(monitorId);
		}
		if (createFrame)
		{
			CreateFrameData(monitorId);
		}
		_totalCollectionNum[monitorId] = 0;
		_totalCollectionNum[monitorId] += GetAllTitleNum(monitorId);
		_totalCollectionNum[monitorId] += GetAllIconNum(monitorId);
		_totalCollectionNum[monitorId] += GetAllPlateNum(monitorId);
		_totalCollectionNum[monitorId] += GetAllPartnerNum(monitorId);
		_totalCollectionNum[monitorId] += GetAllFrameNum(monitorId);
	}

	private void LoadCollectionData()
	{
		for (int i = 0; i < _monitors.Length; i++)
		{
			CreateTitleData(i);
			CreateIconData(i);
			CreatePlateData(i);
			CreatePartnerData(i);
			CreateFrameData(i);
			_totalCollectionNum[i] = 0;
			_totalCollectionNum[i] += GetAllTitleNum(i);
			_totalCollectionNum[i] += GetAllIconNum(i);
			_totalCollectionNum[i] += GetAllPlateNum(i);
			_totalCollectionNum[i] += GetAllPartnerNum(i);
			_totalCollectionNum[i] += GetAllFrameNum(i);
		}
	}

	private void LoadShopItemData()
	{
		for (int i = 0; i < _monitors.Length; i++)
		{
			CreateShopData(i);
		}
	}

	public override void OnUpdate()
	{
		for (int i = 0; i < _monitors.Length; i++)
		{
			_ = _isEntry[i];
		}
		base.OnUpdate();
		switch (_sequence)
		{
		case Sequence.Init:
			_sequence = Sequence.Start;
			break;
		case Sequence.Start:
		{
			Action both = delegate
			{
				TimeUpAll();
			};
			container.processManager.PrepareTimer(60, 0, isEntry: false, both);
			container.processManager.SetCompleteOneSide(TimeUp);
			for (int l = 0; l < _monitors.Length; l++)
			{
				if (_isEntry[l])
				{
					_monitors[l]._initGenreID = _currentCollectionType[l];
					_monitors[l].StartAnimation(_currentCollectionType[l], _subSequence[l]);
					if (_subSequence[l] == SubSequence.Information)
					{
						if (GameManager.IsKaleidxScopeMode)
						{
							if (!Singleton<KaleidxScopeManager>.Instance.IsLoseEventWatched())
							{
								SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000227, l);
							}
						}
						else
						{
							SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000227, l);
						}
					}
					else if (GameManager.IsKaleidxScopeMode)
					{
						if (!Singleton<KaleidxScopeManager>.Instance.IsLoseEventWatched())
						{
							SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000156, l);
						}
					}
					else
					{
						SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000156, l);
					}
					if (Singleton<UserDataManager>.Instance.GetUserData(l).IsGuest())
					{
						container.processManager.SetVisibleTimer(l, isVisible: false);
					}
				}
				else
				{
					container.processManager.SetVisibleTimer(l, isVisible: false);
				}
			}
			_sequence = Sequence.Update;
			break;
		}
		case Sequence.Update:
		{
			int num = 0;
			for (int k = 0; k < _subSequence.Length; k++)
			{
				if (_monitors[k].timeUp && !_monitors[k].partnerRoomRewardWindowOpened && !_monitors[k].shopPartnerWindowOpened)
				{
					_subSequence[k] = SubSequence.Max;
					if (_subSequence.Count((SubSequence sub) => sub == SubSequence.Max) <= 1 && !_waitMessageShowed[k] && !_isGuest[k])
					{
						EnqueueMessage(k, WindowMessageID.PlayPreparationWait);
						_waitMessageShowed[k] = true;
					}
					_monitors[k].SetVisibleBlur(isActive: true);
					num++;
				}
			}
			if (num == _subSequence.Length && !_gotoNextProcessCalled)
			{
				GotoNextProcess();
				_gotoNextProcessCalled = true;
			}
			break;
		}
		case Sequence.GuestWait:
			_timeCounter += Time.deltaTime;
			if (_timeCounter >= 5f)
			{
				GotoNextProcess();
			}
			break;
		case Sequence.Released:
			_timeCounter += Time.deltaTime;
			if (_timeCounter >= 0.5f)
			{
				_timeCounter = 0f;
				container.processManager.AddProcess(new FadeProcess(container, this, new CardMakerInfoProcess(container), FadeProcess.FadeType.Type3), 50);
				container.processManager.SetVisibleTimers(isVisible: false);
				for (int j = 0; j < _monitors.Length; j++)
				{
					_isTrialSetting[j] = false;
				}
				_sequence = Sequence.EndWait;
			}
			break;
		}
		for (int m = 0; m < _monitors.Length; m++)
		{
			if (_isEntry[m])
			{
				_monitors[m].ViewUpdate();
			}
		}
	}

	public override void OnLateUpdate()
	{
	}

	private void InputInformationSequence(int monitorId)
	{
		if (!InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04) && _timer[monitorId].ElapsedMilliseconds <= 10000)
		{
			return;
		}
		_subSequence[monitorId] = SubSequence.SelectCollectionType;
		SetInputLockInfo(monitorId, 550f);
		container.processManager.CloseWindow(monitorId);
		_monitors[monitorId].SetVisibleBlur(isActive: false);
		_monitors[monitorId].InformationToCollection();
		container.processManager.IsTimeCounting(monitorId, isTimeCount: true);
		if (GameManager.IsKaleidxScopeMode)
		{
			if (!Singleton<KaleidxScopeManager>.Instance.IsLoseEventWatched())
			{
				SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000156, monitorId);
			}
		}
		else
		{
			SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000156, monitorId);
		}
	}

	private void InputCollectionTypeSequence(int monitorId)
	{
		if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3))
		{
			if (_currentCollectionType[monitorId] + 1 < CollectionGenreID.End)
			{
				_currentCollectionType[monitorId]++;
				_monitors[monitorId].ScrollCollectionListLeft(isLongTap: false);
				_monitors[monitorId].SetCollectionGenreIDListButton(_currentCollectionType[monitorId]);
				_monitors[monitorId].SetSelectorBaseColorWithoutAnimation(_currentCollectionType[monitorId]);
				if (_currentCollectionType[monitorId] == CollectionGenreID.Shop && _shopItem[monitorId].TabData.Count == 0)
				{
					_monitors[monitorId].SetVisibleButton(false, 2);
				}
				else
				{
					_monitors[monitorId].SetVisibleButton(true, 2);
				}
				CheckButton(monitorId);
				_monitors[monitorId].SetCollectionAcquisitionPlate(SubSequence.SelectCollectionType);
			}
		}
		else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6))
		{
			if (_currentCollectionType[monitorId] - 1 >= CollectionGenreID.ExitLeft)
			{
				_currentCollectionType[monitorId]--;
				_monitors[monitorId].ScrollCollectionListRight(isLongTap: false);
				_monitors[monitorId].SetCollectionGenreIDListButton(_currentCollectionType[monitorId]);
				_monitors[monitorId].SetSelectorBaseColorWithoutAnimation(_currentCollectionType[monitorId]);
				if (_currentCollectionType[monitorId] == CollectionGenreID.Shop && _shopItem[monitorId].TabData.Count == 0)
				{
					_monitors[monitorId].SetVisibleButton(false, 2);
				}
				else
				{
					_monitors[monitorId].SetVisibleButton(true, 2);
				}
				CheckButton(monitorId);
				_monitors[monitorId].SetCollectionAcquisitionPlate(SubSequence.SelectCollectionType);
			}
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B1, InputManager.TouchPanelArea.B8))
		{
			if (_currentCollectionType[monitorId] != 0 && _currentCollectionType[monitorId] + 1 < CollectionGenreID.End)
			{
				SkipExit(monitorId);
			}
		}
		else
		{
			if (!InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04) || (_currentCollectionType[monitorId] == CollectionGenreID.Shop && _shopItem[monitorId].TabData.Count == 0) || (_currentCollectionType[monitorId] >= CollectionGenreID.Title && _currentCollectionType[monitorId] <= CollectionGenreID.Shop && Singleton<KaleidxScopeManager>.Instance.IsLoseEventWatched(monitorId)))
			{
				return;
			}
			SubSequence subSequence = ConvertToSubSequence(_currentCollectionType[monitorId]);
			_subSequence[monitorId] = subSequence;
			if (SubSequence.Exit == subSequence || SubSequence.ExitLeft == subSequence)
			{
				container.processManager.ForceTimeUp(monitorId);
				TimeUp(monitorId);
				_monitors[monitorId].SetActiveButtonAnimation(2);
			}
			else
			{
				_monitors[monitorId].ChangeSubSequence(subSequence);
				switch (subSequence)
				{
				case SubSequence.Icon:
					_icon[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipIconID);
					break;
				case SubSequence.Title:
					_title[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipTitleID);
					break;
				case SubSequence.NamePlate:
					_plate[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPlateID);
					break;
				case SubSequence.Prtner:
					_partner[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPartnerID);
					break;
				case SubSequence.Frame:
					_frame[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipFrameID);
					break;
				case SubSequence.Shop:
					_monitors[monitorId].InitalizeShopMonitor();
					InitalizeShop(monitorId);
					CheckShopButton(monitorId);
					break;
				}
			}
			SetInputLockInfo(monitorId, 550f);
		}
	}

	public void SetCurrentCollectionType(int monitorId, CollectionGenreID collectionGenreID)
	{
		_currentCollectionType[monitorId] = collectionGenreID;
	}

	private void SlideScrollRight(int monitorId, ref CollectionInfo info)
	{
		SetInputLockInfo(monitorId, 100f);
		_isScrollInputLock[monitorId] = true;
		SlideScrollToRight[monitorId] = true;
		SlideScrollTime[monitorId] = 50f;
		for (int num = -1; num >= -10; num--)
		{
			bool flag = false;
			int overCount;
			switch (_subSequence[monitorId])
			{
			case SubSequence.Icon:
				flag = IsIconBoundary(monitorId, num, out overCount);
				break;
			case SubSequence.NamePlate:
				flag = IsPlateBoundary(monitorId, num, out overCount);
				break;
			case SubSequence.Title:
				flag = IsTitleBoundary(monitorId, num, out overCount);
				break;
			case SubSequence.Prtner:
				flag = IsPartnerBoundary(monitorId, num, out overCount);
				break;
			case SubSequence.Frame:
				flag = IsFrameBoundary(monitorId, num, out overCount);
				break;
			case SubSequence.Shop:
				flag = IsShopItemBoundary(monitorId, num, out overCount);
				break;
			}
			if (flag)
			{
				break;
			}
			SlideScrollCount[monitorId]++;
		}
		SlideScrollCount[monitorId]--;
		SlideScrollUpdate(monitorId, ref info);
	}

	private void SlideScrollLeft(int monitorId, ref CollectionInfo info)
	{
		SetInputLockInfo(monitorId, 100f);
		_isScrollInputLock[monitorId] = true;
		SlideScrollToRight[monitorId] = false;
		for (int i = 1; i <= 10; i++)
		{
			bool flag = false;
			int overCount;
			switch (_subSequence[monitorId])
			{
			case SubSequence.Icon:
				flag = IsIconBoundary(monitorId, i, out overCount);
				break;
			case SubSequence.NamePlate:
				flag = IsPlateBoundary(monitorId, i, out overCount);
				break;
			case SubSequence.Title:
				flag = IsTitleBoundary(monitorId, i, out overCount);
				break;
			case SubSequence.Prtner:
				flag = IsPartnerBoundary(monitorId, i, out overCount);
				break;
			case SubSequence.Frame:
				flag = IsFrameBoundary(monitorId, i, out overCount);
				break;
			case SubSequence.Shop:
				flag = IsShopItemBoundary(monitorId, i, out overCount);
				break;
			}
			if (flag)
			{
				break;
			}
			SlideScrollCount[monitorId]++;
		}
		SlideScrollTime[monitorId] = 50f;
		SlideScrollCount[monitorId]--;
		SlideScrollUpdate(monitorId, ref info);
	}

	private void SlideScrollUpdate(int monitorId, ref CollectionInfo info)
	{
		if (SlideScrollToRight[monitorId])
		{
			info.CollectionListRight(isLongTap: true);
		}
		else
		{
			info.CollectionListLeft(isLongTap: true);
		}
	}

	private void SkipExit(int monitorId)
	{
		SetInputLockInfo(monitorId, 100f);
		_isScrollInputLock[monitorId] = true;
		SlideScrollToRight[monitorId] = false;
		SlideScrollTime[monitorId] = 50f;
		SlideScrollCount[monitorId] = (int)(7 - _currentCollectionType[monitorId] - 1);
		SkipExitUpdate(monitorId);
	}

	private void SkipExitUpdate(int monitorId)
	{
		_currentCollectionType[monitorId]++;
		_monitors[monitorId].ScrollCollectionListLeft(isLongTap: false);
		_monitors[monitorId].SetCollectionGenreIDListButton(_currentCollectionType[monitorId]);
		_monitors[monitorId].SetSelectorBaseColorWithoutAnimation(_currentCollectionType[monitorId]);
		if (_currentCollectionType[monitorId] == CollectionGenreID.Exit || _currentCollectionType[monitorId] == CollectionGenreID.ExitLeft)
		{
			_monitors[monitorId].SetVisibleExitImage(isActive: false);
			CheckButton(monitorId);
		}
	}

	protected override void UpdateInput(int monitorId)
	{
		if (!_isEntry[monitorId] || _sequence == Sequence.Init || _sequence == Sequence.Start)
		{
			return;
		}
		if (_isScrollInputLock[monitorId])
		{
			SlideScrollTimer[monitorId] += GameManager.GetGameMSecAdd();
			if (!(SlideScrollTimer[monitorId] > 100f - SlideScrollTime[monitorId]))
			{
				return;
			}
			SlideScrollTimer[monitorId] = 0f;
			if (SlideScrollCount[monitorId] > 0)
			{
				SlideScrollCount[monitorId]--;
				switch (_subSequence[monitorId])
				{
				case SubSequence.Icon:
					SlideScrollUpdate(monitorId, ref _icon[monitorId]);
					break;
				case SubSequence.NamePlate:
					SlideScrollUpdate(monitorId, ref _plate[monitorId]);
					break;
				case SubSequence.Title:
					SlideScrollUpdate(monitorId, ref _title[monitorId]);
					break;
				case SubSequence.Prtner:
					SlideScrollUpdate(monitorId, ref _partner[monitorId]);
					break;
				case SubSequence.Frame:
					SlideScrollUpdate(monitorId, ref _frame[monitorId]);
					break;
				case SubSequence.Shop:
					SlideScrollUpdate(monitorId, ref _shopItem[monitorId]);
					break;
				case SubSequence.SelectCollectionType:
				case SubSequence.Information:
					SkipExitUpdate(monitorId);
					break;
				case SubSequence.ShopPartnerGetWindow:
				case SubSequence.ShopPartnerSetDialog:
				case SubSequence.PartnerPresent:
				case SubSequence.PartnerPresentConfirm:
				case SubSequence.PartnerPresentReward:
				case SubSequence.Exit:
				case SubSequence.ExitLeft:
					break;
				}
			}
			else
			{
				SlideScrollTime[monitorId] = 0f;
				_isScrollInputLock[monitorId] = false;
			}
			return;
		}
		switch (_subSequence[monitorId])
		{
		case SubSequence.Information:
			InputInformationSequence(monitorId);
			break;
		case SubSequence.SelectCollectionType:
			InputCollectionTypeSequence(monitorId);
			break;
		case SubSequence.Icon:
			InputIconSequence(monitorId);
			break;
		case SubSequence.NamePlate:
			InputNamePlateSequence(monitorId);
			break;
		case SubSequence.Title:
			InputTitleSequence(monitorId);
			break;
		case SubSequence.Prtner:
			InputPartnerSequence(monitorId);
			break;
		case SubSequence.Frame:
			InputFrameSequence(monitorId);
			break;
		case SubSequence.Shop:
			InputShopSequence(monitorId);
			UpdateShop(monitorId);
			break;
		case SubSequence.ShopPartnerGetWindow:
			InputGetPartnerWindowSequence(monitorId);
			UpdateGetPartnerWindow(monitorId);
			break;
		case SubSequence.ShopPartnerSetDialog:
			InputSetPartnerDialogSequence(monitorId);
			UpdateSetPartnerDialog(monitorId);
			break;
		case SubSequence.PartnerPresent:
			InputPartnerPresentSequence(monitorId);
			UpdatePartnerPresent(monitorId);
			break;
		case SubSequence.PartnerPresentConfirm:
			InputPartnerPresentConfirmSequence(monitorId);
			break;
		case SubSequence.PartnerPresentReward:
			InputPartnerPresentRewardSequence(monitorId);
			UpdatePartnerPresentReward(monitorId);
			break;
		case SubSequence.Exit:
		case SubSequence.ExitLeft:
		case SubSequence.AimeInfo:
		case SubSequence.Max:
			break;
		}
	}

	private SubSequence ConvertToSubSequence(CollectionGenreID type)
	{
		return type switch
		{
			CollectionGenreID.Title => SubSequence.Title, 
			CollectionGenreID.Icon => SubSequence.Icon, 
			CollectionGenreID.Plate => SubSequence.NamePlate, 
			CollectionGenreID.Partner => SubSequence.Prtner, 
			CollectionGenreID.Frame => SubSequence.Frame, 
			CollectionGenreID.Shop => SubSequence.Shop, 
			CollectionGenreID.Exit => SubSequence.Exit, 
			CollectionGenreID.ExitLeft => SubSequence.ExitLeft, 
			_ => SubSequence.SelectCollectionType, 
		};
	}

	public CollectionGenreID ConvertToCollectionGenreID(SubSequence subSequence)
	{
		return subSequence switch
		{
			SubSequence.Icon => CollectionGenreID.Icon, 
			SubSequence.Title => CollectionGenreID.Title, 
			SubSequence.NamePlate => CollectionGenreID.Plate, 
			SubSequence.Prtner => CollectionGenreID.Partner, 
			SubSequence.Frame => CollectionGenreID.Frame, 
			SubSequence.Shop => CollectionGenreID.Shop, 
			SubSequence.Exit => CollectionGenreID.Exit, 
			SubSequence.ExitLeft => CollectionGenreID.ExitLeft, 
			_ => CollectionGenreID.End, 
		};
	}

	public int GetCurrentCategoryMax(int monitorId)
	{
		return _subSequence[monitorId] switch
		{
			SubSequence.Title => _title[monitorId].GetIndexNum(), 
			SubSequence.Icon => _icon[monitorId].GetIndexNum(), 
			SubSequence.NamePlate => _plate[monitorId].GetIndexNum(), 
			SubSequence.Prtner => _partner[monitorId].GetIndexNum(), 
			SubSequence.Frame => _frame[monitorId].GetIndexNum(), 
			SubSequence.Shop => _shopItem[monitorId].GetIndexNum(), 
			_ => 0, 
		};
	}

	public string CategoryName(int monitorId, int diff)
	{
		return _subSequence[monitorId] switch
		{
			SubSequence.Title => TitleCategoryName(monitorId, diff), 
			SubSequence.Icon => IconCategoryName(monitorId, diff), 
			SubSequence.NamePlate => PlateCategoryName(monitorId, diff), 
			SubSequence.Prtner => PartnerCategoryName(monitorId, diff), 
			SubSequence.Frame => FrameCategoryName(monitorId, diff), 
			SubSequence.Shop => ShopItemCategoryName(monitorId, diff), 
			_ => "", 
		};
	}

	private List<CollectionTabData> GetColletionTabData(int monitorId)
	{
		return _subSequence[monitorId] switch
		{
			SubSequence.Title => _title[monitorId].TabData, 
			SubSequence.Icon => _icon[monitorId].TabData, 
			SubSequence.NamePlate => _plate[monitorId].TabData, 
			SubSequence.Prtner => _partner[monitorId].TabData, 
			SubSequence.Frame => _frame[monitorId].TabData, 
			SubSequence.Shop => _shopItem[monitorId].TabData, 
			_ => null, 
		};
	}

	public string CurrentElementText(int monitorId)
	{
		return _subSequence[monitorId] switch
		{
			SubSequence.Title => CurrentTitleIndex(monitorId) + 1 + " / " + GetCurrentCategoryMax(monitorId), 
			SubSequence.Icon => CurrentIconIndex(monitorId) + 1 + " / " + GetCurrentCategoryMax(monitorId), 
			SubSequence.NamePlate => CurrentPlateIndex(monitorId) + 1 + " / " + GetCurrentCategoryMax(monitorId), 
			SubSequence.Prtner => CurrentPartnerIndex(monitorId) + 1 + " / " + GetCurrentCategoryMax(monitorId), 
			SubSequence.Frame => CurrentFrameIndex(monitorId) + 1 + " / " + GetCurrentCategoryMax(monitorId), 
			SubSequence.Shop => CurrentShopItemIndex(monitorId) + 1 + " / " + GetCurrentCategoryMax(monitorId), 
			_ => "", 
		};
	}

	public int CurrentCollectionIndex(int monitorId)
	{
		int result = 0;
		switch (_subSequence[monitorId])
		{
		case SubSequence.Title:
			result = CurrentTitleIndex(monitorId);
			break;
		case SubSequence.Icon:
			result = CurrentIconIndex(monitorId);
			break;
		case SubSequence.NamePlate:
			result = CurrentPlateIndex(monitorId);
			break;
		case SubSequence.Prtner:
			result = CurrentPartnerIndex(monitorId);
			break;
		case SubSequence.Frame:
			result = CurrentFrameIndex(monitorId);
			break;
		case SubSequence.Shop:
			result = CurrentShopItemIndex(monitorId);
			break;
		}
		return result;
	}

	public int CurrentCategoryCollectionNum(int monitorId)
	{
		int result = 0;
		switch (_subSequence[monitorId])
		{
		case SubSequence.Title:
		case SubSequence.Icon:
		case SubSequence.NamePlate:
		case SubSequence.Frame:
		case SubSequence.Prtner:
		case SubSequence.Shop:
			result = GetCurrentCategoryMax(monitorId);
			break;
		case SubSequence.SelectCollectionType:
			result = 8;
			break;
		}
		return result;
	}

	public int CurrentCategoryIndex(int monitorId)
	{
		int num = 0;
		return _subSequence[monitorId] switch
		{
			SubSequence.Title => _title[monitorId].CategoryIndex, 
			SubSequence.Icon => _icon[monitorId].CategoryIndex, 
			SubSequence.NamePlate => _plate[monitorId].CategoryIndex, 
			SubSequence.Prtner => _partner[monitorId].CategoryIndex, 
			SubSequence.Frame => _frame[monitorId].CategoryIndex, 
			SubSequence.Shop => _shopItem[monitorId].CategoryIndex, 
			_ => 0, 
		};
	}

	public List<CollectionTabData> GetTabDatas(int monitorId)
	{
		SubSequence subSequence = _subSequence[monitorId];
		if (subSequence - 1 <= SubSequence.Prtner)
		{
			return GetColletionTabData(monitorId);
		}
		return null;
	}

	public void EnqueueMessage(int monitorId, WindowMessageID messageId)
	{
		container.processManager.EnqueueMessage(monitorId, messageId);
	}

	public void SetSubSequence(int monitorId, SubSequence subSequence)
	{
		_subSequence[monitorId] = subSequence;
	}

	private void TimeUp(int monitorId)
	{
		_monitors[monitorId].timeUp = true;
		container.processManager.SetVisibleTimer(monitorId, isVisible: false);
	}

	private void TimeUpAll()
	{
		for (int i = 0; i < _monitors.Length; i++)
		{
			_monitors[i].timeUp = true;
			container.processManager.SetVisibleTimer(i, isVisible: false);
		}
	}

	private void GotoNextProcess()
	{
		for (int i = 0; i < _monitors.Length; i++)
		{
			_subSequence[i] = SubSequence.Max;
		}
		container.processManager.ForceTimeUp();
		SaveCollectionData();
		for (int j = 0; j < _monitors.Length; j++)
		{
			SoundManager.SetPartnerVoiceCueUserEquiped(j);
		}
		_sequence = Sequence.Released;
	}

	private void SaveCollectionData()
	{
		for (int i = 0; i < _monitors.Length; i++)
		{
			_ = _isEntry[i];
		}
	}

	private void CreateDummyData()
	{
	}

	private void CheckButton(int monitorId)
	{
		switch (_currentCollectionType[monitorId])
		{
		case CollectionGenreID.Title:
		case CollectionGenreID.Icon:
		case CollectionGenreID.Plate:
		case CollectionGenreID.Frame:
		case CollectionGenreID.Partner:
			_monitors[monitorId].SetVisibleExitImage(isActive: true);
			if (!_monitors[monitorId].GetVisibleButton(2))
			{
				_monitors[monitorId].SetVisibleButton(true, 2);
				if (_monitors[monitorId].GetFlatButtonType(2) != ButtonControllerBase.FlatButtonType.Custom)
				{
					_monitors[monitorId].ChangeFlatButtonDefine(2, 24);
				}
			}
			else if (_monitors[monitorId].GetFlatButtonType(2) != ButtonControllerBase.FlatButtonType.Custom)
			{
				_monitors[monitorId].ChangeFlatButtonSymbol(2, 24);
			}
			break;
		case CollectionGenreID.Shop:
			_monitors[monitorId].SetVisibleExitImage(isActive: true);
			if (_shopItem[monitorId].TabData.Count == 0 && _monitors[monitorId].GetVisibleButton(2))
			{
				_monitors[monitorId].SetVisibleButton(false, 2);
			}
			else if (_shopItem[monitorId].TabData.Count > 0)
			{
				_monitors[monitorId].ChangeFlatButtonSymbol(2, 5);
			}
			break;
		case CollectionGenreID.Exit:
			_monitors[monitorId].SetVisibleExitImage(isActive: false);
			_monitors[monitorId].ChangeFlatButtonSymbol(2, 2);
			break;
		case CollectionGenreID.ExitLeft:
			_monitors[monitorId].SetVisibleExitImage(isActive: false);
			_monitors[monitorId].ChangeFlatButtonSymbol(2, 2);
			break;
		}
	}

	private void InputFrameSequence(int monitorId)
	{
		if (_monitors[monitorId].GetCollectionPreviewDialog().state == CollectionPreviewDialog.State.Idle)
		{
			InputSelectFrameSequence(monitorId);
		}
		else
		{
			InputFrameSetDialogSequence(monitorId);
		}
	}

	private void InputSelectFrameSequence(int monitorId)
	{
		if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
		{
			bool inputLongPush = InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L);
			bool flag = _frame[monitorId].CollectionListLeft(inputLongPush);
			_frame[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipFrameID);
			_frame[monitorId].UpdateFavoriteDetail(UserData.Collection.Frame);
			SetInputLockInfo(monitorId, flag ? 200 : 100);
		}
		else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
		{
			bool inputLongPush2 = InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L);
			bool flag2 = _frame[monitorId].CollectionListRight(inputLongPush2);
			_frame[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipFrameID);
			_frame[monitorId].UpdateFavoriteDetail(UserData.Collection.Frame);
			SetInputLockInfo(monitorId, flag2 ? 200 : 100);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E2))
		{
			_frame[monitorId].ShiftCategoryLeft();
			_frame[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipFrameID);
			SetInputLockInfo(monitorId, 200f);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E8))
		{
			_frame[monitorId].ShiftCategoryRight();
			_frame[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipFrameID);
			SetInputLockInfo(monitorId, 200f);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B4, InputManager.TouchPanelArea.B5))
		{
			CollectionData currentCenterCollectionData = _frame[monitorId].GetCurrentCenterCollectionData();
			if (currentCenterCollectionData != null && currentCenterCollectionData.IsHave && !currentCenterCollectionData.IsRandom)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
				bool flag4 = (currentCenterCollectionData.IsFavorite = userData.FlipFavorite(UserData.Collection.Frame, currentCenterCollectionData.ID));
				if (!userData.IsMaxFavoriteItem(UserData.Collection.Frame) || flag4)
				{
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, monitorId);
				}
				_monitors[monitorId].UpdateFavoriteCollection(UserData.Collection.Frame, flag4);
				SetInputLockInfo(monitorId, 200f);
			}
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
		{
			UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
			if (userData2.Detail.EquipFrameID == 3 && userData2.IsEqualFavoriteListNum(UserData.Collection.Frame, 0))
			{
				ChangeEquipmentFrame(monitorId, 2);
			}
			_subSequence[monitorId] = SubSequence.SelectCollectionType;
			_monitors[monitorId].ChangeSubSequence(SubSequence.SelectCollectionType);
			_frame[monitorId].RefreshIndex();
			SetInputLockInfo(monitorId, 550f);
			LoadCollectionData(monitorId);
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
		{
			CollectionData currentCenterCollectionData2 = _frame[monitorId].GetCurrentCenterCollectionData();
			int equipFrameID = Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipFrameID;
			int iD = currentCenterCollectionData2.GetID();
			if (currentCenterCollectionData2 != null && equipFrameID != iD && currentCenterCollectionData2.IsHave)
			{
				CollectionPreviewDialog collectionPreviewDialog = _monitors[monitorId].GetCollectionPreviewDialog();
				_tempCollectionId[monitorId] = iD;
				ReplaceInformationFrame(monitorId, _tempCollectionId[monitorId]);
				_monitors[monitorId].SetCollectionAcquisitionPlateVisible(visible: false);
				collectionPreviewDialog.StartAskDialog();
				_monitors[monitorId].ChangeButtonImageCollectionToSetDialog();
			}
		}
		else if (InputManager.SlideAreaLr(monitorId))
		{
			SlideScrollRight(monitorId, ref _frame[monitorId]);
			_frame[monitorId].UpdateFavoriteDetail(UserData.Collection.Frame);
		}
		else if (InputManager.SlideAreaRl(monitorId))
		{
			SlideScrollLeft(monitorId, ref _frame[monitorId]);
			_frame[monitorId].UpdateFavoriteDetail(UserData.Collection.Frame);
		}
		else
		{
			_monitors[monitorId].SetScrollCard(isVisible: false);
		}
	}

	private void InputFrameSetDialogSequence(int monitorId)
	{
		CollectionPreviewDialog collectionPreviewDialog = _monitors[monitorId].GetCollectionPreviewDialog();
		int viewFrameID = Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.ViewFrameID;
		CollectionPreviewDialog.State state = collectionPreviewDialog.state;
		bool flag = state == CollectionPreviewDialog.State.WaitLoop;
		if (state == CollectionPreviewDialog.State.FadeOutEnter || (flag && InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05)))
		{
			_monitors[monitorId].PushSkipButton();
			_tempCollectionId[monitorId] = -1;
			collectionPreviewDialog.EndAskDialog();
			ReplaceInformationFrame(monitorId, viewFrameID);
			_monitors[monitorId].SetCollectionAcquisitionPlateVisible(visible: true);
			_monitors[monitorId].ChangeButtonImageSetDialogToCollection();
		}
		else if (flag && InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
		{
			_monitors[monitorId].PushDecideButton();
			Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipFrameID = _tempCollectionId[monitorId];
			_tempCollectionId[monitorId] = -1;
			collectionPreviewDialog.EndAskDialog();
			_monitors[monitorId].ChangeButtonImageSetDialogToCollection();
			_monitors[monitorId].SetCollectionAcquisitionPlateVisible(visible: true);
			_monitors[monitorId].SetVisibleButton(false, 2);
		}
	}

	private void CreateFrameData(int monitorId)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		List<CollectionTabData> list = new List<CollectionTabData>();
		List<int> list2 = (from i in userData.FrameList
			where i.stock > 0
			select i.itemId).ToList();
		List<int> newFrameList = userData.NewFrameList;
		List<int> favoriteFrameList = userData.FavoriteFrameList;
		SortedDictionary<int, List<int>> sortedDictionary = new SortedDictionary<int, List<int>>();
		if (0 < newFrameList.Count)
		{
			CollectionGenreData collectionGenre = Singleton<DataManager>.Instance.GetCollectionGenre(2);
			List<FrameData> list3 = new List<FrameData>();
			List<int> list4 = new List<int>();
			int num = ((10 < newFrameList.Count) ? 10 : newFrameList.Count);
			for (int j = 0; j < num; j++)
			{
				FrameData frame = Singleton<DataManager>.Instance.GetFrame(newFrameList[j]);
				list3.Add(frame);
				list4.Add(frame.GetID());
			}
			sortedDictionary.Add(collectionGenre.GetID(), list4);
		}
		if (0 < favoriteFrameList.Count)
		{
			CollectionGenreData collectionGenre2 = Singleton<DataManager>.Instance.GetCollectionGenre(100);
			List<FrameData> list5 = new List<FrameData>();
			List<int> list6 = new List<int>();
			int num2 = ((30 < favoriteFrameList.Count) ? 30 : favoriteFrameList.Count);
			for (int k = 0; k < num2; k++)
			{
				FrameData frame2 = Singleton<DataManager>.Instance.GetFrame(favoriteFrameList[k]);
				list5.Add(frame2);
			}
			list5 = list5.OrderBy((FrameData x) => x.priority).ToList();
			foreach (FrameData item3 in list5)
			{
				list6.Add(item3.GetID());
			}
			sortedDictionary.Add(collectionGenre2.GetID(), list6);
		}
		CollectionGenreData collectionGenre3 = Singleton<DataManager>.Instance.GetCollectionGenre(1);
		List<int> list7 = new List<int>();
		int equipFrameID = userData.Detail.EquipFrameID;
		list7.Add(equipFrameID);
		sortedDictionary.Add(collectionGenre3.GetID(), list7);
		foreach (KeyValuePair<int, FrameData> item4 in from x in Singleton<DataManager>.Instance.GetFrames()
			orderby x.Value.priority
			select x)
		{
			int id2 = item4.Value.genre.id;
			bool num3 = list2.Contains(item4.Value.GetID());
			bool flag = item4.Value.dispCond == ItemDispKind.None || item4.Value.disable;
			if ((!num3 && !flag) || id2 == 101)
			{
				continue;
			}
			if (sortedDictionary.ContainsKey(id2))
			{
				int iD = item4.Value.GetID();
				if (!sortedDictionary[id2].Contains(iD))
				{
					sortedDictionary[id2].Add(iD);
				}
			}
			else
			{
				List<int> value = new List<int> { item4.Value.GetID() };
				sortedDictionary.Add(id2, value);
			}
		}
		List<CollectionData> list8 = new List<CollectionData>();
		FrameData frameData = new FrameData();
		List<ReadOnlyCollection<int>> list9 = new List<ReadOnlyCollection<int>>();
		AssetManager assetManager = AssetManager.Instance();
		List<int> list10 = new List<int>();
		frameData = Singleton<DataManager>.Instance.GetFrame(2);
		Singleton<DataManager>.Instance.GetCollectionGenre(101);
		CollectionData collectionData = new CollectionData
		{
			NetOpenName = frameData.netOpenName,
			DataName = frameData.dataName,
			Disable = frameData.disable,
			Genre = frameData.genre,
			IsDefault = frameData.isDefault,
			IsHave = true,
			IsDisp = true,
			NormText = frameData.normText,
			Priority = frameData.priority,
			ID = frameData.GetID(),
			NameStr = frameData.name.str
		};
		list8.Add(collectionData);
		list10.Add(collectionData.ID);
		if (0 < favoriteFrameList.Count)
		{
			frameData = Singleton<DataManager>.Instance.GetFrame(3);
			CollectionData collectionData2 = new CollectionData
			{
				NetOpenName = frameData.netOpenName,
				DataName = frameData.dataName,
				Disable = frameData.disable,
				Genre = frameData.genre,
				IsDefault = frameData.isDefault,
				IsHave = true,
				IsDisp = true,
				NormText = frameData.normText,
				Priority = frameData.priority,
				ID = frameData.GetID(),
				NameStr = frameData.name.str
			};
			list8.Add(collectionData2);
			list10.Add(collectionData2.ID);
		}
		sortedDictionary.Add(101, list10);
		foreach (KeyValuePair<int, CollectionGenreData> item5 in from x in Singleton<DataManager>.Instance.GetCollectionGenres()
			orderby x.Value.priority
			select x)
		{
			if (sortedDictionary.ContainsKey(item5.Value.GetID()))
			{
				ReadOnlyCollection<int> item = new ReadOnlyCollection<int>(sortedDictionary[item5.Value.GetID()]);
				list9.Add(item);
				Sprite tabTitleSprite = assetManager.GetTabTitleSprite(item5.Value.FileName);
				list.Add(new CollectionTabData(Utility.ConvertColor(item5.Value.Color), tabTitleSprite, item5.Value.genreNameTwoLine));
			}
		}
		for (int l = 0; l < list9.Count; l++)
		{
			for (int n = 0; n < list9[l].Count; n++)
			{
				int id = list9[l][n];
				if (!list8.Any((CollectionData c) => c.GetID() == id))
				{
					frameData = Singleton<DataManager>.Instance.GetFrame(id);
					bool flag2 = list2.Contains(frameData.GetID());
					bool flag3 = frameData.dispCond == ItemDispKind.None || frameData.disable;
					if (flag2 || flag3)
					{
						bool isNew = newFrameList.Contains(frameData.GetID());
						bool isFavorite = favoriteFrameList.Contains(frameData.GetID());
						CollectionData item2 = new CollectionData
						{
							NetOpenName = frameData.netOpenName,
							DataName = frameData.dataName,
							Disable = frameData.disable,
							Genre = frameData.genre,
							IsDefault = frameData.isDefault,
							IsHave = flag2,
							IsNew = isNew,
							IsDisp = flag3,
							IsFavorite = isFavorite,
							NormText = frameData.normText,
							ReleaseTagName = frameData.releaseTagName,
							Priority = frameData.priority,
							ID = frameData.GetID(),
							NameStr = frameData.name.str
						};
						list8.Add(item2);
					}
				}
			}
		}
		if (list8.Count > 0 && userData.Detail.EquipFrameID == 0)
		{
			int setting_id = 1;
			userData.Detail.EquipFrameID = setting_id;
			int num4 = list8.FindIndex((CollectionData m) => m.ID == setting_id);
			if (num4 >= 0)
			{
				list8[num4].IsDefault = true;
				list8[num4].IsHave = true;
			}
		}
		_frame[monitorId].Initialize(list9, list8, list, this, _monitors[monitorId], newFrameList.Count > 0, userData.Detail.EquipFrameID);
	}

	public bool IsHaveNewFrame(int monitorId)
	{
		return _frame[monitorId].IsHaveNewIcon();
	}

	public CollectionData GetFrameById(int monitorId, int targetId)
	{
		return _frame[monitorId].GetCollectionById(targetId);
	}

	public CollectionData GetFrame(int monitorId, int diffIndex)
	{
		return _frame[monitorId].GetCollection(diffIndex);
	}

	public bool IsFrameBoundary(int monitorId, int diffIndex, out int overCount)
	{
		return _frame[monitorId].IsCollectionBoundary(diffIndex, out overCount);
	}

	public int GetAllFrameNum(int monitorId)
	{
		return _frame[monitorId].GetAllCollectionNum();
	}

	public int GetCurrentFrameIndex(int monitorId)
	{
		return _frame[monitorId].GetCurrentIndex();
	}

	private string FrameCategoryName(int monitorId, int diff)
	{
		int num = _frame[monitorId].CategoryIndex + diff;
		if (num < 0)
		{
			num = _frame[monitorId].TabData.Count - 1;
		}
		else if (_frame[monitorId].TabData.Count <= num)
		{
			num = 0;
		}
		return _frame[monitorId].CategoryName(num);
	}

	private void ReplaceInformationFrame(int monitorId, int collectionId)
	{
		Texture2D frameTexture2D = container.assetManager.GetFrameTexture2D(collectionId);
		bool flag = false;
		Texture2D texture2D = null;
		Texture2D texture2D2 = null;
		Texture2D texture2D3 = null;
		FrameData frame = Singleton<DataManager>.Instance.GetFrame(collectionId);
		if (frame != null && frame.isEffect)
		{
			flag = true;
			texture2D = container.assetManager.GetFrameTexture2D(collectionId);
			texture2D2 = container.assetManager.GetFrameMaskTexture2D(collectionId);
			texture2D3 = container.assetManager.GetFramePatternTexture2D(collectionId);
		}
		else
		{
			flag = false;
			texture2D = null;
			texture2D2 = null;
			texture2D3 = null;
		}
		container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30009, monitorId, frameTexture2D, flag, texture2D, texture2D2, texture2D3));
	}

	private void ChangeEquipmentFrame(int monitorId, int collectionId)
	{
		_monitors[monitorId].PushDecideButton();
		ReplaceInformationFrame(monitorId, collectionId);
		Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipFrameID = collectionId;
	}

	public void InitalizeShopGetPartnerWindow(int monitorId, int naviCharaId, int partnerId, string partnerName)
	{
		for (int i = 0; i < shopGetPartnerWindowState.Length; i++)
		{
			shopGetPartnerWindowState[i] = ShopPartnerGetWindow.State.Idle;
		}
		ShopPartnerGetWindow shopPartnerGetWindow = _monitors[monitorId].GetShopPartnerGetWindow();
		shopPartnerGetWindow.SetVisable(visable: true);
		shopPartnerGetWindow.Initalize(naviCharaId, partnerId, partnerName, monitorId);
		shopPartnerGetWindow.ChangeState(ShopPartnerGetWindow.State.FadeInEnter);
	}

	private void InputGetPartnerWindowSequence(int monitorId)
	{
		if (shopGetPartnerWindowState[monitorId] == ShopPartnerGetWindow.State.WaitLoop && InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
		{
			_monitors[monitorId].GetShopPartnerGetWindow().ChangeState(ShopPartnerGetWindow.State.WaitEnd);
			_monitors[monitorId].SetActiveButtonAnimation(2);
		}
	}

	private void UpdateGetPartnerWindow(int monitorId)
	{
		ShopPartnerGetWindow shopPartnerGetWindow = _monitors[monitorId].GetShopPartnerGetWindow();
		ShopPartnerGetWindow.State state = shopGetPartnerWindowState[monitorId];
		shopGetPartnerWindowState[monitorId] = shopPartnerGetWindow.GetCurrentState();
		if (state == ShopPartnerGetWindow.State.FadeInEnd && shopGetPartnerWindowState[monitorId] == ShopPartnerGetWindow.State.WaitEnter)
		{
			_monitors[monitorId].ChangeFlatButtonDefine(2, 4);
			_monitors[monitorId].SetVisibleButton(true, 2);
		}
		else if (state == ShopPartnerGetWindow.State.WaitLoop && shopGetPartnerWindowState[monitorId] == ShopPartnerGetWindow.State.WaitEnd)
		{
			_monitors[monitorId].SetVisibleButton(false, 2);
		}
		else if (state == ShopPartnerGetWindow.State.FadeOutLoop && shopGetPartnerWindowState[monitorId] == ShopPartnerGetWindow.State.FadeOutEnd)
		{
			shopPartnerGetWindow.SetVisable(visable: false);
			_monitors[monitorId].shopPartnerWindowOpened = false;
			if (!_monitors[monitorId].timeUp)
			{
				_subSequence[monitorId] = SubSequence.ShopPartnerSetDialog;
				_monitors[monitorId].ChangeSubSequence(_subSequence[monitorId]);
				InitalizeSetPartnerDialogSequence(monitorId, shopPartnerGetWindow.GetPartnerId());
			}
		}
	}

	private void InputIconSequence(int monitorId)
	{
		if (_monitors[monitorId].GetCollectionPreviewDialog().state == CollectionPreviewDialog.State.Idle)
		{
			InputSelectIconSequence(monitorId);
		}
		else
		{
			InputIconSetDialogSequence(monitorId);
		}
	}

	private void InputSelectIconSequence(int monitorId)
	{
		if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
		{
			bool inputLongPush = InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L);
			bool flag = _icon[monitorId].CollectionListLeft(inputLongPush);
			_icon[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipIconID);
			_icon[monitorId].UpdateFavoriteDetail(UserData.Collection.Icon);
			SetInputLockInfo(monitorId, flag ? 200 : 100);
		}
		else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
		{
			bool inputLongPush2 = InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L);
			bool flag2 = _icon[monitorId].CollectionListRight(inputLongPush2);
			_icon[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipIconID);
			_icon[monitorId].UpdateFavoriteDetail(UserData.Collection.Icon);
			SetInputLockInfo(monitorId, flag2 ? 200 : 100);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E2))
		{
			_icon[monitorId].ShiftCategoryLeft();
			_icon[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipIconID);
			SetInputLockInfo(monitorId, 200f);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E8))
		{
			_icon[monitorId].ShiftCategoryRight();
			_icon[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipIconID);
			SetInputLockInfo(monitorId, 200f);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B4, InputManager.TouchPanelArea.B5))
		{
			CollectionData currentCenterCollectionData = _icon[monitorId].GetCurrentCenterCollectionData();
			if (currentCenterCollectionData != null && currentCenterCollectionData.IsHave && !currentCenterCollectionData.IsRandom && currentCenterCollectionData.ID != 10)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
				bool flag4 = (currentCenterCollectionData.IsFavorite = userData.FlipFavorite(UserData.Collection.Icon, currentCenterCollectionData.ID));
				if (!userData.IsMaxFavoriteItem(UserData.Collection.Icon) || flag4)
				{
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, monitorId);
				}
				_monitors[monitorId].UpdateFavoriteCollection(UserData.Collection.Icon, flag4);
				SetInputLockInfo(monitorId, 200f);
			}
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
		{
			UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
			if (userData2.Detail.EquipIconID == 3 && userData2.IsEqualFavoriteListNum(UserData.Collection.Icon, 0))
			{
				ChangeEquipmentIcon(monitorId, 2);
			}
			_subSequence[monitorId] = SubSequence.SelectCollectionType;
			_monitors[monitorId].ChangeSubSequence(SubSequence.SelectCollectionType);
			_icon[monitorId].RefreshIndex();
			SetInputLockInfo(monitorId, 550f);
			LoadCollectionData(monitorId);
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
		{
			CollectionData currentCenterCollectionData2 = _icon[monitorId].GetCurrentCenterCollectionData();
			int equipIconID = Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipIconID;
			int iD = currentCenterCollectionData2.GetID();
			if (currentCenterCollectionData2 != null && equipIconID != iD && currentCenterCollectionData2.IsHave)
			{
				CollectionPreviewDialog collectionPreviewDialog = _monitors[monitorId].GetCollectionPreviewDialog();
				_tempCollectionId[monitorId] = iD;
				ReplaceInformationIcon(monitorId, _tempCollectionId[monitorId]);
				_monitors[monitorId].SetCollectionAcquisitionPlateVisible(visible: false);
				collectionPreviewDialog.StartAskDialog();
				_monitors[monitorId].ChangeButtonImageCollectionToSetDialog();
			}
		}
		else if (InputManager.SlideAreaLr(monitorId))
		{
			SlideScrollRight(monitorId, ref _icon[monitorId]);
			_icon[monitorId].UpdateFavoriteDetail(UserData.Collection.Icon);
		}
		else if (InputManager.SlideAreaRl(monitorId))
		{
			SlideScrollLeft(monitorId, ref _icon[monitorId]);
			_icon[monitorId].UpdateFavoriteDetail(UserData.Collection.Icon);
		}
		else
		{
			_monitors[monitorId].SetScrollCard(isVisible: false);
		}
	}

	private void InputIconSetDialogSequence(int monitorId)
	{
		CollectionPreviewDialog collectionPreviewDialog = _monitors[monitorId].GetCollectionPreviewDialog();
		int viewIconID = Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.ViewIconID;
		CollectionPreviewDialog.State state = collectionPreviewDialog.state;
		bool flag = state == CollectionPreviewDialog.State.WaitLoop;
		if (state == CollectionPreviewDialog.State.FadeOutEnter || (flag && InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05)))
		{
			_monitors[monitorId].PushSkipButton();
			_tempCollectionId[monitorId] = -1;
			collectionPreviewDialog.EndAskDialog();
			ReplaceInformationIcon(monitorId, viewIconID);
			_monitors[monitorId].SetCollectionAcquisitionPlateVisible(visible: true);
			_monitors[monitorId].ChangeButtonImageSetDialogToCollection();
		}
		else if (flag && InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
		{
			_monitors[monitorId].PushDecideButton();
			Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipIconID = _tempCollectionId[monitorId];
			_tempCollectionId[monitorId] = -1;
			collectionPreviewDialog.EndAskDialog();
			_monitors[monitorId].SetCollectionAcquisitionPlateVisible(visible: true);
			_monitors[monitorId].ChangeButtonImageSetDialogToCollection();
			_monitors[monitorId].SetVisibleButton(false, 2);
		}
	}

	private void CreateIconData(int monitorId)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		List<CollectionTabData> list = new List<CollectionTabData>();
		List<int> list2 = (from i in userData.IconList
			where i.stock > 0
			select i.itemId).ToList();
		List<int> newIconList = userData.NewIconList;
		List<int> favoriteIconList = userData.FavoriteIconList;
		SortedDictionary<int, List<int>> sortedDictionary = new SortedDictionary<int, List<int>>();
		if (0 < newIconList.Count)
		{
			CollectionGenreData collectionGenre = Singleton<DataManager>.Instance.GetCollectionGenre(2);
			List<IconData> list3 = new List<IconData>();
			List<int> list4 = new List<int>();
			int num = ((10 < newIconList.Count) ? 10 : newIconList.Count);
			for (int j = 0; j < num; j++)
			{
				IconData icon = Singleton<DataManager>.Instance.GetIcon(newIconList[j]);
				list3.Add(icon);
				list4.Add(icon.GetID());
			}
			sortedDictionary.Add(collectionGenre.GetID(), list4);
		}
		if (0 < favoriteIconList.Count)
		{
			CollectionGenreData collectionGenre2 = Singleton<DataManager>.Instance.GetCollectionGenre(100);
			List<IconData> list5 = new List<IconData>();
			List<int> list6 = new List<int>();
			int num2 = ((30 < favoriteIconList.Count) ? 30 : favoriteIconList.Count);
			for (int k = 0; k < num2; k++)
			{
				IconData icon2 = Singleton<DataManager>.Instance.GetIcon(favoriteIconList[k]);
				list5.Add(icon2);
			}
			list5 = list5.OrderBy((IconData x) => x.priority).ToList();
			foreach (IconData item3 in list5)
			{
				list6.Add(item3.GetID());
			}
			sortedDictionary.Add(collectionGenre2.GetID(), list6);
		}
		CollectionGenreData collectionGenre3 = Singleton<DataManager>.Instance.GetCollectionGenre(1);
		List<int> list7 = new List<int>();
		int equipIconID = userData.Detail.EquipIconID;
		list7.Add(equipIconID);
		sortedDictionary.Add(collectionGenre3.GetID(), list7);
		foreach (KeyValuePair<int, IconData> item4 in from x in Singleton<DataManager>.Instance.GetIcons()
			orderby x.Value.priority
			select x)
		{
			int id2 = item4.Value.genre.id;
			bool num3 = list2.Contains(item4.Value.GetID());
			bool flag = item4.Value.dispCond == ItemDispKind.None || item4.Value.disable;
			if ((!num3 && !flag) || id2 == 101)
			{
				continue;
			}
			if (sortedDictionary.ContainsKey(id2))
			{
				int iD = item4.Value.GetID();
				if (!sortedDictionary[id2].Contains(iD))
				{
					sortedDictionary[id2].Add(iD);
				}
			}
			else
			{
				List<int> value = new List<int> { item4.Value.GetID() };
				sortedDictionary.Add(id2, value);
			}
		}
		List<CollectionData> list8 = new List<CollectionData>();
		IconData iconData = new IconData();
		List<ReadOnlyCollection<int>> list9 = new List<ReadOnlyCollection<int>>();
		AssetManager assetManager = AssetManager.Instance();
		List<int> list10 = new List<int>();
		iconData = Singleton<DataManager>.Instance.GetIcon(2);
		Singleton<DataManager>.Instance.GetCollectionGenre(101);
		CollectionData collectionData = new CollectionData
		{
			NetOpenName = iconData.netOpenName,
			DataName = iconData.dataName,
			Disable = iconData.disable,
			Genre = iconData.genre,
			IsDefault = iconData.isDefault,
			IsHave = true,
			IsDisp = true,
			NormText = iconData.normText,
			Priority = iconData.priority,
			ID = iconData.GetID(),
			NameStr = iconData.name.str
		};
		list8.Add(collectionData);
		list10.Add(collectionData.ID);
		if (0 < favoriteIconList.Count)
		{
			iconData = Singleton<DataManager>.Instance.GetIcon(3);
			CollectionData collectionData2 = new CollectionData
			{
				NetOpenName = iconData.netOpenName,
				DataName = iconData.dataName,
				Disable = iconData.disable,
				Genre = iconData.genre,
				IsDefault = iconData.isDefault,
				IsHave = true,
				IsDisp = true,
				NormText = iconData.normText,
				Priority = iconData.priority,
				ID = iconData.GetID(),
				NameStr = iconData.name.str
			};
			list8.Add(collectionData2);
			list10.Add(collectionData2.ID);
		}
		sortedDictionary.Add(101, list10);
		foreach (KeyValuePair<int, CollectionGenreData> item5 in from x in Singleton<DataManager>.Instance.GetCollectionGenres()
			orderby x.Value.priority
			select x)
		{
			if (sortedDictionary.ContainsKey(item5.Value.GetID()))
			{
				ReadOnlyCollection<int> item = new ReadOnlyCollection<int>(sortedDictionary[item5.Value.GetID()]);
				list9.Add(item);
				Sprite tabTitleSprite = assetManager.GetTabTitleSprite(item5.Value.FileName);
				list.Add(new CollectionTabData(Utility.ConvertColor(item5.Value.Color), tabTitleSprite, item5.Value.genreNameTwoLine));
			}
		}
		for (int l = 0; l < list9.Count; l++)
		{
			for (int n = 0; n < list9[l].Count; n++)
			{
				int id = list9[l][n];
				if (!list8.Any((CollectionData c) => c.GetID() == id))
				{
					iconData = Singleton<DataManager>.Instance.GetIcon(id);
					bool flag2 = list2.Contains(iconData.GetID());
					bool flag3 = iconData.dispCond == ItemDispKind.None || iconData.disable;
					if (flag2 || flag3)
					{
						bool isNew = newIconList.Contains(iconData.GetID());
						bool isFavorite = favoriteIconList.Contains(iconData.GetID());
						CollectionData item2 = new CollectionData
						{
							NetOpenName = iconData.netOpenName,
							DataName = iconData.dataName,
							Disable = iconData.disable,
							Genre = iconData.genre,
							IsDefault = iconData.isDefault,
							IsHave = flag2,
							IsNew = isNew,
							IsDisp = flag3,
							IsFavorite = isFavorite,
							NormText = iconData.normText,
							ReleaseTagName = iconData.releaseTagName,
							Priority = iconData.priority,
							ID = iconData.GetID(),
							NameStr = iconData.name.str
						};
						list8.Add(item2);
					}
				}
			}
		}
		if (list8.Count > 0 && userData.Detail.EquipIconID == 0)
		{
			int setting_id = 1;
			userData.Detail.EquipIconID = setting_id;
			int num4 = list8.FindIndex((CollectionData m) => m.ID == setting_id);
			if (num4 >= 0)
			{
				list8[num4].IsDefault = true;
				list8[num4].IsHave = true;
			}
		}
		_icon[monitorId].Initialize(list9, list8, list, this, _monitors[monitorId], newIconList.Count > 0, userData.Detail.EquipIconID);
	}

	public bool IsHaveNewIcon(int monitorId)
	{
		return _icon[monitorId].IsHaveNewIcon();
	}

	public CollectionData GetIconById(int monitorId, int targetId)
	{
		return _icon[monitorId].GetCollectionById(targetId);
	}

	public CollectionData GetIcon(int monitorId, int diffIndex)
	{
		return _icon[monitorId].GetCollection(diffIndex);
	}

	public bool IsIconBoundary(int monitorId, int diffIndex, out int overCount)
	{
		return _icon[monitorId].IsCollectionBoundary(diffIndex, out overCount);
	}

	public int GetAllIconNum(int monitorId)
	{
		return _icon[monitorId].GetAllCollectionNum();
	}

	public int GetCurrentIconIndex(int monitorId)
	{
		return _icon[monitorId].GetCurrentIndex();
	}

	private string IconCategoryName(int monitorId, int diff)
	{
		int num = _icon[monitorId].CategoryIndex + diff;
		if (num < 0)
		{
			num = _icon[monitorId].TabData.Count - 1;
		}
		else if (_icon[monitorId].TabData.Count <= num)
		{
			num = 0;
		}
		return _icon[monitorId].CategoryName(num);
	}

	private void ReplaceInformationIcon(int monitorId, int collectionId)
	{
		Texture2D iconTexture2D = container.assetManager.GetIconTexture2D(monitorId, collectionId);
		container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30002, monitorId, iconTexture2D));
	}

	private void ChangeEquipmentIcon(int monitorId, int collectionId)
	{
		_monitors[monitorId].PushDecideButton();
		ReplaceInformationIcon(monitorId, collectionId);
		Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipIconID = collectionId;
	}

	private void InputNamePlateSequence(int monitorId)
	{
		if (_monitors[monitorId].GetCollectionPreviewDialog().state == CollectionPreviewDialog.State.Idle)
		{
			InputSelectNamePlateSequence(monitorId);
		}
		else
		{
			InputNamePlateSetDialogSequence(monitorId);
		}
	}

	private void InputSelectNamePlateSequence(int monitorId)
	{
		if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
		{
			bool inputLongPush = InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L);
			bool flag = _plate[monitorId].CollectionListLeft(inputLongPush);
			_plate[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPlateID);
			_plate[monitorId].UpdateFavoriteDetail(UserData.Collection.Plate);
			SetInputLockInfo(monitorId, flag ? 200 : 100);
		}
		else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
		{
			bool inputLongPush2 = InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L);
			bool flag2 = _plate[monitorId].CollectionListRight(inputLongPush2);
			_plate[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPlateID);
			_plate[monitorId].UpdateFavoriteDetail(UserData.Collection.Plate);
			SetInputLockInfo(monitorId, flag2 ? 200 : 100);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E2))
		{
			_plate[monitorId].ShiftCategoryLeft();
			_plate[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPlateID);
			SetInputLockInfo(monitorId, 200f);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E8))
		{
			_plate[monitorId].ShiftCategoryRight();
			_plate[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPlateID);
			SetInputLockInfo(monitorId, 200f);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B4, InputManager.TouchPanelArea.B5))
		{
			CollectionData currentCenterCollectionData = _plate[monitorId].GetCurrentCenterCollectionData();
			if (currentCenterCollectionData != null && currentCenterCollectionData.IsHave && !currentCenterCollectionData.IsRandom)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
				bool flag4 = (currentCenterCollectionData.IsFavorite = userData.FlipFavorite(UserData.Collection.Plate, currentCenterCollectionData.ID));
				if (!userData.IsMaxFavoriteItem(UserData.Collection.Plate) || flag4)
				{
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, monitorId);
				}
				_monitors[monitorId].UpdateFavoriteCollection(UserData.Collection.Plate, flag4);
				SetInputLockInfo(monitorId, 200f);
			}
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
		{
			UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
			if (userData2.Detail.EquipPlateID == 3 && userData2.IsEqualFavoriteListNum(UserData.Collection.Plate, 0))
			{
				ChangeEquipmentPlate(monitorId, 2);
			}
			_subSequence[monitorId] = SubSequence.SelectCollectionType;
			_monitors[monitorId].ChangeSubSequence(SubSequence.SelectCollectionType);
			_plate[monitorId].RefreshIndex();
			SetInputLockInfo(monitorId, 550f);
			LoadCollectionData(monitorId);
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
		{
			CollectionData currentCenterCollectionData2 = _plate[monitorId].GetCurrentCenterCollectionData();
			int equipPlateID = Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPlateID;
			int iD = currentCenterCollectionData2.GetID();
			if (currentCenterCollectionData2 != null && equipPlateID != iD && currentCenterCollectionData2.IsHave)
			{
				CollectionPreviewDialog collectionPreviewDialog = _monitors[monitorId].GetCollectionPreviewDialog();
				_tempCollectionId[monitorId] = iD;
				ReplaceInformationNamePlate(monitorId, _tempCollectionId[monitorId]);
				_monitors[monitorId].SetCollectionAcquisitionPlateVisible(visible: false);
				collectionPreviewDialog.StartAskDialog();
				_monitors[monitorId].ChangeButtonImageCollectionToSetDialog();
			}
		}
		else if (InputManager.SlideAreaLr(monitorId))
		{
			SlideScrollRight(monitorId, ref _plate[monitorId]);
			_plate[monitorId].UpdateFavoriteDetail(UserData.Collection.Plate);
		}
		else if (InputManager.SlideAreaRl(monitorId))
		{
			SlideScrollLeft(monitorId, ref _plate[monitorId]);
			_plate[monitorId].UpdateFavoriteDetail(UserData.Collection.Plate);
		}
		else
		{
			_monitors[monitorId].SetScrollCard(isVisible: false);
		}
	}

	private void InputNamePlateSetDialogSequence(int monitorId)
	{
		CollectionPreviewDialog collectionPreviewDialog = _monitors[monitorId].GetCollectionPreviewDialog();
		int viewPlateID = Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.ViewPlateID;
		CollectionPreviewDialog.State state = collectionPreviewDialog.state;
		bool flag = state == CollectionPreviewDialog.State.WaitLoop;
		if (state == CollectionPreviewDialog.State.FadeOutEnter || (flag && InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05)))
		{
			_monitors[monitorId].PushSkipButton();
			_tempCollectionId[monitorId] = -1;
			collectionPreviewDialog.EndAskDialog();
			ReplaceInformationNamePlate(monitorId, viewPlateID);
			_monitors[monitorId].SetCollectionAcquisitionPlateVisible(visible: true);
			_monitors[monitorId].ChangeButtonImageSetDialogToCollection();
		}
		else if (flag && InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
		{
			_monitors[monitorId].PushDecideButton();
			Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPlateID = _tempCollectionId[monitorId];
			_tempCollectionId[monitorId] = -1;
			collectionPreviewDialog.EndAskDialog();
			_monitors[monitorId].ChangeButtonImageSetDialogToCollection();
			_monitors[monitorId].SetCollectionAcquisitionPlateVisible(visible: true);
			_monitors[monitorId].SetVisibleButton(false, 2);
		}
	}

	private void CreatePlateData(int monitorId)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		List<CollectionTabData> list = new List<CollectionTabData>();
		List<int> list2 = (from i in userData.PlateList
			where i.stock > 0
			select i.itemId).ToList();
		List<int> newPlateList = userData.NewPlateList;
		List<int> favoritePlateList = userData.FavoritePlateList;
		SortedDictionary<int, List<int>> sortedDictionary = new SortedDictionary<int, List<int>>();
		if (0 < newPlateList.Count)
		{
			CollectionGenreData collectionGenre = Singleton<DataManager>.Instance.GetCollectionGenre(2);
			List<PlateData> list3 = new List<PlateData>();
			List<int> list4 = new List<int>();
			int num = ((10 < newPlateList.Count) ? 10 : newPlateList.Count);
			for (int j = 0; j < num; j++)
			{
				PlateData plate = Singleton<DataManager>.Instance.GetPlate(newPlateList[j]);
				list3.Add(plate);
				list4.Add(plate.GetID());
			}
			sortedDictionary.Add(collectionGenre.GetID(), list4);
		}
		if (0 < favoritePlateList.Count)
		{
			CollectionGenreData collectionGenre2 = Singleton<DataManager>.Instance.GetCollectionGenre(100);
			List<PlateData> list5 = new List<PlateData>();
			List<int> list6 = new List<int>();
			int num2 = ((30 < favoritePlateList.Count) ? 30 : favoritePlateList.Count);
			for (int k = 0; k < num2; k++)
			{
				PlateData plate2 = Singleton<DataManager>.Instance.GetPlate(favoritePlateList[k]);
				list5.Add(plate2);
			}
			list5 = list5.OrderBy((PlateData x) => x.priority).ToList();
			foreach (PlateData item3 in list5)
			{
				list6.Add(item3.GetID());
			}
			sortedDictionary.Add(collectionGenre2.GetID(), list6);
		}
		CollectionGenreData collectionGenre3 = Singleton<DataManager>.Instance.GetCollectionGenre(1);
		List<int> list7 = new List<int>();
		int equipPlateID = userData.Detail.EquipPlateID;
		list7.Add(equipPlateID);
		sortedDictionary.Add(collectionGenre3.GetID(), list7);
		foreach (KeyValuePair<int, PlateData> item4 in from x in Singleton<DataManager>.Instance.GetPlates()
			orderby x.Value.priority
			select x)
		{
			int id2 = item4.Value.genre.id;
			bool num3 = list2.Contains(item4.Value.GetID());
			bool flag = item4.Value.dispCond == ItemDispKind.None || item4.Value.disable;
			if ((!num3 && !flag) || id2 == 101)
			{
				continue;
			}
			if (sortedDictionary.ContainsKey(id2))
			{
				int iD = item4.Value.GetID();
				if (!sortedDictionary[id2].Contains(iD))
				{
					sortedDictionary[id2].Add(iD);
				}
			}
			else
			{
				List<int> value = new List<int> { item4.Value.GetID() };
				sortedDictionary.Add(id2, value);
			}
		}
		List<CollectionData> list8 = new List<CollectionData>();
		PlateData plateData = new PlateData();
		List<ReadOnlyCollection<int>> list9 = new List<ReadOnlyCollection<int>>();
		AssetManager assetManager = AssetManager.Instance();
		List<int> list10 = new List<int>();
		plateData = Singleton<DataManager>.Instance.GetPlate(2);
		Singleton<DataManager>.Instance.GetCollectionGenre(101);
		CollectionData collectionData = new CollectionData
		{
			NetOpenName = plateData.netOpenName,
			DataName = plateData.dataName,
			Disable = plateData.disable,
			Genre = plateData.genre,
			IsDefault = plateData.isDefault,
			IsHave = true,
			IsDisp = true,
			NormText = plateData.normText,
			Priority = plateData.priority,
			ID = plateData.GetID(),
			NameStr = plateData.name.str
		};
		list8.Add(collectionData);
		list10.Add(collectionData.ID);
		if (0 < favoritePlateList.Count)
		{
			plateData = Singleton<DataManager>.Instance.GetPlate(3);
			CollectionData collectionData2 = new CollectionData
			{
				NetOpenName = plateData.netOpenName,
				DataName = plateData.dataName,
				Disable = plateData.disable,
				Genre = plateData.genre,
				IsDefault = plateData.isDefault,
				IsHave = true,
				IsDisp = true,
				NormText = plateData.normText,
				Priority = plateData.priority,
				ID = plateData.GetID(),
				NameStr = plateData.name.str
			};
			list8.Add(collectionData2);
			list10.Add(collectionData2.ID);
		}
		sortedDictionary.Add(101, list10);
		foreach (KeyValuePair<int, CollectionGenreData> item5 in from x in Singleton<DataManager>.Instance.GetCollectionGenres()
			orderby x.Value.priority
			select x)
		{
			if (sortedDictionary.ContainsKey(item5.Value.GetID()))
			{
				ReadOnlyCollection<int> item = new ReadOnlyCollection<int>(sortedDictionary[item5.Value.GetID()]);
				list9.Add(item);
				Sprite tabTitleSprite = assetManager.GetTabTitleSprite(item5.Value.FileName);
				list.Add(new CollectionTabData(Utility.ConvertColor(item5.Value.Color), tabTitleSprite, item5.Value.genreNameTwoLine));
			}
		}
		for (int l = 0; l < list9.Count; l++)
		{
			for (int n = 0; n < list9[l].Count; n++)
			{
				int id = list9[l][n];
				if (!list8.Any((CollectionData c) => c.GetID() == id))
				{
					plateData = Singleton<DataManager>.Instance.GetPlate(id);
					bool flag2 = list2.Contains(plateData.GetID());
					bool flag3 = plateData.dispCond == ItemDispKind.None || plateData.disable;
					if (flag2 || flag3)
					{
						bool isNew = newPlateList.Contains(plateData.GetID());
						bool isFavorite = favoritePlateList.Contains(plateData.GetID());
						CollectionData item2 = new CollectionData
						{
							NetOpenName = plateData.netOpenName,
							DataName = plateData.dataName,
							Disable = plateData.disable,
							Genre = plateData.genre,
							IsDefault = plateData.isDefault,
							IsHave = flag2,
							IsNew = isNew,
							IsDisp = flag3,
							IsFavorite = isFavorite,
							NormText = plateData.normText,
							ReleaseTagName = plateData.releaseTagName,
							Priority = plateData.priority,
							ID = plateData.GetID(),
							NameStr = plateData.name.str
						};
						list8.Add(item2);
					}
				}
			}
		}
		if (list8.Count > 0 && userData.Detail.EquipPlateID == 0)
		{
			int setting_id = 1;
			userData.Detail.EquipPlateID = setting_id;
			int num4 = list8.FindIndex((CollectionData m) => m.ID == setting_id);
			if (num4 >= 0)
			{
				list8[num4].IsDefault = true;
				list8[num4].IsHave = true;
			}
		}
		_plate[monitorId].Initialize(list9, list8, list, this, _monitors[monitorId], newPlateList.Count > 0, userData.Detail.EquipPlateID);
	}

	public bool IsHaveNewNamePlate(int monitorId)
	{
		return _plate[monitorId].IsHaveNewIcon();
	}

	public CollectionData GetPlateById(int monitorId, int targetId)
	{
		return _plate[monitorId].GetCollectionById(targetId);
	}

	public CollectionData GetPlate(int monitorId, int diffIndex)
	{
		return _plate[monitorId].GetCollection(diffIndex);
	}

	public bool IsPlateBoundary(int monitorId, int diffIndex, out int overCount)
	{
		return _plate[monitorId].IsCollectionBoundary(diffIndex, out overCount);
	}

	public int GetAllPlateNum(int monitorId)
	{
		return _plate[monitorId].GetAllCollectionNum();
	}

	public int GetCurrentPlateIndex(int monitorId)
	{
		return _plate[monitorId].GetCurrentIndex();
	}

	private string PlateCategoryName(int monitorId, int diff)
	{
		int num = _plate[monitorId].CategoryIndex + diff;
		if (num < 0)
		{
			num = _plate[monitorId].TabData.Count - 1;
		}
		else if (_plate[monitorId].TabData.Count <= num)
		{
			num = 0;
		}
		return _plate[monitorId].CategoryName(num);
	}

	private void ReplaceInformationNamePlate(int monitorId, int collectionId)
	{
		Texture2D plateTexture2D = container.assetManager.GetPlateTexture2D(collectionId);
		container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30004, monitorId, plateTexture2D));
	}

	private void ChangeEquipmentPlate(int monitorId, int collectionId)
	{
		_monitors[monitorId].PushDecideButton();
		ReplaceInformationNamePlate(monitorId, collectionId);
		Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPlateID = collectionId;
	}

	private void InputPartnerSequence(int monitorId)
	{
		if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
		{
			bool inputLongPush = InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L);
			bool flag = _partner[monitorId].CollectionListLeft(inputLongPush);
			_partner[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPartnerID);
			SetInputLockInfo(monitorId, flag ? 200 : 100);
		}
		else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
		{
			bool inputLongPush2 = InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L);
			bool flag2 = _partner[monitorId].CollectionListRight(inputLongPush2);
			_partner[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPartnerID);
			SetInputLockInfo(monitorId, flag2 ? 200 : 100);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E2))
		{
			_partner[monitorId].ShiftCategoryLeft();
			_partner[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPartnerID);
			SetInputLockInfo(monitorId, 200f);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E8))
		{
			_partner[monitorId].ShiftCategoryRight();
			_partner[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPartnerID);
			SetInputLockInfo(monitorId, 200f);
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
		{
			_subSequence[monitorId] = SubSequence.SelectCollectionType;
			_monitors[monitorId].ChangeSubSequence(SubSequence.SelectCollectionType);
			_partner[monitorId].RefreshIndex();
			SetInputLockInfo(monitorId, 550f);
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
		{
			CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
			int equipPartnerID = Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPartnerID;
			int iD = currentCenterCollectionData.GetID();
			if (currentCenterCollectionData != null && equipPartnerID != iD && currentCenterCollectionData.IsHave)
			{
				SoundManager.SetPartnerVoiceCue(monitorId, currentCenterCollectionData.GetID());
				SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000251, monitorId);
				ChangeEquipmentPartner(monitorId, iD);
				_partner[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPartnerID);
			}
		}
		else if (InputManager.SlideAreaLr(monitorId))
		{
			SlideScrollRight(monitorId, ref _partner[monitorId]);
		}
		else if (InputManager.SlideAreaRl(monitorId))
		{
			SlideScrollLeft(monitorId, ref _partner[monitorId]);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B4) || InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B5))
		{
			if (CanMoveToPresentSequence(monitorId))
			{
				_subSequence[monitorId] = SubSequence.PartnerPresent;
				_monitors[monitorId].ChangeSubSequence(SubSequence.PartnerPresent);
				_monitors[monitorId].InPartnerRoomUIOut();
				InitializePartnerPresent(monitorId);
			}
		}
		else
		{
			_monitors[monitorId].SetScrollCard(isVisible: false);
		}
	}

	public bool CanMoveToPresentSequence(int monitorId)
	{
		CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
		if (!Singleton<DataManager>.Instance.GetPartner(currentCenterCollectionData.ID).isCopyright)
		{
			return currentCenterCollectionData.IsHave;
		}
		return false;
	}

	private void CreatePartner(int monitorId)
	{
		CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
		PartnerData partner = Singleton<DataManager>.Instance.GetPartner(currentCenterCollectionData.ID);
		_monitors[monitorId].CreatePartner(partner.naviChara.id);
	}

	private void SetPartnerName(int monitorId)
	{
		CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
		PartnerData partner = Singleton<DataManager>.Instance.GetPartner(currentCenterCollectionData.ID);
		_monitors[monitorId].SetPartnerName(partner.naviChara.str);
	}

	private void CreatePartnerData(int monitorId)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		List<CollectionTabData> list = new List<CollectionTabData>();
		List<int> list2 = (from i in userData.PartnerList
			where i.stock > 0
			select i into p
			select p.itemId).ToList();
		List<int> newPartnerList = userData.NewPartnerList;
		List<CollectionData> list3 = new List<CollectionData>();
		List<ReadOnlyCollection<int>> list4 = new List<ReadOnlyCollection<int>>();
		SortedDictionary<int, List<int>> sortedDictionary = new SortedDictionary<int, List<int>>();
		if (0 < newPartnerList.Count)
		{
			CollectionGenreData collectionGenre = Singleton<DataManager>.Instance.GetCollectionGenre(2);
			List<PartnerData> list5 = new List<PartnerData>();
			List<int> list6 = new List<int>();
			int num = ((10 < newPartnerList.Count) ? 10 : newPartnerList.Count);
			for (int j = 0; j < num; j++)
			{
				PartnerData partner = Singleton<DataManager>.Instance.GetPartner(newPartnerList[j]);
				list5.Add(partner);
				list6.Add(partner.GetID());
			}
			sortedDictionary.Add(collectionGenre.GetID(), list6);
		}
		foreach (KeyValuePair<int, PartnerData> item3 in from x in Singleton<DataManager>.Instance.GetPartners()
			orderby x.Value.priority
			select x)
		{
			int id2 = item3.Value.genre.id;
			bool num2 = list2.Contains(item3.Value.GetID());
			bool flag = item3.Value.dispCond == ItemDispKind.None && Singleton<EventManager>.Instance.IsOpenEvent(item3.Value.eventName.id);
			if (num2 || flag)
			{
				if (sortedDictionary.ContainsKey(id2))
				{
					sortedDictionary[id2].Add(item3.Value.GetID());
					continue;
				}
				List<int> value = new List<int> { item3.Value.GetID() };
				sortedDictionary.Add(id2, value);
			}
		}
		AssetManager assetManager = AssetManager.Instance();
		foreach (KeyValuePair<int, CollectionGenreData> item4 in from x in Singleton<DataManager>.Instance.GetCollectionGenres()
			orderby x.Value.priority
			select x)
		{
			if (sortedDictionary.ContainsKey(item4.Value.GetID()))
			{
				ReadOnlyCollection<int> item = new ReadOnlyCollection<int>(sortedDictionary[item4.Value.GetID()]);
				list4.Add(item);
				Sprite tabTitleSprite = assetManager.GetTabTitleSprite(item4.Value.FileName);
				list.Add(new CollectionTabData(Utility.ConvertColor(item4.Value.Color), tabTitleSprite, item4.Value.genreNameTwoLine));
			}
		}
		for (int k = 0; k < list4.Count; k++)
		{
			for (int l = 0; l < list4[k].Count; l++)
			{
				int id = list4[k][l];
				if (!list3.Any((CollectionData c) => c.GetID() == id))
				{
					PartnerData partner2 = Singleton<DataManager>.Instance.GetPartner(id);
					bool flag2 = list2.Contains(partner2.GetID());
					bool flag3 = partner2.dispCond == ItemDispKind.None;
					if (flag2 || flag3)
					{
						bool isNew = newPartnerList.Contains(partner2.GetID());
						CollectionData item2 = new CollectionData
						{
							NetOpenName = partner2.netOpenName,
							DataName = partner2.dataName,
							Disable = partner2.disable,
							Genre = partner2.genre,
							IsDefault = partner2.isDefault,
							IsHave = flag2,
							IsNew = isNew,
							IsDisp = flag3,
							NormText = partner2.normText,
							ReleaseTagName = partner2.releaseTagName,
							Priority = partner2.priority,
							ID = partner2.GetID(),
							NameStr = partner2.name.str
						};
						list3.Add(item2);
					}
				}
			}
		}
		if (list3.Count > 0 && userData.Detail.EquipPartnerID == 0)
		{
			int setting_id = 1;
			userData.Detail.EquipPartnerID = setting_id;
			int num3 = list3.FindIndex((CollectionData m) => m.ID == setting_id);
			if (num3 >= 0)
			{
				list3[num3].IsDefault = true;
				list3[num3].IsHave = true;
			}
		}
		_partner[monitorId].Initialize(list4, list3, list, this, _monitors[monitorId], newPartnerList.Count > 0, userData.Detail.EquipPartnerID, isCurrentSet: true);
	}

	public CollectionData GetPartnerById(int monitorId, int targetId)
	{
		return _partner[monitorId].GetCollectionById(targetId);
	}

	public CollectionData GetPartner(int monitorId, int diffIndex)
	{
		return _partner[monitorId].GetCollection(diffIndex);
	}

	public int GetAllPartnerNum(int monitorId)
	{
		return _partner[monitorId].GetAllCollectionNum();
	}

	public bool IsPartnerBoundary(int monitorId, int diffIndex, out int overCount)
	{
		return _partner[monitorId].IsCollectionBoundary(diffIndex, out overCount);
	}

	private string PartnerCategoryName(int monitorId, int diff)
	{
		int num = _partner[monitorId].CategoryIndex + diff;
		if (num < 0)
		{
			num = _partner[monitorId].TabData.Count - 1;
		}
		else if (_partner[monitorId].TabData.Count <= num)
		{
			num = 0;
		}
		return _partner[monitorId].CategoryName(num);
	}

	public bool IsHaveNewPartner(int monitorId)
	{
		return _partner[monitorId].IsHaveNewIcon();
	}

	private void ChangeEquipmentPartner(int monitorId, int collectionId)
	{
		_monitors[monitorId].PushDecideButton();
		Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPartnerID = collectionId;
	}

	private void ChangeEquipmentPartnerWithoutUIRefresh(int monitorId, int collectionId)
	{
		Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPartnerID = collectionId;
	}

	public void InitializePartnerPresent(int monitorId)
	{
		_monitors[monitorId].SetPartnerRoomActive(active: true);
		CreatePartner(monitorId);
		SetPartnerName(monitorId);
		presentRoomButtonUiInWaitTime[monitorId] = 0.55f;
		buttonFadeIn[monitorId] = false;
		SetInputLockInfo(monitorId, 2000f);
		container.monoBehaviour.StartCoroutine(PlayPartnerRoomEntryVoice(monitorId));
		SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_COLLECTION_INTIMACY, monitorId);
		_monitors[monitorId].SetPresentNumText(presentNum[monitorId]);
		UpdateIntimateItemNumUI(monitorId);
		CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
		PartnerData partner = Singleton<DataManager>.Instance.GetPartner(currentCenterCollectionData.ID);
		int displayIntimateNum = 0;
		HasPartnerClosenessData(monitorId, partner.GetID(), out var outPartnerClosenessesData);
		if (outPartnerClosenessesData != null)
		{
			displayIntimateNum = outPartnerClosenessesData.closeness;
		}
		_monitors[monitorId].UpdateDisplayIntimateNumText(displayIntimateNum);
		int presentTargetIntimate = 0;
		bool presentTargetVisable = HasNextReward(monitorId, partner.GetID(), out presentTargetIntimate);
		_monitors[monitorId].SetPresentTargetVisable(presentTargetVisable);
		_monitors[monitorId].SetPresentTargetNum(presentTargetIntimate);
		longPushCount[monitorId] = 0;
		touchCounter[monitorId] = 0;
		touchWaitTimer[monitorId] = 2.5f;
	}

	private void UpdatePartnerPresent(int monitorId)
	{
		float num = presentRoomButtonUiInWaitTime[monitorId];
		presentRoomButtonUiInWaitTime[monitorId] -= Time.deltaTime;
		if (num > 0f && presentRoomButtonUiInWaitTime[monitorId] <= 0f)
		{
			_monitors[monitorId].InPartnerRoomUIIn();
			UpdatePresentRoomButtonVisable(monitorId);
			_monitors[monitorId].ChangeFlatButtonDefine(2, 33);
			buttonFadeIn[monitorId] = true;
		}
		touchWaitTimer[monitorId] += Time.deltaTime;
		if (touchWaitTimer[monitorId] > 2.5f)
		{
			touchWaitTimer[monitorId] = 2.5f;
		}
	}

	private void InputPartnerPresentSequence(int monitorId)
	{
		if (!buttonFadeIn[monitorId])
		{
			return;
		}
		if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
		{
			if (!InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
			{
				longPushCount[monitorId] = 0;
			}
			else
			{
				longPushCount[monitorId]++;
			}
			CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
			bool canAdd = false;
			if (longPushCount[monitorId] < 5)
			{
				AddPresentNum(monitorId, currentCenterCollectionData.ID, 1, out canAdd);
			}
			else
			{
				AddPresentNum(monitorId, currentCenterCollectionData.ID, 10, out canAdd);
			}
			if (canAdd)
			{
				_monitors[monitorId].SetActiveButtonAnimation(4);
			}
			UpdatePresentRoomButtonVisable(monitorId);
			SetInputLockInfo(monitorId, 100f);
			_monitors[monitorId].SetPresentNumText(presentNum[monitorId]);
			UpdateIntimateItemNumUI(monitorId);
		}
		else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
		{
			if (!InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
			{
				longPushCount[monitorId] = 0;
			}
			else
			{
				longPushCount[monitorId]++;
			}
			bool canSub = false;
			if (longPushCount[monitorId] < 5)
			{
				SubPresentNum(monitorId, 1, out canSub);
			}
			else
			{
				SubPresentNum(monitorId, 10, out canSub);
			}
			if (canSub)
			{
				_monitors[monitorId].SetActiveButtonAnimation(5);
			}
			UpdatePresentRoomButtonVisable(monitorId);
			SetInputLockInfo(monitorId, 100f);
			_monitors[monitorId].SetPresentNumText(presentNum[monitorId]);
			UpdateIntimateItemNumUI(monitorId);
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
		{
			_monitors[monitorId].cameFromPartnerPresent = true;
			_monitors[monitorId].OutPartnerRoom();
			_monitors[monitorId].OutPartnerRoomUiOut();
			_monitors[monitorId].SetActiveButtonAnimation(3);
			container.monoBehaviour.StartCoroutine(ChangeSubScene(monitorId));
			ResetPresentNum(monitorId);
			LoadCollectionDataSelectable(monitorId, createTitle: true, createIcon: true, createPlate: true, createPartner: false, createFrame: true);
			SetInputLockInfo(monitorId, 1500f);
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
		{
			if (presentNum[monitorId] > 0)
			{
				_subSequence[monitorId] = SubSequence.PartnerPresentConfirm;
				_monitors[monitorId].ChangeSubSequence(SubSequence.PartnerPresentConfirm);
				_monitors[monitorId].SetVisibleButton(false, 4, 5);
				_monitors[monitorId].SetActiveButtonAnimation(2);
				_monitors[monitorId].ChangeFlatButtonSymbol(2, 0);
				_monitors[monitorId].ChangeFlatButtonSymbol(3, 1);
				SetPresentConfirmMessageText(monitorId);
				SetInputLockInfo(monitorId, 550f);
			}
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B1, InputManager.TouchPanelArea.B8, InputManager.TouchPanelArea.C1, InputManager.TouchPanelArea.C2, InputManager.TouchPanelArea.E1))
		{
			TouchProcess(monitorId);
		}
	}

	private void TouchProcess(int monitorId)
	{
		if (!(touchWaitTimer[monitorId] < 2.5f))
		{
			touchCounter[monitorId]++;
			if (touchCounter[monitorId] >= 2)
			{
				touchWaitTimer[monitorId] = 0f;
				touchCounter[monitorId] = 0;
				CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
				PartnerData partner = Singleton<DataManager>.Instance.GetPartner(currentCenterCollectionData.ID);
				SoundManager.SetPartnerVoiceCue(monitorId, partner.name.id);
				SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000252, monitorId);
				_monitors[monitorId].PlayPartnerFunLoopOnceTime();
			}
		}
	}

	private IEnumerator ChangeSubScene(int monitorId)
	{
		yield return new WaitForSeconds(0.55f);
		_monitors[monitorId].SetPartnerRoomActive(active: false);
		_subSequence[monitorId] = SubSequence.SelectCollectionType;
		_monitors[monitorId].ChangeSubSequence(SubSequence.SelectCollectionType);
	}

	public IEnumerator PlayPartnerRoomEntryVoice(int monitorId)
	{
		yield return new WaitForSeconds(0.8f);
		CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
		PartnerData partner = Singleton<DataManager>.Instance.GetPartner(currentCenterCollectionData.ID);
		if (Enum.TryParse<Mai2.Voice_Partner_000001.Cue>(partner.partnerRoomEntryVoice, out var result))
		{
			SoundManager.SetPartnerVoiceCue(monitorId, partner.name.id);
			SoundManager.PlayPartnerVoice(result, monitorId);
		}
	}

	private void AddPartnerCloseness(int monitorId, int partnerId, int addCloseness)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		UserPartnerCloseness outPartnerClosenessesData = new UserPartnerCloseness();
		if (!HasPartnerClosenessData(monitorId, partnerId, out outPartnerClosenessesData))
		{
			UserPartnerCloseness userPartnerCloseness = new UserPartnerCloseness();
			userPartnerCloseness.partnerId = partnerId;
			userPartnerCloseness.closeness = 0;
			userData.PartnerClosenesses.Add(userPartnerCloseness);
			outPartnerClosenessesData = userPartnerCloseness;
		}
		outPartnerClosenessesData.closeness += addCloseness;
		foreach (UserItem intimateItem in userData.IntimateItemList)
		{
			if (intimateItem.itemId == 10001)
			{
				intimateItem.stock -= addCloseness;
			}
		}
	}

	private void AddPresentNum(int monitorId, int partnerId, int addNum, out bool canAdd)
	{
		int canAddNum = 0;
		CanAddPresentNum(monitorId, partnerId, addNum, out canAddNum);
		presentNum[monitorId] += canAddNum;
		canAdd = ((canAddNum != 0) ? true : false);
	}

	private void SubPresentNum(int monitorId, int subNum, out bool canSub)
	{
		int canSubNum = 0;
		CanSubPresentNum(monitorId, subNum, out canSubNum);
		presentNum[monitorId] -= canSubNum;
		canSub = ((canSubNum != 0) ? true : false);
	}

	public bool CanAddPresentNum(int monitorId, int partnerId, int addNum, out int canAddNum)
	{
		canAddNum = 0;
		foreach (UserItem intimateItem in Singleton<UserDataManager>.Instance.GetUserData(monitorId).IntimateItemList)
		{
			if (intimateItem.itemId == 10001)
			{
				if (intimateItem.stock - presentNum[monitorId] >= addNum)
				{
					canAddNum = addNum;
				}
				else
				{
					canAddNum = intimateItem.stock - presentNum[monitorId];
				}
				break;
			}
		}
		UserPartnerCloseness outPartnerClosenessesData = new UserPartnerCloseness();
		bool num = HasPartnerClosenessData(monitorId, partnerId, out outPartnerClosenessesData);
		int num2 = 0;
		num2 = ((!num) ? 99999 : (99999 - outPartnerClosenessesData.closeness));
		if (canAddNum + presentNum[monitorId] > num2)
		{
			canAddNum = num2 - presentNum[monitorId];
		}
		return canAddNum > 0;
	}

	public bool CanSubPresentNum(int monitorId, int subNum, out int canSubNum)
	{
		canSubNum = 0;
		if (presentNum[monitorId] == 0)
		{
			canSubNum = 0;
		}
		if (subNum > presentNum[monitorId])
		{
			canSubNum = presentNum[monitorId];
		}
		else
		{
			canSubNum = subNum;
		}
		return canSubNum > 0;
	}

	public bool HasPartnerClosenessData(int monitorId, int partnerId, out UserPartnerCloseness outPartnerClosenessesData)
	{
		bool result = false;
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		outPartnerClosenessesData = null;
		foreach (UserPartnerCloseness partnerCloseness in userData.PartnerClosenesses)
		{
			if (partnerCloseness.partnerId == partnerId)
			{
				outPartnerClosenessesData = partnerCloseness;
				result = true;
			}
		}
		return result;
	}

	private void CheckPartnerClosenessRewardList(int monitorId, int partnerId, int naviCharaId, out List<PartnerClosenessData> newRewardList)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		UserPartnerCloseness outPartnerClosenessesData = new UserPartnerCloseness();
		HasPartnerClosenessData(monitorId, partnerId, out outPartnerClosenessesData);
		newRewardList = new List<PartnerClosenessData>();
		if (outPartnerClosenessesData == null)
		{
			return;
		}
		int closeness = outPartnerClosenessesData.closeness;
		Safe.ReadonlySortedDictionary<int, PartnerClosenessData> partnerClosenessDatas = Singleton<DataManager>.Instance.GetPartnerClosenessDatas();
		List<PartnerClosenessData> list = new List<PartnerClosenessData>();
		foreach (KeyValuePair<int, PartnerClosenessData> item in partnerClosenessDatas)
		{
			if (item.Value.partnerName.id == partnerId)
			{
				list.Add(item.Value);
			}
		}
		foreach (PartnerClosenessData reward in list)
		{
			if (reward.closeness > closeness)
			{
				continue;
			}
			bool flag = false;
			switch (reward.partnerRewardType)
			{
			case PartnerRewardType.Character:
				if (userData.CharaList.Find((UserChara c) => c.ID == reward.CharacterId.id) != null)
				{
					flag = true;
				}
				break;
			case PartnerRewardType.MusicNew:
				if (userData.MusicUnlockList.Contains(reward.MusicId.id))
				{
					flag = true;
				}
				break;
			case PartnerRewardType.Plate:
				if (userData.PlateList.Find((UserItem c) => c.itemId == reward.NamePlate.id) != null)
				{
					flag = true;
				}
				break;
			case PartnerRewardType.Frame:
				if (userData.FrameList.Find((UserItem c) => c.itemId == reward.Frame.id) != null)
				{
					flag = true;
				}
				break;
			case PartnerRewardType.Title:
				if (userData.TitleList.Find((UserItem c) => c.itemId == reward.Title.id) != null)
				{
					flag = true;
				}
				break;
			case PartnerRewardType.Icon:
				if (userData.IconList.Find((UserItem c) => c.itemId == reward.Icon.id) != null)
				{
					flag = true;
				}
				break;
			}
			if (!flag)
			{
				newRewardList.Add(reward);
			}
		}
	}

	public void UpdatePartnerIntimateCountRewarded(int monitorId)
	{
		List<UserPartnerCloseness> partnerClosenesses = Singleton<UserDataManager>.Instance.GetUserData(monitorId).PartnerClosenesses;
		for (int i = 0; i < partnerClosenesses.Count; i++)
		{
			Safe.ReadonlySortedDictionary<int, PartnerClosenessData> partnerClosenessDatas = Singleton<DataManager>.Instance.GetPartnerClosenessDatas();
			List<PartnerClosenessData> list = new List<PartnerClosenessData>();
			foreach (KeyValuePair<int, PartnerClosenessData> item in partnerClosenessDatas)
			{
				if (Singleton<DataManager>.Instance.GetPartner(item.Value.partnerName.id)?.naviChara.id == partnerClosenesses[i].partnerId)
				{
					list.Add(item.Value);
				}
			}
			foreach (PartnerClosenessData item2 in list)
			{
				if (item2.closeness <= partnerClosenesses[i].closeness)
				{
					partnerClosenesses[i].intimateCountRewarded = item2.closeness;
				}
			}
		}
	}

	private void AddRewardCollections(int monitorId, List<PartnerClosenessData> newRewardList)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		int num = 0;
		foreach (PartnerClosenessData newReward in newRewardList)
		{
			switch (newReward.partnerRewardType)
			{
			case PartnerRewardType.Character:
				num = newReward.CharacterId.id;
				if (Singleton<DataManager>.Instance.GetChara(num) != null)
				{
					userData.AddCollections(UserData.Collection.Chara, num, addNewGet: true);
				}
				break;
			case PartnerRewardType.Frame:
				num = newReward.Frame.id;
				if (Singleton<DataManager>.Instance.GetFrame(num) != null)
				{
					userData.AddCollections(UserData.Collection.Frame, num, addNewGet: true);
				}
				break;
			case PartnerRewardType.Icon:
				num = newReward.Icon.id;
				if (Singleton<DataManager>.Instance.GetIcon(num) != null)
				{
					userData.AddCollections(UserData.Collection.Icon, num, addNewGet: true);
				}
				break;
			case PartnerRewardType.MusicNew:
				num = newReward.MusicId.id;
				if (Singleton<DataManager>.Instance.GetMusic(num) != null)
				{
					userData.AddUnlockMusic(UserData.MusicUnlock.Base, num);
				}
				break;
			case PartnerRewardType.Plate:
				num = newReward.NamePlate.id;
				if (Singleton<DataManager>.Instance.GetPlate(num) != null)
				{
					userData.AddCollections(UserData.Collection.Plate, num, addNewGet: true);
				}
				break;
			case PartnerRewardType.Title:
				num = newReward.Title.id;
				if (Singleton<DataManager>.Instance.GetTitle(num) != null)
				{
					userData.AddCollections(UserData.Collection.Title, num, addNewGet: true);
				}
				break;
			}
		}
	}

	public void UpdateIntimateItemNumUI(int monitorId)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		int intimateItemNumText = 0;
		foreach (UserItem intimateItem in userData.IntimateItemList)
		{
			if (intimateItem.itemId == 10001)
			{
				intimateItemNumText = intimateItem.stock;
			}
		}
		_monitors[monitorId].SetIntimateItemNumText(intimateItemNumText);
	}

	public void ResetPresentNum(int monitorId)
	{
		presentNum[monitorId] = 0;
	}

	private void SetPresentConfirmMessageText(int monitorId)
	{
		CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
		PartnerData partner = Singleton<DataManager>.Instance.GetPartner(currentCenterCollectionData.ID);
		_monitors[monitorId].SetPresentConfirmMessageText(partner.naviChara.str, presentNum[monitorId]);
	}

	private bool CanAddPresent(int monitorId)
	{
		CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
		int canAddNum = 0;
		CanAddPresentNum(monitorId, currentCenterCollectionData.ID, 1, out canAddNum);
		if (canAddNum != 0)
		{
			return true;
		}
		return false;
	}

	private bool CanSubPresent(int monitorId)
	{
		int canSubNum = 0;
		CanSubPresentNum(monitorId, 1, out canSubNum);
		if (canSubNum != 0)
		{
			return true;
		}
		return false;
	}

	private bool CanGivePresent(int monitorId)
	{
		if (presentNum[monitorId] != 0)
		{
			return true;
		}
		return false;
	}

	public void UpdatePresentRoomButtonVisable(int monitorId)
	{
		bool flag = CanAddPresent(monitorId);
		if (_monitors[monitorId].GetVisibleButton(4) != flag)
		{
			_monitors[monitorId].SetVisibleButton(flag, 4);
		}
		bool flag2 = CanSubPresent(monitorId);
		if (_monitors[monitorId].GetVisibleButton(5) != flag2)
		{
			_monitors[monitorId].SetVisibleButton(flag2, 5);
		}
		bool flag3 = CanGivePresent(monitorId);
		if (_monitors[monitorId].GetVisibleButton(2) != flag3)
		{
			_monitors[monitorId].SetVisibleButton(flag3, 2);
		}
	}

	public bool HasNextReward(int monitorId, int partnerId, out int presentTargetIntimate)
	{
		UserPartnerCloseness outPartnerClosenessesData = new UserPartnerCloseness();
		bool num = HasPartnerClosenessData(monitorId, partnerId, out outPartnerClosenessesData);
		int num2 = 0;
		if (num)
		{
			num2 = outPartnerClosenessesData.closeness;
		}
		Safe.ReadonlySortedDictionary<int, PartnerClosenessData> partnerClosenessDatas = Singleton<DataManager>.Instance.GetPartnerClosenessDatas();
		List<PartnerClosenessData> list = new List<PartnerClosenessData>();
		foreach (KeyValuePair<int, PartnerClosenessData> item in partnerClosenessDatas)
		{
			if (item.Value.partnerName.id == partnerId)
			{
				list.Add(item.Value);
			}
		}
		presentTargetIntimate = 0;
		foreach (PartnerClosenessData item2 in list)
		{
			if (num2 < item2.closeness)
			{
				presentTargetIntimate = item2.closeness - num2;
				break;
			}
		}
		if (presentTargetIntimate <= 0)
		{
			return false;
		}
		return true;
	}

	private void InputPartnerPresentConfirmSequence(int monitorId)
	{
		if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
		{
			_subSequence[monitorId] = SubSequence.PartnerPresent;
			_monitors[monitorId].ChangeSubSequence(SubSequence.PartnerPresent);
			_monitors[monitorId].OutPartnerRoomDialog();
			_monitors[monitorId].SetActiveButtonAnimation(3);
			_monitors[monitorId].ChangeFlatButtonDefine(2, 33);
			_monitors[monitorId].ChangeFlatButtonDefine(3, 6);
			UpdatePresentRoomButtonVisable(monitorId);
			SetInputLockInfo(monitorId, 550f);
		}
		else
		{
			if (!InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
			{
				return;
			}
			CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
			PartnerData partner = Singleton<DataManager>.Instance.GetPartner(currentCenterCollectionData.ID);
			if (presentNum[monitorId] > 0)
			{
				int num = 0;
				HasPartnerClosenessData(monitorId, partner.GetID(), out var outPartnerClosenessesData);
				if (outPartnerClosenessesData != null)
				{
					num = outPartnerClosenessesData.closeness;
				}
				_monitors[monitorId].StartIntimateAnimation(num, num + presentNum[monitorId]);
				AddPartnerCloseness(monitorId, partner.GetID(), presentNum[monitorId]);
				ResetPresentNum(monitorId);
				PlayIntimateUpVoiceRandom(monitorId);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_COLLECTION_PRESENT, monitorId);
			}
			_monitors[monitorId].SetPresentNumText(presentNum[monitorId]);
			UpdateIntimateItemNumUI(monitorId);
			_monitors[monitorId].SetVisibleButton(false, 4, 5, 3, 2);
			List<PartnerClosenessData> newRewardList = new List<PartnerClosenessData>();
			CheckPartnerClosenessRewardList(monitorId, partner.GetID(), partner.naviChara.id, out newRewardList);
			if (newRewardList.Count > 0)
			{
				_monitors[monitorId].ChangeFlatButtonSymbol(2, 4);
				_subSequence[monitorId] = SubSequence.PartnerPresentReward;
				_monitors[monitorId].ChangeSubSequence(SubSequence.PartnerPresentReward);
				InitializePartnerPresentReward(monitorId);
				SetRewardWindowActive(monitorId, active: true);
				_monitors[monitorId].rewardCounter = 0;
				_monitors[monitorId].newRewardList = newRewardList;
			}
			else
			{
				_subSequence[monitorId] = SubSequence.PartnerPresent;
				container.monoBehaviour.StartCoroutine(ShowButtonUIAfterGivingPresent(monitorId));
				int presentTargetIntimate = 0;
				bool presentTargetVisable = HasNextReward(monitorId, partner.GetID(), out presentTargetIntimate);
				_monitors[monitorId].SetPresentTargetVisable(presentTargetVisable);
				_monitors[monitorId].SetPresentTargetNum(presentTargetIntimate);
				_monitors[monitorId].ChangeSubSequence(SubSequence.PartnerPresent);
			}
			_monitors[monitorId].SetActiveButtonAnimation(2);
			_monitors[monitorId].OutPartnerRoomDialog();
			_monitors[monitorId].PlayPartnerEmotionEffectOnceTime();
			_monitors[monitorId].PlayPartnerFunLoopOnceTime();
			SetInputLockInfo(monitorId, 1500f);
		}
	}

	private void PlayIntimateUpVoiceRandom(int monitorId)
	{
		CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
		PartnerData partner = Singleton<DataManager>.Instance.GetPartner(currentCenterCollectionData.ID);
		List<string> obj = new List<string> { partner.intimateUpVoice01, partner.intimateUpVoice02, partner.intimateUpVoice03 };
		List<Mai2.Voice_Partner_000001.Cue> list = new List<Mai2.Voice_Partner_000001.Cue>();
		foreach (string item in obj)
		{
			if (Enum.TryParse<Mai2.Voice_Partner_000001.Cue>(item, out var result))
			{
				list.Add(result);
			}
		}
		if (list.Count != 0)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			SoundManager.SetPartnerVoiceCue(monitorId, partner.name.id);
			SoundManager.PlayPartnerVoice(list[index], monitorId);
		}
	}

	private IEnumerator ShowButtonUIAfterGivingPresent(int monitorId)
	{
		yield return new WaitForSeconds(1.5f);
		_monitors[monitorId].ChangeFlatButtonDefine(2, 33);
		_monitors[monitorId].ChangeFlatButtonDefine(3, 6);
		_monitors[monitorId].SetVisibleButton(true, 3);
		UpdatePresentRoomButtonVisable(monitorId);
	}

	public void InitializePartnerPresentReward(int monitorId)
	{
		_monitors[monitorId].partnerRoomRewardWindowOpened = true;
	}

	private void InputPartnerPresentRewardSequence(int monitorId)
	{
		if (!InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04) || !canSkip)
		{
			return;
		}
		bool playingRewardAnim = _monitors[monitorId].playingRewardAnim;
		int rewardCounter = _monitors[monitorId].rewardCounter;
		List<PartnerClosenessData> list = new List<PartnerClosenessData>();
		list = _monitors[monitorId].newRewardList;
		if (playingRewardAnim)
		{
			RewardFadeOut(monitorId);
			_monitors[monitorId].playingRewardAnim = false;
			_monitors[monitorId].SetActiveButtonAnimation(2);
			if (rewardCounter < list.Count)
			{
				_monitors[monitorId].SetVisibleButton(false, 2);
			}
		}
	}

	private void UpdatePartnerPresentReward(int monitorId)
	{
		List<PartnerClosenessData> list = new List<PartnerClosenessData>();
		list = _monitors[monitorId].newRewardList;
		if (!_monitors[monitorId].playingRewardAnim && _monitors[monitorId].rewardCounter < list.Count)
		{
			SetRewardData(monitorId, list[_monitors[monitorId].rewardCounter]);
			RewardFadeIn(monitorId);
			rewardAnimTimer = 0L;
			canSkip = false;
			_monitors[monitorId].playingRewardAnim = true;
			_monitors[monitorId].rewardCounter++;
		}
		else if (!_monitors[monitorId].playingRewardAnim && _monitors[monitorId].rewardCounter == list.Count)
		{
			AddRewardCollections(monitorId, list);
			UpdatePartnerIntimateCountRewarded(monitorId);
			_subSequence[monitorId] = SubSequence.PartnerPresent;
			_monitors[monitorId].ChangeSubSequence(SubSequence.PartnerPresent);
			_monitors[monitorId].ChangeFlatButtonDefine(2, 33);
			_monitors[monitorId].ChangeFlatButtonDefine(3, 6);
			_monitors[monitorId].SetVisibleButton(true, 3);
			UpdatePresentRoomButtonVisable(monitorId);
			_monitors[monitorId].partnerRoomRewardWindowOpened = false;
			CollectionData currentCenterCollectionData = _partner[monitorId].GetCurrentCenterCollectionData();
			PartnerData partner = Singleton<DataManager>.Instance.GetPartner(currentCenterCollectionData.ID);
			int presentTargetIntimate = 0;
			bool presentTargetVisable = HasNextReward(monitorId, partner.GetID(), out presentTargetIntimate);
			_monitors[monitorId].SetPresentTargetVisable(presentTargetVisable);
			_monitors[monitorId].SetPresentTargetNum(presentTargetIntimate);
			SetInputLockInfo(monitorId, 550f);
		}
		else if (_monitors[monitorId].playingRewardAnim)
		{
			rewardAnimTimer += GameManager.GetGameMSecAdd();
			if (rewardAnimTimer >= 1000 && rewardAnimTimer < 14000)
			{
				canSkip = true;
				_monitors[monitorId].SetVisibleButton(true, 2);
			}
			else if (rewardAnimTimer >= 14000)
			{
				_monitors[monitorId].playingRewardAnim = false;
				_monitors[monitorId].SetVisibleButton(false, 2);
			}
		}
	}

	public void SetRewardData(int monitorId, PartnerClosenessData rewardData)
	{
		RewardDetail rewardDetail = null;
		CollectionWindow collectionWindow = _monitors[monitorId].GetCollectionWindow();
		PartnerRewardType partnerRewardType = rewardData.partnerRewardType;
		try
		{
			switch (partnerRewardType)
			{
			case PartnerRewardType.Character:
			{
				CharaData chara = Singleton<DataManager>.Instance.GetChara(rewardData.CharacterId.id);
				Texture2D characterTexture2D = AssetManager.Instance().GetCharacterTexture2D(chara.thumbnailName);
				Sprite collectSprite4 = Sprite.Create(characterTexture2D, new Rect(0f, 0f, characterTexture2D.width, characterTexture2D.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
				collectionWindow.SetIcon(collectSprite4, chara.name.str);
				rewardDetail = collectionWindow.GetComponent<RewardDetail>();
				break;
			}
			case PartnerRewardType.Title:
			{
				TitleData title = Singleton<DataManager>.Instance.GetTitle(rewardData.Title.id);
				Resources.Load<Sprite>("Common/Sprites/Thumb/UI_CMN_Usertitle_Thumb");
				collectionWindow.SetTitle(title.name.str);
				rewardDetail = collectionWindow.GetComponent<RewardDetail>();
				break;
			}
			case PartnerRewardType.Plate:
			{
				PlateData plate = Singleton<DataManager>.Instance.GetPlate(rewardData.NamePlate.id);
				Texture2D plateTexture2D = AssetManager.Instance().GetPlateTexture2D(plate.GetID());
				Sprite collectSprite3 = Sprite.Create(plateTexture2D, new Rect(0f, 0f, plateTexture2D.width, plateTexture2D.height), new Vector2(0.5f, 0.5f));
				collectionWindow.SetNamePlate(collectSprite3, plate.name.str);
				rewardDetail = collectionWindow.GetComponent<RewardDetail>();
				break;
			}
			case PartnerRewardType.Icon:
			{
				IconData icon = Singleton<DataManager>.Instance.GetIcon(rewardData.Icon.id);
				Texture2D iconTexture2D = AssetManager.Instance().GetIconTexture2D(monitorId, icon.GetID());
				Sprite collectSprite2 = Sprite.Create(iconTexture2D, new Rect(0f, 0f, iconTexture2D.width, iconTexture2D.height), new Vector2(0.5f, 0.5f));
				collectionWindow.SetIcon(collectSprite2, icon.name.str);
				rewardDetail = collectionWindow.GetComponent<RewardDetail>();
				break;
			}
			case PartnerRewardType.Frame:
			{
				FrameData frame = Singleton<DataManager>.Instance.GetFrame(rewardData.Frame.id);
				Texture2D frameTexture2D = AssetManager.Instance().GetFrameTexture2D(frame.GetID());
				Sprite collectSprite = Sprite.Create(frameTexture2D, new Rect(0f, 0f, frameTexture2D.width, frameTexture2D.height), new Vector2(0.5f, 0.5f));
				collectionWindow.SetFrame(collectSprite, frame.name.str);
				rewardDetail = collectionWindow.GetComponent<RewardDetail>();
				break;
			}
			case PartnerRewardType.MusicNew:
				break;
			}
		}
		catch
		{
			switch (partnerRewardType)
			{
			case PartnerRewardType.Frame:
				_ = $"Frame:{rewardData.Frame.id}";
				break;
			case PartnerRewardType.Icon:
				_ = $"Icon:{rewardData.Icon.id}";
				break;
			case PartnerRewardType.Plate:
				_ = $"Plate:{rewardData.NamePlate.id}";
				break;
			case PartnerRewardType.Title:
				_ = $"Title:{rewardData.Title.id}";
				break;
			case PartnerRewardType.Character:
				_ = $"Chara:{rewardData.CharacterId.id}";
				break;
			}
		}
		if (rewardDetail != null)
		{
			rewardDetail.SetActiveCloseButton(isActive: false);
		}
	}

	public void RewardFadeIn(int monitorId)
	{
		CollectionWindow collectionWindow = _monitors[monitorId].GetCollectionWindow();
		collectionWindow.gameObject.SetActive(value: true);
		collectionWindow.Play2(null);
		SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET_02, monitorId);
	}

	public void RewardFadeOut(int monitorId)
	{
		_monitors[monitorId].GetCollectionWindow().Skip();
	}

	public void SetRewardWindowActive(int monitorId, bool active)
	{
		CollectionWindow collectionWindow = _monitors[monitorId].GetCollectionWindow();
		collectionWindow.gameObject.SetActive(active);
		collectionWindow.GetComponent<RewardDetail>().Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
	}

	public void InitalizeShop(int monitorId)
	{
		closeWindowTimer[monitorId] = 0f;
		forceDisableAllButton[monitorId] = false;
	}

	private void InputShopSequence(int monitorId)
	{
		if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
		{
			bool inputLongPush = InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L);
			bool flag = _shopItem[monitorId].CollectionListLeft(inputLongPush);
			CheckShopButton(monitorId);
			container.processManager.CloseWindow(monitorId);
			SetInputLockInfo(monitorId, flag ? 200 : 100);
		}
		else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
		{
			bool inputLongPush2 = InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L);
			bool flag2 = _shopItem[monitorId].CollectionListRight(inputLongPush2);
			CheckShopButton(monitorId);
			container.processManager.CloseWindow(monitorId);
			SetInputLockInfo(monitorId, flag2 ? 200 : 100);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E2))
		{
			_shopItem[monitorId].ShiftCategoryLeft();
			CheckShopButton(monitorId);
			container.processManager.CloseWindow(monitorId);
			SetInputLockInfo(monitorId, 200f);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E8))
		{
			_shopItem[monitorId].ShiftCategoryRight();
			CheckShopButton(monitorId);
			container.processManager.CloseWindow(monitorId);
			SetInputLockInfo(monitorId, 200f);
		}
		if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
		{
			_subSequence[monitorId] = SubSequence.SelectCollectionType;
			_monitors[monitorId].ChangeSubSequence(SubSequence.SelectCollectionType);
			container.processManager.CloseWindow(monitorId);
			SetInputLockInfo(monitorId, 550f);
			LoadCollectionData(monitorId);
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
		{
			CannotBuyItemReason cannotBuyItemReason = CannotBuyItemReason.None;
			if (CanBuyItem(monitorId, 0, out cannotBuyItemReason))
			{
				BuyItem(monitorId);
				_monitors[monitorId].UpdateMaiMaileAcquisitionPlateNum();
				_monitors[monitorId].SetActiveButtonAnimation(2);
				_monitors[monitorId].ReDeployOnShop();
				container.processManager.EnqueueMessage(monitorId, WindowMessageID.BuyItem);
				closeWindowTimer[monitorId] = 0f;
				SetInputLockInfo(monitorId, 500f);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_COLLECTION_ITEM_GET, monitorId);
				int partnerId = 0;
				if (BoughtPartner(monitorId, out partnerId))
				{
					forceDisableAllButton[monitorId] = true;
					_monitors[monitorId].shopPartnerWindowOpened = true;
					SetInputLockInfo(monitorId, 1500f);
					container.monoBehaviour.StartCoroutine(ChangeShopPartnerGetWindowSequence(monitorId, partnerId));
				}
				CheckShopButton(monitorId);
			}
			else if (cannotBuyItemReason == CannotBuyItemReason.PartnerRoomCard)
			{
				_partner[monitorId].SetCategoryIndexAndItemIndexWithItemId(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipPartnerID);
				LoadCollectionData(monitorId);
				if (CanMoveToPresentSequence(monitorId))
				{
					_subSequence[monitorId] = SubSequence.PartnerPresent;
					_monitors[monitorId].ChangeSubSequence(SubSequence.PartnerPresent);
					_monitors[monitorId].InPartnerRoomUIOut();
					InitializePartnerPresent(monitorId);
					SetInputLockInfo(monitorId, 2000f);
				}
				else
				{
					_subSequence[monitorId] = SubSequence.Prtner;
					_monitors[monitorId].ChangeSubSequence(SubSequence.Prtner);
					SetInputLockInfo(monitorId, 550f);
				}
				SetCurrentCollectionType(monitorId, CollectionGenreID.Partner);
			}
		}
		else if (InputManager.SlideAreaLr(monitorId))
		{
			container.processManager.CloseWindow(monitorId);
			SlideScrollRight(monitorId, ref _shopItem[monitorId]);
		}
		else if (InputManager.SlideAreaRl(monitorId))
		{
			container.processManager.CloseWindow(monitorId);
			SlideScrollLeft(monitorId, ref _shopItem[monitorId]);
		}
		else
		{
			_monitors[monitorId].SetScrollCard(isVisible: false);
		}
	}

	private void UpdateShop(int monitorId)
	{
		float num = closeWindowTimer[monitorId];
		closeWindowTimer[monitorId] += Time.deltaTime;
		if (num < 1f && closeWindowTimer[monitorId] >= 1f)
		{
			container.processManager.CloseWindow(monitorId);
		}
	}

	private void CreateShopData(int monitorId)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		List<CollectionTabData> list = new List<CollectionTabData>();
		shopItemStocks.Clear();
		SortedDictionary<int, List<int>> sortedDictionary = new SortedDictionary<int, List<int>>();
		foreach (KeyValuePair<int, ShopItemData> item in from x in Singleton<DataManager>.Instance.GetShopItems()
			orderby x.Value.priority
			select x)
		{
			int id2 = item.Value.shopItemCategoryName.id;
			if (item.Value.inGameVisable && Singleton<EventManager>.Instance.IsOpenEvent(item.Value.eventName.id))
			{
				if (sortedDictionary.ContainsKey(id2))
				{
					sortedDictionary[id2].Add(item.Value.GetID());
					continue;
				}
				List<int> value = new List<int> { item.Value.GetID() };
				sortedDictionary.Add(id2, value);
			}
		}
		List<CollectionData> list2 = new List<CollectionData>();
		ShopItemData shopItemData = new ShopItemData();
		List<ReadOnlyCollection<int>> list3 = new List<ReadOnlyCollection<int>>();
		AssetManager assetManager = AssetManager.Instance();
		bool flag = false;
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, ShopItemCategoryData> item2 in from x in Singleton<DataManager>.Instance.GetShopItemCategories()
			orderby x.Value.priority
			select x)
		{
			int num3 = 0;
			if (sortedDictionary.ContainsKey(item2.Value.GetID()))
			{
				List<int> list4 = new List<int>(sortedDictionary[item2.Value.GetID()]);
				if (num3 == 0 && !flag)
				{
					list4.Insert(0, -1);
					flag = true;
					num3++;
				}
				if (item2.Value.name.id == 7)
				{
					list4.Add(-2);
					num = num2;
				}
				list3.Add(new ReadOnlyCollection<int>(list4));
				Sprite tabTitleSprite = assetManager.GetTabTitleSprite(item2.Value.fileName);
				list.Add(new CollectionTabData(Utility.ConvertColor(item2.Value.color), tabTitleSprite, item2.Value.genreNameTwoLine));
				num2++;
			}
		}
		for (int i = 0; i < list3.Count; i++)
		{
			for (int j = 0; j < list3[i].Count; j++)
			{
				int id = list3[i][j];
				if (!list2.Any((CollectionData c) => c.GetID() == id))
				{
					if (i == 0 && j == 0)
					{
						id = list3[i][1];
						shopItemData = Singleton<DataManager>.Instance.GetShopItem(id);
						CollectionData collectionData = new CollectionData
						{
							NetOpenName = shopItemData.netOpenName,
							DataName = shopItemData.dataName,
							Disable = false,
							Genre = shopItemData.shopItemCategoryName,
							IsDefault = false,
							IsHave = true,
							IsNew = false,
							IsDisp = true,
							NormText = "",
							ReleaseTagName = shopItemData.releaseTagName,
							Priority = shopItemData.priority,
							ID = -1,
							NameStr = shopItemData.name.str
						};
						list2.Add(collectionData);
						shopItemStocks.Add(new ShopItemStock(collectionData.ID, 0));
					}
					else if (i == num && j == list3[i].Count - 1)
					{
						id = list3[i][0];
						shopItemData = Singleton<DataManager>.Instance.GetShopItem(id);
						CollectionData collectionData2 = new CollectionData
						{
							NetOpenName = shopItemData.netOpenName,
							DataName = shopItemData.dataName,
							Disable = false,
							Genre = shopItemData.shopItemCategoryName,
							IsDefault = false,
							IsHave = true,
							IsNew = false,
							IsDisp = true,
							NormText = "",
							ReleaseTagName = shopItemData.releaseTagName,
							Priority = shopItemData.priority,
							ID = -2,
							NameStr = shopItemData.name.str
						};
						list2.Add(collectionData2);
						shopItemStocks.Add(new ShopItemStock(collectionData2.ID, 0));
					}
					else
					{
						shopItemData = Singleton<DataManager>.Instance.GetShopItem(id);
						CollectionData collectionData3 = new CollectionData
						{
							NetOpenName = shopItemData.netOpenName,
							DataName = shopItemData.dataName,
							Disable = false,
							Genre = shopItemData.shopItemCategoryName,
							IsDefault = false,
							IsHave = true,
							IsNew = false,
							IsDisp = true,
							NormText = "",
							ReleaseTagName = shopItemData.releaseTagName,
							Priority = shopItemData.priority,
							ID = shopItemData.GetID(),
							NameStr = shopItemData.name.str
						};
						list2.Add(collectionData3);
						shopItemStocks.Add(new ShopItemStock(collectionData3.ID, shopItemData.itemStock));
					}
				}
			}
		}
		if (list2.Count > 0 && userData.Detail.EquipFrameID == 0)
		{
			int setting_id = 1;
			userData.Detail.EquipFrameID = setting_id;
			int num4 = list2.FindIndex((CollectionData m) => m.ID == setting_id);
			if (num4 >= 0)
			{
				list2[num4].IsDefault = true;
				list2[num4].IsHave = true;
			}
		}
		_shopItem[monitorId].Initialize(list3, list2, list, this, _monitors[monitorId], newGet: false, 0);
	}

	public CollectionData GetShopItemById(int monitorId, int targetId)
	{
		return _shopItem[monitorId].GetCollectionById(targetId);
	}

	public CollectionData GetShopItem(int monitorId, int diffIndex)
	{
		return _shopItem[monitorId].GetCollection(diffIndex);
	}

	public bool IsShopItemBoundary(int monitorId, int diffIndex, out int overCount)
	{
		return _shopItem[monitorId].IsCollectionBoundary(diffIndex, out overCount);
	}

	private string ShopItemCategoryName(int monitorId, int diff)
	{
		int num = _shopItem[monitorId].CategoryIndex + diff;
		if (num < 0)
		{
			num = _shopItem[monitorId].TabData.Count - 1;
		}
		else if (_shopItem[monitorId].TabData.Count <= num)
		{
			num = 0;
		}
		return _shopItem[monitorId].CategoryName(num);
	}

	public bool CanBuyItem(int monitorId, int index, out CannotBuyItemReason cannotBuyItemReason)
	{
		cannotBuyItemReason = CannotBuyItemReason.None;
		CollectionData shopItem = GetShopItem(monitorId, index);
		if (shopItem == null)
		{
			cannotBuyItemReason = CannotBuyItemReason.Invalid;
			return false;
		}
		if (shopItem.ID == -1)
		{
			cannotBuyItemReason = CannotBuyItemReason.Invalid;
			return false;
		}
		if (shopItem.ID == -2)
		{
			cannotBuyItemReason = CannotBuyItemReason.PartnerRoomCard;
			return false;
		}
		ShopItemData shopItem2 = Singleton<DataManager>.Instance.GetShopItem(shopItem.GetID());
		if (shopItem2 == null)
		{
			cannotBuyItemReason = CannotBuyItemReason.Invalid;
			return false;
		}
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		if (userData == null)
		{
			cannotBuyItemReason = CannotBuyItemReason.Invalid;
			return false;
		}
		if (!EnoughShopItemStock(shopItem.ID, userData, out cannotBuyItemReason))
		{
			return false;
		}
		if (!EnoughUserItemStock(shopItem2, userData, out cannotBuyItemReason))
		{
			return false;
		}
		if (userData.Detail.Point < shopItem2.itemCost)
		{
			cannotBuyItemReason = CannotBuyItemReason.NotEnoughMaiMaile;
			return false;
		}
		return true;
	}

	private bool EnoughShopItemStock(int itemId, UserData userData, out CannotBuyItemReason cannotBuyItemReason)
	{
		cannotBuyItemReason = CannotBuyItemReason.None;
		ShopItemStock shopItemStock = shopItemStocks.Find((ShopItemStock c) => c.id == itemId);
		if (shopItemStock == null)
		{
			cannotBuyItemReason = CannotBuyItemReason.Invalid;
			return false;
		}
		UserShopStock userShopStock = userData.ShopStockList.Find((UserShopStock c) => c.shopItemId == itemId);
		if (userShopStock == null)
		{
			return true;
		}
		if (shopItemStock.stock - userShopStock.tradeCount <= 0)
		{
			cannotBuyItemReason = CannotBuyItemReason.ZeroItemStock;
			return false;
		}
		return true;
	}

	private bool EnoughUserItemStock(ShopItemData shopItemData, UserData userData, out CannotBuyItemReason cannotBuyItemReason)
	{
		cannotBuyItemReason = CannotBuyItemReason.None;
		switch (shopItemData.shopItemCategoryName.id)
		{
		case 1:
		{
			UserItem userItem = userData.TicketList.Find((UserItem t) => t.itemId == shopItemData.itemId);
			int num2 = 0;
			if (userItem != null)
			{
				num2 = userItem.stock;
			}
			TicketData ticket = Singleton<DataManager>.Instance.GetTicket(shopItemData.itemId);
			if (ticket == null)
			{
				return false;
			}
			if (num2 + shopItemData.exchangeNum > ticket.maxCount)
			{
				cannotBuyItemReason = CannotBuyItemReason.UserMaxStock;
				return false;
			}
			break;
		}
		case 2:
			if (userData.PartnerList.Find((UserItem c) => c.itemId == shopItemData.itemId) != null)
			{
				cannotBuyItemReason = CannotBuyItemReason.UserMaxStock;
				return false;
			}
			break;
		case 3:
			if (userData.CharaList.Find((UserChara c) => c.ID == shopItemData.itemId) != null)
			{
				cannotBuyItemReason = CannotBuyItemReason.UserMaxStock;
				return false;
			}
			break;
		case 4:
			if (userData.PlateList.Find((UserItem c) => c.itemId == shopItemData.itemId) != null)
			{
				cannotBuyItemReason = CannotBuyItemReason.UserMaxStock;
				return false;
			}
			break;
		case 5:
			if (userData.FrameList.Find((UserItem c) => c.itemId == shopItemData.itemId) != null)
			{
				cannotBuyItemReason = CannotBuyItemReason.UserMaxStock;
				return false;
			}
			break;
		case 6:
			if (userData.TitleList.Find((UserItem c) => c.itemId == shopItemData.itemId) != null)
			{
				cannotBuyItemReason = CannotBuyItemReason.UserMaxStock;
				return false;
			}
			break;
		case 7:
		{
			int num = 0;
			if (userData.IntimateItemList.Count > 0)
			{
				num = userData.IntimateItemList[0].stock;
			}
			if (num + shopItemData.exchangeNum > 9999)
			{
				cannotBuyItemReason = CannotBuyItemReason.UserMaxStock;
				return false;
			}
			break;
		}
		}
		return true;
	}

	private void BuyItem(int monitorId)
	{
		CollectionData itemData = GetShopItem(monitorId, 0);
		ShopItemData shopItem = Singleton<DataManager>.Instance.GetShopItem(itemData.GetID());
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		int itemId = shopItem.itemId;
		UserShopStock userShopStock = userData.ShopStockList.Find((UserShopStock c) => c.shopItemId == itemData.ID);
		if (userShopStock == null)
		{
			userShopStock = new UserShopStock();
			userShopStock.shopItemId = itemData.ID;
			userShopStock.tradeCount = 0;
			userData.ShopStockList.Add(userShopStock);
		}
		userShopStock.tradeCount++;
		UserTradeItem userTradeItem = userData.userTradeItemList.Find((UserTradeItem c) => c.shopItemId == itemData.ID);
		if (userTradeItem == null)
		{
			userTradeItem = new UserTradeItem();
			userTradeItem.shopItemId = itemData.ID;
			userTradeItem.point = 0L;
			userTradeItem.tradeCount = 0;
			userData.userTradeItemList.Add(userTradeItem);
		}
		userTradeItem.point += shopItem.itemCost;
		userTradeItem.tradeCount++;
		userData.Detail.Point -= shopItem.itemCost;
		switch (shopItem.shopItemCategoryName.id)
		{
		case 1:
			if (Singleton<DataManager>.Instance.GetTicket(itemId) != null)
			{
				for (int i = 0; i < shopItem.exchangeNum; i++)
				{
					userData.AddCollections(UserData.Collection.Ticket, itemId);
				}
			}
			break;
		case 2:
			if (Singleton<DataManager>.Instance.GetPartner(itemId) != null)
			{
				userData.AddCollections(UserData.Collection.Partner, itemId, addNewGet: true);
			}
			break;
		case 3:
			if (Singleton<DataManager>.Instance.GetChara(itemId) != null)
			{
				userData.AddCollections(UserData.Collection.Chara, itemId, addNewGet: true);
			}
			break;
		case 4:
			if (Singleton<DataManager>.Instance.GetPlate(itemId) != null)
			{
				userData.AddCollections(UserData.Collection.Plate, itemId, addNewGet: true);
			}
			break;
		case 5:
			if (Singleton<DataManager>.Instance.GetFrame(itemId) != null)
			{
				userData.AddCollections(UserData.Collection.Frame, itemId, addNewGet: true);
			}
			break;
		case 6:
			if (Singleton<DataManager>.Instance.GetTitle(itemId) != null)
			{
				userData.AddCollections(UserData.Collection.Title, itemId, addNewGet: true);
			}
			break;
		case 7:
			if (userData.IntimateItemList.Count == 0)
			{
				UserItem userItem = new UserItem(10001);
				userItem.stock = 0;
				userData.IntimateItemList.Add(userItem);
			}
			userData.IntimateItemList[0].stock += shopItem.exchangeNum;
			break;
		}
	}

	private bool BoughtPartner(int monitorId, out int partnerId)
	{
		partnerId = 0;
		CollectionData shopItem = GetShopItem(monitorId, 0);
		ShopItemData shopItem2 = Singleton<DataManager>.Instance.GetShopItem(shopItem.GetID());
		if (shopItem2.shopItemCategoryName.id == 2)
		{
			partnerId = shopItem2.itemId;
			return true;
		}
		return false;
	}

	public void CheckShopButton(int monitorId)
	{
		if (forceDisableAllButton[monitorId])
		{
			_monitors[monitorId].SetVisibleButton(false, 2);
			_monitors[monitorId].SetVisibleButton(false, 3);
			_monitors[monitorId].SetVisibleButton(false, 1);
			_monitors[monitorId].SetVisibleButton(false, default(int));
			return;
		}
		CannotBuyItemReason cannotBuyItemReason = CannotBuyItemReason.None;
		bool flag = CanBuyItem(monitorId, 0, out cannotBuyItemReason);
		if (flag)
		{
			if (_monitors[monitorId].GetVisibleButton(2))
			{
				_monitors[monitorId].ChangeFlatButtonDefine(2, 36);
				_monitors[monitorId].SetVisibleButton(true, 2);
			}
			else
			{
				_monitors[monitorId].ChangeFlatButtonSymbol(2, 36);
			}
		}
		else if (!flag && cannotBuyItemReason == CannotBuyItemReason.PartnerRoomCard)
		{
			_monitors[monitorId].ChangeFlatButtonSymbol(2, 2);
		}
		else
		{
			_monitors[monitorId].SetVisibleButton(false, 2);
		}
	}

	public int GetShopItemStock(int id, int monitorId)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		if (userData == null)
		{
			return 0;
		}
		ShopItemStock shopItemStock = shopItemStocks.Find((ShopItemStock c) => c.id == id);
		if (shopItemStock == null)
		{
			return 0;
		}
		UserShopStock userShopStock = userData.ShopStockList.Find((UserShopStock c) => c.shopItemId == id);
		int num = 0;
		if (userShopStock != null)
		{
			num = userShopStock.tradeCount;
		}
		return shopItemStock.stock - num;
	}

	public int GetUserItemStock(int id, int monitorId)
	{
		int result = 0;
		CollectionData shopItemById = GetShopItemById(monitorId, id);
		if (shopItemById == null)
		{
			return result;
		}
		if (shopItemById.ID == -1)
		{
			return result;
		}
		if (shopItemById.ID == -2)
		{
			return result;
		}
		ShopItemData shopItemData = Singleton<DataManager>.Instance.GetShopItem(shopItemById.GetID());
		if (shopItemData == null)
		{
			return result;
		}
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		if (userData == null)
		{
			return result;
		}
		switch (shopItemData.shopItemCategoryName.id)
		{
		case 1:
		{
			UserItem userItem = userData.TicketList.Find((UserItem t) => t.itemId == shopItemData.itemId);
			if (userItem != null)
			{
				result = userItem.stock;
			}
			break;
		}
		case 2:
			if (userData.PartnerList.Find((UserItem c) => c.itemId == shopItemData.itemId) != null)
			{
				result = 1;
			}
			break;
		case 3:
			if (userData.CharaList.Find((UserChara c) => c.ID == shopItemData.itemId) != null)
			{
				result = 1;
			}
			break;
		case 4:
			if (userData.PlateList.Find((UserItem c) => c.itemId == shopItemData.itemId) != null)
			{
				result = 1;
			}
			break;
		case 5:
			if (userData.FrameList.Find((UserItem c) => c.itemId == shopItemData.itemId) != null)
			{
				result = 1;
			}
			break;
		case 6:
			if (userData.TitleList.Find((UserItem c) => c.itemId == shopItemData.itemId) != null)
			{
				result = 1;
			}
			break;
		case 7:
			if (userData.IntimateItemList.Count == 0)
			{
				return result;
			}
			result = userData.IntimateItemList[0].stock;
			break;
		}
		return result;
	}

	public IEnumerator ChangeShopPartnerGetWindowSequence(int monitorId, int partnerId)
	{
		yield return new WaitForSeconds(1.45f);
		PartnerData partner = Singleton<DataManager>.Instance.GetPartner(partnerId);
		container.processManager.CloseWindow(monitorId);
		_subSequence[monitorId] = SubSequence.ShopPartnerGetWindow;
		_monitors[monitorId].ChangeSubSequence(_subSequence[monitorId]);
		InitalizeShopGetPartnerWindow(monitorId, partner.naviChara.id, partner.name.id, partner.name.str);
		_monitors[monitorId].SetCollectionAcquisitionPlate(_subSequence[monitorId]);
	}

	public void InitalizeSetPartnerDialogSequence(int monitorId, int partnerId)
	{
		for (int i = 0; i < shopSetPartnerDialogState.Length; i++)
		{
			shopSetPartnerDialogState[i] = ShopSetPartnerDialog.State.Idle;
			changePartner[i] = false;
		}
		ShopSetPartnerDialog shopSetPartnerDialog = _monitors[monitorId].GetShopSetPartnerDialog();
		shopSetPartnerDialog.SetVisable(visable: true);
		shopSetPartnerDialog.Initalize();
		shopSetPartnerDialog.ChangeState(ShopSetPartnerDialog.State.FadeInEnter);
		shopSetPartnerDialogPartnerId[monitorId] = partnerId;
	}

	private void InputSetPartnerDialogSequence(int monitorId)
	{
		switch (shopSetPartnerDialogState[monitorId])
		{
		case ShopSetPartnerDialog.State.WaitLoop:
			if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
			{
				_monitors[monitorId].GetShopSetPartnerDialog().ChangeState(ShopSetPartnerDialog.State.WaitEnd);
				_monitors[monitorId].SetActiveButtonAnimation(2);
				ChangeEquipmentPartnerWithoutUIRefresh(monitorId, shopSetPartnerDialogPartnerId[monitorId]);
				changePartner[monitorId] = true;
			}
			else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
			{
				_monitors[monitorId].GetShopSetPartnerDialog().ChangeState(ShopSetPartnerDialog.State.WaitEnd);
				_monitors[monitorId].SetActiveButtonAnimation(3);
				changePartner[monitorId] = false;
			}
			break;
		case ShopSetPartnerDialog.State.WaitSetPartnerLoop:
			if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
			{
				_monitors[monitorId].GetShopSetPartnerDialog().ChangeState(ShopSetPartnerDialog.State.WaitSetPartnerEnd);
				_monitors[monitorId].SetActiveButtonAnimation(2);
			}
			break;
		}
	}

	private void UpdateSetPartnerDialog(int monitorId)
	{
		ShopSetPartnerDialog shopSetPartnerDialog = _monitors[monitorId].GetShopSetPartnerDialog();
		ShopSetPartnerDialog.State state = shopSetPartnerDialogState[monitorId];
		shopSetPartnerDialogState[monitorId] = shopSetPartnerDialog.GetCurrentState();
		if (state == ShopSetPartnerDialog.State.WaitEnter && shopSetPartnerDialogState[monitorId] == ShopSetPartnerDialog.State.WaitLoop)
		{
			_monitors[monitorId].ChangeFlatButtonDefine(2, 0);
			_monitors[monitorId].ChangeFlatButtonDefine(3, 1);
			_monitors[monitorId].SetVisibleButton(true, 2);
			_monitors[monitorId].SetVisibleButton(true, 3);
		}
		else if (state == ShopSetPartnerDialog.State.WaitLoop && shopSetPartnerDialogState[monitorId] == ShopSetPartnerDialog.State.WaitEnd)
		{
			_monitors[monitorId].SetVisibleButton(false, 2);
			_monitors[monitorId].SetVisibleButton(false, 3);
		}
		else if (state == ShopSetPartnerDialog.State.FadeOutLoop && shopSetPartnerDialogState[monitorId] == ShopSetPartnerDialog.State.FadeOutEnd)
		{
			if (changePartner[monitorId])
			{
				shopSetPartnerDialog.ChangeState(ShopSetPartnerDialog.State.FadeInSetPartnerEnter);
			}
			else
			{
				shopSetPartnerDialog.ChangeState(ShopSetPartnerDialog.State.End);
			}
		}
		else if (state == ShopSetPartnerDialog.State.WaitSetPartnerEnter && shopSetPartnerDialogState[monitorId] == ShopSetPartnerDialog.State.WaitSetPartnerLoop)
		{
			_monitors[monitorId].ChangeFlatButtonDefine(2, 4);
			_monitors[monitorId].SetVisibleButton(true, 2);
		}
		else if (state == ShopSetPartnerDialog.State.WaitSetPartnerLoop && shopSetPartnerDialogState[monitorId] == ShopSetPartnerDialog.State.WaitSetPartnerEnd)
		{
			_monitors[monitorId].SetVisibleButton(false, 2);
		}
		else if (state == ShopSetPartnerDialog.State.FadeOutSetPartnerLoop && shopSetPartnerDialogState[monitorId] == ShopSetPartnerDialog.State.FadeOutSetPartnerEnd)
		{
			shopSetPartnerDialog.ChangeState(ShopSetPartnerDialog.State.End);
		}
		else if (state != ShopSetPartnerDialog.State.End && shopSetPartnerDialogState[monitorId] == ShopSetPartnerDialog.State.End)
		{
			shopSetPartnerDialog.SetVisable(visable: false);
			_subSequence[monitorId] = SubSequence.Shop;
			_monitors[monitorId].ChangeSubSequence(_subSequence[monitorId]);
			_monitors[monitorId].ChangeFlatButtonDefine(2, 36);
			_monitors[monitorId].ChangeFlatButtonDefine(3, 6);
			_monitors[monitorId].SetVisibleButton(true, 3);
			_monitors[monitorId].SetVisibleButton(true, 1);
			_monitors[monitorId].SetVisibleButton(true, default(int));
			InitalizeShop(monitorId);
			CheckShopButton(monitorId);
		}
	}

	private void InputTitleSequence(int monitorId)
	{
		if (_monitors[monitorId].GetCollectionPreviewDialog().state == CollectionPreviewDialog.State.Idle)
		{
			InputSelectTitleSequence(monitorId);
		}
		else
		{
			InputTitleSetDialogSequence(monitorId);
		}
	}

	private void InputSelectTitleSequence(int monitorId)
	{
		if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L))
		{
			bool inputLongPush = InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button03, InputManager.TouchPanelArea.A3, 500L);
			bool flag = _title[monitorId].CollectionListLeft(inputLongPush);
			_title[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipTitleID);
			_title[monitorId].UpdateFavoriteDetail(UserData.Collection.Title);
			SetInputLockInfo(monitorId, flag ? 200 : 100);
		}
		else if (InputManager.GetInputDown(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6) || InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L))
		{
			bool inputLongPush2 = InputManager.GetInputLongPush(monitorId, InputManager.ButtonSetting.Button06, InputManager.TouchPanelArea.A6, 500L);
			bool flag2 = _title[monitorId].CollectionListRight(inputLongPush2);
			_title[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipTitleID);
			_title[monitorId].UpdateFavoriteDetail(UserData.Collection.Title);
			SetInputLockInfo(monitorId, flag2 ? 200 : 100);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E2))
		{
			_title[monitorId].ShiftCategoryLeft();
			_title[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipTitleID);
			SetInputLockInfo(monitorId, 200f);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.E8))
		{
			_title[monitorId].ShiftCategoryRight();
			_title[monitorId].CheckSetButton(Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipTitleID);
			SetInputLockInfo(monitorId, 200f);
		}
		else if (InputManager.GetTouchPanelAreaDown(monitorId, InputManager.TouchPanelArea.B4, InputManager.TouchPanelArea.B5))
		{
			CollectionData currentCenterCollectionData = _title[monitorId].GetCurrentCenterCollectionData();
			if (currentCenterCollectionData != null && currentCenterCollectionData.IsHave && !currentCenterCollectionData.IsRandom)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
				bool flag4 = (currentCenterCollectionData.IsFavorite = userData.FlipFavorite(UserData.Collection.Title, currentCenterCollectionData.ID));
				if (!userData.IsMaxFavoriteItem(UserData.Collection.Title) || flag4)
				{
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, monitorId);
				}
				_monitors[monitorId].UpdateFavoriteCollection(UserData.Collection.Title, flag4);
				SetInputLockInfo(monitorId, 200f);
			}
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05))
		{
			UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
			if (userData2.Detail.EquipTitleID == 3 && userData2.IsEqualFavoriteListNum(UserData.Collection.Title, 0))
			{
				ChangeEquipmentTitle(monitorId, 2);
			}
			_subSequence[monitorId] = SubSequence.SelectCollectionType;
			_title[monitorId].RefreshIndex();
			_monitors[monitorId].ChangeSubSequence(SubSequence.SelectCollectionType);
			SetInputLockInfo(monitorId, 550f);
			LoadCollectionData(monitorId);
		}
		else if (InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
		{
			CollectionData currentCenterCollectionData2 = _title[monitorId].GetCurrentCenterCollectionData();
			int equipTitleID = Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipTitleID;
			int iD = currentCenterCollectionData2.GetID();
			if (currentCenterCollectionData2 != null && equipTitleID != iD && currentCenterCollectionData2.IsHave)
			{
				CollectionPreviewDialog collectionPreviewDialog = _monitors[monitorId].GetCollectionPreviewDialog();
				_tempCollectionId[monitorId] = iD;
				ReplaceInformationTitle(monitorId, _tempCollectionId[monitorId]);
				_monitors[monitorId].SetCollectionAcquisitionPlateVisible(visible: false);
				collectionPreviewDialog.StartAskDialog();
				_monitors[monitorId].ChangeButtonImageCollectionToSetDialog();
			}
		}
		else if (InputManager.SlideAreaLr(monitorId))
		{
			SlideScrollRight(monitorId, ref _title[monitorId]);
			_title[monitorId].UpdateFavoriteDetail(UserData.Collection.Title);
		}
		else if (InputManager.SlideAreaRl(monitorId))
		{
			SlideScrollLeft(monitorId, ref _title[monitorId]);
			_title[monitorId].UpdateFavoriteDetail(UserData.Collection.Title);
		}
		else
		{
			_monitors[monitorId].SetScrollCard(isVisible: false);
		}
	}

	private void InputTitleSetDialogSequence(int monitorId)
	{
		CollectionPreviewDialog collectionPreviewDialog = _monitors[monitorId].GetCollectionPreviewDialog();
		int viewTitleID = Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.ViewTitleID;
		CollectionPreviewDialog.State state = collectionPreviewDialog.state;
		bool flag = state == CollectionPreviewDialog.State.WaitLoop;
		if (state == CollectionPreviewDialog.State.FadeOutEnter || (flag && InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button05)))
		{
			_monitors[monitorId].PushSkipButton();
			_tempCollectionId[monitorId] = -1;
			collectionPreviewDialog.EndAskDialog();
			ReplaceInformationTitle(monitorId, viewTitleID);
			_monitors[monitorId].SetCollectionAcquisitionPlateVisible(visible: true);
			_monitors[monitorId].ChangeButtonImageSetDialogToCollection();
		}
		else if (flag && InputManager.GetButtonDown(monitorId, InputManager.ButtonSetting.Button04))
		{
			_monitors[monitorId].PushDecideButton();
			Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipTitleID = _tempCollectionId[monitorId];
			_tempCollectionId[monitorId] = -1;
			collectionPreviewDialog.EndAskDialog();
			_monitors[monitorId].SetCollectionAcquisitionPlateVisible(visible: true);
			_monitors[monitorId].ChangeButtonImageSetDialogToCollection();
			_monitors[monitorId].SetVisibleButton(false, 2);
		}
	}

	private void CreateTitleData(int monitorId)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
		List<CollectionTabData> list = new List<CollectionTabData>();
		List<int> list2 = (from i in userData.TitleList
			where i.stock > 0
			select i.itemId).ToList();
		List<int> newTitleList = userData.NewTitleList;
		List<int> favoriteTitleList = userData.FavoriteTitleList;
		SortedDictionary<int, List<int>> sortedDictionary = new SortedDictionary<int, List<int>>();
		if (0 < newTitleList.Count)
		{
			CollectionGenreData collectionGenre = Singleton<DataManager>.Instance.GetCollectionGenre(2);
			List<TitleData> list3 = new List<TitleData>();
			List<int> list4 = new List<int>();
			int num = ((10 < newTitleList.Count) ? 10 : newTitleList.Count);
			for (int j = 0; j < num; j++)
			{
				TitleData title = Singleton<DataManager>.Instance.GetTitle(newTitleList[j]);
				list3.Add(title);
				list4.Add(title.GetID());
			}
			sortedDictionary.Add(collectionGenre.GetID(), list4);
		}
		if (0 < favoriteTitleList.Count)
		{
			CollectionGenreData collectionGenre2 = Singleton<DataManager>.Instance.GetCollectionGenre(100);
			List<TitleData> list5 = new List<TitleData>();
			List<int> list6 = new List<int>();
			int num2 = ((30 < favoriteTitleList.Count) ? 30 : favoriteTitleList.Count);
			for (int k = 0; k < num2; k++)
			{
				TitleData title2 = Singleton<DataManager>.Instance.GetTitle(favoriteTitleList[k]);
				list5.Add(title2);
			}
			list5 = list5.OrderBy((TitleData x) => x.priority).ToList();
			foreach (TitleData item3 in list5)
			{
				list6.Add(item3.GetID());
			}
			sortedDictionary.Add(collectionGenre2.GetID(), list6);
		}
		CollectionGenreData collectionGenre3 = Singleton<DataManager>.Instance.GetCollectionGenre(1);
		List<int> list7 = new List<int>();
		int equipTitleID = userData.Detail.EquipTitleID;
		list7.Add(equipTitleID);
		sortedDictionary.Add(collectionGenre3.GetID(), list7);
		foreach (KeyValuePair<int, TitleData> item4 in from x in Singleton<DataManager>.Instance.GetTitles()
			orderby x.Value.priority
			select x)
		{
			int id2 = item4.Value.genre.id;
			bool num3 = list2.Contains(item4.Value.GetID());
			bool flag = item4.Value.dispCond == ItemDispKind.None || item4.Value.disable;
			if ((!num3 && !flag) || id2 == 101)
			{
				continue;
			}
			if (sortedDictionary.ContainsKey(id2))
			{
				int iD = item4.Value.GetID();
				if (!sortedDictionary[id2].Contains(iD))
				{
					sortedDictionary[id2].Add(iD);
				}
			}
			else
			{
				List<int> value = new List<int> { item4.Value.GetID() };
				sortedDictionary.Add(id2, value);
			}
		}
		List<CollectionData> list8 = new List<CollectionData>();
		TitleData titleData = new TitleData();
		List<ReadOnlyCollection<int>> list9 = new List<ReadOnlyCollection<int>>();
		AssetManager assetManager = AssetManager.Instance();
		List<int> list10 = new List<int>();
		titleData = Singleton<DataManager>.Instance.GetTitle(2);
		Singleton<DataManager>.Instance.GetCollectionGenre(101);
		CollectionData collectionData = new CollectionData
		{
			NetOpenName = titleData.netOpenName,
			DataName = titleData.dataName,
			Disable = titleData.disable,
			Genre = titleData.genre,
			IsDefault = titleData.isDefault,
			IsHave = true,
			IsDisp = true,
			NormText = titleData.normText,
			TrophyRareType = TrophyRareType.Normal,
			Priority = titleData.priority,
			ID = titleData.GetID(),
			NameStr = titleData.name.str
		};
		list8.Add(collectionData);
		list10.Add(collectionData.ID);
		if (0 < favoriteTitleList.Count)
		{
			titleData = Singleton<DataManager>.Instance.GetTitle(3);
			CollectionData collectionData2 = new CollectionData
			{
				NetOpenName = titleData.netOpenName,
				DataName = titleData.dataName,
				Disable = titleData.disable,
				Genre = titleData.genre,
				IsDefault = titleData.isDefault,
				IsHave = true,
				IsDisp = true,
				NormText = titleData.normText,
				TrophyRareType = TrophyRareType.Normal,
				Priority = titleData.priority,
				ID = titleData.GetID(),
				NameStr = titleData.name.str
			};
			list8.Add(collectionData2);
			list10.Add(collectionData2.ID);
		}
		sortedDictionary.Add(101, list10);
		foreach (KeyValuePair<int, CollectionGenreData> item5 in from x in Singleton<DataManager>.Instance.GetCollectionGenres()
			orderby x.Value.priority
			select x)
		{
			if (sortedDictionary.ContainsKey(item5.Value.GetID()))
			{
				ReadOnlyCollection<int> item = new ReadOnlyCollection<int>(sortedDictionary[item5.Value.GetID()]);
				list9.Add(item);
				Sprite tabTitleSprite = assetManager.GetTabTitleSprite(item5.Value.FileName);
				list.Add(new CollectionTabData(Utility.ConvertColor(item5.Value.Color), tabTitleSprite, item5.Value.genreNameTwoLine));
			}
		}
		for (int l = 0; l < list9.Count; l++)
		{
			for (int n = 0; n < list9[l].Count; n++)
			{
				int id = list9[l][n];
				if (!list8.Any((CollectionData c) => c.GetID() == id))
				{
					titleData = Singleton<DataManager>.Instance.GetTitle(id);
					bool flag2 = list2.Contains(titleData.GetID());
					bool flag3 = titleData.dispCond == ItemDispKind.None || titleData.disable;
					if (flag2 || flag3)
					{
						bool isNew = newTitleList.Contains(titleData.GetID());
						bool isFavorite = favoriteTitleList.Contains(titleData.GetID());
						CollectionData item2 = new CollectionData
						{
							NetOpenName = titleData.netOpenName,
							DataName = titleData.dataName,
							Disable = titleData.disable,
							Genre = titleData.genre,
							IsDefault = titleData.isDefault,
							IsHave = flag2,
							IsNew = isNew,
							IsDisp = flag3,
							IsFavorite = isFavorite,
							NormText = titleData.normText,
							TrophyRareType = titleData.rareType,
							ReleaseTagName = titleData.releaseTagName,
							Priority = titleData.priority,
							ID = titleData.GetID(),
							NameStr = titleData.name.str
						};
						list8.Add(item2);
					}
				}
			}
		}
		if (list8.Count > 0 && userData.Detail.EquipTitleID == 0)
		{
			int setting_id = 1;
			userData.Detail.EquipTitleID = setting_id;
			int num4 = list8.FindIndex((CollectionData m) => m.ID == setting_id);
			if (num4 >= 0)
			{
				list8[num4].IsDefault = true;
				list8[num4].IsHave = true;
			}
		}
		_title[monitorId].Initialize(list9, list8, list, this, _monitors[monitorId], newTitleList.Count > 0, userData.Detail.EquipTitleID);
	}

	public bool IsHaveNewTitle(int monitorId)
	{
		return _title[monitorId].IsHaveNewIcon();
	}

	public CollectionData GetTitleById(int monitorId, int targetId)
	{
		return _title[monitorId].GetCollectionById(targetId);
	}

	public CollectionData GetTitle(int monitorId, int diffIndex)
	{
		return _title[monitorId].GetCollection(diffIndex);
	}

	public bool IsTitleBoundary(int monitorId, int diffIndex, out int overCount)
	{
		return _title[monitorId].IsCollectionBoundary(diffIndex, out overCount);
	}

	public int GetAllTitleNum(int monitorId)
	{
		return _title[monitorId].GetAllCollectionNum();
	}

	public int GetCurrentTitleIndex(int monitorId)
	{
		return _title[monitorId].GetCurrentIndex();
	}

	private string TitleCategoryName(int monitorId, int diff)
	{
		int num = _title[monitorId].CategoryIndex + diff;
		if (num < 0)
		{
			num = _title[monitorId].TabData.Count - 1;
		}
		else if (_title[monitorId].TabData.Count <= num)
		{
			num = 0;
		}
		return _title[monitorId].CategoryName(num);
	}

	private void ReplaceInformationTitle(int monitorId, int collectionId)
	{
		TitleData title = Singleton<DataManager>.Instance.GetTitle(collectionId);
		string text = title?.name?.str ?? "";
		TrophyRareType trophyRareType = title?.rareType ?? TrophyRareType.Normal;
		Sprite sprite = Resources.Load<Sprite>("Process/Common/Sprites/UpperMonitor/UI_CMN_Shougou_" + trophyRareType);
		container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 30003, monitorId, text, sprite));
	}

	private void ChangeEquipmentTitle(int monitorId, int collectionId)
	{
		_monitors[monitorId].PushDecideButton();
		ReplaceInformationTitle(monitorId, collectionId);
		Singleton<UserDataManager>.Instance.GetUserData(monitorId).Detail.EquipTitleID = collectionId;
	}
}
