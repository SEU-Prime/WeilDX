using System.Collections.Generic;
using System.Linq;
using DB;
using IO;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace Monitor
{
	public class TrackStartMonitor : MonitorBase
	{
		public enum TrackStartType
		{
			Normal,
			Versus,
			BossBattle,
			Challenge,
			Course,
			Utage,
			KaleidxScope,
			End
		}

		private enum SubMonitorState
		{
			None,
			ChallengeFadeIn,
			ChallengeAction,
			Finish,
			End
		}

		[SerializeField]
		private SpriteCounter _trackNumber;

		[SerializeField]
		private SpriteCounter _bossTrackNumber;

		[SerializeField]
		private SpriteCounter _utageTrackNumber;

		[SerializeField]
		private SpriteCounter _festaTrackNumber;

		[SerializeField]
		[Header("通常用データ")]
		private GameObject _normalNextTrack;

		[SerializeField]
		private MultipleImage _musicBaseImage;

		[SerializeField]
		private MultipleImage _musicTabImage;

		[SerializeField]
		private GameObject[] _musicTabObj;

		[SerializeField]
		private GameObject _utage2PScoreMark;

		[SerializeField]
		private TextMeshProUGUI _utageText;

		[SerializeField]
		private GameObject _utageQuestionSingleDigit;

		[SerializeField]
		private GameObject _utageQuestionDoubleDigit;

		[SerializeField]
		private RawImage _jacket;

		[SerializeField]
		private CustomTextScroll _musicName;

		[SerializeField]
		private CustomTextScroll _artistName;

		[SerializeField]
		[Header("難易度レベル")]
		private SpriteCounter _difficultySingle;

		[SerializeField]
		private SpriteCounter _difficultyDouble;

		[SerializeField]
		private Image _levelTextImage;

		[SerializeField]
		[Header("レベル画像")]
		private List<ResultMonitor.SpriteSheet> _musicLevelSpriteSheets;

		[SerializeField]
		[Header("バーサス用データ")]
		private GameObject _vsNextTrack;

		[SerializeField]
		[Header("通常戦")]
		private UserInformationController _upInfo;

		[SerializeField]
		private UserInformationController _downInfo;

		[SerializeField]
		[Header("ボス戦")]
		private UserInformationController _bossUpInfo;

		[SerializeField]
		private UserInformationController _bossDownInfo;

		[SerializeField]
		[Header("再生タイムライン")]
		private PlayableAsset _normalPlayable;

		[SerializeField]
		private PlayableAsset _vslPlayable;

		[SerializeField]
		private PlayableAsset _bossPlayable;

		[SerializeField]
		private GameObject _haveDirectorObject;

		private PlayableDirector _director;

		[SerializeField]
		[Header("LIFE")]
		private Animator _challengeObject;

		[SerializeField]
		private SpriteCounter _lifeNum;

		[SerializeField]
		private Animator _otohime01;

		[SerializeField]
		private Animator _otohime02;

		[SerializeField]
		[Header("コースモード")]
		private GameObject _originalCourseTS;

		[SerializeField]
		private Transform _courseTSTransform;

		private CourseTrackStart _courseTrackStart;

		[SerializeField]
		[Header("Prefab挿入NULL")]
		private GameObject _derakkumaRoot;

		[SerializeField]
		private GameObject _bossDerakkumaRoot;

		[SerializeField]
		private GameObject _utageBackgroundRoot;

		[SerializeField]
		private GameObject _festaBackgroundRoot;

		[SerializeField]
		[Header("外部Prefab")]
		private GameObject _originalDerakkuma;

		[SerializeField]
		private GameObject _utageBackgroundPrefab;

		[SerializeField]
		private GameObject _festaBackgroundPrefab;

		[SerializeField]
		[Header("表示制御")]
		private GameObject _normalBackground;

		[SerializeField]
		private GameObject _utageBackground;

		[SerializeField]
		private GameObject _festaBackground;

		[SerializeField]
		[Header("ロング")]
		private GameObject _longMusicObject;

		private AssetManager _assetManager;

		private const string DetakkmaTrackName = "DerakkumaTrack";

		[SerializeField]
		private string _vsVoiceName;

		[SerializeField]
		private string _ifWinUpTrackName;

		[SerializeField]
		private string _ifWinUpVoiceName;

		[SerializeField]
		private string _ifLoseDownTrackName;

		[SerializeField]
		private string _ifLoseDownVoiceName;

		[Header("楽曲情報")]
		[SerializeField]
		private TimelineRoot _musicDetail;

		[SerializeField]
		[Header("カレイドスコープ")]
		private GameObject _kaleidxScopeBackground;

		[SerializeField]
		private KaleidxScopeTrackStartController kaleidxScopeTrackStartController;

		private FestaTrackStartController festaTrackStartController;

		public bool _isChallenge;

		public int _challenge_id = -1;

		private int _life = 100;

		private string _str = "";

		public bool _isCourse;

		private SubMonitorState _sub_state;

		public void SetLife()
		{
			string text = _life.ToString("D000");
			if (_life > 999)
			{
				text = "999";
			}
			_lifeNum.ChangeText(text);
			if (_life < 100)
			{
				_lifeNum.FrameList[2].Scale = 0f;
				_lifeNum.FrameList[0].RelativePosition.x = 52f;
				_lifeNum.FrameList[1].RelativePosition.x = 24f;
				if (_life < 10)
				{
					_lifeNum.FrameList[1].Scale = 0f;
					_lifeNum.FrameList[0].RelativePosition.x = 74f;
				}
			}
		}

		public override void Initialize(int monIndex, bool isActive)
		{
			base.Initialize(monIndex, isActive);
			if (IsActive())
			{
				MechaManager.LedIf[monIndex].ButtonLedReset();
			}
			if (!isActive)
			{
				Main.gameObject.SetActive(value: false);
				Sub.gameObject.SetActive(value: false);
				return;
			}
			if (_normalBackground != null) _normalBackground.SetActive(true);
			_director = _haveDirectorObject.GetComponent<PlayableDirector>();
			_director.Play();
			_director.Pause();
			_director.time = 0.0;
			_trackNumber.ChangeText(GameManager.MusicTrackNumber.ToString().PadLeft(2, ' '));
			_bossTrackNumber.ChangeText(GameManager.MusicTrackNumber.ToString().PadLeft(2, ' '));
			_utageTrackNumber.ChangeText(GameManager.MusicTrackNumber.ToString().PadLeft(2, ' '));
			_festaTrackNumber.ChangeText(GameManager.MusicTrackNumber.ToString().PadLeft(2, ' '));
			_courseTrackStart = Object.Instantiate(_originalCourseTS, _courseTSTransform).GetComponent<CourseTrackStart>();
			_courseTrackStart.Initialize();
			_isChallenge = false;
			if (GameManager.IsPerfectChallenge)
			{
				_isChallenge = true;
			}
			bool flag = false;
			if (_isChallenge)
			{
				int num = GameManager.SelectMusicID[monIndex];
				if (num > 0)
				{
					NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[num];
					for (int i = 0; i < notesWrapper.ChallengeDetail.Length; i++)
					{
						if (notesWrapper.ChallengeDetail[i].isEnable && notesWrapper.ChallengeDetail[i].startLife > 0)
						{
							_life = notesWrapper.ChallengeDetail[i].startLife;
							_challenge_id = notesWrapper.ChallengeDetail[i].challengeId;
							flag = true;
							break;
						}
					}
				}
				SetLife();
			}
			if (!flag)
			{
				_isChallenge = false;
			}
			_challengeObject.gameObject.transform.parent.gameObject.SetActive(value: false);
			_challengeObject.gameObject.SetActive(value: false);
			if (_isChallenge)
			{
				_str = "Lv_01";
				ChallengeData challengeData = Singleton<DataManager>.Instance.GetChallengeData(_challenge_id);
				int num2 = -1;
				if (_challenge_id > 0 && challengeData != null)
				{
					foreach (var item in challengeData.Relax.Select((ChallengeRelax value, int index) => new { value, index }))
					{
						if (item.value.Life == _life)
						{
							num2 = item.index + 1;
							break;
						}
					}
				}
				if (num2 > 0)
				{
					switch (num2)
					{
					case 1:
						_str = "Lv_01";
						break;
					case 2:
						_str = "Lv_02";
						break;
					case 3:
						_str = "Lv_03";
						break;
					case 4:
						_str = "Lv_04";
						break;
					case 5:
						_str = "Lv_05";
						break;
					}
				}
				else
				{
					if (_life >= 1)
					{
						_str = "Lv_01";
					}
					if (_life >= 10)
					{
						_str = "Lv_02";
					}
					if (_life >= 50)
					{
						_str = "Lv_03";
					}
					if (_life >= 100)
					{
						_str = "Lv_04";
					}
					if (_life >= 300)
					{
						_str = "Lv_05";
					}
				}
			}
			_isCourse = false;
			if (GameManager.IsCourseMode)
			{
				_isCourse = true;
			}
			bool flag2 = false;
			if (_isCourse)
			{
				string courseImage = Singleton<CourseManager>.Instance.GetCourseImage(CourseManager.ImageType.Title);
				if (courseImage != "")
				{
					Sprite sprite = Resources.Load<Sprite>(courseImage);
					if (sprite != null)
					{
						int id = Singleton<CourseManager>.Instance.GetCourseData().courseMode.id;
						int musicTrackNumber = (int)GameManager.MusicTrackNumber;
						int beforeRestLife = Singleton<CourseManager>.Instance.GetBeforeRestLife(monIndex);
						int restLife = Singleton<CourseManager>.Instance.GetRestLife(monIndex);
						_courseTrackStart.Prepare(sprite, id, beforeRestLife, restLife, musicTrackNumber);
						flag2 = true;
						_courseTrackStart.gameObject.SetActive(value: true);
					}
				}
			}
			if (!flag2)
			{
				_isCourse = false;
				_courseTrackStart.gameObject.SetActive(value: false);
			}
			if (GameManager.IsUtage)
			{
				Object.Instantiate(_utageBackgroundPrefab, _utageBackgroundRoot.transform);
				_normalBackground.SetActive(value: false);
				_utageBackground.SetActive(value: true);
			}
			else if (GameManager.IsKaleidxScopeMode)
			{
				_normalBackground.SetActive(value: false);
				_kaleidxScopeBackground.SetActive(value: true);
			}
			else if (Singleton<FestaManager>.Instance.IsFestaAppearance() && !GameManager.IsPerfectChallenge && !GameManager.IsCourseMode)
			{
				GameObject gameObject = Object.Instantiate(_festaBackgroundPrefab, _festaBackgroundRoot.transform);
				festaTrackStartController = gameObject.GetComponent<FestaTrackStartController>();
				_festaBackground.SetActive(value: false);
			}
			_sub_state = SubMonitorState.None;
		}

		public void SetAssetManager(AssetManager asset)
		{
			_assetManager = asset;
		}

		public void SetTrackStart(TrackStartType type)
		{
			_haveDirectorObject.SetActive(value: true);
			if (type == TrackStartType.BossBattle)
			{
				_bossDerakkumaRoot = Object.Instantiate(_originalDerakkuma, _bossDerakkumaRoot.transform);
			}
			else
			{
				_derakkumaRoot = Object.Instantiate(_originalDerakkuma, _derakkumaRoot.transform);
			}
			MusicData music = Singleton<DataManager>.Instance.GetMusic(GameManager.SelectMusicID[monitorIndex]);
			string text = "";
			string text2 = "";
			string text3 = "";
			int num = 0;
			string text4 = "0";
			if (Singleton<SpecialRomManager>.Instance.IsSpecialStage())
			{
				text = Singleton<SpecialRomManager>.Instance.GetJacketFileName();
				text2 = Singleton<SpecialRomManager>.Instance.GetSpecialTitle();
			}
			else
			{
				text = music.jacketFile;
				text2 = music.name.str;
			}
			text3 = music.artistName.str;
			num = music.notesData[GameManager.SelectDifficultyID[monitorIndex]].level;
			text4 = ((MusicLevelID)music.notesData[GameManager.SelectDifficultyID[monitorIndex]].musicLevelID).GetLevelNum();
			_jacket.texture = _assetManager.GetJacketTexture2D(text);
			_musicName.SetData(text2);
			_artistName.SetData(text3);
			foreach (TMPro.TextMeshProUGUI textMesh in _musicName.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true)) textMesh.text = text2;
			foreach (TMPro.TextMeshProUGUI textMesh in _artistName.GetComponentsInChildren<TMPro.TextMeshProUGUI>(true)) textMesh.text = text3;
			_musicBaseImage.ChangeSprite(GameManager.SelectDifficultyID[monitorIndex]);
			_musicDetail.Initialise(music, monitorIndex);
			SetLongMusicIcon(Singleton<DataManager>.Instance.IsLong(music.longMusic));
			int id = music.name.id;
			Sprite[] array = CommonPrefab.GetMusicLevelSprites(GameManager.SelectDifficultyID[monitorIndex]);
			if (id >= 100000)
			{
				array = CommonPrefab.GetUtageMusicLevelSprites();
				_musicBaseImage.ChangeSprite(10);
			}
			_difficultySingle.SetSpriteSheet(array);
			_difficultyDouble.SetSpriteSheet(array);
			_levelTextImage.sprite = array[14];
			if (num > 9)
			{
				_difficultyDouble.ChangeText(text4.PadRight(3));
				_difficultyDouble.gameObject.SetActive(value: true);
				_difficultySingle.gameObject.SetActive(value: false);
			}
			else if (num >= 0)
			{
				_difficultySingle.ChangeText(text4.PadRight(2));
				_difficultyDouble.gameObject.SetActive(value: false);
				_difficultySingle.gameObject.SetActive(value: true);
			}
			else
			{
				_difficultyDouble.ChangeText(text4.PadRight(3));
				_difficultyDouble.gameObject.SetActive(value: true);
				_difficultySingle.gameObject.SetActive(value: false);
			}
			if (id < 10000)
			{
				_musicTabImage.ChangeSprite(GameManager.SelectDifficultyID[monitorIndex]);
				_musicTabImage.transform.localScale = new Vector3(-1f, 1f, 1f);
				_musicTabObj[0].SetActive(value: false);
				_musicTabObj[1].SetActive(value: true);
				_musicTabObj[2].SetActive(value: false);
				_utageQuestionSingleDigit.SetActive(value: false);
				_utageQuestionDoubleDigit.SetActive(value: false);
			}
			else if (10000 < id && id < 20000)
			{
				_musicTabImage.ChangeSprite(GameManager.SelectDifficultyID[monitorIndex]);
				_musicTabImage.transform.localScale = new Vector3(1f, 1f, 1f);
				_musicTabObj[0].SetActive(value: true);
				_musicTabObj[1].SetActive(value: false);
				_musicTabObj[2].SetActive(value: false);
				_utageQuestionSingleDigit.SetActive(value: false);
				_utageQuestionDoubleDigit.SetActive(value: false);
			}
			else if (id >= 100000)
			{
				_musicTabImage.ChangeSprite(10);
				_musicTabImage.transform.localScale = new Vector3(1f, 1f, 1f);
				_musicTabObj[0].SetActive(value: true);
				_musicTabObj[1].SetActive(value: false);
				_musicTabObj[2].SetActive(value: true);
				_utage2PScoreMark.SetActive(music.utagePlayStyle == UtagePlayStyle.DoublePlayerScore);
				_utageText.text = music.utageKanjiName;
				if (num > 9)
				{
					_utageQuestionSingleDigit.SetActive(value: false);
					_utageQuestionDoubleDigit.SetActive(value: true);
				}
				else if (num >= 0)
				{
					_utageQuestionSingleDigit.SetActive(value: true);
					_utageQuestionDoubleDigit.SetActive(value: false);
				}
				else
				{
					_utageQuestionSingleDigit.SetActive(value: false);
					_utageQuestionDoubleDigit.SetActive(value: true);
				}
			}
			switch (type)
			{
			case TrackStartType.Normal:
				_director.playableAsset = _normalPlayable;
				if (Singleton<FestaManager>.Instance.IsFestaAppearance())
				{
					_normalBackground.SetActive(value: false);
					_festaBackground.SetActive(value: true);
					if (festaTrackStartController != null)
					{
						festaTrackStartController.PlayAnimation(FestaTrackStartController.AnimState.TrackStart);
						SoundManager.PlaySE(Cue.SE_TRACK_START_FESTA, monitorIndex);
					}
				}
				else
				{
					SoundManager.PlaySE(Cue.SE_TRACK_START_NORMAL, monitorIndex);
				}
				break;
			case TrackStartType.Versus:
			case TrackStartType.BossBattle:
			{
				_director.playableAsset = ((type == TrackStartType.Versus) ? _vslPlayable : _bossPlayable);
				MessageUserInformationData userData2 = new MessageUserInformationData(monitorIndex, _assetManager, Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).Detail, Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).Option.DispRate, isSubMonitor: false);
				UserGhost ghostToEnum = Singleton<GhostManager>.Instance.GetGhostToEnum(GameManager.SelectGhostID[monitorIndex]);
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
				if (type == TrackStartType.BossBattle)
				{
					_bossUpInfo.SetUserData(userData2);
					if (messageUserInformationData != null)
					{
						_bossDownInfo.SetUserData(messageUserInformationData);
					}
				}
				else
				{
					_upInfo.SetUserData(userData2);
					if (messageUserInformationData != null)
					{
						_downInfo.SetUserData(messageUserInformationData);
					}
				}
				bool isBoss = (monitorIndex == 0 && GameManager.SelectGhostID[monitorIndex] == GhostManager.GhostTarget.BossGhost_1P) || (monitorIndex == 1 && GameManager.SelectGhostID[monitorIndex] == GhostManager.GhostTarget.BossGhost_2P);
				int rivalRate = 0;
				if (ghostToEnum != null)
				{
					rivalRate = ghostToEnum.ClassValue;
				}
				UserUdemae.ChangeGrade changeGrade = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).RatingList.Udemae.CalcChangeGrade(rivalRate, isBoss);
				((TimelineAsset)_director.playableAsset).GetOutputTracks().First((TrackAsset c) => c.name == _ifWinUpTrackName).muted = changeGrade != UserUdemae.ChangeGrade.WinUp && changeGrade != UserUdemae.ChangeGrade.BossWinUp;
				((TimelineAsset)_director.playableAsset).GetOutputTracks().First((TrackAsset c) => c.name == _ifWinUpVoiceName).muted = changeGrade != UserUdemae.ChangeGrade.WinUp && changeGrade != UserUdemae.ChangeGrade.BossWinUp;
				((TimelineAsset)_director.playableAsset).GetOutputTracks().First((TrackAsset c) => c.name == _ifLoseDownTrackName).muted = changeGrade != UserUdemae.ChangeGrade.LoseDown;
				((TimelineAsset)_director.playableAsset).GetOutputTracks().First((TrackAsset c) => c.name == _ifLoseDownVoiceName).muted = changeGrade != UserUdemae.ChangeGrade.LoseDown;
				((TimelineAsset)_director.playableAsset).GetOutputTracks().First((TrackAsset c) => c.name == _vsVoiceName).muted = changeGrade != 0 && changeGrade != UserUdemae.ChangeGrade.BossStay;
				int num3 = 1;
				if (type != TrackStartType.BossBattle)
				{
					break;
				}
				foreach (TrackAsset outputTrack in ((TimelineAsset)_director.playableAsset).GetOutputTracks())
				{
					if (outputTrack.name.Contains("Boss_Track"))
					{
						int num4 = int.Parse(outputTrack.name.Remove(0, "Boss_Track_".Length));
						outputTrack.muted = num4 != num3;
					}
				}
				break;
			}
			case TrackStartType.Challenge:
				_director.playableAsset = _normalPlayable;
				_challengeObject.gameObject.transform.parent.gameObject.SetActive(value: true);
				_challengeObject.gameObject.SetActive(value: true);
				_challengeObject.Play("In", 0, 0f);
				_otohime01.Play("TrackStart_In", 0, 0f);
				_otohime02.Play("TrackStart_In", 0, 0f);
				SoundManager.PlaySE(Cue.SE_TRACK_START_DANGER_01, monitorIndex);
				_sub_state = SubMonitorState.ChallengeFadeIn;
				break;
			case TrackStartType.Course:
				_director.playableAsset = _normalPlayable;
				_courseTrackStart.gameObject.SetActive(value: true);
				_courseTrackStart.SetFadeInAnimation(monitorIndex);
				break;
			case TrackStartType.Utage:
				_director.playableAsset = _normalPlayable;
				SoundManager.PlaySE(Cue.SE_TRACK_START_UTAGE, monitorIndex);
				break;
			case TrackStartType.KaleidxScope:
			{
				KaleidxScopeTrackStartController.AnimState animState = ConvertGateIdToAnimState(Singleton<KaleidxScopeManager>.Instance.gateId);
				uint musicTrackNumber = GameManager.MusicTrackNumber;
				int restLife = Singleton<KaleidxScopeManager>.Instance.GetRestLife(monitorIndex);
				kaleidxScopeTrackStartController.PlayAnimation(animState);
				kaleidxScopeTrackStartController.SetAnimSpeed(1f);
				kaleidxScopeTrackStartController.SetTrackNum(musicTrackNumber);
				kaleidxScopeTrackStartController.SetLife(restLife);
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(base.MonitorIndex);
				KaleidxScopeManager.KaleidxScopePhase userKaleidxScopePhase = Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData);
				bool num2 = Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Boss) || Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Hope) || Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss);
				bool flag = userKaleidxScopePhase >= KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared && userKaleidxScopePhase < KaleidxScopeManager.KaleidxScopePhase.AllClear;
				if (num2 && flag)
				{
					SoundManager.PlaySE(Cue.SE_TRACK_START_KALEID_NOISE, monitorIndex);
				}
				else
				{
					SoundManager.PlaySE(Cue.SE_TRACK_START_KALEID, monitorIndex);
				}
				break;
			}
			}
			Animator component;
			switch (type)
			{
			default:
				component = _derakkumaRoot.GetComponent<Animator>();
				break;
			case TrackStartType.BossBattle:
				component = _bossDerakkumaRoot.GetComponent<Animator>();
				break;
			case TrackStartType.KaleidxScope:
				return;
			}
			Animator value = component;
			PlayableBinding playableBinding = _director.playableAsset.outputs.First((PlayableBinding c) => c.streamName == "DerakkumaTrack");
			_director.SetGenericBinding(playableBinding.sourceObject, value);
			_director.Play();
		}

		public bool IsEnd()
		{
			if (_isChallenge)
			{
				SubMonitorState sub_state = _sub_state;
				if (sub_state == SubMonitorState.ChallengeAction && IsEndAnim(_challengeObject))
				{
					_director.Stop();
					return true;
				}
			}
			else if (_isCourse)
			{
				if (_courseTrackStart._isEnd)
				{
					_director.Stop();
					return true;
				}
			}
			else if (GameManager.IsKaleidxScopeMode && kaleidxScopeTrackStartController.PlayEnded())
			{
				return true;
			}
			if (!isPlayerActive)
			{
				return true;
			}
			return _director.time >= _director.duration;
		}

		public override void ViewUpdate()
		{
			_musicName.ViewUpdate();
			_artistName.ViewUpdate();
			_upInfo.UpdateTextScroll();
			_downInfo.UpdateTextScroll();
			_bossUpInfo.UpdateTextScroll();
			_bossDownInfo.UpdateTextScroll();
			if (_isChallenge)
			{
				SubMonitorState sub_state = _sub_state;
				if (sub_state != SubMonitorState.ChallengeFadeIn)
				{
					_ = 2;
				}
				else if (IsEndAnim(_challengeObject))
				{
					_challengeObject.Play(_str, 0, 0f);
					_otohime01.Play("TrackStart_Lv", 0, 0f);
					_otohime02.Play("TrackStart_Lv", 0, 0f);
					_sub_state = SubMonitorState.ChallengeAction;
				}
			}
		}

		public bool IsEndAnim(Animator anim)
		{
			if (anim == null || anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
			{
				return true;
			}
			return false;
		}

		private KaleidxScopeTrackStartController.AnimState ConvertGateIdToAnimState(int gateId)
		{
			KaleidxScopeTrackStartController.AnimState result = KaleidxScopeTrackStartController.AnimState.Kaleidx_01;
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate != null)
			{
				result = ((kaleidxScopeGate.gateType != GateTypeID.LastBoss) ? ((KaleidxScopeTrackStartController.AnimState)kaleidxScopeGate.designDataId) : ((!Singleton<KaleidxScopeManager>.Instance.IsSpecialGate()) ? KaleidxScopeTrackStartController.AnimState.Kaleidx_11 : ((KaleidxScopeTrackStartController.AnimState)kaleidxScopeGate.designDataId)));
			}
			return result;
		}

		private void SetLongMusicIcon(bool longMusic)
		{
			if (GameManager.IsKaleidxScopeMode)
			{
				_longMusicObject.SetActive(value: false);
			}
			else
			{
				_longMusicObject.SetActive(longMusic);
			}
		}
	}
}
