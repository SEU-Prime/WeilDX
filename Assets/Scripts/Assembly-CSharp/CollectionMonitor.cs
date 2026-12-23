using System.Collections.Generic;
using DB;
using IO;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Manager;
using Manager.MaiStudio;
using UI;
using UI.Common;
using UI.DaisyChainList;
using UnityEngine;
using UnityEngine.UI;
using Util;

public class CollectionMonitor : MonitorBase, ICollectionMonitor
{
	public enum TitleTable
	{
		Collection,
		Shop,
		Partner
	}

	private Color[] _selectorBaseColors;

	[Space]
	[SerializeField]
	private CollectionButtonController _buttonController;

	[Space]
	[SerializeField]
	private CollectionInfoButtonController _buttonInfoController;

	[SerializeField]
	[Header("ChainLists")]
	private CollectionChainList _collectionChainList;

	[Space]
	[SerializeField]
	private GameObject _colletionAcquisitionPlateObj;

	[SerializeField]
	private Transform _collectionAcquisitionParent;

	[SerializeField]
	private GameObject _maiMaileAcquisitionPlateObj;

	[SerializeField]
	private Transform _maiMaileAcquisitionParent;

	[SerializeField]
	private CollectionTabController _collectionTabController;

	[SerializeField]
	private MultipleImage _titleImage;

	[SerializeField]
	private Animator _customInfoAnimController;

	[SerializeField]
	private MultipleImage _customInfoImage;

	[SerializeField]
	private Transform _selectorBackgroundObjectTargetParent;

	[SerializeField]
	private GameObject _originalSelectorBackgroundObject;

	[SerializeField]
	private CanvasGroup _blur;

	[SerializeField]
	private Image _exitInfo;

	[SerializeField]
	private GameObject _partnerRoomObj;

	[SerializeField]
	private Transform _partnerRoomParent;

	[SerializeField]
	private ShopPartnerGetWindow shopPartnerGetWindow;

	[SerializeField]
	private ShopSetPartnerDialog shopSetPartnerDialog;

	[SerializeField]
	private CollectionPreviewDialog collectionPreviewDialog;

	private PartnerRoom _partnerRoom;

	private CollectionAcquisitionPlate _collectionAcquisitionPlate;

	private MaiMaileAcquisitionPlate _maiMaileAcquisitionPlate;

	private ICollectionProcess _process;

	private AssetManager _assetManager;

	private CollectionProcess.SubSequence _prevSubSequence;

	private SelectorBackgroundController _selectorBgController;

	private const string _invokeFirstInfoName = "DisplayInfoButton";

	private float _syncTimer;

	private bool _isAnimation;

	private bool _isStartSlideIn;

	private float _duration;

	private CollectionListAnimationController.AnimationType _animationType;

	public CollectionGenreID _initGenreID = CollectionGenreID.Invalid;

	public bool playingRewardAnim;

	public int rewardCounter;

	public bool cameFromPartnerPresent { get; set; }

	public bool timeUp { get; set; }

	public bool shopPartnerWindowOpened { get; set; }

	public bool partnerRoomRewardWindowOpened { get; set; }

	public List<PartnerClosenessData> newRewardList { get; set; } = new List<PartnerClosenessData>();


	private void Awake()
	{
		_collectionAcquisitionPlate = Object.Instantiate(_colletionAcquisitionPlateObj, _collectionAcquisitionParent).GetComponent<CollectionAcquisitionPlate>();
		_maiMaileAcquisitionPlate = Object.Instantiate(_maiMaileAcquisitionPlateObj, _maiMaileAcquisitionParent).GetComponent<MaiMaileAcquisitionPlate>();
	}

	public void PrevInit(ICollectionProcess collectionProcess, AssetManager manager)
	{
		_process = collectionProcess;
		_assetManager = manager;
	}

	public void SetVisibleTrialUserBlur(bool isActive = true)
	{
		GameObject gameObject = Main.gameObject;
		int childCount = gameObject.transform.childCount;
		gameObject.SetActive(value: true);
		for (int i = 0; i < childCount; i++)
		{
			gameObject.transform.GetChild(i).gameObject.SetActive(value: false);
		}
		_blur.gameObject.SetActive(value: true);
		SetVisibleBlur(isActive);
	}

	public void Initialize(int monIndex, bool active, CollectionProcess.SubSequence subSequence)
	{
		base.Initialize(monIndex, active);
		if (IsActive())
		{
			MechaManager.LedIf[monIndex].ButtonLedReset();
		}
		if (!active)
		{
			Main.gameObject.SetActive(value: false);
			Sub.gameObject.SetActive(value: false);
		}
		_partnerRoom = Object.Instantiate(_partnerRoomObj, _partnerRoomParent).GetComponent<PartnerRoom>();
		_buttonController.intimateButtonPlus = _partnerRoom.GetIntimateButtonPlus();
		_buttonController.intimateButtonMinus = _partnerRoom.GetIntimateButtonMinus();
		_buttonController.Initialize(monIndex);
		_buttonInfoController.Initialize(monIndex);
		if (active)
		{
			_buttonController.SetVisibleImmediate(false, 4);
			_buttonController.SetVisibleImmediate(false, 5);
		}
		_partnerRoom.gameObject.SetActive(value: false);
		SetVisibleBlur(subSequence != CollectionProcess.SubSequence.SelectCollectionType);
		if (active)
		{
			_collectionTabController.Initialize(monIndex);
			_collectionChainList.Initialize();
			_collectionChainList.AdvancedInitialize(_process, _assetManager, monIndex);
			_collectionChainList.Deploy();
			_selectorBgController = Object.Instantiate(_originalSelectorBackgroundObject, _selectorBackgroundObjectTargetParent).GetComponent<SelectorBackgroundController>();
			_selectorBaseColors = new Color[8];
			for (int i = 0; i < 8; i++)
			{
				_selectorBaseColors[i] = Utility.ConvertColor(((CollectionGenreID)i).GetMainColor());
			}
			_collectionAcquisitionPlate.Prepare(CollectionProcess.SubSequence.SelectCollectionType, _process.GetTotalCollectionNum(monIndex));
			if (_process.CurrentColletionType(base.MonitorIndex) == CollectionGenreID.Shop)
			{
				_collectionAcquisitionPlate.gameObject.SetActive(value: false);
				_maiMaileAcquisitionPlate.gameObject.SetActive(value: true);
				UpdateMaiMaileAcquisitionPlateNum();
			}
			else
			{
				_collectionAcquisitionPlate.gameObject.SetActive(value: true);
				_maiMaileAcquisitionPlate.gameObject.SetActive(value: false);
			}
			SetVisibleIndicator(isActive: false);
			SetScrollMessage(CommonMessageID.Scroll_Collection_Top.GetName());
			SetVisibleTitleImage(isActive: true);
			SetVisibleExitImage(isActive: true);
			_customInfoAnimController.gameObject.SetActive(value: true);
			_customInfoAnimController.Play("In");
		}
	}

	public void StartAnimation(CollectionGenreID current, CollectionProcess.SubSequence subSequence)
	{
		SetSelectorBaseColor(current);
		_buttonInfoController.SetVisibleImmediate(false, default(int));
		_buttonController.SetVisibleImmediate(false, 4, 5);
		if (subSequence == CollectionProcess.SubSequence.Information)
		{
			_buttonController.SetVisibleImmediate(false, 0, 1, 2, 3);
			Invoke("DisplayInfoButton", 3f);
		}
		else
		{
			_buttonController.SetVisibleImmediate(false, 3);
			_buttonController.SetVisibleImmediate(true, 2);
			SetSelectionButton();
		}
		if (current == CollectionGenreID.Exit || current == CollectionGenreID.ExitLeft)
		{
			SetVisibleExitImage(isActive: false);
		}
		else
		{
			SetVisibleExitImage(isActive: true);
		}
	}

	public override void ViewUpdate()
	{
		_buttonController.ViewUpdate(GameManager.GetGameMSecAdd());
		UpdateListSlideAnimation();
		_collectionChainList.ViewUpdate();
		UpdateIndicator();
		UpdateScroll();
		_collectionTabController.UpdateButtonAnimation();
	}

	private void UpdateListSlideAnimation()
	{
		if (!_isAnimation)
		{
			return;
		}
		_syncTimer += GameManager.GetGameMSecAdd();
		if (_syncTimer / _duration >= 1f)
		{
			if (!_isStartSlideIn)
			{
				ReDeploy();
				PrepareSlideInAnim(_animationType);
				_isStartSlideIn = true;
				_syncTimer = 0f;
			}
			else
			{
				_isAnimation = false;
			}
		}
	}

	private void ReDeploy()
	{
		_collectionChainList.Deploy();
	}

	public void ReDeployOnShop()
	{
		_collectionChainList.Deploy();
	}

	public void ChangeSubSequence(CollectionProcess.SubSequence subSequence)
	{
		PrepareSlideOutAnim(CollectionListAnimationController.AnimationType.ToUpper);
		SetCollectionAcquisitionPlate(subSequence);
		switch (subSequence)
		{
		case CollectionProcess.SubSequence.SelectCollectionType:
			SetTitleAndInfoImage(TitleTable.Collection);
			if (cameFromPartnerPresent)
			{
				cameFromPartnerPresent = false;
				ReturnCollectionGenreIDFromPartnerRoom(_prevSubSequence);
			}
			else
			{
				ReturnCollectionGenreID(_prevSubSequence);
			}
			break;
		case CollectionProcess.SubSequence.Title:
			CommonCollectionGenreID2Collection();
			SetTitleAndInfoImage(TitleTable.Collection);
			CreateAnnounceMessage(subSequence);
			SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000159, base.MonitorIndex);
			break;
		case CollectionProcess.SubSequence.Icon:
			CommonCollectionGenreID2Collection();
			SetTitleAndInfoImage(TitleTable.Collection);
			CreateAnnounceMessage(subSequence);
			SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000157, base.MonitorIndex);
			break;
		case CollectionProcess.SubSequence.NamePlate:
			CommonCollectionGenreID2Collection();
			SetTitleAndInfoImage(TitleTable.Collection);
			CreateAnnounceMessage(subSequence);
			SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000158, base.MonitorIndex);
			break;
		case CollectionProcess.SubSequence.Prtner:
			if (cameFromPartnerPresent)
			{
				cameFromPartnerPresent = false;
				PartnerCollectionGenreID2Collection();
			}
			else
			{
				CommonCollectionGenreID2Collection();
			}
			SetTitleAndInfoImage(TitleTable.Collection);
			_customInfoImage.ChangeSprite(2);
			CreateAnnounceMessage(subSequence);
			SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000247, base.MonitorIndex);
			break;
		case CollectionProcess.SubSequence.PartnerPresent:
			SetTitleAndInfoImage(TitleTable.Collection);
			_partnerRoom.InPartnerRoom();
			_buttonController.SetVisibleImmediate(false, 4);
			_buttonController.SetVisibleImmediate(false, 5);
			break;
		case CollectionProcess.SubSequence.PartnerPresentConfirm:
			SetTitleAndInfoImage(TitleTable.Collection);
			_partnerRoom.InPartnerDialog();
			break;
		case CollectionProcess.SubSequence.Frame:
			CommonCollectionGenreID2Collection();
			SetTitleAndInfoImage(TitleTable.Collection);
			CreateAnnounceMessage(subSequence);
			SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000253, base.MonitorIndex);
			break;
		}
		_prevSubSequence = subSequence;
	}

	public void InitalizeShopMonitor()
	{
		ShopCollectionGenreID2Collection();
		SetTitleAndInfoImage(TitleTable.Shop);
		CreateAnnounceMessage(CollectionProcess.SubSequence.Shop);
		SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_COLLECTION_MILE_SHOP, base.MonitorIndex);
	}

	public void OutPartnerRoom()
	{
		_partnerRoom.OutPartnerRoom();
	}

	public void OutPartnerRoomDialog()
	{
		_partnerRoom.OutPartnerDialog();
	}

	public void SetPartnerRoomActive(bool active)
	{
		_partnerRoom.gameObject.SetActive(active);
	}

	public void CreatePartner(int id)
	{
		_partnerRoom.CreatePartner(id);
	}

	public void SetPartnerName(string name)
	{
		_partnerRoom.SetPartnerName(name);
	}

	public void SetPresentConfirmMessageText(string name, int presentNum)
	{
		_partnerRoom.SetPresentConfirmMessageText(name, presentNum);
	}

	public void PlayPartnerEmotionEffectOnceTime()
	{
		_partnerRoom.PlayPartnerEmotionEffectOnceTime();
	}

	public void PlayPartnerFunLoopOnceTime()
	{
		_partnerRoom.PlayPartnerFunLoopOnceTime();
	}

	public void PlayPartnerFunStart()
	{
		_partnerRoom.PlayPartnerFunStart();
	}

	public void StartIntimateAnimation(int startNum, int endNum)
	{
		_partnerRoom.StartIntimateAnimation(startNum, endNum);
	}

	public void UpdateDisplayIntimateNumText(int displayIntimateNum)
	{
		_partnerRoom.UpdateDisplayIntimateNumText(displayIntimateNum);
	}

	public void SetCollectionAcquisitionPlate(CollectionProcess.SubSequence subSequence)
	{
		int num = 0;
		bool flag = true;
		_collectionAcquisitionPlate.gameObject.SetActive(value: true);
		_maiMaileAcquisitionPlate.gameObject.SetActive(value: false);
		switch (subSequence)
		{
		case CollectionProcess.SubSequence.SelectCollectionType:
			num = _process.GetTotalCollectionNum(base.MonitorIndex);
			if (_process.CurrentColletionType(base.MonitorIndex) == CollectionGenreID.Shop)
			{
				_collectionAcquisitionPlate.gameObject.SetActive(value: false);
				_maiMaileAcquisitionPlate.gameObject.SetActive(value: true);
			}
			break;
		case CollectionProcess.SubSequence.Title:
			num = _process.GetAllTitleNum(base.MonitorIndex);
			break;
		case CollectionProcess.SubSequence.Icon:
			num = _process.GetAllIconNum(base.MonitorIndex);
			break;
		case CollectionProcess.SubSequence.NamePlate:
			num = _process.GetAllPlateNum(base.MonitorIndex);
			break;
		case CollectionProcess.SubSequence.Prtner:
			num = _process.GetAllPartnerNum(base.MonitorIndex);
			break;
		case CollectionProcess.SubSequence.ShopPartnerGetWindow:
		case CollectionProcess.SubSequence.ShopPartnerSetDialog:
		case CollectionProcess.SubSequence.PartnerPresent:
		case CollectionProcess.SubSequence.PartnerPresentConfirm:
		case CollectionProcess.SubSequence.PartnerPresentReward:
			flag = false;
			break;
		case CollectionProcess.SubSequence.Frame:
			num = _process.GetAllFrameNum(base.MonitorIndex);
			break;
		case CollectionProcess.SubSequence.Shop:
			_collectionAcquisitionPlate.gameObject.SetActive(value: false);
			_maiMaileAcquisitionPlate.gameObject.SetActive(value: true);
			break;
		}
		if (flag)
		{
			_collectionAcquisitionPlate.Prepare(subSequence, num);
			UpdateMaiMaileAcquisitionPlateNum();
		}
		else
		{
			_collectionAcquisitionPlate.gameObject.SetActive(value: false);
			_maiMaileAcquisitionPlate.gameObject.SetActive(value: false);
		}
	}

	public void UpdateMaiMaileAcquisitionPlateNum()
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(base.MonitorIndex);
		if (userData != null)
		{
			_maiMaileAcquisitionPlate.SetMaiMaileNum(userData.Detail.Point);
		}
	}

	public void ScrollInitialCollection()
	{
		_collectionChainList.Scroll(Direction.Left);
		SetScrollCard(isVisible: false);
	}

	public bool ScrollCollectionListRight(bool isLongTap)
	{
		bool result = false;
		if (_collectionChainList.IsCrossBoundary(Direction.Right))
		{
			if (isLongTap)
			{
				ReDeploy();
			}
			else
			{
				PrepareSlideOutAnim(CollectionListAnimationController.AnimationType.ToRight);
				result = true;
			}
			PrepareIndicator();
			_collectionTabController.Change(_process.CurrentCategoryIndex(base.MonitorIndex), Direction.Right);
		}
		else
		{
			_collectionChainList.Scroll(Direction.Right);
		}
		_buttonController.SetAnimationActive(1);
		SetScrollCard(isLongTap);
		return result;
	}

	public bool ScrollCollectionListLeft(bool isLongTap)
	{
		bool result = false;
		if (_collectionChainList.IsCrossBoundary(Direction.Left))
		{
			if (isLongTap)
			{
				ReDeploy();
			}
			else
			{
				PrepareSlideOutAnim(CollectionListAnimationController.AnimationType.ToLeft);
				result = true;
			}
			PrepareIndicator();
			_collectionTabController.Change(_process.CurrentCategoryIndex(base.MonitorIndex), Direction.Left);
		}
		else
		{
			_collectionChainList.Scroll(Direction.Left);
		}
		_buttonController.SetAnimationActive(0);
		SetScrollCard(isLongTap);
		return result;
	}

	public void ScrollCategoryRight()
	{
		_collectionTabController.Change(_process.CurrentCategoryIndex(base.MonitorIndex), Direction.Left);
		_collectionTabController.PressedTabButton(isRight: true);
		PrepareIndicator();
		PrepareSlideOutAnim(CollectionListAnimationController.AnimationType.ToRight);
	}

	public void ScrollCategoryLeft()
	{
		_collectionTabController.Change(_process.CurrentCategoryIndex(base.MonitorIndex), Direction.Right);
		_collectionTabController.PressedTabButton(isRight: false);
		PrepareIndicator();
		PrepareSlideOutAnim(CollectionListAnimationController.AnimationType.ToLeft);
	}

	public void SetScrollCard(bool isVisible)
	{
		_collectionChainList.SetScrollCard(isVisible);
	}

	private void ReturnCollectionGenreID(CollectionProcess.SubSequence subSequence)
	{
		_buttonController.SetVisible(false, 3);
		_buttonController.SetAnimationActive(3);
		if (_process.CurrentColletionType(monitorIndex) == CollectionGenreID.Shop)
		{
			_buttonController.ChangeFlatButtonSymbol(2, 5);
		}
		else
		{
			_buttonController.ChangeFlatButtonSymbol(2, 24);
		}
		_collectionChainList.SetScrollCard(isVisible: false);
		_collectionTabController.PlayOutAnimation();
		SetVisibleIndicator(isActive: false);
		SetCollectionGenreIDListButton(_process.ConvertToCollectionGenreID(subSequence));
		SetSelectorBaseColorWithSubSequenceId(subSequence);
		SetVisibleTitleImage(isActive: true);
		SetVisibleExitImage(isActive: true);
		SetScrollMessage(CommonMessageID.Scroll_Collection_Top.GetName());
		_customInfoAnimController.gameObject.SetActive(value: true);
	}

	private void ReturnCollectionGenreIDFromPartnerRoom(CollectionProcess.SubSequence subSequence)
	{
		_buttonController.ChangeFlatButtonSymbol(2, 24);
		_collectionChainList.SetScrollCard(isVisible: false);
		_collectionTabController.PlayOutAnimation();
		SetVisibleIndicator(isActive: false);
		SetCollectionGenreIDListButton(_process.ConvertToCollectionGenreID(subSequence));
		SetSelectorBaseColorWithSubSequenceId(subSequence);
		SetVisibleTitleImage(isActive: true);
		SetVisibleExitImage(isActive: true);
		SetScrollMessage(CommonMessageID.Scroll_Collection_Top.GetName());
		_customInfoAnimController.gameObject.SetActive(value: true);
	}

	private void CommonCollectionGenreID2Collection()
	{
		_buttonController.SetAnimationActive(2);
		_buttonController.SetVisible(true, 0, 1);
		_buttonController.ChangeFlatButtonSymbol(3, 6);
		_buttonController.ChangeFlatButtonSymbol(2, 20);
		_collectionTabController.CollectionType2Collection(_process.GetTabDatas(base.MonitorIndex), _process.CurrentCategoryIndex(base.MonitorIndex));
		SetVisibleIndicator(isActive: true);
		PrepareIndicator();
		SetVisibleExitImage(isActive: false);
		_customInfoAnimController.gameObject.SetActive(value: true);
	}

	private void PartnerCollectionGenreID2Collection()
	{
		_collectionTabController.CollectionType2Collection(_process.GetTabDatas(base.MonitorIndex), _process.CurrentCategoryIndex(base.MonitorIndex));
		SetVisibleIndicator(isActive: true);
		PrepareIndicator();
		SetVisibleExitImage(isActive: false);
		_customInfoAnimController.gameObject.SetActive(value: true);
	}

	private void ShopCollectionGenreID2Collection()
	{
		_buttonController.SetAnimationActive(2);
		_buttonController.ChangeFlatButtonSymbol(3, 6);
		_buttonController.ChangeFlatButtonSymbol(2, 36);
		_collectionTabController.CollectionType2Collection(_process.GetTabDatas(base.MonitorIndex), _process.CurrentCategoryIndex(base.MonitorIndex));
		SetVisibleIndicator(isActive: true);
		PrepareIndicator();
		SetVisibleExitImage(isActive: false);
		_customInfoAnimController.gameObject.SetActive(value: true);
	}

	public void ChangeButtonImageCollectionToSetDialog()
	{
		_buttonController.SetAnimationActive(2);
		_buttonController.SetVisible(true, 2, 3);
		_buttonController.SetVisible(false, 0, 1);
		_buttonController.ChangeFlatButtonSymbol(2, 2);
		_buttonController.ChangeFlatButtonSymbol(3, 3);
	}

	public void ChangeButtonImageSetDialogToCollection()
	{
		_buttonController.SetVisible(true, 2, 3);
		_buttonController.SetVisible(true, 0, 1);
		_buttonController.ChangeFlatButtonSymbol(2, 20);
		_buttonController.ChangeFlatButtonSymbol(3, 6);
	}

	public void ChangeFlatButtonSymbol(int index, int spriteNum)
	{
		_buttonController.ChangeFlatButtonSymbol(index, spriteNum);
	}

	public void ChangeFlatButtonDefine(int index, int spriteNum)
	{
		_buttonController.ChangeFlatButtonDefine(index, spriteNum);
	}

	public void InPartnerRoomUIOut()
	{
		_buttonController.SetVisible(false, 1, 0, 2, 3);
	}

	public void InPartnerRoomUIIn()
	{
		_buttonController.SetVisible(true, 3);
	}

	public void OutPartnerRoomUiOut()
	{
		if (_buttonController.GetVisible(4))
		{
			_buttonController.SetVisible(false, 4);
		}
		if (_buttonController.GetVisible(5))
		{
			_buttonController.SetVisible(false, 5);
		}
		if (_buttonController.GetVisible(2))
		{
			_buttonController.SetVisible(false, 2);
		}
		if (_buttonController.GetVisible(3))
		{
			_buttonController.SetVisible(false, 3);
		}
	}

	public void SetPresentNumText(int presentNum)
	{
		_partnerRoom.SetPresentNumText(presentNum);
	}

	public void SetIntimateItemNumText(int intimateItemNum)
	{
		_partnerRoom.SetIntimateItemNumText(intimateItemNum);
	}

	public CollectionWindow GetCollectionWindow()
	{
		return _partnerRoom.GetCollectionWindow();
	}

	private void PrepareSlideOutAnim(CollectionListAnimationController.AnimationType animationType)
	{
		_isStartSlideIn = false;
		_animationType = animationType;
		_isAnimation = true;
		_syncTimer = 0f;
	}

	private void PrepareSlideInAnim(CollectionListAnimationController.AnimationType animationType)
	{
		_syncTimer = 0f;
	}

	public void PushDecideButton()
	{
		_buttonController.SetAnimationActive(2);
		ChangeEquipmentIcon();
	}

	public void PushSkipButton()
	{
		_buttonController.SetAnimationActive(3);
	}

	private void ChangeEquipmentIcon()
	{
		_collectionChainList.ChangeEquipmentIcon();
	}

	public void UpdateFavoriteCollection(UserData.Collection collectionType, bool isFavorite)
	{
		_collectionChainList.UpdateFavoriteCollection(collectionType, isFavorite);
	}

	public void SetActiveButtonAnimation(int index)
	{
		_buttonController.SetAnimationActive(index);
	}

	public void SetCollectionGenreIDListButton(CollectionGenreID type)
	{
		switch (type)
		{
		case CollectionGenreID.ExitLeft:
			_buttonController.SetVisible(false, 1);
			break;
		case CollectionGenreID.Exit:
			_buttonController.SetVisible(false, default(int));
			break;
		default:
			_buttonController.SetVisible(true, 0, 1);
			break;
		}
	}

	private void SetSelectorBaseColor(CollectionGenreID id)
	{
		_selectorBgController.SetBackgroundColor(_selectorBaseColors[(int)id]);
		_selectorBgController.Play(SelectorBackgroundController.AnimationType.In);
	}

	public void SetSelectorBaseColorWithoutAnimation(CollectionGenreID id)
	{
		_selectorBgController.SetBackgroundColor(_selectorBaseColors[(int)id]);
	}

	private void SetSelectorBaseColorWithSubSequenceId(CollectionProcess.SubSequence id)
	{
		Color backgroundColor = new Color(1f, 0f, 0f);
		switch (id)
		{
		case CollectionProcess.SubSequence.Title:
			backgroundColor = _selectorBaseColors[1];
			break;
		case CollectionProcess.SubSequence.Icon:
			backgroundColor = _selectorBaseColors[2];
			break;
		case CollectionProcess.SubSequence.NamePlate:
			backgroundColor = _selectorBaseColors[3];
			break;
		case CollectionProcess.SubSequence.Frame:
			backgroundColor = _selectorBaseColors[4];
			break;
		case CollectionProcess.SubSequence.Prtner:
		case CollectionProcess.SubSequence.PartnerPresent:
		case CollectionProcess.SubSequence.PartnerPresentConfirm:
		case CollectionProcess.SubSequence.PartnerPresentReward:
			backgroundColor = _selectorBaseColors[5];
			break;
		case CollectionProcess.SubSequence.Shop:
		case CollectionProcess.SubSequence.ShopPartnerGetWindow:
		case CollectionProcess.SubSequence.ShopPartnerSetDialog:
			backgroundColor = _selectorBaseColors[6];
			break;
		case CollectionProcess.SubSequence.Exit:
			backgroundColor = _selectorBaseColors[7];
			break;
		case CollectionProcess.SubSequence.ExitLeft:
			backgroundColor = _selectorBaseColors[0];
			break;
		}
		_selectorBgController.SetBackgroundColor(backgroundColor);
		_selectorBgController.Play(SelectorBackgroundController.AnimationType.In);
	}

	public void DisplayInfoButton()
	{
		_buttonInfoController.SetVisible(true, default(int));
	}

	public void SetVisibleButton(bool isActive, params int[] indexs)
	{
		_buttonController.SetVisible(isActive, indexs);
	}

	public bool GetVisibleButton(int button)
	{
		return _buttonController.GetVisible(button);
	}

	public ButtonControllerBase.FlatButtonType GetFlatButtonType(int index)
	{
		return _buttonController.GetFlatButtonSymbolType(index);
	}

	public void SetSelectionButton()
	{
		if (_initGenreID == CollectionGenreID.ExitLeft || _initGenreID == CollectionGenreID.Exit)
		{
			if (_initGenreID == CollectionGenreID.ExitLeft)
			{
				_buttonController.SetVisibleImmediate(true, default(int));
				_buttonController.SetVisibleImmediate(false, 1);
			}
			else
			{
				_buttonController.SetVisibleImmediate(false, default(int));
				_buttonController.SetVisibleImmediate(true, 1);
			}
		}
		else
		{
			_buttonController.SetVisibleImmediate(true, default(int));
			_buttonController.SetVisibleImmediate(true, 1);
		}
	}

	public void InformationToCollection()
	{
		if (IsInvoking("DisplayInfoButton"))
		{
			CancelInvoke("DisplayInfoButton");
		}
		else
		{
			_buttonInfoController.SetAnimationActive(0);
			_buttonInfoController.SetVisible(false, default(int));
		}
		_buttonController.SetVisible(true, 2);
		SetSelectionButton();
	}

	public void SetVisibleBlur(bool isActive)
	{
		_blur.alpha = (isActive ? 1 : 0);
	}

	private void UpdateIndicator()
	{
		int index = _process.CurrentCollectionIndex(base.MonitorIndex);
		_selectorBgController.UpdateIndicator(index);
	}

	private void PrepareIndicator()
	{
		int collectionIndex = _process.CurrentCollectionIndex(base.MonitorIndex);
		int num = _process.CurrentCategoryCollectionNum(base.MonitorIndex);
		if (num != 0)
		{
			_selectorBgController.PrepareIndicator(collectionIndex, num);
		}
	}

	private void SetVisibleIndicator(bool isActive)
	{
		_selectorBgController.SetVisibleIndicator(isActive);
	}

	private void CreateAnnounceMessage(CollectionProcess.SubSequence subSequence)
	{
		string scrollMessage = "";
		switch (subSequence)
		{
		case CollectionProcess.SubSequence.Title:
			scrollMessage = CommonMessageID.Scroll_Collection_Title.GetName();
			break;
		case CollectionProcess.SubSequence.Icon:
			scrollMessage = CommonMessageID.Scroll_Collection_Icon.GetName();
			break;
		case CollectionProcess.SubSequence.NamePlate:
			scrollMessage = CommonMessageID.Scroll_Collection_Nameplate.GetName();
			break;
		case CollectionProcess.SubSequence.Prtner:
			scrollMessage = CommonMessageID.Scroll_Collection_Partner.GetName();
			break;
		case CollectionProcess.SubSequence.Frame:
			scrollMessage = CommonMessageID.Scroll_Collection_Frame.GetName();
			break;
		case CollectionProcess.SubSequence.Shop:
			scrollMessage = CommonMessageID.Scroll_Collection_Shop.GetName();
			break;
		}
		SetScrollMessage(scrollMessage);
	}

	private void SetScrollMessage(string message)
	{
		_selectorBgController.SetScrollMessage(message);
	}

	private void UpdateScroll()
	{
		_selectorBgController.UpdateScroll();
	}

	private void SetVisibleTitleImage(bool isActive)
	{
		_titleImage.color = (isActive ? Color.white : Color.clear);
	}

	private void SetTitleAndInfoImage(TitleTable title)
	{
		_titleImage.ChangeSprite((int)title);
		_customInfoImage.ChangeSprite((int)title);
	}

	public void SetVisibleExitImage(bool isActive)
	{
		_exitInfo.color = (isActive ? Color.white : Color.clear);
	}

	public void SetPresentTargetVisable(bool visable)
	{
		_partnerRoom.SetPresentTargetVisable(visable);
	}

	public void SetPresentTargetNum(int num)
	{
		_partnerRoom.SetPresentTargetNum(num);
	}

	public void SetCollectionAcquisitionPlateVisible(bool visible)
	{
		_collectionAcquisitionPlate.gameObject.SetActive(visible);
	}

	public void SetMaiMaileAcquisitionPlateVisible(bool visible)
	{
		_maiMaileAcquisitionPlate.gameObject.SetActive(visible);
	}

	public ShopPartnerGetWindow GetShopPartnerGetWindow()
	{
		return shopPartnerGetWindow;
	}

	public ShopSetPartnerDialog GetShopSetPartnerDialog()
	{
		return shopSetPartnerDialog;
	}

	public CollectionPreviewDialog GetCollectionPreviewDialog()
	{
		return collectionPreviewDialog;
	}
}
