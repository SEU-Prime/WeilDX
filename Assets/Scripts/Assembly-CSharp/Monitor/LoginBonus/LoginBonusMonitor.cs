using System;
using System.Collections.Generic;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Mai2.Voice_Partner_000001;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace Monitor.LoginBonus
{
	public class LoginBonusMonitor : MonitorBase
	{
		public enum CollectionInfoType
		{
			CollectionGet,
			StampItem,
			ItemGet,
			End
		}

		private enum MonitorState
		{
			None,
			Init,
			SelectCardFadeIn,
			SelectCardFadeInJudge,
			SelectCardFadeInJudgeWait,
			SelectCardFadeInWait,
			SelectCardWaitInit,
			SelectCardWait,
			SelectCardDecideInit,
			SelectCardDecide,
			SelectCardChangeCategoryJudge,
			SelectCardChangeCategoryInit,
			SelectCardChangeCategoryWait,
			SelectCardMoveRight,
			SelectCardMoveLeft,
			SelectCardDetailInit,
			SelectCardDetailInputWait,
			SelectCardDetail,
			SelectCardDetailClose,
			GetStampFadeIn,
			GetStampFadeInWait,
			GetStampOpen,
			GetStampOpenWait,
			GetStampAdd,
			GetStampAddWait,
			GetStampChangeInfo,
			GetStampChangeInfoWait,
			GetStampAddJudge,
			GetStampAddJudgeWait,
			GetItemFadeIn,
			GetItemWait,
			GetItemFadeOut,
			GetCharacterFadeIn,
			GetCharacterFadeInWait,
			GetCharacterWait,
			GetCharacterFadeOut,
			GetCharacterFadeOutWait1,
			GetCharacterFadeOutWait2,
			GetCharacterFadeOutWait3,
			EquipCharacterFadeIn,
			EquipCharacterFadeInWait,
			EquipCharacterWait1,
			EquipCharacterWait2,
			EquipCharacterWait3,
			EquipCharacterFadeOut,
			EquipCharacterFadeOutWait,
			SetCharacterFadeIn,
			SetCharacterFadeInWait,
			SetCharacterWait1,
			SetCharacterWait2,
			SetCharacterWait3,
			SetCharacterFadeOut,
			SetCharacterFadeOutWait,
			OverInfoFadeIn,
			OverInfoFadeInWait,
			OverInfoWaitInit,
			OverInfoWait1,
			OverInfoWait2,
			OverInfoFadeOut,
			OverInfoFadeOutWait,
			GetStampFadeOut,
			GetStampFadeOutWait,
			Finish,
			End
		}

		private enum StampCardID
		{
			Color_01,
			Color_02,
			Color_03,
			Color_04,
			Color_05,
			Color_06,
			Color_07_missing_number,
			Color_08,
			Color_09,
			Color_10,
			Color_11,
			Color_12,
			Color_13,
			Color_14,
			Color_15,
			Color_16,
			Color_17,
			Color_18,
			Color_19,
			Color_20,
			Color_21,
			Color_22,
			Color_23,
			Color_24,
			Color_25,
			Color_26,
			Color_27,
			Color_28,
			Color_29,
			Color_30
		}

		public enum GetStampType
		{
			OneEntry1Get,
			BothEntry2Get,
			BothEntry1Get
		}

		public enum GroupState
		{
			GroupNone = -1,
			Group1,
			Group2,
			Group3,
			GroupMax
		}

		public enum InfoWindowState
		{
			None,
			Judge,
			Open,
			OpenWait,
			Wait,
			Close,
			CloseWait,
			End
		}

		public enum InfoDialogState
		{
			None,
			Open,
			Wait,
			Close,
			End
		}

		[SerializeField]
		private LoginBonusButtonController _buttonController;

		[SerializeField]
		private GameObject _selectorBG;

		[SerializeField]
		private GameObject _bonusStampKindInfo;

		[SerializeField]
		private GameObject _masterNullCard;

		[SerializeField]
		private GameObject _masterNullChara;

		[SerializeField]
		private TextMeshProUGUI _infoText;

		[SerializeField]
		private TextMeshProUGUI _infoText2;

		[SerializeField]
		private GameObject _masterGetWindowOther;

		[SerializeField]
		private GameObject _masterGetWindowLoginBonus;

		[SerializeField]
		private GameObject _changePartnerDialog;

		[SerializeField]
		private GameObject _ticketOverInfo;

		[SerializeField]
		private CustomTextScroll _scrollText;

		[SerializeField]
		private UI_CardSelectObject _cardSelectObj;

		[SerializeField]
		private GameObject[] _CollectionInfoObjectList = new GameObject[3];

		private MonitorState _state = MonitorState.End;

		private int _timer;

		private int _sub_count;

		private int _monitorID;

		public bool _isEntry;

		public bool _isGuest;

		private uint _count;

		private bool _isEnableOK;

		public bool _isCheckOK;

		public bool _isOK = true;

		private int _DispGetItemWindowTime = 300;

		private bool _isCheckLR;

		public bool _isRight = true;

		public bool _isLeft = true;

		private bool _isEnableCategory;

		private bool _isCheckCategory;

		public bool _isCategory;

		private bool _isCategoryRight;

		private bool _isCategoryLeft;

		private int _nCategoryMoveCount;

		public bool _isCheckBack;

		public bool _isBack;

		private bool _isEnableBack;

		public AssetManager _assetManager;

		private CommonBase m = new CommonBase();

		private GameObject _prefabCard;

		private GameObject _prefabSeparater;

		private GameObject _prefabCharacter;

		private GameObject _Character;

		private Animator _animGetItemWindow;

		private List<GameObject> _nullListCard = new List<GameObject>();

		private List<GameObject> _objListCard = new List<GameObject>();

		private List<Animator> _animListCard = new List<Animator>();

		private List<int> _objColorIDListCard = new List<int>();

		private List<Animator> _animListCardNewIcon = new List<Animator>();

		private List<CommonValue> _valueListCardPosX = new List<CommonValue>();

		private List<CommonValue> _valueListCardScaleXY = new List<CommonValue>();

		private CommonValue _valueCardCenterPosX = new CommonValue();

		private List<int> _selectableBonusItemIDList = new List<int>();

		private List<StampInfo> _selectableStampInfoList = new List<StampInfo>();

		private List<int> _loginBonusItemIDList = new List<int>();

		private int _dispCardMax = 9;

		private float[] _cardPosX = new float[9] { -1760f, -1320f, -880f, -440f, 0f, 440f, 880f, 1320f, 1760f };

		private float[] _cardScaleXY = new float[9] { 0.9f, 0.9f, 0.9f, 0.9f, 1f, 0.9f, 0.9f, 0.9f, 0.9f };

		private float _cardMoveTime = 6f;

		private float _categoryMoveTime = 9f;

		private int _cardPosEnd;

		private int _cardCenterPosEnd;

		private int _currentID;

		private int _currentBonusItemRefID;

		private int _currentStampNum;

		private int _currentStampMax;

		private int _stampMaxSize = 10;

		private int _nextLayerColorID;

		public bool _isSetCurrentCard;

		public bool _isEnableTimer;

		public bool _isTimerVisible;

		public bool _isDecidedOK;

		public bool _isBothDecideOK;

		public bool _isTimeUp;

		public bool _isDispInfoWindow;

		public bool _isInvisibleButtonDispInfoWindow;

		public bool _isCallVoice;

		public bool _isInfoWindowVoice;

		public bool _isChangeSibling;

		public bool _isEnableLoginBonus;

		public int _EquippedPartnerVoiceID;

		public bool _isLastOne;

		public bool _isLastOneSkipOK;

		public bool _isMajorVersionUp;

		public GetStampType _GetStampType;

		public bool _isGetStampTotalNum;

		public int _nGetStampTotalNum = 1;

		public int _nGetStampNum;

		public int _nSetStampNum;

		public int _nSelectCardCount;

		public bool _isCarryOver;

		public bool _isStayTimer;

		public bool _isCallHideTimer;

		public bool _isCallRestartTimer;

		public int _isEntryNum = 1;

		public GroupState _currentGroupID = GroupState.GroupNone;

		public GroupState _previousGroupID = GroupState.GroupNone;

		public GroupState _nextGroupID = GroupState.GroupNone;

		public bool _isExistGroup1;

		public int _startGroup1 = -1;

		public int _endGroup1 = -1;

		public bool _isExistGroup2;

		public int _startGroup2 = -1;

		public int _endGroup2 = -1;

		public bool _isExistGroup3;

		public bool _isOneGroup;

		public bool _isTicketNumOver;

		private int _getStampRate = 1;

		private int _addStampValue;

		public int _previousID = -1;

		public int _previousBonusItemID = -1;

		public int _previousBonusItemRefID = -1;

		private static readonly int Sync = Animator.StringToHash("Sync");

		private float syncTime;

		private bool _isNewLoginBonus;

		private bool _isInvalidPreSelectLoginBonus;

		public bool _isEnableSkip;

		public bool _isCheckSkip;

		public bool _isSkip;

		public InfoWindowState _info_state;

		public uint _info_timer;

		public uint _info_count;

		public InfoDialogState _dialog_state;

		public bool _DispSetCharacterInfo;

		private bool IsSkipSelectStampCard()
		{
			if (!_isNewLoginBonus)
			{
				return !_isInvalidPreSelectLoginBonus;
			}
			return false;
		}

		private void Awake()
		{
			_infoText.text = CommonMessageID.LoginBonusInfo.GetName();
			_infoText2.gameObject.SetActive(value: false);
			_cardSelectObj.SetStampText(CommonMessageID.LoginBonusStmp.GetName());
			_cardSelectObj.SetCharacterSelectText(CommonMessageID.LoginBonusCharacterSelect.GetName());
			_ticketOverInfo.transform.GetChild(3).gameObject.GetComponent<TextMeshProUGUI>().text = CommonMessageID.LoginBonusCannotGetTicketMax.GetName();
		}

		public void CheckOKButton(InputManager.ButtonSetting button)
		{
			if (_isCheckOK)
			{
				OKButtonAnim(button);
			}
			else if (_isCheckSkip)
			{
				SkipStampAnim(button);
			}
		}

		public void OKButtonAnim(InputManager.ButtonSetting button)
		{
			if (!_isOK)
			{
				int animationActive = 0;
				_buttonController.SetAnimationActive(animationActive);
				_isOK = true;
			}
		}

		public void SkipStampAnim(InputManager.ButtonSetting button)
		{
			if (!_isSkip)
			{
				int num = 0;
				_buttonController.SetAnimationActive(num);
				_buttonController.SetVisible(false, num);
				_isSkip = true;
			}
		}

		public void RightButtonAnim(InputManager.ButtonSetting button)
		{
			if (_isCheckLR && !_isRight && !_isLeft)
			{
				int animationActive = 1;
				_buttonController.SetAnimationActive(animationActive);
				_isRight = true;
			}
		}

		public void LeftButtonAnim(InputManager.ButtonSetting button)
		{
			if (_isCheckLR && !_isRight && !_isLeft)
			{
				int animationActive = 2;
				_buttonController.SetAnimationActive(animationActive);
				_isLeft = true;
			}
		}

		public void CategoryButtonAnim(InputManager.ButtonSetting button)
		{
			if (!_isOneGroup && _isCheckCategory && !_isCategory)
			{
				int animationActive = 3;
				_buttonController.SetAnimationActive(animationActive);
				_buttonController.ChangeCategoryButtonType(_currentGroupID);
				_isCategory = true;
			}
		}

		public void BackButtonAnim(InputManager.ButtonSetting button)
		{
			if (_isCheckBack && !_isBack)
			{
				int animationActive = 4;
				_buttonController.SetAnimationActive(animationActive);
				_isBack = true;
			}
		}

		public void isOKTimerZero()
		{
			if (_isOK)
			{
				_timer = 0;
			}
		}

		public void OKStart()
		{
			if (!_isEnableOK)
			{
				_isEnableOK = true;
				_buttonController.ChangeOKButtonType();
				_buttonController.SetVisible(true, default(int));
				_isCheckOK = true;
				_isCheckSkip = false;
				_isEnableSkip = false;
			}
		}

		public void SkipStart()
		{
			if (!_isEnableSkip)
			{
				_isEnableSkip = true;
				_buttonController.ChangeSkipButtonType();
				_buttonController.SetVisible(true, default(int));
				_isCheckSkip = true;
				_isCheckOK = false;
				_isEnableOK = false;
			}
		}

		public void CheckGetWindowSkipStart()
		{
			_count++;
			if (_count >= _DispGetItemWindowTime - 120)
			{
				OKStart();
			}
		}

		public void ResetOKStart()
		{
			_count = 0u;
			if (_isEnableOK)
			{
				_buttonController.SetVisible(false, default(int));
			}
			_isEnableOK = false;
			_isCheckOK = false;
			_isOK = false;
		}

		public void ResetSkipStart()
		{
			_count = 0u;
			if (_isEnableSkip)
			{
				_buttonController.SetVisible(false, default(int));
			}
			_isEnableSkip = false;
			_isCheckSkip = false;
			_isSkip = false;
		}

		public void CategoryStart()
		{
			if (!_isOneGroup && !_isEnableCategory)
			{
				_isEnableCategory = true;
				_buttonController.SetVisible(true, 3);
				_isCheckCategory = true;
			}
		}

		public void ResetCategoryStart()
		{
			if (!_isOneGroup && _isEnableCategory)
			{
				_buttonController.SetVisible(false, 3);
			}
			_isEnableCategory = false;
			_isCheckCategory = false;
			_isCategory = false;
		}

		public void isBackedTimerZero()
		{
			if (_isBack)
			{
				_timer = 0;
			}
		}

		public void BackStart()
		{
			if (!_isEnableBack)
			{
				_isEnableBack = true;
				_buttonController.SetVisible(true, 4);
				_isCheckBack = true;
			}
		}

		public void ResetBackStart()
		{
			if (_isEnableBack)
			{
				_buttonController.SetVisible(false, 4);
			}
			_isEnableBack = false;
			_isCheckBack = false;
			_isBack = false;
		}

		public void LRStart()
		{
			if (!_isCheckLR)
			{
				_buttonController.SetVisible(true, 1, 2);
				_isCheckLR = true;
			}
		}

		public void ResetLRStart()
		{
			if (_isCheckLR)
			{
				_buttonController.SetVisible(false, 1, 2);
			}
			_isCheckLR = false;
		}

		private bool IsSequenceWait()
		{
			if (_timer != 0)
			{
				return !_isSkip;
			}
			return false;
		}

		public void SetAssetManager(AssetManager manager)
		{
			_assetManager = manager;
		}

		public GameObject GetBlurObject()
		{
			int index = 6;
			if (_isChangeSibling)
			{
				index = 5;
			}
			return _masterNullCard.transform.parent.gameObject.gameObject.transform.parent.gameObject.transform.GetChild(index).gameObject;
		}

		public void SetBlur()
		{
			GameObject blurObject = GetBlurObject();
			blurObject.SetActive(value: true);
			CanvasGroup component = blurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 1f;
			}
		}

		public void ResetBlur()
		{
			GameObject blurObject = GetBlurObject();
			blurObject.SetActive(value: false);
			CanvasGroup component = blurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 0f;
			}
		}

		public GameObject GetDialogBlurObject()
		{
			int index = 6;
			if (_isChangeSibling)
			{
				index = 4;
			}
			return _masterNullCard.transform.parent.gameObject.gameObject.transform.parent.gameObject.transform.GetChild(index).gameObject;
		}

		public void SetDialogBlur()
		{
			GameObject dialogBlurObject = GetDialogBlurObject();
			dialogBlurObject.SetActive(value: true);
			CanvasGroup component = dialogBlurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 1f;
			}
		}

		public void ResetDialogBlur()
		{
			GameObject dialogBlurObject = GetDialogBlurObject();
			dialogBlurObject.SetActive(value: false);
			CanvasGroup component = dialogBlurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 0f;
			}
		}

		public void SetLastBlur()
		{
			GameObject blurObject = GetBlurObject();
			int siblingIndex = blurObject.transform.GetSiblingIndex();
			blurObject.transform.SetSiblingIndex(siblingIndex + 2);
			blurObject.SetActive(value: true);
			CanvasGroup component = blurObject.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = 1f;
			}
		}

		public void SetLayerColorAnim(Animator anim, int bonus_item_ref_id, string str, float f)
		{
			int layerIndex = anim.GetLayerIndex("Base Layer");
			if (anim.gameObject.activeSelf)
			{
				anim.Play(str, layerIndex, f);
			}
			LoginBonusData partnerData = GetPartnerData(bonus_item_ref_id);
			StampCardID id = StampCardID.Color_01;
			if (partnerData != null)
			{
				switch (partnerData.BonusType)
				{
				case RewardItemType.Partner:
					switch (partnerData.PartnerId.id)
					{
					case 11:
						id = StampCardID.Color_01;
						break;
					case 12:
						id = StampCardID.Color_02;
						break;
					case 13:
						id = StampCardID.Color_03;
						break;
					case 14:
						id = StampCardID.Color_04;
						break;
					case 15:
						id = StampCardID.Color_05;
						break;
					case 16:
						id = StampCardID.Color_06;
						break;
					case 18:
						id = StampCardID.Color_08;
						break;
					case 19:
						id = StampCardID.Color_09;
						break;
					case 20:
						id = StampCardID.Color_10;
						break;
					case 21:
						id = StampCardID.Color_17;
						break;
					case 22:
						id = StampCardID.Color_18;
						break;
					case 23:
						id = StampCardID.Color_19;
						break;
					case 24:
						id = StampCardID.Color_20;
						break;
					case 25:
						id = StampCardID.Color_21;
						break;
					case 26:
						id = StampCardID.Color_22;
						break;
					case 28:
						id = StampCardID.Color_24;
						break;
					case 29:
						id = StampCardID.Color_25;
						break;
					case 30:
						id = StampCardID.Color_26;
						break;
					case 31:
						id = StampCardID.Color_27;
						break;
					case 32:
						id = StampCardID.Color_28;
						break;
					case 35:
						id = StampCardID.Color_29;
						break;
					case 36:
						id = StampCardID.Color_30;
						break;
					}
					break;
				case RewardItemType.Character:
				case RewardItemType.Icon:
					id = StampCardID.Color_11;
					break;
				case RewardItemType.Plate:
					id = StampCardID.Color_12;
					break;
				case RewardItemType.Frame:
					id = StampCardID.Color_13;
					break;
				case RewardItemType.Title:
					id = StampCardID.Color_14;
					break;
				case RewardItemType.MusicNew:
					id = StampCardID.Color_15;
					break;
				case RewardItemType.Ticket:
					id = StampCardID.Color_16;
					break;
				}
				if (partnerData.IsCollabo)
				{
					id = StampCardID.Color_23;
				}
			}
			UI_StampBase component = anim.gameObject.GetComponent<UI_StampBase>();
			if (component != null)
			{
				long eventEndUnixTime = Singleton<EventManager>.Instance.GetEventEndUnixTime(partnerData.OpenEventId.id);
				string text = "";
				if (1861887600 < eventEndUnixTime || eventEndUnixTime < 0)
				{
					text = "";
				}
				else
				{
					DateTime dateTime = TimeManager.GetDateTime(eventEndUnixTime) - new TimeSpan(7, 0, 0);
					text = $"到{dateTime:yyyy/MM/dd}为止";
				}
				component.Initialize((int)id, text);
			}
		}

		public int ConvertCardIndexToSelectableBonusItemRefID(int ref_id)
		{
			int num = ref_id;
			int result = -1;
			if (_selectableBonusItemIDList.Count <= 0)
			{
				return result;
			}
			if (ref_id < 0)
			{
				int num2 = -1 * ref_id;
				if (num2 >= _selectableBonusItemIDList.Count)
				{
					num2 %= _selectableBonusItemIDList.Count;
				}
				num2 = -1 * num2;
				num = _selectableBonusItemIDList.Count + num2;
			}
			else if (ref_id >= 0 && ref_id >= _selectableBonusItemIDList.Count)
			{
				num = ref_id % _selectableBonusItemIDList.Count;
			}
			if (num >= _selectableBonusItemIDList.Count)
			{
				num %= _selectableBonusItemIDList.Count;
			}
			return _selectableBonusItemIDList[num];
		}

		public int GetSelectableBonusItemRefID(int bonus_item_ref_id)
		{
			return _selectableBonusItemIDList.FindIndex((int n) => n == bonus_item_ref_id);
		}

		public void SetStampInfo(GameObject obj, int bonus_item_ref_id)
		{
			if (obj == null || !obj.activeSelf)
			{
				return;
			}
			GameObject gameObject = obj.transform.GetChild(0).GetChild(3).GetChild(0)
				.GetChild(1)
				.gameObject;
			GameObject gameObject2 = obj.transform.GetChild(0).GetChild(3).GetChild(0)
				.GetChild(3)
				.gameObject;
			GameObject gameObject3 = obj.transform.GetChild(0).GetChild(3).GetChild(1)
				.GetChild(0)
				.gameObject;
			int selectableBonusItemRefID = GetSelectableBonusItemRefID(bonus_item_ref_id);
			if (selectableBonusItemRefID == -1)
			{
				return;
			}
			StampInfo stampInfo = _selectableStampInfoList[selectableBonusItemRefID];
			if (stampInfo == null)
			{
				return;
			}
			int current = stampInfo.current;
			int max = stampInfo.max;
			if (current >= 0)
			{
				gameObject.GetComponent<TextMeshProUGUI>().text = current.ToString("0");
			}
			else
			{
				gameObject.GetComponent<TextMeshProUGUI>().text = "0";
			}
			if (max >= 0)
			{
				gameObject2.GetComponent<TextMeshProUGUI>().text = max.ToString("0");
			}
			else
			{
				gameObject2.GetComponent<TextMeshProUGUI>().text = "-";
			}
			if (stampInfo.isNew)
			{
				gameObject3.SetActive(value: true);
				Animator component = gameObject3.GetComponent<Animator>();
				if (component != null)
				{
					component.Play("SyncLoop", 0, 0f);
				}
			}
			else
			{
				gameObject3.SetActive(value: false);
			}
		}

		public Animator GetStampAnim(GameObject card, int id)
		{
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			GameObject gameObject3 = card.transform.GetChild(0).gameObject;
			switch (id)
			{
			case 3:
			case 4:
			case 8:
			case 9:
				gameObject = gameObject3.transform.GetChild(2).gameObject;
				gameObject2 = gameObject.transform.GetChild(4).gameObject;
				gameObject = gameObject2;
				break;
			case 0:
			case 1:
			case 2:
			case 5:
			case 6:
			case 7:
				gameObject = gameObject3.transform.GetChild(1).gameObject;
				gameObject2 = gameObject.transform.GetChild(0).gameObject;
				gameObject = gameObject2;
				break;
			}
			switch (id)
			{
			case 3:
				gameObject2 = gameObject.transform.GetChild(0).gameObject;
				break;
			case 4:
				gameObject2 = gameObject.transform.GetChild(1).gameObject;
				break;
			case 8:
				gameObject2 = gameObject.transform.GetChild(2).gameObject;
				break;
			case 9:
				gameObject2 = gameObject.transform.GetChild(3).gameObject;
				break;
			case 0:
				gameObject2 = gameObject.transform.GetChild(0).gameObject;
				break;
			case 1:
				gameObject2 = gameObject.transform.GetChild(1).gameObject;
				break;
			case 2:
				gameObject2 = gameObject.transform.GetChild(2).gameObject;
				break;
			case 5:
				gameObject2 = gameObject.transform.GetChild(3).gameObject;
				break;
			case 6:
				gameObject2 = gameObject.transform.GetChild(4).gameObject;
				break;
			case 7:
				gameObject2 = gameObject.transform.GetChild(5).gameObject;
				break;
			}
			return gameObject2.transform.GetChild(0).gameObject.GetComponent<Animator>();
		}

		public LoginBonusData GetPartnerData(int bonus_item_ref_id)
		{
			int id = 1;
			if (bonus_item_ref_id < _loginBonusItemIDList.Count)
			{
				id = _loginBonusItemIDList[bonus_item_ref_id];
			}
			return Singleton<DataManager>.Instance.GetLoginBonus(id);
		}

		private string CenterBounsItemName(RewardItemType type, string str, int kind_id)
		{
			string result = "";
			switch (type)
			{
			case RewardItemType.Partner:
				result = CommonMessageID.RewardItemTypePartner.GetName() + "「" + str + "」";
				break;
			case RewardItemType.Character:
				result = CommonMessageID.RewardItemTypeCharacter.GetName() + "「" + str + "」";
				break;
			case RewardItemType.Icon:
				result = CommonMessageID.RewardItemTypeIcon.GetName() + "「" + str + "」";
				break;
			case RewardItemType.Plate:
				result = CommonMessageID.RewardItemTypePlate.GetName() + "「" + str + "」";
				break;
			case RewardItemType.Frame:
				result = CommonMessageID.RewardItemTypeFrame.GetName() + "「" + str + "」";
				break;
			case RewardItemType.Title:
				result = CommonMessageID.RewardItemTypeTitle.GetName() + "「" + str + "」";
				break;
			case RewardItemType.MusicNew:
				result = CommonMessageID.RewardItemTypeMusicNew.GetName() + "「" + str + "」";
				break;
			case RewardItemType.Ticket:
				if (kind_id == 3)
				{
					result = str;
				}
				break;
			}
			return result;
		}

		private void UpdateStampCardZoomIcon(int index)
		{
			int num = (_dispCardMax - 1) / 2;
			UpdateStampCardZoomIcon(_objListCard[index], index == num);
		}

		private void UpdateStampCardZoomIcon(GameObject targetObj, bool isActive)
		{
			UI_StampCardObject component = targetObj.GetComponent<UI_StampCardObject>();
			if (component != null)
			{
				component.SetActiveZoomIcon(isActive);
				component.Play(Animator.StringToHash("Loop"));
			}
		}

		public void SetCenterBounsItemMessageText(bool disp_text = true)
		{
			bool flag = false;
			string str = "";
			bool flag2 = false;
			int num = (_dispCardMax - 1) / 2;
			_ = _masterNullCard.gameObject.transform.parent.gameObject.gameObject.transform.parent.gameObject;
			if (disp_text)
			{
				_cardSelectObj.gameObject.SetActive(value: true);
				_cardSelectObj.SetActiveStampTextObj(isActive: false);
				_cardSelectObj.SetActiveCharaSelectObj(isActive: true);
				_cardSelectObj.PlayCharaSelectAnim("In", 0, 0f);
			}
			else
			{
				_cardSelectObj.gameObject.SetActive(value: false);
			}
			int index = num;
			int num2 = _objColorIDListCard[index];
			if (num2 <= 0)
			{
				num2 = 0;
			}
			LoginBonusData partnerData = GetPartnerData(num2);
			int num3 = 1;
			int kind_id = -1;
			if (partnerData != null)
			{
				switch (partnerData.BonusType)
				{
				case RewardItemType.Partner:
				{
					num3 = partnerData.PartnerId.id;
					PartnerData partner = Singleton<DataManager>.Instance.GetPartner(num3);
					if (partner != null)
					{
						str = partner.name.str;
						flag = true;
					}
					else
					{
						flag2 = true;
					}
					break;
				}
				case RewardItemType.Character:
				{
					num3 = partnerData.CharacterId.id;
					CharaData chara = Singleton<DataManager>.Instance.GetChara(num3);
					if (chara != null)
					{
						str = chara.name.str;
						flag = true;
					}
					else
					{
						flag2 = true;
					}
					break;
				}
				case RewardItemType.Icon:
				{
					num3 = partnerData.IconId.id;
					IconData icon = Singleton<DataManager>.Instance.GetIcon(num3);
					if (icon != null)
					{
						str = icon.name.str;
						flag = true;
					}
					else
					{
						flag2 = true;
					}
					break;
				}
				case RewardItemType.Plate:
				{
					num3 = partnerData.PlateId.id;
					PlateData plate = Singleton<DataManager>.Instance.GetPlate(num3);
					if (plate != null)
					{
						str = plate.name.str;
						flag = true;
					}
					else
					{
						flag2 = true;
					}
					break;
				}
				case RewardItemType.Frame:
				{
					num3 = partnerData.FrameId.id;
					Manager.MaiStudio.FrameData frame = Singleton<DataManager>.Instance.GetFrame(num3);
					if (frame != null)
					{
						str = frame.name.str;
						flag = true;
					}
					else
					{
						flag2 = true;
					}
					break;
				}
				case RewardItemType.Title:
				{
					num3 = partnerData.TitleId.id;
					TitleData title = Singleton<DataManager>.Instance.GetTitle(num3);
					if (title != null)
					{
						str = title.name.str;
						flag = true;
					}
					else
					{
						flag2 = true;
					}
					break;
				}
				case RewardItemType.MusicNew:
				{
					num3 = partnerData.MusicId.id;
					MusicData music = Singleton<DataManager>.Instance.GetMusic(num3);
					if (music != null)
					{
						str = music.name.str;
						flag = true;
					}
					else
					{
						flag2 = true;
					}
					break;
				}
				case RewardItemType.Ticket:
				{
					num3 = partnerData.TicketId.id;
					TicketData ticket = Singleton<DataManager>.Instance.GetTicket(num3);
					if (ticket != null)
					{
						str = ticket.detail;
						flag = true;
						kind_id = ticket.ticketKind.id;
					}
					else
					{
						flag2 = true;
					}
					break;
				}
				}
			}
			if ((flag && partnerData != null) || (flag2 && partnerData != null))
			{
				if (flag2 && partnerData != null)
				{
					str = "???";
				}
				_cardSelectObj.InitScrollText(isActive: true, CenterBounsItemName(partnerData.BonusType, str, kind_id));
			}
		}

		public void SetSeparater(int base_ref_id)
		{
			if (!_isExistGroup1 || !_isExistGroup2)
			{
				return;
			}
			int num = (_dispCardMax - 1) / 2;
			int num2 = num;
			int bonus_item_ref_id = _objColorIDListCard[num2];
			int selectableBonusItemRefID = GetSelectableBonusItemRefID(bonus_item_ref_id);
			if (selectableBonusItemRefID >= 0)
			{
				if (_startGroup1 <= selectableBonusItemRefID && selectableBonusItemRefID <= _endGroup1)
				{
					_currentGroupID = GroupState.Group1;
				}
				else if (_startGroup2 <= selectableBonusItemRefID && selectableBonusItemRefID <= _endGroup2)
				{
					_currentGroupID = GroupState.Group2;
				}
			}
			int num3 = -1;
			int num4 = -1;
			switch (_currentGroupID)
			{
			case GroupState.Group1:
				num3 = _startGroup1;
				num4 = _endGroup1;
				break;
			case GroupState.Group2:
				num3 = _startGroup2;
				num4 = _endGroup2;
				break;
			}
			int num5 = -1;
			int num6 = -1;
			switch (_currentGroupID)
			{
			case GroupState.Group1:
				num5 = _endGroup2;
				num6 = _startGroup2;
				break;
			case GroupState.Group2:
				num5 = _endGroup1;
				num6 = _startGroup1;
				break;
			}
			int num7 = base_ref_id - num;
			for (int i = 0; i < _dispCardMax; i++)
			{
				int bonus_item_ref_id2 = _objColorIDListCard[i];
				selectableBonusItemRefID = GetSelectableBonusItemRefID(bonus_item_ref_id2);
				if (num3 <= selectableBonusItemRefID && selectableBonusItemRefID <= num4)
				{
					_objListCard[i].gameObject.SetActive(value: true);
					Animator anim = _animListCard[i];
					int num8 = 0;
					int ref_id = num7 + i;
					num8 = ConvertCardIndexToSelectableBonusItemRefID(ref_id);
					_objColorIDListCard[i] = num8;
					SetLayerColorAnim(anim, num8, "Loop_Clause", 1f);
					SetStampInfo(_objListCard[i], num8);
				}
				else
				{
					_objListCard[i].gameObject.SetActive(value: false);
				}
				GameObject gameObject = _nullListCard[i].transform.GetChild(1).GetChild(0).gameObject;
				m.SetActiveChildren(gameObject, active: false);
				if (num5 == selectableBonusItemRefID && num6 == selectableBonusItemRefID)
				{
					if (num3 == base_ref_id && num4 == base_ref_id)
					{
						if (i == num2 - 1)
						{
							gameObject.transform.GetChild(0).gameObject.SetActive(value: true);
							gameObject.transform.GetChild(1).gameObject.SetActive(value: false);
						}
						else if (i == num2 + 1)
						{
							gameObject.transform.GetChild(0).gameObject.SetActive(value: false);
							gameObject.transform.GetChild(1).gameObject.SetActive(value: true);
						}
					}
					else if (num3 == base_ref_id && i == num2 - 1)
					{
						gameObject.transform.GetChild(0).gameObject.SetActive(value: true);
						gameObject.transform.GetChild(1).gameObject.SetActive(value: false);
					}
					else if (num4 == base_ref_id && i == num2 + 1)
					{
						gameObject.transform.GetChild(0).gameObject.SetActive(value: false);
						gameObject.transform.GetChild(1).gameObject.SetActive(value: true);
					}
				}
				else if (num5 == selectableBonusItemRefID || num6 == selectableBonusItemRefID)
				{
					if (num5 == selectableBonusItemRefID)
					{
						gameObject.transform.GetChild(0).gameObject.SetActive(value: true);
						gameObject.transform.GetChild(1).gameObject.SetActive(value: false);
					}
					else if (num6 == selectableBonusItemRefID)
					{
						gameObject.transform.GetChild(0).gameObject.SetActive(value: false);
						gameObject.transform.GetChild(1).gameObject.SetActive(value: true);
					}
				}
			}
		}

		public void InitializeGetWindow(bool isViewDetail = false)
		{
			GameObject gameObject = null;
			TextMeshProUGUI textMeshProUGUI = null;
			_masterGetWindowLoginBonus.SetActive(value: true);
			_masterGetWindowLoginBonus.transform.GetChild(4).gameObject.SetActive(value: true);
			LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
			bool flag = false;
			if (partnerData != null && partnerData.BonusType == RewardItemType.Partner)
			{
				flag = true;
			}
			if (flag)
			{
				CollectionInfoType collectionInfoType = (isViewDetail ? CollectionInfoType.StampItem : CollectionInfoType.CollectionGet);
				_masterGetWindowLoginBonus.GetComponent<RewardDetail>().Initialize(collectionInfoType);
				int id = 1;
				if (partnerData != null)
				{
					id = partnerData.PartnerId.id;
				}
				PartnerData partner = Singleton<DataManager>.Instance.GetPartner(id);
				int id2 = 0;
				if (partner != null)
				{
					id2 = partner.naviChara.id;
				}
				textMeshProUGUI = _masterGetWindowLoginBonus.transform.GetChild(4).gameObject.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
				if (partner != null)
				{
					textMeshProUGUI.text = partner.name.str;
				}
				_prefabCharacter = AssetManager.Instance().GetNaviCharaPrefab(id2);
				_Character = UnityEngine.Object.Instantiate(_prefabCharacter);
				if (_masterNullChara != null)
				{
					foreach (Transform item in _masterNullChara.transform)
					{
						UnityEngine.Object.DestroyImmediate(item.gameObject);
					}
				}
				m.SetEmptyPrefab(_masterNullChara, _prefabCharacter, _Character);
				PlayableDirector component = _masterGetWindowLoginBonus.GetComponent<PlayableDirector>();
				string text = monitorIndex.ToString("0");
				component.playableAsset = null;
				component.playableAsset = Resources.Load<PlayableAsset>("Process/LoginBonus/Animations/UI_GetWindow_LoginBonus_" + text);
				PlayableAsset playableAsset = component.playableAsset;
				int num = 0;
				num = 0;
				PlayableBinding playableBinding = default(PlayableBinding);
				foreach (PlayableBinding output in playableAsset.outputs)
				{
					if (num == 0)
					{
						playableBinding = output;
						break;
					}
					num++;
				}
				component.SetGenericBinding(playableBinding.sourceObject, _masterGetWindowLoginBonus.GetComponent<Animator>());
				AnimationClip[] animationClips = _masterGetWindowLoginBonus.GetComponent<Animator>().runtimeAnimatorController.animationClips;
				uint num2 = 0u;
				uint num3 = 0u;
				for (int i = 0; i < animationClips.Length; i++)
				{
					if (animationClips[i].name == "In")
					{
						num2 = (uint)i;
					}
					else if (animationClips[i].name == "Out")
					{
						num3 = (uint)i;
					}
				}
				num = 0;
				foreach (TrackAsset outputTrack in ((TimelineAsset)component.playableAsset).GetOutputTracks())
				{
					if (num == 0)
					{
						foreach (TimelineClip clip in outputTrack.GetClips())
						{
							if (clip.displayName == "In")
							{
								((AnimationPlayableAsset)clip.asset).clip = animationClips[num2];
							}
							else if (clip.displayName == "Out")
							{
								((AnimationPlayableAsset)clip.asset).clip = animationClips[num3];
							}
						}
						break;
					}
					num++;
				}
				num = 0;
				foreach (PlayableBinding output2 in playableAsset.outputs)
				{
					if (num == 1)
					{
						playableBinding = output2;
						break;
					}
					num++;
				}
				component.SetGenericBinding(playableBinding.sourceObject, _Character.GetComponent<Animator>());
				AnimationClip[] animationClips2 = _Character.GetComponent<Animator>().runtimeAnimatorController.animationClips;
				uint num4 = 0u;
				uint num5 = 0u;
				for (int j = 0; j < animationClips2.Length; j++)
				{
					if (animationClips2[j].name == "Navi_Default")
					{
						num4 = (uint)j;
					}
					else if (animationClips2[j].name == "Navi_Welcom")
					{
						num5 = (uint)j;
					}
				}
				num = 0;
				foreach (TrackAsset outputTrack2 in ((TimelineAsset)component.playableAsset).GetOutputTracks())
				{
					if (num == 1)
					{
						foreach (TimelineClip clip2 in outputTrack2.GetClips())
						{
							if (clip2.displayName == "Navi_Default")
							{
								((AnimationPlayableAsset)clip2.asset).clip = animationClips2[num4];
							}
							else if (clip2.displayName == "Navi_Welcom")
							{
								((AnimationPlayableAsset)clip2.asset).clip = animationClips2[num5];
							}
						}
						break;
					}
					num++;
				}
			}
			gameObject = _masterGetWindowOther.gameObject;
			m.SetActiveChildren(gameObject, active: false);
			_changePartnerDialog.SetActive(value: false);
			_ticketOverInfo.SetActive(value: false);
			_ticketOverInfo.transform.parent.gameObject.SetActive(value: false);
		}

		public GameObject GetItemWindowObject(RewardItemType type, bool isViewDetail = false)
		{
			GameObject result = null;
			switch (type)
			{
			case RewardItemType.Partner:
				result = _masterGetWindowLoginBonus;
				break;
			case RewardItemType.Character:
				result = _masterGetWindowOther.transform.GetChild(0).gameObject;
				break;
			case RewardItemType.Icon:
				result = _masterGetWindowOther.transform.GetChild(1).gameObject;
				break;
			case RewardItemType.Plate:
				result = _masterGetWindowOther.transform.GetChild(1).gameObject;
				break;
			case RewardItemType.Frame:
				result = _masterGetWindowOther.transform.GetChild(1).gameObject;
				break;
			case RewardItemType.Title:
				result = _masterGetWindowOther.transform.GetChild(1).gameObject;
				break;
			case RewardItemType.MusicNew:
				result = (isViewDetail ? _masterGetWindowOther.transform.GetChild(1).gameObject : _masterGetWindowOther.transform.GetChild(3).gameObject);
				break;
			case RewardItemType.Ticket:
				result = _masterGetWindowOther.transform.GetChild(4).gameObject;
				break;
			}
			return result;
		}

		private void Character_InitializeGetItemWindow(GameObject obj, GameObject item, int item_id, int tex_id, LoginBonusData data, Texture2D tex, Sprite sprite, TextMeshProUGUI message)
		{
			MultiImage multiImage = null;
			int num = 0;
			Color color = new Color(1f, 1f, 1f, 1f);
			Color color2 = new Color(1f, 1f, 1f, 1f);
			obj.SetActive(value: true);
			item = obj.transform.GetChild(3).gameObject;
			item_id = data.CharacterId.id;
			CharaData chara = Singleton<DataManager>.Instance.GetChara(item_id);
			if (chara != null)
			{
				tex_id = chara.GetID();
			}
			if (tex_id != -1)
			{
				tex = _assetManager.GetCharacterTexture2D(tex_id);
				if (tex != null)
				{
					sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), Vector2.zero, 100f, 0u, SpriteMeshType.FullRect);
				}
			}
			multiImage = item.transform.GetChild(1).GetComponent<MultiImage>();
			if (sprite != null && multiImage != null)
			{
				multiImage.sprite = sprite;
			}
			multiImage = item.transform.GetChild(0).GetComponent<MultiImage>();
			if (sprite != null && multiImage != null)
			{
				multiImage.Image2 = sprite;
			}
			num = Singleton<DataManager>.Instance.GetChara(data.CharacterId.id).color.id;
			Color24 colorDark = Singleton<DataManager>.Instance.GetMapColorData(num).ColorDark;
			color2 = new Color((float)(int)colorDark.R / 255f, (float)(int)colorDark.G / 255f, (float)(int)colorDark.B / 255f);
			if (multiImage != null)
			{
				multiImage.color = color2;
			}
			item.transform.GetChild(0).gameObject.SetActive(value: false);
			item.transform.GetChild(0).gameObject.SetActive(value: true);
			GameObject obj2 = obj.transform.GetChild(5).gameObject;
			color = obj2.GetComponent<Image>().color;
			color2 = new Color(color.r, color.g, color.b, 255f);
			obj2.GetComponent<Image>().color = color2;
			message = obj2.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
			if (chara != null && message != null)
			{
				message.text = chara.name.str;
			}
		}

		private void Icon_InitializeGetItemWindow(GameObject obj, GameObject item, int item_id, int tex_id, LoginBonusData data, Texture2D tex, Sprite sprite, Image image, TextMeshProUGUI message)
		{
			obj.SetActive(value: true);
			item = obj.transform.GetChild(3).GetChild(0).gameObject;
			m.SetActiveChildren(item, active: false);
			item.transform.GetChild(3).gameObject.SetActive(value: true);
			image = item.transform.GetChild(3).GetChild(1).gameObject.GetComponent<Image>();
			item_id = data.IconId.id;
			IconData icon = Singleton<DataManager>.Instance.GetIcon(item_id);
			if (icon != null)
			{
				tex_id = icon.GetID();
			}
			if (tex_id != -1)
			{
				tex = _assetManager.GetIconTexture2D(_monitorID, tex_id);
				if (tex != null)
				{
					sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), Vector2.zero);
				}
			}
			if (sprite != null && image != null)
			{
				image.sprite = UnityEngine.Object.Instantiate(sprite);
			}
			message = obj.transform.GetChild(4).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
			if (icon != null && message != null)
			{
				message.text = icon.name.str;
			}
		}

		private void Plate_InitializeGetItemWindow(GameObject obj, GameObject item, int item_id, int tex_id, LoginBonusData data, Texture2D tex, Sprite sprite, Image image, TextMeshProUGUI message)
		{
			obj.SetActive(value: true);
			item = obj.transform.GetChild(3).GetChild(0).gameObject;
			m.SetActiveChildren(item, active: false);
			item.transform.GetChild(2).gameObject.SetActive(value: true);
			image = item.transform.GetChild(2).GetChild(1).gameObject.GetComponent<Image>();
			item_id = data.PlateId.id;
			PlateData plate = Singleton<DataManager>.Instance.GetPlate(item_id);
			if (plate != null)
			{
				tex_id = plate.GetID();
			}
			if (tex_id != -1)
			{
				tex = _assetManager.GetPlateTexture2D(tex_id);
				if (tex != null)
				{
					sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), Vector2.zero);
				}
			}
			if (sprite != null && image != null)
			{
				image.sprite = UnityEngine.Object.Instantiate(sprite);
			}
			message = obj.transform.GetChild(4).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
			if (plate != null && message != null)
			{
				message.text = plate.name.str;
			}
		}

		private void Frame_InitializeGetItemWindow(GameObject obj, GameObject item, int item_id, int tex_id, LoginBonusData data, Texture2D tex, Sprite sprite, Image image, TextMeshProUGUI message)
		{
			obj.SetActive(value: true);
			item = obj.transform.GetChild(3).GetChild(0).gameObject;
			m.SetActiveChildren(item, active: false);
			item.transform.GetChild(1).gameObject.SetActive(value: true);
			image = item.transform.GetChild(1).GetChild(1).gameObject.GetComponent<Image>();
			item_id = data.FrameId.id;
			Manager.MaiStudio.FrameData frame = Singleton<DataManager>.Instance.GetFrame(item_id);
			if (frame != null)
			{
				tex_id = frame.GetID();
			}
			if (tex_id != -1)
			{
				tex = _assetManager.GetFrameTexture2D(tex_id);
				if (tex != null)
				{
					sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), Vector2.zero);
				}
			}
			if (sprite != null && image != null)
			{
				image.sprite = UnityEngine.Object.Instantiate(sprite);
			}
			message = obj.transform.GetChild(4).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
			if (frame != null && message != null)
			{
				message.text = frame.name.str;
			}
		}

		private void Title_InitializeGetItemWindow(GameObject obj, GameObject item, int item_id, int tex_id, LoginBonusData data, Sprite sprite, Image image, TextMeshProUGUI message)
		{
			obj.SetActive(value: true);
			item = obj.transform.GetChild(3).GetChild(0).gameObject;
			m.SetActiveChildren(item, active: false);
			item.transform.GetChild(3).gameObject.SetActive(value: true);
			image = item.transform.GetChild(3).GetChild(1).gameObject.GetComponent<Image>();
			item_id = data.TitleId.id;
			TitleData title = Singleton<DataManager>.Instance.GetTitle(item_id);
			if (title != null)
			{
				tex_id = title.GetID();
			}
			if (tex_id != -1)
			{
				sprite = Resources.Load<Sprite>("Common/Sprites/Thumb/UI_CMN_Usertitle_Thumb");
			}
			if (sprite != null && image != null)
			{
				image.sprite = UnityEngine.Object.Instantiate(sprite);
			}
			message = obj.transform.GetChild(4).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
			if (title != null && message != null)
			{
				message.text = title.name.str;
			}
		}

		private void MusicNew_InitializeGetItemWindow(GameObject obj, GameObject item, int item_id, int tex_id, LoginBonusData data, Texture2D tex, Sprite sprite, Image image, TextMeshProUGUI message, bool isViewDetail)
		{
			obj.SetActive(value: true);
			item_id = data.MusicId.id;
			MusicData music = Singleton<DataManager>.Instance.GetMusic(item_id);
			if (music != null)
			{
				tex_id = music.GetID();
			}
			if (tex_id != -1)
			{
				tex = _assetManager.GetJacketTexture2D(tex_id);
				if (tex != null)
				{
					sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), Vector2.zero);
				}
			}
			if (isViewDetail)
			{
				item = obj.transform.GetChild(3).GetChild(0).gameObject;
				m.SetActiveChildren(item, active: false);
				item.transform.GetChild(0).gameObject.SetActive(value: true);
				image = item.transform.GetChild(0).GetChild(1).gameObject.GetComponent<Image>();
				message = obj.transform.GetChild(4).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
				if (sprite != null && image != null)
				{
					image.sprite = UnityEngine.Object.Instantiate(sprite);
				}
				if (music != null && message != null)
				{
					message.text = music.name.str;
				}
				return;
			}
			image = obj.transform.GetChild(4).GetChild(1).gameObject.GetComponent<Image>();
			message = obj.transform.GetChild(3).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
			if (sprite != null && image != null)
			{
				image.sprite = UnityEngine.Object.Instantiate(sprite);
			}
			if (music != null && message != null)
			{
				message.text = music.name.str;
			}
			message = obj.transform.GetChild(3).GetChild(1).gameObject.GetComponent<TextMeshProUGUI>();
			if (music != null && message != null)
			{
				if (item_id < 10000)
				{
					message.text = CommonMessageID.LoginBonusReleaseNotesStandard.GetName();
				}
				else if (10000 < item_id && item_id < 20000)
				{
					message.text = CommonMessageID.LoginBonusReleaseNotesDelux.GetName();
				}
			}
		}

		private void Ticket_InitializeGetItemWindow(GameObject obj, int item_id, int tex_id, LoginBonusData data, Sprite sprite, Image image, TextMeshProUGUI message)
		{
			obj.SetActive(value: true);
			image = obj.transform.GetChild(3).GetChild(0).GetChild(0)
				.GetChild(1)
				.gameObject.GetComponent<Image>();
			item_id = data.TicketId.id;
			TicketData ticket = Singleton<DataManager>.Instance.GetTicket(item_id);
			if (ticket != null)
			{
				tex_id = ticket.GetID();
			}
			if (tex_id != -1)
			{
				sprite = Resources.Load<Sprite>("Common/Sprites/Ticket/UI_CMN_Tix_Icon_Free");
			}
			if (sprite != null && image != null)
			{
				image.sprite = UnityEngine.Object.Instantiate(sprite);
			}
			message = obj.transform.GetChild(4).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>();
			if (ticket != null && message != null)
			{
				message.text = ticket.detail;
			}
		}

		public void InitializeGetItemWindow(bool isViewDetail = false)
		{
			LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
			GameObject gameObject = null;
			GameObject item = null;
			Image image = null;
			int tex_id = -1;
			Texture2D tex = null;
			Sprite sprite = null;
			int item_id = 1;
			TextMeshProUGUI message = null;
			if (partnerData == null)
			{
				return;
			}
			if (partnerData.BonusType != 0)
			{
				gameObject = GetItemWindowObject(partnerData.BonusType, isViewDetail);
			}
			if (!(gameObject == null))
			{
				switch (partnerData.BonusType)
				{
				case RewardItemType.Character:
					Character_InitializeGetItemWindow(gameObject, item, item_id, tex_id, partnerData, tex, sprite, message);
					break;
				case RewardItemType.Icon:
					Icon_InitializeGetItemWindow(gameObject, item, item_id, tex_id, partnerData, tex, sprite, image, message);
					break;
				case RewardItemType.Plate:
					Plate_InitializeGetItemWindow(gameObject, item, item_id, tex_id, partnerData, tex, sprite, image, message);
					break;
				case RewardItemType.Frame:
					Frame_InitializeGetItemWindow(gameObject, item, item_id, tex_id, partnerData, tex, sprite, image, message);
					break;
				case RewardItemType.Title:
					Title_InitializeGetItemWindow(gameObject, item, item_id, tex_id, partnerData, sprite, image, message);
					break;
				case RewardItemType.MusicNew:
					MusicNew_InitializeGetItemWindow(gameObject, item, item_id, tex_id, partnerData, tex, sprite, image, message, isViewDetail);
					break;
				case RewardItemType.Ticket:
					Ticket_InitializeGetItemWindow(gameObject, item_id, tex_id, partnerData, sprite, image, message);
					break;
				}
				CollectionInfoType collectionInfoType = (isViewDetail ? CollectionInfoType.StampItem : CollectionInfoType.CollectionGet);
				RewardDetail component = gameObject.GetComponent<RewardDetail>();
				if (component != null)
				{
					component.Initialize(collectionInfoType);
				}
			}
		}

		public bool InitializeSelectStampCard()
		{
			if (_nSelectCardCount > 0)
			{
				_nullListCard.Clear();
				_objListCard.Clear();
				_animListCard.Clear();
				_objColorIDListCard.Clear();
				_animListCardNewIcon.Clear();
				_valueListCardPosX.Clear();
				_valueListCardScaleXY.Clear();
				_selectableBonusItemIDList.Clear();
				_selectableStampInfoList.Clear();
				_loginBonusItemIDList.Clear();
				_isExistGroup1 = false;
				_startGroup1 = -1;
				_endGroup1 = -1;
				_isExistGroup2 = false;
				_startGroup2 = -1;
				_endGroup2 = -1;
				_isExistGroup3 = false;
				_isOneGroup = false;
				_previousID = -1;
				_previousBonusItemID = -1;
				_previousBonusItemRefID = -1;
			}
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
			_isEntry = userData.IsEntry;
			_isGuest = userData.IsGuest();
			_currentBonusItemRefID = 0;
			_currentStampNum = 0;
			_currentStampMax = _stampMaxSize;
			GameObject gameObject = null;
			gameObject = _masterNullCard.gameObject.transform.parent.gameObject.gameObject.transform.parent.gameObject;
			if (gameObject.transform.parent.transform.childCount >= 3)
			{
				gameObject.transform.parent.transform.GetChild(2).gameObject.SetActive(value: false);
			}
			_bonusStampKindInfo.SetActive(value: false);
			GameObject masterGetWindowLoginBonus = _masterGetWindowLoginBonus;
			masterGetWindowLoginBonus.SetActive(value: false);
			PlayableDirector component = masterGetWindowLoginBonus.GetComponent<PlayableDirector>();
			if (component != null)
			{
				component.Stop();
			}
			if (!_isEntry || _isGuest)
			{
				for (int i = 0; i < gameObject.transform.childCount; i++)
				{
					gameObject.transform.GetChild(i).gameObject.SetActive(value: false);
				}
				_state = MonitorState.End;
				return true;
			}
			int num = -1;
			List<int> list = new List<int>();
			num = -1;
			int num2 = -1;
			_ = Singleton<DataManager>.Instance.GetLoginBonuses().Count;
			long num3 = 0L;
			foreach (KeyValuePair<int, LoginBonusData> loginBonuse in Singleton<DataManager>.Instance.GetLoginBonuses())
			{
				if (loginBonuse.Value.GetID() > 0 && Singleton<EventManager>.Instance.IsOpenEvent(loginBonuse.Value.OpenEventId.id))
				{
					long eventStartUnixTime = Singleton<EventManager>.Instance.GetEventStartUnixTime(loginBonuse.Value.OpenEventId.id);
					if (num3 < eventStartUnixTime)
					{
						num3 = eventStartUnixTime;
					}
				}
				if (loginBonuse.Value.priority > num2)
				{
					num2 = loginBonuse.Value.priority;
				}
			}
			if (num3 > 0 && TimeManager.GetUnixTime(userData.Is2ndPlayUser() ? "1900/01/01" : userData.Detail.PreLastLoginDate) < num3)
			{
				_isNewLoginBonus = true;
			}
			if (num2 != -1)
			{
				for (int j = 0; j <= num2; j++)
				{
					foreach (KeyValuePair<int, LoginBonusData> loginBonuse2 in Singleton<DataManager>.Instance.GetLoginBonuses())
					{
						if (loginBonuse2.Value.priority == j)
						{
							int num4 = -1;
							int num5 = -1;
							num4 = loginBonuse2.Value.OpenEventId.id;
							num5 = loginBonuse2.Value.GetID();
							if (num5 > 0 && Singleton<EventManager>.Instance.IsOpenEvent(num4))
							{
								list.Add(num5);
							}
						}
					}
				}
			}
			int num6 = -1;
			for (int k = 0; k < list.Count; k++)
			{
				int num7 = list[k];
				LoginBonusData loginBonus = Singleton<DataManager>.Instance.GetLoginBonus(num7);
				if (loginBonus == null || loginBonus.IsRepeatGet || loginBonus.BonusType != 0)
				{
					continue;
				}
				if (loginBonus.IsCollabo)
				{
					_loginBonusItemIDList.Insert(0, num7);
					long unixTime = TimeManager.GetUnixTime(userData.Is2ndPlayUser() ? "1900/01/01" : userData.Detail.PreLastLoginDate);
					long eventStartUnixTime2 = Singleton<EventManager>.Instance.GetEventStartUnixTime(loginBonus.OpenEventId.id);
					if (unixTime < eventStartUnixTime2)
					{
						num6 = loginBonus.name.id;
					}
				}
				else
				{
					_loginBonusItemIDList.Add(num7);
				}
			}
			int count = _loginBonusItemIDList.Count;
			for (int l = 0; l < list.Count; l++)
			{
				int num8 = list[l];
				LoginBonusData loginBonus2 = Singleton<DataManager>.Instance.GetLoginBonus(num8);
				if (loginBonus2 != null && !loginBonus2.IsRepeatGet && loginBonus2.BonusType != 0)
				{
					if (loginBonus2.IsCollabo)
					{
						_loginBonusItemIDList.Insert(count, num8);
					}
					else
					{
						_loginBonusItemIDList.Add(num8);
					}
				}
			}
			for (int m = 0; m < list.Count; m++)
			{
				int num9 = list[m];
				LoginBonusData loginBonus3 = Singleton<DataManager>.Instance.GetLoginBonus(num9);
				if (loginBonus3 != null && loginBonus3.IsRepeatGet && loginBonus3.BonusType != 0)
				{
					_loginBonusItemIDList.Add(num9);
				}
			}
			int num10 = 0;
			int num11 = 0;
			int num12 = 0;
			num = -1;
			bool flag = true;
			for (int num13 = 0; num13 < userData.LoginBonusList.Count; num13++)
			{
				bool flag2 = false;
				UserLoginBonus userLoginBonus = userData.LoginBonusList[num13];
				if (userLoginBonus.IsCurrent)
				{
					flag = false;
				}
				if (userLoginBonus == null || userLoginBonus.IsComplete || !userLoginBonus.IsCurrent)
				{
					continue;
				}
				num = num13;
				if (num == -1)
				{
					continue;
				}
				int num14 = 0;
				num14 = userLoginBonus.ID;
				int num15 = 10;
				for (int num16 = 0; num16 < _loginBonusItemIDList.Count; num16++)
				{
					int bonus_item_ref_id = num16;
					LoginBonusData partnerData = GetPartnerData(bonus_item_ref_id);
					if (partnerData != null && partnerData.GetID() == num14)
					{
						num15 = partnerData.maxPoint;
						if (partnerData.IsRepeatGet)
						{
							num = num16;
							flag2 = true;
							break;
						}
						if (userLoginBonus.Point < num15)
						{
							num = num16;
							flag2 = true;
							break;
						}
					}
				}
				if (flag2)
				{
					break;
				}
				num = -1;
				userLoginBonus.IsCurrent = false;
				_isInvalidPreSelectLoginBonus = true;
			}
			if (flag)
			{
				_isInvalidPreSelectLoginBonus = true;
			}
			if (num != -1)
			{
				int previousBonusItemID = _loginBonusItemIDList[num];
				_previousBonusItemID = previousBonusItemID;
			}
			num = -1;
			_isSetCurrentCard = false;
			for (int num17 = 0; num17 < _loginBonusItemIDList.Count; num17++)
			{
				int id = _loginBonusItemIDList[num17];
				num = -1;
				LoginBonusData loginBonus4 = Singleton<DataManager>.Instance.GetLoginBonus(id);
				if (loginBonus4 == null || loginBonus4.IsRepeatGet || loginBonus4.BonusType != 0)
				{
					continue;
				}
				int num18 = 0;
				num18 = loginBonus4.GetID();
				for (int num19 = 0; num19 < userData.LoginBonusList.Count; num19++)
				{
					UserLoginBonus userLoginBonus2 = userData.LoginBonusList[num19];
					if (userLoginBonus2 != null && userLoginBonus2.IsComplete && userLoginBonus2.ID == num18)
					{
						num = num17;
						break;
					}
				}
				if (num == -1)
				{
					_selectableBonusItemIDList.Add(num17);
					num10++;
				}
			}
			if (num10 > 0)
			{
				_isExistGroup1 = true;
				_startGroup1 = 0;
				_endGroup1 = _startGroup1 + (num10 - 1);
			}
			for (int num20 = 0; num20 < _loginBonusItemIDList.Count; num20++)
			{
				int id2 = _loginBonusItemIDList[num20];
				num = -1;
				LoginBonusData loginBonus5 = Singleton<DataManager>.Instance.GetLoginBonus(id2);
				if (loginBonus5 == null || loginBonus5.IsRepeatGet || loginBonus5.BonusType == RewardItemType.Partner)
				{
					continue;
				}
				int num21 = 0;
				num21 = loginBonus5.GetID();
				for (int num22 = 0; num22 < userData.LoginBonusList.Count; num22++)
				{
					UserLoginBonus userLoginBonus3 = userData.LoginBonusList[num22];
					if (userLoginBonus3 != null && userLoginBonus3.IsComplete && userLoginBonus3.ID == num21)
					{
						num = num20;
						break;
					}
				}
				if (num == -1)
				{
					_selectableBonusItemIDList.Add(num20);
					num11++;
				}
			}
			if (num11 > 0)
			{
				_isExistGroup2 = true;
				if (_isExistGroup1)
				{
					_startGroup2 = _endGroup1 + 1;
					_endGroup2 = _startGroup2 + (num11 - 1);
				}
				else
				{
					_startGroup2 = 0;
					_endGroup2 = _startGroup2 + (num11 - 1);
				}
			}
			if (!_isExistGroup1 && !_isExistGroup2)
			{
				for (int num23 = 0; num23 < _loginBonusItemIDList.Count; num23++)
				{
					int id3 = _loginBonusItemIDList[num23];
					num = -1;
					LoginBonusData loginBonus6 = Singleton<DataManager>.Instance.GetLoginBonus(id3);
					if (loginBonus6 == null || !loginBonus6.IsRepeatGet || loginBonus6.BonusType == RewardItemType.Partner)
					{
						continue;
					}
					int num24 = 0;
					num24 = loginBonus6.GetID();
					for (int num25 = 0; num25 < userData.LoginBonusList.Count; num25++)
					{
						UserLoginBonus userLoginBonus4 = userData.LoginBonusList[num25];
						if (userLoginBonus4 != null && userLoginBonus4.IsComplete && userLoginBonus4.ID == num24)
						{
							num = num23;
							break;
						}
					}
					if (num == -1)
					{
						_selectableBonusItemIDList.Add(num23);
						num12++;
					}
				}
			}
			if (num12 > 0)
			{
				_isExistGroup3 = true;
			}
			if (num6 != -1)
			{
				for (int num26 = 0; num26 < _loginBonusItemIDList.Count; num26++)
				{
					if (_loginBonusItemIDList[num26] == num6)
					{
						_previousBonusItemID = _loginBonusItemIDList[num26];
					}
				}
				for (int num27 = 0; num27 < userData.LoginBonusList.Count; num27++)
				{
					UserLoginBonus userLoginBonus5 = userData.LoginBonusList[num27];
					userLoginBonus5.IsCurrent = userLoginBonus5.ID == _previousBonusItemID;
				}
			}
			_isOneGroup = false;
			_isTicketNumOver = false;
			_getStampRate = 1;
			_addStampValue = 0;
			_currentStampNum = 0;
			_currentStampMax = _stampMaxSize;
			if (_previousBonusItemID != -1)
			{
				int bonus_item_ref_id2 = _loginBonusItemIDList.FindIndex((int n) => n == _previousBonusItemID);
				int selectableBonusItemRefID = GetSelectableBonusItemRefID(bonus_item_ref_id2);
				if (selectableBonusItemRefID == -1)
				{
					num = -1;
					LoginBonusData loginBonus7 = Singleton<DataManager>.Instance.GetLoginBonus(_previousBonusItemID);
					int num28 = 0;
					if (loginBonus7 != null)
					{
						_ = loginBonus7.IsRepeatGet;
						num28 = loginBonus7.GetID();
					}
					for (int num29 = 0; num29 < userData.LoginBonusList.Count; num29++)
					{
						UserLoginBonus userLoginBonus6 = userData.LoginBonusList[num29];
						if (num28 == userLoginBonus6.ID)
						{
							num = num29;
							break;
						}
					}
					if (num != -1)
					{
						userData.LoginBonusList[num].IsCurrent = false;
					}
					_previousID = -1;
					_previousBonusItemID = -1;
				}
				else
				{
					_previousID = selectableBonusItemRefID;
					_previousBonusItemRefID = _selectableBonusItemIDList[selectableBonusItemRefID];
				}
			}
			if (_selectableBonusItemIDList.Count == 0)
			{
				_currentBonusItemRefID = 0;
				_isEnableLoginBonus = false;
			}
			else
			{
				_currentBonusItemRefID = _selectableBonusItemIDList[0];
				if (_previousBonusItemRefID == -1)
				{
					if (_isExistGroup2)
					{
						_currentID = _startGroup2;
						_currentBonusItemRefID = _selectableBonusItemIDList[_startGroup2];
						_previousGroupID = GroupState.Group2;
						_currentGroupID = GroupState.Group2;
					}
					else if (_isExistGroup1)
					{
						_currentID = _startGroup1;
						_currentBonusItemRefID = _selectableBonusItemIDList[_startGroup1];
						_previousGroupID = GroupState.Group1;
						_currentGroupID = GroupState.Group1;
					}
					else
					{
						_currentBonusItemRefID = _selectableBonusItemIDList[0];
						_previousGroupID = GroupState.Group3;
						_currentGroupID = GroupState.Group3;
					}
				}
				else
				{
					_currentID = _previousID;
					_currentBonusItemRefID = _previousBonusItemRefID;
					if (_isExistGroup1 && _isExistGroup2)
					{
						if (_currentID >= _startGroup1 && _currentID <= _endGroup1)
						{
							_previousGroupID = GroupState.Group1;
							_currentGroupID = GroupState.Group1;
						}
						else if (_currentID >= _startGroup2 && _currentID <= _endGroup2)
						{
							_previousGroupID = GroupState.Group2;
							_currentGroupID = GroupState.Group2;
						}
					}
				}
				_isEnableLoginBonus = true;
				_isOneGroup = (_isExistGroup1 && !_isExistGroup2 && !_isExistGroup3) || (!_isExistGroup1 && _isExistGroup2 && !_isExistGroup3) || (!_isExistGroup1 && !_isExistGroup2 && _isExistGroup3);
				if (_isOneGroup && _selectableBonusItemIDList.Count <= 2)
				{
					int num30 = 0;
					switch (_selectableBonusItemIDList.Count)
					{
					case 2:
						num30 = _selectableBonusItemIDList[0];
						_selectableBonusItemIDList.Add(num30);
						num30 = _selectableBonusItemIDList[1];
						_selectableBonusItemIDList.Add(num30);
						break;
					case 1:
						num30 = _selectableBonusItemIDList[0];
						_selectableBonusItemIDList.Add(num30);
						_selectableBonusItemIDList.Add(num30);
						_isLastOne = true;
						break;
					}
				}
			}
			for (int num31 = 0; num31 < _selectableBonusItemIDList.Count; num31++)
			{
				int id4 = _loginBonusItemIDList[_selectableBonusItemIDList[num31]];
				num = -1;
				LoginBonusData loginBonus8 = Singleton<DataManager>.Instance.GetLoginBonus(id4);
				if (loginBonus8 == null)
				{
					continue;
				}
				for (int num32 = 0; num32 < userData.LoginBonusList.Count; num32++)
				{
					UserLoginBonus userLoginBonus7 = userData.LoginBonusList[num32];
					if (userLoginBonus7 != null && userLoginBonus7.ID == loginBonus8.GetID())
					{
						num = num32;
						break;
					}
				}
				StampInfo stampInfo = new StampInfo();
				stampInfo.max = 10;
				stampInfo.max = loginBonus8.maxPoint;
				bool flag3 = false;
				flag3 = loginBonus8.IsRepeatGet;
				if (num != -1)
				{
					if (flag3)
					{
						stampInfo.current = (int)userData.LoginBonusList[num].Point % stampInfo.max;
					}
					else
					{
						stampInfo.current = (int)userData.LoginBonusList[num].Point;
						if (stampInfo.current >= stampInfo.max)
						{
							stampInfo.current = stampInfo.max - 1;
						}
					}
				}
				else
				{
					stampInfo.current = 0;
				}
				stampInfo.isNew = false;
				if (Singleton<EventManager>.Instance.IsNewEvent(loginBonus8.OpenEventId.id))
				{
					_ = loginBonus8.OpenEventId.id;
					stampInfo.isNew = true;
				}
				_selectableStampInfoList.Add(stampInfo);
			}
			bool flag4 = false;
			if (_isEnableLoginBonus && (_isMajorVersionUp || userData.UserType == UserData.UserIDType.InheritFromFiNALE || userData.UserType == UserData.UserIDType.New) && num6 < 0)
			{
				flag4 = true;
				if (_isExistGroup2)
				{
					_currentID = _startGroup2;
					_currentBonusItemRefID = _selectableBonusItemIDList[_startGroup2];
					_previousGroupID = GroupState.Group2;
					_currentGroupID = GroupState.Group2;
				}
			}
			UserDetail detail = Singleton<UserDataManager>.Instance.GetUserData(base.MonitorIndex).Detail;
			if ((detail.FirstPlayOnDay || flag4) && !userData.IsNewUser())
			{
				_isEnableLoginBonus = true;
				if (!_isGetStampTotalNum)
				{
					_nGetStampTotalNum = 1;
					_GetStampType = GetStampType.OneEntry1Get;
					if (_isEntryNum >= 2 && detail.FirstPairPlayOnDay)
					{
						_nGetStampTotalNum = 2;
						_GetStampType = GetStampType.BothEntry2Get;
					}
					_isGetStampTotalNum = true;
				}
			}
			else
			{
				_isEnableLoginBonus = false;
				if (detail.FirstPairPlayOnDay && !userData.IsNewUser())
				{
					_isEnableLoginBonus = true;
					if (!_isGetStampTotalNum)
					{
						_nGetStampTotalNum = 1;
						_GetStampType = GetStampType.BothEntry1Get;
						_isGetStampTotalNum = true;
					}
				}
			}
			if (!_isEnableLoginBonus)
			{
				gameObject = _masterNullCard.gameObject.transform.parent.gameObject.gameObject.transform.parent.gameObject;
				for (int num33 = 0; num33 < gameObject.transform.childCount; num33++)
				{
					gameObject.transform.GetChild(num33).gameObject.SetActive(value: false);
				}
				_state = MonitorState.End;
				return true;
			}
			_EquippedPartnerVoiceID = userData.Detail.EquipPartnerID;
			if (!Singleton<UserDataManager>.Instance.GetUserData(_monitorID).Detail.ContentBit.IsFlagOn(ContentBitID.FirstLoginBonus))
			{
				_isInvisibleButtonDispInfoWindow = true;
			}
			_buttonController.Initialize(_monitorID);
			_isEnableOK = false;
			_isCheckOK = false;
			_isOK = false;
			if (!_isSetCurrentCard)
			{
				_buttonController.SetVisibleImmediate(false, default(int));
				_buttonController.SetVisibleImmediate(false, 1);
				_buttonController.SetVisibleImmediate(false, 2);
				_buttonController.ChangeCategoryButtonType(_currentGroupID, isFlip: false);
				_buttonController.SetVisible(false, 3);
				_buttonController.SetVisible(false, 4);
				_isCheckLR = false;
				_isRight = false;
				_isLeft = false;
				_isCheckCategory = false;
				_isCategory = false;
				_isCheckBack = false;
				_isBack = false;
			}
			else
			{
				_buttonController.SetVisibleImmediate(false, default(int));
				_buttonController.SetVisibleImmediate(false, 1);
				_buttonController.SetVisibleImmediate(false, 2);
				_buttonController.SetVisible(false, 3);
				_buttonController.SetVisible(false, 4);
				_isCheckLR = false;
				_isRight = false;
				_isLeft = false;
				_isCheckCategory = false;
				_isCategory = false;
				_isCheckBack = false;
				_isBack = false;
			}
			_cardSelectObj.gameObject.SetActive(value: false);
			_prefabCard = Resources.Load<GameObject>("Process/LoginBonus/Prefabs/UI_Stampcard");
			_prefabSeparater = Resources.Load<GameObject>("Process/LoginBonus/Prefabs/UI_StampSeparater");
			if (!_isSetCurrentCard)
			{
				_masterNullCard.transform.GetChild(0).gameObject.SetActive(value: false);
				for (int num34 = 0; num34 < _dispCardMax; num34++)
				{
					this.m.SetEmptyWithPrefab(_masterNullCard.transform, _nullListCard, _objListCard, _prefabCard);
					_objListCard[num34].transform.GetChild(0).gameObject.SetActive(value: true);
					_animListCard.Add(_objListCard[num34].GetComponent<Animator>());
					_nullListCard[num34].transform.localPosition = new Vector3(_cardPosX[num34], 0f, 0f);
					_objListCard[num34].transform.localScale = new Vector3(_cardScaleXY[num34], _cardScaleXY[num34], 1f);
					UpdateStampCardZoomIcon(num34);
					GameObject gameObject2 = _objListCard[num34].transform.GetChild(0).GetChild(3).GetChild(1)
						.GetChild(0)
						.gameObject;
					_animListCardNewIcon.Add(gameObject2.GetComponent<Animator>());
					GameObject obj = _objListCard[num34].transform.GetChild(0).gameObject;
					obj.transform.GetChild(2).gameObject.transform.GetChild(3).gameObject.SetActive(value: false);
					obj.transform.GetChild(1).gameObject.transform.GetChild(0).gameObject.SetActive(value: false);
					GameObject gameObject3 = UnityEngine.Object.Instantiate(_prefabSeparater);
					gameObject3.transform.SetParent(_nullListCard[num34].transform);
					gameObject3.transform.localPosition = Vector3.zero;
					gameObject3.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
					gameObject3.transform.localScale = Vector3.one;
					this.m.SetActiveChildren(gameObject3.transform.GetChild(0).gameObject, active: false);
					this.m.SetActiveChildren(gameObject3, active: true);
					gameObject3.SetActive(value: true);
				}
				int num35 = 0;
				if (_currentBonusItemRefID != -1 && _currentID <= _selectableBonusItemIDList.Count - 1)
				{
					int bonus_item_ref_id3 = _selectableBonusItemIDList[_currentID];
					num35 = GetSelectableBonusItemRefID(bonus_item_ref_id3);
				}
				int num36 = (_dispCardMax - 1) / 2;
				int num37 = num35 - num36;
				for (int num38 = 0; num38 < _dispCardMax; num38++)
				{
					Animator anim = _animListCard[num38];
					int num39 = 0;
					int ref_id = num37 + num38;
					num39 = ConvertCardIndexToSelectableBonusItemRefID(ref_id);
					_objColorIDListCard.Add(num39);
					SetLayerColorAnim(anim, num39, "Loop_Clause", 1f);
					SetStampInfo(_objListCard[num38], num39);
				}
				for (int num40 = 0; num40 < _dispCardMax; num40++)
				{
					CommonValue item = new CommonValue();
					_valueListCardPosX.Add(item);
				}
				for (int num41 = 0; num41 < _dispCardMax; num41++)
				{
					CommonValue item2 = new CommonValue();
					_valueListCardScaleXY.Add(item2);
					UpdateStampCardZoomIcon(num41);
				}
				gameObject = _masterNullCard.gameObject.transform.parent.gameObject.gameObject.transform.parent.gameObject;
				_cardSelectObj.gameObject.SetActive(value: true);
				_cardSelectObj.SetActiveStampTextObj(isActive: false);
				_cardSelectObj.SetActiveCharaSelectObj(isActive: false);
				SetCenterBounsItemMessageText();
				if (_isLastOne)
				{
					int num42 = num36;
					for (int num43 = 0; num43 < _dispCardMax; num43++)
					{
						if (num43 != num42)
						{
							_objListCard[num43].SetActive(value: false);
						}
					}
				}
				_selectorBG.SetActive(value: true);
				GameObject obj2 = _selectorBG.transform.GetChild(1).GetChild(0).gameObject;
				obj2.transform.GetChild(3).GetChild(0).gameObject.SetActive(value: false);
				obj2.transform.GetChild(4).gameObject.SetActive(value: false);
				if (_isExistGroup1 && _isExistGroup2)
				{
					int index = num36;
					int num44 = _objColorIDListCard[index];
					if (num44 <= 0)
					{
						num44 = 0;
					}
					num35 = GetSelectableBonusItemRefID(num44);
					SetSeparater(num35);
				}
				_previousGroupID = _currentGroupID;
			}
			else
			{
				gameObject.transform.GetChild(0).gameObject.SetActive(value: false);
				_cardSelectObj.SetActiveStampTextObj(isActive: false);
				_cardSelectObj.SetActiveCharaSelectObj(isActive: false);
				_selectorBG.SetActive(value: false);
				for (int num45 = 0; num45 < _masterNullCard.transform.childCount; num45++)
				{
					_masterNullCard.transform.GetChild(num45).gameObject.SetActive(value: false);
				}
			}
			_changePartnerDialog.SetActive(value: false);
			_ticketOverInfo.SetActive(value: false);
			_ticketOverInfo.transform.parent.gameObject.SetActive(value: false);
			_isDispInfoWindow = false;
			_isChangeSibling = false;
			_info_state = InfoWindowState.None;
			_info_timer = 0u;
			_info_count = 0u;
			_dialog_state = InfoDialogState.None;
			_count = 0u;
			_state = MonitorState.None;
			return false;
		}

		public override void Initialize(int monIndex, bool active)
		{
			_monitorID = monIndex;
			base.Initialize(_monitorID, active);
			_nGetStampNum = 0;
			_nSetStampNum = 0;
			_nSelectCardCount = 0;
			_isCarryOver = false;
			_isStayTimer = false;
			_isCallHideTimer = false;
			_isCallRestartTimer = false;
			if (!InitializeSelectStampCard())
			{
				_nGetStampNum = _nGetStampTotalNum;
				if (IsSkipSelectStampCard())
				{
					LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
					int voiceID = 1;
					if (partnerData != null)
					{
						voiceID = partnerData.PartnerId.id;
					}
					SoundManager.SetPartnerVoiceCue(_monitorID, voiceID);
					_selectorBG.GetComponent<Animator>().Play("Out", 0, 0f);
					SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000250, _monitorID);
					_cardSelectObj.gameObject.SetActive(value: true);
					_cardSelectObj.SetActiveStampTextObj(isActive: false);
					_cardSelectObj.SetActiveCharaSelectObj(isActive: true);
					_isEnableTimer = false;
					_isTimerVisible = false;
					_isStayTimer = true;
					_isCallHideTimer = true;
					_isDecidedOK = true;
				}
			}
			_nSelectCardCount++;
		}

		public void SyncNewIconViewUpdate(float add)
		{
			syncTime += add / 1000f;
			for (int i = 0; i < _animListCardNewIcon.Count; i++)
			{
				_animListCardNewIcon[i].SetFloat(Sync, syncTime);
			}
			if (1f < syncTime)
			{
				syncTime = 0f;
			}
		}

		private void SelectCardFadeIn_Update()
		{
			SetCenterBounsItemMessageText();
			if (_isLastOne && !_isExistGroup1 && !_isExistGroup2 && _isExistGroup3)
			{
				for (int i = 0; i < _dispCardMax; i++)
				{
					UpdateStampCardZoomIcon(_objListCard[i], isActive: false);
				}
			}
			_bonusStampKindInfo.SetActive(value: false);
			_selectorBG.GetComponent<Animator>().Play("In", 0, 0f);
			_timer = 0;
			_state = MonitorState.SelectCardFadeInJudge;
		}

		private void SelectCardFadeInJudge_Update()
		{
			if (!Singleton<UserDataManager>.Instance.GetUserData(_monitorID).Detail.ContentBit.IsFlagOn(ContentBitID.FirstLoginBonus))
			{
				_isDispInfoWindow = true;
				_info_state = InfoWindowState.None;
				_info_timer = 0u;
				_state = MonitorState.SelectCardFadeInJudgeWait;
			}
			else
			{
				_state = MonitorState.SelectCardFadeInWait;
			}
		}

		private void SelectCardFadeInJudgeWait_Update()
		{
			if (!_isDispInfoWindow)
			{
				_state = MonitorState.SelectCardFadeInWait;
			}
			else if (_isInfoWindowVoice && !_isCallVoice)
			{
				_isCallVoice = true;
				SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000228, _monitorID);
			}
		}

		private void SelectCardWaitInit_Update()
		{
			if (!IsSequenceWait())
			{
				if (!_isSetCurrentCard && !_isLastOne)
				{
					_isCheckLR = true;
					_buttonController.SetVisibleImmediate(true, 1);
					_buttonController.SetVisibleImmediate(true, 2);
				}
				if (_isLastOne && !_isExistGroup1 && !_isExistGroup2 && _isExistGroup3)
				{
					_isLastOneSkipOK = true;
				}
				else
				{
					LRStart();
					OKStart();
				}
				CategoryStart();
				_state = MonitorState.SelectCardWait;
			}
		}

		private void SelectCardWait_Update()
		{
			if (_isOK || _isTimeUp || _isLastOneSkipOK)
			{
				_isDecidedOK = true;
				int index = (_dispCardMax - 1) / 2;
				_currentBonusItemRefID = _objColorIDListCard[index];
				if (_currentBonusItemRefID <= 0)
				{
					_currentBonusItemRefID = 0;
				}
				int num = (_currentID = GetSelectableBonusItemRefID(_currentBonusItemRefID));
				if (num != -1)
				{
					_currentStampNum = _selectableStampInfoList[num].current;
					_currentStampMax = _selectableStampInfoList[num].max;
					if (_currentStampMax > _stampMaxSize)
					{
						_currentStampMax = _stampMaxSize;
					}
				}
				_buttonController.SetVisibleImmediate(false, 1);
				_buttonController.SetVisibleImmediate(false, 2);
				_isCheckLR = false;
				_isRight = false;
				_isLeft = false;
				_isCheckOK = false;
				_isCategory = false;
				_timer = 60;
				ResetOKStart();
				ResetCategoryStart();
				_state = MonitorState.SelectCardDecideInit;
				LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
				int voiceID = 1;
				if (partnerData != null)
				{
					voiceID = partnerData.PartnerId.id;
				}
				SoundManager.SetPartnerVoiceCue(_monitorID, voiceID);
				_isStayTimer = false;
				_isCallHideTimer = false;
				if (_currentStampNum + _nGetStampNum <= _currentStampMax || _isLastOneSkipOK)
				{
					return;
				}
				if (_isExistGroup1 && _isExistGroup2)
				{
					_isStayTimer = true;
					_isCallHideTimer = true;
				}
				else if (_isExistGroup1 && !_isExistGroup2)
				{
					if (_startGroup1 != _endGroup1)
					{
						_isStayTimer = true;
						_isCallHideTimer = true;
					}
				}
				else if (!_isExistGroup1 && _isExistGroup2 && _startGroup2 != _endGroup2)
				{
					_isStayTimer = true;
					_isCallHideTimer = true;
				}
				return;
			}
			if (_isCategory)
			{
				_state = MonitorState.SelectCardChangeCategoryJudge;
				return;
			}
			if (InputManager.GetTouchPanelAreaDown(monitorIndex, InputManager.TouchPanelArea.B7))
			{
				int index2 = (_dispCardMax - 1) / 2;
				UI_StampCardObject component = _objListCard[index2].GetComponent<UI_StampCardObject>();
				if (component != null)
				{
					component.Play(Animator.StringToHash("Pressed"));
				}
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, monitorIndex);
				_state = MonitorState.SelectCardDetailInit;
				return;
			}
			float cardMoveTime = _cardMoveTime;
			if (_isRight)
			{
				for (int i = 0; i < _dispCardMax; i++)
				{
					CommonValue commonValue = _valueListCardPosX[i];
					CommonValue commonValue2 = _valueListCardScaleXY[i];
					commonValue.start = _cardPosX[i];
					commonValue.current = _cardPosX[i];
					commonValue2.start = _cardScaleXY[i];
					commonValue2.current = _cardScaleXY[i];
					if (i == 0)
					{
						commonValue.end = _cardPosX[i];
						commonValue2.end = _cardScaleXY[i];
					}
					else
					{
						commonValue.end = _cardPosX[i - 1];
						commonValue2.end = _cardScaleXY[i - 1];
					}
					commonValue.diff = (commonValue.end - commonValue.start) / cardMoveTime;
					commonValue2.diff = (commonValue2.end - commonValue2.start) / cardMoveTime;
					_cardPosEnd = 0;
				}
				_state = MonitorState.SelectCardMoveRight;
			}
			else if (_isLeft)
			{
				for (int j = 0; j < _dispCardMax; j++)
				{
					CommonValue commonValue3 = _valueListCardPosX[j];
					CommonValue commonValue4 = _valueListCardScaleXY[j];
					commonValue3.start = _cardPosX[j];
					commonValue3.current = _cardPosX[j];
					commonValue4.start = _cardScaleXY[j];
					commonValue4.current = _cardScaleXY[j];
					if (j == _dispCardMax - 1)
					{
						commonValue3.end = _cardPosX[j];
						commonValue4.end = _cardScaleXY[j];
					}
					else
					{
						commonValue3.end = _cardPosX[j + 1];
						commonValue4.end = _cardScaleXY[j + 1];
					}
					commonValue3.diff = (commonValue3.end - commonValue3.start) / cardMoveTime;
					commonValue4.diff = (commonValue4.end - commonValue4.start) / cardMoveTime;
					_cardPosEnd = 0;
				}
				_state = MonitorState.SelectCardMoveLeft;
			}
			if (_isRight || _isLeft)
			{
				_cardSelectObj.gameObject.SetActive(value: true);
				_cardSelectObj.SetActiveStampTextObj(isActive: false);
				_cardSelectObj.SetActiveCharaSelectObj(isActive: true);
				_cardSelectObj.PlayCharaSelectAnim("Out", 0, 0f);
			}
		}

		private void SelectCardChangeCategoryJudge_Update()
		{
			int num = 0;
			switch (_currentGroupID)
			{
			case GroupState.Group1:
				if (_isExistGroup2)
				{
					_nextLayerColorID = _selectableBonusItemIDList[_startGroup2];
					_nextGroupID = GroupState.Group2;
					num = _currentID;
					_currentBonusItemRefID = _selectableBonusItemIDList[num];
					_nCategoryMoveCount = num - _startGroup1 + (_endGroup2 - _startGroup2 + 1);
					_isCategoryLeft = true;
				}
				break;
			case GroupState.Group2:
				if (_isExistGroup1)
				{
					_nextLayerColorID = _selectableBonusItemIDList[_startGroup1];
					_nextGroupID = GroupState.Group1;
					num = _currentID;
					_currentBonusItemRefID = _selectableBonusItemIDList[num];
					_nCategoryMoveCount = _endGroup2 - num + 1;
					_isCategoryRight = true;
				}
				break;
			}
			_categoryMoveTime = 9f;
			if (_nCategoryMoveCount <= 1)
			{
				_categoryMoveTime = 6f;
			}
			_state = MonitorState.SelectCardChangeCategoryInit;
		}

		private void SelectCardChangeCategoryInit_Update()
		{
			float categoryMoveTime = _categoryMoveTime;
			if (_isCategoryRight)
			{
				for (int i = 0; i < _dispCardMax; i++)
				{
					CommonValue commonValue = _valueListCardPosX[i];
					CommonValue commonValue2 = _valueListCardScaleXY[i];
					commonValue.start = _cardPosX[i];
					commonValue.current = _cardPosX[i];
					commonValue2.start = _cardScaleXY[i];
					commonValue2.current = _cardScaleXY[i];
					if (i == 0)
					{
						commonValue.end = _cardPosX[i];
						commonValue2.end = _cardScaleXY[i];
					}
					else
					{
						commonValue.end = _cardPosX[i - 1];
						commonValue2.end = _cardScaleXY[i - 1];
					}
					commonValue.diff = (commonValue.end - commonValue.start) / categoryMoveTime;
					commonValue2.diff = (commonValue2.end - commonValue2.start) / categoryMoveTime;
					_cardPosEnd = 0;
				}
				CommonValue valueCardCenterPosX = _valueCardCenterPosX;
				valueCardCenterPosX.start = 0f;
				valueCardCenterPosX.current = 0f;
				valueCardCenterPosX.end = -440f;
				valueCardCenterPosX.diff = (valueCardCenterPosX.end - valueCardCenterPosX.start) / categoryMoveTime;
				_cardCenterPosEnd = 0;
			}
			else if (_isCategoryLeft)
			{
				for (int j = 0; j < _dispCardMax; j++)
				{
					CommonValue commonValue3 = _valueListCardPosX[j];
					CommonValue commonValue4 = _valueListCardScaleXY[j];
					commonValue3.start = _cardPosX[j];
					commonValue3.current = _cardPosX[j];
					commonValue4.start = _cardScaleXY[j];
					commonValue4.current = _cardScaleXY[j];
					if (j == _dispCardMax - 1)
					{
						commonValue3.end = _cardPosX[j];
						commonValue4.end = _cardScaleXY[j];
					}
					else
					{
						commonValue3.end = _cardPosX[j + 1];
						commonValue4.end = _cardScaleXY[j + 1];
					}
					commonValue3.diff = (commonValue3.end - commonValue3.start) / categoryMoveTime;
					commonValue4.diff = (commonValue4.end - commonValue4.start) / categoryMoveTime;
					_cardPosEnd = 0;
				}
				CommonValue valueCardCenterPosX2 = _valueCardCenterPosX;
				valueCardCenterPosX2.start = 0f;
				valueCardCenterPosX2.current = 0f;
				valueCardCenterPosX2.end = 440f;
				valueCardCenterPosX2.diff = (valueCardCenterPosX2.end - valueCardCenterPosX2.start) / categoryMoveTime;
				_cardCenterPosEnd = 0;
			}
			if (_isCategoryRight || _isCategoryLeft)
			{
				_cardSelectObj.gameObject.SetActive(value: true);
				_cardSelectObj.SetActiveStampTextObj(isActive: false);
				_cardSelectObj.SetActiveCharaSelectObj(isActive: true);
				_cardSelectObj.PlayCharaSelectAnim("Out", 0, 0f);
			}
			_state = MonitorState.SelectCardChangeCategoryWait;
		}

		private void SelectCardChangeCategoryWait_Update()
		{
			if (_currentBonusItemRefID != _nextLayerColorID || _nCategoryMoveCount > 0)
			{
				int num = 1;
				if (_nCategoryMoveCount >= 4)
				{
					num = 4;
				}
				else if (_nCategoryMoveCount >= 3)
				{
					num = 3;
				}
				else if (_nCategoryMoveCount >= 2)
				{
					num = 2;
				}
				_cardPosEnd = 0;
				_cardCenterPosEnd = 0;
				for (int i = 0; i < _dispCardMax; i++)
				{
					CommonValue commonValue = _valueListCardPosX[i];
					CommonValue commonValue2 = _valueListCardScaleXY[i];
					if (commonValue.UpdateValue())
					{
						_cardPosEnd++;
					}
					commonValue2.UpdateValue();
					_nullListCard[i].transform.localPosition = new Vector3(commonValue.current, 0f, 0f);
					_objListCard[i].transform.localScale = new Vector3(commonValue2.current, commonValue2.current, 1f);
				}
				if (num >= 2)
				{
					CommonValue valueCardCenterPosX = _valueCardCenterPosX;
					if (valueCardCenterPosX.UpdateValue())
					{
						_cardCenterPosEnd++;
					}
					_masterNullCard.transform.localPosition = new Vector3(valueCardCenterPosX.current, -27f, 0f);
				}
				if (_cardPosEnd == _dispCardMax || _cardCenterPosEnd >= 1)
				{
					int num2 = 0;
					if (_isCategoryRight)
					{
						int index = (_dispCardMax - 1) / 2 + num;
						int num3 = _objColorIDListCard[index];
						if (num3 <= 0)
						{
							num3 = 0;
						}
						num2 = GetSelectableBonusItemRefID(num3);
					}
					else if (_isCategoryLeft)
					{
						int index2 = (_dispCardMax - 1) / 2 - num;
						int num4 = _objColorIDListCard[index2];
						if (num4 <= 0)
						{
							num4 = 0;
						}
						num2 = GetSelectableBonusItemRefID(num4);
					}
					int num5 = (_dispCardMax - 1) / 2;
					int num6 = num2 - num5;
					for (int j = 0; j < _dispCardMax; j++)
					{
						Animator anim = _animListCard[j];
						int num7 = 0;
						int ref_id = num6 + j;
						num7 = ConvertCardIndexToSelectableBonusItemRefID(ref_id);
						_objColorIDListCard[j] = num7;
						SetLayerColorAnim(anim, num7, "Loop_Clause", 1f);
						SetStampInfo(_objListCard[j], num7);
					}
					for (int k = 0; k < _dispCardMax; k++)
					{
						_nullListCard[k].transform.localPosition = new Vector3(_cardPosX[k], 0f, 0f);
						_objListCard[k].transform.localScale = new Vector3(_cardScaleXY[k], _cardScaleXY[k], 1f);
					}
					if (num >= 2)
					{
						_masterNullCard.transform.localPosition = new Vector3(0f, -27f, 0f);
					}
					SetCenterBounsItemMessageText();
					if (_isExistGroup1 && _isExistGroup2)
					{
						SetSeparater(num2);
						_ = _currentGroupID;
						_ = _previousGroupID;
					}
					_previousGroupID = _currentGroupID;
					_currentID = num2;
					_currentBonusItemRefID = _selectableBonusItemIDList[num2];
					if (_nCategoryMoveCount > 0)
					{
						_nCategoryMoveCount -= num;
					}
					_state = MonitorState.SelectCardChangeCategoryInit;
				}
			}
			if (_currentBonusItemRefID == _nextLayerColorID || _nCategoryMoveCount == 0)
			{
				_state = MonitorState.SelectCardWait;
				_isCategoryRight = false;
				_isCategoryLeft = false;
				_isCategory = false;
			}
		}

		private void SelectCardMove_Update()
		{
			_cardPosEnd = 0;
			for (int i = 0; i < _dispCardMax; i++)
			{
				CommonValue commonValue = _valueListCardPosX[i];
				CommonValue commonValue2 = _valueListCardScaleXY[i];
				if (commonValue.UpdateValue())
				{
					_cardPosEnd++;
				}
				commonValue2.UpdateValue();
				_nullListCard[i].transform.localPosition = new Vector3(commonValue.current, 0f, 0f);
				_objListCard[i].transform.localScale = new Vector3(commonValue2.current, commonValue2.current, 1f);
			}
			if (_cardPosEnd != _dispCardMax)
			{
				return;
			}
			int num = 0;
			if (_isRight)
			{
				int index = (_dispCardMax - 1) / 2 + 1;
				int num2 = _objColorIDListCard[index];
				if (num2 <= 0)
				{
					num2 = 0;
				}
				num = GetSelectableBonusItemRefID(num2);
			}
			else if (_isLeft)
			{
				int index2 = (_dispCardMax - 1) / 2 - 1;
				int num3 = _objColorIDListCard[index2];
				if (num3 <= 0)
				{
					num3 = 0;
				}
				num = GetSelectableBonusItemRefID(num3);
			}
			int num4 = (_dispCardMax - 1) / 2;
			int num5 = num - num4;
			for (int j = 0; j < _dispCardMax; j++)
			{
				Animator anim = _animListCard[j];
				int num6 = 0;
				int ref_id = num5 + j;
				num6 = ConvertCardIndexToSelectableBonusItemRefID(ref_id);
				_objColorIDListCard[j] = num6;
				SetLayerColorAnim(anim, num6, "Loop_Clause", 1f);
				SetStampInfo(_objListCard[j], num6);
				UpdateStampCardZoomIcon(j);
			}
			for (int k = 0; k < _dispCardMax; k++)
			{
				_nullListCard[k].transform.localPosition = new Vector3(_cardPosX[k], 0f, 0f);
				_objListCard[k].transform.localScale = new Vector3(_cardScaleXY[k], _cardScaleXY[k], 1f);
			}
			SetCenterBounsItemMessageText();
			if (_isExistGroup1 && _isExistGroup2)
			{
				SetSeparater(num);
				if (_currentGroupID != _previousGroupID)
				{
					_buttonController.ChangeCategoryButtonType(_currentGroupID, isFlip: false);
				}
			}
			_previousGroupID = _currentGroupID;
			_currentID = num;
			_currentBonusItemRefID = _selectableBonusItemIDList[num];
			_state = MonitorState.SelectCardWait;
			_isRight = false;
			_isLeft = false;
		}

		private void SelectCardDetailInit_Update()
		{
			_isOK = false;
			_isRight = false;
			_isLeft = false;
			LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
			if (partnerData != null && partnerData.BonusType == RewardItemType.Partner)
			{
				InitializeGetWindow(isViewDetail: true);
			}
			else
			{
				InitializeGetItemWindow(isViewDetail: true);
			}
			if (partnerData != null)
			{
				GameObject itemWindowObject = GetItemWindowObject(partnerData.BonusType, isViewDetail: true);
				if (itemWindowObject != null)
				{
					_animGetItemWindow = itemWindowObject.GetComponent<Animator>();
				}
			}
			Animator animGetItemWindow = _animGetItemWindow;
			if (animGetItemWindow != null)
			{
				animGetItemWindow.Play("In_CollectionDetail", 0, 0f);
			}
			ResetLRStart();
			ResetOKStart();
			ResetCategoryStart();
			ResetBackStart();
			_timer = 60;
			_state = MonitorState.SelectCardDetailInputWait;
		}

		private void SelectCardDecideInit_Update()
		{
			if (!IsSequenceWait())
			{
				SkipStart();
				if (!_isSetCurrentCard)
				{
					_selectorBG.GetComponent<Animator>().Play("Out", 0, 0f);
					SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000250, _monitorID);
				}
				_cardSelectObj.gameObject.SetActive(value: true);
				_cardSelectObj.SetActiveStampTextObj(isActive: false);
				_cardSelectObj.SetActiveCharaSelectObj(isActive: true);
				_state = MonitorState.SelectCardDecide;
			}
		}

		private void SelectCardDecide_Update()
		{
			_isOK = false;
			int num = (_currentID = GetSelectableBonusItemRefID(_currentBonusItemRefID));
			if (num != -1)
			{
				_currentStampNum = _selectableStampInfoList[num].current;
				_currentStampMax = _selectableStampInfoList[num].max;
				if (_currentStampMax > _stampMaxSize)
				{
					_currentStampMax = _stampMaxSize;
				}
			}
			_cardSelectObj.gameObject.SetActive(value: true);
			_cardSelectObj.SetActiveStampTextObj(isActive: false);
			for (int i = 0; i < _masterNullCard.transform.childCount; i++)
			{
				_masterNullCard.transform.GetChild(i).gameObject.SetActive(value: false);
			}
			GameObject gameObject = _masterNullCard.transform.GetChild(0).gameObject;
			gameObject.SetActive(value: true);
			Animator component = gameObject.GetComponent<Animator>();
			SetLayerColorAnim(component, _currentBonusItemRefID, "Loop_Clause", 1f);
			UpdateStampCardZoomIcon(gameObject, isActive: false);
			for (int j = 0; j < _dispCardMax; j++)
			{
				UpdateStampCardZoomIcon(_objListCard[j], isActive: false);
			}
			for (int k = 0; k < _stampMaxSize; k++)
			{
				component = GetStampAnim(gameObject, k);
				component.gameObject.SetActive(value: true);
			}
			for (int l = 0; l < _currentStampNum; l++)
			{
				component = GetStampAnim(gameObject, l);
				SetLayerColorAnim(component, _currentBonusItemRefID, "Loop_Active", 1f);
			}
			for (int m = _currentStampNum; m < _currentStampMax; m++)
			{
				component = GetStampAnim(gameObject, m);
				SetLayerColorAnim(component, _currentBonusItemRefID, "Loop_Base", 1f);
			}
			if (_currentStampMax < _stampMaxSize)
			{
				for (int n = _currentStampMax; n < _stampMaxSize; n++)
				{
					component = GetStampAnim(gameObject, n);
					component.gameObject.SetActive(value: false);
				}
			}
			SetStampInfo(gameObject, _currentBonusItemRefID);
			GameObject obj = gameObject.transform.GetChild(0).gameObject.transform.GetChild(2).gameObject;
			Image component2 = obj.transform.GetChild(1).gameObject.GetComponent<Image>();
			Animator component3 = obj.transform.GetChild(2).GetChild(0).gameObject.GetComponent<Animator>();
			MultipleImage multipleImage = null;
			GameObject gameObject2 = null;
			MultiImage multiImage = null;
			Image image = null;
			Image image2 = null;
			if (component3 != null)
			{
				multipleImage = component3.gameObject.transform.GetChild(0).GetComponent<MultipleImage>();
				gameObject2 = component3.gameObject.transform.GetChild(1).GetChild(0).gameObject;
				if (gameObject2 != null)
				{
					multiImage = gameObject2.transform.GetChild(1).gameObject.GetComponent<MultiImage>();
				}
				image = component3.gameObject.transform.GetChild(1).GetChild(1).gameObject.GetComponent<Image>();
				image2 = component3.gameObject.transform.GetChild(1).GetChild(2).gameObject.GetComponent<Image>();
				component3.gameObject.transform.GetChild(1).GetChild(3).gameObject.SetActive(value: false);
				component3.gameObject.transform.GetChild(1).GetChild(4).gameObject.SetActive(value: false);
			}
			LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
			int num2 = -1;
			Texture2D texture2D = null;
			Sprite sprite = null;
			int num3 = 1;
			if (partnerData != null)
			{
				component2.gameObject.SetActive(value: false);
				if (component3 != null)
				{
					component3.gameObject.SetActive(value: false);
				}
				if (gameObject2 != null)
				{
					this.m.SetActiveChildren(gameObject2, active: false);
					gameObject2.SetActive(value: false);
				}
				if (image != null)
				{
					image.gameObject.SetActive(value: false);
				}
				if (image2 != null)
				{
					image2.gameObject.SetActive(value: false);
				}
				switch (partnerData.BonusType)
				{
				case RewardItemType.Partner:
				{
					component2.gameObject.SetActive(value: true);
					if (multipleImage != null)
					{
						multipleImage.ChangeSprite(4);
					}
					num3 = partnerData.PartnerId.id;
					PartnerData partner = Singleton<DataManager>.Instance.GetPartner(num3);
					if (partner != null)
					{
						num2 = partner.GetID();
					}
					if (num2 != -1)
					{
						texture2D = _assetManager.GetPartnerTexture2D(num2);
						if (texture2D != null)
						{
							sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
						}
					}
					if (sprite != null)
					{
						component2.sprite = UnityEngine.Object.Instantiate(sprite);
					}
					break;
				}
				case RewardItemType.Character:
				{
					if (component3 != null)
					{
						component3.gameObject.SetActive(value: true);
						component3.Play("In", 0, 1f);
					}
					if (image2 != null)
					{
						image2.gameObject.SetActive(value: true);
					}
					if (multipleImage != null)
					{
						multipleImage.ChangeSprite(6);
					}
					num3 = partnerData.CharacterId.id;
					CharaData chara = Singleton<DataManager>.Instance.GetChara(num3);
					if (chara != null)
					{
						num2 = chara.GetID();
					}
					if (num2 != -1)
					{
						texture2D = _assetManager.GetCharacterTexture2D(num2);
						if (texture2D != null)
						{
							sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero, 100f, 0u, SpriteMeshType.FullRect);
						}
					}
					if (sprite != null && image2 != null)
					{
						image2.sprite = UnityEngine.Object.Instantiate(sprite);
					}
					break;
				}
				case RewardItemType.Icon:
				{
					if (component3 != null)
					{
						component3.gameObject.SetActive(value: true);
						component3.Play("In", 0, 1f);
					}
					if (image2 != null)
					{
						image2.gameObject.SetActive(value: true);
					}
					if (multipleImage != null)
					{
						multipleImage.ChangeSprite(2);
					}
					num3 = partnerData.IconId.id;
					IconData icon = Singleton<DataManager>.Instance.GetIcon(num3);
					if (icon != null)
					{
						num2 = icon.GetID();
					}
					if (num2 != -1)
					{
						texture2D = _assetManager.GetIconTexture2D(_monitorID, num2);
						if (texture2D != null)
						{
							sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
						}
					}
					if (sprite != null && image2 != null)
					{
						image2.sprite = UnityEngine.Object.Instantiate(sprite);
					}
					break;
				}
				case RewardItemType.Plate:
				{
					if (component3 != null)
					{
						component3.gameObject.SetActive(value: true);
						component3.Play("In", 0, 1f);
					}
					if (gameObject2 != null)
					{
						this.m.SetActiveChildren(gameObject2, active: true);
						gameObject2.SetActive(value: true);
					}
					if (multipleImage != null)
					{
						multipleImage.ChangeSprite(1);
					}
					num3 = partnerData.PlateId.id;
					PlateData plate = Singleton<DataManager>.Instance.GetPlate(num3);
					if (plate != null)
					{
						num2 = plate.GetID();
					}
					if (num2 != -1)
					{
						texture2D = _assetManager.GetPlateTexture2D(num2);
						if (texture2D != null)
						{
							sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
						}
					}
					if (sprite != null && multiImage != null)
					{
						multiImage.Image2 = UnityEngine.Object.Instantiate(sprite);
					}
					break;
				}
				case RewardItemType.Frame:
				{
					if (component3 != null)
					{
						component3.gameObject.SetActive(value: true);
						component3.Play("In", 0, 1f);
					}
					if (image != null)
					{
						image.gameObject.SetActive(value: true);
					}
					if (multipleImage != null)
					{
						multipleImage.ChangeSprite(1);
					}
					num3 = partnerData.FrameId.id;
					Manager.MaiStudio.FrameData frame = Singleton<DataManager>.Instance.GetFrame(num3);
					if (frame != null)
					{
						num2 = frame.GetID();
					}
					if (num2 != -1)
					{
						texture2D = _assetManager.GetFrameTexture2D(num2);
						if (texture2D != null)
						{
							sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
						}
					}
					if (sprite != null && image != null)
					{
						image.sprite = UnityEngine.Object.Instantiate(sprite);
					}
					break;
				}
				case RewardItemType.Title:
				{
					if (component3 != null)
					{
						component3.gameObject.SetActive(value: true);
						component3.Play("In", 0, 1f);
					}
					if (image2 != null)
					{
						image2.gameObject.SetActive(value: true);
					}
					if (multipleImage != null)
					{
						multipleImage.ChangeSprite(3);
					}
					num3 = partnerData.TitleId.id;
					TitleData title = Singleton<DataManager>.Instance.GetTitle(num3);
					if (title != null)
					{
						num2 = title.GetID();
					}
					if (num2 != -1)
					{
						sprite = Resources.Load<Sprite>("Common/Sprites/Thumb/UI_CMN_Usertitle_Thumb");
					}
					if (sprite != null && image2 != null)
					{
						image2.sprite = UnityEngine.Object.Instantiate(sprite);
					}
					break;
				}
				case RewardItemType.MusicNew:
				{
					component2.gameObject.SetActive(value: true);
					if (multipleImage != null)
					{
						multipleImage.ChangeSprite(6);
					}
					num3 = partnerData.MusicId.id;
					MusicData music = Singleton<DataManager>.Instance.GetMusic(num3);
					if (music != null)
					{
						num2 = music.GetID();
					}
					if (num2 != -1)
					{
						sprite = Resources.Load<Sprite>("Process/LoginBonus/Sprites/Stampcard/UI_Music_000001");
					}
					if (sprite != null)
					{
						component2.sprite = UnityEngine.Object.Instantiate(sprite);
					}
					break;
				}
				case RewardItemType.Ticket:
				{
					if (component3 != null)
					{
						component3.gameObject.SetActive(value: true);
						component3.Play("In", 0, 1f);
					}
					if (image2 != null)
					{
						image2.gameObject.SetActive(value: true);
					}
					if (multipleImage != null)
					{
						multipleImage.ChangeSprite(6);
					}
					num3 = partnerData.TicketId.id;
					TicketData ticket = Singleton<DataManager>.Instance.GetTicket(num3);
					if (ticket != null)
					{
						num2 = ticket.GetID();
					}
					if (num2 != -1)
					{
						sprite = Resources.Load<Sprite>("Common/Sprites/Ticket/UI_CMN_Tix_Icon_Free_S");
					}
					if (sprite != null && image2 != null)
					{
						image2.sprite = UnityEngine.Object.Instantiate(sprite);
					}
					break;
				}
				}
			}
			if (!_isSetCurrentCard)
			{
				_timer = 0;
			}
			else
			{
				_timer = 60;
			}
			if (IsSkipSelectStampCard())
			{
				_state = MonitorState.GetStampOpen;
			}
			else
			{
				_state = MonitorState.GetStampFadeIn;
			}
		}

		private void GetStampFadeIn_Update()
		{
			if (!IsSequenceWait())
			{
				GameObject gameObject = _masterNullCard.transform.GetChild(0).gameObject;
				Animator component = gameObject.GetComponent<Animator>();
				SetLayerColorAnim(component, _currentBonusItemRefID, "In", 0f);
				SetStampInfo(gameObject, _currentBonusItemRefID);
				_state = MonitorState.GetStampFadeInWait;
			}
		}

		private void GetStampFadeInWait_Update()
		{
			Animator component = _masterNullCard.transform.GetChild(0).gameObject.GetComponent<Animator>();
			Animator component2 = _selectorBG.GetComponent<Animator>();
			if (m.IsEndAnim(component) && m.IsEndAnim(component2))
			{
				_selectorBG.SetActive(value: false);
				_state = MonitorState.GetStampOpen;
			}
		}

		private void GetStampOpen_Update()
		{
			if (IsSequenceWait())
			{
				return;
			}
			GameObject gameObject = _masterNullCard.transform.GetChild(0).gameObject;
			Animator component = gameObject.GetComponent<Animator>();
			string str = (IsSkipSelectStampCard() ? "Loop_Open" : "Open");
			SetLayerColorAnim(component, _currentBonusItemRefID, str, 0f);
			SetStampInfo(gameObject, _currentBonusItemRefID);
			SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_STAMP_OPEN, _monitorID);
			GameObject gameObject2 = _bonusStampKindInfo.transform.GetChild(2).gameObject;
			GameObject gameObject3 = _bonusStampKindInfo.transform.GetChild(3).gameObject;
			switch (_GetStampType)
			{
			case GetStampType.OneEntry1Get:
			case GetStampType.BothEntry2Get:
				switch (_nSelectCardCount)
				{
				case 1:
					gameObject2.transform.GetChild(0).gameObject.SetActive(value: true);
					gameObject2.transform.GetChild(1).gameObject.SetActive(value: false);
					gameObject3.transform.GetChild(0).gameObject.SetActive(value: true);
					gameObject3.transform.GetChild(1).gameObject.SetActive(value: false);
					break;
				default:
					gameObject2.transform.GetChild(0).gameObject.SetActive(value: false);
					gameObject2.transform.GetChild(1).gameObject.SetActive(value: true);
					gameObject3.transform.GetChild(0).gameObject.SetActive(value: true);
					gameObject3.transform.GetChild(1).gameObject.SetActive(value: false);
					break;
				}
				break;
			case GetStampType.BothEntry1Get:
			{
				int nSelectCardCount = _nSelectCardCount;
				_ = 1;
				gameObject2.transform.GetChild(0).gameObject.SetActive(value: false);
				gameObject2.transform.GetChild(1).gameObject.SetActive(value: true);
				gameObject3.transform.GetChild(0).gameObject.SetActive(value: true);
				gameObject3.transform.GetChild(1).gameObject.SetActive(value: false);
				break;
			}
			}
			_bonusStampKindInfo.SetActive(value: true);
			_bonusStampKindInfo.GetComponent<Animator>().Play("In", 0, 0f);
			gameObject2.GetComponent<Animator>().Play("In", 0, 0f);
			gameObject3.GetComponent<Animator>().Play("In", 0, 0f);
			if (IsSkipSelectStampCard())
			{
				_timer = 90;
			}
			else
			{
				_timer = 60;
			}
			_state = MonitorState.GetStampOpenWait;
		}

		private void GetStampOpenWait_Update()
		{
			if (IsSequenceWait())
			{
				return;
			}
			_isTicketNumOver = false;
			if (_currentStampNum + _getStampRate >= _currentStampMax)
			{
				LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
				if (partnerData != null)
				{
					RewardItemType bonusType = partnerData.BonusType;
					if (bonusType == RewardItemType.Ticket)
					{
						List<TicketSelectData> ticketData = Singleton<TicketManager>.Instance.GetTicketData(_monitorID);
						int id = partnerData.TicketId.id;
						TicketData ticket = Singleton<DataManager>.Instance.GetTicket(id);
						int num = -1;
						if (ticketData != null && ticket != null)
						{
							for (int i = 0; i < ticketData.Count; i++)
							{
								if (ticket.GetID() == ticketData[i].ticketID)
								{
									num = i;
									break;
								}
							}
						}
						if (num != -1)
						{
							TicketSelectData ticketSelectData = null;
							if (ticketData != null && num >= 0 && num <= ticketData.Count - 1)
							{
								ticketSelectData = ticketData[num];
								TicketKind ticketKind = ticketSelectData.ticketKind;
								if (ticketKind == TicketKind.Free)
								{
									if (ticketSelectData.ticketNum < ticketSelectData.maxTiceketNum)
									{
										_isTicketNumOver = false;
									}
									else
									{
										_isTicketNumOver = true;
									}
								}
							}
						}
						else
						{
							_isTicketNumOver = false;
						}
					}
				}
				if (_isTicketNumOver && _isCarryOver)
				{
					_isCarryOver = false;
				}
			}
			_state = MonitorState.GetStampAdd;
		}

		private void GetStampAdd_Update()
		{
			if (!_isTicketNumOver)
			{
				GameObject gameObject = _masterNullCard.transform.GetChild(0).gameObject;
				int id = _currentStampNum + _getStampRate - 1;
				Animator stampAnim = GetStampAnim(gameObject, id);
				SetLayerColorAnim(stampAnim, _currentBonusItemRefID, "Get_Stamp", 0f);
				SetStampInfo(gameObject, _currentBonusItemRefID);
				switch (_GetStampType)
				{
				case GetStampType.OneEntry1Get:
				case GetStampType.BothEntry2Get:
					if (_nSetStampNum != 0)
					{
						_ = 1;
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_STAMP_GET, _monitorID);
					}
					else
					{
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_STAMP_GET, _monitorID);
					}
					break;
				case GetStampType.BothEntry1Get:
				{
					int nSetStampNum = _nSetStampNum;
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_STAMP_GET, _monitorID);
					break;
				}
				}
			}
			_state = MonitorState.GetStampAddWait;
		}

		private void GetStampAddWait_Update()
		{
			_state = MonitorState.GetStampChangeInfo;
		}

		private void GetStampChangeInfo_Update()
		{
			GameObject gameObject = _bonusStampKindInfo.transform.GetChild(2).gameObject;
			GameObject gameObject2 = _bonusStampKindInfo.transform.GetChild(3).gameObject;
			switch (_GetStampType)
			{
			case GetStampType.OneEntry1Get:
			case GetStampType.BothEntry2Get:
			{
				int nSetStampNum = _nSetStampNum;
				if (nSetStampNum != 0 && nSetStampNum == 1)
				{
					gameObject2.transform.GetChild(0).gameObject.SetActive(value: true);
					gameObject2.transform.GetChild(1).gameObject.SetActive(value: true);
					gameObject2.GetComponent<Animator>().Play("Change", 0, 0f);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_STAMP_GET_PITCHUP, _monitorID);
					break;
				}
				gameObject.transform.GetChild(0).gameObject.SetActive(value: true);
				gameObject.transform.GetChild(1).gameObject.SetActive(value: true);
				gameObject.GetComponent<Animator>().Play("Change", 0, 0f);
				if (_isTicketNumOver && !_isCarryOver && _GetStampType == GetStampType.BothEntry2Get)
				{
					gameObject2.transform.GetChild(0).gameObject.SetActive(value: true);
					gameObject2.transform.GetChild(1).gameObject.SetActive(value: true);
					gameObject2.GetComponent<Animator>().Play("Change", 0, 0f);
				}
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_CHARA_RESULT_SET_OHAJIKI, _monitorID);
				break;
			}
			case GetStampType.BothEntry1Get:
			{
				int nSetStampNum = _nSetStampNum;
				gameObject2.transform.GetChild(0).gameObject.SetActive(value: true);
				gameObject2.transform.GetChild(1).gameObject.SetActive(value: true);
				gameObject2.GetComponent<Animator>().Play("Change", 0, 0f);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_CHARA_RESULT_SET_OHAJIKI, _monitorID);
				break;
			}
			}
			_state = MonitorState.GetStampChangeInfoWait;
		}

		private void GetStampChangeInfoWait_Update()
		{
			GameObject gameObject = _bonusStampKindInfo.transform.GetChild(2).gameObject;
			GameObject gameObject2 = _bonusStampKindInfo.transform.GetChild(3).gameObject;
			Animator anim = gameObject.GetComponent<Animator>();
			switch (_GetStampType)
			{
			case GetStampType.OneEntry1Get:
			case GetStampType.BothEntry2Get:
			{
				int nSetStampNum = _nSetStampNum;
				anim = ((nSetStampNum == 0 || nSetStampNum != 1) ? gameObject.GetComponent<Animator>() : gameObject2.GetComponent<Animator>());
				break;
			}
			case GetStampType.BothEntry1Get:
			{
				int nSetStampNum = _nSetStampNum;
				anim = gameObject2.GetComponent<Animator>();
				break;
			}
			}
			if (m.IsEndAnim(anim))
			{
				int nSetStampNum = _nGetStampNum;
				if (nSetStampNum != 1 && nSetStampNum == 2)
				{
					_timer = 30;
				}
				else
				{
					_timer = 60;
				}
				_state = MonitorState.GetStampAddJudge;
			}
		}

		private void GetStampAddJudge_Update()
		{
			if (IsSequenceWait())
			{
				return;
			}
			bool flag = false;
			_addStampValue = 0;
			if (_currentStampNum + _getStampRate >= _currentStampMax && !_isTicketNumOver)
			{
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_STAMP_COMPLETE, _monitorID);
				InitializeGetWindow();
				_masterGetWindowLoginBonus.SetActive(value: true);
				PlayableDirector component = _masterGetWindowLoginBonus.GetComponent<PlayableDirector>();
				if (component != null)
				{
					component.Stop();
				}
				_masterGetWindowLoginBonus.SetActive(value: false);
			}
			if (_currentStampNum + _getStampRate >= _currentStampMax)
			{
				if (_isTicketNumOver)
				{
					_timer = 0;
					_state = MonitorState.OverInfoFadeIn;
				}
				else
				{
					_timer = 30;
					_state = MonitorState.GetStampAddJudgeWait;
					flag = true;
				}
			}
			else
			{
				_timer = 600;
				_state = MonitorState.GetStampAddJudgeWait;
				int nGetStampNum = _nGetStampNum;
				if (nGetStampNum != 1 && nGetStampNum == 2)
				{
					if (_nSetStampNum == 0)
					{
						_timer = 0;
					}
					else if (!_isSkip)
					{
						OKStart();
					}
				}
				else if (!_isSkip)
				{
					OKStart();
				}
				flag = true;
			}
			if (!flag)
			{
				return;
			}
			_addStampValue = _getStampRate;
			int selectableBonusItemRefID = GetSelectableBonusItemRefID(_currentBonusItemRefID);
			if (selectableBonusItemRefID != -1)
			{
				_selectableStampInfoList[selectableBonusItemRefID].current = _selectableStampInfoList[selectableBonusItemRefID].current + _addStampValue;
				if (_selectableStampInfoList[selectableBonusItemRefID].current >= _selectableStampInfoList[selectableBonusItemRefID].max)
				{
					_selectableStampInfoList[selectableBonusItemRefID].current = _selectableStampInfoList[selectableBonusItemRefID].max;
				}
			}
		}

		private void GetStampAddJudgeWait_Update()
		{
			isOKTimerZero();
			if (IsSequenceWait())
			{
				return;
			}
			_nSetStampNum += _addStampValue;
			int nGetStampNum;
			if (_currentStampNum + _getStampRate >= _currentStampMax)
			{
				LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
				_state = MonitorState.GetItemFadeIn;
				_dialog_state = InfoDialogState.None;
				if (partnerData != null && partnerData.BonusType == RewardItemType.Partner)
				{
					_state = MonitorState.GetCharacterFadeIn;
				}
				nGetStampNum = _nGetStampNum;
				if (nGetStampNum == 2 && _nSetStampNum < _nGetStampNum)
				{
					_isCarryOver = true;
				}
				return;
			}
			nGetStampNum = _nGetStampNum;
			if (nGetStampNum == 2)
			{
				if (_nSetStampNum >= _nGetStampNum)
				{
					ResetOKStart();
					_state = MonitorState.GetStampFadeOut;
				}
				else
				{
					_timer = 0;
					_currentStampNum += _addStampValue;
					_state = MonitorState.GetStampOpenWait;
				}
			}
			else
			{
				ResetOKStart();
				_state = MonitorState.GetStampFadeOut;
			}
		}

		private void GetItemFadeIn_Update()
		{
			_masterGetWindowOther.SetActive(value: true);
			m.SetActiveChildren(_masterGetWindowOther, active: false);
			ResetSkipStart();
			InitializeGetItemWindow();
			LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
			GameObject gameObject = null;
			Animator animator = null;
			if (partnerData != null)
			{
				gameObject = GetItemWindowObject(partnerData.BonusType);
				if (gameObject != null)
				{
					_animGetItemWindow = gameObject.GetComponent<Animator>();
				}
			}
			animator = _animGetItemWindow;
			if (animator != null)
			{
				animator.Play("In", 0, 0f);
			}
			SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
			_timer = _DispGetItemWindowTime;
			_state = MonitorState.GetItemWait;
		}

		private void GetItemFadeOut_Update()
		{
			Animator animator = null;
			bool flag = false;
			animator = _animGetItemWindow;
			if (animator != null)
			{
				flag = m.IsEndAnim(animator);
			}
			if (flag || animator == null)
			{
				if (animator != null)
				{
					_animGetItemWindow.gameObject.SetActive(value: false);
				}
				_state = MonitorState.GetStampFadeOut;
			}
		}

		private void GetCharacterFadeIn_Update()
		{
			_masterGetWindowLoginBonus.SetActive(value: true);
			ResetSkipStart();
			m.SetActiveChildren(_masterGetWindowLoginBonus, active: true);
			_masterGetWindowLoginBonus.GetComponent<RewardDetail>().SetActiveCloseButton(isActive: false);
			PlayableDirector component = _masterGetWindowLoginBonus.GetComponent<PlayableDirector>();
			if (component != null)
			{
				component.Play();
			}
			SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_CHARA_GET, _monitorID);
			LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
			int voiceID = 1;
			if (partnerData != null)
			{
				voiceID = partnerData.PartnerId.id;
			}
			SoundManager.SetPartnerVoiceCue(_monitorID, voiceID);
			_sub_count = 0;
			_timer = 300;
			_state = MonitorState.GetCharacterFadeInWait;
		}

		private void GetCharacterFadeOutWait1_Update()
		{
			_sub_count++;
			if (_sub_count == 62)
			{
				SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000249, _monitorID);
			}
			if (_sub_count == 299)
			{
				OKStart();
				_buttonController.ChangeSkipButtonType();
				_timer = 600;
				_state = MonitorState.GetCharacterFadeOutWait2;
			}
		}

		private void GetCharacterFadeOutWait2_Update()
		{
			_sub_count++;
			isOKTimerZero();
			if (_timer == 0)
			{
				PlayableDirector component = _masterGetWindowLoginBonus.GetComponent<PlayableDirector>();
				if (component != null)
				{
					component.Stop();
				}
				ResetOKStart();
				_sub_count = 0;
				_state = MonitorState.GetCharacterFadeOutWait3;
			}
		}

		private void GetCharacterFadeOutWait3_Update()
		{
			Animator component = _masterGetWindowLoginBonus.GetComponent<Animator>();
			if (m.IsEndAnim(component))
			{
				_masterGetWindowLoginBonus.SetActive(value: false);
				LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
				_state = MonitorState.GetStampFadeOut;
				_timer = 10;
				if (partnerData != null && partnerData.BonusType == RewardItemType.Partner)
				{
					_DispSetCharacterInfo = false;
					_state = MonitorState.EquipCharacterFadeIn;
					_timer = 30;
				}
			}
		}

		private void EquipCharacterFadeIn_Update()
		{
			if (_timer == 0)
			{
				_masterGetWindowLoginBonus.SetActive(value: false);
				_changePartnerDialog.SetActive(value: true);
				_changePartnerDialog.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = CommonMessageID.LoginBonusAskPartnerSet_SpeakJPN.GetName();
				_changePartnerDialog.GetComponent<Animator>().Play("In", 0, 0f);
				_timer = 30;
				_state = MonitorState.EquipCharacterFadeInWait;
				_dialog_state = InfoDialogState.Open;
			}
		}

		private void EquipCharacterFadeInWait_Update()
		{
			Animator component = _changePartnerDialog.GetComponent<Animator>();
			if (m.IsEndAnim(component))
			{
				_state = MonitorState.EquipCharacterWait1;
			}
		}

		private void EquipCharacterWait3_Update()
		{
			isOKTimerZero();
			isBackedTimerZero();
			if (_isOK)
			{
				_DispSetCharacterInfo = true;
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
				LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
				if (partnerData != null && partnerData.BonusType == RewardItemType.Partner)
				{
					userData.Detail.EquipPartnerID = partnerData.PartnerId.id;
					_EquippedPartnerVoiceID = userData.Detail.EquipPartnerID;
					SoundManager.SetPartnerVoiceCue(_monitorID, _EquippedPartnerVoiceID);
				}
			}
			else
			{
				_ = _isBack;
			}
			if (_timer == 0)
			{
				ResetOKStart();
				ResetBackStart();
				_state = MonitorState.EquipCharacterFadeOut;
			}
		}

		private void EquipCharacterFadeOut_Update()
		{
			_masterGetWindowLoginBonus.SetActive(value: false);
			_changePartnerDialog.GetComponent<Animator>().Play("Out", 0, 0f);
			_state = MonitorState.EquipCharacterFadeOutWait;
			_timer = 6;
		}

		private void EquipCharacterFadeOutWait_Update()
		{
			if (_timer != 0)
			{
				return;
			}
			Animator component = _changePartnerDialog.GetComponent<Animator>();
			if (m.IsEndAnim(component))
			{
				if (_DispSetCharacterInfo)
				{
					_state = MonitorState.SetCharacterFadeIn;
					return;
				}
				_state = MonitorState.GetStampFadeOut;
				_dialog_state = InfoDialogState.Close;
			}
		}

		private void SetCharacterFadeIn_Update()
		{
			if (_timer == 0)
			{
				_masterGetWindowLoginBonus.SetActive(value: false);
				_changePartnerDialog.SetActive(value: true);
				_changePartnerDialog.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = CommonMessageID.LoginBonusPartnerSet.GetName();
				_changePartnerDialog.GetComponent<Animator>().Play("In", 0, 0f);
				_timer = 30;
				_state = MonitorState.SetCharacterFadeInWait;
			}
		}

		private void SetCharacterFadeInWait_Update()
		{
			Animator component = _changePartnerDialog.GetComponent<Animator>();
			if (m.IsEndAnim(component))
			{
				_state = MonitorState.SetCharacterWait1;
			}
		}

		private void SetCharacterFadeOut_Update()
		{
			_masterGetWindowLoginBonus.SetActive(value: false);
			_changePartnerDialog.GetComponent<Animator>().Play("Out", 0, 0f);
			_state = MonitorState.SetCharacterFadeOutWait;
			_timer = 6;
		}

		private void SetCharacterFadeOutWait_Update()
		{
			if (_timer == 0)
			{
				Animator component = _changePartnerDialog.GetComponent<Animator>();
				if (m.IsEndAnim(component))
				{
					_state = MonitorState.GetStampFadeOut;
					_dialog_state = InfoDialogState.Close;
				}
			}
		}

		private void OverInfoFadeIn_Update()
		{
			_ticketOverInfo.transform.parent.gameObject.SetActive(value: true);
			_ticketOverInfo.SetActive(value: true);
			_ticketOverInfo.GetComponent<Animator>().Play("In", 0, 0f);
			_state = MonitorState.OverInfoFadeInWait;
			_dialog_state = InfoDialogState.Open;
		}

		private void OverInfoFadeInWait_Update()
		{
			Animator component = _ticketOverInfo.GetComponent<Animator>();
			if (m.IsEndAnim(component))
			{
				_timer = 180;
				_state = MonitorState.OverInfoWaitInit;
			}
		}

		private void OverInfoFadeWaitInit_Update()
		{
			if (!IsSequenceWait())
			{
				OKStart();
				_buttonController.ChangeOKButtonType();
				_timer = 6;
				_state = MonitorState.OverInfoWait1;
			}
		}

		private void OverInfoWait1_Update()
		{
			if (!IsSequenceWait())
			{
				_timer = 420;
				_state = MonitorState.OverInfoWait2;
			}
		}

		private void OverInfoWait2_Update()
		{
			isOKTimerZero();
			if (!IsSequenceWait())
			{
				_ticketOverInfo.GetComponent<Animator>().Play("Out", 0, 0f);
				ResetOKStart();
				_timer = 6;
				_state = MonitorState.OverInfoFadeOut;
			}
		}

		private void OverInfoFadeOut_Update()
		{
			if (!IsSequenceWait())
			{
				Animator component = _ticketOverInfo.GetComponent<Animator>();
				if (m.IsEndAnim(component))
				{
					_timer = 10;
					_state = MonitorState.OverInfoFadeOutWait;
				}
			}
		}

		private void OverInfoFadeOutWait_Update()
		{
			if (!IsSequenceWait())
			{
				_state = MonitorState.GetStampFadeOut;
				_dialog_state = InfoDialogState.Close;
			}
		}

		private void GetStampFadeOut_Update()
		{
			if (IsSequenceWait())
			{
				return;
			}
			SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_STAMP_CLOSE, _monitorID);
			_cardSelectObj.gameObject.SetActive(value: true);
			_cardSelectObj.SetActiveStampTextObj(isActive: false);
			_cardSelectObj.SetActiveCharaSelectObj(isActive: false);
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
			int num = -1;
			LoginBonusData partnerData = GetPartnerData(_currentBonusItemRefID);
			bool flag = false;
			int num2 = 0;
			if (partnerData != null)
			{
				flag = partnerData.IsRepeatGet;
				num2 = partnerData.GetID();
			}
			for (int i = 0; i < userData.LoginBonusList.Count; i++)
			{
				UserLoginBonus userLoginBonus = userData.LoginBonusList[i];
				if (num2 == userLoginBonus.ID)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				UserLoginBonus userLoginBonus2 = userData.LoginBonusList[num];
				if (_currentStampNum + _addStampValue >= _currentStampMax)
				{
					userLoginBonus2.IsComplete = true;
					if (partnerData != null && flag)
					{
						uint num3 = userLoginBonus2.Point - userLoginBonus2.Point % (uint)_currentStampMax;
						userLoginBonus2.Point = num3 + (uint)(_currentStampNum + _addStampValue);
						userLoginBonus2.IsComplete = false;
					}
					else
					{
						userLoginBonus2.Point = (uint)_currentStampMax;
					}
					userLoginBonus2.IsCurrent = false;
					int num4 = 1;
					if (partnerData != null)
					{
						switch (partnerData.BonusType)
						{
						case RewardItemType.Partner:
							num4 = partnerData.PartnerId.id;
							if (Singleton<DataManager>.Instance.GetPartner(num4) != null)
							{
								userData.AddCollections(UserData.Collection.Partner, num4, addNewGet: true);
							}
							break;
						case RewardItemType.Character:
							num4 = partnerData.CharacterId.id;
							if (Singleton<DataManager>.Instance.GetChara(num4) != null)
							{
								userData.AddCollections(UserData.Collection.Chara, num4);
							}
							break;
						case RewardItemType.Icon:
							num4 = partnerData.IconId.id;
							if (Singleton<DataManager>.Instance.GetIcon(num4) != null)
							{
								userData.AddCollections(UserData.Collection.Icon, num4, addNewGet: true);
							}
							break;
						case RewardItemType.Plate:
							num4 = partnerData.PlateId.id;
							if (Singleton<DataManager>.Instance.GetPlate(num4) != null)
							{
								userData.AddCollections(UserData.Collection.Plate, num4, addNewGet: true);
							}
							break;
						case RewardItemType.Frame:
							num4 = partnerData.FrameId.id;
							if (Singleton<DataManager>.Instance.GetFrame(num4) != null)
							{
								userData.AddCollections(UserData.Collection.Frame, num4, addNewGet: true);
							}
							break;
						case RewardItemType.Title:
							num4 = partnerData.TitleId.id;
							if (Singleton<DataManager>.Instance.GetTitle(num4) != null)
							{
								userData.AddCollections(UserData.Collection.Title, num4, addNewGet: true);
							}
							break;
						case RewardItemType.MusicNew:
							num4 = partnerData.MusicId.id;
							if (Singleton<DataManager>.Instance.GetMusic(num4) != null)
							{
								userData.AddUnlockMusic(UserData.MusicUnlock.Base, num4);
							}
							break;
						case RewardItemType.Ticket:
						{
							num4 = partnerData.TicketId.id;
							TicketData ticket = Singleton<DataManager>.Instance.GetTicket(num4);
							if (ticket != null)
							{
								userData.AddCollections(UserData.Collection.Ticket, num4, addNewGet: true);
								_ = ticket.ticketKind.id;
							}
							break;
						}
						}
					}
				}
				else
				{
					userLoginBonus2.IsComplete = false;
					if (partnerData != null && flag)
					{
						uint num5 = userLoginBonus2.Point - userLoginBonus2.Point % (uint)_currentStampMax;
						userLoginBonus2.Point = num5 + (uint)(_currentStampNum + _addStampValue);
					}
					else
					{
						userLoginBonus2.Point = (uint)(_currentStampNum + _addStampValue);
					}
					userLoginBonus2.IsCurrent = true;
				}
			}
			else
			{
				UserLoginBonus userLoginBonus3 = new UserLoginBonus();
				userLoginBonus3.ID = num2;
				userLoginBonus3.IsCurrent = true;
				if (_currentStampNum + _addStampValue >= _currentStampMax)
				{
					userLoginBonus3.IsComplete = true;
					if (partnerData != null && flag)
					{
						uint num6 = userLoginBonus3.Point - userLoginBonus3.Point % (uint)_currentStampMax;
						userLoginBonus3.Point = num6 + (uint)(_currentStampNum + _addStampValue);
						userLoginBonus3.IsComplete = false;
					}
					else
					{
						userLoginBonus3.Point = (uint)_currentStampMax;
					}
				}
				else
				{
					userLoginBonus3.IsComplete = false;
					if (partnerData != null && flag)
					{
						uint num7 = userLoginBonus3.Point - userLoginBonus3.Point % (uint)_currentStampMax;
						userLoginBonus3.Point = num7 + (uint)(_currentStampNum + _addStampValue);
					}
					else
					{
						userLoginBonus3.Point = (uint)(_currentStampNum + _addStampValue);
					}
				}
				userData.LoginBonusList.Add(userLoginBonus3);
			}
			if (_previousBonusItemRefID != -1 && _previousBonusItemRefID != _currentBonusItemRefID)
			{
				num = -1;
				partnerData = GetPartnerData(_previousBonusItemRefID);
				num2 = 0;
				if (partnerData != null)
				{
					num2 = partnerData.GetID();
				}
				for (int j = 0; j < userData.LoginBonusList.Count; j++)
				{
					UserLoginBonus userLoginBonus4 = userData.LoginBonusList[j];
					if (num2 == userLoginBonus4.ID)
					{
						num = j;
						break;
					}
				}
				if (num != -1)
				{
					userData.LoginBonusList[num].IsCurrent = false;
				}
			}
			SoundManager.SetPartnerVoiceCue(_monitorID, _EquippedPartnerVoiceID);
			_state = MonitorState.GetStampFadeOutWait;
		}

		private void GetStampFadeOutWait_Update()
		{
			_bonusStampKindInfo.SetActive(value: false);
			_state = MonitorState.Finish;
			if (_nSetStampNum >= _nGetStampNum || !_isCarryOver)
			{
				return;
			}
			_isCarryOver = false;
			bool num = InitializeSelectStampCard();
			_nSelectCardCount++;
			if (!num)
			{
				_nGetStampNum -= _nSetStampNum;
				if (_nGetStampNum <= 0)
				{
					_state = MonitorState.Finish;
				}
			}
			if (_state != MonitorState.Finish && _state == MonitorState.None && _isStayTimer)
			{
				_isEnableTimer = true;
				_isTimerVisible = true;
				_isDecidedOK = true;
				_isTimeUp = false;
				_isCallRestartTimer = true;
				_isInvalidPreSelectLoginBonus = true;
			}
		}

		public override void ViewUpdate()
		{
			_scrollText.ViewUpdate();
			_cardSelectObj.UpdateScrolltext();
			_buttonController.SyncButtonViewUpdate(GameManager.GetGameMSecAdd());
			SyncNewIconViewUpdate(GameManager.GetGameMSecAdd());
			if (_timer > 0)
			{
				_timer--;
			}
			switch (_state)
			{
			case MonitorState.None:
				_state = MonitorState.Init;
				_scrollText.gameObject.SetActive(value: true);
				_scrollText.SetData(CommonMessageID.LoginBonusScrollText.GetName());
				_scrollText.ResetPosition();
				break;
			case MonitorState.Init:
				_isCheckOK = false;
				_isCheckLR = false;
				if (!Singleton<UserDataManager>.Instance.GetUserData(_monitorID).Detail.ContentBit.IsFlagOn(ContentBitID.FirstLoginBonus))
				{
					_state = MonitorState.SelectCardFadeIn;
				}
				else if (IsSkipSelectStampCard())
				{
					_state = MonitorState.SelectCardDecideInit;
				}
				else if (!_isSetCurrentCard)
				{
					_state = MonitorState.SelectCardFadeIn;
				}
				else
				{
					_state = MonitorState.SelectCardDecideInit;
				}
				break;
			case MonitorState.SelectCardFadeIn:
				SelectCardFadeIn_Update();
				break;
			case MonitorState.SelectCardFadeInJudge:
				SelectCardFadeInJudge_Update();
				break;
			case MonitorState.SelectCardFadeInJudgeWait:
				SelectCardFadeInJudgeWait_Update();
				break;
			case MonitorState.SelectCardFadeInWait:
				if (_timer == 0)
				{
					_state = MonitorState.SelectCardWaitInit;
					_timer = 90;
				}
				break;
			case MonitorState.SelectCardWaitInit:
				SelectCardWaitInit_Update();
				break;
			case MonitorState.SelectCardWait:
				SelectCardWait_Update();
				break;
			case MonitorState.SelectCardChangeCategoryJudge:
				SelectCardChangeCategoryJudge_Update();
				break;
			case MonitorState.SelectCardChangeCategoryInit:
				SelectCardChangeCategoryInit_Update();
				break;
			case MonitorState.SelectCardChangeCategoryWait:
				SelectCardChangeCategoryWait_Update();
				break;
			case MonitorState.SelectCardMoveRight:
			case MonitorState.SelectCardMoveLeft:
				SelectCardMove_Update();
				break;
			case MonitorState.SelectCardDetailInit:
				SelectCardDetailInit_Update();
				break;
			case MonitorState.SelectCardDetailInputWait:
				if (_isTimeUp || _timer == 0)
				{
					if (_timer == 0)
					{
						_animGetItemWindow.gameObject.GetComponent<RewardDetail>().SetActiveCloseButton(isActive: true);
					}
					_state = MonitorState.SelectCardDetail;
				}
				break;
			case MonitorState.SelectCardDetail:
				if (_isTimeUp || InputManager.GetTouchPanelAreaAnyDown(monitorIndex))
				{
					_animGetItemWindow.Play("Out", 0, 0f);
					RewardDetail component = _animGetItemWindow.gameObject.GetComponent<RewardDetail>();
					component.PlayanimationCloseButton("Pressed");
					component.SetActiveCloseButton(isActive: false);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_SYS_FIX, monitorIndex);
					_state = MonitorState.SelectCardDetailClose;
				}
				break;
			case MonitorState.SelectCardDetailClose:
				_state = MonitorState.SelectCardWaitInit;
				break;
			case MonitorState.SelectCardDecideInit:
				SelectCardDecideInit_Update();
				break;
			case MonitorState.SelectCardDecide:
				SelectCardDecide_Update();
				break;
			case MonitorState.GetStampFadeIn:
				GetStampFadeIn_Update();
				break;
			case MonitorState.GetStampFadeInWait:
				GetStampFadeInWait_Update();
				break;
			case MonitorState.GetStampOpen:
				GetStampOpen_Update();
				break;
			case MonitorState.GetStampOpenWait:
				GetStampOpenWait_Update();
				break;
			case MonitorState.GetStampAdd:
				GetStampAdd_Update();
				break;
			case MonitorState.GetStampAddWait:
				GetStampAddWait_Update();
				break;
			case MonitorState.GetStampChangeInfo:
				GetStampChangeInfo_Update();
				break;
			case MonitorState.GetStampChangeInfoWait:
				GetStampChangeInfoWait_Update();
				break;
			case MonitorState.GetStampAddJudge:
				GetStampAddJudge_Update();
				break;
			case MonitorState.GetStampAddJudgeWait:
				GetStampAddJudgeWait_Update();
				break;
			case MonitorState.GetItemFadeIn:
				GetItemFadeIn_Update();
				break;
			case MonitorState.GetItemWait:
				isOKTimerZero();
				if (_timer == 0)
				{
					Animator animator = null;
					animator = _animGetItemWindow;
					if (animator != null)
					{
						animator.Play("Out", 0, 0f);
						ResetOKStart();
					}
					_state = MonitorState.GetItemFadeOut;
				}
				CheckGetWindowSkipStart();
				break;
			case MonitorState.GetItemFadeOut:
				GetItemFadeOut_Update();
				break;
			case MonitorState.GetCharacterFadeIn:
				GetCharacterFadeIn_Update();
				break;
			case MonitorState.GetCharacterFadeInWait:
				_sub_count++;
				_state = MonitorState.GetCharacterWait;
				break;
			case MonitorState.GetCharacterWait:
				_sub_count++;
				_state = MonitorState.GetCharacterFadeOut;
				break;
			case MonitorState.GetCharacterFadeOut:
				_sub_count++;
				_state = MonitorState.GetCharacterFadeOutWait1;
				break;
			case MonitorState.GetCharacterFadeOutWait1:
				GetCharacterFadeOutWait1_Update();
				break;
			case MonitorState.GetCharacterFadeOutWait2:
				GetCharacterFadeOutWait2_Update();
				break;
			case MonitorState.GetCharacterFadeOutWait3:
				GetCharacterFadeOutWait3_Update();
				break;
			case MonitorState.EquipCharacterFadeIn:
				EquipCharacterFadeIn_Update();
				break;
			case MonitorState.EquipCharacterFadeInWait:
				EquipCharacterFadeInWait_Update();
				break;
			case MonitorState.EquipCharacterWait1:
				if (_timer == 0)
				{
					OKStart();
					_buttonController.ChangeYesButtonType();
					BackStart();
					_state = MonitorState.EquipCharacterWait2;
					_timer = 6;
				}
				break;
			case MonitorState.EquipCharacterWait2:
				if (_timer == 0)
				{
					_state = MonitorState.EquipCharacterWait3;
					_timer = 300;
				}
				break;
			case MonitorState.EquipCharacterWait3:
				EquipCharacterWait3_Update();
				break;
			case MonitorState.EquipCharacterFadeOut:
				EquipCharacterFadeOut_Update();
				break;
			case MonitorState.EquipCharacterFadeOutWait:
				EquipCharacterFadeOutWait_Update();
				break;
			case MonitorState.SetCharacterFadeIn:
				SetCharacterFadeIn_Update();
				break;
			case MonitorState.SetCharacterFadeInWait:
				SetCharacterFadeInWait_Update();
				break;
			case MonitorState.SetCharacterWait1:
				if (_timer == 0)
				{
					OKStart();
					_buttonController.ChangeSkipButtonType();
					_state = MonitorState.SetCharacterWait2;
					_timer = 6;
				}
				break;
			case MonitorState.SetCharacterWait2:
				if (_timer == 0)
				{
					_state = MonitorState.SetCharacterWait3;
					_timer = 180;
				}
				break;
			case MonitorState.SetCharacterWait3:
				isOKTimerZero();
				if (_timer == 0)
				{
					ResetOKStart();
					_state = MonitorState.SetCharacterFadeOut;
				}
				break;
			case MonitorState.SetCharacterFadeOut:
				SetCharacterFadeOut_Update();
				break;
			case MonitorState.SetCharacterFadeOutWait:
				SetCharacterFadeOutWait_Update();
				break;
			case MonitorState.OverInfoFadeIn:
				OverInfoFadeIn_Update();
				break;
			case MonitorState.OverInfoFadeInWait:
				OverInfoFadeInWait_Update();
				break;
			case MonitorState.OverInfoWaitInit:
				OverInfoFadeWaitInit_Update();
				break;
			case MonitorState.OverInfoWait1:
				OverInfoWait1_Update();
				break;
			case MonitorState.OverInfoWait2:
				OverInfoWait2_Update();
				break;
			case MonitorState.OverInfoFadeOut:
				OverInfoFadeOut_Update();
				break;
			case MonitorState.OverInfoFadeOutWait:
				OverInfoFadeOutWait_Update();
				break;
			case MonitorState.GetStampFadeOut:
				GetStampFadeOut_Update();
				break;
			case MonitorState.GetStampFadeOutWait:
				GetStampFadeOutWait_Update();
				break;
			case MonitorState.Finish:
				_state = MonitorState.End;
				_isStayTimer = false;
				break;
			}
		}

		public bool IsEnd()
		{
			return _state == MonitorState.End;
		}
	}
}
