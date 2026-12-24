using System.Collections.Generic;
using DB;
using MAI2.Util;
using MAI2System;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Monitor.Common;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor
{
	public class CommonMonitor : MonitorBase
	{
		public enum SkyDaylight
		{
			NightToMorning,
			MorningToEvening,
			EveningToNight,
			MorningNow,
			EveningNow,
			NightNow
		}

		private enum TrackColor
		{
			Blue,
			Green,
			Red
		}

		[SerializeField]
		[Header("基本")]
		private NetIconController _netIconController;

		[SerializeField]
		private CreditController _creditContoroller;

		[SerializeField]
		private OperationInformationController _operationInformationController;

		[SerializeField]
		private MaintenanceInformationController _maintenanceInformationController;

		[SerializeField]
		private MultipleImage _entryInfo;

		[SerializeField]
		[Header("最背景コントローラ")]
		private MonitorBackgroundTownController _backgroundController;

		[SerializeField]
		private UserInformationController _userInformation;

		[SerializeField]
		private CharactorSlotController _charactorInfomation;

		[SerializeField]
		private MusicInfomationController _musicInfomation;

		[SerializeField]
		private SubBGController _subBGController;

		[SerializeField]
		private SubBGController _festaSubBGController;

		[SerializeField]
		[Header("トラック数")]
		private MultipleImage _trackCountObject;

		[SerializeField]
		private SpriteCounter _trackCountText;

		[SerializeField]
		private SpriteCounter _trackDenominatortText;

		[SerializeField]
		private GameObject _trackMaskImage;

		[SerializeField]
		private SpriteCounter _trackFreedomCountText;

		[SerializeField]
		[Header("トラック数字のカラー")]
		private Color[] _trackColor = new Color[12];

		[SerializeField]
		[Header("アピールフレーム")]
		private GameObject _appealObject;

		[SerializeField]
		private Image _appealImage;

		[SerializeField]
		private GameObject _subBPM;

		[SerializeField]
		[Header("カレイドスコープ背景映像")]
		private MovieSpriteController movieSpriteController;

		[SerializeField]
		private GameObject whiteDotBg;

		[SerializeField]
		[Header("RomVersion")]
		private TextMeshProUGUI _romVersionText;

		[SerializeField]
		[Header("ビルドバージョン")]
		private TextMeshProUGUI _buildVersionText;

		[SerializeField]
		[Header("UserID")]
		private TextMeshProUGUI _userIdText;

		[SerializeField]
		[Header("キャラ情報")]
		private TextMeshProUGUI _charaInfoText;

		[SerializeField]
		[Header("大会モード")]
		private GameObject _eventModeObject;

		[SerializeField]
		[Header("Debugビルドか")]
		private GameObject _developmentBuildText;

		private readonly Dictionary<int, CharacterSlotData> _characterSlotData = new Dictionary<int, CharacterSlotData>();

		private SubBGController currentSubBGController;

		public UserInformationController UserInformation => _userInformation;

		public MusicInfomationController MusicInfomation => _musicInfomation;

		public CharactorSlotController CharactorInfomation => _charactorInfomation;

		public override void Initialize(int monIndex, bool active)
		{
			base.Initialize(monIndex, active);
			ResetInfomations();
			CreateCharacterSlotData();
			UserInformation.gameObject.SetActive(value: false);
			MusicInfomation.gameObject.SetActive(value: false);
			CharactorInfomation.gameObject.SetActive(value: false);
			_netIconController.Initialize(monIndex, active);
			_creditContoroller.Initialize(monIndex, active);
			_operationInformationController.Initialize();
			_maintenanceInformationController.Initialize();
			_entryInfo.ChangeSprite(monIndex);
			_charactorInfomation.Initialize();
			_backgroundController.Initialize();
			SetFestaBGActive(isFestaActive: false);
			SetTrackCountVisible(active: false);
			SetBackGroundKaleidxScopeDisp(flag: false);
			Vector3 localPosition = _appealObject.transform.localPosition;
			localPosition.x = ((monIndex == 0) ? 1080f : (-1080f));
			_appealObject.transform.localPosition = localPosition;
			_romVersionText.text = Singleton<SystemConfig>.Instance.config.displayVersionString;
			_eventModeObject.SetActive(GameManager.IsEventMode);
			_userIdText.text = "";
			HideDebugInfoText(active: false);
			// Null_Triangle disable: these background triangle layers render as torn fragments after export.
			foreach (Transform t in GetComponentsInChildren<Transform>(true))
			{
				if (t.name == "Null_Triangle" || t.name.StartsWith("Null_Triangle_")) t.gameObject.SetActive(false);
			}
		}

		private void HideDebugInfoText(bool active)
		{
			_developmentBuildText.SetActive(active);
			_userIdText.gameObject.SetActive(active);
			_buildVersionText.gameObject.SetActive(active);
			_charaInfoText.gameObject.SetActive(active);
		}

		public override void ViewUpdate()
		{
			if (UnityEngine.Time.frameCount % 30 == 0)
			{
				foreach (Transform t in GetComponentsInChildren<Transform>(true))
				{
					if (t.name.StartsWith("Null_Triangle")) t.gameObject.SetActive(false);
				}
			}
			_musicInfomation.ViewUpdate();
			_netIconController.ViewUpdate();
			bool waiting2P = monitorIndex == 1 && PleaseWaitMonitor.SecondWaiting;
			_creditContoroller.ViewUpdate(waiting2P);
			_operationInformationController.ViewUpdate();
			_maintenanceInformationController.ViewUpdate(waiting2P);
			_userInformation.UpdateTextScroll();
		}

		private void CreateCharacterSlotData()
		{
			foreach (KeyValuePair<int, MapData> mapData in Singleton<DataManager>.Instance.GetMapDatas())
			{
				int key = mapData.Key;
				if (!_characterSlotData.ContainsKey(key))
				{
					MapColorData mapColorData = Singleton<DataManager>.Instance.GetMapColorData(mapData.Value.ColorId.id);
					_characterSlotData[key] = new CharacterSlotData(key, mapColorData.Color ?? new Color24(), mapColorData.ColorDark ?? new Color24());
				}
			}
		}

		public void ResetInfomations()
		{
			UserInformation.ResetInformation();
			_musicInfomation.ResetInfomation();
			_charactorInfomation.ResetCharactor();
			SetTrackCount(0u, 0u);
			RequestAppealFrame(OptionAppealID.OFF);
		}

		public void SetTrackCountVisible(bool active)
		{
			_trackCountObject.gameObject.SetActive(active);
		}

		public void SetTrackCount(uint currentTrackNum, uint maxTrackNum)
		{
			TrackColor trackColor = TrackColor.Blue;
			if (!GameManager.IsFreedomMode)
			{
				_trackMaskImage.SetActive(value: false);
				_trackCountText.ChangeText(currentTrackNum.ToString());
				_trackDenominatortText.ChangeText(maxTrackNum.ToString());
				trackColor = (maxTrackNum - currentTrackNum) switch
				{
					0u => TrackColor.Red, 
					1u => TrackColor.Green, 
					_ => TrackColor.Blue, 
				};
				if (Singleton<KaleidxScopeManager>.Instance.IsExTrack)
				{
					trackColor = TrackColor.Red;
				}
			}
			else
			{
				_trackMaskImage.SetActive(value: true);
				_trackFreedomCountText.ChangeText(currentTrackNum.ToString().PadLeft(2));
				trackColor = TrackColor.Red;
			}
			_trackCountObject.ChangeSprite((int)trackColor);
			_trackCountText.SetColor(_trackColor[(int)trackColor]);
			_trackDenominatortText.SetColor(_trackColor[(int)trackColor]);
			_trackFreedomCountText.SetColor(_trackColor[(int)trackColor]);
		}

		public void SetCreditMainMonitor(bool dispMainMonitor)
		{
			_creditContoroller.SwitchMainMon(dispMainMonitor);
		}

		public void SetUserIcon(Texture2D texture)
		{
			_userInformation.SetUserIcon(texture);
		}

		public void SetUserTitle(string title, Sprite titleBg)
		{
			_userInformation.SetTitle(title, titleBg);
		}

		public void SetUserNamePlate(Texture2D texture)
		{
			_userInformation.SetNamePlate(texture);
		}

		public void SetUserDispRate(OptionDisprateID dispRate)
		{
			_userInformation.SetDispRate(dispRate);
		}

		public void SetUserDispRating(uint rating)
		{
			_userInformation.SetUserRating(rating);
		}

		public void SetUserRank(uint danibaseId)
		{
			_userInformation.SetRank(danibaseId);
		}

		public void SetPass(Sprite pass)
		{
			_userInformation.SetPass(pass);
		}

		public void SetUserFrame(Texture2D texture, bool isKira, Texture2D kira_source_tex, Texture2D kira_mask_tex, Texture2D kira_pattern_tex)
		{
			_userInformation.SetFrame(texture, isKira, kira_source_tex, kira_mask_tex, kira_pattern_tex);
		}

		public void SetCharacterSlot(MessageCharactorInfomationData data)
		{
			_charactorInfomation.SetSlotData(data);
		}

		public void ResetCharacterSlot(int index)
		{
			_charactorInfomation.ResetCharacter(index);
		}

		public void RequestOperationInformation(OperationInformationController.InformationType type)
		{
			_operationInformationController.RequestInformation(type);
		}

		public void RequestOperationInformation(bool isEnoughCredit, bool isCoinExist, bool isAimeUser, bool isAimeUnavailable, bool isMaintenance)
		{
			bool isCredit = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Credit.IsFreePlay() || isEnoughCredit;
			_operationInformationController.RequestInformation(isCredit, !isCoinExist, isAimeUser, isAimeUnavailable, isMaintenance);
		}

		public void ActivateMaintenanceInformation(bool flag)
		{
			_maintenanceInformationController.Activation(flag);
		}

		public void KillMaintenanceInformation()
		{
			_maintenanceInformationController.ForceKill();
		}

		public void RequestAppealFrame(OptionAppealID appealId)
		{
			if (!Singleton<UserDataManager>.Instance.IsSingleUser())
			{
				appealId = OptionAppealID.OFF;
			}
			if (appealId == OptionAppealID.OFF)
			{
				_appealObject.SetActive(value: false);
				return;
			}
			_appealObject.SetActive(value: true);
			int num = (int)appealId;
			string path = "Process/Common/Sprites/UpperMonitor/Appeal/UI_CMN_Appeal_" + num.ToString("00");
			_appealImage.sprite = Resources.Load<Sprite>(path);
		}

		public void SetMainBackGroundIn()
		{
		}

		public void SetMainBackGroundOut()
		{
		}

		public void SetBackGroundSky(SkyDaylight changeType)
		{
		}

		public void SetBackGroundMap(int mapId)
		{
			_backgroundController.SetType(mapId);
		}

		public void SetBackGroundDisp(bool flag)
		{
			_backgroundController.SetDisp(flag);
		}

		public void SetBackGroundMainDisp(bool flag)
		{
			_backgroundController.SetMainDisp(flag);
		}

		public void SetBackGroundKaleidxScopeDisp(bool flag)
		{
			movieSpriteController.gameObject.SetActive(flag);
			whiteDotBg.SetActive(flag);
		}

		public void SetBackGroundKaleidxScopeMovieSize(uint height, uint width)
		{
			movieSpriteController.SetMovieSize(height, width);
		}

		public void SetBackgroundMovieMaterial(Material material)
		{
			if (material == null || material.mainTexture == null)
			{
				movieSpriteController.gameObject.SetActive(false);
				return;
			}
			movieSpriteController.gameObject.SetActive(true);
			movieSpriteController.SetMaterial(material);
		}

		public void SetSubBGAnimStart()
		{
			currentSubBGController.SetViewAnimBG();
			_userInformation.PlayFriendBattleFrameAnimation();
			_userInformation.PlayCircleEffectAnimation();
		}

		public void SetSubBGAnimStop()
		{
			currentSubBGController.SetHideAnimBG();
			_userInformation.StopFriendBattleFrameAnimation();
			_userInformation.StopCircleEffectAnimation();
		}

		public void SetEntryInfo(bool flag)
		{
			_entryInfo.gameObject.SetActive(flag);
		}

		public void SetBPM(int bpm)
		{
			if (!(_subBPM == null))
			{
				Animator component = _subBPM.GetComponent<Animator>();
				float speed = (float)bpm / 60f;
				component.speed = speed;
				component.Play("loop", 0, 0f);
				_backgroundController.SetAnimeBPM(bpm);
			}
		}

		public void SetFestaBGActive(bool isFestaActive)
		{
			_festaSubBGController.gameObject.SetActive(isFestaActive);
			_subBGController.gameObject.SetActive(!isFestaActive);
			if (isFestaActive)
			{
				currentSubBGController = _festaSubBGController;
			}
			else
			{
				currentSubBGController = _subBGController;
			}
			currentSubBGController.Initialize(monitorIndex, isPlayerActive);
			if (_backgroundController != null)
			{
				_backgroundController.SetFestaBGActive(isFestaActive);
			}
		}

		public void SetCircleInformation()
		{
			UserCircleDataResult userCircleDataResult = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).userCircleDataResult;
			string circleName = userCircleDataResult.circleName;
			int num = userCircleDataResult.circleClass;
			if (num < 0 || num >= 9)
			{
				num = 0;
			}
			CircleClassID circleClass = (CircleClassID)num;
			if (userCircleDataResult.circleId == 0L || userCircleDataResult.isPlace)
			{
				_userInformation.SetCircleParentActive(isActive: false);
				_userInformation.SetCircleInformation(string.Empty, circleClass);
			}
			else
			{
				_userInformation.SetCircleParentActive(isActive: true);
				_userInformation.SetCircleInformation(circleName, circleClass);
			}
		}
	}
}
