using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DB;
using IO;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Manager.MaiStudio.CardTypeName;
using Manager.MaiStudio.MusicClearRankName;
using Manager.MaiStudio.MusicGenreName;
using Manager.MaiStudio.MusicLevelName;
using Manager.MaiStudio.MusicNameSortName;
using Manager.UserDatas;
using Monitor.MusicSelect.ChainList;
using Monitor.MusicSelect.OtherParts;
using Monitor.MusicSelect.UI;
using Process;
using UI.Common;
using UI.DaisyChainList;
using UnityEngine;
using Util;

namespace Monitor
{
	public class MusicSelectMonitor : MonitorBase
	{
		private static int _tabLogCount;
		public enum FcapIconEnum
		{
			None,
			Fc,
			Fcp,
			Ap,
			App,
			End
		}

		public enum CompIconEnum
		{
			None,
			Single,
			Double,
			End
		}

		public enum IconKindEnum
		{
			Rank,
			Fcap,
			Comp,
			End
		}

		public class OptionSummaryData
		{
			public OptionCategoryID Category;

			public int Index;

			public OptionSummaryData(OptionCategoryID category, OptionCateGameID optionIndex)
			{
				Category = category;
				Index = (int)optionIndex;
			}

			public OptionSummaryData(OptionCategoryID category, OptionCateSoundID optionIndex)
			{
				Category = category;
				Index = (int)optionIndex;
			}

			public OptionSummaryData(OptionCategoryID category, OptionCateJudgeID optionIndex)
			{
				Category = category;
				Index = (int)optionIndex;
			}

			public OptionSummaryData(OptionCategoryID category, OptionCateSpeedID optionIndex)
			{
				Category = category;
				Index = (int)optionIndex;
			}

			public OptionSummaryData(OptionCategoryID category, OptionCateDesignID optionIndex)
			{
				Category = category;
				Index = (int)optionIndex;
			}
		}

		private readonly OptionSummaryData[] _summary = new OptionSummaryData[12]
		{
			new OptionSummaryData(OptionCategoryID.SpeedSetting, OptionCateSpeedID.TouchSpeed),
			new OptionSummaryData(OptionCategoryID.SpeedSetting, OptionCateSpeedID.SlideSpeed),
			new OptionSummaryData(OptionCategoryID.GameSetting, OptionCateGameID.AdjustTiming),
			new OptionSummaryData(OptionCategoryID.GameSetting, OptionCateGameID.JudgeTiming),
			new OptionSummaryData(OptionCategoryID.JudgeSetting, OptionCateJudgeID.DispCenter),
			new OptionSummaryData(OptionCategoryID.JudgeSetting, OptionCateJudgeID.DispJudge),
			new OptionSummaryData(OptionCategoryID.JudgeSetting, OptionCateJudgeID.DispJudgeTapPos),
			new OptionSummaryData(OptionCategoryID.JudgeSetting, OptionCateJudgeID.DispJudgeTouchPos),
			new OptionSummaryData(OptionCategoryID.DesignSetting, OptionCateDesignID.StarDesign),
			new OptionSummaryData(OptionCategoryID.SoundSetting, OptionCateSoundID.Ans_Vol),
			new OptionSummaryData(OptionCategoryID.SoundSetting, OptionCateSoundID.Tap_Judge),
			new OptionSummaryData(OptionCategoryID.SoundSetting, OptionCateSoundID.Tap_Vol)
		};

		[SerializeField]
		[Header("各種コントローラー")]
		private ButtonSelectController _buttonController;

		[SerializeField]
		private DifficultyContoroller _difficultyContoroller;

		[SerializeField]
		private GenreSelectController _genreTabController;

		[SerializeField]
		private ConnectMatchingController _connectMatchingController;

		[SerializeField]
		private ButtonSelectController _infoButtonController;

		[SerializeField]
		private ExtraInfoController _extraInfoController;

		[SerializeField]
		private GameObject _extraInfoObj;

		[SerializeField]
		private Transform _extraInfoParent;

		private ExtraInfoController _extraInfo;

		[SerializeField]
		[Header("カードチェーンリスト")]
		private MusicSelectChainList _musicChainList;

		[SerializeField]
		private NormalChainList _normalChainList;

		[SerializeField]
		private MenuChainList _menuChainList;

		[SerializeField]
		private GenreSelectChainList _genreChainList;

		[SerializeField]
		[Header("オプション")]
		private OptionSummaryObject _optionSummary;

		[SerializeField]
		[Header("背景ポジション")]
		private Transform _selectorBackgroundObjectTargetParent;

		[SerializeField]
		private Transform _testChallengeDecoBGTargetParent;

		[SerializeField]
		private Transform _testChallengeBGTargetParent;

		[SerializeField]
		private Transform _kaleidxScopeDecoBGParent;

		[SerializeField]
		private Transform _festaDecoBGParent;

		[SerializeField]
		[Header("背景")]
		private GameObject _originalSelectorBackgroundObject;

		[SerializeField]
		private GameObject _categorySelectorBackgroundObject;

		[SerializeField]
		private GameObject _originalChallengeDecoBGObj;

		[SerializeField]
		private GameObject _originalChallengeBGObj;

		[SerializeField]
		private GameObject _originalUtageDecoBGObj;

		[SerializeField]
		private GameObject _originalUtageBGObj;

		[SerializeField]
		private GameObject kaleidxScopeDecoBgObj;

		[SerializeField]
		private GameObject festaDecoBgObj;

		[SerializeField]
		[Header("コース情報")]
		private Transform _courseBGParent;

		[SerializeField]
		private Transform _courseInfoParent;

		[SerializeField]
		private Transform _courseTransitionParent;

		[SerializeField]
		private GameObject _originalCourseBGObj;

		[SerializeField]
		private GameObject _originalCourseInfoObj;

		[SerializeField]
		private GameObject _originalCourseTransitionObj;

		[SerializeField]
		[Header("カレイドスコープ")]
		private GameObject _kaleidxScopeMessageInfoPrefab;

		[SerializeField]
		private Transform _kaleidxScopeMessageInfoParent;

		private KaleidxScopeMessageInfoController _kaleidxScopeMessageInfoController;

		[SerializeField]
		[Header("ロング尺楽曲")]
		private GameObject _longMusicCautionPrefab;

		[SerializeField]
		private Transform _longMusicCautionParent;

		private LongMusicCautionController _longMusicCautionController;

		[SerializeField]
		[Header("シーズンポイントランキング")]
		private Transform _seasonRankingParent;

		[SerializeField]
		private GameObject _originalSeasonRankingObj;

		[SerializeField]
		[Header("フェスタ情報")]
		private Transform _festaInfoParent;

		[SerializeField]
		private GameObject _originalFestaInfoObj;

		[SerializeField]
		[Header("お誘いプレイインフォ")]
		private Transform _trialInfoParent;

		[SerializeField]
		private GameObject _originalTrialInfoObj;

		[SerializeField]
		private Transform _trial2pInfoParent;

		[SerializeField]
		private GameObject _originalTrial2pInfoObj;

		[SerializeField]
		[Header("パスチケット距離情報")]
		private Transform _passTicketStatusParent;

		[SerializeField]
		private GameObject _passTicketStatusObj;

		[SerializeField]
		[Header("宴譜面コメント")]
		private Transform _utageCommentParent;

		[SerializeField]
		private GameObject _utageCommentObj;

		[SerializeField]
		[Header("宴譜面固定オプション")]
		private Transform _utageFixedOptionParent;

		[SerializeField]
		private GameObject _utageFixedOptionObj;

		[SerializeField]
		[Header("フリーダムモードタイムアップ用")]
		private GameObject _originalFreedomModeTimeUp;

		[SerializeField]
		[Header("カテゴリ内クリアランク")]
		private Transform _musicPlayStatusTargetParent;

		[SerializeField]
		private GameObject _originalMusicPlayStatusObj;

		[SerializeField]
		[Header("目標達成率")]
		private Transform _achievementRateTargetParent;

		[SerializeField]
		private GameObject _originalAchievementRateObj;

		[SerializeField]
		[Header("ライバルスコア表示オブジェクト生成位置")]
		private Transform _rivalScoreInitPos;

		[SerializeField]
		[Header("ライバルスコア表示オブジェクト")]
		private GameObject _rivalScorePrefab;

		private RivalDataObject _rivalDataObject;

		private RivalDataObject.RivalScoreType _rivalScoreType;

		[SerializeField]
		private GameObject _missionWindowParent;

		[SerializeField]
		private GameObject _missionWindowPrefab;

		private GameObject _missionWindow;

		private MissionWindowUI _missionWindowUI;

		private Animator _missionWindowAnim;

		[SerializeField]
		private GameObject _missionWindowOpenButtonParent;

		[SerializeField]
		private GameObject _missionWindowOpenButtonPrefab;

		private MissionWindowOpenButtonUI _missionWindowOpenButtonUI;

		[SerializeField]
		private CanvasGroup _blurCanvas;

		[SerializeField]
		[Header("カレイドスコープデバッグ表示")]
		private DebugKaleidxScopeReSelectionController debugKaleidxScopeReSelectionController;

		private bool _isActiveMission;

		private MessageMusicData _messageMusic;

		private IMusicSelectProcess _musicSelect;

		private AssetManager _assetManager;

		private bool _isStartPlay;

		private Animator _freedomModeTimeUpAnimator;

		private Coroutine _currentCoroutine;

		private SelectorBackgroundController _selectorBgController;

		private GenreBackgroundController _genreSelectorBgController;

		private ChallengeDecoBG _challengeDecoBGController;

		private ChallengeBG _challengeBGController;

		private UtageDecoBG _utageDecoBGController;

		private GameObject _utageBG;

		private KaleidxScopeDecoBG _kaleidxScopeDecoBG;

		private FestaSelectorController _festaSelectorController;

		private CourseBGController _courseBg;

		private DaniDataInfo _courseInfo;

		private CourseTransition _courseTransition;

		private SeasonPointRankingInfoObject _seasonPointRankingInfo;

		private FestaInfoController _festaInfoController;

		private TrialInfo _trialInfo;

		private Trial2pInfo _trial2pInfo;

		private PassTicketStatus _passTicketStatus;

		private UtageCommentController _utageCommentController;

		private UtageFixedOptionController _utageFixedOptionController;

		private MusicPlayStatusController _musicPlayStatusController;

		private AchievementRateController _achievementRateController;

		private Sprite _otherSprite;

		private Dictionary<int, Sprite> _genreSprite;

		private Dictionary<int, Sprite> _levelSprite;

		private Dictionary<int, Sprite> _nameSprite;

		private Dictionary<int, Sprite> _rankTabSprite;

		private Dictionary<int, Sprite> _versionSprite;

		private Dictionary<int, Sprite> _tournamentSprite;

		private Dictionary<int, Sprite> _optionSprite;

		private Sprite[] _fcapSprite;

		private Sprite[] _rankSprite;

		private Sprite[] _compSprite;

		private bool _isGuest;

		private bool _isOpenMissionWindow;

		private bool _isViewSpecialEffect;

		public bool IsEndAnim(Animator anim)
		{
			if (anim == null || anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
			{
				return true;
			}
			return false;
		}

		public bool IsEndMissionWindowAnim()
		{
			return IsEndAnim(_missionWindowAnim);
		}

		public bool IsActiveMission()
		{
			return _isActiveMission;
		}

		public bool IsOpenMissionWindow()
		{
			return _isOpenMissionWindow;
		}

		public void SetMissionWindowAnim(string key)
		{
			_isOpenMissionWindow = key == "In";
			SetBlur(_isOpenMissionWindow);
			if (_missionWindowAnim != null)
			{
				_missionWindowAnim.Play(key, 0, 0f);
			}
		}

		public void SetMissionWindowOpenButtonAnim(string key, bool isOpenWindow)
		{
			if (_missionWindowOpenButtonUI != null)
			{
				_missionWindowOpenButtonUI.SetMissionWindowOpenButtonAnim(key, isOpenWindow);
			}
		}

		public void SetActiveMissionWindowOpenButton(bool isActive)
		{
			if (_missionWindowOpenButtonUI != null)
			{
				_missionWindowOpenButtonUI.SetMissionWindowOpenButtonAnim(isActive ? "In" : "Disabled", isOpenWindow: false);
			}
		}

		public void SetBlur(bool isActive)
		{
			if (_blurCanvas != null)
			{
				_blurCanvas.alpha = (isActive ? 1f : 0f);
			}
		}

		public override void Initialize(int playerIndex, bool isActive)
		{
			DataManager instance = Singleton<DataManager>.Instance;
			_genreTabController.Initialize(playerIndex);
			_connectMatchingController.Initialize();
			_optionSummary.gameObject.SetActive(value: false);
			SetBlur(isActive: false);
			MusicSelectProcess.MusicSelectData music = _musicSelect.GetMusic(0);
			int num = (_musicSelect.IsLevelTab() ? _musicSelect.GetDifficultyByLevel(0) : _musicSelect.GetCurrentDifficulty(playerIndex));
			monitorIndex = playerIndex;
			if (GameManager.MusicTrackNumber == 1)
			{
				num = _musicSelect.GetCurrentDifficulty(playerIndex);
			}
			if (_musicSelect.IsExtraFolder(0) && _musicSelect.IsMusicSeq())
			{
				num = _musicSelect.GetDifficultyByLevel(0);
			}
			Notes notes = music?.ScoreData[num];
			if (music != null)
			{
				if (notes != null)
				{
					_messageMusic = new MessageMusicData(_assetManager.GetJacketTexture2D(music.MusicData.jacketFile), music.MusicData.name.str, music.MusicData.utageKanjiName, music.MusicData.utagePlayStyle, music.MusicData.GetID(), num, notes.musicLevelID, GameManager.GetScoreKind(music.MusicData.name.id), Singleton<DataManager>.Instance.IsLong(music.MusicData.longMusic));
				}
				else
				{
					_messageMusic = new MessageMusicData(null, null, null, UtagePlayStyle.SinglePlayerScore, 0, 0, 0, GameManager.GetScoreKind(music.MusicData.name.id), longMusic: false);
				}
			}
			else
			{
				_messageMusic = null;
			}
			_musicSelect.SendMessage(new Message(ProcessType.CommonProcess, 20002, playerIndex, _messageMusic));
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(playerIndex);
			int[] charaSlot = userData.Detail.CharaSlot;
			List<UserChara> charaList = userData.CharaList;
			InitRivalScore();
			SetActiveRivalData(isActive: false);
			_isGuest = userData.IsGuest();
			for (int i = 0; i < charaSlot.Length; i++)
			{
				if (charaSlot[i] != 0)
				{
					CharaData charaData = instance.GetChara(charaSlot[i]);
					UserChara userChara = charaList.Find((UserChara a) => a.ID == charaData.GetID());
					if (userChara != null)
					{
						MapColorData mapColorData = instance.GetMapColorData(charaData.color.id);
						Color regionColor = new Color32(mapColorData.Color.R, mapColorData.Color.G, mapColorData.Color.B, byte.MaxValue);
						Texture2D characterTexture2D = _assetManager.GetCharacterTexture2D(charaData.imageFile);
						MessageCharactorInfomationData messageCharactorInfomationData = new MessageCharactorInfomationData(i, charaData.genre.id, characterTexture2D, userChara.DisplayLevel, userChara.Awakening, userChara.NextAwakePercent, regionColor, userChara.Reincarnation);
						_musicSelect.SendMessage(new Message(ProcessType.CommonProcess, 20021, playerIndex, messageCharactorInfomationData));
					}
				}
			}
			_buttonController.SetVisible(false, InputManager.ButtonSetting.Button04);
			_buttonController.SetVisible(false, InputManager.ButtonSetting.Button05);
			_buttonController.SetVisible(false, InputManager.ButtonSetting.Button02);
			_buttonController.SetVisible(false, InputManager.ButtonSetting.Button07);
			if (isActive)
			{
				_musicChainList.Initialize();
				_musicChainList.AdvancedInitialize(_musicSelect, _assetManager, playerIndex);
				_normalChainList.Initialize();
				_normalChainList.SetPlayerIndex(playerIndex);
				_normalChainList.AdvancedInitialize(_musicSelect, _assetManager, playerIndex);
				_menuChainList.Initialize();
				_menuChainList.AdvancedInitialize(_musicSelect, _assetManager, playerIndex);
				_menuChainList.HideUnUseCard();
				_genreChainList.Initialize();
				_genreChainList.AdvancedInitialize(_musicSelect, _assetManager, playerIndex);
				_selectorBgController.Play(SelectorBackgroundController.AnimationType.Disabled);
				_selectorBgController.SetActiveIndicator(isActive: false);
				_selectorBgController.SetScrollMessage("");
				_selectorBgController.SetBackgroundColor(num);
				_utageDecoBGController.SetAnim(UtageDecoBG.Anim.Disabled);
				_utageDecoBGController.SetScrollMessage("");
				_utageDecoBGController.SetActiveIndicator(isActive: false);
				_kaleidxScopeDecoBG.PlayAnimation(KaleidxScopeDecoBG.AnimState.Disabled);
				_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.Disabled);
				_festaSelectorController.SetActiveIndicator(isActive: false);
				_festaSelectorController.SetScrollMessage("");
				_festaSelectorController.SetBackgroundColor(num);
				_difficultyContoroller.SetRemasterEnable(enable: false);
				_difficultyContoroller.InitDifficulty((MusicDifficultyID)num);
				if (userData.IsActiveMission())
				{
					_missionWindow = UnityEngine.Object.Instantiate(_missionWindowPrefab, _missionWindowParent.transform);
					_missionWindowUI = _missionWindow.GetComponent<MissionWindowUI>();
					_missionWindowAnim = _missionWindow.GetComponent<Animator>();
					_missionWindowUI.Initialize(playerIndex);
					GameObject gameObject = UnityEngine.Object.Instantiate(_missionWindowOpenButtonPrefab, _missionWindowOpenButtonParent.transform);
					_missionWindowOpenButtonUI = gameObject.GetComponent<MissionWindowOpenButtonUI>();
					_missionWindowOpenButtonUI.Initialize();
					SetMissionWindowAnim("Out");
					_isActiveMission = true;
				}
			}
			_musicSelect.SendMessage(new Message(ProcessType.CommonProcess, 20020, playerIndex, isActive));
			_genreSprite = new Dictionary<int, Sprite>();
			_levelSprite = new Dictionary<int, Sprite>();
			_nameSprite = new Dictionary<int, Sprite>();
			_rankTabSprite = new Dictionary<int, Sprite>();
			_versionSprite = new Dictionary<int, Sprite>();
			_tournamentSprite = new Dictionary<int, Sprite>();
			_optionSprite = new Dictionary<int, Sprite>();
			_otherSprite = _assetManager.GetTabTitleSprite("UI_CLC_TabTitle_Others");
			foreach (object value2 in Enum.GetValues(typeof(Manager.MaiStudio.MusicGenreName.Table)))
			{
				string fileName = instance.GetMusicGenre((int)value2).FileName;
				_genreSprite[(int)value2] = _assetManager.GetTabTitleSprite(fileName);
			}
			foreach (object value3 in Enum.GetValues(typeof(Manager.MaiStudio.MusicLevelName.Table)))
			{
				string fileName2 = instance.GetMusicLevel((int)value3).FileName;
				_levelSprite[(int)value3] = _assetManager.GetTabTitleSprite(fileName2);
			}
			foreach (object value4 in Enum.GetValues(typeof(Manager.MaiStudio.MusicNameSortName.Table)))
			{
				string fileName3 = instance.GetMusicNameSort((int)value4).FileName;
				_nameSprite[(int)value4] = _assetManager.GetTabTitleSprite(fileName3);
			}
			string[] array = new string[14]
			{
				"Common/Sprites/RankImage/UI_TTR_Rank_D", "Common/Sprites/RankImage/UI_TTR_Rank_C", "Common/Sprites/RankImage/UI_TTR_Rank_B", "Common/Sprites/RankImage/UI_TTR_Rank_BB", "Common/Sprites/RankImage/UI_CMN_TabTitle_Rank_BBB", "Common/Sprites/RankImage/UI_CMN_TabTitle_Rank_A", "Common/Sprites/RankImage/UI_CMN_TabTitle_Rank_AA", "Common/Sprites/RankImage/UI_CMN_TabTitle_Rank_AAA", "Common/Sprites/RankImage/UI_CMN_TabTitle_Rank_S", "Common/Sprites/RankImage/UI_CMN_TabTitle_Rank_Sp",
				"Common/Sprites/RankImage/UI_CMN_TabTitle_Rank_SS", "Common/Sprites/RankImage/UI_CMN_TabTitle_Rank_SSp", "Common/Sprites/RankImage/UI_CMN_TabTitle_Rank_SSS", "Common/Sprites/RankImage/UI_CMN_TabTitle_Rank_SSSp"
			};
			foreach (object value5 in Enum.GetValues(typeof(Manager.MaiStudio.MusicClearRankName.Table)))
			{
				_rankTabSprite[(int)value5] = Resources.Load<Sprite>(array[(int)value5]);
			}
			foreach (KeyValuePair<int, MusicVersionData> musicVersion in Singleton<DataManager>.Instance.GetMusicVersions())
			{
				int key = musicVersion.Key;
				string fileName4 = instance.GetMusicVersion(key).FileName;
				_versionSprite[key] = _assetManager.GetTabTitleSprite(fileName4);
			}
			foreach (KeyValuePair<int, ScoreRankingForMusicSeq> scoreRanking in Singleton<ScoreRankingManager>.Instance.ScoreRankings)
			{
				Texture2D scoreRankingTexture2D = _assetManager.GetScoreRankingTexture2D(scoreRanking.Value.Id);
				Sprite value = null;
				if (scoreRankingTexture2D != null)
				{
					value = Sprite.Create(scoreRankingTexture2D, new Rect(0f, 0f, scoreRankingTexture2D.width, scoreRankingTexture2D.height), new Vector2(0.5f, 0.5f));
				}
				_tournamentSprite[scoreRanking.Key] = value;
			}
			for (OptionCategoryID optionCategoryID = OptionCategoryID.SpeedSetting; optionCategoryID < OptionCategoryID.End; optionCategoryID++)
			{
				string filename = optionCategoryID.GetFilename();
				_optionSprite[(int)optionCategoryID] = _assetManager.GetTabTitleSprite(filename);
			}
			_fcapSprite = new Sprite[5];
			_rankSprite = new Sprite[14];
			_compSprite = new Sprite[3];
			for (MusicClearrankID musicClearrankID = MusicClearrankID.Rank_D; musicClearrankID < MusicClearrankID.End; musicClearrankID++)
			{
				_rankSprite[(int)musicClearrankID] = null;
			}
			_fcapSprite[0] = null;
			_fcapSprite[1] = Resources.Load<Sprite>("Process/MusicSelect/Sprites/MusicSelect/Medal/UI_MSS_Allclear_Icon_FC");
			_fcapSprite[2] = Resources.Load<Sprite>("Process/MusicSelect/Sprites/MusicSelect/Medal/UI_MSS_Allclear_Icon_FCp");
			_fcapSprite[3] = Resources.Load<Sprite>("Process/MusicSelect/Sprites/MusicSelect/Medal/UI_MSS_Allclear_Icon_AP");
			_fcapSprite[4] = Resources.Load<Sprite>("Process/MusicSelect/Sprites/MusicSelect/Medal/UI_MSS_Allclear_Icon_APp");
			_rankSprite[8] = Resources.Load<Sprite>("Common/Sprites/RankImage/UI_MSS_Allclear_Icon_S");
			_rankSprite[9] = Resources.Load<Sprite>("Common/Sprites/RankImage/UI_MSS_Allclear_Icon_Sp");
			_rankSprite[10] = Resources.Load<Sprite>("Common/Sprites/RankImage/UI_MSS_Allclear_Icon_SS");
			_rankSprite[11] = Resources.Load<Sprite>("Common/Sprites/RankImage/UI_MSS_Allclear_Icon_SSp");
			_rankSprite[12] = Resources.Load<Sprite>("Common/Sprites/RankImage/UI_MSS_Allclear_Icon_SSS");
			_rankSprite[13] = Resources.Load<Sprite>("Common/Sprites/RankImage/UI_MSS_Allclear_Icon_SSSp");
			_compSprite[0] = null;
			_compSprite[1] = Resources.Load<Sprite>("Process/MusicSelect/Sprites/MusicSelect/Medal/UI_MSS_Allclear_Icon_DX_Silver");
			_compSprite[2] = Resources.Load<Sprite>("Process/MusicSelect/Sprites/MusicSelect/Medal/UI_MSS_Allclear_Icon_DX_Gold");
			_genreChainList.StopAnimatoinAll();
			Singleton<SoundCtrl>.Instance.InitalizeAnalyzer();
			Singleton<SoundCtrl>.Instance.AttachAnalyzerToExPlayer();
			debugKaleidxScopeReSelectionController.SetVisable(visable: false);
			base.Initialize(playerIndex, isActive);
		}

		private void InitRivalScore()
		{
			_rivalDataObject = UnityEngine.Object.Instantiate(_rivalScorePrefab, _rivalScoreInitPos).GetComponent<RivalDataObject>();
			_rivalDataObject.Initialize();
		}

		public void UpdateRivalScore(bool isDifficultySelectSequence = false)
		{
			SetRivalScore(isDifficultySelectSequence);
			UpdateActiveRivalData();
		}

		public void SetRivalScore(bool isDifficultySelectSequence = false)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
			MusicSelectProcess.MusicSelectData music = _musicSelect.GetMusic(0);
			if (music != null)
			{
				int num = (isDifficultySelectSequence ? _musicSelect.GetDifficultySelectIndex(monitorIndex) : (_musicSelect.IsRandomIndex() ? _musicSelect.GetCurrentDifficulty(monitorIndex) : (_musicSelect.IsLevelTab() ? _musicSelect.GetDifficultyByLevel(0) : ((!_musicSelect.IsExtraFolder(0)) ? _musicSelect.GetCurrentDifficulty(monitorIndex) : _musicSelect.GetDifficultyByLevel(0)))));
				if (num == 4 && !_musicSelect.IsRemasterEnable())
				{
					num = 3;
				}
				UserScore userScore = _musicSelect.GetUserScore(monitorIndex, num, music.MusicData.name.id);
				int achivement = -1;
				int dxScore = -1;
				if (userScore != null)
				{
					achivement = (int)userScore.achivement;
					dxScore = (int)userScore.deluxscore;
				}
				UserRivalScoreDataList rivalScoreDataList = userData.CreateUserRivalScoreData(music.MusicData.name.id, num, achivement, dxScore);
				_rivalDataObject.SetRivalScore(ref rivalScoreDataList, _rivalScoreType);
			}
		}

		public void ChangeRivalScoreType()
		{
			if (_rivalDataObject.IsFinishedAnimation("Change") && _rivalDataObject.GetActive())
			{
				switch (_rivalScoreType)
				{
				case RivalDataObject.RivalScoreType.Achivement:
					_rivalScoreType = RivalDataObject.RivalScoreType.DeluxScore;
					break;
				case RivalDataObject.RivalScoreType.DeluxScore:
					_rivalScoreType = RivalDataObject.RivalScoreType.None;
					break;
				default:
					_rivalScoreType = RivalDataObject.RivalScoreType.Achivement;
					break;
				}
				SoundManager.PlaySE(Cue.SE_SYS_FIX, monitorIndex);
				_rivalDataObject.PlayAnimation("Change");
				_rivalDataObject.SetRivalScoreViewType(_rivalScoreType);
			}
		}

		public void UpdateActiveRivalData()
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
			if (!userData.IsEntry || !userData.IsActiveRivalData())
			{
				if (_rivalDataObject.GetActive())
				{
					SetActiveRivalData(isActive: false);
				}
			}
			else
			{
				SetActiveRivalData(IsViewRivalScore());
			}
		}

		public void SetActiveRivalData(bool isActive)
		{
			_rivalDataObject.SetActive(isActive);
		}

		public bool IsViewRivalScore()
		{
			return _musicSelect.IsViewRivalScore(0);
		}

		public void SetData(int playerIndex, IMusicSelectProcess musicSelectProcess, AssetManager manager, MusicDifficultyID difficulty, bool isActive)
		{
			_musicSelect = musicSelectProcess;
			_assetManager = manager;
			_buttonController.Initialize(playerIndex, isActive);
			_infoButtonController.InitializeForInfo(playerIndex, isActive);
			if (isActive)
			{
				_extraInfo = UnityEngine.Object.Instantiate(_extraInfoObj, _extraInfoParent).GetComponent<ExtraInfoController>();
				_extraInfo.Initialize(isActive: false);
				_selectorBgController = UnityEngine.Object.Instantiate(_originalSelectorBackgroundObject, _selectorBackgroundObjectTargetParent).GetComponent<SelectorBackgroundController>();
				_utageDecoBGController = UnityEngine.Object.Instantiate(_originalUtageDecoBGObj, _selectorBackgroundObjectTargetParent).GetComponent<UtageDecoBG>();
				_utageDecoBGController.gameObject.SetActive(value: false);
				_difficultyContoroller.Initialize(playerIndex, kaleidoScope: false);
				_genreSelectorBgController = UnityEngine.Object.Instantiate(_categorySelectorBackgroundObject, _selectorBackgroundObjectTargetParent).GetComponent<GenreBackgroundController>();
				_genreSelectorBgController.gameObject.SetActive(value: false);
				_challengeDecoBGController = UnityEngine.Object.Instantiate(_originalChallengeDecoBGObj, _testChallengeDecoBGTargetParent).GetComponent<ChallengeDecoBG>();
				_challengeDecoBGController.gameObject.SetActive(value: false);
				_challengeBGController = UnityEngine.Object.Instantiate(_originalChallengeBGObj, _testChallengeBGTargetParent).GetComponent<ChallengeBG>();
				_challengeBGController.gameObject.SetActive(value: false);
				_utageBG = UnityEngine.Object.Instantiate(_originalUtageBGObj, _testChallengeBGTargetParent);
				_utageBG.SetActive(value: false);
				_courseBg = UnityEngine.Object.Instantiate(_originalCourseBGObj, _courseBGParent).GetComponent<CourseBGController>();
				_courseInfo = UnityEngine.Object.Instantiate(_originalCourseInfoObj, _courseInfoParent).GetComponent<DaniDataInfo>();
				_courseTransition = UnityEngine.Object.Instantiate(_originalCourseTransitionObj, _courseTransitionParent).GetComponent<CourseTransition>();
				_courseBg.gameObject.SetActive(value: false);
				_courseInfo.gameObject.SetActive(value: false);
				_courseTransition.gameObject.SetActive(value: false);
				_kaleidxScopeMessageInfoController = UnityEngine.Object.Instantiate(_kaleidxScopeMessageInfoPrefab, _kaleidxScopeMessageInfoParent).GetComponent<KaleidxScopeMessageInfoController>();
				_longMusicCautionController = UnityEngine.Object.Instantiate(_longMusicCautionPrefab, _longMusicCautionParent).GetComponent<LongMusicCautionController>();
				_longMusicCautionController.Initialize();
				_longMusicCautionController.SetVisable(visable: false);
				_kaleidxScopeDecoBG = UnityEngine.Object.Instantiate(kaleidxScopeDecoBgObj, _kaleidxScopeDecoBGParent).GetComponent<KaleidxScopeDecoBG>();
				_kaleidxScopeDecoBG.gameObject.SetActive(value: false);
				_festaSelectorController = UnityEngine.Object.Instantiate(festaDecoBgObj, _festaDecoBGParent).GetComponent<FestaSelectorController>();
				_festaSelectorController.gameObject.SetActive(value: false);
				_seasonPointRankingInfo = UnityEngine.Object.Instantiate(_originalSeasonRankingObj, _seasonRankingParent).GetComponent<SeasonPointRankingInfoObject>();
				_festaInfoController = UnityEngine.Object.Instantiate(_originalFestaInfoObj, _festaInfoParent).GetComponent<FestaInfoController>();
				if (Singleton<FestaManager>.Instance.isOpenFesta && Singleton<FestaManager>.Instance.CanAttendFesta(playerIndex))
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(playerIndex);
					Manager.MaiStudio.FestaSideData festaSide = Singleton<DataManager>.Instance.GetFestaSide(userData.userFestaData.festaSideId);
					_festaInfoController.SetDate(Singleton<FestaManager>.Instance.openFestaData.openEventId.id);
					_festaInfoController.SetFestaColor(Utility.ConvertColor(festaSide.color));
					_festaInfoController.SetFestaSideName(festaSide.name.str);
				}
				_festaInfoController.SetVisable(visable: false);
				_seasonPointRankingInfo.gameObject.SetActive(value: false);
				_trialInfo = UnityEngine.Object.Instantiate(_originalTrialInfoObj, _trialInfoParent).GetComponent<TrialInfo>();
				_trialInfo.Initialize();
				_passTicketStatus = UnityEngine.Object.Instantiate(_passTicketStatusObj, _passTicketStatusParent).GetComponent<PassTicketStatus>();
				_passTicketStatus.Initialize();
				_utageCommentController = UnityEngine.Object.Instantiate(_utageCommentObj, _utageCommentParent).GetComponent<UtageCommentController>();
				_utageCommentController.gameObject.SetActive(value: false);
				_utageFixedOptionController = UnityEngine.Object.Instantiate(_utageFixedOptionObj, _utageFixedOptionParent).GetComponent<UtageFixedOptionController>();
				_utageFixedOptionController.gameObject.SetActive(value: false);
				_musicPlayStatusController = UnityEngine.Object.Instantiate(_originalMusicPlayStatusObj, _musicPlayStatusTargetParent).GetComponent<MusicPlayStatusController>();
				_musicPlayStatusController.Initialize(_musicSelect, playerIndex);
				_musicPlayStatusController.SetActive(active: false);
				_achievementRateController = UnityEngine.Object.Instantiate(_originalAchievementRateObj, _achievementRateTargetParent).GetComponent<AchievementRateController>();
				_achievementRateController.Initialize(_musicSelect, playerIndex);
				_achievementRateController.SetActive(active: false);
			}
			else
			{
				_trial2pInfo = UnityEngine.Object.Instantiate(_originalTrial2pInfoObj, _trialInfoParent).GetComponent<Trial2pInfo>();
				_trial2pInfo.Initialize();
			}
			if (IsActive())
			{
				MechaManager.LedIf[playerIndex].ButtonLedReset();
			}
			if (GameManager.IsFreedomMode)
			{
				_freedomModeTimeUpAnimator = UnityEngine.Object.Instantiate(_originalFreedomModeTimeUp, Main.transform).GetComponent<Animator>();
				_freedomModeTimeUpAnimator.gameObject.SetActive(value: false);
			}
		}

		public void Play()
		{
			if (isPlayerActive)
			{
				StartCoroutine(PlayCoroutine());
			}
		}

		private IEnumerator PlayCoroutine()
		{
			if (GameManager.IsCourseMode)
			{
				_buttonController.SetVisibleImmediate(false, 2, 5, 3);
				_selectorBgController.gameObject.SetActive(value: true);
				_selectorBgController.Play(SelectorBackgroundController.AnimationType.In);
				_utageDecoBGController.gameObject.SetActive(value: false);
				_difficultyContoroller.gameObject.SetActive(value: false);
			}
			else if (GameManager.IsKaleidxScopeMode)
			{
				_buttonController.SetVisibleImmediate(false, 2, 5, 3);
				_selectorBgController.gameObject.SetActive(value: false);
				_utageDecoBGController.gameObject.SetActive(value: false);
				_difficultyContoroller.gameObject.SetActive(value: false);
				_kaleidxScopeDecoBG.gameObject.SetActive(value: true);
				_kaleidxScopeDecoBG.PlayAnimation(KaleidxScopeDecoBG.AnimState.In);
			}
			else if (GameManager.MusicTrackNumber == 1)
			{
				_buttonController.SetVisibleImmediate(false, 2, 5, 3, 4);
				_genreSelectorBgController.AnimPlay(GenreBackgroundController.AnimationType.In);
				_genreSelectorBgController.AnimPlay(GenreBackgroundController.AnimationType.Loop);
				_genreSelectorBgController.SetSampleImage(_musicSelect.GetGenreTextureList());
				_selectorBgController.gameObject.SetActive(!Singleton<FestaManager>.Instance.IsFestaAppearance());
				_festaSelectorController.gameObject.SetActive(Singleton<FestaManager>.Instance.IsFestaAppearance());
			}
			else
			{
				if (_musicSelect.IsConnectionFolder())
				{
					_buttonController.SetVisibleImmediate(false, 2, 5);
				}
				else
				{
					_buttonController.SetVisibleImmediate(false, 2, 5, 3, 4);
				}
				if (_musicSelect.IsUtageMusicFolder())
				{
					_difficultyContoroller.DifficultyBaseIn();
					_difficultyContoroller.DifficultyBaseOut();
				}
				_selectorBgController.gameObject.SetActive(!Singleton<FestaManager>.Instance.IsFestaAppearance());
				_selectorBgController.Play(SelectorBackgroundController.AnimationType.In);
				_festaSelectorController.gameObject.SetActive(Singleton<FestaManager>.Instance.IsFestaAppearance());
				_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.In);
			}
			yield return new WaitForSeconds(0.5f);
			if (GameManager.IsCourseMode)
			{
				_buttonController.SetVisible(true, 3);
				_buttonController.SetVisible(false, 4);
				SetVisibleOptionSummary(isVisible: false);
			}
			else if (GameManager.IsKaleidxScopeMode)
			{
				_buttonController.SetVisible(false, 4);
				_kaleidxScopeDecoBG.SetActiveIndicator(isActive: false);
				SetVisibleOptionSummary(isVisible: false);
			}
			else if (GameManager.MusicTrackNumber == 1)
			{
				_buttonController.SetVisible(true, 3);
				_buttonController.SetVisible(false, 4);
				SetVisibleOptionSummary(isVisible: false);
				_musicChainList.gameObject.SetActive(value: false);
				_normalChainList.gameObject.SetActive(value: false);
				_menuChainList.gameObject.SetActive(value: false);
				_genreChainList.gameObject.SetActive(value: true);
				_genreChainList.DeployGenreList();
				_genreChainList.Play();
				SetSideMessage(CommonMessageID.Scroll_Category_Select.GetName());
				_buttonController.ChangeButtonImage(InputManager.ButtonSetting.Button04, 5);
				_difficultyContoroller.gameObject.SetActive(value: true);
				_difficultyContoroller.DifficultyBaseIn();
				_difficultyContoroller.SetRemasterEnable(enable: true);
				_difficultyContoroller.SetDifficulty((MusicDifficultyID)_musicSelect.GetCurrentDifficulty(monitorIndex));
				_selectorBgController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : _musicSelect.GetCurrentDifficulty(monitorIndex));
				_festaSelectorController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : _musicSelect.GetCurrentDifficulty(monitorIndex));
				_genreSelectorBgController.MoveIndicator(_musicSelect.CurrentCategorySelect);
				_longMusicCautionController.SetVisable(visable: false);
				int num = _musicSelect.GenreSelectDataList[base.MonitorIndex].Count;
				if (!GameManager.IsFreedomMode)
				{
					num--;
				}
				if (_musicSelect.CurrentCategorySelect != num - 1)
				{
					_buttonController.SetVisible(true, 2);
				}
				if (_musicSelect.CurrentCategorySelect != 0)
				{
					_buttonController.SetVisible(true, 5);
				}
				_genreSelectorBgController.InitIndicator(num);
				_genreSelectorBgController.MoveIndicator(_musicSelect.CurrentCategorySelect);
			}
			else
			{
				_musicChainList.gameObject.SetActive(value: true);
				_normalChainList.gameObject.SetActive(value: false);
				_menuChainList.gameObject.SetActive(value: false);
				_genreChainList.gameObject.SetActive(value: false);
				_musicChainList.DeployMusicList();
				_musicChainList.Play();
				SetSideMessage(CommonMessageID.Scroll_Music_Select.GetName());
				int num2 = (_musicSelect.IsLevelTab() ? _musicSelect.GetDifficultyByLevel(0) : _musicSelect.GetCurrentDifficulty(monitorIndex));
				if (_musicSelect.IsExtraFolder(0))
				{
					num2 = _musicSelect.GetDifficultyByLevel(0);
				}
				if (_musicSelect.IsConnectionFolder())
				{
					_buttonController.SetVisibleImmediate(true, 2, 5);
				}
				else if (!_musicSelect.CanPlayMusic())
				{
					_longMusicCautionController.SetVisable(visable: false);
					_buttonController.SetVisibleImmediate(true, 2, 5, 4);
				}
				else
				{
					MusicSelectProcess.MusicSelectData music = _musicSelect.GetMusic(0);
					if (Singleton<DataManager>.Instance.IsLong(music.MusicData.longMusic) && !GameManager.IsKaleidxScopeMode)
					{
						_longMusicCautionController.SetVisable(visable: true);
						_longMusicCautionController.PlayAnimation(LongMusicCautionController.AnimState.In);
					}
					else
					{
						_longMusicCautionController.SetVisable(visable: false);
					}
					_buttonController.SetVisibleImmediate(true, 2, 5, 3, 4);
				}
				_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
				if (_musicSelect.IsExtraFolder(0) || _musicSelect.IsRandomIndex())
				{
					if (!_musicSelect.IsUtageMusicFolder())
					{
						_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num2, isButtonChange: false);
					}
				}
				else
				{
					DifficultyButtonCheck();
					_difficultyContoroller.ForcedSetDifficulty((MusicDifficultyID)num2);
				}
				_selectorBgController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num2);
				_festaSelectorController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num2);
				List<TabDataBase> list = new List<TabDataBase>();
				foreach (MusicSelectProcess.GenreSelectData item in _musicSelect.GenreSelectDataList[monitorIndex])
				{
					Sprite tabSprite = GetTabSprite(item);
					string tabString = getTabString(item);
					Color tabColor = getTabColor(item);
					list.Add(new TabDataBase(tabColor, tabSprite, tabString));
				}
				SetCompIconSprite();
				_genreTabController.SortType2Genre(list, 0);
				_genreTabController.Change(_musicSelect.CurrentCategorySelect);
				int currentListIndex = _musicSelect.GetCurrentListIndex(monitorIndex);
				int currentCategoryMax = _musicSelect.GetCurrentCategoryMax(monitorIndex);
				_selectorBgController.SetActiveIndicator(isActive: true);
				_selectorBgController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_selectorBgController.UpdateIndicator(currentListIndex);
				_festaSelectorController.SetActiveIndicator(isActive: true);
				_festaSelectorController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_festaSelectorController.UpdateIndicator(currentListIndex);
				_utageDecoBGController.SetActiveIndicator(isActive: true);
				_utageDecoBGController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_utageDecoBGController.UpdateIndicator(currentListIndex);
				CheckFriendPointRankingView();
				CheckFestaInfoView();
				CheckPassTicketStatusView();
				CheckDifficultyBaseView();
				_musicPlayStatusController.SetActive(active: true);
				_musicPlayStatusController.SetType(_musicSelect.GetPlayStatus());
				_musicPlayStatusController.SetData(forceSet: true);
			}
			_isStartPlay = true;
		}

		public Sprite GetTabSprite(MusicSelectProcess.GenreSelectData data)
		{
			Sprite sprite = null;
			if (data.isExtra)
			{
				if (data.isTournament)
				{
					int key = data.categoryID - 10000;
					if (_tournamentSprite.ContainsKey(key))
					{
						sprite = _tournamentSprite[key];
					}
				}
				else if (_genreSprite.ContainsKey(data.categoryID))
				{
					sprite = _genreSprite[data.categoryID];
				}
			}
			else
			{
				switch (_musicSelect.CategorySortSetting)
				{
				case SortTabID.Genre:
					if (_genreSprite.ContainsKey(data.categoryID))
					{
						sprite = _genreSprite[data.categoryID];
					}
					break;
				case SortTabID.All:
					sprite = _genreSprite[199];
					break;
				case SortTabID.Version:
					if (_versionSprite.ContainsKey(data.categoryID))
					{
						sprite = _versionSprite[data.categoryID];
					}
					break;
				case SortTabID.Level:
					if (_levelSprite.ContainsKey(data.categoryID))
					{
						sprite = _levelSprite[data.categoryID];
					}
					break;
				case SortTabID.Name:
					if (_nameSprite.ContainsKey(data.categoryID))
					{
						sprite = _nameSprite[data.categoryID];
					}
					break;
				case SortTabID.Rank:
					if (_rankTabSprite.ContainsKey(data.categoryID))
					{
						sprite = _rankTabSprite[data.categoryID];
					}
					break;
				}
			}
			if (sprite == null)
			{
				sprite = _otherSprite;
			}
			return sprite;
		}

		public string getTabString(MusicSelectProcess.GenreSelectData data)
		{
			string result = "";
			if (data.isExtra)
			{
				if (data.isTournament)
				{
					int rankingID = data.categoryID - 10000;
					result = Singleton<ScoreRankingManager>.Instance.getSrDataForMS(rankingID).GenreName;
				}
				else
				{
					result = Singleton<DataManager>.Instance.GetMusicGenre(data.categoryID).genreNameTwoLine;
				}
			}
			else
			{
				switch (_musicSelect.CategorySortSetting)
				{
				case SortTabID.Genre:
					result = Singleton<DataManager>.Instance.GetMusicGenre(data.categoryID).genreNameTwoLine;
					break;
				case SortTabID.All:
					result = Singleton<DataManager>.Instance.GetMusicGenre(199).genreNameTwoLine;
					break;
				case SortTabID.Version:
					result = Singleton<DataManager>.Instance.GetMusicVersion(data.categoryID).genreNameTwoLine;
					break;
				case SortTabID.Level:
					result = Singleton<DataManager>.Instance.GetMusicLevel(data.categoryID).genreNameTwoLine;
					break;
				case SortTabID.Name:
					result = Singleton<DataManager>.Instance.GetMusicNameSort(data.categoryID).genreNameTwoLine;
					break;
				case SortTabID.Rank:
					result = ((data.categoryID != 4) ? ((data.categoryID != 7) ? ((data.categoryID != 9) ? ((data.categoryID != 11) ? ((data.categoryID != 13) ? Singleton<DataManager>.Instance.GetMusicClearRank(data.categoryID).genreNameTwoLine : "SSS+") : "SS+") : "S+") : "A～AAA") : "～BBB");
					break;
				}
			}
			if (_tabLogCount < 20)
			{
				_tabLogCount++;
				UnityEngine.Debug.Log("[SDGBDEBUG] getTabString log loaded=" + Singleton<DataManager>.Instance.IsLoaded() + " sort=" + _musicSelect.CategorySortSetting + " id=" + data.categoryID + " result=[" + result + "]");
			}
			return result;
		}

		public Color getTabColor(MusicSelectProcess.GenreSelectData data)
		{
			Color result = Color.red;
			if (data.isExtra)
			{
				if (data.isTournament)
				{
					int rankingID = data.categoryID - 10000;
					result = Utility.ConvertColor(Singleton<ScoreRankingManager>.Instance.getSrDataForMS(rankingID).GenreColor);
				}
				else
				{
					result = Utility.ConvertColor(Singleton<DataManager>.Instance.GetMusicGenre(data.categoryID).Color);
				}
			}
			else
			{
				switch (_musicSelect.CategorySortSetting)
				{
				case SortTabID.Genre:
					result = Utility.ConvertColor(Singleton<DataManager>.Instance.GetMusicGenre(data.categoryID).Color);
					break;
				case SortTabID.All:
					result = Utility.ConvertColor(Singleton<DataManager>.Instance.GetMusicGenre(199).Color);
					break;
				case SortTabID.Version:
					result = Utility.ConvertColor(Singleton<DataManager>.Instance.GetMusicVersion(data.categoryID).Color);
					break;
				case SortTabID.Level:
					result = Utility.ConvertColor(Singleton<DataManager>.Instance.GetMusicLevel(data.categoryID).Color);
					break;
				case SortTabID.Name:
					result = Utility.ConvertColor(Singleton<DataManager>.Instance.GetMusicNameSort(data.categoryID).Color);
					break;
				case SortTabID.Rank:
					result = Utility.ConvertColor(Singleton<DataManager>.Instance.GetMusicClearRank(data.categoryID).Color);
					break;
				}
			}
			return result;
		}

		public Sprite[] GetCompIconSprite(MusicClearrankID rank, FcapIconEnum fcap)
		{
			Sprite[] obj = new Sprite[3]
			{
				_rankSprite[(int)rank],
				_fcapSprite[(int)fcap],
				null
			};
			int num = 0;
			if (rank >= MusicClearrankID.Rank_S && fcap >= FcapIconEnum.Fc)
			{
				num++;
			}
			if (rank >= MusicClearrankID.Rank_SSS && fcap >= FcapIconEnum.Ap)
			{
				num++;
			}
			obj[2] = _compSprite[num];
			return obj;
		}

		public void SetCompIconSprite()
		{
			if (!isPlayerActive)
			{
				return;
			}
			MusicSelectProcess.GenreSelectData genreSelectData = _musicSelect.GetGenreSelectData(monitorIndex, 0);
			if (genreSelectData == null)
			{
				return;
			}
			MusicClearrankID rank = MusicClearrankID.Rank_D;
			FcapIconEnum fcapIconEnum = FcapIconEnum.None;
			fcapIconEnum = ((genreSelectData.totalMusicNum == genreSelectData.appNum) ? FcapIconEnum.App : ((genreSelectData.totalMusicNum == genreSelectData.apNum) ? FcapIconEnum.Ap : ((genreSelectData.totalMusicNum == genreSelectData.fcpNum) ? FcapIconEnum.Fcp : ((genreSelectData.totalMusicNum == genreSelectData.fcNum) ? FcapIconEnum.Fc : FcapIconEnum.None))));
			for (int num = 13; num >= 0; num--)
			{
				if (genreSelectData.totalMusicNum == genreSelectData.GetOverRankNum((MusicClearrankID)num))
				{
					rank = (MusicClearrankID)num;
					break;
				}
			}
			Sprite[] compIconSprite = GetCompIconSprite(rank, fcapIconEnum);
			if (genreSelectData.isExtra)
			{
				_genreTabController.SetLeftIcon(null);
				_genreTabController.SetRightIcon(null);
			}
			else
			{
				_genreTabController.SetLeftIcon(compIconSprite[0]);
				_genreTabController.SetRightIcon(compIconSprite[1]);
			}
		}

		public void SetPlayStatusData()
		{
			if (_musicPlayStatusController != null)
			{
				_musicPlayStatusController.SetData();
			}
		}

		public override void Release()
		{
			base.Release();
		}

		protected override void SetVisible(bool isVisible)
		{
			_buttonController.gameObject.SetActive(isVisible);
			_difficultyContoroller.gameObject.SetActive(isVisible);
		}

		public override void ViewUpdate()
		{
			_difficultyContoroller.ViewUpdate();
			_buttonController.ViewUpdate();
			_infoButtonController.ViewUpdate();
			_genreTabController.UpdateButtonAnimation();
			_selectorBgController?.UpdateScroll();
			_festaSelectorController?.UpdateScroll();
			_utageDecoBGController?.UpdateScroll();
			_genreSelectorBgController?.UpdateScroll();
			_kaleidxScopeDecoBG?.UpdateScroll();
			_musicChainList.ViewUpdate();
			_normalChainList.ViewUpdate();
			_menuChainList.ViewUpdate();
			_genreChainList.ViewUpdate();
			_connectMatchingController?.UpdateTIme();
			_utageCommentController?.ViewUpdate();
			SetUtageEqualizer();
		}

		public void AnimationUpdate(float progress)
		{
		}

		private void SetUpperMusicInfo(MusicSelectProcess.MusicSelectData musicData, Notes notes, int difficulty)
		{
		}

		private void SetUpperMusicInfo(Notes notes, MusicDifficultyID difficulty)
		{
		}

		public void SetGhostData(int diff, bool playable)
		{
			if (!isPlayerActive)
			{
				return;
			}
			if (monitorIndex < GameManager.SelectGhostID.Length)
			{
				GhostManager.GhostTarget ghostTarget = _musicSelect.GetCombineMusic(0).musicSelectData[(int)_musicSelect.ScoreType].GhostTarget;
				int difficulty = _musicSelect.GetCombineMusic(0).musicSelectData[(int)_musicSelect.ScoreType].Difficulty;
				bool flag = playable || diff <= 2 || diff <= difficulty;
				UserGhost ghostToEnum = Singleton<GhostManager>.Instance.GetGhostToEnum(ghostTarget);
				long ghostPlayTime = ghostToEnum?.UnixTime ?? 0;
				MessageUserInformationData messageUserInformationData = null;
				if (ghostToEnum != null && ghostToEnum.Type == UserGhost.GhostType.Player)
				{
					messageUserInformationData = new MessageUserInformationData(2, _assetManager, new UserDetail
					{
						UserName = ghostToEnum.Name,
						EquipIconID = ghostToEnum.IconId,
						EquipPlateID = ghostToEnum.PlateId,
						EquipTitleID = ghostToEnum.TitleId,
						Rating = (uint)ghostToEnum.Rate,
						ClassRank = (uint)UserUdemae.GetRateToUdemaeID(ghostToEnum.ClassValue),
						CourseRank = ghostToEnum.CourseRank
					}, OptionDisprateID.AllDisp, isSubMonitor: false);
				}
				else if (ghostToEnum != null && ghostToEnum.Type == UserGhost.GhostType.MapNpc)
				{
					messageUserInformationData = new MessageUserInformationData(_assetManager, new UserGhost
					{
						Name = ghostToEnum.Name,
						IconId = ghostToEnum.IconId,
						PlateId = ghostToEnum.PlateId,
						TitleId = ghostToEnum.TitleId,
						Rate = ghostToEnum.Rate,
						ClassValue = ghostToEnum.ClassValue,
						ClassRank = (uint)UserUdemae.GetRateToUdemaeID(ghostToEnum.ClassValue),
						CourseRank = ghostToEnum.CourseRank
					});
				}
				else if ((ghostToEnum != null && ghostToEnum.Type == UserGhost.GhostType.Boss) || (ghostToEnum != null && ghostToEnum.Type == UserGhost.GhostType.Relief))
				{
					messageUserInformationData = new MessageUserInformationData(_assetManager, new UserDetail
					{
						UserName = ghostToEnum.Name,
						EquipIconID = ghostToEnum.IconId,
						EquipPlateID = ghostToEnum.PlateId,
						EquipTitleID = ghostToEnum.TitleId,
						Rating = (uint)ghostToEnum.Rate,
						ClassRank = (uint)UserUdemae.GetRateToUdemaeID(ghostToEnum.ClassValue),
						CourseRank = ghostToEnum.CourseRank
					});
				}
				for (int i = 0; i < 2; i++)
				{
					if (messageUserInformationData != null)
					{
						bool isBoss = false;
						bool flag2 = false;
						switch (ghostToEnum?.Type)
						{
						case UserGhost.GhostType.MapNpc:
						case UserGhost.GhostType.Player:
							_extraInfo.GhostObj[i].SetUserData(messageUserInformationData);
							_extraInfo.GhostObj[i].SetAchievementRate((uint)ghostToEnum.Achievement);
							_extraInfo.GhostObj[i].gameObject.SetActive(value: true);
							_extraInfo.BossObj[i].gameObject.SetActive(value: false);
							isBoss = false;
							break;
						case UserGhost.GhostType.Relief:
							_extraInfo.GhostObj[i].SetUserData(messageUserInformationData);
							_extraInfo.GhostObj[i].SetAchievementRate((uint)ghostToEnum.Achievement);
							_extraInfo.GhostObj[i].gameObject.SetActive(value: true);
							_extraInfo.BossObj[i].gameObject.SetActive(value: false);
							flag2 = true;
							break;
						case UserGhost.GhostType.Boss:
							_extraInfo.BossObj[i].SetUserData(messageUserInformationData);
							_extraInfo.BossObj[i].SetAchievementRate((uint)ghostToEnum.Achievement);
							_extraInfo.GhostObj[i].gameObject.SetActive(value: false);
							_extraInfo.BossObj[i].gameObject.SetActive(value: true);
							isBoss = true;
							break;
						}
						UdemaeID classID = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).RatingList.Udemae.ClassID;
						UdemaeID rateToUdemaeID = UserUdemae.GetRateToUdemaeID(ghostToEnum.ClassValue);
						bool flag3 = UserUdemae.IsBossSpecial(rateToUdemaeID - 1);
						bool isLegend = false;
						if (flag3)
						{
							isLegend = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).RatingList.Udemae.ClassPoint >= classID.GetBorder() && classID == rateToUdemaeID - 1;
						}
						_extraInfo.SetGhostActive(difficulty <= diff && flag, isBoss, flag3, flag2, isLegend);
						if (!flag2)
						{
							_extraInfo.setGhostPlayTime(ghostPlayTime);
						}
					}
					else
					{
						_extraInfo.SetAllHide();
					}
				}
			}
			else
			{
				for (int j = 0; j < 2; j++)
				{
					_extraInfo.SetAllHide();
				}
			}
		}

		public void ActiveGhostData(bool isActive)
		{
			if (isPlayerActive)
			{
				_extraInfo.gameObject.SetActive(isActive);
			}
		}

		public void ExtraInfoReset()
		{
			if (isPlayerActive)
			{
				_extraInfo.SetAllHide();
			}
		}

		public void SetChallengeData(ExtraInfoController.EnumChallengeInfoSeq seq, int life, int diff, int day, bool info)
		{
			if (isPlayerActive)
			{
				_extraInfo.gameObject.SetActive(value: true);
				_extraInfo.SetChallengeView(seq);
				if (life > 0)
				{
					_extraInfo.SetChallengeParam(life, diff, day, info);
				}
			}
		}

		public void CheckGhostJump()
		{
			if (isPlayerActive)
			{
				bool isActive = _musicSelect.GetCombineMusic(0).IsJumpGhostBattle(diff: _musicSelect.GetDifficulty(monitorIndex), scoreType: _musicSelect.ScoreType);
				bool isReturn = _musicSelect.IsGhostFolder(0);
				_extraInfo.SetGhostJump(isActive, isReturn);
			}
		}

		public void SetTargetRate(uint rate)
		{
			if (isPlayerActive)
			{
				_achievementRateController.SetTargetRate(rate);
			}
		}

		public void SetTargetRateActive(bool active)
		{
			if (isPlayerActive)
			{
				_achievementRateController.SetActive(active);
			}
		}

		private void CheckFriendPointRankingView()
		{
			if (isPlayerActive)
			{
				bool flag = Singleton<FriendSeasonRankingManager>.Instance.IsOpenFriendEvent();
				if (_musicSelect.IsGhostFolder(0) && !_isGuest && flag)
				{
					_seasonPointRankingInfo.gameObject.SetActive(value: true);
					_seasonPointRankingInfo.FadeIn();
				}
				else
				{
					_seasonPointRankingInfo.FadeOut();
				}
			}
		}

		private void FadeOutFriendPointRankingView()
		{
			if (isPlayerActive)
			{
				_seasonPointRankingInfo.FadeOut();
			}
		}

		private void CheckFestaInfoView()
		{
			if (isPlayerActive && Singleton<FestaManager>.Instance.isOpenFesta && Singleton<FestaManager>.Instance.CanAttendFesta(monitorIndex))
			{
				bool flag = Singleton<FriendSeasonRankingManager>.Instance.IsOpenFriendEvent();
				bool flag2 = _musicSelect.IsGhostFolder(0) && !_isGuest && flag;
				if (flag2 && _festaInfoController.nowState != FestaInfoController.AnimState.Out)
				{
					_festaInfoController.PlayAnimation(FestaInfoController.AnimState.Out);
				}
				else if (!flag2 && _festaInfoController.nowState != 0)
				{
					_festaInfoController.SetVisable(visable: true);
					_festaInfoController.PlayAnimation(FestaInfoController.AnimState.In);
				}
			}
		}

		private void FadeOutFestaInfoView()
		{
			if (isPlayerActive && _festaInfoController.nowState != FestaInfoController.AnimState.Out)
			{
				_festaInfoController.PlayAnimation(FestaInfoController.AnimState.Out);
			}
		}

		private void CheckPassTicketStatusView()
		{
			if (isPlayerActive)
			{
				if (GameManager.IsEventMode || GameManager.IsFreedomMode || _isGuest || _musicSelect.IsGhostFolder(0) || _musicSelect.IsChallengeFolder(0) || _musicSelect.IsUtageMusicFolder())
				{
					_passTicketStatus.FadeOut();
					return;
				}
				_passTicketStatus.gameObject.SetActive(value: true);
				_passTicketStatus.FadeIn();
			}
		}

		private void CheckDifficultyBaseView()
		{
			if (isPlayerActive)
			{
				if (_musicSelect.IsUtageMusicFolder())
				{
					_difficultyContoroller.DifficultyBaseOut();
				}
				else
				{
					_difficultyContoroller.DifficultyBaseIn();
				}
			}
		}

		public void ShowUtageCommentView()
		{
			if (isPlayerActive && !_utageCommentController.gameObject.activeSelf)
			{
				_utageCommentController.gameObject.SetActive(value: true);
			}
		}

		public void HideUtageCommentView()
		{
			if (isPlayerActive && _utageCommentController.gameObject.activeSelf)
			{
				_utageCommentController.gameObject.SetActive(value: false);
			}
		}

		private void SetUtageCommentText(string text)
		{
			if (isPlayerActive)
			{
				_utageCommentController.SetText(text);
			}
		}

		public void ResetUtageCommentPosition()
		{
			if (isPlayerActive)
			{
				_utageCommentController.ResetPosition();
			}
		}

		public void ShowUtageFixedOption(ReadOnlyCollection<FixedOption> fixedOptions)
		{
			if (!isPlayerActive)
			{
				return;
			}
			bool flag = false;
			foreach (FixedOption fixedOption in fixedOptions)
			{
				if (fixedOption._fixedOptionName != "None")
				{
					flag = true;
					break;
				}
			}
			if (flag && !_utageFixedOptionController.gameObject.activeSelf)
			{
				_utageFixedOptionController.gameObject.SetActive(value: true);
			}
		}

		public void HideUtageFixedOption()
		{
			if (isPlayerActive && _utageFixedOptionController.gameObject.activeSelf)
			{
				_utageFixedOptionController.gameObject.SetActive(value: false);
			}
		}

		private void SetUtageFixedOption(ReadOnlyCollection<FixedOption> fixedOptions)
		{
			if (isPlayerActive)
			{
				_utageFixedOptionController.SetData(fixedOptions);
			}
		}

		public KaleidxScopeMessageInfoController GetKaleidxScopeMessageInfoController()
		{
			return _kaleidxScopeMessageInfoController;
		}

		private void FadeOutPassTicketStatusView()
		{
			if (isPlayerActive)
			{
				_passTicketStatus.FadeOut();
			}
		}

		public void FadeInTrialInfoView()
		{
			if (isPlayerActive)
			{
				_trialInfo.FadeIn();
			}
		}

		public void FadeOutTrialInfoView()
		{
			if (isPlayerActive)
			{
				_trialInfo.FadeOut();
			}
		}

		public void SetGhostJumpHide()
		{
			if (isPlayerActive)
			{
				_extraInfo.SetGhostJump(isActive: false, isReturn: false);
			}
		}

		public void SetChallengeMusicData()
		{
			if (!isPlayerActive)
			{
				return;
			}
			MusicSelectProcess.CombineMusicSelectData combineMusic = _musicSelect.GetCombineMusic(0);
			MusicSelectProcess.MusicSelectDetailData msDetailData = combineMusic.msDetailData;
			if (_musicSelect.IsChallengeFolder(0))
			{
				if (Singleton<NotesListManager>.Instance.GetNotesList()[combineMusic.GetID(_musicSelect.ScoreType)].ChallengeDetail[base.MonitorIndex].isEnable)
				{
					SetChallengeData(ExtraInfoController.EnumChallengeInfoSeq.Music, msDetailData.startLife, msDetailData.challengeUnlockDiff, msDetailData.nextRelaxDay, msDetailData.infoEnable);
				}
				else
				{
					_extraInfo.SetAllHide();
				}
				_challengeDecoBGController.gameObject.SetActive(value: true);
				_challengeDecoBGController.SetAnim(ChallengeDecoBG.Anim.Loop);
				_challengeBGController.gameObject.SetActive(value: true);
				_challengeBGController.SetAnim(ChallengeBG.Anim.Loop);
			}
			else
			{
				_extraInfo.SetAllHide();
				_challengeDecoBGController.gameObject.SetActive(value: false);
				_challengeBGController.gameObject.SetActive(value: false);
			}
		}

		public void ActiveScoreAttackRule(bool isActive)
		{
			if (isPlayerActive)
			{
				_extraInfo.SetScoreAttackRuleInfo(isActive);
			}
		}

		public void SetChallengeBGDiffSeq()
		{
			if (isPlayerActive && _musicSelect.IsChallengeFolder(0))
			{
				_challengeDecoBGController.gameObject.SetActive(value: true);
				_challengeDecoBGController.SetAnim(ChallengeDecoBG.Anim.DiffIn);
			}
		}

		public void SetChallengeBGGameStart()
		{
			if (isPlayerActive && _musicSelect.IsChallengeFolder(0))
			{
				_challengeDecoBGController.gameObject.SetActive(value: true);
				_challengeDecoBGController.SetAnim(ChallengeDecoBG.Anim.Out);
				_extraInfo.SetAllHide();
			}
		}

		public void SetCourseStart()
		{
			if (isPlayerActive && GameManager.IsCourseMode)
			{
				_courseTransition.SetAnim(CourseTransition.BGAnim.Out, base.MonitorIndex);
			}
		}

		public void SetChallengeBGHide()
		{
			if (isPlayerActive)
			{
				_challengeDecoBGController.gameObject.SetActive(value: false);
				_challengeBGController.gameObject.SetActive(value: false);
			}
		}

		public void SetCourseFadeIn(int courseMode)
		{
			if (isPlayerActive)
			{
				StartCoroutine(CourseFadeInCoroutine(courseMode));
			}
		}

		private IEnumerator CourseFadeInCoroutine(int courseMode)
		{
			_courseTransition.gameObject.SetActive(value: true);
			_courseTransition.SetAnim(CourseTransition.BGAnim.Idle, base.MonitorIndex);
			_courseBg.gameObject.SetActive(value: true);
			if (courseMode == 2)
			{
				_courseBg.SetAnim(CourseBGController.BGAnim.SinDani_Loop);
			}
			else
			{
				_courseBg.SetAnim(CourseBGController.BGAnim.Dani_Loop);
			}
			yield return new WaitForSeconds(0.1f);
			_courseTransition.SetAnim(CourseTransition.BGAnim.In, base.MonitorIndex);
		}

		public void SetCourseInfo(CourseCardData infoData)
		{
			if (isPlayerActive)
			{
				_courseInfo.Prepare(infoData);
				_courseInfo.SetPlayAnim("Loop");
			}
		}

		public void ActiveCourseInfo(bool isActive)
		{
			if (isPlayerActive)
			{
				_courseInfo.gameObject.SetActive(isActive);
				if (isActive)
				{
					_courseInfo.SetPlayAnim("Loop");
				}
			}
		}

		public void SetSeasonPointRankingInfo(int seasonNo, string openDate, int point, string rewardText)
		{
			if (isPlayerActive)
			{
				_seasonPointRankingInfo.SetSeasonInfo(seasonNo, openDate, point, rewardText);
				_seasonPointRankingInfo.gameObject.SetActive(value: false);
			}
		}

		public void SetTicketData(TicketKind ticketKindManager, int creditNum, Manager.MaiStudio.CardTypeName.Table cardType, int restDist, MapTreasureType treasureType, bool isInfinity, bool isFreedom, int mapStock)
		{
			if (isPlayerActive)
			{
				_passTicketStatus.SetTicketData(ticketKindManager, creditNum, cardType, restDist, treasureType, isInfinity, isFreedom, mapStock);
			}
		}

		public void SetViewTicketData(bool isView)
		{
			if (isPlayerActive)
			{
				_passTicketStatus.gameObject.SetActive(isView);
			}
		}

		public void SetUtageBG()
		{
			if (isPlayerActive)
			{
				if (_musicSelect.IsUtageMusicFolder())
				{
					_utageBG.SetActive(value: true);
				}
				else
				{
					_utageBG.SetActive(value: false);
				}
			}
		}

		public void HideUtageBG()
		{
			_utageBG.SetActive(value: false);
		}

		public void SetUtageSelecterBGIn()
		{
			if (!isPlayerActive)
			{
				return;
			}
			if (_musicSelect.IsUtageMusicFolder())
			{
				_utageDecoBGController.gameObject.SetActive(value: true);
				_selectorBgController.gameObject.SetActive(value: false);
				_festaSelectorController.gameObject.SetActive(value: false);
				_utageDecoBGController.SetAnim(UtageDecoBG.Anim.In);
			}
			else
			{
				_utageDecoBGController.gameObject.SetActive(value: false);
				if (Singleton<FestaManager>.Instance.IsFestaAppearance())
				{
					_festaSelectorController.gameObject.SetActive(value: true);
				}
				else
				{
					_selectorBgController.gameObject.SetActive(value: true);
				}
			}
		}

		public void SetUtageSelecterBGLoop()
		{
			if (!isPlayerActive)
			{
				return;
			}
			if (_musicSelect.IsUtageMusicFolder())
			{
				_utageDecoBGController.gameObject.SetActive(value: true);
				_selectorBgController.gameObject.SetActive(value: false);
				_festaSelectorController.gameObject.SetActive(value: false);
				_utageDecoBGController.SetAnim(UtageDecoBG.Anim.Loop);
				return;
			}
			_utageDecoBGController.gameObject.SetActive(value: false);
			if (Singleton<FestaManager>.Instance.IsFestaAppearance())
			{
				_festaSelectorController.gameObject.SetActive(value: true);
				_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.Loop);
			}
			else
			{
				_selectorBgController.gameObject.SetActive(value: true);
				_selectorBgController.Play(SelectorBackgroundController.AnimationType.Loop);
			}
		}

		public void SetUtageSelecterBGInSelect()
		{
			if (!isPlayerActive)
			{
				return;
			}
			if (_musicSelect.IsUtageMusicFolder())
			{
				_utageDecoBGController.gameObject.SetActive(value: true);
				_selectorBgController.gameObject.SetActive(value: false);
				_festaSelectorController.gameObject.SetActive(value: false);
				_utageDecoBGController.SetAnim(UtageDecoBG.Anim.InSelect);
				return;
			}
			_utageDecoBGController.gameObject.SetActive(value: false);
			if (Singleton<FestaManager>.Instance.IsFestaAppearance())
			{
				_festaSelectorController.gameObject.SetActive(value: true);
				_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.InSelect);
			}
			else
			{
				_selectorBgController.gameObject.SetActive(value: true);
				_selectorBgController.Play(SelectorBackgroundController.AnimationType.InSelect);
			}
		}

		public void SetUtageSelecterBGDiffSeq()
		{
			if (isPlayerActive && _musicSelect.IsUtageMusicFolder())
			{
				_utageDecoBGController.gameObject.SetActive(value: true);
				_selectorBgController.gameObject.SetActive(value: false);
				_festaSelectorController.gameObject.SetActive(value: false);
				_utageDecoBGController.SetAnim(UtageDecoBG.Anim.OutSelect);
			}
		}

		public void SetUtageSelecterBGGameStart()
		{
			if (isPlayerActive && _musicSelect.IsUtageMusicFolder())
			{
				_utageDecoBGController.gameObject.SetActive(value: true);
				_selectorBgController.gameObject.SetActive(value: false);
				_festaSelectorController.gameObject.SetActive(value: false);
			}
		}

		public void SetUtageSelecterBGHide()
		{
			if (isPlayerActive)
			{
				_utageDecoBGController.gameObject.SetActive(value: false);
				if (Singleton<FestaManager>.Instance.IsFestaAppearance())
				{
					_festaSelectorController.gameObject.SetActive(value: true);
				}
				else
				{
					_selectorBgController.gameObject.SetActive(value: true);
				}
			}
		}

		public void SetUtageEqualizer()
		{
			if (!isPlayerActive || !_utageDecoBGController.gameObject.activeSelf || !_musicSelect.IsUtageMusicFolder() || _musicSelect.IsGenreSeq() || !Singleton<SoundCtrl>.Instance.IsPlaying(2) || !Singleton<SoundCtrl>.Instance.AnalyzerAttached())
			{
				return;
			}
			Singleton<SoundCtrl>.Instance.UpdateAnalyzer();
			int equalizerLength = _utageDecoBGController._equalizerLength;
			List<float> list = new List<float>();
			float b = 0f;
			float num = 0f;
			for (int i = 0; i < equalizerLength; i++)
			{
				float num2 = Singleton<SoundCtrl>.Instance.GetLevelData(i / 2 + 1) / 30f;
				if (i == 0)
				{
					b = (num = num2);
				}
				else
				{
					b = Mathf.Min(num2, b);
					num = Mathf.Max(num2, num);
				}
				list.Add(num2);
			}
			for (int j = 0; j < equalizerLength; j++)
			{
				if (j % 2 != 0)
				{
					int value = j - 1;
					int value2 = j + 1;
					value = Mathf.Clamp(value, 0, list.Count);
					value2 = Mathf.Clamp(value2, 0, list.Count);
					list[j] = (list[value] + list[value2]) / 2f;
				}
			}
			float num3 = 0.25f;
			float num4 = 0.55f;
			for (int k = 0; k < equalizerLength; k++)
			{
				list[k] = list[k] / num * num4 + num3;
				_utageDecoBGController.SetVolume(k, list[k]);
			}
		}

		public void SetUtageTab()
		{
			if (isPlayerActive)
			{
				if (_musicSelect.IsUtageMusicFolder())
				{
					_genreTabController.ShowUtageTabMainPanel();
				}
				else
				{
					_genreTabController.HideUtageTabMainPanel();
				}
			}
		}

		public bool ScrollMusicRight(bool scrollEnd = true)
		{
			if (isPlayerActive)
			{
				bool flag = _musicChainList.Scroll(Direction.Right);
				if (flag)
				{
					_genreTabController.Change(_musicSelect.CurrentCategorySelect, Direction.Right);
					SetCompIconSprite();
					int currentListIndex = _musicSelect.GetCurrentListIndex(monitorIndex);
					int currentCategoryMax = _musicSelect.GetCurrentCategoryMax(monitorIndex);
					_selectorBgController.PrepareIndicator(currentListIndex, currentCategoryMax);
					_selectorBgController.UpdateIndicator(currentListIndex);
					_festaSelectorController.PrepareIndicator(currentListIndex, currentCategoryMax);
					_festaSelectorController.UpdateIndicator(currentListIndex);
					_utageDecoBGController.PrepareIndicator(currentListIndex, currentCategoryMax);
					_utageDecoBGController.UpdateIndicator(currentListIndex);
				}
				else
				{
					_selectorBgController.UpdateIndicator(_musicSelect.GetCurrentListIndex(monitorIndex));
					_festaSelectorController.UpdateIndicator(_musicSelect.GetCurrentListIndex(monitorIndex));
					_utageDecoBGController.UpdateIndicator(_musicSelect.GetCurrentListIndex(monitorIndex));
				}
				MusicSelectProcess.MusicSelectData music = _musicSelect.GetMusic(0);
				if (scrollEnd || flag)
				{
					_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
					int num;
					Notes notes;
					if (_musicSelect.IsRandomIndex())
					{
						num = _musicSelect.GetCurrentDifficulty(monitorIndex);
						notes = music?.ScoreData[num];
						_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num);
					}
					else if (_musicSelect.IsLevelTab())
					{
						num = _musicSelect.GetDifficultyByLevel(0);
						notes = music?.ScoreData[num];
						_difficultyContoroller.SetDifficulty((MusicDifficultyID)num);
					}
					else if (_musicSelect.IsExtraFolder(0))
					{
						num = _musicSelect.GetDifficultyByLevel(0);
						notes = music?.ScoreData[num];
						if (!_musicSelect.IsUtageMusicFolder())
						{
							_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num);
						}
					}
					else
					{
						num = _musicSelect.GetCurrentDifficulty(monitorIndex);
						notes = music?.ScoreData[num];
						_difficultyContoroller.SetDifficulty((MusicDifficultyID)num);
					}
					_selectorBgController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num);
					_festaSelectorController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num);
					SetUpperMusicInfo(music, notes, num);
				}
				if (flag)
				{
					SetUtageBG();
					SetUtageSelecterBGLoop();
					SetUtageTab();
				}
				_buttonController.Pressed(InputManager.ButtonSetting.Button06);
				SetChallengeMusicData();
				CheckGhostJump();
				CheckFriendPointRankingView();
				CheckFestaInfoView();
				CheckPassTicketStatusView();
				CheckDifficultyBaseView();
				UpdateRivalScore();
				_musicPlayStatusController.SetData();
				return flag;
			}
			return false;
		}

		public bool ScrollMusicLeft(bool scrollEnd = true)
		{
			if (isPlayerActive)
			{
				bool flag = _musicChainList.Scroll(Direction.Left);
				if (flag)
				{
					_genreTabController.Change(_musicSelect.CurrentCategorySelect, Direction.Left);
					SetCompIconSprite();
					int currentListIndex = _musicSelect.GetCurrentListIndex(monitorIndex);
					int currentCategoryMax = _musicSelect.GetCurrentCategoryMax(monitorIndex);
					_selectorBgController.PrepareIndicator(currentListIndex, currentCategoryMax);
					_selectorBgController.UpdateIndicator(currentListIndex);
					_festaSelectorController.PrepareIndicator(currentListIndex, currentCategoryMax);
					_festaSelectorController.UpdateIndicator(currentListIndex);
					_utageDecoBGController.PrepareIndicator(currentListIndex, currentCategoryMax);
					_utageDecoBGController.UpdateIndicator(currentListIndex);
				}
				else
				{
					_selectorBgController.UpdateIndicator(_musicSelect.GetCurrentListIndex(monitorIndex));
					_festaSelectorController.UpdateIndicator(_musicSelect.GetCurrentListIndex(monitorIndex));
					_utageDecoBGController.UpdateIndicator(_musicSelect.GetCurrentListIndex(monitorIndex));
				}
				MusicSelectProcess.MusicSelectData music = _musicSelect.GetMusic(0);
				if (scrollEnd || flag)
				{
					_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
					int num;
					Notes notes;
					if (_musicSelect.IsRandomIndex())
					{
						num = _musicSelect.GetCurrentDifficulty(monitorIndex);
						notes = music?.ScoreData[num];
						_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num);
					}
					else if (_musicSelect.IsLevelTab())
					{
						num = _musicSelect.GetDifficultyByLevel(0);
						notes = music?.ScoreData[num];
						_difficultyContoroller.SetDifficulty((MusicDifficultyID)num);
					}
					else if (_musicSelect.IsExtraFolder(0))
					{
						num = _musicSelect.GetDifficultyByLevel(0);
						notes = music?.ScoreData[num];
						if (!_musicSelect.IsUtageMusicFolder())
						{
							_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num);
						}
					}
					else
					{
						num = _musicSelect.GetCurrentDifficulty(monitorIndex);
						notes = music?.ScoreData[num];
						_difficultyContoroller.SetDifficulty((MusicDifficultyID)num);
					}
					_selectorBgController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num);
					_festaSelectorController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num);
					SetUpperMusicInfo(music, notes, num);
				}
				if (flag)
				{
					SetUtageBG();
					SetUtageSelecterBGLoop();
					SetUtageTab();
				}
				_buttonController.Pressed(InputManager.ButtonSetting.Button03);
				SetChallengeMusicData();
				CheckGhostJump();
				CheckFriendPointRankingView();
				CheckFestaInfoView();
				CheckPassTicketStatusView();
				CheckDifficultyBaseView();
				UpdateRivalScore();
				_musicPlayStatusController.SetData();
				return flag;
			}
			return false;
		}

		public void SetDeployList(bool isAnimation = true, bool isChangeAnimation = false)
		{
			if (isPlayerActive)
			{
				_musicChainList.gameObject.SetActive(value: true);
				_normalChainList.gameObject.SetActive(value: false);
				_menuChainList.gameObject.SetActive(value: false);
				_genreChainList.gameObject.SetActive(value: false);
				_musicChainList.DeployMusicList(isAnimation, isChangeAnimation);
				_genreTabController.Change(_musicSelect.CurrentCategorySelect);
				int num = (_musicSelect.IsLevelTab() ? _musicSelect.GetDifficultyByLevel(0) : _musicSelect.GetCurrentDifficulty(monitorIndex));
				if (_musicSelect.IsExtraFolder(0))
				{
					num = _musicSelect.GetDifficultyByLevel(0);
				}
				_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
				_difficultyContoroller.DifficultyBaseIn();
				if (_musicSelect.IsExtraFolder(0))
				{
					_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num, isButtonChange: false);
				}
				else if (_musicSelect.IsRandomIndex())
				{
					num = _musicSelect.GetCurrentDifficulty(monitorIndex);
					_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num);
				}
				else
				{
					_difficultyContoroller.SetDifficulty((MusicDifficultyID)num);
				}
				int currentListIndex = _musicSelect.GetCurrentListIndex(monitorIndex);
				int currentCategoryMax = _musicSelect.GetCurrentCategoryMax(monitorIndex);
				_selectorBgController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_selectorBgController.UpdateIndicator(currentListIndex);
				_selectorBgController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num);
				_festaSelectorController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_festaSelectorController.UpdateIndicator(currentListIndex);
				_festaSelectorController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num);
				_utageDecoBGController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_utageDecoBGController.UpdateIndicator(currentListIndex);
				CheckGhostJump();
				CheckFriendPointRankingView();
				CheckFestaInfoView();
				CheckPassTicketStatusView();
				CheckDifficultyBaseView();
			}
		}

		public void SetScrollMusicCard(bool isVisible)
		{
			if (isPlayerActive)
			{
				_musicChainList.SetScrollCard(isVisible);
			}
		}

		public void SetScrollGenreCard(bool isVisible)
		{
			if (isPlayerActive)
			{
				_genreChainList.SetScrollCard(isVisible);
			}
		}

		public void SetScrollOptionCard(bool isVisible)
		{
			if (isPlayerActive)
			{
				_normalChainList.SetScrollCard(isVisible);
			}
		}

		public void ScrollGenreCategoryRight(bool cameFromUtage)
		{
			if (isPlayerActive)
			{
				_genreChainList.Scroll(Direction.Right);
				int currentDifficulty = _musicSelect.GetCurrentDifficulty(monitorIndex);
				_buttonController.Pressed(InputManager.ButtonSetting.Button06);
				_difficultyContoroller.SetRemasterEnable(enable: true);
				_difficultyContoroller.SetDifficulty((MusicDifficultyID)currentDifficulty);
				_selectorBgController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : currentDifficulty);
				_festaSelectorController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : currentDifficulty);
				_genreSelectorBgController.MoveIndicator(_musicSelect.CurrentCategorySelect);
				if (!cameFromUtage)
				{
					_genreSelectorBgController.AnimPlay(GenreBackgroundController.AnimationType.ChangeOut);
				}
			}
		}

		public void ScrollGenreCategoryLeft(bool cameFromUtage)
		{
			if (isPlayerActive)
			{
				_genreChainList.Scroll(Direction.Left);
				int currentDifficulty = _musicSelect.GetCurrentDifficulty(monitorIndex);
				_buttonController.Pressed(InputManager.ButtonSetting.Button03);
				_difficultyContoroller.SetRemasterEnable(enable: true);
				_difficultyContoroller.SetDifficulty((MusicDifficultyID)currentDifficulty);
				_selectorBgController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : currentDifficulty);
				_festaSelectorController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : currentDifficulty);
				_genreSelectorBgController.MoveIndicator(_musicSelect.CurrentCategorySelect);
				if (!cameFromUtage)
				{
					_genreSelectorBgController.AnimPlay(GenreBackgroundController.AnimationType.ChangeOut);
				}
			}
		}

		public bool UpdateGenreBackground()
		{
			if (isPlayerActive && _genreSelectorBgController.GetLoopEnd())
			{
				int index = ++_genreSelectorBgController.LoopCount;
				_genreSelectorBgController.SetNextSampleImage(_musicSelect.GetGenreTexture(index));
				_genreSelectorBgController.AnimPlay(GenreBackgroundController.AnimationType.Loop);
				return true;
			}
			return false;
		}

		public bool ChangeGenreBackground()
		{
			if (isPlayerActive && _genreSelectorBgController.GetChangeEnd())
			{
				_genreSelectorBgController.AnimPlay(GenreBackgroundController.AnimationType.ChangeIn);
				_genreSelectorBgController.SetSampleImage(_musicSelect.GetGenreTextureList());
				return true;
			}
			return false;
		}

		public void ScrollCategoryRight(InputManager.ButtonSetting button)
		{
			if (!isPlayerActive)
			{
				return;
			}
			_musicChainList.DeployMusicList();
			_musicChainList.Play();
			int num = _musicSelect.GetCurrentDifficulty(monitorIndex);
			if (_musicSelect.IsLevelTab() || _musicSelect.IsExtraFolder(0))
			{
				num = _musicSelect.GetDifficultyByLevel(0);
			}
			_buttonController.Pressed(button);
			_genreTabController.Change(_musicSelect.CurrentCategorySelect, Direction.Right);
			SetCompIconSprite();
			_genreTabController.PressedTabButton(isRight: false);
			int currentListIndex = _musicSelect.GetCurrentListIndex(monitorIndex);
			int currentCategoryMax = _musicSelect.GetCurrentCategoryMax(monitorIndex);
			_selectorBgController.Play(SelectorBackgroundController.AnimationType.InSelect);
			_selectorBgController.PrepareIndicator(currentListIndex, currentCategoryMax);
			_selectorBgController.UpdateIndicator(currentListIndex);
			_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.InSelect);
			_festaSelectorController.PrepareIndicator(currentListIndex, currentCategoryMax);
			_festaSelectorController.UpdateIndicator(currentListIndex);
			_utageDecoBGController.PrepareIndicator(currentListIndex, currentCategoryMax);
			_utageDecoBGController.UpdateIndicator(currentListIndex);
			MusicSelectProcess.MusicSelectData music = _musicSelect.GetMusic(0);
			Notes notes = music?.ScoreData[num];
			_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
			if (_musicSelect.IsExtraFolder(0))
			{
				if (!_musicSelect.IsUtageMusicFolder())
				{
					_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num);
				}
			}
			else if (_musicSelect.IsRandomIndex())
			{
				num = _musicSelect.GetCurrentDifficulty(monitorIndex);
				_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num);
			}
			else
			{
				_difficultyContoroller.SetDifficulty((MusicDifficultyID)num);
			}
			_selectorBgController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num);
			_festaSelectorController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num);
			SetUpperMusicInfo(music, notes, num);
			SetChallengeMusicData();
			CheckGhostJump();
			CheckFriendPointRankingView();
			CheckFestaInfoView();
			CheckPassTicketStatusView();
			CheckDifficultyBaseView();
			_musicPlayStatusController.SetData();
			SetUtageBG();
			SetUtageSelecterBGInSelect();
			SetUtageTab();
		}

		public void ScrollCategoryLeft(InputManager.ButtonSetting button)
		{
			if (!isPlayerActive)
			{
				return;
			}
			_musicChainList.DeployMusicList();
			_musicChainList.Play();
			int num = _musicSelect.GetCurrentDifficulty(monitorIndex);
			if (_musicSelect.IsLevelTab() || _musicSelect.IsExtraFolder(0))
			{
				num = _musicSelect.GetDifficultyByLevel(0);
			}
			_buttonController.Pressed(button);
			_genreTabController.Change(_musicSelect.CurrentCategorySelect, Direction.Left);
			SetCompIconSprite();
			_genreTabController.PressedTabButton(isRight: true);
			int currentListIndex = _musicSelect.GetCurrentListIndex(monitorIndex);
			int currentCategoryMax = _musicSelect.GetCurrentCategoryMax(monitorIndex);
			_selectorBgController.Play(SelectorBackgroundController.AnimationType.InSelect);
			_selectorBgController.PrepareIndicator(currentListIndex, currentCategoryMax);
			_selectorBgController.UpdateIndicator(currentListIndex);
			_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.InSelect);
			_festaSelectorController.PrepareIndicator(currentListIndex, currentCategoryMax);
			_festaSelectorController.UpdateIndicator(currentListIndex);
			_utageDecoBGController.PrepareIndicator(currentListIndex, currentCategoryMax);
			_utageDecoBGController.UpdateIndicator(currentListIndex);
			MusicSelectProcess.MusicSelectData music = _musicSelect.GetMusic(0);
			Notes notes = music?.ScoreData[num];
			_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
			if (_musicSelect.IsExtraFolder(0))
			{
				if (!_musicSelect.IsUtageMusicFolder())
				{
					_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num);
				}
			}
			else if (_musicSelect.IsRandomIndex())
			{
				num = _musicSelect.GetCurrentDifficulty(monitorIndex);
				_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num);
			}
			else
			{
				_difficultyContoroller.SetDifficulty((MusicDifficultyID)num);
			}
			_selectorBgController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num);
			_festaSelectorController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num);
			SetUpperMusicInfo(music, notes, num);
			SetChallengeMusicData();
			CheckGhostJump();
			CheckFriendPointRankingView();
			CheckFestaInfoView();
			CheckPassTicketStatusView();
			CheckDifficultyBaseView();
			_musicPlayStatusController.SetData();
			SetUtageBG();
			SetUtageSelecterBGInSelect();
			SetUtageTab();
		}

		public void ScrollOptionCategory(Direction direction, int optionIndex)
		{
			_normalChainList.OptionDeploy();
			_normalChainList.Play();
			_genreTabController.Change(optionIndex, direction);
			_genreTabController.PressedTabButton(direction == Direction.Left);
		}

		public void setForceDiffControlParam(MusicDifficultyID d)
		{
			_difficultyContoroller.setForceDiffParam(d);
		}

		public void AddDifficulty(MusicDifficultyID difficulty, InputManager.ButtonSetting button)
		{
			if (isPlayerActive)
			{
				Notes notes = _musicSelect.GetMusic(0)?.ScoreData[(int)difficulty];
				_musicChainList.DeployMusicList(isAnimation: false);
				_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
				if (_musicSelect.IsLevelTab())
				{
					_difficultyContoroller.SetDifficultyLevelSort(difficulty);
					_genreTabController.Change(_musicSelect.CurrentCategorySelect);
				}
				else
				{
					_difficultyContoroller.AddDifficulty();
				}
				_selectorBgController.SetBackgroundColor((int)difficulty);
				_festaSelectorController.SetBackgroundColor((int)difficulty);
				SetCompIconSprite();
				SetUpperMusicInfo(notes, difficulty);
				int currentListIndex = _musicSelect.GetCurrentListIndex(monitorIndex);
				int currentCategoryMax = _musicSelect.GetCurrentCategoryMax(monitorIndex);
				_selectorBgController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_selectorBgController.UpdateIndicator(currentListIndex);
				_festaSelectorController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_festaSelectorController.UpdateIndicator(currentListIndex);
				_utageDecoBGController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_utageDecoBGController.UpdateIndicator(currentListIndex);
				_buttonController.Pressed(button);
				CheckGhostJump();
				CheckFriendPointRankingView();
				CheckFestaInfoView();
				CheckPassTicketStatusView();
				CheckDifficultyBaseView();
				_musicPlayStatusController.SetData(forceSet: true);
			}
		}

		public void SubDifficulty(MusicDifficultyID difficulty, InputManager.ButtonSetting button)
		{
			if (isPlayerActive)
			{
				Notes notes = _musicSelect.GetMusic(0)?.ScoreData[(int)difficulty];
				_musicChainList.DeployMusicList(isAnimation: false);
				_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
				if (_musicSelect.IsLevelTab())
				{
					_difficultyContoroller.SetDifficultyLevelSort(difficulty);
					_genreTabController.Change(_musicSelect.CurrentCategorySelect);
				}
				else
				{
					_difficultyContoroller.SubDifficulty();
				}
				_selectorBgController.SetBackgroundColor((int)difficulty);
				_festaSelectorController.SetBackgroundColor((int)difficulty);
				SetCompIconSprite();
				int currentListIndex = _musicSelect.GetCurrentListIndex(monitorIndex);
				int currentCategoryMax = _musicSelect.GetCurrentCategoryMax(monitorIndex);
				_selectorBgController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_selectorBgController.UpdateIndicator(currentListIndex);
				_festaSelectorController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_festaSelectorController.UpdateIndicator(currentListIndex);
				_utageDecoBGController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_utageDecoBGController.UpdateIndicator(currentListIndex);
				SetUpperMusicInfo(notes, difficulty);
				_buttonController.Pressed(button);
				CheckGhostJump();
				CheckFriendPointRankingView();
				CheckFestaInfoView();
				CheckPassTicketStatusView();
				CheckDifficultyBaseView();
				_musicPlayStatusController.SetData(forceSet: true);
			}
		}

		public void ChangeDifficulty(MusicDifficultyID difficulty, bool deployList = true)
		{
			if (isPlayerActive)
			{
				if (_musicSelect.IsExtraFolder(0))
				{
					difficulty = (MusicDifficultyID)_musicSelect.GetDifficultyByLevel(0);
				}
				else if (_musicSelect.IsRandomIndex() || _musicSelect.IsRandomSelected())
				{
					difficulty = (MusicDifficultyID)_musicSelect.GetCurrentDifficulty(monitorIndex);
				}
				_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
				Notes notes = _musicSelect.GetMusic(0)?.ScoreData[(int)difficulty];
				if (_musicSelect.IsExtraFolder(0) || _musicSelect.IsRandomIndex() || _musicSelect.IsRandomSelected())
				{
					_difficultyContoroller.SetDifficultyExtra(difficulty);
				}
				else
				{
					_difficultyContoroller.SetDifficulty(difficulty);
				}
				_selectorBgController.SetBackgroundColor((int)difficulty);
				_festaSelectorController.SetBackgroundColor((int)difficulty);
				int currentListIndex = _musicSelect.GetCurrentListIndex(monitorIndex);
				int currentCategoryMax = _musicSelect.GetCurrentCategoryMax(monitorIndex);
				_selectorBgController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_selectorBgController.UpdateIndicator(currentListIndex);
				_festaSelectorController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_festaSelectorController.UpdateIndicator(currentListIndex);
				_utageDecoBGController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_utageDecoBGController.UpdateIndicator(currentListIndex);
				SetUpperMusicInfo(notes, difficulty);
				_musicPlayStatusController.SetData(forceSet: true);
				if (deployList)
				{
					_musicChainList.DeployMusicList(isAnimation: false);
				}
			}
		}

		public void ChangeScoreKind(MusicDifficultyID difficulty)
		{
			if (isPlayerActive)
			{
				Notes notes = _musicSelect.GetMusic(0)?.ScoreData[(int)difficulty];
				_musicChainList.DeployMusicList(isAnimation: false, isChangeAnimation: true);
				int currentListIndex = _musicSelect.GetCurrentListIndex(monitorIndex);
				int currentCategoryMax = _musicSelect.GetCurrentCategoryMax(monitorIndex);
				_selectorBgController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_selectorBgController.UpdateIndicator(currentListIndex);
				_festaSelectorController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_festaSelectorController.UpdateIndicator(currentListIndex);
				_utageDecoBGController.PrepareIndicator(currentListIndex, currentCategoryMax);
				_utageDecoBGController.UpdateIndicator(currentListIndex);
				SetUpperMusicInfo(notes, difficulty);
				_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
				if (_musicSelect.IsLevelTab())
				{
					_difficultyContoroller.SetDifficultyLevelSort(difficulty);
					_genreTabController.Change(_musicSelect.CurrentCategorySelect);
				}
				else if ((_musicSelect.IsMaiList() && _musicSelect.IsVersionCategory) || _musicSelect.IsLevelCategory || _musicSelect.IsRankCategory)
				{
					_genreTabController.Change(_musicSelect.CurrentCategorySelect);
				}
				SetCompIconSprite();
				CheckGhostJump();
				CheckFriendPointRankingView();
				CheckFestaInfoView();
				CheckPassTicketStatusView();
				CheckDifficultyBaseView();
				_musicPlayStatusController.SetData(forceSet: true);
			}
		}

		public void AddChategoryDifficulty(MusicDifficultyID difficulty, InputManager.ButtonSetting button)
		{
			if (isPlayerActive)
			{
				_ = _musicSelect.GetMusic(0)?.ScoreData[(int)difficulty];
				_genreChainList.DeployGenreList(isAnimation: false);
				_difficultyContoroller.SetRemasterEnable(enable: true);
				_difficultyContoroller.AddDifficulty();
				_selectorBgController.SetBackgroundColor((int)difficulty);
				_festaSelectorController.SetBackgroundColor((int)difficulty);
				_buttonController.Pressed(button);
			}
		}

		public void SubCategoryDifficulty(MusicDifficultyID difficulty, InputManager.ButtonSetting button)
		{
			if (isPlayerActive)
			{
				_ = _musicSelect.GetMusic(0)?.ScoreData[(int)difficulty];
				_genreChainList.DeployGenreList(isAnimation: false);
				_difficultyContoroller.SetRemasterEnable(enable: true);
				_difficultyContoroller.SubDifficulty();
				_selectorBgController.SetBackgroundColor((int)difficulty);
				_festaSelectorController.SetBackgroundColor((int)difficulty);
				_buttonController.Pressed(button);
			}
		}

		public void ChangeMenuDifficulty(MusicDifficultyID difficulty, InputManager.ButtonSetting button)
		{
			_menuChainList.ChangeDifficulty(difficulty);
			_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
			Notes notes = _musicSelect.GetMusic(0)?.ScoreData[(int)difficulty];
			_difficultyContoroller.SetDifficulty(difficulty);
			_buttonController.Pressed(button);
			_selectorBgController.SetBackgroundColor((int)difficulty);
			_festaSelectorController.SetBackgroundColor((int)difficulty);
			SetUpperMusicInfo(notes, difficulty);
		}

		public void ScrollDifficultyRight()
		{
			int currentDifficulty = _musicSelect.GetCurrentDifficulty(monitorIndex);
			Notes notes = _musicSelect.GetMusic(0)?.ScoreData[currentDifficulty];
			_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
			_difficultyContoroller.SubDifficulty();
			_buttonController.Pressed(InputManager.ButtonSetting.Button08);
			_buttonController.Pressed(InputManager.ButtonSetting.Button06);
			_selectorBgController.SetBackgroundColor(currentDifficulty);
			_festaSelectorController.SetBackgroundColor(currentDifficulty);
			SetUpperMusicInfo(notes, (MusicDifficultyID)currentDifficulty);
		}

		public void ScrollDifficultyLeft()
		{
			int currentDifficulty = _musicSelect.GetCurrentDifficulty(monitorIndex);
			Notes notes = _musicSelect.GetMusic(0)?.ScoreData[currentDifficulty];
			_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
			_difficultyContoroller.AddDifficulty();
			_buttonController.Pressed(InputManager.ButtonSetting.Button01);
			_buttonController.Pressed(InputManager.ButtonSetting.Button03);
			_selectorBgController.SetBackgroundColor(currentDifficulty);
			_festaSelectorController.SetBackgroundColor(currentDifficulty);
			SetUpperMusicInfo(notes, (MusicDifficultyID)currentDifficulty);
		}

		public void ScrollRight()
		{
			if (isPlayerActive)
			{
				_menuChainList.Scroll(Direction.Right);
				_menuChainList.SetChangeConnectCardSize();
				_menuChainList.SetTrialCardSize();
				_normalChainList.Scroll(Direction.Right);
				_buttonController.Pressed(InputManager.ButtonSetting.Button06);
				_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
			}
		}

		public void ScrollLeft()
		{
			if (isPlayerActive)
			{
				_menuChainList.Scroll(Direction.Left);
				_menuChainList.SetChangeConnectCardSize();
				_menuChainList.SetTrialCardSize();
				_normalChainList.Scroll(Direction.Left);
				_buttonController.Pressed(InputManager.ButtonSetting.Button03);
				_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
			}
		}

		public void ScrollDifficultySelect(Direction direction, InputManager.ButtonSetting button, MusicDifficultyID difficulty)
		{
			if (isPlayerActive)
			{
				_musicChainList.Scroll(direction);
				_buttonController.Pressed(button);
				Notes notes = _musicSelect.GetMusic(0)?.ScoreData[(int)difficulty];
				_selectorBgController.SetBackgroundColor((int)difficulty);
				_festaSelectorController.SetBackgroundColor((int)difficulty);
				MechaManager.LedIf[base.MonitorIndex].SetColor((byte)button, DifficultyContoroller.GetButtonLEDColor((int)difficulty));
				_difficultyContoroller.SetButtonVisible(isVisible: false, difficulty);
				SetUpperMusicInfo(notes, difficulty);
			}
		}

		public void ScrollOptionRight(int categoryID)
		{
			if (isPlayerActive)
			{
				if (_normalChainList.Scroll(Direction.Right))
				{
					_genreTabController.Change(categoryID, Direction.Right);
				}
				_buttonController.Pressed(InputManager.ButtonSetting.Button06);
			}
		}

		public void ScrollOptionLeft(int categoryID)
		{
			if (isPlayerActive)
			{
				if (_normalChainList.Scroll(Direction.Left))
				{
					_genreTabController.Change(categoryID, Direction.Left);
				}
				_buttonController.Pressed(InputManager.ButtonSetting.Button03);
			}
		}

		public void SetVisibleButton(bool isVisible, InputManager.ButtonSetting button)
		{
			_buttonController.SetVisible(isVisible, button);
		}

		public bool GetVisibleButton(InputManager.ButtonSetting button)
		{
			return _buttonController.GetVisible((int)button);
		}

		public void ChangeButtonImage(InputManager.ButtonSetting button, int index)
		{
			_buttonController.ChangeButtonImage(button, index);
		}

		public void SetVolume(OptionHeadphonevolumeID volume, float amount)
		{
			_menuChainList.SetVolume(volume, amount);
		}

		public void SetTrialData(int index, bool isLeftButtonActive, bool isRightButtonActive)
		{
			_menuChainList.SetTrialData(index, isLeftButtonActive, isRightButtonActive);
		}

		public void PressedTrialButton(Direction direction, bool toOut)
		{
			_menuChainList.PressedTrialButton(direction, toOut);
		}

		public void SetSideMessage(string message)
		{
			_selectorBgController?.SetScrollMessage("        " + message);
			_utageDecoBGController?.SetScrollMessage("        " + message);
			_genreSelectorBgController?.SetScrollMessage("        " + message);
			_kaleidxScopeDecoBG?.SetScrollMessage("        " + message);
			_festaSelectorController?.SetScrollMessage("        " + message);
		}

		public bool IsButtonActive()
		{
			return _buttonController.IsButtonActive();
		}

		public void SetSortSetting(SortRootID root, MusicSelectProcess.SubSequence seq)
		{
			if (isPlayerActive)
			{
				_utageDecoBGController.gameObject.SetActive(value: false);
				if (Singleton<FestaManager>.Instance.IsFestaAppearance())
				{
					_festaSelectorController.gameObject.SetActive(value: true);
					_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.OutSelect);
				}
				else
				{
					_selectorBgController.gameObject.SetActive(value: true);
					_selectorBgController.Play(SelectorBackgroundController.AnimationType.OutSelect);
				}
				_buttonController.SetVisible(false, 1, 4, 6);
				_buttonController.SetVisible(true, 3);
				_buttonController.ChangeButtonImage(InputManager.ButtonSetting.Button04, 2);
				_selectorBgController.SetActiveIndicator(isActive: false);
				_festaSelectorController.SetActiveIndicator(isActive: false);
				_utageDecoBGController.SetActiveIndicator(isActive: false);
				switch (seq)
				{
				case MusicSelectProcess.SubSequence.Genre:
					_genreChainList.RemoveAll();
					_genreSelectorBgController.AnimPlay(GenreBackgroundController.AnimationType.Out);
					break;
				case MusicSelectProcess.SubSequence.Music:
					_musicChainList.RemoveAll();
					_genreTabController.PlayOutAnimation();
					break;
				}
				_musicChainList.gameObject.SetActive(value: false);
				_normalChainList.gameObject.SetActive(value: true);
				_menuChainList.gameObject.SetActive(value: false);
				_genreChainList.gameObject.SetActive(value: false);
				_normalChainList.SortDeploy();
				_normalChainList.Play();
				_difficultyContoroller.DifficultyBaseOut();
				FadeOutFriendPointRankingView();
				FadeOutFestaInfoView();
				FadeOutPassTicketStatusView();
				_musicPlayStatusController.SetActive(active: false);
			}
		}

		public void PlayGenreBackgroundAnim(GenreBackgroundController.AnimationType type)
		{
			if (_genreSelectorBgController != null)
			{
				_genreSelectorBgController.AnimPlay(type);
			}
		}

		public void SetSortValueChange(SortRootID currentSortTarget)
		{
			if (isPlayerActive)
			{
				SortData sortData = _musicSelect.GetSortData(currentSortTarget);
				_normalChainList.ValueChange(sortData.SortTypeName, "", _musicSelect.GetSortValueSprite(currentSortTarget));
			}
		}

		public void SetValueChange(string value, string valueDetails, Sprite valueSprite)
		{
			_normalChainList.ValueChange(value, valueDetails, valueSprite);
		}

		public void SetOptionPreview(OptionCategoryID category, int optionIndex, float speed)
		{
			_normalChainList.SetSpeed(category, optionIndex, speed);
		}

		public void SetOptionSlideSpeed(int optionValue)
		{
			_normalChainList.SetSlideSpeedOptionValue(optionValue);
		}

		public void SetOptionHide()
		{
			_normalChainList.Hide();
		}

		public void SetCharacterSelect()
		{
			Main.alpha = 0f;
			_menuChainList.RemoveAll();
			_buttonController.SetVisible(false, 2, 5);
			_difficultyContoroller.gameObject.SetActive(value: false);
		}

		public void OutGenreTab()
		{
			_genreTabController.PlayOutAnimation();
		}

		public void RetrunCharacterSelect()
		{
			Main.alpha = 1f;
		}

		public void PressedTouchPanel(InputManager.TouchPanelArea area, bool isLongTouch = false, bool toOut = false)
		{
			switch (area)
			{
			case InputManager.TouchPanelArea.B4:
				_menuChainList.PressedButton(Direction.Right);
				_normalChainList.Preseedbutton(Direction.Right, isLongTouch, toOut);
				break;
			case InputManager.TouchPanelArea.B5:
				_menuChainList.PressedButton(Direction.Left);
				_normalChainList.Preseedbutton(Direction.Left, isLongTouch, toOut);
				break;
			}
		}

		public void SetVisibleCardTouchButton(bool isVisible, InputManager.TouchPanelArea area)
		{
			if (isPlayerActive)
			{
				switch (area)
				{
				case InputManager.TouchPanelArea.B4:
					_normalChainList.SetVisibleButton(isVisible, Direction.Right);
					break;
				case InputManager.TouchPanelArea.B5:
					_normalChainList.SetVisibleButton(isVisible, Direction.Left);
					break;
				}
			}
		}

		public void OptionPreviewPressed(OptionCategoryID category, int optionIndex)
		{
			_normalChainList.PressedPreview(category, optionIndex);
		}

		public void PressedButton(InputManager.ButtonSetting button)
		{
			_buttonController.Pressed(button);
		}

		public void SetCharacterSelectMessage(bool isActive, string message)
		{
			_menuChainList.SetCharacterSelectMessage(isActive, message);
		}

		public bool isRankSort()
		{
			return _musicSelect.CategorySortSetting == SortTabID.Rank;
		}

		public LongMusicCautionController GetLongMusicCautionController()
		{
			return _longMusicCautionController;
		}

		public void CheckLongMusicCaution()
		{
			if (!IsActive() || GameManager.IsKaleidxScopeMode)
			{
				return;
			}
			if (_musicSelect.CanPlayMusic())
			{
				MusicSelectProcess.MusicSelectData music = _musicSelect.GetMusic(0);
				if (Singleton<DataManager>.Instance.IsLong(music.MusicData.longMusic))
				{
					_longMusicCautionController.SetVisable(visable: true);
					_longMusicCautionController.PlayAnimation(LongMusicCautionController.AnimState.In);
				}
				else
				{
					_longMusicCautionController.SetVisable(visable: false);
				}
			}
			else
			{
				_longMusicCautionController.SetVisable(visable: false);
			}
		}

		public void ChangeOptionCard(OptionKindID kind)
		{
			_menuChainList.ChangeOptionCard(kind);
		}

		public void UpdateDispRate(OptionDisprateID dispRate)
		{
			_musicSelect.SendMessage(new Message(ProcessType.CommonProcess, 30006, monitorIndex, dispRate));
		}

		public void UpdateAppealFrame(OptionAppealID appeal)
		{
			_musicSelect.SendMessage(new Message(ProcessType.CommonProcess, 30008, monitorIndex, appeal));
		}

		public void ActivateMaintenanceInformation(bool isActive)
		{
			_musicSelect.SendMessage(new Message(ProcessType.PleaseWaitProcess, 45001, isActive));
		}

		public void SetConnectMember()
		{
			_menuChainList.SetConnectMember();
		}

		public void SetMenuReset()
		{
			_musicChainList.gameObject.SetActive(value: false);
			_normalChainList.gameObject.SetActive(value: false);
			_menuChainList.gameObject.SetActive(value: true);
			_genreChainList.gameObject.SetActive(value: false);
			_menuChainList.Deploy();
			_menuChainList.Positioning(isImmediate: true);
		}

		public void SetConnectingInfo(Texture2D[] textureList, string[] playerNumList, string[] playerNameList)
		{
			if (isPlayerActive)
			{
				_connectMatchingController.SetConnectingInfo(textureList, playerNumList, playerNameList);
			}
		}

		public void SetCancelInfo()
		{
			if (isPlayerActive)
			{
				_connectMatchingController.SetCancelInfo();
			}
		}

		public void SetConnectCancelWarning()
		{
			_infoButtonController.SetVisible(true, InputManager.ButtonSetting.Button04, InputManager.ButtonSetting.Button05);
			SetBlur(isActive: true);
		}

		public void CloseConnectCancelWarning()
		{
			_infoButtonController.SetVisible(false, InputManager.ButtonSetting.Button04, InputManager.ButtonSetting.Button05);
			SetBlur(isActive: false);
		}

		public void SetForceStartWarning()
		{
			_infoButtonController.SetVisible(true, InputManager.ButtonSetting.Button04, InputManager.ButtonSetting.Button05);
			SetBlur(isActive: true);
		}

		public void CloseForceStartWarning()
		{
			_infoButtonController.SetVisible(false, InputManager.ButtonSetting.Button04, InputManager.ButtonSetting.Button05);
			SetBlur(isActive: false);
		}

		public void SetOptionSummary(UserOption option)
		{
			int num = 0;
			OptionSummaryData[] summary = _summary;
			foreach (OptionSummaryData optionSummaryData in summary)
			{
				_optionSummary.SetOptionData(num, option.GetOptionName(optionSummaryData.Category, optionSummaryData.Index), option.GetOptionValue(optionSummaryData.Category, optionSummaryData.Index));
				num++;
			}
		}

		public void SetSpeed(string speed)
		{
			_menuChainList.SetSpeed(speed);
		}

		public void SetDetils(string mirror, string trackSkip)
		{
			_menuChainList.SetDetils(mirror, trackSkip);
		}

		public void UpdateActiveSuggestOption()
		{
			_menuChainList.UpdateActiveSuggestOption();
		}

		public void SetVisibleOptionSummary(bool isVisible)
		{
			_optionSummary.gameObject.SetActive(isVisible);
		}

		public void OnStartMusicSelect()
		{
			if (!isPlayerActive)
			{
				return;
			}
			if (_currentCoroutine != null)
			{
				StopCoroutine(_currentCoroutine);
				_currentCoroutine = null;
			}
			_musicChainList.RemoveAll();
			_menuChainList.RemoveAll();
			_normalChainList.RemoveAll();
			_genreChainList.RemoveAll();
			int num = (_musicSelect.IsLevelTab() ? _musicSelect.GetDifficultyByLevel(0) : _musicSelect.GetCurrentDifficulty(monitorIndex));
			if (_musicSelect.IsExtraFolder(0))
			{
				num = _musicSelect.GetDifficultyByLevel(0);
			}
			_buttonController.SetVisible(true, 2, 5);
			SetVisibleOptionSummary(isVisible: false);
			if (_isStartPlay)
			{
				_musicChainList.gameObject.SetActive(value: true);
				_normalChainList.gameObject.SetActive(value: false);
				_menuChainList.gameObject.SetActive(value: false);
				_genreChainList.gameObject.SetActive(value: false);
				_musicChainList.DeployMusicList();
				_musicChainList.Play();
			}
			MusicSelectProcess.MusicSelectData music = _musicSelect.GetMusic(0);
			if (music != null)
			{
				Notes notes = music.ScoreData[num];
				SetUpperMusicInfo(music, notes, num);
				if (!_musicSelect.IsConnectionFolder() && music.isEnable[num])
				{
					_buttonController.ChangeButtonImage(InputManager.ButtonSetting.Button04, 5);
				}
			}
			_difficultyContoroller.gameObject.SetActive(value: true);
			_difficultyContoroller.SetRemasterEnable(_musicSelect.IsRemasterEnable());
			if (!_musicSelect.IsUtageMusicFolder())
			{
				_difficultyContoroller.DifficultyBaseIn();
			}
			if (_musicSelect.IsExtraFolder(0))
			{
				if (!_musicSelect.IsUtageMusicFolder())
				{
					_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num, isButtonChange: false);
				}
			}
			else if (_musicSelect.IsRandomIndex())
			{
				num = _musicSelect.GetCurrentDifficulty(monitorIndex);
				_difficultyContoroller.SetDifficultyExtra((MusicDifficultyID)num, isButtonChange: false);
			}
			else
			{
				_difficultyContoroller.SetDifficulty((MusicDifficultyID)num);
			}
			_selectorBgController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num);
			_festaSelectorController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : num);
			SetSideMessage(CommonMessageID.Scroll_Music_Select.GetName());
			List<TabDataBase> list = new List<TabDataBase>();
			foreach (MusicSelectProcess.GenreSelectData item in _musicSelect.GenreSelectDataList[monitorIndex])
			{
				Sprite tabSprite = GetTabSprite(item);
				string tabString = getTabString(item);
				Color tabColor = getTabColor(item);
				list.Add(new TabDataBase(tabColor, tabSprite, tabString));
			}
			_genreTabController.PlayInAnimation();
			SetCompIconSprite();
			_genreTabController.SortType2Genre(list, 0);
			_genreTabController.Change(_musicSelect.CurrentCategorySelect);
			_genreSelectorBgController.AnimPlay(GenreBackgroundController.AnimationType.Out);
			int currentListIndex = _musicSelect.GetCurrentListIndex(monitorIndex);
			int currentCategoryMax = _musicSelect.GetCurrentCategoryMax(monitorIndex);
			if (Singleton<FestaManager>.Instance.IsFestaAppearance())
			{
				_festaSelectorController.gameObject.SetActive(value: true);
				_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.In);
			}
			else
			{
				_selectorBgController.gameObject.SetActive(value: true);
				_selectorBgController.Play(SelectorBackgroundController.AnimationType.In);
			}
			_selectorBgController.SetActiveIndicator(isActive: true);
			_selectorBgController.PrepareIndicator(currentListIndex, currentCategoryMax);
			_selectorBgController.UpdateIndicator(currentListIndex);
			_festaSelectorController.SetActiveIndicator(isActive: true);
			_festaSelectorController.PrepareIndicator(currentListIndex, currentCategoryMax);
			_festaSelectorController.UpdateIndicator(currentListIndex);
			_utageDecoBGController.SetActiveIndicator(isActive: true);
			_utageDecoBGController.PrepareIndicator(currentListIndex, currentCategoryMax);
			_utageDecoBGController.UpdateIndicator(currentListIndex);
			CheckFriendPointRankingView();
			CheckFestaInfoView();
			CheckPassTicketStatusView();
			CheckDifficultyBaseView();
			_musicPlayStatusController.SetActive(active: true);
			_musicPlayStatusController.SetType(_musicSelect.GetPlayStatus());
			_musicPlayStatusController.SetData(forceSet: true);
		}

		public void OnStartGenreSelect()
		{
			if (isPlayerActive)
			{
				if (_currentCoroutine != null)
				{
					StopCoroutine(_currentCoroutine);
					_currentCoroutine = null;
				}
				_genreTabController.PlayOutAnimation();
				_musicChainList.RemoveAll();
				_menuChainList.RemoveAll();
				_normalChainList.RemoveAll();
				_genreChainList.RemoveAll();
				_buttonController.SetVisible(true, 3);
				_buttonController.SetVisible(false, 4);
				SetVisibleOptionSummary(isVisible: false);
				if (_isStartPlay)
				{
					_musicChainList.gameObject.SetActive(value: false);
					_normalChainList.gameObject.SetActive(value: false);
					_menuChainList.gameObject.SetActive(value: false);
					_genreChainList.gameObject.SetActive(value: true);
					_genreChainList.DeployGenreList();
					_genreChainList.Play();
				}
				_buttonController.ChangeButtonImage(InputManager.ButtonSetting.Button04, 5);
				DifficultyButtonCheck();
				_difficultyContoroller.gameObject.SetActive(value: true);
				_difficultyContoroller.SetRemasterEnable(enable: true);
				_difficultyContoroller.DifficultyBaseIn();
				_difficultyContoroller.SetDifficulty((MusicDifficultyID)_musicSelect.GetCurrentDifficulty(monitorIndex));
				SetSideMessage(CommonMessageID.Scroll_Category_Select.GetName());
				_selectorBgController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : _musicSelect.GetCurrentDifficulty(monitorIndex));
				_selectorBgController.Play(SelectorBackgroundController.AnimationType.Out);
				_festaSelectorController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : _musicSelect.GetCurrentDifficulty(monitorIndex));
				_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.Out);
				_utageDecoBGController.SetAnim(UtageDecoBG.Anim.Out);
				_genreSelectorBgController.AnimPlay(GenreBackgroundController.AnimationType.In);
				_genreSelectorBgController.AnimPlay(GenreBackgroundController.AnimationType.Loop);
				if (_musicSelect.IsUtageMusicFolder())
				{
					_genreSelectorBgController.AnimPlay(GenreBackgroundController.AnimationType.ChangeOut);
				}
				int num = _musicSelect.GenreSelectDataList[base.MonitorIndex].Count;
				if (!GameManager.IsFreedomMode)
				{
					num--;
				}
				if (_musicSelect.CurrentCategorySelect != num - 1)
				{
					_buttonController.SetVisible(true, 2);
				}
				if (_musicSelect.CurrentCategorySelect != 0)
				{
					_buttonController.SetVisible(true, 5);
				}
				if (_musicSelect.CurrentCategorySelect != num - 1)
				{
					_buttonController.SetVisible(true, 2);
				}
				if (_musicSelect.CurrentCategorySelect != 0)
				{
					_buttonController.SetVisible(true, 5);
				}
				_genreSelectorBgController.InitIndicator(num);
				_selectorBgController.SetActiveIndicator(isActive: false);
				_festaSelectorController.SetActiveIndicator(isActive: false);
				_utageDecoBGController.SetActiveIndicator(isActive: false);
				_genreSelectorBgController.MoveIndicator(_musicSelect.CurrentCategorySelect);
				_genreSelectorBgController.SetSampleImage(_musicSelect.GetGenreTextureList());
				FadeOutFriendPointRankingView();
				FadeOutFestaInfoView();
				FadeOutPassTicketStatusView();
				_musicPlayStatusController.SetActive(active: false);
			}
		}

		public void OnStartDifficultySelect(MusicDifficultyID selectDifficulty, Action<MusicSelectMonitor> buttonCheck)
		{
			if (isPlayerActive)
			{
				if (_currentCoroutine != null)
				{
					StopCoroutine(_currentCoroutine);
					_currentCoroutine = null;
				}
				_currentCoroutine = StartCoroutine(OnStartDifficultySelectCoroutine(selectDifficulty, buttonCheck));
			}
		}

		private IEnumerator OnStartDifficultySelectCoroutine(MusicDifficultyID selectDifficulty, Action<MusicSelectMonitor> buttonCheck)
		{
			_buttonController.SetVisible(true, InputManager.ButtonSetting.Button05);
			_buttonController.ChangeButtonImage(InputManager.ButtonSetting.Button04, 5);
			_difficultyContoroller.DifficultyBaseIn();
			_difficultyContoroller.SetButtonVisible(isVisible: false);
			_difficultyContoroller.SetButtonVisible(isVisible: false, selectDifficulty);
			_selectorBgController.SetActiveIndicator(isActive: false);
			_festaSelectorController.SetActiveIndicator(isActive: false);
			_utageDecoBGController.SetActiveIndicator(isActive: false);
			_musicChainList.gameObject.SetActive(value: true);
			_normalChainList.gameObject.SetActive(value: false);
			_menuChainList.gameObject.SetActive(value: false);
			_genreChainList.gameObject.SetActive(value: false);
			_musicChainList.DeployDifficulty(selectDifficulty);
			_selectorBgController.Play(SelectorBackgroundController.AnimationType.OutSelect);
			_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.OutSelect);
			_buttonController.SetVisible(false, 2, 5, 1, 6);
			FadeOutFriendPointRankingView();
			FadeOutFestaInfoView();
			FadeOutPassTicketStatusView();
			_musicPlayStatusController.SetActive(active: false);
			yield return new WaitForSeconds(1f);
			buttonCheck(this);
			if (_musicSelect.RandomSelected)
			{
				SetRivalScore();
			}
			SetActiveRivalData(IsViewRivalScore());
			_currentCoroutine = null;
		}

		public void OnBackDifficultySelect()
		{
			if (isPlayerActive)
			{
				_selectorBgController.Play(SelectorBackgroundController.AnimationType.OutBack);
				_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.OutBack);
			}
		}

		public void OnStartUtageDifficultySelect(MusicDifficultyID selectDifficulty, Action<MusicSelectMonitor> buttonCheck)
		{
			if (isPlayerActive)
			{
				if (_currentCoroutine != null)
				{
					StopCoroutine(_currentCoroutine);
					_currentCoroutine = null;
				}
				MusicData musicData = _musicSelect.GetMusic(0).MusicData;
				ShowUtageCommentView();
				ResetUtageCommentPosition();
				SetUtageCommentText(musicData.comment);
				ShowUtageFixedOption(musicData.fixedOptions);
				SetUtageFixedOption(musicData.fixedOptions);
				_currentCoroutine = StartCoroutine(OnStartUtageDifficultySelectCoroutine(selectDifficulty, buttonCheck));
			}
		}

		private IEnumerator OnStartUtageDifficultySelectCoroutine(MusicDifficultyID selectDifficulty, Action<MusicSelectMonitor> buttonCheck)
		{
			_buttonController.SetVisible(true, InputManager.ButtonSetting.Button05);
			_buttonController.ChangeButtonImage(InputManager.ButtonSetting.Button04, 5);
			_selectorBgController.SetActiveIndicator(isActive: false);
			_festaSelectorController.SetActiveIndicator(isActive: false);
			_utageDecoBGController.SetActiveIndicator(isActive: false);
			_musicChainList.gameObject.SetActive(value: true);
			_normalChainList.gameObject.SetActive(value: false);
			_menuChainList.gameObject.SetActive(value: false);
			_genreChainList.gameObject.SetActive(value: false);
			_musicChainList.DeployUtageDifficulty(selectDifficulty);
			_buttonController.SetVisible(false, 2, 5, 1, 6);
			_musicPlayStatusController.SetActive(active: false);
			yield return new WaitForSeconds(1f);
			buttonCheck(this);
			_currentCoroutine = null;
		}

		public void OnBackUtageDifficultySelect()
		{
			if (isPlayerActive)
			{
				HideUtageCommentView();
				HideUtageFixedOption();
				_utageDecoBGController.SetAnim(UtageDecoBG.Anim.OutBack);
			}
		}

		public void OnStartMenuSelect(Action<MusicSelectMonitor> onAction)
		{
			if (isPlayerActive)
			{
				if (_currentCoroutine != null)
				{
					StopCoroutine(_currentCoroutine);
					_currentCoroutine = null;
				}
				_buttonController.SetVisible(false, 1, 6, 2, 3, 4, 5);
				_normalChainList.RemoveAll();
				SetSideMessage(CommonMessageID.Scroll_Play_Setting.GetName());
				_currentCoroutine = StartCoroutine(OnStartMenuSelectCoroutine(onAction));
			}
		}

		private IEnumerator OnStartMenuSelectCoroutine(Action<MusicSelectMonitor> onAction)
		{
			_musicChainList.RemoveOut(this);
			_selectorBgController.Play(SelectorBackgroundController.AnimationType.OutSelect);
			_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.OutSelect);
			_kaleidxScopeDecoBG.PlayAnimation(KaleidxScopeDecoBG.AnimState.OutSelect);
			_selectorBgController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : _musicSelect.DifficultySelectIndex[monitorIndex]);
			_festaSelectorController.SetBackgroundColor(_musicSelect.IsUtageMusicFolder() ? 9 : _musicSelect.DifficultySelectIndex[monitorIndex]);
			_difficultyContoroller.DifficultyBaseOut();
			_musicChainList.gameObject.SetActive(value: false);
			_normalChainList.gameObject.SetActive(value: false);
			_menuChainList.gameObject.SetActive(value: true);
			_genreChainList.gameObject.SetActive(value: false);
			_isViewSpecialEffect = false;
			if (GameManager.IsKaleidxScopeMode)
			{
				_isViewSpecialEffect = Singleton<KaleidxScopeManager>.Instance.IsViewSpecialAnimation();
				Singleton<KaleidxScopeManager>.Instance.SetIsWatchSpecialAnim(_isViewSpecialEffect);
			}
			yield return new WaitForSeconds(0.26f);
			_menuChainList.Deploy();
			_menuChainList.Positioning(isImmediate: true, isAnimation: true);
			_menuChainList.Play();
			if (_isViewSpecialEffect)
			{
				_musicSelect.SetInputLockInfo(base.MonitorIndex, 4500f);
				_menuChainList.StartKaleidThirdTrackAnim(PlayPreviewKaleidScopeLastTrack, PlaySEKaleidScopeLastTrack);
			}
			yield return new WaitForSeconds(0.74f);
			onAction?.Invoke(this);
			if (_isViewSpecialEffect)
			{
				Singleton<KaleidxScopeManager>.Instance.SetIsWatchedSpecialAnim(_isViewSpecialEffect);
			}
			yield return new WaitForSeconds(0.2f);
			CheckLongMusicCaution();
			_currentCoroutine = null;
		}

		private void PlayPreviewKaleidScopeLastTrack()
		{
			if (Singleton<KaleidxScopeManager>.Instance.IsSpecialEvent())
			{
				SoundManager.PlayBGM(Cue.BGM_KALEID_SELECT_BLACK, 2);
			}
			else
			{
				_musicSelect.ChangeBGM();
			}
		}

		private void PlaySEKaleidScopeLastTrack()
		{
			if (Singleton<KaleidxScopeManager>.Instance.IsSpecialMusicTrack())
			{
				SoundManager.PlaySE(Cue.SE_KALEID_3TRACK_NOISE, base.MonitorIndex);
			}
			else
			{
				SoundManager.PlaySE(Cue.SE_KALEID_3TRACK, base.MonitorIndex);
			}
		}

		public void OnBackMenuSelect()
		{
			if (isPlayerActive)
			{
				HideUtageCommentView();
				HideUtageFixedOption();
				_longMusicCautionController.SetVisable(visable: false);
				_selectorBgController.Play(SelectorBackgroundController.AnimationType.OutBack);
				_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.OutBack);
				_utageDecoBGController.SetAnim(UtageDecoBG.Anim.OutBack);
				_menuChainList.RemoveOut(this);
			}
		}

		public void SetOptionCard(Action action)
		{
			if (_currentCoroutine != null)
			{
				StopCoroutine(_currentCoroutine);
				_currentCoroutine = null;
			}
			_buttonController.SetVisible(false, 2, 4, 5);
			SetSideMessage(CommonMessageID.Scroll_Option.GetName());
			_currentCoroutine = StartCoroutine(SetOptionCardCoroutine(action));
			List<TabDataBase> list = new List<TabDataBase>();
			for (OptionCategoryID optionCategoryID = OptionCategoryID.SpeedSetting; optionCategoryID < OptionCategoryID.End; optionCategoryID++)
			{
				Sprite sprite = _optionSprite[(int)optionCategoryID];
				string title = optionCategoryID.GetName();
				Color baseColor = Utility.ConvertColor(optionCategoryID.GetMainColor());
				list.Add(new TabDataBase(baseColor, sprite, title));
			}
			_genreTabController.PlayInAnimation();
			_genreTabController.SetLeftIcon(null);
			_genreTabController.SetRightIcon(null);
			_genreTabController.SortType2Genre(list, 0);
			_genreTabController.Change(0);
		}

		private IEnumerator SetOptionCardCoroutine(Action action)
		{
			_selectorBgController.Play(SelectorBackgroundController.AnimationType.OutSelect);
			_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.OutSelect);
			_utageDecoBGController.SetAnim(UtageDecoBG.Anim.OutSelect);
			_kaleidxScopeDecoBG.PlayAnimation(KaleidxScopeDecoBG.AnimState.OutSelect);
			_menuChainList.RemoveOut(this);
			yield return new WaitForSeconds(0.68f);
			_selectorBgController.SetBackgroundColor(7);
			_festaSelectorController.SetBackgroundColor(7);
			_musicChainList.gameObject.SetActive(value: false);
			_normalChainList.gameObject.SetActive(value: true);
			_menuChainList.gameObject.SetActive(value: false);
			_genreChainList.gameObject.SetActive(value: false);
			FadeOutFriendPointRankingView();
			FadeOutFestaInfoView();
			FadeOutPassTicketStatusView();
			yield return new WaitForSeconds(0.3f);
			_normalChainList.OptionDeploy();
			_normalChainList.Play();
			_buttonController.SetVisible(true, 0, 2, 5, 7);
			action();
			_currentCoroutine = null;
		}

		public void OnGameStartWait()
		{
			_menuChainList.PlayOut();
			SetCourseStart();
			_selectorBgController.Play(SelectorBackgroundController.AnimationType.InSelect);
			_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.InSelect);
			_buttonController.SetVisible(false, 0, 1, 2, 3, 4, 5, 6, 7);
			_longMusicCautionController.SetVisable(visable: false);
		}

		public void OnGameStart()
		{
			if (isPlayerActive)
			{
				_buttonController.SetVisible(false, 0, 1, 2, 3, 4, 5, 6, 7);
				_passTicketStatus.FadeOut();
				_musicPlayStatusController.SetActive(active: false);
				SetTargetRateActive(active: false);
				_musicChainList.RemoveOut(this);
				_genreTabController.PlayOutAnimation();
				_difficultyContoroller.DifficultyBaseOut();
				_genreChainList.RemoveOut(this);
				_menuChainList.RemoveOut(this);
				_normalChainList.RemoveOut(this);
				SetChallengeBGGameStart();
				SetUtageSelecterBGGameStart();
				SetCourseStart();
				_genreSelectorBgController.AnimPlay(GenreBackgroundController.AnimationType.Out);
				_selectorBgController.Play(SelectorBackgroundController.AnimationType.Out);
				_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.Out);
				_utageDecoBGController.SetAnim(UtageDecoBG.Anim.Out);
				_kaleidxScopeDecoBG.PlayAnimation(KaleidxScopeDecoBG.AnimState.Out);
				HideUtageCommentView();
				HideUtageFixedOption();
				if (GameManager.IsKaleidxScopeMode)
				{
					_kaleidxScopeMessageInfoController.PlayAnimation(KaleidxScopeMessageInfoController.AnimState.Out);
				}
				SetGhostJumpHide();
				FadeOutFriendPointRankingView();
				FadeOutFestaInfoView();
				Singleton<SoundCtrl>.Instance.DetachAnalyzerFromExPlayer();
				Singleton<SoundCtrl>.Instance.DisposeAnalyzer();
			}
		}

		public void OnClientTimeOut()
		{
			if (isPlayerActive)
			{
				_genreTabController.PlayOutAnimation();
				_musicChainList.RemoveOut(this);
				_normalChainList.RemoveOut(this);
				_menuChainList.Deploy();
				_menuChainList.Positioning(isImmediate: true, isAnimation: true);
				_menuChainList.PlayOut();
			}
		}

		private void DifficultyButtonCheck()
		{
			MusicDifficultyID currentDifficulty = (MusicDifficultyID)_musicSelect.GetCurrentDifficulty(monitorIndex);
			_buttonController.SetVisible(currentDifficulty != MusicDifficultyID.Strong, 1);
			_buttonController.SetVisible(currentDifficulty != MusicDifficultyID.Basic, 6);
		}

		public void PlayFreedomModeTimeUp()
		{
			StartCoroutine(FreedomModeTimeUpCoroutine());
		}

		private IEnumerator FreedomModeTimeUpCoroutine()
		{
			_selectorBgController.Play(SelectorBackgroundController.AnimationType.Out);
			_festaSelectorController.PlayAnimation(FestaSelectorController.AnimState.Out);
			_utageDecoBGController.SetAnim(UtageDecoBG.Anim.Out);
			_menuChainList.RemoveOut(this);
			_normalChainList.RemoveOut(this);
			_musicChainList.RemoveOut(this);
			_genreChainList.RemoveOut(this);
			_buttonController.SetVisible(false, 1, 2, 5, 6);
			_freedomModeTimeUpAnimator.gameObject.SetActive(value: true);
			_freedomModeTimeUpAnimator.Play(Animator.StringToHash("In"));
			yield return new WaitForEndOfFrame();
			float length = _freedomModeTimeUpAnimator.GetCurrentAnimatorStateInfo(0).length;
			yield return new WaitForSeconds(length);
			_freedomModeTimeUpAnimator.Play(Animator.StringToHash("Loop"));
		}

		public void PlayFreedomModeOut()
		{
			StartCoroutine(FreedomModeTimeUpOutCoroutine());
		}

		private IEnumerator FreedomModeTimeUpOutCoroutine()
		{
			_freedomModeTimeUpAnimator.Play(Animator.StringToHash("Out"));
			yield return new WaitForEndOfFrame();
			float length = _freedomModeTimeUpAnimator.GetCurrentAnimatorStateInfo(0).length;
			yield return new WaitForSeconds(length);
			_freedomModeTimeUpAnimator.gameObject.SetActive(value: false);
		}

		public void SetRecruitInfo(string path)
		{
			if (isPlayerActive)
			{
				_connectMatchingController.SetRecritInfo(_assetManager.GetJacketThumbTexture2D(path));
			}
		}

		public void FadeInTrial2pInfoView(int index)
		{
			if (!isPlayerActive)
			{
				_trial2pInfo.FadeIn(index);
			}
		}

		public void FadeOutTrial2pInfoView()
		{
			if (!isPlayerActive)
			{
				_trial2pInfo.FadeOut();
			}
		}
	}
}
