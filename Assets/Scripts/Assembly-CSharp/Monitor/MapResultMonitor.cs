using System;
using System.Collections.Generic;
using System.Linq;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Manager;
using Manager.MaiStudio;
using Manager.MaiStudio.CardTypeName;
using Manager.UserDatas;
using Monitor.LoginBonus;
using Monitor.MapResult;
using Monitor.MapResult.Common;
using Monitor.TicketSelect;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Util;

namespace Monitor
{
	public class MapResultMonitor : MonitorBase
	{
		[Serializable]
		public class Phase2
		{
			public Animator _earth02;

			public Animator _travelGauge01;

			public Image _imgRainbow01;

			public Animator _lockRainbow01;

			public GameObject _objRainbowPin01;

			public GameObject _objRainbowReached01;

			public Animator _travelGauge02;

			public Image _imgRainbow02;

			public Animator _lockRainbow02;

			public GameObject _objRainbowPin02;

			public GameObject _objRainbowReached02;

			public Animator _ground;

			public Animator _restPinMeter;

			public Animator _challengeInfo01;

			[SerializeField]
			private SpriteCounter _lifeNum;

			[SerializeField]
			private GameObject _challengeLevel;

			[SerializeField]
			private TextMeshProUGUI _challengeText01;

			[SerializeField]
			private TextMeshProUGUI _challengeText02;

			[SerializeField]
			private TextMeshProUGUI _stageFailedText;

			[SerializeField]
			private TextMeshProUGUI _taskText01;

			[SerializeField]
			private TextMeshProUGUI _taskText02;

			[SerializeField]
			private TextMeshProUGUI _mapCounterText;

			public Animator _challengeInfo02;

			public GameObject _objTotalMapRunMeter;

			public GameObject _objWalk;

			public BonusWindow _bonusWindow;

			public Animator _totalBonusMeter;

			public GameObject _objTotalBonusMeter;

			public GameObject _objMapStock;

			public Animator _stockWindow;

			public GameObject _blur;

			public Phase2CommonMember m = new Phase2CommonMember();

			public MapStockController _mapStockController;

			public void Initialize(AssetManager manager, List<MapTreasurePinData> list, uint distance, uint total)
			{
				GameObject gameObject = null;
				GameObject gameObject2 = null;
				int num = 0;
				int num2 = 0;
				gameObject = _objWalk;
				gameObject2 = Resources.Load<GameObject>("Common/Prefabs/Derakkuma/UI_CMN_Derakkuma");
				m._Derakkuma2 = UnityEngine.Object.Instantiate(gameObject2);
				m.SetEmpty2Prefab(gameObject, gameObject2, m._Derakkuma2);
				gameObject = m._Derakkuma2.transform.parent.gameObject;
				gameObject.transform.localScale = new Vector3(0.2f, 0.2f, 1f);
				num = 1;
				num2 = 3;
				gameObject = m._Derakkuma2.transform.GetChild(num).gameObject.transform.GetChild(num2).gameObject;
				gameObject2 = Resources.Load<GameObject>("Process/MapResult/Prefabs/Eff_DXFire");
				m._DerakkumaFire = UnityEngine.Object.Instantiate(gameObject2);
				m.SetEmptyPrefab(gameObject, gameObject2, m._DerakkumaFire);
				gameObject = m._DerakkumaFire.transform.parent.gameObject;
				gameObject.transform.localPosition = new Vector3(0f, 300f, 0f);
				gameObject = m._Derakkuma2.transform.parent.gameObject;
				gameObject = gameObject.transform.parent.gameObject;
				gameObject2 = Resources.Load<GameObject>("Process/MapResult/Prefabs/Eff_Derakkuma_Run_01");
				m._DerakkumaSmoke01 = UnityEngine.Object.Instantiate(gameObject2);
				m.SetEmptyPrefab(gameObject, gameObject2, m._DerakkumaSmoke01);
				gameObject2 = Resources.Load<GameObject>("Process/MapResult/Prefabs/Eff_Derakkuma_Run_02");
				m._DerakkumaSmoke02 = UnityEngine.Object.Instantiate(gameObject2);
				m.SetEmptyPrefab(gameObject, gameObject2, m._DerakkumaSmoke02);
				gameObject2 = Resources.Load<GameObject>("Process/MapResult/Prefabs/Eff_Derakkuma_Run_03");
				m._DerakkumaSmoke03 = UnityEngine.Object.Instantiate(gameObject2);
				m.SetEmptyPrefab(gameObject, gameObject2, m._DerakkumaSmoke03);
				m._DerakkumaSmoke01.SetActive(value: false);
				m._DerakkumaSmoke02.SetActive(value: false);
				m._DerakkumaSmoke03.SetActive(value: false);
				m._DerakkumaSmoke = null;
				m._isEndPinClear = false;
				m._isReleasePinOver = false;
				m._isGetNewCharacter = false;
				m._isInfinityLimitOver = false;
				m._isInfinityLastPinOver = false;
				_challengeText01.text = CommonMessageID.MapResultInfoChallenge01.GetName();
				_challengeText02.text = CommonMessageID.MapResultInfoChallenge02.GetName();
				_stageFailedText.text = CommonMessageID.MapResultInfoStageFailed.GetName();
				_taskText01.text = CommonMessageID.MapResultInfoTask01.GetName();
				_taskText02.text = CommonMessageID.MapResultInfoTask02.GetName();
				_mapCounterText.text = CommonMessageID.RegionalSelectTotalDistancce.GetName() + " :";
				_mapStockController = _objMapStock.GetComponent<MapStockController>();
				_mapStockController.Init();
			}

			public void SetLifeInfo(int challenge_id)
			{
				uint num = 100u;
				uint index = 3u;
				int num2 = 3;
				bool flag = false;
				if (challenge_id != -1)
				{
					ChallengeDetail challengeDetail = ChallengeManager.GetChallengeDetail(challenge_id);
					if (challengeDetail.isEnable)
					{
						num = (uint)challengeDetail.startLife;
						index = (uint)challengeDetail.unlockDifficulty;
						num2 = challengeDetail.nextRelaxDay;
						flag = challengeDetail.infoEnable;
					}
				}
				string text = num.ToString("D000");
				if (num > 999)
				{
					text = "999";
				}
				_lifeNum.ChangeText(text);
				if (num < 100)
				{
					_lifeNum.FrameList[2].Scale = 0f;
					if (num < 10)
					{
						_lifeNum.FrameList[1].Scale = 0f;
					}
				}
				MultipleImage component = _challengeLevel.GetComponent<MultipleImage>();
				if (component != null)
				{
					component.ChangeSprite((int)index);
				}
				if (_challengeText02 != null)
				{
					if (flag)
					{
						_challengeText02.text = CommonMessageID.MapResultInfoChallenge02.GetName().Replace(CommonMessageID.MapResultInfoChallenge02Replace.GetName(), num2.ToString());
					}
					else
					{
						_challengeText02.text = "";
					}
				}
			}
		}

		[Serializable]
		public class Phase3
		{
			public GameObject _blur;

			public Animator _party;

			[SerializeField]
			private GameObject _levelUpWindowPrefab;

			public GameObject _levelUpInfo;

			[SerializeField]
			private GameObject _awakeWindowPrefab;

			public GameObject _awakeUIInfo;

			[SerializeField]
			private GameObject _rebornStarWindowPrefab;

			public GameObject _rebornStarUIInfo;

			public Animator _levelBonusAddInfo;

			public Animator _levelNum;

			public SpriteCounter _totalLevelNum01;

			public SpriteCounter _totalLevelNum02;

			public GameObject _icons;

			public Phase3CommonMember m = new Phase3CommonMember();

			public void Initialize(AssetManager manager, GameObject obj, List<UserChara> info, Table card_type, float ticket_rate)
			{
				m.Initialize(manager, obj, info, card_type, ticket_rate);
			}

			public void SetTotalLevelInfo(int ref_id)
			{
				uint num = m._dispInfo[ref_id].total;
				string text = "0";
				string text2 = "0";
				if (num > 99)
				{
					num = 99u;
				}
				if (num < 10)
				{
					text2 = num.ToString("0");
					_totalLevelNum01.gameObject.SetActive(value: false);
					_totalLevelNum02.gameObject.SetActive(value: true);
					_totalLevelNum02.ChangeText(text2);
					return;
				}
				uint num2 = num / 10;
				uint num3 = num % 10;
				text = num2.ToString("0");
				text2 = num3.ToString("0");
				_totalLevelNum01.gameObject.SetActive(value: true);
				_totalLevelNum01.ChangeText(text);
				_totalLevelNum02.gameObject.SetActive(value: true);
				_totalLevelNum02.ChangeText(text2);
			}

			public GameObject GetLevelUpWindowPrefab()
			{
				return _levelUpWindowPrefab;
			}

			public GameObject GetAwakeWindowPrefab()
			{
				return _awakeWindowPrefab;
			}

			public GameObject GetRebornStarWindowPrefab()
			{
				return _rebornStarWindowPrefab;
			}
		}

		private enum MonitorState
		{
			None,
			Phase2FadeIn,
			Phase2DerakkumaFadeIn,
			Phase2DerakkumaFadeInWait,
			Phase2RainbowReachedChallengePreJudge,
			Phase2RainbowReachedChallengeClearUnlockRainbow,
			Phase2RainbowReachedChallengeClearFadeIn,
			Phase2RainbowReachedChallengeClearFadeInWait,
			Phase2RainbowReachedChallengeClear,
			Phase2RainbowReachedChallengeClearNoWait,
			Phase2RainbowReachedChallengeClearWait,
			Phase2RainbowReachedChallengeClearFadeOut,
			Phase2RainbowReachedChallengeClearFadeOutWait,
			Phase2RainbowReachedChallengeFailedFadeIn,
			Phase2RainbowReachedChallengeFailedFadeInWait,
			Phase2RainbowReachedChallengeFailedFadeOut,
			Phase2RainbowReachedChallengeFailedFadeOutWait,
			Phase2GetBonusFadeIn,
			Phase2GetBonusFadeInWait,
			Phase2BonusMeterFadeIn,
			Phase2BonusMeterFadeInWait,
			Phase2GetBonusIconFadeInPreInit,
			Phase2GetBonusIconFadeIn,
			Phase2GetBonusIconFadeInWait,
			Phase2GetBonusIconFadeOut,
			Phase2GetBonusIconFadeOutWait,
			Phase2MoveBonusMiniIcon,
			Phase2MoveBonusMiniIconWait,
			Phase2GetBonusIconJudge,
			Phase2GetStockSet,
			Phase2GetStockInWait,
			Phase2GetStockUpdateWait,
			Phase2GetStockUpdate,
			Phase2GetStockOut,
			Phase2GetBonusFadeOut,
			Phase2GetBonusFadeOutWait,
			Phase2MeterFadeIn,
			Phase2MeterFadeInWait,
			Phase2AddRainbow,
			Phase2AddRainbowWait,
			Phase2RainbowReachedOtomodachiFadeIn,
			Phase2RainbowReachedOtomodachiFadeInWait,
			Phase2RainbowReachedOtomodachiFadeOut,
			Phase2RainbowReachedOtomodachiFadeOutWait,
			Phase2RainbowReached,
			Phase2RainbowReachedWait,
			Phase2RainbowReachedChallengePostJudge,
			Phase2RainbowReachedChallengeFadeIn,
			Phase2RainbowReachedChallengeFadeInWait,
			Phase2RainbowReachedChallengeInfo01FadeIn,
			Phase2RainbowReachedChallengeInfo01FadeInWait,
			Phase2RainbowReachedChallengeInfo01FadeOut,
			Phase2RainbowReachedChallengeInfo01FadeOutWait,
			Phase2RainbowReachedChallengeInfo02FadeIn,
			Phase2RainbowReachedChallengeInfo02FadeInWait,
			Phase2RainbowReachedChallengeInfo02FadeOut,
			Phase2RainbowReachedChallengeInfo02FadeOutWait,
			Phase2RainbowReachedGetPrizeFadeIn,
			Phase2RainbowReachedGetPrizeFadeInWait,
			Phase2RainbowReachedGetPrizeFadeOut,
			Phase2RainbowReachedGetPrizeFadeOutWait,
			Phase2NextRainbow,
			Phase2MapClearStockWait,
			Phase2NextRainbowWait,
			Phase2NextRainbowJudge,
			Phase2MapClearFadeIn,
			Phase2MapClearFadeInWait,
			Phase2MapClearFadeOut,
			Phase2MapClearFadeOutWait,
			Phase2MapClearCollectionFadeIn,
			Phase2MapClearCollectionFadeInWait,
			Phase2MapClearCollectionGet,
			Phase2MapClearCollectionGetWait,
			Phase2MapClearCollectionFadeOut,
			Phase2MapClearCollectionFadeOutWait,
			Phase2MapClearGateGetWait,
			Phase2MapClearGateFadeOut,
			Phase2MapClearGateFadeOutWait,
			Phase2MapReleaseFadeIn,
			Phase2MapReleaseFadeInWait,
			Phase2MapReleaseFadeOut,
			Phase2MapReleaseFadeOutWait,
			Phase2MapReleaseJudge,
			Phase2RainbowFadeOut,
			Phase2RainbowFadeOutWait,
			Phase2TotalMapRunFadeIn,
			Phase2TotalMapRunFadeInWaitJudge,
			Phase2TotalMapRunFadeInWaitJudgeWait,
			Phase2TotalMapRunWait,
			Phase2FadeOut,
			Phase2FadeOutWait,
			Phase3FadeIn,
			Phase3LevelUpInfoFadeIn,
			Phase3LevelUpInfoFadeInWait,
			Phase3LevelUpInfoFadeOut,
			Phase3LevelUpInfoFadeOutWait,
			Phase3LevelBonusAddInfoFadeIn,
			Phase3LevelBonusAddInfoFadeInWait,
			Phase3LevelBonusIconFadeIn,
			Phase3LevelBonusIconFadeInWait,
			Phase3LevelBonusIconFadeOut,
			Phase3LevelBonusIconFadeOutWait,
			Phase3MoveLevelBonusMiniIcon,
			Phase3MoveLevelBonusMiniIconWait,
			Phase3LevelBonusIconJudge,
			Phase3LevelBonusAddInfoFadeOut,
			Phase3LevelBonusAddInfoFadeOutWait,
			Phase3LevelBonusAddInfoNext,
			Phase3AddAwake,
			Phase3AddAwakeWait,
			Phase3AwakeReached,
			Phase3AwakeReachedWait,
			Phase3NextAwake,
			Phase3NextAwakeWait,
			Phase3NextAwakeJudge,
			Phase3AwakeInfo,
			Phase3AwakeInfoFadeIn,
			Phase3AwakeInfoFadeInWait,
			Phase3AwakeInfoFadeOut,
			Phase3AwakeInfoFadeOutWait,
			Phase3AwakeInfoJudge,
			Phase3ReincarnatedFadeIn,
			Phase3ReincarnatedFadeInWait,
			Phase3ReincarnatedFadeOut,
			Phase3ReincarnatedJudge,
			Phase3PreFadeOutJudge,
			Phase3PreFadeOutJudgeWait,
			Phase3PreFadeOut,
			Phase3FadeOut,
			Phase3FadeOutWait,
			Finish,
			End
		}

		public enum InfoWindowState
		{
			None,
			Open,
			OpenWait,
			Wait,
			Close,
			CloseWait,
			End
		}

		public enum BackGroundType
		{
			Default,
			Special,
			End
		}

		public enum BonusIconTicketTexID
		{
			NO_TICKET,
			FREE_1_5,
			PAID_2,
			PAID_3,
			PAID_4,
			PAID_5,
			PAID_6,
			EVENT_5,
			LINK,
			SHOP_WEEKLY,
			SHOP_CHARA
		}

		[SerializeField]
		private MapResultButtonController _buttonController;

		[SerializeField]
		private Phase2 _phase2;

		[SerializeField]
		private Phase3 _phase3;

		private MonitorState _state = MonitorState.End;

		private int _timer;

		private int _sub_count;

		private bool _isBlockingSE;

		private SoundManager.PlayerID _loopSE1;

		private SoundManager.PlayerID _loopSE2;

		private bool _isSetLoopSE1;

		private bool _isSetLoopSE2;

		public AssetManager _assetManager;

		public bool _isEntry;

		public bool _isGuest;

		public bool _isNeedAwake;

		public bool _isTrial;

		private List<UserMapData> _dataListUserMap = new List<UserMapData>();

		private List<StringID> _dataListBonusMusicID = new List<StringID>();

		private List<MapTreasurePinData> _listPinInfo = new List<MapTreasurePinData>();

		private int _mapID;

		private int _musicID;

		private UserMapData _userMap;

		private MapData _mapData;

		private List<UserChara> _charaInfo = new List<UserChara>();

		private List<uint> _charaBaseV = new List<uint>();

		private UserData _userData;

		private int _monitorID;

		private List<int> _otomodachiMusicID = new List<int>();

		public bool _isCheckSkip;

		public bool _isSkip;

		private uint _count;

		private bool _isEnableSkip;

		private int _DispGetWindowTime = 300;

		private int _DispMapClearTime = 600;

		private int _DispGetGateTime = 600;

		private int _DispTotalMapRunTime = 30;

		private uint _current;

		private uint _total;

		private bool _isCardPass;

		private Table _cardPassType;

		private bool _isBossMusic;

		private bool _isEnableRainbow;

		public bool _isDispInfoWindow1;

		public bool _isDispInfoWindow2;

		public bool _isCallVoice;

		public bool _isInfoWindowVoice;

		[SerializeField]
		private MultipleImage _earthImage;

		[SerializeField]
		private Image _groundImage;

		[SerializeField]
		private RawImage _bgImage;

		[SerializeField]
		private KaleidxScopeDialog kaleidxScopeDialog;

		public InfoWindowState _info_state;

		public uint _info_timer;

		private int _ticketID;

		private float _ticketLevelUpRate = 1f;

		private BonusIconTicketTexID _levelBonusIconTicketTexID;

		private bool _isSpecialMap;

		public bool IsSpecialMap => _isSpecialMap;

		public void SkipAnim(InputManager.ButtonSetting button)
		{
			if (_isCheckSkip && !_isSkip)
			{
				_buttonController.SetAnimationActive(0);
				_isSkip = true;
			}
		}

		public void SetAssetManager(AssetManager manager)
		{
			_assetManager = manager;
		}

		public GameObject GetBlurObject()
		{
			return _phase2._earth02.gameObject.transform.parent.gameObject.gameObject.transform.parent.gameObject.gameObject.transform.parent.gameObject.transform.GetChild(2).gameObject;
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

		private void SetEarthImage()
		{
			int num = (_isSpecialMap ? 1 : 0);
			_earthImage.ChangeSprite(num);
			_groundImage.color = CommonScriptable.GetColorSetting().GameMapResultBackGround[num];
			_bgImage.color = CommonScriptable.GetColorSetting().GameMapResultBackGround[num];
		}

		private void InitTreasurePinData()
		{
			foreach (MapTreasureExData treasureExData in _mapData.TreasureExDatas)
			{
				foreach (MapTreasurePinData item in _listPinInfo)
				{
					if (treasureExData.Distance == item.Distance)
					{
						_listPinInfo.Remove(item);
						break;
					}
				}
				MapTreasurePinData mapTreasurePinData = new MapTreasurePinData();
				mapTreasurePinData.SetData(treasureExData.Distance, treasureExData.Flag, treasureExData.TreasureId);
				_listPinInfo.Add(mapTreasurePinData);
				if (treasureExData.SubParam1 > 0 && treasureExData.SubParam2 > 0)
				{
					int num = 1;
					do
					{
						mapTreasurePinData = new MapTreasurePinData();
						mapTreasurePinData.SetData(treasureExData.Distance + treasureExData.SubParam1 * num, treasureExData.Flag, treasureExData.TreasureId);
						_listPinInfo.Add(mapTreasurePinData);
						num++;
					}
					while (treasureExData.Distance + treasureExData.SubParam1 * num <= treasureExData.SubParam2);
				}
			}
			if (_mapData.TreasureExDatas.Count > 0 && _mapData.TreasureExDatas[0].Distance != 0)
			{
				MapTreasurePinData mapTreasurePinData2 = new MapTreasurePinData();
				MapTreasureExData mapTreasureExData = _mapData.TreasureExDatas[0];
				mapTreasurePinData2.SetData(mapTreasureExData.Distance, mapTreasureExData.Flag, mapTreasureExData.TreasureId);
				_listPinInfo.Insert(0, mapTreasurePinData2);
			}
			_listPinInfo.Sort((MapTreasurePinData x, MapTreasurePinData y) => x.Distance - y.Distance);
		}

		public override void Initialize(int monIndex, bool active)
		{
			_monitorID = monIndex;
			base.Initialize(_monitorID, active);
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
			int num = 0;
			num = userData.MapList.Count;
			for (int i = 0; i < num; i++)
			{
				UserMapData userMapData = new UserMapData();
				userMapData = userData.MapList[i];
				_dataListUserMap.Add(userMapData);
			}
			_isEntry = userData.IsEntry;
			_isGuest = userData.IsGuest();
			_isTrial = userData.IsTrial();
			if (_isTrial)
			{
				_isEntry = false;
			}
			if (_isTrial || _isGuest)
			{
				int siblingIndex = _buttonController.gameObject.transform.GetSiblingIndex();
				_buttonController.gameObject.transform.SetSiblingIndex(siblingIndex + 1);
			}
			_mapID = userData.Detail.SelectMapID;
			_isSpecialMap = GameManager.IsSpecialMap(_mapID);
			SetEarthImage();
			_musicID = 0;
			if (Singleton<GamePlayManager>.Instance.GetDebugGameScore(_monitorID) == null)
			{
				_musicID = GameManager.SelectMusicID[_monitorID];
			}
			else
			{
				_musicID = Singleton<GamePlayManager>.Instance.GetDebugGameScore(_monitorID).GameScoreData[GameManager.MusicTrackNumber - 1].Score.id;
			}
			if (_dataListUserMap.Count == 0 || !_isEntry || _isGuest)
			{
				GameObject obj = _phase2._earth02.gameObject.transform.parent.gameObject.gameObject.transform.parent.gameObject.gameObject.transform.parent.gameObject;
				obj.transform.GetChild(0).gameObject.SetActive(value: false);
				obj.transform.GetChild(1).gameObject.SetActive(value: false);
				_state = MonitorState.End;
				return;
			}
			int num2 = 0;
			foreach (KeyValuePair<int, MapData> mapData3 in Singleton<DataManager>.Instance.GetMapDatas())
			{
				int key = mapData3.Key;
				_ = mapData3.Value;
				num2 += key;
			}
			num2 *= 2;
			int num3 = userData.MapList.FindIndex((UserMapData m) => m.ID == _mapID);
			if (_dataListUserMap.Count == 0 || num3 < 0)
			{
				KeyValuePair<int, MapData> keyValuePair = Singleton<DataManager>.Instance.GetMapDatas().First();
				_mapID = keyValuePair.Key;
				userData.Detail.SelectMapID = keyValuePair.Key;
				MapData mapData = Singleton<DataManager>.Instance.GetMapData(_mapID);
				List<int> list = new List<int>();
				for (int j = 0; j < mapData.ReleaseConditionIds.list.Count; j++)
				{
					list.Add(mapData.ReleaseConditionIds.list[j].id);
				}
				UserMapData userMapData2 = new UserMapData();
				userMapData2.ID = _mapID;
				userMapData2.CharaColorKey = mapData.ColorId.id;
				Color24 color = Singleton<DataManager>.Instance.GetMapColorData(mapData.ColorId.id).Color;
				float r = (float)(int)color.R / 255f;
				float g = (float)(int)color.G / 255f;
				float b = (float)(int)color.B / 255f;
				userMapData2.MapColor = new Color(r, g, b, 1f);
				userMapData2.ReleaseIds = list;
				userMapData2.Name = mapData.name.str;
				_dataListUserMap.Add(userMapData2);
				num3 = 0;
			}
			_userMap = _dataListUserMap[num3];
			_mapData = Singleton<DataManager>.Instance.GetMapData(_mapID);
			_isEnableRainbow = true;
			if (_mapData.IsInfinity || _isSpecialMap)
			{
				_isEnableRainbow = false;
			}
			_userData = Singleton<UserDataManager>.Instance.GetUserData(_monitorID);
			int num4 = _userData.MapList.FindIndex((UserMapData m) => m.ID == _mapID);
			if (num4 < 0)
			{
				num4 = 0;
			}
			_current = _userData.MapList[num4].Distance;
			_phase2.m._nextOtomodachiDistance = 0u;
			_phase2.m._nextOtomodachiInsertID = -1;
			_phase2.m._nextOtomodachiOriginalMapTresureID = -1;
			_phase2.m._nextOtomodachiNothing = false;
			_phase2.m._monitorID = _monitorID;
			List<int> list2 = new List<int>();
			List<uint> list3 = new List<uint>();
			uint num5 = 0u;
			foreach (var item in _mapData.TreasureExDatas.Select((MapTreasureExData value, int index) => new { value, index }))
			{
				if (item.value.SubParam1 > 0 || item.value.SubParam2 > 0)
				{
					list2.Add(item.index);
				}
			}
			if (list2.Count > 0)
			{
				foreach (var item2 in list2.Select((int value, int index) => new { value, index }))
				{
					int value2 = item2.value;
					uint distance = (uint)_mapData.TreasureExDatas[value2].Distance;
					uint num6 = (uint)_mapData.TreasureExDatas[value2].SubParam1;
					uint num7 = (uint)_mapData.TreasureExDatas[value2].SubParam2;
					uint num8 = 0u;
					if ((int)num6 <= 0)
					{
						num6 = 0u;
					}
					if ((int)num7 <= 0)
					{
						num7 = 0u;
					}
					uint num9 = 0u;
					uint num10 = 0u;
					num9 = num6;
					num10 = 0u;
					if (num9 != 0 && _current >= distance)
					{
						uint num11 = _current - distance;
						num10 = num11 / num9;
						num10 = ((num11 % num9 == 0) ? (num10 + 1) : (num10 + 1));
					}
					num8 = num10 * num9;
					if (num8 != 0)
					{
						int num12 = -1;
						foreach (var item3 in _mapData.TreasureExDatas.Select((MapTreasureExData value, int index) => new { value, index }))
						{
							if (item3.value.Distance == num8 + distance)
							{
								num12 = item3.index;
								break;
							}
						}
						while (num12 >= 0)
						{
							num10++;
							num8 = num10 * num9;
							if (num8 > _phase2.m._limitDistanceMax || num8 + distance > _phase2.m._limitDistanceMax)
							{
								num12 = -1;
								num8 = 0u;
								break;
							}
							num12 = -1;
							foreach (var item4 in _mapData.TreasureExDatas.Select((MapTreasureExData value, int index) => new { value, index }))
							{
								if (item4.value.Distance == num8 + distance)
								{
									num12 = item4.index;
									break;
								}
							}
						}
					}
					if (num8 != 0)
					{
						num8 += distance;
						if (num8 >= _phase2.m._limitDistanceMax)
						{
							num8 = 0u;
						}
						if (num7 != 0 && num8 > num7)
						{
							num8 = 0u;
						}
					}
					int count = _userData.MapList.Count;
					count--;
					if (count >= 0 && !_mapData.IsInfinity)
					{
						uint distance2 = _userData.MapList[count].Distance;
						if (num8 >= distance2)
						{
							num8 = 0u;
						}
					}
					if (_current < (uint)_mapData.TreasureExDatas[value2].Distance)
					{
						num8 = 0u;
					}
					list3.Add(num8);
				}
			}
			int num13 = -1;
			if (list2.Count > 0)
			{
				list2.Reverse();
				list3.Reverse();
				uint num14 = _phase2.m._limitDistanceMax;
				foreach (var item5 in list2.Select((int value, int index) => new { value, index }))
				{
					_ = item5.value;
					int index2 = item5.index;
					uint num15 = list3[index2];
					if (num15 != 0 && num15 < num14 && num15 > _current)
					{
						num14 = num15;
						num13 = index2;
					}
				}
				if (num14 != 0 && num14 <= _phase2.m._limitDistanceMax)
				{
					num5 = num14;
				}
				else
				{
					num13 = -1;
				}
			}
			if (num5 != 0)
			{
				_phase2.m._nextOtomodachiDistance = num5;
				if (num13 != -1)
				{
					_phase2.m._nextOtomodachiOriginalMapTresureID = list2[num13];
				}
				else
				{
					_phase2.m._nextOtomodachiDistance = 0u;
				}
			}
			if (num5 == 0)
			{
				_phase2.m._nextOtomodachiDistance = 0u;
			}
			InitTreasurePinData();
			num = _mapData.TreasureExDatas.Count;
			if (_phase2.m._nextOtomodachiDistance != 0)
			{
				for (int k = 0; k < num; k++)
				{
					if (_mapData.TreasureExDatas[k].Distance >= _phase2.m._nextOtomodachiDistance && _phase2.m._nextOtomodachiInsertID == -1 && (uint)_mapData.TreasureExDatas[k].Distance >= _phase2.m._nextOtomodachiDistance)
					{
						_phase2.m._nextOtomodachiInsertID = _listPinInfo.Count - 1;
					}
				}
				if (_phase2.m._nextOtomodachiInsertID == -1)
				{
					_phase2.m._nextOtomodachiInsertID = _listPinInfo.Count - 1;
				}
			}
			else
			{
				_ = _mapData.IsInfinity;
			}
			MapBonusMusicData mapBonusMusicData = Singleton<DataManager>.Instance.GetMapBonusMusicData(_mapData.BonusMusicId.id);
			num = mapBonusMusicData.MusicIds.list.Count;
			for (int l = 0; l < num; l++)
			{
				StringID stringID = new StringID();
				stringID = mapBonusMusicData.MusicIds.list[l];
				_dataListBonusMusicID.Add(stringID);
				MusicData otherMusic = Singleton<DataManager>.Instance.GetOtherMusic(stringID.id);
				if (otherMusic != null)
				{
					_dataListBonusMusicID.Add(otherMusic.name);
				}
			}
			int num16 = -1;
			switch (_monitorID)
			{
			case 0:
				num16 = 1;
				break;
			case 1:
				num16 = 0;
				break;
			}
			if (num16 >= 0)
			{
				UserData userData2 = Singleton<UserDataManager>.Instance.GetUserData(num16);
				if (userData2.IsEntry && !userData2.IsGuest() && !userData2.IsTrial())
				{
					int selectMapID = userData2.Detail.SelectMapID;
					MapData mapData2 = Singleton<DataManager>.Instance.GetMapData(selectMapID);
					MapBonusMusicData mapBonusMusicData2 = Singleton<DataManager>.Instance.GetMapBonusMusicData(mapData2.BonusMusicId.id);
					num = mapBonusMusicData2.MusicIds.list.Count;
					for (int n = 0; n < num; n++)
					{
						StringID stringID2 = new StringID();
						stringID2 = mapBonusMusicData2.MusicIds.list[n];
						_dataListBonusMusicID.Add(stringID2);
						MusicData otherMusic2 = Singleton<DataManager>.Instance.GetOtherMusic(stringID2.id);
						if (otherMusic2 != null)
						{
							_dataListBonusMusicID.Add(otherMusic2.name);
						}
					}
				}
			}
			int num17 = -1;
			GameScoreList[] gameScores = Singleton<GamePlayManager>.Instance.GetGameScores(monitorIndex);
			foreach (GameScoreList score in gameScores)
			{
				num17 = _dataListBonusMusicID.FindIndex((StringID m) => m.id == score.SessionInfo.musicId);
				if (num17 >= 0)
				{
					break;
				}
			}
			_state = MonitorState.None;
			int[] charaSlot = userData.Detail.CharaSlot;
			int num19 = 0;
			for (int num20 = 0; num20 < charaSlot.Length; num20++)
			{
				if (charaSlot[num20] > 0)
				{
					CharaData data = Singleton<DataManager>.Instance.GetChara(charaSlot[num20]);
					UserChara userChara = userData.CharaList.Find((UserChara a2) => a2.ID == data.GetID());
					bool matchColor = userData.Detail.IsMatchColor(_monitorID, userChara.ID);
					bool leader = false;
					if (num19 == 0)
					{
						leader = true;
					}
					bool isInfinity = Singleton<DataManager>.Instance.GetMapData(Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).Detail.SelectMapID).IsInfinity;
					bool reincarnated = userChara.Reincarnation != 0;
					uint movementParam = userChara.GetMovementParam(matchColor, leader, isInfinity, reincarnated);
					movementParam *= 1000;
					UserChara userChara2 = new UserChara();
					userChara2 = userChara;
					_charaInfo.Add(userChara2);
					_charaBaseV.Add(movementParam);
					num19++;
				}
			}
			_cardPassType = Table.OutOfEffect;
			UserDetail detail = userData.Detail;
			_cardPassType = (Table)detail.CardType;
			if (Singleton<MapMaster>.Instance.TicketID != null)
			{
				_ticketID = Singleton<MapMaster>.Instance.TicketID[_monitorID];
			}
			if (_ticketID > 0)
			{
				bool flag = false;
				TicketData ticketData = null;
				int num18 = _ticketID;
				if ((uint)(num18 - -1) <= 1u)
				{
					flag = true;
				}
				if (!flag)
				{
					ticketData = Singleton<DataManager>.Instance.GetTicket(_ticketID);
					if (ticketData != null)
					{
						switch ((int)TicketSelectMonitor.ConvertTicketKind(ticketData))
						{
						case -1:
						case 0:
							_ticketLevelUpRate = 1f;
							break;
						case 1:
						case 2:
						case 3:
						case 4:
						case 5:
						case 6:
							if ((float)ticketData.charaMagnification < 1f)
							{
								_ticketLevelUpRate = 1f;
							}
							else
							{
								_ticketLevelUpRate = (float)ticketData.charaMagnification / 100f;
							}
							break;
						}
					}
				}
			}
			_phase3.Initialize(_assetManager, _phase3._party.gameObject, _charaInfo, _cardPassType, _ticketLevelUpRate);
			uint num21 = 0u;
			foreach (var item6 in _charaBaseV.Select((uint value, int index) => new { value, index }))
			{
				num21 += item6.value;
			}
			if (_charaInfo.Count > 0)
			{
				BounusIconDispInfo bounusIconDispInfo = new BounusIconDispInfo();
				bounusIconDispInfo.ID = _charaInfo[0].ID;
				bounusIconDispInfo.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo.bonusKind = BounusIconDispInfo.BonusKind.BonusKindChara;
				bounusIconDispInfo.point = num21;
				bounusIconDispInfo.addPoint = num21;
				_phase2.m._dispInfo.Add(bounusIconDispInfo);
			}
			else
			{
				BounusIconDispInfo bounusIconDispInfo2 = new BounusIconDispInfo();
				bounusIconDispInfo2.ID = _charaInfo[0].ID;
				bounusIconDispInfo2.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo2.bonusKind = BounusIconDispInfo.BonusKind.BonusKindChara;
				bounusIconDispInfo2.point = num21;
				bounusIconDispInfo2.addPoint = num21;
				_phase2.m._dispInfo.Add(bounusIconDispInfo2);
			}
			BounusIconDispInfo.RankKind iD = BounusIconDispInfo.RankKind.RankKindNone;
			int num22 = 0;
			bool flag2 = false;
			if (!flag2)
			{
				switch (GameManager.PlayResultParams[monitorIndex].GetSyncflagID())
				{
				case PlaySyncflagID.ChainLow:
					iD = BounusIconDispInfo.RankKind.RankKindFullSync;
					num22 = 4000;
					flag2 = true;
					break;
				case PlaySyncflagID.ChainHi:
					iD = BounusIconDispInfo.RankKind.RankKindFullSyncPlus;
					num22 = 4000;
					flag2 = true;
					break;
				case PlaySyncflagID.SyncLow:
					iD = BounusIconDispInfo.RankKind.RankKindFullSyncDX;
					num22 = 4000;
					flag2 = true;
					break;
				case PlaySyncflagID.SyncHi:
					iD = BounusIconDispInfo.RankKind.RankKindFullSyncDXPlus;
					num22 = 4000;
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				switch (GameManager.PlayResultParams[monitorIndex].GetComboflagID())
				{
				case PlayComboflagID.Silver:
					iD = BounusIconDispInfo.RankKind.RankKindFullCombo;
					num22 = 2000;
					flag2 = true;
					break;
				case PlayComboflagID.Gold:
					iD = BounusIconDispInfo.RankKind.RankKindFullComboPlus;
					num22 = 2000;
					flag2 = true;
					break;
				case PlayComboflagID.AllPerfect:
					iD = BounusIconDispInfo.RankKind.RankKindAllPerfect;
					num22 = 3000;
					flag2 = true;
					break;
				case PlayComboflagID.AllPerfectPlus:
					iD = BounusIconDispInfo.RankKind.RankKindAllPerfectPlus;
					num22 = 3000;
					flag2 = true;
					break;
				}
			}
			if (!flag2 && GameManager.PlayResultParams[monitorIndex].GetIsMultiPlayBonus())
			{
				iD = BounusIconDispInfo.RankKind.RankKindSyncPlay;
				num22 = 1000;
				flag2 = true;
			}
			if (!flag2 && GameManager.PlayResultParams[monitorIndex].GetIsTrialPlayBonus())
			{
				iD = BounusIconDispInfo.RankKind.RankKindTrialPlay;
				num22 = 1000;
				flag2 = true;
			}
			if (num22 > 0)
			{
				BounusIconDispInfo bounusIconDispInfo3 = new BounusIconDispInfo();
				bounusIconDispInfo3.ID = (int)iD;
				bounusIconDispInfo3.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo3.bonusKind = BounusIconDispInfo.BonusKind.BonusKindCleaRank;
				bounusIconDispInfo3.point = (uint)num22;
				bounusIconDispInfo3.addPoint = num21 + (uint)num22;
				_phase2.m._dispInfo.Add(bounusIconDispInfo3);
			}
			else
			{
				num22 = 0;
				BounusIconDispInfo bounusIconDispInfo4 = new BounusIconDispInfo();
				bounusIconDispInfo4.ID = (int)iD;
				bounusIconDispInfo4.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo4.bonusKind = BounusIconDispInfo.BonusKind.BonusKindCleaRank;
				bounusIconDispInfo4.point = (uint)num22;
				bounusIconDispInfo4.addPoint = num21 + (uint)num22;
				_phase2.m._dispInfo.Add(bounusIconDispInfo4);
			}
			int num23 = 0;
			if (num17 >= 0)
			{
				num23 = _mapData.BonusMusicMagnification;
			}
			if (num23 == 0 && _mapData.IsInfinity)
			{
				num23 = 1000;
			}
			if (num23 > 0)
			{
				BounusIconDispInfo bounusIconDispInfo5 = new BounusIconDispInfo();
				bounusIconDispInfo5.ID = _musicID;
				bounusIconDispInfo5.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo5.bonusKind = BounusIconDispInfo.BonusKind.BonusKindPlayBonusMusic;
				bounusIconDispInfo5.point = (uint)num23;
				bounusIconDispInfo5.addPoint = (uint)((int)num21 + num22 + num23);
				_phase2.m._dispInfo.Add(bounusIconDispInfo5);
			}
			else
			{
				num23 = 0;
				BounusIconDispInfo bounusIconDispInfo6 = new BounusIconDispInfo();
				bounusIconDispInfo6.ID = _musicID;
				bounusIconDispInfo6.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo6.bonusKind = BounusIconDispInfo.BonusKind.BonusKindPlayBonusMusic;
				bounusIconDispInfo6.point = (uint)num23;
				bounusIconDispInfo6.addPoint = (uint)((int)num21 + num22 + num23);
				_phase2.m._dispInfo.Add(bounusIconDispInfo6);
			}
			_isCardPass = false;
			int num24 = 0;
			float num25 = 1f;
			if (Singleton<MapMaster>.Instance.TicketID != null)
			{
				_ticketID = Singleton<MapMaster>.Instance.TicketID[_monitorID];
			}
			if (_ticketID > 0)
			{
				bool flag3 = false;
				TicketData ticketData2 = null;
				int num18 = _ticketID;
				if ((uint)(num18 - -1) <= 1u)
				{
					flag3 = true;
				}
				if (!flag3)
				{
					ticketData2 = Singleton<DataManager>.Instance.GetTicket(_ticketID);
					if (ticketData2 != null)
					{
						switch ((int)TicketSelectMonitor.ConvertTicketKind(ticketData2))
						{
						case 3:
							num24 = ticketData2.areaPercent;
							num25 = (float)ticketData2.areaPercent / 100f;
							_levelBonusIconTicketTexID = BonusIconTicketTexID.FREE_1_5;
							break;
						case 2:
							num24 = ticketData2.areaPercent;
							num25 = (float)ticketData2.areaPercent / 100f;
							_levelBonusIconTicketTexID = BonusIconTicketTexID.EVENT_5;
							break;
						case 1:
							num24 = ticketData2.areaPercent;
							num25 = (float)ticketData2.areaPercent / 100f;
							switch (ticketData2.areaPercent)
							{
							case 200:
								_levelBonusIconTicketTexID = BonusIconTicketTexID.PAID_2;
								break;
							case 300:
								_levelBonusIconTicketTexID = BonusIconTicketTexID.PAID_3;
								break;
							case 400:
								_levelBonusIconTicketTexID = BonusIconTicketTexID.PAID_4;
								break;
							case 500:
								_levelBonusIconTicketTexID = BonusIconTicketTexID.PAID_5;
								break;
							case 600:
								_levelBonusIconTicketTexID = BonusIconTicketTexID.PAID_6;
								break;
							}
							break;
						case 4:
							num24 = ticketData2.areaPercent;
							num25 = (float)ticketData2.areaPercent / 100f;
							_levelBonusIconTicketTexID = BonusIconTicketTexID.LINK;
							break;
						case 5:
							num24 = ticketData2.areaPercent;
							num25 = (float)ticketData2.areaPercent / 100f;
							_levelBonusIconTicketTexID = BonusIconTicketTexID.SHOP_WEEKLY;
							break;
						case 6:
							num24 = ticketData2.areaPercent;
							num25 = (float)ticketData2.areaPercent / 100f;
							_levelBonusIconTicketTexID = BonusIconTicketTexID.SHOP_CHARA;
							break;
						}
					}
				}
			}
			if (num24 > 0)
			{
				_isCardPass = true;
			}
			else
			{
				_levelBonusIconTicketTexID = BonusIconTicketTexID.NO_TICKET;
			}
			num21 = 0u;
			foreach (var item7 in _charaBaseV.Select((uint value, int index) => new { value, index }))
			{
				num21 += item7.value;
			}
			if ((uint)num24 > 100u)
			{
				num25 = (float)num24 / 100f;
			}
			uint num26 = 0u;
			uint num27 = 0u;
			uint num28 = 0u;
			uint num29 = 0u;
			if (!GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
			{
				num26 = 0u;
				num28 = 0u;
				num29 = 0u;
			}
			else
			{
				num29 = (uint)((int)num21 + num22 + num23) * (GameManager.MusicTrackNumber + GameManager.PlayedLongMusicNum);
				num28 = (uint)((float)num29 * num25);
				num26 = num28;
				num27 = num26 % 10;
				if (num27 != 0)
				{
					num26 -= num27;
				}
				num27 = num26 % 1000;
				if (num27 != 0)
				{
					num26 -= num27;
					num26 += 1000;
				}
				num26 += (uint)_userData.Detail.MapStock;
			}
			_total = _current + num26;
			BounusIconDispInfo bounusIconDispInfo7 = new BounusIconDispInfo();
			bounusIconDispInfo7.ID = (int)(GameManager.MusicTrackNumber + GameManager.PlayedLongMusicNum);
			bounusIconDispInfo7.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
			bounusIconDispInfo7.bonusKind = BounusIconDispInfo.BonusKind.BonusKindTrackNum;
			bounusIconDispInfo7.point = GameManager.MusicTrackNumber + GameManager.PlayedLongMusicNum;
			bounusIconDispInfo7.addPoint = num29;
			_phase2.m._dispInfo.Add(bounusIconDispInfo7);
			if (num24 > 0)
			{
				BounusIconDispInfo bounusIconDispInfo8 = new BounusIconDispInfo();
				bounusIconDispInfo8.ID = _ticketID;
				bounusIconDispInfo8.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo8.bonusKind = BounusIconDispInfo.BonusKind.BonusKindTicketGrade;
				bounusIconDispInfo8.point = (uint)num24;
				bounusIconDispInfo8.addPoint = num28;
				_phase2.m._dispInfo.Add(bounusIconDispInfo8);
			}
			else
			{
				num24 = 0;
				BounusIconDispInfo bounusIconDispInfo9 = new BounusIconDispInfo();
				bounusIconDispInfo9.ID = _ticketID;
				bounusIconDispInfo9.miniIconType = BounusIconDispInfo.MiniIconType.MiniIconChara;
				bounusIconDispInfo9.bonusKind = BounusIconDispInfo.BonusKind.BonusKindTicketGrade;
				bounusIconDispInfo9.point = (uint)num24;
				bounusIconDispInfo9.addPoint = num28;
				_phase2.m._dispInfo.Add(bounusIconDispInfo9);
			}
			int siblingIndex2 = _buttonController.gameObject.transform.GetSiblingIndex();
			_buttonController.gameObject.transform.SetSiblingIndex(siblingIndex2 + 1);
			_buttonController.Initialize(_monitorID);
			_timer = 0;
			_sub_count = 0;
			_phase2.m.InitializeRainbow(_assetManager, _listPinInfo, _current, _total, _isEnableRainbow);
			_phase2.m._bonusIconDispCount = 0;
			_phase2.m._bonusIconMax = _phase2.m._dispInfo.Count;
			_phase2.m.SetBonusIcon(_assetManager, _phase2._bonusWindow, _phase2.m._listListBonusIconPoint, _charaInfo[0]);
			_phase2.m.InitializeRestPinMeter(_phase2._restPinMeter.gameObject);
			_phase2.m.InitializeTotalMapRunMeter(_phase2._objTotalMapRunMeter);
			_phase2.m.InitializeTotalBonus(_phase2._objTotalBonusMeter);
			_phase2.m._RoadSpeedType = 0;
			if (_total - _current >= 2001)
			{
				_phase2.m._RoadSpeedType = 2;
			}
			else if (_total - _current >= 501)
			{
				_phase2.m._RoadSpeedType = 1;
			}
			else
			{
				_phase2.m._RoadSpeedType = 0;
			}
			float diff = 10f;
			float diff2 = 50f;
			switch (_phase2.m._RoadSpeedType)
			{
			case 0:
				diff2 = 2.5f;
				diff = 2f;
				break;
			case 1:
				diff2 = 10f;
				diff = 7f;
				break;
			case 2:
				diff2 = 25f;
				diff = 18f;
				break;
			}
			_phase2.m.InitializeRoad(_mapID, _phase2._ground.gameObject, diff, diff2);
			_phase2.m.InitializeDistanceInfo(_phase2._ground.gameObject, _mapData.IsInfinity);
			_phase2.m.InitializeNearPin(_phase2._objWalk);
			_phase2.m.InitializeFarPin(_phase2._objWalk);
			_phase2.Initialize(_assetManager, _listPinInfo, _current, _total);
			GameObject gameObject = _buttonController.gameObject.transform.parent.gameObject;
			GameObject gameObject2 = new GameObject("EmptyPrize");
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject2.transform.localScale = Vector3.one;
			gameObject2.transform.SetSiblingIndex(3);
			_phase2.m.InitializePrize(gameObject2, _phase2.m._animAwakeStarRoot, _phase2.m._animAwakeStar, _phase2.m._animAwakeStarEffect, _phase2.m._animAwakeStarSpark);
			_phase2.m.InitializeChallengeInfo(gameObject2);
			_phase2.m.SetOtomodachiMusic(_mapData, _listPinInfo, _total, _monitorID, _otomodachiMusicID);
			_isCheckSkip = false;
			_isSkip = false;
			_count = 0u;
			_isEnableSkip = false;
			_buttonController.SetVisible(false, default(int));
			_phase3.m.InitializeLevelUpInfo(_phase3._levelUpInfo, _phase3.GetLevelUpWindowPrefab());
			_phase3.m.InitializeAwakeInfo(_phase3._awakeUIInfo, _phase3.GetAwakeWindowPrefab());
			_phase3.m.InitializeAmakeCharaDistance(_phase2.m._objListPrize[0]);
			_phase3.m.InitializeRebornStarInfo(_phase3._rebornStarUIInfo, _phase3.GetRebornStarWindowPrefab());
			_phase3.m._levelBonusIconMax = _phase3.m._dispInfo.Count;
			for (int num30 = 0; num30 < _phase3.m._dispInfo.Count; num30++)
			{
				switch (_phase3.m._dispInfo[num30].bonusKind)
				{
				case LevelBounusIconDispInfo.BonusKind.BonusKindTrack:
					_phase3.m._animListLevelBonusIcon.Add(_phase3._icons.transform.GetChild(0).gameObject.GetComponent<Animator>());
					break;
				case LevelBounusIconDispInfo.BonusKind.BonusKindPassGrade:
				{
					_phase3.m._animListLevelBonusIcon.Add(_phase3._icons.transform.GetChild(1).gameObject.GetComponent<Animator>());
					Table cardPassType = _cardPassType;
					if (cardPassType != Table.GoldPass && cardPassType == Table.FreedomPass)
					{
						_phase3.m._dispInfo[num30].ID = 1;
					}
					else
					{
						_phase3.m._dispInfo[num30].ID = 0;
					}
					break;
				}
				case LevelBounusIconDispInfo.BonusKind.BonusKindTicketGrade:
					_phase3.m._animListLevelBonusIcon.Add(_phase3._icons.transform.GetChild(2).gameObject.GetComponent<Animator>());
					_phase3.m._dispInfo[num30].ID = (int)_levelBonusIconTicketTexID;
					break;
				}
			}
			_isDispInfoWindow1 = false;
			_isDispInfoWindow2 = false;
			_info_state = InfoWindowState.None;
			_info_timer = 0u;
		}

		private void CheckChallengeStatus()
		{
			_phase2.m._isChallenge = false;
			_phase2.m._isCommonStart = true;
			_phase2.m._isChallengeDifficultyOK = false;
			_phase2.m._challengeInfoType = 0;
			int convertedTreasureID = _phase2.m.GetConvertedTreasureID(_mapData, _listPinInfo, _phase2.m._rainbowID, otomodachi: true);
			MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID);
			if (mapTreasureData == null)
			{
				return;
			}
			int num = 0;
			bool flag = false;
			ChallengeData challengeData = null;
			switch (mapTreasureData.TreasureType)
			{
			case MapTreasureType.MapTaskMusic:
				_phase2.m._challengeInfoType = 0;
				flag = true;
				num = mapTreasureData.MusicId.id;
				break;
			case MapTreasureType.Challenge:
				_phase2.m._challengeInfoType = 1;
				flag = true;
				challengeData = Singleton<DataManager>.Instance.GetChallengeData(mapTreasureData.Challenge.id);
				if (challengeData != null)
				{
					num = challengeData.Music.id;
				}
				break;
			}
			if (!flag)
			{
				return;
			}
			_phase2.m._isChallenge = true;
			_phase2.m._isCommonStart = false;
			if (!_phase2.m._rainbowChallengeStart)
			{
				_phase2.m._isCommonStart = false;
				return;
			}
			_phase2.m._isChallengeClear = false;
			if (GameManager.SelectMusicID[_monitorID] == num)
			{
				switch (_phase2.m._challengeInfoType)
				{
				case 0:
				{
					bool isUtageCoop = Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).SessionInfo.isUtageCoop;
					if (GameManager.GetClearRank((int)Singleton<GamePlayManager>.Instance.GetAchivement(monitorIndex), isUtageCoop) >= MusicClearrankID.Rank_A)
					{
						_phase2.m._isChallengeClear = true;
						GameManager.PlayResultParams[_monitorID].SetIsClearChallengeMusic(isClear: true);
					}
					break;
				}
				case 1:
				{
					bool flag2 = false;
					bool flag3 = false;
					NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[num];
					for (int i = 0; i < notesWrapper.ChallengeDetail.Length; i++)
					{
						if (notesWrapper.ChallengeDetail[i].isEnable && notesWrapper.ChallengeDetail[i].startLife > 0)
						{
							flag2 = true;
							break;
						}
					}
					flag3 = GameManager.IsPerfectChallenge;
					if (flag2 && flag3 && GameManager.SelectDifficultyID[_monitorID] >= (int)notesWrapper.ChallengeDetail[_monitorID].unlockDifficulty)
					{
						_phase2.m._isChallengeDifficultyOK = true;
						if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorID).Life != 0)
						{
							_phase2.m._isChallengeClear = true;
							GameManager.PlayResultParams[_monitorID].SetIsClearChallengeMusic(isClear: true);
						}
					}
					break;
				}
				}
			}
			else
			{
				_phase2.m._isCommonStart = false;
			}
			if (_phase2.m._isChallengeClear)
			{
				_isBossMusic = true;
				_phase2.m._isCommonStart = true;
				GameManager.CategoryIndex = 10;
				_userData.Extend.CategoryIndex = 10;
				_userData.Extend.SelectMusicID = num;
			}
			else
			{
				_isBossMusic = false;
				_phase2.m._isCommonStart = false;
			}
		}

		private MapTreasureData GetChallengeTresureData()
		{
			int convertedTreasureID = _phase2.m.GetConvertedTreasureID(_mapData, _listPinInfo, _phase2.m._rainbowID, otomodachi: true);
			return Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID);
		}

		private bool isHaveChallengeMusicNoWait(int music_id)
		{
			bool result = false;
			if (music_id != -1)
			{
				MusicData music = Singleton<DataManager>.Instance.GetMusic(music_id);
				if (music.lockType != MusicLockType.Lock && music.lockType != MusicLockType.Challenge)
				{
					result = music.lockType != 0 || true;
				}
				else if (Singleton<UserDataManager>.Instance.GetUserData(_monitorID).MusicUnlockList.Contains(music.name.id))
				{
					result = true;
				}
			}
			return result;
		}

		public void isSkipedTimerZero()
		{
			if (_isSkip)
			{
				_timer = 0;
			}
		}

		public void SkipStart()
		{
			if (!_isEnableSkip)
			{
				_isEnableSkip = true;
				_buttonController.SetVisible(true, default(int));
				_isCheckSkip = true;
			}
		}

		public void CheckSkipStart()
		{
			_count++;
			if (_count >= 60)
			{
				SkipStart();
			}
		}

		public void CheckRainbowSkipStart()
		{
			_count++;
			if (_count >= 60)
			{
				SkipStart();
			}
		}

		public void CheckGetWindowSkipStart()
		{
			_count++;
			if (_count >= 15)
			{
				SkipStart();
			}
		}

		public void CheckAwakeSkipStart()
		{
			_count++;
			if (_count >= 15)
			{
				SkipStart();
			}
		}

		public void CheckReincarnationSkipStart()
		{
			_count++;
			if (_count >= 15)
			{
				SkipStart();
			}
		}

		public void CheckMapClearSkipStart()
		{
			_count++;
			if (_count >= _DispMapClearTime - 360)
			{
				SkipStart();
			}
		}

		public void CheckTotalMapRunSkipStart()
		{
			_count++;
			if (_count >= _DispTotalMapRunTime - 120)
			{
				SkipStart();
			}
		}

		public void CheckKaleidxScopeGateSkipStart()
		{
			_count++;
			if (_count >= 60)
			{
				SkipStart();
			}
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

		public override void ViewUpdate()
		{
			if (_timer > 0)
			{
				_timer--;
			}
			switch (_state)
			{
			case MonitorState.None:
				_phase2._earth02.gameObject.SetActive(value: false);
				_phase2._travelGauge01.gameObject.SetActive(value: false);
				_phase2._lockRainbow01.gameObject.SetActive(value: false);
				_phase2._travelGauge02.gameObject.SetActive(value: false);
				_phase2._lockRainbow02.gameObject.SetActive(value: false);
				_phase2._ground.gameObject.SetActive(value: false);
				_phase2._restPinMeter.gameObject.SetActive(value: false);
				_phase2._challengeInfo01.gameObject.SetActive(value: false);
				_phase2._challengeInfo02.gameObject.SetActive(value: false);
				_phase2._bonusWindow.gameObject.SetActive(value: false);
				_phase2._objMapStock.SetActive(value: false);
				_phase2._totalBonusMeter.gameObject.SetActive(value: false);
				_phase2.m._Derakkuma2.SetActive(value: false);
				_phase3._party.gameObject.SetActive(value: false);
				_phase3._levelNum.gameObject.SetActive(value: false);
				_phase3.m.SetActiveChildren(_phase3._icons, active: false);
				_phase3._levelBonusAddInfo.gameObject.SetActive(value: false);
				_isNeedAwake = false;
				if (_isEntry)
				{
					_state = MonitorState.Phase2FadeIn;
					if (GameManager.IsFreedomMode && Singleton<MapMaster>.Instance.IsCallAwake != null && Singleton<MapMaster>.Instance.IsNeedAwake != null && !Singleton<MapMaster>.Instance.IsCallAwake[_monitorID] && Singleton<MapMaster>.Instance.IsNeedAwake[_monitorID])
					{
						_total = _current;
						_isNeedAwake = true;
					}
				}
				_isSetLoopSE1 = false;
				_isSetLoopSE2 = false;
				_count = 0u;
				break;
			case MonitorState.Phase2FadeIn:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase2._earth02.gameObject.SetActive(value: true);
				_phase2._earth02.Play("In", 0, 0f);
				if (_isNeedAwake)
				{
					_phase2._restPinMeter.gameObject.SetActive(value: true);
					_phase2._restPinMeter.gameObject.SetActive(value: true);
					_phase2._restPinMeter.gameObject.GetComponent<CanvasGroup>().alpha = 1f;
					for (int num65 = 0; num65 < _phase2.m._restPinMeterChildMax; num65++)
					{
						_phase2._restPinMeter.gameObject.transform.GetChild(num65).gameObject.SetActive(value: true);
					}
					_phase2._ground.gameObject.transform.GetChild(2).gameObject.transform.GetChild(1).gameObject.SetActive(value: true);
					_ = _phase2.m._valueListRainbow[_phase2.m._rainbowID];
					int num66 = _phase2.m._distanceBase[_phase2.m._rainbowID];
					Monitor.MapResult.Common.CommonValueUint commonValueUint2 = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID];
					uint start4 = commonValueUint2.start;
					uint start5 = (uint)num66 - start4;
					_phase2.m._remainUntilPinCommonValue.start = start5;
					_ = commonValueUint2.end;
					Monitor.MapResult.Common.CommonValueUint remainUntilPinCommonValue2 = _phase2.m._remainUntilPinCommonValue;
					if (_mapData.IsInfinity)
					{
						_phase2.m._remainUntilPinCommonValue.start = _phase2.m._distanceStart[_phase2.m._rainbowID] + start4;
					}
					_phase2.m._objListRestPinMeter[0].SetNumber(remainUntilPinCommonValue2.start);
					_phase2.m._objListRestPinMeter[1].SetNumber(remainUntilPinCommonValue2.start);
					_phase2.m._objListRestPinMeter[2].SetNumber(remainUntilPinCommonValue2.start);
					_phase2.m._objListRestPinMeter[3].SetNumber(remainUntilPinCommonValue2.start);
				}
				else
				{
					if (_isEnableRainbow)
					{
						_phase2._travelGauge01.gameObject.SetActive(value: true);
						_phase2._travelGauge01.Play("Fade_In", 0, 0f);
					}
					if (_phase2.m._rainbowChallengeStart)
					{
						_phase2._lockRainbow01.gameObject.SetActive(value: true);
						_phase2._lockRainbow01.Play("In", 0, 0f);
						_phase2._objRainbowReached01.SetActive(value: false);
					}
				}
				float start6 = _phase2.m._valueListRainbow[_phase2.m._rainbowID].start;
				_phase2._imgRainbow01.fillAmount = start6 / 100f;
				float z3 = 90f - 1.8f * start6;
				_phase2._objRainbowReached01.transform.localRotation = Quaternion.Euler(0f, 0f, z3);
				int num67 = _phase2.m._rainbowID + 1;
				bool num68 = num67 >= _phase2.m._rainbowEnd || num67 >= _listPinInfo.Count;
				bool flag33 = false;
				if (num68 && start6 >= 100f)
				{
					flag33 = true;
					if (!_mapData.IsInfinity && num67 >= _listPinInfo.Count)
					{
						_phase2.m._isEndPinClear = true;
					}
				}
				else
				{
					_phase2.m.SetRainbowPin(_assetManager, _listPinInfo, _phase2._objRainbowPin01, _phase2.m._rainbowID);
				}
				if (flag33)
				{
					_phase2._objRainbowPin01.SetActive(value: false);
				}
				_phase2._ground.gameObject.SetActive(value: true);
				_phase2._ground.Play("Ground_In", 0, 0f);
				_phase2.m._totalMapRunMeterValue = _current;
				_phase2.m._objListTotalMapRunMeter[0].SetNumber(_phase2.m._totalMapRunMeterValue);
				_state = MonitorState.Phase2DerakkumaFadeIn;
				_timer = 0;
				_isSetLoopSE1 = false;
				break;
			}
			case MonitorState.Phase2DerakkumaFadeIn:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase2.m._Derakkuma2.SetActive(value: true);
				_phase2.m._DerakkumaPosX = new Monitor.MapResult.Common.CommonValue();
				Vector3 localPosition = _phase2.m._Derakkuma2.transform.localPosition;
				_phase2.m._DerakkumaPosY = localPosition.y;
				_phase2.m._DerakkumaPosX.start = -2100f;
				_phase2.m._DerakkumaPosX.current = _phase2.m._DerakkumaPosX.start;
				_phase2.m._DerakkumaPosX.end = 0f;
				_phase2.m._DerakkumaPosX.diff = (_phase2.m._DerakkumaPosX.end - _phase2.m._DerakkumaPosX.start) / 60f;
				_phase2.m._Derakkuma2.transform.localPosition = new Vector3(_phase2.m._DerakkumaPosX.start, _phase2.m._DerakkumaPosY, 0f);
				if (!_isCardPass)
				{
					_phase2.m._DerakkumaFire.transform.parent.gameObject.SetActive(value: false);
				}
				Animator component5 = _phase2.m._Derakkuma2.GetComponent<Animator>();
				int layerIndex6 = component5.GetLayerIndex("Result");
				component5.SetLayerWeight(layerIndex6, 0f);
				layerIndex6 = component5.GetLayerIndex("Side");
				component5.SetLayerWeight(layerIndex6, 1f);
				component5.Play("S_Walk_R", layerIndex6, 0f);
				if (_isSetLoopSE1)
				{
					SoundManager.StopSE(_loopSE1);
					_isSetLoopSE1 = false;
				}
				_loopSE1 = SoundManager.PlayLoopSE(Mai2.Mai2Cue.Cue.SE_MAP_MOVE_WALK_01, _monitorID);
				_isSetLoopSE1 = true;
				if (!_isNeedAwake)
				{
					bool flag9 = true;
					bool flag10 = false;
					CheckChallengeStatus();
					if (_isSpecialMap && _isBossMusic)
					{
						_phase2._travelGauge01.gameObject.SetActive(value: true);
						_phase2._travelGauge01.Play("Fade_In", 0, 0f);
					}
					if (_phase2.m._isChallenge && _phase2.m._rainbowChallengeStart)
					{
						flag9 = false;
					}
					if (flag9)
					{
						if (GameManager.IsFreedomMode)
						{
							if ((_isNeedAwake || GameManager.IsFreedomTimeUp || GameManager.GetMaxTrackCount() >= 6) && Singleton<MapMaster>.Instance.IsCallAwake != null)
							{
								flag10 = true;
							}
						}
						else if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
						{
							flag10 = true;
						}
						if (flag10)
						{
							SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000144, _monitorID);
						}
					}
				}
				_state = MonitorState.Phase2DerakkumaFadeInWait;
				_timer = 60;
				float start2 = _phase2.m._valueListRainbow[_phase2.m._rainbowID].start;
				int num26 = _phase2.m._rainbowID + 1;
				bool num27 = num26 >= _phase2.m._rainbowEnd || num26 >= _listPinInfo.Count;
				bool flag11 = false;
				if (num27 && start2 >= 100f)
				{
					flag11 = true;
				}
				bool num28 = num27 && _mapData.IsInfinity;
				int num29 = _phase2.m._rainbowID;
				bool flag12 = false;
				if (_phase2.m._nextOtomodachiInsertID != -1 && num29 == _phase2.m._nextOtomodachiInsertID && num29 == _listPinInfo.Count - 1 && _phase2.m._valueListRainbow[num29].end >= 100f)
				{
					flag12 = true;
				}
				if (!num28)
				{
					_ = _phase2.m._valueListRainbow[num29];
				}
				else if (flag12)
				{
					_ = _phase2.m._valueListRainbow[num29];
				}
				else if (num29 >= _listPinInfo.Count - 1)
				{
					int num30 = _phase2.m._valueListRainbow.Count - 1;
					_ = _phase2.m._valueListRainbow[num30];
					num29 = num30;
				}
				else
				{
					_ = _phase2.m._valueListRainbow[num29];
				}
				uint num31 = 0u;
				uint prizeDistance2 = _phase2.m.GetPrizeDistance(_listPinInfo, _phase2.m._rainbowID);
				uint num32 = 0u;
				if (_phase2.m._rainbowID > 0)
				{
					num32 = _phase2.m.GetPrizeDistance(_listPinInfo, _phase2.m._rainbowID - 1);
				}
				uint num33 = prizeDistance2 - num32;
				if (num33 > 10000)
				{
					num33 /= 100;
					num33 *= _phase2.m._paramDispPercent;
					num33 = num32 + num33;
				}
				else
				{
					float num34 = (float)num33 / 100f;
					num34 *= (float)_phase2.m._paramDispPercent;
					num33 = num32 + (uint)num34;
				}
				bool flag13 = num28 && _phase2.m.GetPrizeDistance(_listPinInfo, num29) == _total;
				bool flag14 = num28 && _phase2.m.GetPrizeDistance(_listPinInfo, num29) <= _total && num29 >= _listPinInfo.Count - 1;
				bool flag15 = !num28 || flag12 || flag13 || flag14 || _current >= num33;
				bool flag16 = _phase2.m._nextOtomodachiNothing;
				if (_phase2.m._nextOtomodachiNothing && num29 < _listPinInfo.Count - 1)
				{
					flag16 = false;
				}
				if (!flag11 && !_phase2.m._isUpdateNearPin && _phase2.m._rainbowID <= _listPinInfo.Count - 1 && _current >= num33 && flag15 && !flag16 && num33 != 0 && _current >= num33)
				{
					_phase2.m._isUpdateNearPin = true;
					_phase2.m._nearPinX.start = _phase2.m._paramNearPinStart;
					if (_phase2.m.IsGetPrize(_listPinInfo, num29, _current))
					{
						_phase2.m._nearPinX.end = _phase2.m._paramNearPinReached;
					}
					else
					{
						_phase2.m._nearPinX.end = _phase2.m._paramNearPinUnreached;
					}
					_phase2.m._nearPinX.diff = 0f;
					_phase2.m._nearPinX.diff = (_phase2.m._nearPinX.end - _phase2.m._nearPinX.start) / (100f - (float)_phase2.m._paramDispPercent);
					uint num35 = (prizeDistance2 - num32) / 100;
					uint num36 = _current - num32;
					if (num35 == 0)
					{
						num31 = 0u;
					}
					else if (num33 > 10000)
					{
						num31 = num36 / num35;
						num31 -= _phase2.m._paramDispPercent;
					}
					else
					{
						num31 = (uint)((float)num36 / (float)num35 - (float)_phase2.m._paramDispPercent);
					}
					_phase2.m._nearPinX.current = _phase2.m._nearPinX.start;
					_phase2.m._nearPinX.current = _phase2.m._nearPinX.start;
					int otomodachi_music_id2 = -1;
					if (_otomodachiMusicID != null && _otomodachiMusicID.Count > 0 && num29 - _phase2.m._rainbowStart < _otomodachiMusicID.Count)
					{
						otomodachi_music_id2 = _otomodachiMusicID[num29 - _phase2.m._rainbowStart];
					}
					_phase2.m.SetNearPin(_assetManager, _mapData, _listPinInfo, num29, otomodachi_music_id2, reached: false, _isSpecialMap);
				}
				if (_phase2.m._isUpdateNearPin)
				{
					for (int n = 0; n < num31; n++)
					{
						_phase2.m._nearPinX.UpdateValue();
					}
					float current = _phase2.m._nearPinX.current;
					float num37 = 0f;
					num37 = _phase2.m._objNearPin.transform.localPosition.y;
					_phase2.m._objNearPin.transform.localPosition = new Vector3(current, num37, 0f);
					num37 = _phase2.m._objNearPinGhost.transform.localPosition.y;
					_phase2.m._objNearPinGhost.transform.localPosition = new Vector3(current, num37, 0f);
					_phase2.m._isSetPosNearPin = true;
				}
				_phase2.m._isUpdateNearPin = false;
				break;
			}
			case MonitorState.Phase2DerakkumaFadeInWait:
			{
				bool num13 = _phase2.m._DerakkumaPosX.UpdateValue();
				_phase2.m._Derakkuma2.transform.localPosition = new Vector3(_phase2.m._DerakkumaPosX.current, _phase2.m._DerakkumaPosY, 0f);
				if (_isNeedAwake)
				{
					_timer = 0;
				}
				if (num13 || _timer == 0)
				{
					_phase2.m._Derakkuma2.transform.localPosition = new Vector3(_phase2.m._DerakkumaPosX.end, _phase2.m._DerakkumaPosY, 0f);
					_state = MonitorState.Phase2RainbowReachedChallengePreJudge;
					Animator component2 = _phase2.m._Derakkuma2.GetComponent<Animator>();
					int layerIndex3 = component2.GetLayerIndex("Result");
					component2.SetLayerWeight(layerIndex3, 0f);
					layerIndex3 = component2.GetLayerIndex("Side");
					component2.SetLayerWeight(layerIndex3, 1f);
					component2.Play("S_Default_R", layerIndex3, 0f);
					if (_isSetLoopSE1)
					{
						SoundManager.StopSE(_loopSE1);
						_isSetLoopSE1 = false;
					}
					_timer = 0;
				}
				if (_isNeedAwake)
				{
					_state = MonitorState.Phase2RainbowFadeOut;
				}
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengePreJudge:
				CheckChallengeStatus();
				if (_phase2.m._isChallenge)
				{
					if (_phase2.m._isCommonStart)
					{
						_phase2._lockRainbow01.Play("Out_Unlock", 0, 0f);
						_phase2._objRainbowReached01.SetActive(value: true);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_KEY_OPEN, _monitorID);
						_state = MonitorState.Phase2RainbowReachedChallengeClearUnlockRainbow;
					}
					else if (_phase2.m._rainbowChallengeStart)
					{
						_total = _phase2.m._distanceEnd[_phase2.m._rainbowID];
						_state = MonitorState.Phase2RainbowReachedChallengeFailedFadeIn;
					}
					else if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
					{
						_state = MonitorState.Phase2GetBonusFadeIn;
					}
					else
					{
						_state = MonitorState.Phase2RainbowFadeOut;
					}
				}
				else if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
				{
					_state = MonitorState.Phase2GetBonusFadeIn;
				}
				else
				{
					_state = MonitorState.Phase2RainbowFadeOut;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeClearUnlockRainbow:
				if (_phase2.m.IsEndAnim(_phase2._lockRainbow01))
				{
					_phase2._lockRainbow01.gameObject.SetActive(value: false);
					_state = MonitorState.Phase2RainbowReachedChallengeClearFadeIn;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeClearFadeIn:
				if (_timer == 0)
				{
					_phase2._restPinMeter.gameObject.SetActive(value: false);
					_phase2._totalBonusMeter.gameObject.SetActive(value: false);
					_phase2.m.SetChallengeLockedInfo(_assetManager, _mapData, _listPinInfo, _phase2._challengeInfo02.gameObject, _phase2.m._rainbowID);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo02.gameObject, active: false);
					_phase2._challengeInfo02.gameObject.SetActive(value: true);
					_phase2._challengeInfo02.gameObject.transform.GetChild(0).gameObject.SetActive(value: true);
					int layerIndex10 = _phase2._challengeInfo02.GetLayerIndex("Base Layer");
					_phase2._challengeInfo02.SetLayerWeight(layerIndex10, 1f);
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
						_phase2._challengeInfo02.gameObject.transform.GetChild(1).gameObject.SetActive(value: true);
						_phase2._challengeInfo02.Play("CompAnm_PerfectChallenge", 0, 0f);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_SONG_CLEAR_02, _monitorID);
						SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000258, _monitorID);
						break;
					case 0:
						_phase2._challengeInfo02.gameObject.transform.GetChild(2).gameObject.SetActive(value: true);
						_phase2._challengeInfo02.Play("CompAnm_Task", 0, 0f);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_SONG_CLEAR_01, _monitorID);
						SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000259, _monitorID);
						break;
					}
					layerIndex10 = _phase2._challengeInfo02.GetLayerIndex("Color Layer");
					_phase2._challengeInfo02.SetLayerWeight(layerIndex10, 1f);
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
						_phase2._challengeInfo02.Play("Color_PerfectChallenge", layerIndex10, 0f);
						break;
					case 0:
						_phase2._challengeInfo02.Play("Color_Task", layerIndex10, 0f);
						break;
					}
					_state = MonitorState.Phase2RainbowReachedChallengeClearFadeInWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeClearFadeInWait:
				if (_phase2.m.IsEndAnim(_phase2._challengeInfo02) || _timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedChallengeClear;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeClear:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase2._challengeInfo02.Play("Out", 0, 0f);
				int num38 = 0;
				int index9 = 7;
				int num39 = -1;
				bool flag17 = false;
				int convertedTreasureID = _phase2.m.GetConvertedTreasureID(_mapData, _listPinInfo, _phase2.m._rainbowID, otomodachi: true);
				MapTreasureData mapTreasureData5 = Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID);
				if (mapTreasureData5 != null)
				{
					ChallengeData challengeData = null;
					switch (mapTreasureData5.TreasureType)
					{
					case MapTreasureType.MapTaskMusic:
						_phase2.m._challengeInfoType = 0;
						num39 = mapTreasureData5.MusicId.id;
						break;
					case MapTreasureType.Challenge:
						_phase2.m._challengeInfoType = 1;
						challengeData = Singleton<DataManager>.Instance.GetChallengeData(mapTreasureData5.Challenge.id);
						if (challengeData != null)
						{
							num39 = challengeData.Music.id;
						}
						break;
					}
				}
				if (num39 != -1)
				{
					flag17 = isHaveChallengeMusicNoWait(num39);
				}
				if (flag17)
				{
					num38 = _phase2.m.GetPrizeWindowType(_mapData, _listPinInfo, _phase2.m._rainbowID, otomodachi: false);
					_phase2.m._prizeWindowType = num38;
					_state = MonitorState.Phase2RainbowReachedChallengeClearNoWait;
					_timer = 10;
					ResetSkipStart();
					break;
				}
				switch (_phase2.m._challengeInfoType)
				{
				case 0:
					index9 = 7;
					break;
				case 1:
					index9 = 8;
					break;
				}
				num38 = _phase2.m.SetPrize(_assetManager, _mapData, _listPinInfo, _phase2.m._objListPrize[index9], _phase2.m._rainbowID, otomodachi: false, -1);
				_phase2.m._prizeWindowType = num38;
				if (num38 != -1)
				{
					_phase2.m._objListPrize[index9].SetActive(value: true);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index9], active: true);
					GameObject gameObject7 = _phase2.m._objListPrize[index9].gameObject;
					gameObject7.SetActive(value: true);
					_phase2.m._prize = gameObject7.GetComponent<Animator>();
					_phase2.m._prize.Play("In", 0, 0f);
					switch (_phase2.m._challengeInfoType)
					{
					case 0:
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
						break;
					case 1:
					{
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
						GameObject gameObject8 = _phase2.m._prize.gameObject;
						_phase2.m._lime = gameObject8.transform.GetChild(3).GetChild(0).gameObject.GetComponent<Animator>();
						_phase2.m._lime.Play("Lime_fun_Window_01", 0, 0f);
						_phase2.m._lemon = gameObject8.transform.GetChild(4).GetChild(0).gameObject.GetComponent<Animator>();
						_phase2.m._lemon.Play("Lemon_fun_Window_01", 0, 0f);
						_phase2.m._otohime = gameObject8.transform.GetChild(5).GetChild(0).gameObject.GetComponent<Animator>();
						_phase2.m._otohime.Play("fun_Window_01", 0, 0f);
						break;
					}
					}
				}
				_state = MonitorState.Phase2RainbowReachedChallengeClearWait;
				_timer = _DispGetWindowTime;
				ResetSkipStart();
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengeClearNoWait:
				if (_timer == 0)
				{
					_state = (GameManager.IsFinalTrack(GameManager.MusicTrackNumber) ? MonitorState.Phase2GetBonusFadeIn : MonitorState.Phase2NextRainbow);
					_timer = 30;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeClearWait:
			{
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedChallengeClearFadeOut;
				}
				int challengeInfoType2 = _phase2.m._challengeInfoType;
				if (challengeInfoType2 != 0 && challengeInfoType2 == 1)
				{
					if (_phase2.m.IsEndAnim(_phase2.m._lime))
					{
						_phase2.m._lime.Play("Lime_fun_Window_01", 0, 0f);
					}
					if (_phase2.m.IsEndAnim(_phase2.m._lemon))
					{
						_phase2.m._lemon.Play("Lemon_fun_Window_01", 0, 0f);
					}
				}
				CheckGetWindowSkipStart();
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengeClearFadeOut:
				if (_timer == 0)
				{
					if (_phase2.m._prize != null)
					{
						_phase2.m._prize.Play("Out", 0, 0f);
					}
					_state = MonitorState.Phase2RainbowReachedChallengeClearFadeOutWait;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeClearFadeOutWait:
			{
				if (!_phase2.m.IsEndAnim(_phase2.m._prize) && _timer != 0)
				{
					break;
				}
				int prizeWindowType3 = _phase2.m._prizeWindowType;
				int num40 = 7;
				num40 = prizeWindowType3;
				if (prizeWindowType3 != -1)
				{
					_phase2.m._objListPrize[num40].gameObject.SetActive(value: false);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[num40], active: false);
					_phase2.m._objListPrize[num40].SetActive(value: false);
				}
				num40 = _phase2.m._challengeInfoType;
				_phase2.m.SetActiveChildren(_phase2._challengeInfo01.gameObject.transform.GetChild(0).gameObject, active: false);
				_phase2._challengeInfo01.gameObject.SetActive(value: false);
				_phase2.m.SetActiveChildren(_phase2._challengeInfo02.gameObject, active: false);
				_phase2._challengeInfo02.gameObject.SetActive(value: false);
				int convertedTreasureID2 = _phase2.m.GetConvertedTreasureID(_mapData, _listPinInfo, _phase2.m._rainbowID, otomodachi: true);
				MapTreasureData mapTreasureData6 = Singleton<DataManager>.Instance.GetMapTreasureData(convertedTreasureID2);
				if (mapTreasureData6 != null)
				{
					ChallengeData challengeData2 = null;
					int num41 = 0;
					switch (mapTreasureData6.TreasureType)
					{
					case MapTreasureType.MapTaskMusic:
						_phase2.m._challengeInfoType = 0;
						_userData.AddUnlockMusic(UserData.MusicUnlock.Base, mapTreasureData6.MusicId.id);
						num41 = GameManager.SelectDifficultyID[_monitorID];
						_userData.Activity.TaskMusicClear(mapTreasureData6.MusicId.id, num41);
						break;
					case MapTreasureType.Challenge:
						_phase2.m._challengeInfoType = 1;
						challengeData2 = Singleton<DataManager>.Instance.GetChallengeData(mapTreasureData6.Challenge.id);
						if (challengeData2 != null)
						{
							_userData.AddUnlockMusic(UserData.MusicUnlock.Base, challengeData2.Music.id);
							num41 = GameManager.SelectDifficultyID[_monitorID];
							_userData.Activity.ChallengeMusicClear(challengeData2.Music.id, num41);
						}
						break;
					}
				}
				_state = (GameManager.IsFinalTrack(GameManager.MusicTrackNumber) ? MonitorState.Phase2GetBonusFadeIn : MonitorState.Phase2NextRainbow);
				_timer = 10;
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengeFailedFadeIn:
				if (_timer == 0)
				{
					_phase2._restPinMeter.gameObject.SetActive(value: false);
					_phase2._totalBonusMeter.gameObject.SetActive(value: false);
					_phase2._challengeInfo01.gameObject.SetActive(value: true);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo01.gameObject.transform.GetChild(0).gameObject, active: false);
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
					{
						_phase2._challengeInfo01.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(value: true);
						int challengeID = _phase2.m.GetChallengeID(_mapData, _listPinInfo, _phase2.m._rainbowID);
						_phase2.SetLifeInfo(challengeID);
						break;
					}
					case 0:
						_phase2._challengeInfo01.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(value: true);
						break;
					}
					if (_phase2.m._isChallengeDifficultyOK)
					{
						_phase2._challengeInfo01.Play("StageFailed", 0, 0f);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_SONG_FAILED, _monitorID);
					}
					else
					{
						_phase2._challengeInfo01.Play("In", 0, 0f);
					}
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000257, _monitorID);
					_phase2.m.SetChallengeLockedInfo(_assetManager, _mapData, _listPinInfo, _phase2._challengeInfo02.gameObject, _phase2.m._rainbowID);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo02.gameObject, active: false);
					_phase2._challengeInfo02.gameObject.SetActive(value: true);
					_phase2._challengeInfo02.gameObject.transform.GetChild(0).gameObject.SetActive(value: true);
					int layerIndex = _phase2._challengeInfo02.GetLayerIndex("Base Layer");
					_phase2._challengeInfo02.SetLayerWeight(layerIndex, 1f);
					_phase2._challengeInfo02.Play("In", 0, 0f);
					layerIndex = _phase2._challengeInfo02.GetLayerIndex("Color Layer");
					_phase2._challengeInfo02.SetLayerWeight(layerIndex, 1f);
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
						_phase2._challengeInfo02.Play("Color_PerfectChallenge", layerIndex, 0f);
						break;
					case 0:
						_phase2._challengeInfo02.Play("Color_Task", layerIndex, 0f);
						break;
					}
					_state = MonitorState.Phase2RainbowReachedChallengeFailedFadeInWait;
					_timer = 180;
					ResetSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeFailedFadeInWait:
			{
				isSkipedTimerZero();
				bool flag32 = false;
				if ((!_phase2.m._isChallengeDifficultyOK) ? (_timer == 0) : (_timer == 0))
				{
					_state = MonitorState.Phase2RainbowReachedChallengeFailedFadeOut;
					ResetSkipStart();
				}
				else
				{
					CheckSkipStart();
				}
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengeFailedFadeOut:
				if (_timer == 0)
				{
					_phase2._challengeInfo01.Play("Out", 0, 0f);
					_phase2._challengeInfo02.Play("Out", 0, 0f);
					_state = MonitorState.Phase2RainbowReachedChallengeInfo02FadeOutWait;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeFailedFadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2._challengeInfo01) || _timer == 0)
				{
					_phase2.m.SetActiveChildren(_phase2._challengeInfo01.gameObject.transform.GetChild(0).gameObject, active: false);
					_phase2._challengeInfo01.gameObject.SetActive(value: false);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo02.gameObject, active: false);
					_phase2._challengeInfo02.gameObject.SetActive(value: false);
					_state = MonitorState.Phase2RainbowFadeOut;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2GetBonusFadeIn:
				if (_timer == 0)
				{
					_phase2._bonusWindow.gameObject.SetActive(value: true);
					_phase2._bonusWindow.Play("In", 0, 0f);
					_phase2._blur.GetComponent<CanvasGroup>().alpha = 1f;
					for (int k = 0; k < _phase2._bonusWindow.GetBonusPartsCount(); k++)
					{
						_phase2._bonusWindow.SetActiveBonusObject(isActive: false, k);
					}
					_phase2._totalBonusMeter.gameObject.transform.parent.gameObject.SetActive(value: true);
					_phase2._totalBonusMeter.gameObject.SetActive(value: true);
					_phase2._totalBonusMeter.Play("In", 0, 0f);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_BONUS, _monitorID);
					for (int l = 0; l < _phase2.m._toatalBonusMeterChildMax; l++)
					{
						_phase2._totalBonusMeter.gameObject.transform.GetChild(l).gameObject.SetActive(value: true);
					}
					_phase2.m._objListTotalBonusMeter[0].SetNumber(_phase2.m._toatalBonusCommonValue.current);
					_phase2.m._objListTotalBonusMeter[1].SetNumber(_phase2.m._toatalBonusCommonValue.current);
					_state = MonitorState.Phase2GetBonusFadeInWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2GetBonusFadeInWait:
				if (_phase2.m.IsEndAnim(_phase2._bonusWindow.GetAnimater()) || _timer == 0)
				{
					_state = MonitorState.Phase2BonusMeterFadeIn;
					_timer = 0;
				}
				break;
			case MonitorState.Phase2BonusMeterFadeIn:
				if (_timer == 0)
				{
					_state = MonitorState.Phase2BonusMeterFadeInWait;
					_timer = 0;
					if (_isSpecialMap && _isBossMusic)
					{
						_phase2._travelGauge01.gameObject.SetActive(value: false);
					}
				}
				break;
			case MonitorState.Phase2BonusMeterFadeInWait:
				if (_timer == 0)
				{
					_state = MonitorState.Phase2GetBonusIconFadeInPreInit;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2GetBonusIconFadeInPreInit:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase2._bonusWindow.SetActiveBonusObject(isActive: true, _phase2.m._bonusIconDispCount);
				bool flag29 = false;
				if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTicketGrade)
				{
					if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point > 100)
					{
						flag29 = true;
					}
				}
				else if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point != 0)
				{
					flag29 = true;
				}
				if (flag29)
				{
					_phase2._bonusWindow.PlayAnimationBonusParts(_phase2.m._bonusIconDispCount, "State_Active", 0, 0f);
				}
				else
				{
					_phase2._bonusWindow.PlayAnimationBonusParts(_phase2.m._bonusIconDispCount, "State_NoActive", 0, 0f);
				}
				_state = MonitorState.Phase2GetBonusIconFadeIn;
				_timer = 1;
				break;
			}
			case MonitorState.Phase2GetBonusIconFadeIn:
			{
				isSkipedTimerZero();
				if (_timer != 0)
				{
					break;
				}
				bool flag41 = false;
				if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTicketGrade)
				{
					if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point > 100)
					{
						flag41 = true;
					}
				}
				else if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point != 0)
				{
					flag41 = true;
				}
				if (flag41)
				{
					int num98 = (int)_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point;
					int index15 = 0;
					bool flag42 = false;
					switch (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind)
					{
					case BounusIconDispInfo.BonusKind.BonusKindChara:
						index15 = 0;
						num98 /= 1000;
						flag42 = true;
						break;
					case BounusIconDispInfo.BonusKind.BonusKindCleaRank:
						index15 = 1;
						num98 /= 1000;
						flag42 = true;
						break;
					case BounusIconDispInfo.BonusKind.BonusKindPlayBonusMusic:
						index15 = 2;
						num98 /= 1000;
						flag42 = true;
						break;
					case BounusIconDispInfo.BonusKind.BonusKindTrackNum:
						index15 = 3;
						break;
					case BounusIconDispInfo.BonusKind.BonusKindTicketGrade:
						index15 = 4;
						break;
					}
					if (flag42)
					{
						_phase2.m._listListBonusIconPoint[_phase2.m._bonusIconDispCount][index15].SetNumber(num98);
					}
					else if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTicketGrade)
					{
						uint point = _phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point;
						((BonusTicketObject)_phase2._bonusWindow.GetBonusObject(_phase2.m._bonusIconDispCount, 4)).SetTextNumBonus($"×{(float)point / 100f}");
					}
					else if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTrackNum)
					{
						uint point2 = _phase2.m._dispInfo[_phase2.m._bonusIconDispCount].point;
						((BonusTrackObject)_phase2._bonusWindow.GetBonusObject(_phase2.m._bonusIconDispCount, 3)).SetTextNumBonus($"×{point2}");
					}
					_phase2._bonusWindow.PlayAnimationBonusParts(_phase2.m._bonusIconDispCount, "In_Active", 0, 0f);
					if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindChara)
					{
						BonusCharaObject obj = (BonusCharaObject)_phase2._bonusWindow.GetBonusObject(_phase2.m._bonusIconDispCount, 0);
						obj.SetActiveMask(isActive: false);
						obj.SetActiveMask(isActive: true);
					}
				}
				_phase2.m._toatalBonusMeterValue = _phase2.m._dispInfo[_phase2.m._bonusIconDispCount].addPoint;
				for (int num99 = 0; num99 < _phase2.m._toatalBonusMeterChildMax; num99++)
				{
					_phase2.m._objListTotalBonusMeter[num99].SetNumber(_phase2.m._toatalBonusMeterValue);
				}
				if (flag41)
				{
					_phase2._totalBonusMeter.Play("Action", 0, 0f);
					if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTicketGrade)
					{
						if (_ticketID > 0)
						{
							bool flag43 = false;
							bool flag44 = false;
							bool flag45 = false;
							TicketData ticketData = null;
							int challengeInfoType2 = _ticketID;
							if ((uint)(challengeInfoType2 - -1) <= 1u)
							{
								flag43 = true;
								flag45 = true;
							}
							if (!flag43)
							{
								ticketData = Singleton<DataManager>.Instance.GetTicket(_ticketID);
								if (ticketData != null)
								{
									switch ((int)TicketSelectMonitor.ConvertTicketKind(ticketData))
									{
									case -1:
									case 0:
										flag45 = true;
										break;
									case 3:
										SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
										flag44 = true;
										break;
									case 2:
										SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET_DX, _monitorID);
										flag44 = true;
										break;
									case 1:
										SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET_DX, _monitorID);
										flag44 = true;
										break;
									case 4:
										SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
										flag44 = true;
										break;
									case 5:
										SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
										flag44 = true;
										break;
									case 6:
										SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
										flag44 = true;
										break;
									}
								}
							}
							if (!flag45 && !flag44)
							{
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
							}
						}
					}
					else
					{
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
					}
				}
				_state = MonitorState.Phase2GetBonusIconFadeInWait;
				_timer = 0;
				break;
			}
			case MonitorState.Phase2GetBonusIconFadeInWait:
			{
				isSkipedTimerZero();
				bool flag34 = false;
				if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTicketGrade)
				{
					if (_timer == 0)
					{
						flag34 = true;
					}
				}
				else
				{
					flag34 = _timer == 0;
				}
				if (flag34)
				{
					_phase2._totalBonusMeter.Play("Action", 0, 1f);
					_state = MonitorState.Phase2GetBonusIconFadeOut;
					_timer = 0;
				}
				break;
			}
			case MonitorState.Phase2GetBonusIconFadeOut:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_state = MonitorState.Phase2GetBonusIconFadeOutWait;
					_timer = 0;
					SkipStart();
				}
				break;
			case MonitorState.Phase2GetBonusIconFadeOutWait:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_phase2.m._bonusIconDispCount++;
					if (_phase2.m._bonusIconDispCount == _phase2.m._bonusIconMax)
					{
						_state = MonitorState.Phase2GetStockSet;
						_timer = 60;
					}
					else
					{
						_state = MonitorState.Phase2MoveBonusMiniIcon;
					}
				}
				break;
			case MonitorState.Phase2MoveBonusMiniIcon:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_state = MonitorState.Phase2MoveBonusMiniIconWait;
					_timer = 10;
				}
				break;
			case MonitorState.Phase2MoveBonusMiniIconWait:
				if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTicketGrade)
				{
					ResetSkipStart();
				}
				else
				{
					isSkipedTimerZero();
				}
				if (_timer == 0)
				{
					_state = MonitorState.Phase2GetBonusIconJudge;
				}
				break;
			case MonitorState.Phase2GetBonusIconJudge:
				isSkipedTimerZero();
				if (_phase2.m._bonusIconDispCount >= _phase2.m._bonusIconMax)
				{
					_state = MonitorState.Phase2GetStockSet;
					break;
				}
				_state = MonitorState.Phase2GetBonusIconFadeInPreInit;
				if (_phase2.m._dispInfo[_phase2.m._bonusIconDispCount].bonusKind == BounusIconDispInfo.BonusKind.BonusKindTrackNum)
				{
					_timer = 30;
				}
				break;
			case MonitorState.Phase2GetStockSet:
				if (_userData.Detail.MapStock > 0)
				{
					_state = MonitorState.Phase2GetStockInWait;
					_timer = 30;
				}
				else
				{
					_state = MonitorState.Phase2GetBonusFadeOut;
				}
				break;
			case MonitorState.Phase2GetStockInWait:
				if (_timer == 0)
				{
					_phase2.m._toatalBonusMeterValue += (uint)_userData.Detail.MapStock;
					_phase2._objMapStock.SetActive(value: true);
					_phase2._mapStockController.SetDownArrowActive(active: false);
					_phase2._mapStockController.SetNumber((uint)_userData.Detail.MapStock);
					_state = MonitorState.Phase2GetStockUpdateWait;
				}
				break;
			case MonitorState.Phase2GetStockUpdateWait:
				if (_timer == 0)
				{
					int num12 = 40;
					_phase2.m._stockBonusValue.start = (uint)_userData.Detail.MapStock;
					_phase2.m._stockBonusValue.current = (uint)_userData.Detail.MapStock;
					_phase2.m._stockBonusValue.diff = (uint)(_userData.Detail.MapStock / num12);
					_phase2.m._stockBonusValue.end = 0u;
					_phase2.m._stockBonusValue.sub = true;
					_phase2._stockWindow.Play("Out", 0, 0f);
					_phase2._totalBonusMeter.Play("Stock_Out", 0, 0f);
					_state = MonitorState.Phase2GetStockUpdate;
					_timer = num12;
				}
				break;
			case MonitorState.Phase2GetStockUpdate:
				_phase2.m._stockBonusValue.UpdateValue();
				_ = _phase2.m._toatalBonusMeterValue;
				_ = _phase2.m._stockBonusValue.current;
				if (_timer == 0)
				{
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
					_phase2._mapStockController.SetNumber(0u);
					for (int num93 = 0; num93 < _phase2.m._toatalBonusMeterChildMax; num93++)
					{
						_phase2.m._objListTotalBonusMeter[num93].SetNumber(_phase2.m._toatalBonusMeterValue);
					}
					_state = MonitorState.Phase2GetStockOut;
					_timer = 45;
				}
				break;
			case MonitorState.Phase2GetStockOut:
				if (_timer == 0)
				{
					_phase2._objMapStock.SetActive(value: false);
					_state = MonitorState.Phase2GetBonusFadeOut;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2GetBonusFadeOut:
				if (_timer == 0)
				{
					_phase2._bonusWindow.Play("Out", 0, 0f);
					_phase2._blur.GetComponent<CanvasGroup>().alpha = 0f;
					_state = MonitorState.Phase2GetBonusFadeOutWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2GetBonusFadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2._bonusWindow.GetAnimater()) || _timer == 0)
				{
					_phase2._bonusWindow.gameObject.SetActive(value: false);
					_state = MonitorState.Phase2MeterFadeIn;
					_timer = 0;
					ResetSkipStart();
				}
				break;
			case MonitorState.Phase2MeterFadeIn:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase2._totalBonusMeter.Play("Move", 0, 0f);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_ZOOM, _monitorID);
				_phase2._restPinMeter.gameObject.SetActive(value: true);
				_phase2._restPinMeter.gameObject.GetComponent<CanvasGroup>().alpha = 1f;
				for (int num76 = 0; num76 < _phase2.m._restPinMeterChildMax; num76++)
				{
					_phase2._restPinMeter.gameObject.transform.GetChild(num76).gameObject.SetActive(value: true);
				}
				_phase2._ground.gameObject.transform.GetChild(2).gameObject.transform.GetChild(1).gameObject.SetActive(value: true);
				_ = _phase2.m._valueListRainbow[_phase2.m._rainbowID];
				int num77 = _phase2.m._distanceBase[_phase2.m._rainbowID];
				Monitor.MapResult.Common.CommonValueUint commonValueUint3 = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID];
				uint start7 = commonValueUint3.start;
				uint start8 = (uint)num77 - start7;
				_phase2.m._remainUntilPinCommonValue.start = start8;
				uint end2 = commonValueUint3.end;
				if ((uint)num77 > end2)
				{
					_phase2.m._remainUntilPinCommonValue.end = (uint)num77 - end2;
				}
				else
				{
					_phase2.m._remainUntilPinCommonValue.end = 0u;
				}
				_phase2.m._remainUntilPinCommonValue.current = _phase2.m._remainUntilPinCommonValue.start;
				if (!_mapData.IsInfinity)
				{
					_phase2.m._remainUntilPinCommonValue.diff = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID].diff;
					_phase2.m._remainUntilPinCommonValue.sub = true;
				}
				else
				{
					_phase2.m._remainUntilPinCommonValue.diff = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID].diff;
					_phase2.m._remainUntilPinCommonValue.sub = false;
				}
				if (_mapData.IsInfinity)
				{
					_phase2.m._remainUntilPinCommonValue.start = _phase2.m._distanceStart[_phase2.m._rainbowID] + start7;
					_phase2.m._remainUntilPinCommonValue.current = _phase2.m._remainUntilPinCommonValue.start;
					_phase2.m._remainUntilPinCommonValue.end = _phase2.m._distanceStart[_phase2.m._rainbowID] + end2;
					int i3 = _listPinInfo.Count - 1;
					uint prizeDistance4 = _phase2.m.GetPrizeDistance(_listPinInfo, i3);
					if (_current >= prizeDistance4)
					{
						_phase2.m._remainUntilPinCommonValue.start = _current;
						_phase2.m._remainUntilPinCommonValue.current = _phase2.m._remainUntilPinCommonValue.start;
						_phase2.m._remainUntilPinCommonValue.end = _total;
					}
				}
				uint current8 = _phase2.m._remainUntilPinCommonValue.current;
				_phase2.m._objListRestPinMeter[0].SetNumber(current8);
				_phase2.m._objListRestPinMeter[1].SetNumber(current8);
				_phase2.m._objListRestPinMeter[2].SetNumber(current8);
				_phase2.m._objListRestPinMeter[3].SetNumber(current8);
				_phase2._restPinMeter.Play("in");
				_phase2.m._totalMapRunMeterValue = _current;
				_phase2.m._objListTotalMapRunMeter[0].SetNumber(_phase2.m._totalMapRunMeterValue);
				_state = MonitorState.Phase2MeterFadeInWait;
				_timer = 60;
				break;
			}
			case MonitorState.Phase2MeterFadeInWait:
			{
				if (!_phase2.m.IsEndAnim(_phase2._totalBonusMeter) && _timer != 0)
				{
					break;
				}
				_state = MonitorState.Phase2AddRainbow;
				uint num22 = _total - _current;
				_ = _phase2.m._valueListRainbow[_phase2.m._rainbowID];
				_ = _phase2.m._distanceBase[_phase2.m._rainbowID];
				Monitor.MapResult.Common.CommonValueUint commonValueUint = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID];
				uint end = commonValueUint.end;
				uint start = commonValueUint.start;
				uint num23 = end - start;
				_phase2.m._toatalBonusCommonValue.start = num22;
				if (num22 > num23)
				{
					_phase2.m._toatalBonusCommonValue.end = num22 - num23;
				}
				else
				{
					_phase2.m._toatalBonusCommonValue.end = 0u;
				}
				_phase2.m._toatalBonusCommonValue.current = _phase2.m._toatalBonusCommonValue.start;
				_phase2.m._toatalBonusCommonValue.diff = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID].diff;
				_phase2.m._toatalBonusCommonValue.sub = true;
				if (!_mapData.IsInfinity)
				{
					break;
				}
				int i2 = _listPinInfo.Count - 1;
				uint prizeDistance = _phase2.m.GetPrizeDistance(_listPinInfo, i2);
				if (_current >= prizeDistance)
				{
					num23 = num22;
					_phase2.m._toatalBonusCommonValue.start = num22;
					if (num22 > num23)
					{
						_phase2.m._toatalBonusCommonValue.end = num22 - num23;
					}
					else
					{
						_phase2.m._toatalBonusCommonValue.end = 0u;
					}
					_phase2.m._toatalBonusCommonValue.current = _phase2.m._toatalBonusCommonValue.start;
				}
				break;
			}
			case MonitorState.Phase2AddRainbow:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					Animator component10 = _phase2.m._Derakkuma2.GetComponent<Animator>();
					int layerIndex14 = component10.GetLayerIndex("Side");
					component10.SetLayerWeight(layerIndex14, 1f);
					if (_isSetLoopSE1)
					{
						SoundManager.StopSE(_loopSE1);
						_isSetLoopSE1 = false;
					}
					if (_isCardPass)
					{
						SoundManager.StopSE(_loopSE2);
						_isSetLoopSE2 = false;
					}
					switch (_phase2.m._RoadSpeedType)
					{
					case 0:
						component10.Play("S_Run_R_01", layerIndex14, 0f);
						_phase2.m._DerakkumaSmoke01.SetActive(value: true);
						_phase2.m._DerakkumaSmoke = _phase2.m._DerakkumaSmoke01;
						_loopSE1 = SoundManager.PlayLoopSE(Mai2.Mai2Cue.Cue.SE_MAP_MOVE_WALK_01, _monitorID);
						break;
					case 1:
						component10.Play("S_Run_R_02", layerIndex14, 0f);
						_phase2.m._DerakkumaSmoke02.SetActive(value: true);
						_phase2.m._DerakkumaSmoke = _phase2.m._DerakkumaSmoke02;
						_loopSE1 = SoundManager.PlayLoopSE(Mai2.Mai2Cue.Cue.SE_MAP_MOVE_WALK_02, _monitorID);
						break;
					case 2:
						component10.Play("S_Run_R_03", layerIndex14, 0f);
						_phase2.m._DerakkumaSmoke03.SetActive(value: true);
						_phase2.m._DerakkumaSmoke = _phase2.m._DerakkumaSmoke03;
						_loopSE1 = SoundManager.PlayLoopSE(Mai2.Mai2Cue.Cue.SE_MAP_MOVE_WALK_03, _monitorID);
						break;
					}
					_isSetLoopSE1 = true;
					if (_isCardPass)
					{
						_loopSE2 = SoundManager.PlayLoopSE(Mai2.Mai2Cue.Cue.SE_MAP_MOVE_BOOST_01, _monitorID, 1);
						_isSetLoopSE2 = true;
						component10 = _phase2.m._DerakkumaFire.GetComponent<Animator>();
						component10.Play("Loop", 0, 0f);
					}
					_state = MonitorState.Phase2AddRainbowWait;
					_timer = 120;
					int num91 = 0;
					num91 = ((_phase2.m._rainbowID < _listPinInfo.Count - 1) ? _phase2.m._rainbowID : (_phase2.m._valueListRainbow.Count - 1));
					float num92 = _timer;
					if (_phase2.m._valueListRainbow[num91].diff != 0f)
					{
						bool flag37 = false;
						if (_phase2.m._valueListRainbow[num91].diff > _phase2.m._paramRainbowMinDiff)
						{
							num92 = (_phase2.m._valueListRainbow[num91].end - _phase2.m._valueListRainbow[num91].start) / _phase2.m._valueListRainbow[num91].diff;
							if (num92 >= (float)(_phase2.m._paramTotalTime * 2))
							{
								flag37 = true;
							}
						}
						else
						{
							flag37 = true;
						}
						if (flag37)
						{
							num92 = ((!_mapData.IsInfinity) ? ((float)((_phase2.m._valueListRainbowUint[num91].end - _phase2.m._valueListRainbowUint[num91].start) / _phase2.m._valueListRainbowUint[num91].diff)) : ((float)((_phase2.m._valueListRainbowUint[num91].end - _phase2.m._valueListRainbowUint[num91].start) / _phase2.m._valueListRainbowUint[num91].diff)));
						}
						if (_mapData.IsInfinity)
						{
							uint prizeDistance5 = _phase2.m.GetPrizeDistance(_listPinInfo, _listPinInfo.Count - 1);
							if (_phase2.m._remainUntilPinCommonValue.current >= prizeDistance5)
							{
								_phase2.m._valueListRainbowUint[num91].start = _phase2.m._remainUntilPinCommonValue.current;
								_phase2.m._valueListRainbowUint[num91].end = _phase2.m._remainUntilPinCommonValue.current + _phase2.m._toatalBonusCommonValue.current;
								_phase2.m._valueListRainbowUint[num91].current = _phase2.m._valueListRainbowUint[num91].start;
								_phase2.m._valueListRainbowUint[num91].diff = (_phase2.m._valueListRainbowUint[num91].end - _phase2.m._valueListRainbowUint[num91].start) / _phase2.m._paramMinWaitTime2;
								_phase2.m._remainUntilPinCommonValue.diff = _phase2.m._valueListRainbowUint[num91].diff;
								_phase2.m._toatalBonusCommonValue.diff = _phase2.m._valueListRainbowUint[num91].diff;
							}
						}
						num92 += 1f;
					}
					_timer = (int)num92 + (int)_phase2.m._paramAddFrame;
					_sub_count = 0;
				}
				CheckRainbowSkipStart();
				break;
			case MonitorState.Phase2AddRainbowWait:
			{
				isSkipedTimerZero();
				bool flag18 = false;
				int num43 = _phase2.m._rainbowID + 1;
				bool flag19 = num43 >= _phase2.m._rainbowEnd || num43 >= _listPinInfo.Count;
				bool flag20 = false;
				bool flag21 = false;
				flag21 = flag19 && _mapData.IsInfinity;
				int num44 = _phase2.m._rainbowID;
				bool flag22 = false;
				if (_phase2.m._nextOtomodachiInsertID != -1 && num44 == _phase2.m._nextOtomodachiInsertID && num44 == _listPinInfo.Count - 1 && _phase2.m._valueListRainbow[num44].end >= 100f && !_phase2.m._nextOtomodachiNothing)
				{
					flag22 = true;
				}
				Monitor.MapResult.Common.CommonValue commonValue = null;
				if (!flag21)
				{
					commonValue = _phase2.m._valueListRainbow[num44];
				}
				else if (flag22)
				{
					commonValue = _phase2.m._valueListRainbow[num44];
				}
				else if (num44 >= _listPinInfo.Count - 1)
				{
					int num45 = _phase2.m._valueListRainbow.Count - 1;
					commonValue = _phase2.m._valueListRainbow[num45];
					num44 = num45;
				}
				else
				{
					commonValue = _phase2.m._valueListRainbow[num44];
				}
				bool flag23 = false;
				if (_phase2.m._valueListRainbow[num44].diff > _phase2.m._paramRainbowMinDiff)
				{
					if ((_phase2.m._valueListRainbow[num44].end - _phase2.m._valueListRainbow[num44].start) / _phase2.m._valueListRainbow[num44].diff >= (float)(_phase2.m._paramTotalTime * 2))
					{
						flag23 = true;
					}
				}
				else
				{
					flag23 = true;
				}
				bool flag24 = false;
				if (_isSkip || _phase2.m._valueListRainbowCountUpRate[num44] == 0 || (_sub_count >= _phase2.m._valueListRainbowCountUpRate[num44] && _sub_count % _phase2.m._valueListRainbowCountUpRate[num44] == 0L))
				{
					flag24 = true;
				}
				if (!flag21)
				{
					if (flag24)
					{
						if (_isSkip)
						{
							_phase2.m._toatalBonusCommonValue.current = _phase2.m._toatalBonusCommonValue.end;
						}
						_phase2.m._toatalBonusCommonValue.UpdateValue();
					}
				}
				else if (flag24)
				{
					if (_isSkip)
					{
						_phase2.m._toatalBonusCommonValue.current = _phase2.m._toatalBonusCommonValue.end;
					}
					flag18 = _phase2.m._toatalBonusCommonValue.UpdateValue();
				}
				_phase2.m._objListTotalBonusMeter[0].SetNumber(_phase2.m._toatalBonusCommonValue.current);
				_phase2.m._objListTotalBonusMeter[1].SetNumber(_phase2.m._toatalBonusCommonValue.current);
				Monitor.MapResult.Common.CommonValueUint remainUntilPinCommonValue = _phase2.m._remainUntilPinCommonValue;
				if (flag24)
				{
					if (_isSkip)
					{
						remainUntilPinCommonValue.current = remainUntilPinCommonValue.end;
					}
					remainUntilPinCommonValue.UpdateValue();
				}
				_phase2.m._objListRestPinMeter[0].SetNumber(remainUntilPinCommonValue.current);
				_phase2.m._objListRestPinMeter[1].SetNumber(remainUntilPinCommonValue.current);
				_phase2.m._objListRestPinMeter[2].SetNumber(remainUntilPinCommonValue.current);
				_phase2.m._objListRestPinMeter[3].SetNumber(remainUntilPinCommonValue.current);
				if (_mapData.IsInfinity)
				{
					uint current2 = remainUntilPinCommonValue.current;
					_phase2.m._totalMapRunMeterValue = current2;
					_phase2.m._objListTotalMapRunMeter[0].SetNumber(_phase2.m._totalMapRunMeterValue);
				}
				else
				{
					uint num46 = _phase2.m._distanceStart[num44];
					uint current3 = remainUntilPinCommonValue.current;
					uint num47 = 0u;
					if ((uint)_phase2.m._distanceBase[num44] >= current3)
					{
						num47 = (uint)_phase2.m._distanceBase[num44] - current3;
					}
					uint totalMapRunMeterValue = num46 + num47;
					_phase2.m._totalMapRunMeterValue = totalMapRunMeterValue;
					_phase2.m._objListTotalMapRunMeter[0].SetNumber(_phase2.m._totalMapRunMeterValue);
				}
				float start3 = commonValue.start;
				if (flag19 && start3 >= 100f)
				{
					flag20 = true;
					if (!_mapData.IsInfinity && num43 >= _listPinInfo.Count)
					{
						_phase2.m._isEndPinClear = true;
					}
				}
				uint prizeDistance3 = _phase2.m.GetPrizeDistance(_listPinInfo, _phase2.m._rainbowID);
				uint num48 = 0u;
				if (_phase2.m._rainbowID > 0)
				{
					num48 = _phase2.m.GetPrizeDistance(_listPinInfo, _phase2.m._rainbowID - 1);
				}
				uint num49 = prizeDistance3 - num48;
				if (num49 > 10000)
				{
					num49 /= 100;
					num49 *= _phase2.m._paramDispPercent;
					num49 = num48 + num49;
				}
				else
				{
					float num50 = (float)num49 / 100f;
					num50 *= (float)_phase2.m._paramDispPercent;
					num49 = num48 + (uint)num50;
				}
				bool flag25 = flag21 && _phase2.m.GetPrizeDistance(_listPinInfo, num44) == _total;
				bool flag26 = flag21 && _phase2.m.GetPrizeDistance(_listPinInfo, num44) <= _total && num44 >= _listPinInfo.Count - 1;
				bool flag27 = !flag21 || flag22 || flag25 || flag26;
				bool flag28 = _phase2.m._nextOtomodachiNothing;
				if (_phase2.m._nextOtomodachiNothing && num44 < _listPinInfo.Count - 1)
				{
					flag28 = false;
				}
				if (!flag20 && !_phase2.m._isUpdateNearPin && _phase2.m._rainbowID <= _listPinInfo.Count - 1 && _total >= num49 && flag27 && !flag28 && _timer <= _phase2.m._paramMinWaitTime2 + _phase2.m._paramAddFrame)
				{
					_phase2.m._isSetPosFarPin = false;
					_phase2.m._isUpdateFarPin = false;
					_phase2.m._objFarPin.SetActive(value: false);
					_phase2.m._objFarPinGhost.SetActive(value: false);
					_phase2.m._isUpdateNearPin = true;
					if (!_phase2.m._isSetPosNearPin)
					{
						_phase2.m._nearPinX.start = _phase2.m._paramNearPinStart;
					}
					else
					{
						_phase2.m._nearPinX.start = _phase2.m._nearPinX.current;
					}
					if (_phase2.m.IsGetPrize(_listPinInfo, num44, _total))
					{
						_phase2.m._nearPinX.end = _phase2.m._paramNearPinReached;
					}
					else
					{
						_phase2.m._nearPinX.end = _phase2.m._paramNearPinUnreached;
					}
					_phase2.m._nearPinX.diff = 0f;
					_phase2.m._nearPinX.diff = (_phase2.m._nearPinX.end - _phase2.m._nearPinX.start) / (float)_phase2.m._paramMinWaitTime2;
					_phase2.m._nearPinX.current = _phase2.m._nearPinX.start;
					int otomodachi_music_id3 = -1;
					if (_otomodachiMusicID != null && _otomodachiMusicID.Count > 0 && num44 - _phase2.m._rainbowStart < _otomodachiMusicID.Count)
					{
						otomodachi_music_id3 = _otomodachiMusicID[num44 - _phase2.m._rainbowStart];
					}
					_phase2.m.SetNearPin(_assetManager, _mapData, _listPinInfo, num44, otomodachi_music_id3, reached: false, _isSpecialMap);
				}
				if (!flag21)
				{
					if (flag23)
					{
						if (_isSkip)
						{
							_phase2.m._valueListRainbowUint[num44].current = _phase2.m._valueListRainbowUint[num44].end;
						}
						flag18 = _phase2.m._valueListRainbowUint[num44].UpdateValue();
					}
					else
					{
						if (_isSkip)
						{
							commonValue.current = commonValue.end;
						}
						flag18 = commonValue.UpdateValue();
					}
				}
				else if (flag22)
				{
					if (flag23)
					{
						if (_isSkip)
						{
							_phase2.m._valueListRainbowUint[num44].current = _phase2.m._valueListRainbowUint[num44].end;
						}
						flag18 = _phase2.m._valueListRainbowUint[num44].UpdateValue();
					}
					else
					{
						if (_isSkip)
						{
							commonValue.current = commonValue.end;
						}
						flag18 = commonValue.UpdateValue();
					}
				}
				if (_phase2.m._isUpdateNearPin)
				{
					if (_isSkip)
					{
						_phase2.m._nearPinX.current = _phase2.m._nearPinX.end;
					}
					_phase2.m._nearPinX.UpdateValue();
					float current4 = _phase2.m._nearPinX.current;
					float num51 = 0f;
					num51 = _phase2.m._objNearPin.transform.localPosition.y;
					_phase2.m._objNearPin.transform.localPosition = new Vector3(current4, num51, 0f);
					num51 = _phase2.m._objNearPinGhost.transform.localPosition.y;
					_phase2.m._objNearPinGhost.transform.localPosition = new Vector3(current4, num51, 0f);
				}
				_phase2._imgRainbow01.fillAmount = commonValue.current / 100f;
				float z2 = 90f - 1.8f * commonValue.current;
				_phase2._objRainbowReached01.transform.localRotation = Quaternion.Euler(0f, 0f, z2);
				_phase2.m.ScrollRoad(_phase2._ground.gameObject);
				if (flag18 || _timer == 0)
				{
					Animator component7 = _phase2.m._Derakkuma2.GetComponent<Animator>();
					int layerIndex8 = component7.GetLayerIndex("Result");
					component7.SetLayerWeight(layerIndex8, 0f);
					layerIndex8 = component7.GetLayerIndex("Side");
					component7.SetLayerWeight(layerIndex8, 1f);
					component7.Play("S_Default_R", layerIndex8, 0f);
					if (_phase2.m._DerakkumaSmoke != null)
					{
						_phase2.m._DerakkumaSmoke.SetActive(value: false);
					}
					if (_isSetLoopSE1)
					{
						SoundManager.StopSE(_loopSE1);
						_isSetLoopSE1 = false;
					}
					if (_isCardPass && _isSetLoopSE2)
					{
						SoundManager.StopSE(_loopSE2);
						_isSetLoopSE2 = false;
					}
					_phase2.m._isSetPosNearPin = false;
					_phase2.m._isUpdateNearPin = false;
					uint num52 = 0u;
					num52 = _phase2.m._toatalBonusCommonValue.end;
					_phase2.m._objListTotalBonusMeter[0].SetNumber(num52);
					_phase2.m._objListTotalBonusMeter[1].SetNumber(num52);
					num52 = _phase2.m._remainUntilPinCommonValue.end;
					_phase2.m._objListRestPinMeter[0].SetNumber(num52);
					_phase2.m._objListRestPinMeter[1].SetNumber(num52);
					_phase2.m._objListRestPinMeter[2].SetNumber(num52);
					_phase2.m._objListRestPinMeter[3].SetNumber(num52);
					if (_mapData.IsInfinity)
					{
						uint totalMapRunMeterValue2 = num52;
						_phase2.m._totalMapRunMeterValue = totalMapRunMeterValue2;
						_phase2.m._objListTotalMapRunMeter[0].SetNumber(_phase2.m._totalMapRunMeterValue);
					}
					else
					{
						uint num53 = _phase2.m._distanceStart[num44];
						uint num54 = num52;
						uint num55 = 0u;
						if ((uint)_phase2.m._distanceBase[num44] >= num54)
						{
							num55 = (uint)_phase2.m._distanceBase[num44] - num54;
						}
						uint totalMapRunMeterValue3 = num53 + num55;
						_phase2.m._totalMapRunMeterValue = totalMapRunMeterValue3;
						_phase2.m._objListTotalMapRunMeter[0].SetNumber(_phase2.m._totalMapRunMeterValue);
					}
					if (!flag21)
					{
						if (commonValue.end >= 100f)
						{
							_state = MonitorState.Phase2RainbowReached;
							if (_phase2.m._rainbowReleasePin >= 0 && _phase2.m._rainbowID == _phase2.m._rainbowReleasePin && !_phase2.m._isReleasePinOver)
							{
								_phase2.m._isReleasePinOver = true;
								if (_phase2.m._isReleasePinOver)
								{
									List<UserMapData> list = new List<UserMapData>();
									List<UserMapData> list2 = Singleton<MapMaster>.Instance.RefUserMapList[_monitorID];
									foreach (var item in list2.Select((UserMapData value, int index) => new { value, index }))
									{
										list.Add(item.value);
										if (list[list.Count - 1].ID == _mapID)
										{
											list[list.Count - 1].Distance = _phase2.m._distanceEnd[_phase2.m._rainbowID];
										}
									}
									for (int num56 = 0; num56 < list.Count; num56++)
									{
										UserMapData userMapData = list[num56];
										UserMapData[] source = list.ToArray();
										foreach (int id in userMapData.ReleaseIds)
										{
											UserMapData userMapData2 = source.FirstOrDefault((UserMapData m) => m.ID == id);
											if (userMapData2 == null)
											{
												continue;
											}
											if (!Singleton<MapMaster>.Instance.IsRelease(userMapData2.ID, userMapData2.Distance))
											{
												list[num56].IsLock = true;
											}
											else
											{
												list[num56].IsLock = false;
											}
											if (list2[num56].IsEvent || list[num56].IsLock)
											{
												continue;
											}
											int select_id = _mapID;
											int mapID = list[num56].ID;
											int num57 = _userData.MapList.FindIndex((UserMapData m) => m.ID == mapID);
											int num58 = list[num56].ReleaseIds.FindIndex((int m) => m == select_id);
											if (num57 >= 0 || num58 < 0)
											{
												continue;
											}
											MapData mapData = Singleton<DataManager>.Instance.GetMapData(mapID);
											int num59 = 0;
											if (mapData != null)
											{
												num59 = mapData.OpenEventId.id;
												if (Singleton<EventManager>.Instance.IsOpenEvent(num59))
												{
													_phase2.m._releaseIslandID.Add(list[num56].ID);
												}
											}
										}
									}
								}
							}
							if (flag20)
							{
								_state = MonitorState.Phase2RainbowFadeOut;
							}
						}
						else
						{
							_state = MonitorState.Phase2NextRainbowJudge;
							int id3 = _listPinInfo[_phase2.m._rainbowID].TreasureId.id;
							if (Singleton<DataManager>.Instance.GetMapTreasureData(id3) != null && Singleton<DataManager>.Instance.GetMapTreasureData(id3).TreasureType == MapTreasureType.Otomodachi)
							{
								_state = MonitorState.Phase2RainbowReachedOtomodachiFadeIn;
							}
							int num60 = _phase2.m._rainbowID + 1;
							if (num60 >= _phase2.m._rainbowEnd)
							{
								if (num60 >= _listPinInfo.Count)
								{
									num60 = _listPinInfo.Count - 1;
								}
								if (_total < _phase2.m.GetPrizeDistance(_listPinInfo, num60))
								{
									_state = MonitorState.Phase2NextRainbowJudge;
								}
							}
						}
					}
					else
					{
						_state = MonitorState.Phase2NextRainbowJudge;
						if (_phase2.m._toatalBonusCommonValue.current == 0)
						{
							_state = MonitorState.Phase2RainbowFadeOut;
						}
						if (_phase2.m._remainUntilPinCommonValue.end >= _phase2.m._limitDistanceMax)
						{
							_phase2.m._toatalBonusCommonValue.current = 0u;
							_phase2.m._toatalBonusCommonValue.end = 0u;
							num52 = _phase2.m._toatalBonusCommonValue.end;
							_phase2.m._objListTotalBonusMeter[0].SetNumber(num52);
							_phase2.m._objListTotalBonusMeter[1].SetNumber(num52);
							_state = MonitorState.Phase2RainbowFadeOut;
						}
						if (_phase2.m.IsGetPrize(_listPinInfo, _phase2.m._rainbowID, _total) && !flag28)
						{
							if (commonValue.start < 100f && commonValue.end >= 100f && !_phase2.m._isInfinityLastPinOver)
							{
								_phase2.m._isInfinityLastPinOver = true;
								_state = MonitorState.Phase2RainbowReached;
							}
							else
							{
								int id4 = _listPinInfo[_phase2.m._rainbowID].TreasureId.id;
								if (Singleton<DataManager>.Instance.GetMapTreasureData(id4) != null && Singleton<DataManager>.Instance.GetMapTreasureData(id4).TreasureType == MapTreasureType.Otomodachi)
								{
									_state = MonitorState.Phase2RainbowReachedOtomodachiFadeIn;
								}
							}
						}
					}
					_timer = 60;
				}
				if (_phase2.m._isUpdateFarPin)
				{
					if (_isSkip)
					{
						_phase2.m._farPinX.current = _phase2.m._farPinX.end;
					}
					flag18 = _phase2.m._farPinX.UpdateValue();
					float current6 = _phase2.m._farPinX.current;
					float num61 = 0f;
					num61 = _phase2.m._objFarPin.transform.localPosition.y;
					_phase2.m._objFarPin.transform.localPosition = new Vector3(current6, num61, 0f);
					num61 = _phase2.m._objFarPinGhost.transform.localPosition.y;
					_phase2.m._objFarPinGhost.transform.localPosition = new Vector3(current6, num61, 0f);
					if (flag18)
					{
						_phase2.m._objFarPin.SetActive(value: false);
						_phase2.m._objFarPinGhost.SetActive(value: false);
					}
				}
				_sub_count++;
				CheckRainbowSkipStart();
				break;
			}
			case MonitorState.Phase2RainbowReachedOtomodachiFadeIn:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					int num21 = 0;
					int index8 = 0;
					int otomodachi_music_id = -1;
					if (_otomodachiMusicID != null && _otomodachiMusicID.Count > 0 && _phase2.m._rainbowID - _phase2.m._rainbowStart < _otomodachiMusicID.Count)
					{
						otomodachi_music_id = _otomodachiMusicID[_phase2.m._rainbowID - _phase2.m._rainbowStart];
					}
					num21 = _phase2.m.SetPrize(_assetManager, _mapData, _listPinInfo, _phase2.m._objListPrize[index8], _phase2.m._rainbowID, otomodachi: true, otomodachi_music_id);
					_phase2.m._prizeWindowType = num21;
					_phase2.m._objListPrize[index8].SetActive(value: true);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index8], active: true);
					if (num21 != -1)
					{
						GameObject gameObject6 = _phase2.m._objListPrize[index8].transform.GetChild(num21).gameObject;
						_phase2.m._prize = gameObject6.GetComponent<Animator>();
						_phase2.m._prize.Play("Idle", 0, 0f);
						_phase2.m._prize.Play("In", 0, 0f);
					}
					_state = MonitorState.Phase2RainbowReachedOtomodachiFadeInWait;
					_timer = _DispGetWindowTime;
					ResetSkipStart();
					_state = MonitorState.Phase2RainbowReachedOtomodachiFadeOutWait;
					_timer = 0;
				}
				else
				{
					CheckRainbowSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedOtomodachiFadeInWait:
			{
				isSkipedTimerZero();
				bool flag4 = false;
				if ((_phase2.m._prizeWindowType != -1) ? (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0) : (_timer == 0))
				{
					_state = MonitorState.Phase2RainbowReachedOtomodachiFadeOut;
					_timer = 30;
				}
				CheckGetWindowSkipStart();
				break;
			}
			case MonitorState.Phase2RainbowReachedOtomodachiFadeOut:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedOtomodachiFadeOutWait;
					_timer = 30;
				}
				CheckGetWindowSkipStart();
				break;
			case MonitorState.Phase2RainbowReachedOtomodachiFadeOutWait:
				isSkipedTimerZero();
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					int prizeWindowType5 = _phase2.m._prizeWindowType;
					int index12 = 0;
					if (prizeWindowType5 != -1)
					{
						_phase2.m._objListPrize[index12].transform.GetChild(prizeWindowType5).gameObject.SetActive(value: false);
					}
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index12], active: false);
					_phase2.m._objListPrize[index12].SetActive(value: false);
					if (_phase2.m._valueListRainbow[_phase2.m._rainbowID].end >= 100f)
					{
						_state = MonitorState.Phase2NextRainbow;
						if (_phase2.m._isReleasePinOver)
						{
							_state = MonitorState.Phase2MapReleaseFadeIn;
							ResetSkipStart();
						}
					}
					else
					{
						_state = MonitorState.Phase2NextRainbowJudge;
					}
					_phase2.m._objNearPin.SetActive(value: false);
					_phase2.m._objNearPinGhost.SetActive(value: false);
					int num69 = _phase2.m._rainbowID;
					if (num69 >= _listPinInfo.Count - 1)
					{
						num69 = _phase2.m._valueListRainbow.Count - 1;
					}
					int otomodachi_music_id4 = -1;
					if (_otomodachiMusicID != null && _otomodachiMusicID.Count > 0 && num69 - _phase2.m._rainbowStart < _otomodachiMusicID.Count)
					{
						otomodachi_music_id4 = _otomodachiMusicID[num69 - _phase2.m._rainbowStart];
					}
					_phase2.m._isUpdateFarPin = true;
					_phase2.m._farPinX.start = _phase2.m._paramNearPinReached;
					_phase2.m._farPinX.end = -1f * _phase2.m._paramNearPinStart;
					_phase2.m._farPinX.diff = 0f;
					_phase2.m._farPinX.diff = (_phase2.m._farPinX.end - _phase2.m._farPinX.start) / (float)_phase2.m._paramMinWaitTime2;
					_phase2.m._farPinX.current = _phase2.m._farPinX.start;
					float current7 = _phase2.m._farPinX.current;
					float num70 = 0f;
					num70 = _phase2.m._objFarPin.transform.localPosition.y;
					_phase2.m._objFarPin.transform.localPosition = new Vector3(current7, num70, 0f);
					num70 = _phase2.m._objFarPinGhost.transform.localPosition.y;
					_phase2.m._objFarPinGhost.transform.localPosition = new Vector3(current7, num70, 0f);
					_phase2.m._isSetPosFarPin = true;
					_phase2.m._isUpdateFarPin = true;
					_phase2.m.SetFarPin(_assetManager, _mapData, _listPinInfo, num69, otomodachi_music_id4, reached: true, _isSpecialMap);
					_timer = 30;
					ResetSkipStart();
				}
				else
				{
					CheckGetWindowSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReached:
			{
				isSkipedTimerZero();
				CheckChallengeStatus();
				if (_isEnableRainbow)
				{
					if (_phase2.m._isChallenge)
					{
						if (!_phase2.m._isCommonStart && _phase2.m._rainbowChallengeStart)
						{
						}
					}
					else
					{
						_phase2._travelGauge01.Play("MaxGauge", 0, 0f);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_RESULT_RAINBOW_MAX, _monitorID);
					}
				}
				int num100 = _phase2.m._rainbowID + 1;
				bool flag46 = num100 >= _phase2.m._rainbowEnd || num100 >= _listPinInfo.Count;
				if (!_mapData.IsInfinity)
				{
					if (num100 >= _listPinInfo.Count)
					{
						flag46 = true;
					}
				}
				else
				{
					flag46 = false;
				}
				int num101 = _phase2.m._rainbowID;
				if (num101 >= _listPinInfo.Count - 1)
				{
					num101 = _phase2.m._valueListRainbow.Count - 1;
				}
				int otomodachi_music_id5 = -1;
				if (_otomodachiMusicID != null && _otomodachiMusicID.Count > 0 && num101 - _phase2.m._rainbowStart < _otomodachiMusicID.Count)
				{
					otomodachi_music_id5 = _otomodachiMusicID[num101 - _phase2.m._rainbowStart];
				}
				int num102 = 0;
				num102 = _phase2.m.GetPrizeWindowType(_mapData, _listPinInfo, _phase2.m._rainbowID, otomodachi: true);
				if (flag46)
				{
					if (num102 != 3)
					{
						_phase2.m.SetNearPin(_assetManager, _mapData, _listPinInfo, num101, otomodachi_music_id5, reached: true, _isSpecialMap);
					}
					else
					{
						_phase2.m.SetNearPin(_assetManager, _mapData, _listPinInfo, num101, otomodachi_music_id5, reached: true, _isSpecialMap);
					}
				}
				else
				{
					_phase2.m.SetNearPin(_assetManager, _mapData, _listPinInfo, num101, otomodachi_music_id5, reached: true, _isSpecialMap);
				}
				_phase2.m._isUpdateFarPin = true;
				_phase2.m._farPinX.start = _phase2.m._paramNearPinReached;
				_phase2.m._farPinX.end = -1f * _phase2.m._paramNearPinStart;
				_phase2.m._farPinX.diff = 0f;
				_phase2.m._farPinX.diff = (_phase2.m._farPinX.end - _phase2.m._farPinX.start) / (float)_phase2.m._paramMinWaitTime2;
				_phase2.m._farPinX.current = _phase2.m._farPinX.start;
				float current9 = _phase2.m._farPinX.current;
				float num103 = 0f;
				num103 = _phase2.m._objFarPin.transform.localPosition.y;
				_phase2.m._objFarPin.transform.localPosition = new Vector3(current9, num103, 0f);
				num103 = _phase2.m._objFarPinGhost.transform.localPosition.y;
				_phase2.m._objFarPinGhost.transform.localPosition = new Vector3(current9, num103, 0f);
				_phase2.m._isSetPosFarPin = true;
				_phase2.m._isUpdateFarPin = true;
				if (flag46)
				{
					if (num102 != 3)
					{
						_phase2.m.SetFarPin(_assetManager, _mapData, _listPinInfo, num101, otomodachi_music_id5, reached: true, _isSpecialMap);
					}
					else
					{
						_phase2.m.SetFarPin(_assetManager, _mapData, _listPinInfo, num101, otomodachi_music_id5, reached: true, _isSpecialMap);
					}
				}
				else
				{
					_phase2.m.SetFarPin(_assetManager, _mapData, _listPinInfo, num101, otomodachi_music_id5, reached: true, _isSpecialMap);
				}
				_state = MonitorState.Phase2RainbowReachedWait;
				_timer = 30;
				CheckRainbowSkipStart();
				break;
			}
			case MonitorState.Phase2RainbowReachedWait:
			{
				isSkipedTimerZero();
				bool flag39 = false;
				if (_isEnableRainbow)
				{
					flag39 = ((!_phase2.m._isCommonStart) ? _phase2.m.IsEndAnim(_phase2._lockRainbow01) : _phase2.m.IsEndAnim(_phase2._travelGauge01));
				}
				if (flag39 || _timer == 0)
				{
					if (_phase2.m._isChallenge)
					{
						_state = MonitorState.Phase2RainbowReachedChallengePostJudge;
					}
					else
					{
						_state = MonitorState.Phase2RainbowReachedGetPrizeFadeIn;
						_timer = 60;
					}
				}
				CheckRainbowSkipStart();
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengePostJudge:
				if (_timer != 0)
				{
					break;
				}
				if (_phase2.m._isCommonStart)
				{
					_state = MonitorState.Phase2NextRainbow;
				}
				else
				{
					_total = _phase2.m._totalMapRunMeterValue;
					if (_phase2.m._rainbowChallengeStart)
					{
						_state = MonitorState.Phase2RainbowFadeOut;
					}
					else
					{
						_state = MonitorState.Phase2RainbowReachedChallengeFadeIn;
					}
				}
				if (_phase2.m._isChallenge)
				{
					if (_phase2.m._rainbowChallengeStart)
					{
						_phase2.m._rainbowChallengeStart = false;
					}
					_phase2.m._isChallenge = false;
					_phase2.m._isCommonStart = true;
					_phase2.m._isChallengeDifficultyOK = false;
				}
				_timer = 10;
				break;
			case MonitorState.Phase2RainbowReachedChallengeFadeIn:
				if (_timer == 0)
				{
					uint num24 = _phase2.m._toatalBonusCommonValue.end;
					uint num25 = 999000u;
					if (num24 > num25)
					{
						num24 = num25;
					}
					if (num24 != 0)
					{
						_phase2._objMapStock.SetActive(value: true);
						_phase2._mapStockController.SetDownArrowActive(active: false);
						_phase2._mapStockController.SetNumber(num24);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_STOCK_UP, _monitorID);
						_phase2._stockWindow.Play("In", 0, 0f);
						_phase2._totalBonusMeter.Play("Stock_In", 0, 0f);
						_timer = 60;
						_state = MonitorState.Phase2RainbowReachedChallengeFadeInWait;
					}
					else
					{
						_timer = 0;
						_state = MonitorState.Phase2RainbowReachedChallengeInfo01FadeIn;
					}
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeFadeInWait:
				if (_timer == 0)
				{
					_timer = 60;
					_state = MonitorState.Phase2RainbowReachedChallengeInfo01FadeIn;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo01FadeIn:
			{
				if (_timer != 0)
				{
					break;
				}
				GameObject gameObject2 = null;
				int challengeInfoType = _phase2.m._challengeInfoType;
				int challengeMusicID = _phase2.m.GetChallengeMusicID(_mapData, _listPinInfo, _phase2.m._rainbowID);
				if (challengeMusicID != -1 && !GameManager.IsFreedomMode)
				{
					int categoryIndex = 0;
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
						categoryIndex = 196;
						break;
					case 0:
						categoryIndex = 195;
						break;
					}
					GameManager.CategoryIndex = categoryIndex;
					_userData.Extend.CategoryIndex = categoryIndex;
					_userData.Extend.SelectMusicID = challengeMusicID;
					GameManager.IsForceChangeMusic = true;
				}
				bool flag6 = false;
				if (challengeMusicID != -1)
				{
					flag6 = isHaveChallengeMusicNoWait(challengeMusicID);
				}
				_phase2.m.SetChallengeAppearedInfo(_assetManager, _mapData, _listPinInfo, _phase2.m._objListChallengeInfo[challengeInfoType], _phase2.m._rainbowID);
				_phase2.m._objListChallengeInfo[challengeInfoType].SetActive(value: true);
				_phase2.m.SetActiveChildren(_phase2.m._objListChallengeInfo[challengeInfoType], active: true);
				string text = CommonMessageID.ChallengeInfoAssignmentMessage01.GetName();
				switch (_phase2.m._challengeInfoType)
				{
				case 1:
				{
					int index5 = 4;
					gameObject2 = _phase2.m._objListChallengeInfo[challengeInfoType].transform.GetChild(1).GetChild(0).GetChild(index5)
						.GetChild(0)
						.gameObject;
					text = ((!flag6) ? CommonMessageID.ChallengeInfoPerfectMessage01.GetName() : CommonMessageID.ChallengeInfoPerfectMessage03.GetName());
					break;
				}
				case 0:
				{
					int index4 = 5;
					gameObject2 = _phase2.m._objListChallengeInfo[challengeInfoType].transform.GetChild(1).GetChild(0).GetChild(index4)
						.GetChild(0)
						.gameObject;
					text = ((!flag6) ? CommonMessageID.ChallengeInfoAssignmentMessage01.GetName() : CommonMessageID.ChallengeInfoAssignmentMessage03.GetName());
					break;
				}
				}
				if (gameObject2 != null)
				{
					gameObject2.GetComponent<TextMeshProUGUI>().text = text;
				}
				_phase2.m._challengeInfo = _phase2.m._objListChallengeInfo[challengeInfoType].GetComponent<Animator>();
				_phase2.m._challengeInfo.Play("In", 0, 0f);
				switch (_phase2.m._challengeInfoType)
				{
				case 1:
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_NEW_CHALLENGE_02, _monitorID);
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000255, _monitorID);
					break;
				case 0:
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_NEW_CHALLENGE_01, _monitorID);
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000256, _monitorID);
					break;
				}
				_state = MonitorState.Phase2RainbowReachedChallengeInfo01FadeInWait;
				_timer = 30;
				break;
			}
			case MonitorState.Phase2RainbowReachedChallengeInfo01FadeInWait:
				if (_phase2.m.IsEndAnim(_phase2.m._challengeInfo) || _timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedChallengeInfo01FadeOut;
					_timer = _DispGetWindowTime;
					ResetSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo01FadeOut:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_phase2.m._challengeInfo.Play("Out", 0, 0f);
					_state = MonitorState.Phase2RainbowReachedChallengeInfo01FadeOutWait;
					ResetSkipStart();
				}
				else
				{
					CheckGetWindowSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo01FadeOutWait:
				if (_timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedChallengeInfo02FadeIn;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo02FadeIn:
				if (_timer == 0)
				{
					_phase2._lockRainbow01.gameObject.SetActive(value: true);
					_phase2._lockRainbow01.Play("In", 0, 0f);
					_phase2._objRainbowReached01.SetActive(value: false);
					_phase2._restPinMeter.gameObject.SetActive(value: false);
					_phase2._totalBonusMeter.gameObject.SetActive(value: false);
					_phase2._challengeInfo01.gameObject.SetActive(value: true);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo01.gameObject.transform.GetChild(0).gameObject, active: false);
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
					{
						_phase2._challengeInfo01.gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(value: true);
						int challengeID2 = _phase2.m.GetChallengeID(_mapData, _listPinInfo, _phase2.m._rainbowID);
						_phase2.SetLifeInfo(challengeID2);
						break;
					}
					case 0:
						_phase2._challengeInfo01.gameObject.transform.GetChild(0).GetChild(1).gameObject.SetActive(value: true);
						break;
					}
					_phase2._challengeInfo01.Play("In", 0, 0f);
					_phase2.m.SetChallengeLockedInfo(_assetManager, _mapData, _listPinInfo, _phase2._challengeInfo02.gameObject, _phase2.m._rainbowID);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo02.gameObject, active: false);
					_phase2._challengeInfo02.gameObject.SetActive(value: true);
					_phase2._challengeInfo02.gameObject.transform.GetChild(0).gameObject.SetActive(value: true);
					int layerIndex15 = _phase2._challengeInfo02.GetLayerIndex("Base Layer");
					_phase2._challengeInfo02.SetLayerWeight(layerIndex15, 1f);
					_phase2._challengeInfo02.Play("In", 0, 0f);
					layerIndex15 = _phase2._challengeInfo02.GetLayerIndex("Color Layer");
					_phase2._challengeInfo02.SetLayerWeight(layerIndex15, 1f);
					switch (_phase2.m._challengeInfoType)
					{
					case 1:
						_phase2._challengeInfo02.Play("Color_PerfectChallenge", layerIndex15, 0f);
						break;
					case 0:
						_phase2._challengeInfo02.Play("Color_Task", layerIndex15, 0f);
						break;
					}
					_state = MonitorState.Phase2RainbowReachedChallengeInfo02FadeInWait;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo02FadeInWait:
				if (_phase2.m.IsEndAnim(_phase2._challengeInfo01) || _timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedChallengeInfo02FadeOut;
					_timer = 300;
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo02FadeOut:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_phase2._challengeInfo01.Play("Out", 0, 0f);
					_phase2._challengeInfo02.Play("Out", 0, 0f);
					_state = MonitorState.Phase2RainbowReachedChallengeInfo02FadeOutWait;
					_timer = 30;
					ResetSkipStart();
				}
				else
				{
					CheckGetWindowSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedChallengeInfo02FadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2._challengeInfo01) || _timer == 0)
				{
					_phase2.m.SetActiveChildren(_phase2._challengeInfo01.gameObject.transform.GetChild(0).gameObject, active: false);
					_phase2._challengeInfo01.gameObject.SetActive(value: false);
					_phase2.m.SetActiveChildren(_phase2._challengeInfo02.gameObject, active: false);
					_phase2._challengeInfo02.gameObject.SetActive(value: false);
					_state = MonitorState.Phase2RainbowFadeOut;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2RainbowReachedGetPrizeFadeIn:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					int num14 = 0;
					int num15 = _phase2.m.GetPrizeWindowType(_mapData, _listPinInfo, _phase2.m._rainbowID, otomodachi: false);
					if (num15 < 0)
					{
						num15 = 0;
					}
					num14 = _phase2.m.SetPrize(_assetManager, _mapData, _listPinInfo, _phase2.m._objListPrize[num15], _phase2.m._rainbowID, otomodachi: false, -1);
					_phase2.m._prizeWindowType = num14;
					if (_phase2.m.IsPrizeCharacter(_listPinInfo, _phase2.m._rainbowID, otomodachi: false))
					{
						_phase2.m._isGetNewCharacter = true;
					}
					int index6 = _phase2.m._rainbowPinIcon[_phase2.m._rainbowID];
					int id2 = _listPinInfo[index6].TreasureId.id;
					MapTreasureData mapTreasureData2 = Singleton<DataManager>.Instance.GetMapTreasureData(id2);
					if (mapTreasureData2 != null)
					{
						switch (mapTreasureData2.TreasureType)
						{
						case MapTreasureType.Character:
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
							int num16 = 0;
							num16 = _phase2.m.GetConvertedTreasureID(_mapData, _listPinInfo, _phase2.m._rainbowID, otomodachi: false);
							MapTreasureData mapTreasureData3 = Singleton<DataManager>.Instance.GetMapTreasureData(num16);
							if (mapTreasureData3 != null)
							{
								switch (mapTreasureData3.CharacterId.id)
								{
								case 102:
									SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000239, _monitorID);
									break;
								case 103:
									SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000241, _monitorID);
									break;
								case 104:
									SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000240, _monitorID);
									break;
								case 105:
									SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000242, _monitorID);
									break;
								default:
									SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000145, _monitorID);
									break;
								}
							}
							break;
						}
						case MapTreasureType.MusicNew:
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
							SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000146, _monitorID);
							break;
						}
					}
					_phase2.m._objListPrize[num15].SetActive(value: true);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[num15], active: true);
					RewardDetail component3 = _phase2.m._objListPrize[num15].GetComponent<RewardDetail>();
					if (component3 != null)
					{
						MapTreasureType treasureType = mapTreasureData2.TreasureType;
						if (treasureType == MapTreasureType.Present)
						{
							component3.Initialize(LoginBonusMonitor.CollectionInfoType.ItemGet);
						}
						else
						{
							component3.Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
						}
					}
					int num17 = _phase2.m._rainbowID + 1;
					bool num18 = num17 >= _phase2.m._rainbowEnd || num17 >= _listPinInfo.Count;
					bool flag7 = false;
					flag7 = !num18 || _mapData.IsInfinity || (!_mapData.IsInfinity && num17 < _listPinInfo.Count);
					switch (num14)
					{
					default:
					{
						GameObject gameObject4 = _phase2.m._objListPrize[num15].gameObject;
						gameObject4.SetActive(value: true);
						_phase2.m._prize = gameObject4.GetComponent<Animator>();
						_phase2.m._prize.Play("Idle", 0, 0f);
						_phase2.m._prize.Play("In", 0, 0f);
						break;
					}
					case 3:
					case 4:
					case 9:
						if (flag7)
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET_02, _monitorID);
							GameObject gameObject3 = _phase2.m._objListPrize[num15].gameObject;
							gameObject3.SetActive(value: true);
							_phase2.m._prize = gameObject3.GetComponent<Animator>();
							_phase2.m._prize.Play("Idle", 0, 0f);
							_phase2.m._prize.Play("In", 0, 0f);
						}
						break;
					case -1:
						break;
					}
					if (num14 != 3 && num14 != 4)
					{
						_state = MonitorState.Phase2RainbowReachedGetPrizeFadeInWait;
						_timer = _DispGetWindowTime;
					}
					else if (flag7)
					{
						_state = MonitorState.Phase2RainbowReachedGetPrizeFadeInWait;
						_timer = _DispGetWindowTime;
					}
					else
					{
						_state = MonitorState.Phase2RainbowReachedGetPrizeFadeOutWait;
						_timer = 0;
					}
					ResetSkipStart();
				}
				else
				{
					CheckRainbowSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedGetPrizeFadeInWait:
			{
				isSkipedTimerZero();
				bool flag5 = false;
				if ((_phase2.m._prizeWindowType != -1) ? (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0) : (_timer == 0))
				{
					if (_phase2.m._prize != null)
					{
						_phase2.m._prize.Play("Out", 0, 0f);
					}
					_state = MonitorState.Phase2RainbowReachedGetPrizeFadeOut;
					_timer = 30;
					ResetSkipStart();
				}
				else
				{
					CheckGetWindowSkipStart();
				}
				break;
			}
			case MonitorState.Phase2RainbowReachedGetPrizeFadeOut:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_state = MonitorState.Phase2RainbowReachedGetPrizeFadeOutWait;
					ResetSkipStart();
				}
				break;
			case MonitorState.Phase2RainbowReachedGetPrizeFadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					int prizeWindowType7 = _phase2.m._prizeWindowType;
					int num97 = _phase2.m.GetPrizeWindowType(_mapData, _listPinInfo, _phase2.m._rainbowID, otomodachi: false);
					if (num97 < 0)
					{
						num97 = 0;
					}
					if (prizeWindowType7 != -1)
					{
						_phase2.m._objListPrize[num97].gameObject.SetActive(value: false);
					}
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[num97], active: false);
					_phase2.m._objListPrize[num97].SetActive(value: false);
					_state = MonitorState.Phase2NextRainbow;
					num97 = _listPinInfo[_phase2.m._rainbowID].TreasureId.id;
					bool flag40 = false;
					if (Singleton<DataManager>.Instance.GetMapTreasureData(num97) != null && Singleton<DataManager>.Instance.GetMapTreasureData(num97).TreasureType == MapTreasureType.Otomodachi)
					{
						flag40 = true;
					}
					if (flag40)
					{
						_state = MonitorState.Phase2RainbowReachedOtomodachiFadeIn;
					}
					else if (_phase2.m._isReleasePinOver)
					{
						_state = MonitorState.Phase2MapReleaseFadeIn;
						ResetSkipStart();
					}
					_timer = 30;
					ResetSkipStart();
				}
				break;
			case MonitorState.Phase2NextRainbow:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_phase2.m._objNearPin.SetActive(value: false);
					_phase2.m._objNearPinGhost.SetActive(value: false);
					int num71 = _phase2.m._rainbowID + 1;
					if ((num71 < _phase2.m._rainbowEnd && num71 < _listPinInfo.Count) || (!_mapData.IsInfinity && num71 < _listPinInfo.Count))
					{
						if (_isEnableRainbow)
						{
							_phase2._travelGauge01.Play("Angle_45", 0, 0f);
							_phase2._travelGauge02.gameObject.SetActive(value: true);
							_phase2._travelGauge02.Play("Angle_180", 0, 0f);
						}
						float num72 = 0f;
						_phase2._imgRainbow02.fillAmount = num72;
						float z4 = 90f - 1.8f * num72;
						_phase2._objRainbowReached02.transform.localRotation = Quaternion.Euler(0f, 0f, z4);
						_phase2._objRainbowPin01.SetActive(value: false);
						_state = MonitorState.Phase2NextRainbowWait;
						_timer = 60;
					}
					else if (!_mapData.IsInfinity)
					{
						if (num71 >= _listPinInfo.Count)
						{
							_phase2.m._isEndPinClear = true;
							uint num73 = _phase2.m._toatalBonusCommonValue.end;
							uint num74 = 999000u;
							if (num73 > num74)
							{
								num73 = num74;
							}
							if (num73 != 0)
							{
								_phase2._objMapStock.SetActive(value: true);
								_phase2._mapStockController.SetDownArrowActive(active: false);
								_phase2._mapStockController.SetNumber(num73);
								SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_STOCK_UP, _monitorID);
								_phase2._stockWindow.Play("In", 0, 0f);
								_phase2._totalBonusMeter.Play("Stock_In", 0, 0f);
								_state = MonitorState.Phase2MapClearStockWait;
								_timer = 90;
							}
							else
							{
								switch (_phase2.m._prizeWindowType)
								{
								case 4:
									_state = MonitorState.Phase2MapClearCollectionFadeIn;
									break;
								default:
									_state = MonitorState.Phase2MapClearFadeIn;
									break;
								case 3:
									_state = MonitorState.Phase2MapClearCollectionFadeIn;
									break;
								}
								_timer = 30;
							}
							ResetSkipStart();
						}
					}
					else
					{
						_state = MonitorState.Phase2NextRainbowWait;
					}
				}
				CheckRainbowSkipStart();
				break;
			case MonitorState.Phase2MapClearStockWait:
				if (_timer == 0)
				{
					switch (_phase2.m._prizeWindowType)
					{
					case 4:
						_state = MonitorState.Phase2MapClearCollectionFadeIn;
						break;
					default:
						_state = MonitorState.Phase2MapClearFadeIn;
						break;
					case 3:
						_state = MonitorState.Phase2MapClearCollectionFadeIn;
						break;
					}
					ResetSkipStart();
					_timer = 30;
				}
				break;
			case MonitorState.Phase2NextRainbowWait:
			{
				isSkipedTimerZero();
				bool flag8 = false;
				if (_isEnableRainbow)
				{
					flag8 = _phase2.m.IsEndAnim(_phase2._travelGauge02);
				}
				if (flag8 || _timer == 0)
				{
					_phase2._travelGauge02.gameObject.SetActive(value: false);
					if (_isEnableRainbow)
					{
						_phase2._travelGauge01.Play("Fade_In", 0, 1f);
					}
					float num19 = 0f;
					_phase2._imgRainbow01.fillAmount = num19;
					float z = 90f - 1.8f * num19;
					_phase2._objRainbowReached01.transform.localRotation = Quaternion.Euler(0f, 0f, z);
					_phase2._objRainbowPin01.SetActive(value: true);
					if (!_mapData.IsInfinity)
					{
						_phase2.m.SetRainbowPin(_assetManager, _listPinInfo, _phase2._objRainbowPin01, _phase2.m._rainbowID + 1);
					}
					else
					{
						int num20 = _phase2.m._rainbowID + 1;
						if (num20 < _phase2.m._rainbowEnd && num20 < _listPinInfo.Count)
						{
							_phase2.m.SetRainbowPin(_assetManager, _listPinInfo, _phase2._objRainbowPin01, _phase2.m._rainbowID + 1);
						}
					}
					_state = MonitorState.Phase2NextRainbowJudge;
				}
				CheckRainbowSkipStart();
				break;
			}
			case MonitorState.Phase2NextRainbowJudge:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					int num80 = _phase2.m._rainbowID + 1;
					bool num81 = num80 >= _phase2.m._rainbowEnd || num80 >= _listPinInfo.Count;
					bool flag36 = false;
					flag36 = num81 && _mapData.IsInfinity;
					_phase2.m._rainbowID++;
					if (_phase2.m._rainbowID < _phase2.m._rainbowEnd && !flag36)
					{
						_state = MonitorState.Phase2AddRainbow;
						uint end3 = _phase2.m._toatalBonusCommonValue.end;
						_ = _phase2.m._valueListRainbow[_phase2.m._rainbowID];
						int num82 = _phase2.m._distanceBase[_phase2.m._rainbowID];
						Monitor.MapResult.Common.CommonValueUint commonValueUint4 = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID];
						uint end4 = commonValueUint4.end;
						uint start9 = commonValueUint4.start;
						uint num83 = end4 - start9;
						_phase2.m._toatalBonusCommonValue.start = end3;
						if (end3 > num83)
						{
							_phase2.m._toatalBonusCommonValue.end = end3 - num83;
						}
						else
						{
							_phase2.m._toatalBonusCommonValue.end = 0u;
						}
						_phase2.m._toatalBonusCommonValue.current = _phase2.m._toatalBonusCommonValue.start;
						_phase2.m._toatalBonusCommonValue.diff = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID].diff;
						_phase2.m._toatalBonusCommonValue.sub = true;
						uint start10 = commonValueUint4.start;
						uint start11 = (uint)num82 - start10;
						_phase2.m._remainUntilPinCommonValue.start = start11;
						uint end5 = commonValueUint4.end;
						if ((uint)num82 > end5)
						{
							_phase2.m._remainUntilPinCommonValue.end = (uint)num82 - end5;
						}
						else
						{
							_phase2.m._remainUntilPinCommonValue.end = 0u;
						}
						_phase2.m._remainUntilPinCommonValue.current = _phase2.m._remainUntilPinCommonValue.start;
						if (!_mapData.IsInfinity)
						{
							_phase2.m._remainUntilPinCommonValue.diff = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID].diff;
							_phase2.m._remainUntilPinCommonValue.sub = true;
						}
						else
						{
							_phase2.m._remainUntilPinCommonValue.diff = _phase2.m._valueListRainbowUint[_phase2.m._rainbowID].diff;
							_phase2.m._remainUntilPinCommonValue.sub = false;
						}
						if (_mapData.IsInfinity)
						{
							_phase2.m._remainUntilPinCommonValue.start = _phase2.m._distanceStart[_phase2.m._rainbowID] + start10;
							_phase2.m._remainUntilPinCommonValue.current = _phase2.m._remainUntilPinCommonValue.start;
							_phase2.m._remainUntilPinCommonValue.end = _phase2.m._distanceStart[_phase2.m._rainbowID] + end5;
						}
					}
					else if (!_mapData.IsInfinity)
					{
						_state = MonitorState.Phase2RainbowFadeOut;
						_phase2.m._objListTotalBonusMeter[0].SetNumber(0u);
						_phase2.m._objListTotalBonusMeter[1].SetNumber(0u);
						if (_phase2.m._isJustRainbow && _phase2.m._isJustNextRainbowID >= 0)
						{
							uint num84 = (uint)_phase2.m._distanceBase[_phase2.m._isJustNextRainbowID];
							_phase2.m._objListRestPinMeter[0].SetNumber(num84);
							_phase2.m._objListRestPinMeter[1].SetNumber(num84);
							_phase2.m._objListRestPinMeter[2].SetNumber(num84);
							_phase2.m._objListRestPinMeter[3].SetNumber(num84);
							if (_mapData.IsInfinity)
							{
								uint totalMapRunMeterValue4 = num84;
								_phase2.m._totalMapRunMeterValue = totalMapRunMeterValue4;
								_phase2.m._objListTotalMapRunMeter[0].SetNumber(_phase2.m._totalMapRunMeterValue);
							}
							else
							{
								int rainbowID = _phase2.m._rainbowID;
								uint num85 = _phase2.m._distanceStart[rainbowID];
								uint num86 = num84;
								uint num87 = 0u;
								if ((uint)_phase2.m._distanceBase[rainbowID] >= num86)
								{
									num87 = (uint)_phase2.m._distanceBase[rainbowID] - num86;
								}
								uint totalMapRunMeterValue5 = num85 + num87;
								_phase2.m._totalMapRunMeterValue = totalMapRunMeterValue5;
								_phase2.m._objListTotalMapRunMeter[0].SetNumber(_phase2.m._totalMapRunMeterValue);
							}
						}
					}
					else
					{
						_state = MonitorState.Phase2AddRainbow;
						uint end6 = _phase2.m._toatalBonusCommonValue.end;
						int num88 = 0;
						if (num80 >= _listPinInfo.Count - 1)
						{
							int num89 = _phase2.m._valueListRainbow.Count - 1;
							_ = _phase2.m._valueListRainbow[num89];
							_ = _phase2.m._distanceBase[num89];
							num88 = num89;
						}
						else
						{
							_ = _phase2.m._valueListRainbow[_phase2.m._rainbowID];
							_ = _phase2.m._distanceBase[_phase2.m._rainbowID];
							num88 = _phase2.m._rainbowID;
						}
						uint num90 = end6;
						_phase2.m._toatalBonusCommonValue.start = end6;
						if (end6 > num90)
						{
							_phase2.m._toatalBonusCommonValue.end = end6 - num90;
						}
						else
						{
							_phase2.m._toatalBonusCommonValue.end = 0u;
						}
						_phase2.m._toatalBonusCommonValue.current = _phase2.m._toatalBonusCommonValue.start;
						_phase2.m._toatalBonusCommonValue.diff = _phase2.m._valueListRainbowUint[num88].diff;
						_phase2.m._toatalBonusCommonValue.sub = true;
						_phase2.m._remainUntilPinCommonValue.start = _phase2.m._remainUntilPinCommonValue.end;
						_phase2.m._remainUntilPinCommonValue.current = _phase2.m._remainUntilPinCommonValue.start;
						_phase2.m._remainUntilPinCommonValue.end = _phase2.m._remainUntilPinCommonValue.start + end6;
						_phase2.m._remainUntilPinCommonValue.diff = _phase2.m._valueListRainbowUint[num88].diff;
						_phase2.m._remainUntilPinCommonValue.sub = false;
						if (_phase2.m._toatalBonusCommonValue.current == 0)
						{
							_state = MonitorState.Phase2RainbowFadeOut;
						}
					}
				}
				CheckRainbowSkipStart();
				break;
			case MonitorState.Phase2MapClearFadeIn:
				if (_timer == 0)
				{
					int index13 = 2;
					_phase2.m.SetMapClear(_mapID, _phase2.m._objListPrize[index13]);
					_phase2.m._objListPrize[index13].SetActive(value: true);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index13], active: true);
					RewardDetail component9 = _phase2.m._objListPrize[index13].GetComponent<RewardDetail>();
					if (component9 != null)
					{
						component9.Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
					}
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_SELECT_GOAL_PICTURE, _monitorID);
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000148, _monitorID);
					GameObject gameObject10 = _phase2.m._objListPrize[index13].gameObject;
					gameObject10.SetActive(value: true);
					_phase2.m._prize = gameObject10.GetComponent<Animator>();
					int layerIndex13 = _phase2.m._prize.GetLayerIndex("Base Layer");
					_phase2.m._prize.SetLayerWeight(layerIndex13, 1f);
					_phase2.m._prize = gameObject10.GetComponent<Animator>();
					_phase2.m._prize.Play("In", 0, 0f);
					layerIndex13 = _phase2.m._prize.GetLayerIndex("Rotation");
					_phase2.m._prize.SetLayerWeight(layerIndex13, 1f);
					_phase2.m._prize.Play("Star_Rotation", layerIndex13, 0f);
					layerIndex13 = _phase2.m._prize.GetLayerIndex("Star");
					_phase2.m._prize.SetLayerWeight(layerIndex13, 1f);
					_phase2.m._prize.Play("Star", layerIndex13, 0f);
					_state = MonitorState.Phase2MapClearFadeInWait;
					_timer = _DispMapClearTime;
				}
				break;
			case MonitorState.Phase2MapClearFadeInWait:
				isSkipedTimerZero();
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					if (_phase2.m._toatalBonusCommonValue.end != 0)
					{
						_phase2._objMapStock.SetActive(value: false);
						_phase2._totalBonusMeter.Play("Move", 0, 1f);
					}
					_state = MonitorState.Phase2MapClearFadeOut;
					_timer = 30;
					ResetSkipStart();
				}
				else
				{
					CheckMapClearSkipStart();
				}
				if (_phase2.m._prize.GetCurrentAnimatorStateInfo(1).normalizedTime >= 1f)
				{
					int layerIndex11 = _phase2.m._prize.GetLayerIndex("Rotation");
					_phase2.m._prize.SetLayerWeight(layerIndex11, 1f);
					_phase2.m._prize.Play("Star_Rotation", layerIndex11, 0f);
				}
				if (_phase2.m._prize.GetCurrentAnimatorStateInfo(2).normalizedTime >= 1f)
				{
					int layerIndex12 = _phase2.m._prize.GetLayerIndex("Star");
					_phase2.m._prize.SetLayerWeight(layerIndex12, 1f);
					_phase2.m._prize.Play("Star", layerIndex12, 0f);
				}
				break;
			case MonitorState.Phase2MapClearFadeOut:
				if (_timer == 0)
				{
					_state = MonitorState.Phase2MapClearFadeOutWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2MapClearFadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					int prizeWindowType4 = _phase2.m._prizeWindowType;
					int index11 = 2;
					if (prizeWindowType4 != -1)
					{
						_phase2.m._objListPrize[index11].SetActive(value: false);
					}
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index11], active: false);
					_phase2.m._objListPrize[index11].SetActive(value: false);
					_state = MonitorState.Phase2RainbowFadeOut;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2MapClearCollectionFadeIn:
				if (_timer == 0)
				{
					int index10 = 2;
					_phase2.m.SetMapClear(_mapID, _phase2.m._objListPrize[index10]);
					_phase2.m._objListPrize[index10].SetActive(value: true);
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index10], active: true);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_SELECT_GOAL_PICTURE, _monitorID);
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000148, _monitorID);
					GameObject gameObject9 = _phase2.m._objListPrize[index10].gameObject;
					gameObject9.SetActive(value: true);
					_phase2.m._prize = gameObject9.GetComponent<Animator>();
					int layerIndex7 = _phase2.m._prize.GetLayerIndex("Base Layer");
					_phase2.m._prize.SetLayerWeight(layerIndex7, 1f);
					_phase2.m._prize = gameObject9.GetComponent<Animator>();
					_phase2.m._prize.Play("In", 0, 0f);
					layerIndex7 = _phase2.m._prize.GetLayerIndex("Rotation");
					_phase2.m._prize.SetLayerWeight(layerIndex7, 1f);
					_phase2.m._prize.Play("Star_Rotation", layerIndex7, 0f);
					layerIndex7 = _phase2.m._prize.GetLayerIndex("Star");
					_phase2.m._prize.SetLayerWeight(layerIndex7, 1f);
					_phase2.m._prize.Play("Star", layerIndex7, 0f);
					_state = MonitorState.Phase2MapClearCollectionFadeInWait;
					_timer = _DispMapClearTime;
				}
				break;
			case MonitorState.Phase2MapClearCollectionFadeInWait:
				isSkipedTimerZero();
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					if (_phase2.m._toatalBonusCommonValue.end != 0)
					{
						_phase2._objMapStock.SetActive(value: false);
						_phase2._totalBonusMeter.Play("Move", 0, 1f);
					}
					_phase2.m._prize.Play("Out", 0, 0f);
					_state = MonitorState.Phase2MapClearCollectionGet;
					_timer = 30;
					ResetSkipStart();
				}
				else
				{
					CheckMapClearSkipStart();
				}
				if (_phase2.m._prize.GetCurrentAnimatorStateInfo(1).normalizedTime >= 1f)
				{
					int layerIndex4 = _phase2.m._prize.GetLayerIndex("Rotation");
					_phase2.m._prize.SetLayerWeight(layerIndex4, 1f);
					_phase2.m._prize.Play("Star_Rotation", layerIndex4, 0f);
				}
				if (_phase2.m._prize.GetCurrentAnimatorStateInfo(2).normalizedTime >= 1f)
				{
					int layerIndex5 = _phase2.m._prize.GetLayerIndex("Star");
					_phase2.m._prize.SetLayerWeight(layerIndex5, 1f);
					_phase2.m._prize.Play("Star", layerIndex5, 0f);
				}
				break;
			case MonitorState.Phase2MapClearCollectionGet:
			{
				if (_timer != 0)
				{
					break;
				}
				int index7 = 3;
				if (_phase2.m.SetPrize(_assetManager, _mapData, _listPinInfo, _phase2.m._objListPrize[index7], _phase2.m._rainbowID, otomodachi: false, -1) == 4)
				{
					MapTreasureData mapTreasureData4 = _phase2.m.GetMapTreasureData(_mapData, _listPinInfo, _phase2.m._rainbowID, otomodachi: false);
					KaleidxScopeDialog.SpriteType discoverGate = ConvertGateIdToSpriteType(mapTreasureData4.Gate.id);
					kaleidxScopeDialog.SetWindowType(KaleidxScopeDialog.WindowType.GetGate);
					kaleidxScopeDialog.SetDiscoverGate(discoverGate);
					kaleidxScopeDialog.PlayAnimation(KaleidxScopeDialog.AnimState.In);
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_KALEID_UNLOCK, _monitorID);
					_state = MonitorState.Phase2MapClearGateGetWait;
					_timer = _DispGetGateTime;
					break;
				}
				_phase2.m._objListPrize[index7].SetActive(value: true);
				_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index7], active: true);
				GameObject gameObject5 = _phase2.m._objListPrize[index7].gameObject;
				gameObject5.SetActive(value: true);
				RewardDetail component4 = gameObject5.GetComponent<RewardDetail>();
				if (component4 != null)
				{
					component4.Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
				}
				_phase2.m._prize = gameObject5.GetComponent<Animator>();
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET_02, _monitorID);
				_phase2.m._prize.Play("In", 0, 0f);
				_state = MonitorState.Phase2MapClearCollectionGetWait;
				_timer = _DispGetWindowTime;
				break;
			}
			case MonitorState.Phase2MapClearCollectionGetWait:
				isSkipedTimerZero();
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					_state = MonitorState.Phase2MapClearCollectionFadeOut;
					ResetSkipStart();
				}
				else
				{
					CheckGetWindowSkipStart();
				}
				break;
			case MonitorState.Phase2MapClearGateGetWait:
				isSkipedTimerZero();
				if (_timer == 0)
				{
					_state = MonitorState.Phase2MapClearGateFadeOut;
					ResetSkipStart();
				}
				else
				{
					CheckKaleidxScopeGateSkipStart();
				}
				break;
			case MonitorState.Phase2MapClearCollectionFadeOut:
				if (_timer == 0)
				{
					_phase2.m._prize.Play("Out", 0, 0f);
					_state = MonitorState.Phase2MapClearCollectionFadeOutWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2MapClearGateFadeOut:
				if (_timer == 0)
				{
					kaleidxScopeDialog.PlayAnimation(KaleidxScopeDialog.AnimState.Out);
					_state = MonitorState.Phase2MapClearGateFadeOutWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2MapClearCollectionFadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					int prizeWindowType2 = _phase2.m._prizeWindowType;
					int index3 = 3;
					if (prizeWindowType2 != -1)
					{
						_phase2.m._objListPrize[index3].gameObject.SetActive(value: false);
					}
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index3], active: false);
					_phase2.m._objListPrize[index3].SetActive(value: false);
					_state = MonitorState.Phase2RainbowFadeOut;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2MapClearGateFadeOutWait:
				if (_timer == 0)
				{
					int prizeWindowType = _phase2.m._prizeWindowType;
					int index2 = 3;
					if (prizeWindowType != -1)
					{
						_phase2.m._objListPrize[index2].gameObject.SetActive(value: false);
					}
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index2], active: false);
					_phase2.m._objListPrize[index2].SetActive(value: false);
					_state = MonitorState.Phase2RainbowFadeOut;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2MapReleaseFadeIn:
				if (_timer == 0)
				{
					if (_phase2.m._releaseIslandID.Count > 0)
					{
						int index16 = 5;
						int mapID2 = _phase2.m._releaseIslandID[0];
						_phase2.m.SetMapRelease(mapID2, _phase2.m._objListPrize[index16], _mapID);
						_phase2.m._objListPrize[index16].SetActive(value: true);
						_phase2.m.SetActiveChildren(_phase2.m._objListPrize[index16], active: true);
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
						GameObject gameObject11 = _phase2.m._objListPrize[index16].gameObject;
						gameObject11.SetActive(value: true);
						int layerIndex16 = _phase2.m._prize.GetLayerIndex("Base Layer");
						_phase2.m._prize.SetLayerWeight(layerIndex16, 0.5f);
						_phase2.m._prize = gameObject11.GetComponent<Animator>();
						_phase2.m._prize.Play("Idle", 0, 0f);
						_phase2.m._prize.Play("In", 0, 0f);
						_phase2.m._objIsland.GetComponent<Animator>().Play("In", 0, 0f);
						_state = MonitorState.Phase2MapReleaseFadeInWait;
						_timer = _DispGetWindowTime;
					}
					else
					{
						_state = MonitorState.Phase2NextRainbow;
					}
				}
				break;
			case MonitorState.Phase2MapReleaseFadeInWait:
				isSkipedTimerZero();
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					_state = MonitorState.Phase2MapReleaseFadeOut;
					ResetSkipStart();
				}
				else
				{
					CheckGetWindowSkipStart();
				}
				if (_phase2.m.IsEndAnim(_phase2.m._objIsland.GetComponent<Animator>()))
				{
					_phase2.m._objIsland.GetComponent<Animator>().Play("Loop", 0, 0f);
				}
				break;
			case MonitorState.Phase2MapReleaseFadeOut:
				if (_timer == 0)
				{
					_phase2.m._objIsland.GetComponent<Animator>().Play("Loop", 0, 1f);
					_phase2.m._prize.Play("Out", 0, 0f);
					_phase2.m._objIsland.GetComponent<Animator>().Play("Out", 0, 0f);
					_state = MonitorState.Phase2MapReleaseFadeOutWait;
					_timer = 60;
				}
				break;
			case MonitorState.Phase2MapReleaseFadeOutWait:
				if (_phase2.m.IsEndAnim(_phase2.m._prize) || _timer == 0)
				{
					int prizeWindowType6 = _phase2.m._prizeWindowType;
					int num95 = (num95 = 5);
					_phase2.m._prize.Play("Out", 0, 1f);
					_phase2.m._objIsland.GetComponent<Animator>().Play("Out", 0, 1f);
					if (prizeWindowType6 != -1)
					{
						_phase2.m._objListPrize[num95].gameObject.SetActive(value: false);
					}
					_phase2.m.SetActiveChildren(_phase2.m._objListPrize[num95], active: false);
					_phase2.m._objListPrize[num95].SetActive(value: false);
					_state = MonitorState.Phase2MapReleaseJudge;
					_timer = 30;
				}
				break;
			case MonitorState.Phase2MapReleaseJudge:
				if (_phase2.m._releaseIslandID.Count > 0)
				{
					_phase2.m._releaseIslandID.RemoveAt(0);
				}
				if (_phase2.m._releaseIslandID.Count > 0)
				{
					_state = MonitorState.Phase2MapReleaseFadeIn;
				}
				else
				{
					_state = MonitorState.Phase2NextRainbow;
				}
				break;
			case MonitorState.Phase2RainbowFadeOut:
			{
				ResetSkipStart();
				if (_timer != 0)
				{
					break;
				}
				int num63 = _phase2.m._rainbowID + 1;
				if (num63 < _phase2.m._rainbowEnd && num63 < _listPinInfo.Count && _isEnableRainbow)
				{
					_phase2._travelGauge01.Play("Fade_Out", 0, 0f);
				}
				if (!_phase2.m._isChallenge)
				{
					_phase2._totalBonusMeter.Play("Out", 0, 0f);
				}
				if (!_phase2.m._isChallenge)
				{
					if (_phase2.m._DerakkumaSmoke != null)
					{
						_phase2.m._DerakkumaSmoke.SetActive(value: false);
					}
					if (_isSetLoopSE1)
					{
						SoundManager.StopSE(_loopSE1);
						_isSetLoopSE1 = false;
					}
					if (_isCardPass && _isSetLoopSE2)
					{
						SoundManager.StopSE(_loopSE2);
						_isSetLoopSE2 = false;
					}
					Animator component8 = _phase2.m._Derakkuma2.GetComponent<Animator>();
					int layerIndex9 = component8.GetLayerIndex("Side");
					component8.SetLayerWeight(layerIndex9, 0f);
					component8.Play("Default", 0, 0f);
				}
				_state = MonitorState.Phase2RainbowFadeOutWait;
				break;
			}
			case MonitorState.Phase2RainbowFadeOutWait:
			{
				bool flag31 = false;
				if (_isEnableRainbow)
				{
					flag31 = _phase2.m.IsEndAnim(_phase2._travelGauge01);
				}
				if (flag31 || _timer == 0)
				{
					_phase2._travelGauge01.gameObject.SetActive(value: false);
					_phase2._totalBonusMeter.gameObject.SetActive(value: false);
					_state = MonitorState.Phase2TotalMapRunFadeIn;
					_timer = 0;
					_phase2.m._objNearPin.SetActive(value: false);
					_phase2.m._objNearPinGhost.SetActive(value: false);
				}
				break;
			}
			case MonitorState.Phase2TotalMapRunFadeIn:
				if (_timer == 0)
				{
					if (_phase2.m._isEndPinClear && _total >= _phase2.m.GetPrizeDistance(_listPinInfo, _listPinInfo.Count - 1))
					{
						_total = _phase2.m.GetPrizeDistance(_listPinInfo, _listPinInfo.Count - 1);
					}
					SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_RESULT_NEXT_INFO, _monitorID);
					_state = MonitorState.Phase2TotalMapRunFadeInWaitJudge;
				}
				break;
			case MonitorState.Phase2TotalMapRunFadeInWaitJudge:
				if (_mapData.IsInfinity && _total >= 999999999)
				{
					_isDispInfoWindow1 = true;
					_isCallVoice = false;
					_isInfoWindowVoice = false;
					_info_state = InfoWindowState.None;
					_info_timer = 0u;
					_state = MonitorState.Phase2TotalMapRunFadeInWaitJudgeWait;
				}
				else
				{
					_state = MonitorState.Phase2TotalMapRunWait;
					_timer = _DispTotalMapRunTime;
				}
				break;
			case MonitorState.Phase2TotalMapRunFadeInWaitJudgeWait:
				if (!_isDispInfoWindow1)
				{
					_state = MonitorState.Phase2TotalMapRunWait;
					_timer = _DispTotalMapRunTime;
				}
				else if (_isInfoWindowVoice && !_isCallVoice)
				{
					_isCallVoice = true;
				}
				break;
			case MonitorState.Phase2TotalMapRunWait:
				if (_timer == 0)
				{
					_state = MonitorState.Phase2FadeOut;
					_timer = 0;
				}
				break;
			case MonitorState.Phase2FadeOut:
				if (_timer == 0)
				{
					if (_mapData.IsInfinity)
					{
						_phase2._ground.gameObject.transform.GetChild(2).gameObject.transform.GetChild(1).gameObject.SetActive(value: false);
						_phase2._restPinMeter.Play("Out", 0, 0f);
					}
					_state = MonitorState.Phase2FadeOutWait;
					ResetSkipStart();
				}
				break;
			case MonitorState.Phase2FadeOutWait:
				if (_timer != 0)
				{
					break;
				}
				_state = MonitorState.Phase3FadeOut;
				if (GameManager.IsFreedomMode)
				{
					if (_isNeedAwake || GameManager.IsFreedomTimeUp || GameManager.GetMaxTrackCount() >= 6)
					{
						if (Singleton<MapMaster>.Instance.IsCallAwake != null)
						{
							Singleton<MapMaster>.Instance.IsCallAwake[_monitorID] = true;
						}
						_state = MonitorState.Phase3FadeIn;
					}
				}
				else if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
				{
					_state = MonitorState.Phase3FadeIn;
				}
				break;
			case MonitorState.Phase3FadeIn:
				if (_timer == 0)
				{
					_phase3._blur.GetComponent<CanvasGroup>().alpha = 1f;
					_phase3._party.gameObject.SetActive(value: true);
					_state = MonitorState.Phase3LevelUpInfoFadeIn;
				}
				break;
			case MonitorState.Phase3LevelUpInfoFadeIn:
				if (_timer == 0)
				{
					Animator component = _phase2.m._Derakkuma2.GetComponent<Animator>();
					int layerIndex2 = component.GetLayerIndex("Result");
					component.SetLayerWeight(layerIndex2, 0f);
					layerIndex2 = component.GetLayerIndex("Side");
					component.SetLayerWeight(layerIndex2, 0f);
					component.Play("Dance", 0, 0f);
					_state = MonitorState.Phase3LevelBonusAddInfoFadeIn;
				}
				break;
			case MonitorState.Phase3LevelUpInfoFadeInWait:
				if (_phase3.m.IsEndAnim(_phase3.m._levelUpInfo) || _timer == 0)
				{
					_state = MonitorState.Phase3LevelUpInfoFadeOut;
				}
				break;
			case MonitorState.Phase3LevelUpInfoFadeOut:
				if (_timer == 0)
				{
					if (!_phase3.m._isPlatinumPass)
					{
						_phase3.m._levelUpInfo.Play("Out", 0, 0f);
					}
					else
					{
						_phase3.m._levelUpInfo.Play("Out", 0, 0f);
					}
					_state = MonitorState.Phase3LevelUpInfoFadeOutWait;
					_timer = 30;
				}
				break;
			case MonitorState.Phase3LevelUpInfoFadeOutWait:
				if (_phase3.m.IsEndAnim(_phase3.m._levelUpInfo) || _timer == 0)
				{
					_phase3.m._levelUpInfo.gameObject.SetActive(value: false);
					_state = MonitorState.Phase3LevelBonusAddInfoFadeIn;
				}
				break;
			case MonitorState.Phase3LevelBonusAddInfoFadeIn:
				_phase3._levelBonusAddInfo.gameObject.SetActive(value: true);
				_phase3._levelBonusAddInfo.Play("In", 0, 0f);
				_state = MonitorState.Phase3LevelBonusAddInfoFadeInWait;
				break;
			case MonitorState.Phase3LevelBonusAddInfoFadeInWait:
				if (_phase3.m.IsEndAnim(_phase3._levelBonusAddInfo))
				{
					_timer = 10;
					_state = MonitorState.Phase3LevelBonusIconFadeIn;
					_isSkip = false;
				}
				break;
			case MonitorState.Phase3LevelBonusIconFadeIn:
			{
				isSkipedTimerZero();
				if (_timer != 0)
				{
					break;
				}
				int levelBonusIconDispCount = _phase3.m._levelBonusIconDispCount;
				GameObject gameObject = _phase3.m._animListLevelBonusIcon[levelBonusIconDispCount].gameObject;
				gameObject.SetActive(value: true);
				_phase3.m._animListLevelBonusIcon[levelBonusIconDispCount].Play("In", 0, 0f);
				if (levelBonusIconDispCount == 0)
				{
					_phase3._levelNum.gameObject.SetActive(value: true);
					SkipStart();
				}
				switch (_phase3.m._dispInfo[levelBonusIconDispCount].bonusKind)
				{
				case LevelBounusIconDispInfo.BonusKind.BonusKindTrack:
					gameObject.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = _phase3.m._dispInfo[levelBonusIconDispCount].point.ToString("0");
					_phase3.SetTotalLevelInfo(levelBonusIconDispCount);
					if (_isSkip)
					{
						_phase3._levelNum.Play("In_01", 0, 1f);
					}
					else
					{
						_phase3._levelNum.Play("In_01", 0, 0f);
					}
					if (_isSkip)
					{
						_phase3.m._nLevelBonusSECount++;
					}
					else
					{
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
					}
					break;
				case LevelBounusIconDispInfo.BonusKind.BonusKindPassGrade:
					if (_phase3.m._dispInfo[levelBonusIconDispCount].point == 0)
					{
						gameObject.transform.GetChild(0).gameObject.SetActive(value: false);
						gameObject.transform.GetChild(1).gameObject.SetActive(value: true);
						if (_isSkip)
						{
							_phase3.m._nLevelBonusSECount++;
						}
						else
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_COLLECTION_ALLGET_APPEAR, _monitorID);
						}
					}
					else
					{
						gameObject.transform.GetChild(0).gameObject.SetActive(value: true);
						gameObject.transform.GetChild(1).gameObject.SetActive(value: false);
						gameObject.transform.GetChild(0).GetChild(0).gameObject.GetComponent<MultipleImage>().ChangeSprite(_phase3.m._dispInfo[levelBonusIconDispCount].ID);
						gameObject.transform.GetChild(0).GetChild(2).gameObject.GetComponent<TextMeshProUGUI>().text = _phase3.m._dispInfo[levelBonusIconDispCount].point.ToString("0");
						if (_isSkip)
						{
							_phase3.m._nLevelBonusSECount++;
						}
						else
						{
							SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
						}
					}
					_phase3.SetTotalLevelInfo(levelBonusIconDispCount);
					if (_isSkip)
					{
						_phase3._levelNum.Play("In_02", 0, 1f);
					}
					else
					{
						_phase3._levelNum.Play("In_02", 0, 0f);
					}
					break;
				case LevelBounusIconDispInfo.BonusKind.BonusKindTicketGrade:
					gameObject.GetComponent<MultipleImage>().ChangeSprite(_phase3.m._dispInfo[levelBonusIconDispCount].ID);
					_phase3.SetTotalLevelInfo(levelBonusIconDispCount);
					if (_isSkip)
					{
						_phase3._levelNum.Play("In_03", 0, 1f);
					}
					else
					{
						_phase3._levelNum.Play("In_03", 0, 0f);
					}
					switch (_phase3.m._dispInfo[levelBonusIconDispCount].ID)
					{
					case 0:
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
						break;
					case 1:
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET_DX, _monitorID);
						break;
					default:
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_COLLECTION_ALLGET_APPEAR, _monitorID);
						break;
					}
					if (_isSkip && _phase3.m._nLevelBonusSECount != 0)
					{
						SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MAP_GET, _monitorID);
						_phase3.m._nLevelBonusSECount = 0u;
					}
					break;
				}
				_state = MonitorState.Phase3LevelBonusIconFadeInWait;
				break;
			}
			case MonitorState.Phase3LevelBonusIconFadeInWait:
				if (_isSkip)
				{
					int levelBonusIconDispCount2 = _phase3.m._levelBonusIconDispCount;
					_phase3.m._animListLevelBonusIcon[levelBonusIconDispCount2].Play("In", 0, 1f);
					switch (_phase3.m._dispInfo[levelBonusIconDispCount2].bonusKind)
					{
					case LevelBounusIconDispInfo.BonusKind.BonusKindTrack:
						_phase3._levelNum.Play("In_01", 0, 1f);
						break;
					case LevelBounusIconDispInfo.BonusKind.BonusKindPassGrade:
						_phase3._levelNum.Play("In_02", 0, 1f);
						break;
					case LevelBounusIconDispInfo.BonusKind.BonusKindTicketGrade:
						_phase3._levelNum.Play("In_03", 0, 1f);
						break;
					}
					_state = MonitorState.Phase3LevelBonusIconFadeOutWait;
				}
				else
				{
					int levelBonusIconDispCount3 = _phase3.m._levelBonusIconDispCount;
					if (_phase3.m.IsEndAnim(_phase3.m._animListLevelBonusIcon[levelBonusIconDispCount3]) && _phase3.m.IsEndAnim(_phase3._levelNum))
					{
						_state = MonitorState.Phase3LevelBonusIconFadeOut;
					}
				}
				break;
			case MonitorState.Phase3LevelBonusIconFadeOut:
				if (_timer == 0)
				{
					_state = MonitorState.Phase3LevelBonusIconFadeOutWait;
				}
				break;
			case MonitorState.Phase3LevelBonusIconFadeOutWait:
				isSkipedTimerZero();
				if (_timer != 0)
				{
					break;
				}
				_phase3.m._levelBonusIconDispCount++;
				if (_phase3.m._levelBonusIconDispCount == _phase3.m._levelBonusIconMax)
				{
					_state = MonitorState.Phase3LevelBonusAddInfoFadeOut;
					ResetSkipStart();
					break;
				}
				_state = MonitorState.Phase3MoveLevelBonusMiniIcon;
				if (_isSkip)
				{
					_timer = 0;
					_state = MonitorState.Phase3LevelBonusIconJudge;
				}
				break;
			case MonitorState.Phase3MoveLevelBonusMiniIcon:
				if (_timer == 0)
				{
					_state = MonitorState.Phase3MoveLevelBonusMiniIconWait;
					_timer = 10;
					if (_isSkip)
					{
						_timer = 0;
					}
				}
				break;
			case MonitorState.Phase3MoveLevelBonusMiniIconWait:
				if (_timer == 0)
				{
					_state = MonitorState.Phase3LevelBonusIconJudge;
				}
				break;
			case MonitorState.Phase3LevelBonusIconJudge:
				if (_phase3.m._levelBonusIconDispCount >= _phase3.m._levelBonusIconMax)
				{
					_state = MonitorState.Phase3LevelBonusAddInfoFadeOut;
				}
				else
				{
					_state = MonitorState.Phase3LevelBonusIconFadeIn;
				}
				break;
			case MonitorState.Phase3LevelBonusAddInfoFadeOut:
				if (_timer == 0)
				{
					_phase3.m._levelUpInfo.gameObject.SetActive(value: true);
					_phase3.m._levelUpInfo.Play("In", 0, 0f);
					for (int num96 = 0; num96 < _phase3.m._awakeInfo.Count; num96++)
					{
						_phase3.m._awakeInfo[num96]._sub_timer = 0;
						_phase3.m._awakeInfo[num96]._sub_state = Phase3CommonMember.AwakeInfo.MonitorSubState.SubAddAwake;
					}
					_state = MonitorState.Phase3AddAwake;
				}
				break;
			case MonitorState.Phase3AddAwake:
				_state = MonitorState.Phase3AddAwakeWait;
				_phase3.m._isLevelUpVoice = false;
				_phase3.m._isLevelUpSE = false;
				break;
			case MonitorState.Phase3AddAwakeWait:
			{
				_phase3.m._isLevelUpSE = false;
				for (int num94 = 0; num94 < _phase3.m._awakeInfo.Count; num94++)
				{
					if (_phase3.m._awakeInfo[num94]._sub_timer > 0)
					{
						_phase3.m._awakeInfo[num94]._sub_timer--;
					}
					switch (_phase3.m._awakeInfo[num94]._sub_state)
					{
					case Phase3CommonMember.AwakeInfo.MonitorSubState.SubAddAwake:
						if (_phase3.m._awakeInfo[num94]._sub_timer == 0)
						{
							_phase3.m._awakeInfo[num94]._sub_state = Phase3CommonMember.AwakeInfo.MonitorSubState.SubAddAwakeWait;
							_phase3.m._awakeInfo[num94]._sub_timer = 120;
						}
						break;
					case Phase3CommonMember.AwakeInfo.MonitorSubState.SubAddAwakeWait:
					{
						bool flag38 = false;
						int index14 = num94;
						Monitor.MapResult.Common.CommonValue commonValue2 = _phase3.m._awakeInfo[index14]._valueListLevel[_phase3.m._awakeInfo[index14]._awakeID];
						bool isBlock = _phase3.m._awakeInfo[index14]._isBlock;
						CharaParts component11 = _phase3.m._objListChara[index14].GetComponent<CharaParts>();
						if (!isBlock)
						{
							flag38 = commonValue2.UpdateValue();
							_phase3.m._awakeInfo[index14]._isEnd = flag38;
							Image component12 = component11.GetAwakeIconControllerObj().transform.GetChild(_phase3.m.GetAwakeIconIndex(0, isBigIcon: false)).gameObject.transform.GetChild(2).transform.gameObject.GetComponent<Image>();
							if (!_phase3.m._awakeInfo[index14]._isStayAwakeCenter)
							{
								component12.fillAmount = commonValue2.current / 100f;
							}
							if (!_phase3.m._awakeInfo[index14]._isLevelOverCurrent)
							{
								_phase3.m._awakeInfo[index14]._currentLevel = _phase3.m._awakeInfo[index14]._totalLevel;
								if (_phase3.m._awakeInfo[num94]._reincarnated)
								{
									int nextLevel = Mathf.Clamp(_phase3.m._awakeInfo[num94]._totalLevel, _phase3.m._levelMin, _phase3.m._awakeLevelMax);
									component11.SetNextLevel(nextLevel);
									component11.PlayLevelUp();
								}
								else
								{
									int nextLevel2 = _phase3.m._awakeInfo[num94]._totalLevel % (_phase3.m._awakeLevelMax + 1);
									component11.SetNextLevel(nextLevel2);
									component11.PlayLevelUp();
								}
								if (!_phase3.m._isLevelUpSE)
								{
									SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_CHARA_RESULT_LVUP, _monitorID);
									_phase3.m._isLevelUpSE = true;
								}
								if (!_phase3.m._isLevelUpVoice)
								{
									SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000149, _monitorID);
									_phase3.m._isLevelUpVoice = true;
								}
								if (!_phase3.m._isInActiveLevelBonus)
								{
									_phase3.m._isInActiveLevelBonus = true;
								}
								_phase3.m._awakeInfo[index14]._isBlock = true;
								_phase3.m._awakeInfo[num94]._sub_timer = 90;
							}
							else
							{
								_phase3.m._awakeInfo[index14]._isBlock = true;
								_phase3.m._awakeInfo[num94]._sub_timer = 0;
							}
							if (_isSkip)
							{
								_phase3.m._awakeInfo[index14]._sub_timer = 0;
								_phase3.m._awakeInfo[index14]._isBlock = false;
								_phase3.m._awakeInfo[index14]._awakeID = _phase3.m._awakeInfo[index14]._awakeEnd;
								_phase3.m._awakeInfo[index14]._sub_state = Phase3CommonMember.AwakeInfo.MonitorSubState.SubNextAwakeJudge;
								if (!_phase3.m._isInActiveLevelBonus)
								{
									_phase3.m._isInActiveLevelBonus = true;
								}
							}
						}
						else
						{
							if (!_phase3.m.IsEndAnim(component11.GetLevelAnimator()) && _phase3.m._awakeInfo[num94]._sub_timer != 0)
							{
								break;
							}
							if (_phase3.m._awakeInfo[index14]._isAwakeOverCurrent)
							{
								flag38 = true;
							}
							else
							{
								flag38 = _phase3.m._awakeInfo[index14]._isEnd;
								if (_phase3.m._awakeInfo[index14]._currentLevel >= _phase3.m._awakeInfo[index14]._totalLevel)
								{
									flag38 = true;
								}
							}
							_phase3.m._awakeInfo[index14]._isBlock = false;
							if (!flag38 && !_isSkip)
							{
								break;
							}
							if (commonValue2.end >= 100f || _phase3.m._awakeInfo[index14]._isAwakeOverCurrent || _isSkip)
							{
								_phase3.m._awakeInfo[index14]._isStayAwakeCenter = true;
								_phase3.m._awakeInfo[index14]._sub_state = Phase3CommonMember.AwakeInfo.MonitorSubState.SubNextAwakeJudge;
								_phase3.m._awakeInfo[index14]._sub_timer = 60;
								if (_isSkip)
								{
									_phase3.m._awakeInfo[index14]._sub_timer = 0;
									_phase3.m._awakeInfo[index14]._isBlock = false;
									_phase3.m._awakeInfo[index14]._awakeID = _phase3.m._awakeInfo[index14]._awakeEnd;
								}
							}
							else
							{
								_phase3.m._awakeInfo[index14]._sub_state = Phase3CommonMember.AwakeInfo.MonitorSubState.SubNextAwakeJudge;
							}
							_phase3.m._awakeInfo[index14]._sub_timer = 30;
						}
						break;
					}
					case Phase3CommonMember.AwakeInfo.MonitorSubState.SubNextAwakeJudge:
						_state = MonitorState.Phase3LevelBonusAddInfoFadeOutWait;
						break;
					}
				}
				break;
			}
			case MonitorState.Phase3LevelBonusAddInfoFadeOutWait:
				if (_phase3.m.IsEndAnim(_phase3.m._levelUpInfo))
				{
					_phase3.m._levelUpInfo.Play("Out", 0, 0f);
					_state = MonitorState.Phase3LevelBonusAddInfoNext;
				}
				break;
			case MonitorState.Phase3LevelBonusAddInfoNext:
				if (_phase3.m.IsEndAnim(_phase3.m._levelUpInfo))
				{
					_state = MonitorState.Phase3AwakeInfo;
				}
				break;
			case MonitorState.Phase3AwakeInfo:
			{
				if (_timer != 0)
				{
					break;
				}
				int num78 = -1;
				bool flag35 = false;
				for (int num79 = 0; num79 < _phase3.m._awakeInfo.Count; num79++)
				{
					if (_phase3.m._awakeInfo[num79]._awakeCount > 0 && _phase3.m._awakeInfo[num79]._currentLevel < _phase3.m._levelMax)
					{
						num78 = num79;
						_phase3.m._awakeInfo[num79]._isAwake = true;
					}
					if (_phase3.m._awakeInfo[num79]._reincarnated)
					{
						flag35 = true;
					}
				}
				if (num78 >= 0)
				{
					_state = MonitorState.Phase3AwakeInfoFadeIn;
				}
				else if (flag35)
				{
					_state = MonitorState.Phase3ReincarnatedFadeIn;
				}
				else
				{
					_state = MonitorState.Phase3PreFadeOutJudge;
				}
				break;
			}
			case MonitorState.Phase3AwakeInfoFadeIn:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase3.m._awakeUIInfo.gameObject.SetActive(value: true);
				_phase3.m._awakeUIInfo.Play("In", 0, 0f);
				for (int num75 = 0; num75 < _phase3.m._awakeInfo.Count; num75++)
				{
					if (_phase3.m._awakeInfo[num75]._isAwake)
					{
						_phase3.m._charaDistance.SetNumber((uint)_phase3.m._awakeInfo[num75]._bonusMax);
						_phase3.m._objListChara[num75].GetComponent<CharaParts>().PlayAwake(_phase3.m._awakeInfo[num75]._awakeStart + _phase3.m._awakeInfo[num75]._awakeCount);
					}
				}
				SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000150, _monitorID);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_MAP_GET, _monitorID);
				_state = MonitorState.Phase3AwakeInfoFadeInWait;
				_timer = 0;
				ResetSkipStart();
				_sub_count = 0;
				_isBlockingSE = false;
				break;
			}
			case MonitorState.Phase3AwakeInfoFadeInWait:
				isSkipedTimerZero();
				_sub_count++;
				if (_sub_count >= 0 && !_isBlockingSE)
				{
					_isBlockingSE = true;
					for (int num64 = 0; num64 < _phase3.m._awakeInfo.Count; num64++)
					{
						if (_phase3.m._awakeInfo[num64]._isAwake)
						{
							_phase3.m.UpdateCharacterAwakeInfo(_phase3.m._objListChara[num64], _charaInfo, num64);
							int number = Mathf.Clamp(_phase3.m._awakeInfo[num64]._totalLevel, _phase3.m._levelMin, _phase3.m._awakeLevelMax);
							_phase3.m._objListLevel[num64].SetNumber(number);
						}
					}
				}
				if (_phase3.m.IsEndAnim(_phase3.m._awakeUIInfo))
				{
					_phase3.m._awakeUIInfo.Play("Out", 0, 0f);
					if (_isBlockingSE)
					{
						_timer = 30;
						_sub_count = 0;
						_state = MonitorState.Phase3AwakeInfoFadeOut;
						ResetSkipStart();
					}
					else if (!_isBlockingSE)
					{
						_sub_count = 120;
					}
				}
				else
				{
					CheckAwakeSkipStart();
				}
				break;
			case MonitorState.Phase3AwakeInfoFadeOut:
				if (_timer == 0)
				{
					_state = MonitorState.Phase3AwakeInfoJudge;
				}
				break;
			case MonitorState.Phase3AwakeInfoJudge:
			{
				if (_timer != 0)
				{
					break;
				}
				bool flag30 = false;
				for (int num62 = 0; num62 < _phase3.m._awakeInfo.Count; num62++)
				{
					if (_phase3.m._awakeInfo[num62]._reincarnated)
					{
						flag30 = true;
					}
				}
				if (flag30)
				{
					_state = MonitorState.Phase3ReincarnatedFadeIn;
				}
				else
				{
					_state = MonitorState.Phase3PreFadeOutJudge;
				}
				break;
			}
			case MonitorState.Phase3ReincarnatedFadeIn:
			{
				if (_timer != 0)
				{
					break;
				}
				_phase3.m._rebornStarUIInfo.gameObject.SetActive(value: true);
				_phase3.m._rebornStarUIInfo.Play("In", 0, 0f);
				for (int num42 = 0; num42 < _phase3.m._awakeInfo.Count; num42++)
				{
					if (_phase3.m._awakeInfo[num42]._reincarnated)
					{
						CharaParts component6 = _phase3.m._objListChara[num42].GetComponent<CharaParts>();
						component6.SetNextLevel(_phase3.m._awakeInfo[num42]._displayLevel);
						component6.SetLevel(_phase3.m._awakeInfo[num42]._displayLevel);
						if (_phase3.m._awakeInfo[num42]._preReincarnationNum != 0)
						{
							component6.PlayReincarnation(_phase3.m._awakeInfo[num42]._reincarnationNum);
						}
						else
						{
							component6.PlayReincarnationFirstTime(_phase3.m._awakeInfo[num42]._reincarnationNum);
						}
					}
				}
				ResetSkipStart();
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_RESULT_TENSEI, _monitorID);
				_state = MonitorState.Phase3ReincarnatedFadeInWait;
				_timer = 0;
				_sub_count = 0;
				_isBlockingSE = false;
				break;
			}
			case MonitorState.Phase3ReincarnatedFadeInWait:
				if (_phase3.m.IsEndAnim(_phase3.m._rebornStarUIInfo))
				{
					_phase3.m._rebornStarUIInfo.Play("Out", 0, 0f);
					_timer = 60;
					_state = MonitorState.Phase3ReincarnatedFadeOut;
					ResetSkipStart();
				}
				else
				{
					CheckReincarnationSkipStart();
				}
				break;
			case MonitorState.Phase3ReincarnatedFadeOut:
				if (_timer == 0)
				{
					_state = MonitorState.Phase3ReincarnatedJudge;
				}
				break;
			case MonitorState.Phase3ReincarnatedJudge:
				if (_timer == 0)
				{
					_state = MonitorState.Phase3PreFadeOutJudge;
				}
				break;
			case MonitorState.Phase3PreFadeOutJudge:
				if (_phase3.m._isAwakeInfo)
				{
					if (!Singleton<UserDataManager>.Instance.GetUserData(_monitorID).Detail.ContentBit.IsFlagOn(ContentBitID.FirstCharaAwake))
					{
						_isDispInfoWindow2 = true;
						_isCallVoice = false;
						_isInfoWindowVoice = false;
						_info_state = InfoWindowState.None;
						_info_timer = 0u;
						_state = MonitorState.Phase3PreFadeOutJudgeWait;
					}
					else
					{
						_state = MonitorState.Phase3PreFadeOut;
					}
				}
				else
				{
					_state = MonitorState.Phase3PreFadeOut;
				}
				break;
			case MonitorState.Phase3PreFadeOutJudgeWait:
				if (!_isDispInfoWindow2)
				{
					_state = MonitorState.Phase3PreFadeOut;
				}
				else if (_isInfoWindowVoice && !_isCallVoice)
				{
					_isCallVoice = true;
					SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000228, _monitorID);
				}
				break;
			case MonitorState.Phase3PreFadeOut:
				_state = MonitorState.Phase3FadeOut;
				_timer = 180;
				SkipStart();
				break;
			case MonitorState.Phase3FadeOut:
			{
				isSkipedTimerZero();
				if (_timer != 0)
				{
					break;
				}
				ResetSkipStart();
				_mapID = _userData.Detail.SelectMapID;
				int num = _userData.MapList.FindIndex((UserMapData m) => m.ID == _mapID);
				if (num < 0)
				{
					_userData.MapList.Add(_userMap);
					num = _userData.MapList.Count - 1;
				}
				if (_total >= _phase2.m._limitDistanceMax)
				{
					_total = _phase2.m._limitDistanceMax;
				}
				if (_userData.MapList[num].Distance != _total)
				{
					_userData.Detail.MapStock = 0;
				}
				_userData.MapList[num].Distance = _total;
				if (_phase2.m._toatalBonusCommonValue.end != 0)
				{
					_userData.Detail.MapStock = (int)_phase2.m._toatalBonusCommonValue.end;
					int num2 = 999000;
					if (_userData.Detail.MapStock > num2)
					{
						_userData.Detail.MapStock = num2;
					}
				}
				bool flag = false;
				if (!_mapData.IsInfinity)
				{
					if (_phase2.m._isReleasePinOver)
					{
						_userData.MapList[num].IsClear = true;
						flag = true;
					}
					if (_phase2.m._isEndPinClear)
					{
						_userData.MapList[num].IsComplete = true;
						flag = true;
					}
				}
				if (flag)
				{
					num = Singleton<MapMaster>.Instance.RefUserMapList[_monitorID].FindIndex((UserMapData m) => m.ID == _mapID);
					if (num >= 0)
					{
						Singleton<MapMaster>.Instance.RefUserMapList[_monitorID][num].Distance = _total;
					}
				}
				if (_phase2.m._isEndPinClear)
				{
					_userData.Activity.MapComplete(_mapID);
				}
				for (int i = _phase2.m._rainbowStart; i < _phase2.m._rainbowEnd; i++)
				{
					if (i >= _listPinInfo.Count || !_phase2.m.IsGetPrize(_listPinInfo, i, _total))
					{
						continue;
					}
					num = _phase2.m.GetConvertedTreasureID(_mapData, _listPinInfo, i, otomodachi: true);
					MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(num);
					bool flag2 = _mapData.IsInfinity && _phase2.m._isInfinityAllGet;
					if (mapTreasureData != null && !flag2)
					{
						switch (mapTreasureData.TreasureType)
						{
						case MapTreasureType.Character:
							_userData.AddCollections(UserData.Collection.Chara, mapTreasureData.CharacterId.id);
							break;
						case MapTreasureType.MusicNew:
							_userData.AddUnlockMusic(UserData.MusicUnlock.Base, mapTreasureData.MusicId.id);
							break;
						case MapTreasureType.NamePlate:
							_userData.AddCollections(UserData.Collection.Plate, mapTreasureData.NamePlate.id, addNewGet: true);
							break;
						case MapTreasureType.Frame:
							_userData.AddCollections(UserData.Collection.Frame, mapTreasureData.Frame.id, addNewGet: true);
							break;
						case MapTreasureType.Title:
							_userData.AddCollections(UserData.Collection.Title, mapTreasureData.Title.id, addNewGet: true);
							break;
						case MapTreasureType.Icon:
							_userData.AddCollections(UserData.Collection.Icon, mapTreasureData.Icon.id, addNewGet: true);
							break;
						case MapTreasureType.Present:
							_userData.AddIntimateItem(1, addNewGet: true);
							break;
						case MapTreasureType.Gate:
							_userData.AddKaleidxScopeGate(mapTreasureData.Gate.id);
							break;
						}
					}
				}
				bool flag3 = false;
				int[] charaSlot = _userData.Detail.CharaSlot;
				int num3 = 1;
				int num4 = 1;
				float ticketLevelUpRate = _ticketLevelUpRate;
				_ = _phase3.m._isPlatinumPass;
				if (_cardPassType == Table.GoldPass)
				{
					num4 = 2;
				}
				if (GameManager.IsFreedomMode)
				{
					if (Singleton<MapMaster>.Instance.IsCallAwake != null && Singleton<MapMaster>.Instance.IsCallAwake[_monitorID])
					{
						num3 = (int)GameManager.GetMaxTrackCount();
						if (num3 >= 6)
						{
							num3 = 6;
						}
						flag3 = true;
					}
				}
				else if (GameManager.IsFinalTrack(GameManager.MusicTrackNumber))
				{
					num3 = (int)(GameManager.GetMaxTrackCount() + GameManager.PlayedLongMusicNum);
					flag3 = true;
				}
				else
				{
					num3 = 1;
				}
				num3 *= num4;
				if (ticketLevelUpRate > 1f)
				{
					float num5 = (float)num3 * ticketLevelUpRate;
					int num6 = (int)num5;
					float num7 = num5 - (float)num6;
					num3 = num6;
					if (num7 >= 0.1f)
					{
						num3++;
					}
				}
				if (flag3)
				{
					for (int j = 0; j < charaSlot.Length; j++)
					{
						if (charaSlot[j] <= 0)
						{
							continue;
						}
						CharaData data2 = Singleton<DataManager>.Instance.GetChara(charaSlot[j]);
						UserChara userChara = _userData.CharaList.Find((UserChara a2) => a2.ID == data2.GetID());
						int num8 = (int)userChara.Level;
						if (num8 >= _phase3.m._levelMax)
						{
							num8 = _phase3.m._levelMax;
						}
						int num9 = 0;
						num9 = (int)(userChara.Level = (uint)(num8 + num3));
						uint num11 = userChara.ClacReincarnationLevel();
						if (num11 > userChara.Reincarnation)
						{
							num9 += (int)(num11 - userChara.Reincarnation);
						}
						if (num9 >= _phase3.m._levelMax)
						{
							num9 = _phase3.m._levelMax;
						}
						userChara.Level = (uint)num9;
						num = _userData.CharaList.FindIndex((UserChara a2) => a2.ID == data2.GetID());
						if (num >= 0)
						{
							_userData.CharaList[num].Level = (uint)num9;
							_userData.CharaList[num].DisplayLevel = _userData.CharaList[num].ClacDisplayLevel();
							_userData.CharaList[num].CalcLevelToAwake();
							if (!_phase3.m._awakeInfo[j]._isAwakeOverCurrent && _phase3.m._awakeInfo[j]._isAwakeOverTotal)
							{
								_userData.Activity.AwakeMaxChara(num);
							}
							else if (!_phase3.m._awakeInfo[j]._isAwakeOverPervVerCurrent && _phase3.m._awakeInfo[j]._isAwakeOverPervVerTotal)
							{
								_userData.Activity.AwakePreMaxChara(num);
							}
						}
					}
					if (Singleton<MapMaster>.Instance.IsCallAwake != null)
					{
						Singleton<MapMaster>.Instance.IsCallAwake[_monitorID] = true;
					}
				}
				_state = MonitorState.Phase3FadeOutWait;
				break;
			}
			case MonitorState.Phase3FadeOutWait:
				if (_timer == 0)
				{
					_phase2.m._Derakkuma2.SetActive(value: false);
					_phase3._party.gameObject.SetActive(value: false);
					_state = MonitorState.Finish;
				}
				break;
			case MonitorState.Finish:
				if (_timer == 0)
				{
					_state = MonitorState.End;
					_phase3._blur.GetComponent<CanvasGroup>().alpha = 0f;
					int siblingIndex = _buttonController.gameObject.transform.GetSiblingIndex();
					_buttonController.gameObject.transform.SetSiblingIndex(siblingIndex - 1);
				}
				break;
			case MonitorState.Phase3AwakeReached:
			case MonitorState.Phase3AwakeReachedWait:
			case MonitorState.Phase3NextAwake:
			case MonitorState.Phase3NextAwakeWait:
			case MonitorState.Phase3NextAwakeJudge:
			case MonitorState.Phase3AwakeInfoFadeOutWait:
				break;
			}
		}

		public bool IsEnd()
		{
			return _state == MonitorState.End;
		}

		public bool IsReleaseNewMap()
		{
			return _phase2.m._isEndPinClear;
		}

		public bool IsGetNewCharacter()
		{
			return _phase2.m._isGetNewCharacter;
		}

		private KaleidxScopeDialog.SpriteType ConvertGateIdToSpriteType(int gateId)
		{
			KaleidxScopeDialog.SpriteType result = KaleidxScopeDialog.SpriteType.Kaleidx_01;
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate != null)
			{
				result = (KaleidxScopeDialog.SpriteType)kaleidxScopeGate.designDataId;
			}
			return result;
		}
	}
}
