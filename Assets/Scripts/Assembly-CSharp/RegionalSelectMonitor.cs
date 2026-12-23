using System;
using System.Collections.Generic;
using DB;
using Fx;
using IO;
using MAI2.Util;
using Manager;
using Monitor;
using Process;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class RegionalSelectMonitor : MonitorBase
{
	[SerializeField]
	private Animator _regionalSelectAnimator;

	[SerializeField]
	[Header("地方一覧リスト管理")]
	private RegionalList _selectList;

	[SerializeField]
	[Header("選択地方情報表示管理")]
	private RegionalInfoDisplay _infoDisplay;

	[SerializeField]
	[Header("ボタン管理")]
	private RegionalSelectButtonController _buttonController;

	[SerializeField]
	[Header("ブラー")]
	private CanvasGroup _blurGroup;

	[SerializeField]
	[Header("Event")]
	private Animator _eventAnimator;

	[SerializeField]
	private Image _eventBunner;

	[SerializeField]
	[Header("新地方発見管理")]
	private RegionalDiscover _discover;

	[SerializeField]
	[Header("パーティクル")]
	private InstantiateGenerator _emitterGenerator;

	[SerializeField]
	[Header("キャラクター")]
	[Header("報酬獲得ウィンドウ")]
	private InstantiateGenerator _characterGetGenerator;

	[SerializeField]
	[Header("楽曲")]
	private InstantiateGenerator _musicGetGenerator;

	[SerializeField]
	[Header("ネームプレート")]
	private InstantiateGenerator _namePlateGetGenerator;

	[SerializeField]
	[Header("フレーム＆アイコン")]
	private InstantiateGenerator _frameIconGetGenerator;

	[SerializeField]
	[Header("Text")]
	private TextMeshProUGUI _textCountMusic;

	[SerializeField]
	private TextMeshProUGUI _textCountCollection;

	[SerializeField]
	private TextMeshProUGUI _textTotalDistance;

	[SerializeField]
	private TextMeshProUGUI _textEvent;

	[SerializeField]
	private TextMeshProUGUI _textRegionSelect;

	[SerializeField]
	[Header("設定")]
	[Tooltip("Null_SettingWindow/UI_CMN_SettingWindow")]
	private SettingWindowController _settingWindow;

	[SerializeField]
	[Tooltip("Null_UI_CMN_SettingMiniWindow")]
	private SettingIndicator _settingIndicator;

	[SerializeField]
	private MissionWindowUI _missionWindow;

	[SerializeField]
	private GameObject _missionNoticePrefab;

	private GameObject _missionNoticeObj;

	private Animator _missionNoticeAnim;

	[SerializeField]
	private GameObject _objMapStock;

	private int _mapStock;

	private IRegionalSelectProcess _process;

	private EventWindowBase _rewordGetWindow;

	private Action<int> _onFinishReward;

	private FX_Controler _fxControler;

	private bool _isScroll;

	private bool _isEvent;

	private bool _isMissionActive;

	private bool _isMissionComplete;

	public RegionalDiscover Discover => _discover;

	public bool IsActiveMission()
	{
		return _isMissionActive;
	}

	public void Initialize(IRegionalSelectProcess process, int monIndex, int firstRegionIndex, bool isActive, bool isEvent, AssetManager manager, int mapStock)
	{
		_process = process;
		_blurGroup.alpha = 0f;
		_isEvent = isEvent;
		if (isActive)
		{
			List<UserMapData> userMapDatas = _process.GetUserMapDatas(monIndex);
			_selectList.Initialize(monIndex, userMapDatas, manager);
			_infoDisplay.Initialize(userMapDatas, manager);
			_isScroll = true;
			_buttonController.Initialize(monIndex, isEvent);
			_fxControler = _emitterGenerator.Instantiate<FX_Controler>();
			_regionalSelectAnimator.Play(Animator.StringToHash("InitIn"), 0, 0f);
			_settingWindow.Initialize();
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monIndex);
			if (!userData.IsGuest())
			{
				_missionWindow.Initialize(monIndex);
				CreateMissionNoticeObject();
				_isMissionActive = userData.IsActiveMission();
				_isMissionComplete = userData.IsMissionComplete();
			}
			if (!IsActiveMission())
			{
				SetVisibleButton(false, default(int));
			}
		}
		else
		{
			Disabled();
		}
		_textCountMusic.text = CommonMessageID.RegionalSelectCountMusic.GetName();
		_textCountCollection.text = CommonMessageID.RegionalSelectCountCollection.GetName();
		_textTotalDistance.text = CommonMessageID.RegionalSelectTotalDistancce.GetName();
		_textEvent.text = CommonMessageID.RegionalSelectEvent.GetName();
		_textRegionSelect.text = CommonMessageID.RegionSelectScrollText.GetName();
		_mapStock = mapStock;
		SetMapStock(active: true);
		base.Initialize(monIndex, isActive);
	}

	public void CreateMissionNoticeObject()
	{
		_missionNoticeObj = UnityEngine.Object.Instantiate(_missionNoticePrefab, Main.transform);
		_missionNoticeAnim = _missionNoticeObj.GetComponent<Animator>();
	}

	public void SetActiveMissionNoticeObject(bool isActive)
	{
		_missionNoticeAnim.SetTrigger(isActive ? "In" : "Out");
	}

	public bool IsViewMissionNotice()
	{
		if (_isMissionActive)
		{
			return !_isMissionComplete;
		}
		return false;
	}

	public override void ViewUpdate()
	{
		float deltaTime = (float)GameManager.GetGameMSecAdd() / 1000f;
		_selectList.ViewUpdate(deltaTime);
		_infoDisplay.ViewUpdate();
		_discover.ViewUpdate(deltaTime);
		_buttonController.ViewUpdate(GameManager.GetGameMSecAdd());
		_settingWindow.ViewUpdate(GameManager.GetGameMSecAdd());
		if (_isScroll)
		{
			UserMapData userMapData = _process.GetUserMapDatas(monitorIndex)[_process.SelectCursolIndex(monitorIndex)];
			_infoDisplay.SetData(userMapData, monitorIndex);
			if (userMapData.IsComplete)
			{
				SetMapStock(active: false);
			}
			else
			{
				SetMapStock(active: true);
			}
			_isScroll = false;
		}
	}

	public void Play()
	{
		_regionalSelectAnimator.Play(Animator.StringToHash("In"), 0, 0f);
		_selectList.ScrollExecute(_process.SelectCursolIndex(base.MonitorIndex));
	}

	public void SetMapStock(bool active)
	{
		if (active)
		{
			if (_mapStock == 0)
			{
				_objMapStock.SetActive(value: false);
				return;
			}
			_objMapStock.SetActive(value: true);
			MapStockController component = _objMapStock.GetComponent<MapStockController>();
			component.Init();
			component.SetDownArrowActive(active: false);
			component.SetNumber((uint)_mapStock);
		}
		else
		{
			_objMapStock.SetActive(value: false);
		}
	}

	public void ListScroll(int index)
	{
		if (IsActive())
		{
			_selectList.ScrollExecute(index);
			_isScroll = true;
		}
	}

	public void SetActiveToggleButton(bool isActive, bool toggleState)
	{
		_buttonController.SetActiveToggleButton(isActive, toggleState);
		Color32 color = CommonButtonObject.LedColors32(isActive ? CommonButtonObject.LedColors.White : CommonButtonObject.LedColors.Black);
		MechaManager.LedIf[monitorIndex].SetColorButton(0, color);
	}

	public void PushToggleButton(bool value)
	{
		_buttonController.SwtchToggle(value);
	}

	public void SetVisibleButton(bool isActive, params int[] buttonIndex)
	{
		foreach (int num in buttonIndex)
		{
			if (num == 5)
			{
				_buttonController.SetVisibleFlip(isActive, true, num);
			}
			else
			{
				_buttonController.SetVisible(isActive, num);
			}
		}
	}

	public void PushButton(int buttonIndex)
	{
		_buttonController.SetAnimationActive(buttonIndex);
	}

	public void ChangeDecisionButton()
	{
		_buttonController.ChangeDecisionButton();
	}

	public void InitRegionButton(bool value)
	{
		_buttonController.InitRegionButtonState(value);
	}

	public void ChangeRegionButtonState(bool isEvent)
	{
		_buttonController.ChangeRegionButtonState(isEvent);
	}

	public void SetEventBanner(Sprite image)
	{
		_eventBunner.sprite = image;
		if (_eventAnimator.gameObject.activeSelf)
		{
			_eventAnimator.Play(Animator.StringToHash("Loop"), 0, 0f);
		}
	}

	public void SetActiveEventBanner(bool isActive)
	{
		if (_eventAnimator.gameObject.activeSelf != isActive)
		{
			_eventAnimator.gameObject.SetActive(isActive);
			if (isActive)
			{
				_eventAnimator.Play(Animator.StringToHash("Loop"), 0, 0f);
			}
		}
	}

	public void PushEventBanner()
	{
		_eventAnimator.Play(Animator.StringToHash("In"), 0, 0f);
	}

	public void Decide()
	{
		_fxControler.Play();
		_blurGroup.alpha = 1f;
	}

	public void RewardCharaGetWindow(Sprite chara, string charaName, Action<int> finish)
	{
		_onFinishReward = finish;
		_rewordGetWindow = _characterGetGenerator.Instantiate<EventWindowBase>();
		((CharaWindow)_rewordGetWindow).Set(chara, charaName);
		((CharaWindow)_rewordGetWindow).Play(CallbackRewardFinish);
	}

	public void RewardMusicGetWindow(Sprite jacket, string musicName, Action<int> finish)
	{
		_onFinishReward = finish;
		_rewordGetWindow = _musicGetGenerator.Instantiate<EventWindowBase>();
		((MusicWindow)_rewordGetWindow).Set(jacket, musicName);
		_rewordGetWindow.Play(CallbackRewardFinish);
	}

	public void RewardNamePlateGetWindow(Sprite plate, string title, Action<int> finish)
	{
		_onFinishReward = finish;
		_rewordGetWindow = _namePlateGetGenerator.Instantiate<EventWindowBase>();
		((CollectionWindow)_rewordGetWindow).SetNamePlate(plate, title);
		_rewordGetWindow.Play(CallbackRewardFinish);
	}

	public void RewardFrameGetWindow(Sprite frame, string title, Action<int> finish)
	{
		_onFinishReward = finish;
		_rewordGetWindow = _frameIconGetGenerator.Instantiate<EventWindowBase>();
		((CollectionWindow)_rewordGetWindow).SetFrame(frame, title);
		_rewordGetWindow.Play(CallbackRewardFinish);
	}

	public void RewardIconGetWindow(Sprite icon, string title, Action<int> finish)
	{
		_onFinishReward = finish;
		_rewordGetWindow = _frameIconGetGenerator.Instantiate<EventWindowBase>();
		((CollectionWindow)_rewordGetWindow).SetIcon(icon, title);
		_rewordGetWindow.Play(CallbackRewardFinish);
	}

	public void SetPerfectChallenge(int life, MusicDifficultyID difficulty, Sprite jacket)
	{
		_infoDisplay.SetPerfectChallenge(life, difficulty, jacket);
	}

	private void CallbackRewardFinish()
	{
		_onFinishReward(monitorIndex);
	}

	public void Disabled()
	{
		Main.alpha = 0f;
	}

	public void OpenSettingWindow()
	{
		_settingWindow.Open();
		_blurGroup.alpha = 1f;
	}

	public void CloseSettingWindow()
	{
		_settingWindow.Close();
		_blurGroup.alpha = 0f;
	}

	public void OpenInfoWindow()
	{
		_blurGroup.alpha = 1f;
	}

	public void CloseInfoWindow()
	{
		_blurGroup.alpha = 0f;
	}

	public void SetSettingState(int index, bool state, bool isActive, bool nextTime)
	{
		_settingWindow.SetSettingState(index, state, nextTime);
		_settingWindow.SetActive(index, isActive);
	}

	public void SetVolume(OptionHeadphonevolumeID volume)
	{
		_settingWindow.SetVolume(volume);
	}

	public void PressedToggle(int index, bool toState)
	{
		_settingWindow.PressedToggle(index, toState);
	}

	public void PressedPlusButton()
	{
		_settingWindow.PressedPlusButton();
	}

	public void PressedMinusButton()
	{
		_settingWindow.PressedMinusButton();
	}

	public void HoldPlusButton()
	{
		_settingWindow.HoldPlusButton();
	}

	public void HoldMinusButton()
	{
		_settingWindow.HoldMinusButton();
	}

	public void ChangeSettingButton(bool state)
	{
		_buttonController.ChangeSettingButton(state);
	}

	public void SetActiveSettingIndicator(bool isActive)
	{
		_settingIndicator.gameObject.SetActive(isActive);
	}

	public void OpenMissionWindow()
	{
		_missionWindow.Open();
		SetActiveMissionNoticeObject(isActive: false);
		_blurGroup.alpha = 1f;
	}

	public void CloseMissionWindow()
	{
		_missionWindow.Close();
		SetActiveMissionNoticeObject(IsViewMissionNotice());
		_blurGroup.alpha = 0f;
	}

	public void ChangeMissionButton(bool state)
	{
		_buttonController.ChangeMissionButton(state);
	}
}
