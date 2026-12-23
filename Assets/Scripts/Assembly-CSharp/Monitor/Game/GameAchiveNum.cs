using System;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor.Game
{
	public class GameAchiveNum : MonoBehaviour
	{
		public enum AchiveColorEnum
		{
			UnderRankA,
			UnderRankSSS,
			UpperAP,
			End
		}

		public enum OrderColorEnum
		{
			VsWin,
			VsLose,
			End
		}

		[SerializeField]
		[Header("中央表示")]
		private MultipleImage _title;

		[SerializeField]
		private Animator _titleAnim;

		[SerializeField]
		private SpriteCounter _intNum;

		[SerializeField]
		[Header("中央でらっくスコア表示")]
		private MultipleImage _titleDxScore;

		[SerializeField]
		[Header("正数データセンタリングのためのずらし量(ソースコメント参照)")]
		private int _intXOffset;

		private SpriteCounter _intNumMain;

		[SerializeField]
		[Header("達成率表示整数部")]
		private SpriteCounter _floatNum;

		private SpriteCounter _floatNumMain;

		[SerializeField]
		[Header("達成率表示少数部")]
		private SpriteCounter _floatNumDenomi;

		private SpriteCounter _floatNumDenomiMain;

		private int _intCount;

		[SerializeField]
		[Header("達成率画像Obj")]
		private Image _achiveTiele;

		[SerializeField]
		[Header("SYNC表示")]
		private Image _titleSync;

		[SerializeField]
		[Header("SYNCデータセンタリングのためのずらし量")]
		private int _syncXOffset;

		[SerializeField]
		private SpriteCounter _syncNum;

		private SpriteCounter _syncNumMain;

		private int _syncCount;

		[SerializeField]
		[Header("VS表示")]
		private Image _titleVs;

		[SerializeField]
		[Header("VS表示 達成率差分整数部")]
		private SpriteCounter _achieveNum;

		private SpriteCounter _achieveNumMain;

		[SerializeField]
		[Header("VS表示 達成率差分小数部")]
		private SpriteCounter _achieveNumDenomi;

		private SpriteCounter _achieveNumDenomiMain;

		[SerializeField]
		[Header("VS表示 達成率差分順位")]
		private MultipleImage _achieveRank;

		[SerializeField]
		[Header("Life")]
		private GameObject _lifeObj;

		[SerializeField]
		private SpriteCounter _lifeNum;

		[SerializeField]
		[Header("CourseLife")]
		private GameObject _courseLifeObj;

		[SerializeField]
		private Transform _courseLifeTransform;

		private CourseLife _courseLife;

		[SerializeField]
		[Header("KaleidxScopeLife")]
		private GameObject _kaleidxScopeLifeObj;

		[SerializeField]
		private SpriteCounter _lifeNumKaleidxScope;

		[SerializeField]
		[Header("シャッター")]
		private Animator _shutter;

		[SerializeField]
		private KaleidxScopeShutterController _shutterKaleidxScope;

		private int _monitorIndex;

		private OptionCenterdisplayID _displayCenter;

		private OptionDispchainID _displayChain;

		private decimal _boarderAchiveS;

		private decimal _boarderAchiveSS;

		private decimal _boarderAchiveSSS;

		private decimal _boarderAchiveBest;

		private int _dxScoreMax;

		private int[] _dxScoreBorder = new int[6];

		private int _preData;

		private int _preSyncData;

		private decimal _preAchieveData;

		private int _preDxScoreData;

		private uint _preVsRank;

		private bool _isGhost;

		private int _dispDelayCount;

		private int _dispDelayCountForVs;

		private const int DISP_DELAY_FRAME = 3;

		private int _animCount;

		private const int WAIT_ANIM_COUNT = 30;

		private bool _isChallenge;

		private int _life = 100;

		private bool _isStartLifeZero;

		private bool _forceShutter;

		private bool _isCourse;

		private bool _isKaleidxScope;

		private bool _isExTrack;

		private bool _isCallShutter;

		private bool _isLifeTrackSkip;

		private int _startLife = 999;

		public void AllHide()
		{
			_shutter.gameObject.transform.parent.gameObject.SetActive(value: false);
			_shutter.gameObject.gameObject.SetActive(value: false);
			_lifeObj.gameObject.transform.parent.gameObject.SetActive(value: false);
			_lifeObj.gameObject.SetActive(value: false);
			_kaleidxScopeLifeObj.SetActive(value: false);
		}

		public GameObject GetKaleidxScopeLifeGauge()
		{
			return _kaleidxScopeLifeObj;
		}

		public void SetKaleidxScopeLife(int life, int startLife, int monitorIndex)
		{
			_life = life;
			_startLife = startLife;
			Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).SetLife((uint)life);
			Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).SetStartLife((uint)startLife);
		}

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

		public void SetCourseLife()
		{
			_courseLife.SetLife((uint)_life, isGame: true);
		}

		public void SetKaleidxScopeLife()
		{
			string text = _life.ToString("D000");
			if (_life > 999)
			{
				text = "999";
			}
			_lifeNumKaleidxScope.ChangeText(text);
			if (_life < 10)
			{
				_lifeNumKaleidxScope.FrameList[2].Scale = 0f;
				_lifeNumKaleidxScope.FrameList[1].Scale = 0f;
				_lifeNumKaleidxScope.FrameList[0].Scale = 1f;
				_lifeNumKaleidxScope.FrameList[0].RelativePosition.x = 74f;
			}
			else if (_life < 100)
			{
				_lifeNumKaleidxScope.FrameList[2].Scale = 0f;
				_lifeNumKaleidxScope.FrameList[0].RelativePosition.x = 47f;
				_lifeNumKaleidxScope.FrameList[1].RelativePosition.x = 29f;
				_lifeNumKaleidxScope.FrameList[0].Scale = 1f;
				_lifeNumKaleidxScope.FrameList[1].Scale = 1f;
			}
			else
			{
				_lifeNumKaleidxScope.FrameList[0].Scale = 1f;
				_lifeNumKaleidxScope.FrameList[0].RelativePosition.x = 20f;
				_lifeNumKaleidxScope.FrameList[1].Scale = 1f;
				_lifeNumKaleidxScope.FrameList[1].RelativePosition.x = 0f;
				_lifeNumKaleidxScope.FrameList[2].Scale = 1f;
				_lifeNumKaleidxScope.FrameList[2].RelativePosition.x = -20f;
			}
		}

		public void SetTrackSkipLife()
		{
			_courseLife.SetLife((uint)_life, isGame: true, (uint)_startLife);
		}

		public void SetForceShutter()
		{
			_forceShutter = true;
		}

		public void Initialize(int monIndex, int myBest)
		{
			_monitorIndex = monIndex;
			_displayCenter = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).UserOption.DispCenter;
			_displayChain = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).UserOption.DispChain;
			_courseLife = UnityEngine.Object.Instantiate(_courseLifeObj, _courseLifeTransform).GetComponent<CourseLife>();
			_courseLife.gameObject.transform.parent.gameObject.SetActive(value: false);
			_courseLife.gameObject.SetActive(value: false);
			_isChallenge = false;
			if (GameManager.IsPerfectChallenge)
			{
				_isChallenge = true;
			}
			_isCourse = false;
			if (GameManager.IsCourseMode)
			{
				_isCourse = true;
			}
			_isKaleidxScope = GameManager.IsKaleidxScopeMode && !Singleton<KaleidxScopeManager>.Instance.IsExTrack;
			_isExTrack = GameManager.IsKaleidxScopeMode && Singleton<KaleidxScopeManager>.Instance.IsExTrack;
			_isLifeTrackSkip = false;
			if (!_isChallenge && !_isCourse && !GameManager.IsKaleidxScopeMode)
			{
				switch (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).UserOption.TrackSkip)
				{
				case OptionTrackskipID.AutoLife1:
					_life = 1;
					_isLifeTrackSkip = true;
					break;
				case OptionTrackskipID.AutoLife10:
					_life = 10;
					_isLifeTrackSkip = true;
					break;
				case OptionTrackskipID.AutoLife50:
					_life = 50;
					_isLifeTrackSkip = true;
					break;
				case OptionTrackskipID.AutoLife100:
					_life = 100;
					_isLifeTrackSkip = true;
					break;
				case OptionTrackskipID.AutoLife300:
					_life = 300;
					_isLifeTrackSkip = true;
					break;
				}
				_startLife = _life;
				if (_isLifeTrackSkip)
				{
					SetLife();
				}
			}
			_isCallShutter = false;
			bool flag = false;
			if (_isChallenge)
			{
				int num = GameManager.SelectMusicID[_monitorIndex];
				if (num > 0)
				{
					NotesWrapper notesWrapper = Singleton<NotesListManager>.Instance.GetNotesList()[num];
					for (int i = 0; i < notesWrapper.ChallengeDetail.Length; i++)
					{
						if (notesWrapper.ChallengeDetail[i].isEnable && notesWrapper.ChallengeDetail[i].startLife > 0)
						{
							_life = notesWrapper.ChallengeDetail[i].startLife;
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
			if (_isChallenge)
			{
				_displayCenter = OptionCenterdisplayID.Off;
				_displayChain = OptionDispchainID.Off;
				_lifeObj.gameObject.transform.parent.gameObject.SetActive(value: true);
				_lifeObj.gameObject.SetActive(value: true);
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsChallenge = true;
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SetLife((uint)_life);
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SetStartLife((uint)_life);
			}
			bool flag2 = false;
			if (_isCourse)
			{
				if (GameManager.IsCourseMode)
				{
					_life = Singleton<CourseManager>.Instance.GetRestLife(monIndex);
					flag2 = true;
					if (_life == 0)
					{
						_isStartLifeZero = true;
					}
				}
				SetCourseLife();
			}
			if (!flag2)
			{
				_isCourse = false;
			}
			if (_isCourse)
			{
				_displayCenter = OptionCenterdisplayID.Off;
				_displayChain = OptionDispchainID.Off;
				bool isCourseForceFail = Singleton<CourseManager>.Instance.IsForceFail();
				_courseLife.gameObject.transform.parent.gameObject.SetActive(value: true);
				_courseLife.gameObject.SetActive(value: true);
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsCourse = true;
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsCourseForceFail = isCourseForceFail;
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SetLife((uint)_life);
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SetStartLife((uint)_life);
			}
			if (_isLifeTrackSkip)
			{
				_displayCenter = OptionCenterdisplayID.Off;
				_displayChain = OptionDispchainID.Off;
				_courseLife.gameObject.transform.parent.gameObject.SetActive(value: true);
				_courseLife.gameObject.SetActive(value: true);
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsLifeTrackSkip = true;
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SetLife((uint)_life);
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SetStartLife((uint)_life);
				SetTrackSkipLife();
			}
			if (_isKaleidxScope)
			{
				_displayCenter = OptionCenterdisplayID.Off;
				_displayChain = OptionDispchainID.Off;
				_kaleidxScopeLifeObj.SetActive(value: true);
				_life = Singleton<KaleidxScopeManager>.Instance.GetRestLife(monIndex);
				if (_life == 0)
				{
					_isStartLifeZero = true;
				}
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsKaleidxScope = true;
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SetLife((uint)_life);
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SetStartLife((uint)_life);
				SetKaleidxScopeLife();
			}
			if (_isExTrack)
			{
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsExTrack = true;
			}
			_intNumMain = _intNum.transform.GetChild(0).gameObject.GetComponent<SpriteCounter>();
			_floatNumMain = _floatNum.transform.GetChild(0).gameObject.GetComponent<SpriteCounter>();
			_floatNumDenomiMain = _floatNumDenomi.transform.GetChild(0).gameObject.GetComponent<SpriteCounter>();
			_syncNumMain = _syncNum.transform.GetChild(0).gameObject.GetComponent<SpriteCounter>();
			_achieveNumMain = _achieveNum.transform.GetChild(0).gameObject.GetComponent<SpriteCounter>();
			_achieveNumDenomiMain = _achieveNumDenomi.transform.GetChild(0).gameObject.GetComponent<SpriteCounter>();
			_intCount = _intNum.FrameList.Count;
			_syncCount = _syncNum.FrameList.Count;
			_preAchieveData = -1m;
			_preVsRank = 1u;
			_isGhost = GameManager.SelectGhostID[_monitorIndex] != GhostManager.GhostTarget.End;
			if (_displayCenter == OptionCenterdisplayID.Off)
			{
				_title.gameObject.SetActive(value: false);
				_titleDxScore.gameObject.SetActive(value: false);
			}
			else
			{
				_achiveTiele.gameObject.SetActive(value: false);
				_title.gameObject.SetActive(value: true);
				_title.ChangeSprite((int)_displayCenter);
				UnityEngine.Debug.Log("[SDGBDEBUG] ComboTitle rect=" + _title.rectTransform.rect + " scale=" + _title.transform.localScale + " sprites=" + _title.MultiSprites.Count + " center=" + _displayCenter + " sprite=" + (_title.sprite != null ? _title.sprite.name : "null"));
				_titleDxScore.gameObject.SetActive(value: false);
				_intNum.gameObject.SetActive(value: false);
				_floatNum.gameObject.SetActive(value: false);
				_floatNumDenomi.gameObject.SetActive(value: false);
				_intNumMain.SetColor(CommonScriptable.GetColorSetting().GameCenterNumColor[(int)_displayCenter]);
				_floatNumMain.SetColor(CommonScriptable.GetColorSetting().GameCenterNumColor[(int)_displayCenter]);
				_floatNumDenomiMain.SetColor(CommonScriptable.GetColorSetting().GameCenterNumColor[(int)_displayCenter]);
				switch (_displayCenter)
				{
				case OptionCenterdisplayID.Combo:
					_intNum.gameObject.SetActive(value: true);
					break;
				case OptionCenterdisplayID.AchivePlus:
				case OptionCenterdisplayID.AchiveMinus1:
				case OptionCenterdisplayID.AchiveMinus2:
					_achiveTiele.gameObject.SetActive(value: true);
					_floatNum.gameObject.SetActive(value: true);
					_floatNumDenomi.gameObject.SetActive(value: true);
					break;
				case OptionCenterdisplayID.DeluxScore:
				case OptionCenterdisplayID.DeluxScoreMinus:
					_intNum.gameObject.SetActive(value: true);
					break;
				case OptionCenterdisplayID.DeluxScoreStar:
				{
					_titleDxScore.gameObject.SetActive(value: true);
					_intNum.gameObject.SetActive(value: true);
					_dxScoreMax = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SessionInfo.notesData.maxNotes * 3;
					for (int j = 0; j < 6; j++)
					{
						_dxScoreBorder[j] = 0;
						if (_dxScoreMax > 0)
						{
							int achieve = ((DeluxcorerankrateID)j).GetAchieve();
							_dxScoreBorder[j] = achieve * _dxScoreMax / 100 + 1;
						}
					}
					_preDxScoreData = 5;
					_intNumMain.SetColor(CommonScriptable.GetColorSetting().GameCenterDxScoreNumColor[5]);
					_titleDxScore.ChangeSprite(_preDxScoreData);
					break;
				}
				case OptionCenterdisplayID.BoarderS:
				case OptionCenterdisplayID.BoarderSS:
				case OptionCenterdisplayID.BoarderSSS:
				case OptionCenterdisplayID.BoarderBest:
					_floatNum.gameObject.SetActive(value: true);
					_floatNumDenomi.gameObject.SetActive(value: true);
					break;
				}
			}
			switch (_displayChain)
			{
			case OptionDispchainID.Off:
				_titleSync.gameObject.SetActive(value: false);
				_titleVs.gameObject.SetActive(value: false);
				break;
			case OptionDispchainID.Achievement:
				_titleSync.gameObject.SetActive(value: false);
				if (_isGhost)
				{
					_titleVs.gameObject.SetActive(value: true);
					_achieveRank.gameObject.SetActive(value: false);
				}
				else if (Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutSpecialPlay() != 1)
				{
					_titleVs.gameObject.SetActive(value: true);
				}
				else
				{
					_titleVs.gameObject.SetActive(value: false);
				}
				break;
			case OptionDispchainID.Sync:
				_titleVs.gameObject.SetActive(value: false);
				if (Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutSpecialPlay() != 1)
				{
					_titleSync.gameObject.SetActive(value: true);
				}
				else
				{
					_titleSync.gameObject.SetActive(value: false);
				}
				break;
			}
			_boarderAchiveS = 101.0m - (decimal)MusicClearrankID.Rank_S.GetAchvement() / 10000m;
			_boarderAchiveSS = 101.0m - (decimal)MusicClearrankID.Rank_SS.GetAchvement() / 10000m;
			_boarderAchiveSSS = 101.0m - (decimal)MusicClearrankID.Rank_SSS.GetAchvement() / 10000m;
			if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SessionInfo.isUtageCoop)
			{
				_boarderAchiveS *= 2m;
				_boarderAchiveSS *= 2m;
				_boarderAchiveSSS *= 2m;
			}
			_boarderAchiveBest = (decimal)myBest / 10000m;
			_preData = -1;
			_preSyncData = -1;
			_dispDelayCount = 0;
			_dispDelayCountForVs = 0;
			_animCount = -30;
		}

		public void Execute()
		{
			int num = 0;
			switch (_displayCenter)
			{
			case OptionCenterdisplayID.Combo:
			case OptionCenterdisplayID.DeluxScore:
			case OptionCenterdisplayID.DeluxScoreMinus:
			case OptionCenterdisplayID.DeluxScoreStar:
				if (OptionCenterdisplayID.Combo == _displayCenter)
				{
					num = (int)Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).Combo;
				}
				else if (OptionCenterdisplayID.DeluxScore == _displayCenter)
				{
					num = (int)Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetDeluxeScoreAll();
				}
				else if (OptionCenterdisplayID.DeluxScoreMinus == _displayCenter)
				{
					num = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetDeluxeScoreMinusAll();
				}
				else if (OptionCenterdisplayID.DeluxScoreStar == _displayCenter)
				{
					int deluxeScoreMinusAll = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetDeluxeScoreMinusAll();
					int num2 = _dxScoreMax + deluxeScoreMinusAll;
					int num3 = 0;
					int num4 = -1;
					for (int num5 = 5; num5 >= 0; num5--)
					{
						if (num2 >= _dxScoreBorder[num5])
						{
							num3 = num2 - _dxScoreBorder[num5];
							num4 = num5;
							break;
						}
					}
					num = num3;
					if (num4 != _preDxScoreData)
					{
						if (num4 <= 0)
						{
							_titleDxScore.gameObject.SetActive(value: false);
							num = -1;
						}
						else
						{
							_titleDxScore.gameObject.SetActive(value: true);
							_titleDxScore.ChangeSprite(num4);
							_intNumMain.SetColor(CommonScriptable.GetColorSetting().GameCenterDxScoreNumColor[num4]);
						}
						_preDxScoreData = num4;
					}
				}
				if (_animCount == -30 && OptionCenterdisplayID.Combo == _displayCenter)
				{
					_titleAnim.gameObject.SetActive(value: false);
				}
				else if (_animCount == -29 && OptionCenterdisplayID.Combo == _displayCenter)
				{
					_titleAnim.gameObject.SetActive(value: true);
				}
				else
				{
					if (num == _preData)
					{
						break;
					}
					if (num == 0 && OptionCenterdisplayID.Combo == _displayCenter)
					{
						_titleAnim.gameObject.SetActive(value: false);
					}
					else
					{
						int num6 = ((num == 0) ? ((OptionCenterdisplayID.DeluxScoreMinus != _displayCenter && _displayCenter != OptionCenterdisplayID.DeluxScoreStar) ? 1 : 2) : ((0 >= num) ? ((int)Math.Log10(-num) + 2) : ((_displayCenter == OptionCenterdisplayID.DeluxScoreStar) ? ((int)Math.Log10(num) + 2) : ((int)Math.Log10(num) + 1))));
						num6 = _intCount - num6;
						_intNum.transform.localPosition = new Vector3((_displayCenter == OptionCenterdisplayID.DeluxScoreStar) ? (_intXOffset * num6) : (-(_intXOffset * num6)), _intNum.transform.localPosition.y, _intNum.transform.localPosition.z);
						_titleAnim.gameObject.SetActive(value: true);
						if (_displayCenter == OptionCenterdisplayID.DeluxScoreMinus && num == 0)
						{
							_intNum.ChangeText("   -0");
							_intNumMain.ChangeText("   -0");
						}
						else if (_displayCenter == OptionCenterdisplayID.DeluxScoreStar)
						{
							if (_preDxScoreData <= 0)
							{
								_intNum.gameObject.SetActive(value: false);
								_intNumMain.gameObject.SetActive(value: false);
							}
							else
							{
								_intNum.gameObject.SetActive(value: true);
								_intNumMain.gameObject.SetActive(value: true);
								string text7 = $"{$"+{num}",-5}";
								_intNum.ChangeText(text7);
								_intNumMain.ChangeText(text7);
							}
						}
						else
						{
							_intNum.ChangeText(StringEx.ToStringInt(num, ' ', 5));
							_intNumMain.ChangeText(StringEx.ToStringInt(num, ' ', 5));
						}
					}
					_preData = num;
				}
				break;
			case OptionCenterdisplayID.AchivePlus:
			case OptionCenterdisplayID.AchiveMinus1:
			case OptionCenterdisplayID.AchiveMinus2:
				if (OptionCenterdisplayID.AchiveMinus1 == _displayCenter)
				{
					num = (int)Singleton<GamePlayManager>.Instance.GetDecAchivement(_monitorIndex);
				}
				else if (OptionCenterdisplayID.AchiveMinus2 == _displayCenter)
				{
					num = (int)Singleton<GamePlayManager>.Instance.GetDecTheoryAchivement(_monitorIndex);
				}
				else if (OptionCenterdisplayID.AchivePlus == _displayCenter)
				{
					num = (int)Singleton<GamePlayManager>.Instance.GetAchivement(_monitorIndex);
				}
				if (num != _preData)
				{
					string text4 = Convert.ToString(num).PadLeft(7, '0');
					string text5 = $"{(num / 10000).ToString(),3}";
					string text6 = "." + text4.Substring(3, 4) + "%";
					_floatNum.ChangeText(text5);
					_floatNumMain.ChangeText(text5);
					_floatNumDenomi.ChangeText(text6);
					_floatNumDenomiMain.ChangeText(text6);
					int achiveColor = (int)GetAchiveColor(num, Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SessionInfo.isUtageCoop);
					_floatNumMain.SetColor(CommonScriptable.GetColorSetting().GameAchiveColor[achiveColor]);
					_floatNumDenomiMain.SetColor(CommonScriptable.GetColorSetting().GameAchiveColor[achiveColor]);
					_achiveTiele.color = CommonScriptable.GetColorSetting().GameAchiveColor[achiveColor];
				}
				_preData = num;
				break;
			case OptionCenterdisplayID.BoarderS:
			case OptionCenterdisplayID.BoarderSS:
			case OptionCenterdisplayID.BoarderSSS:
			case OptionCenterdisplayID.BoarderBest:
				num = ((OptionCenterdisplayID.BoarderS == _displayCenter) ? GameManager.ConvAchiveDecimalToInt(_boarderAchiveS - Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetTheoryAchivementDiff()) : ((OptionCenterdisplayID.BoarderSS == _displayCenter) ? GameManager.ConvAchiveDecimalToInt(_boarderAchiveSS - Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetTheoryAchivementDiff()) : ((OptionCenterdisplayID.BoarderSSS == _displayCenter) ? GameManager.ConvAchiveDecimalToInt(_boarderAchiveSSS - Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetTheoryAchivementDiff()) : GameManager.ConvAchiveDecimalToInt(101.0m - _boarderAchiveBest - Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetTheoryAchivementDiff()))));
				if (num != _preData)
				{
					if (num < 0)
					{
						_title.gameObject.SetActive(value: false);
					}
					else
					{
						string text = Convert.ToString(num).PadLeft(7, '0');
						string text2 = $"{(num / 10000).ToString(),3}";
						string text3 = "." + text.Substring(3, 4) + "%";
						_title.gameObject.SetActive(value: true);
						_floatNum.ChangeText(text2);
						_floatNumMain.ChangeText(text2);
						_floatNumDenomi.ChangeText(text3);
						_floatNumDenomiMain.ChangeText(text3);
					}
				}
				_preData = num;
				break;
			}
			switch (_displayChain)
			{
			case OptionDispchainID.Achievement:
			{
				decimal num8 = default(decimal);
				if (_isGhost)
				{
					num8 = Singleton<GamePlayManager>.Instance.GetGhostAchieve(_monitorIndex);
				}
				else if (Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutTrial() != 1)
				{
					num8 = Singleton<GamePlayManager>.Instance.GetVsAchieve(_monitorIndex);
				}
				if (_preAchieveData != num8)
				{
					_dispDelayCount++;
				}
				else
				{
					_dispDelayCount = 0;
				}
				if (_dispDelayCount >= 3)
				{
					_preAchieveData = num8;
					int num9 = (int)(num8 * 10000m);
					string text8 = "";
					string text9 = "";
					string text10 = "";
					if (num9 / 10000 == 0 && num9 < 0)
					{
						text8 = Convert.ToString(-num9).PadLeft(8, '0');
						text9 = "  -0";
						text10 = "." + text8.Substring(4, 4) + "%";
					}
					else
					{
						text8 = Convert.ToString(num9).PadLeft(8, '0');
						text9 = $"{(num9 / 10000).ToString(),4}";
						text10 = "." + text8.Substring(4, 4) + "%";
					}
					_achieveNum.ChangeText(text9);
					_achieveNumMain.ChangeText(text9);
					_achieveNumDenomi.ChangeText(text10);
					_achieveNumDenomiMain.ChangeText(text10);
					int rankColor = (int)GetRankColor(_preAchieveData);
					_achieveNumMain.SetColor(CommonScriptable.GetColorSetting().GameAchiveColor[rankColor]);
					_achieveNumDenomiMain.SetColor(CommonScriptable.GetColorSetting().GameAchiveColor[rankColor]);
					_dispDelayCount = 0;
				}
				uint vsRank = Singleton<GamePlayManager>.Instance.GetVsRank(_monitorIndex);
				if (_preVsRank != vsRank)
				{
					_dispDelayCountForVs++;
				}
				else
				{
					_dispDelayCountForVs = 0;
				}
				if (_dispDelayCountForVs >= 3)
				{
					_preVsRank = vsRank;
					_achieveRank.ChangeSprite((int)_preVsRank);
					_dispDelayCountForVs = 0;
				}
				break;
			}
			case OptionDispchainID.Sync:
				if (Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutTrial() != 1)
				{
					uint chainCount = Singleton<GamePlayManager>.Instance.GetChainCount(_monitorIndex);
					if (_preSyncData != chainCount)
					{
						int num7 = ((chainCount == 0) ? 1 : ((int)Math.Log10((int)chainCount) + 1));
						num7 = _syncCount - num7;
						_syncNum.transform.localPosition = new Vector3(-(_syncXOffset * num7), _syncNum.transform.localPosition.y, _syncNum.transform.localPosition.z);
						_syncNum.ChangeText(StringEx.ToStringInt((int)chainCount, ' ', 4));
						_syncNumMain.ChangeText(StringEx.ToStringInt((int)chainCount, ' ', 4));
						_preSyncData = (int)chainCount;
					}
				}
				break;
			}
			switch (_displayCenter)
			{
			case OptionCenterdisplayID.Combo:
				_animCount++;
				break;
			case OptionCenterdisplayID.AchivePlus:
			case OptionCenterdisplayID.AchiveMinus1:
			case OptionCenterdisplayID.AchiveMinus2:
				if (_animCount == 0)
				{
					_titleAnim?.Play("In");
					_animCount++;
				}
				else if (_animCount == -30)
				{
					_titleAnim?.Play("Out");
					_animCount++;
				}
				else
				{
					_animCount++;
				}
				break;
			case OptionCenterdisplayID.BoarderS:
			case OptionCenterdisplayID.BoarderSS:
			case OptionCenterdisplayID.BoarderSSS:
			case OptionCenterdisplayID.BoarderBest:
			case OptionCenterdisplayID.DeluxScore:
			case OptionCenterdisplayID.DeluxScoreMinus:
			case OptionCenterdisplayID.DeluxScoreStar:
				if (_animCount == 0)
				{
					_titleAnim?.Play("In");
					_animCount++;
				}
				else if (_animCount == -30)
				{
					_titleAnim?.Play("Out");
					_animCount++;
				}
				else
				{
					_animCount++;
				}
				break;
			}
			if (_isChallenge)
			{
				int life = (int)Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).Life;
				if (_life != life)
				{
					_life = life;
					SetLife();
				}
				if (GameManager.IsInGame && !_isCallShutter && _life <= 0)
				{
					Singleton<GamePlayManager>.Instance.SetTrackSkipFlag(_monitorIndex);
					_shutter.gameObject.transform.parent.gameObject.SetActive(value: true);
					_shutter.gameObject.gameObject.SetActive(value: true);
					_shutter.Play("Shutter_01", 0, 0f);
					SoundManager.PlaySE(Cue.SE_GAME_SHUTDOWN, _monitorIndex);
					_isCallShutter = true;
				}
			}
			if (_isKaleidxScope)
			{
				int life2 = (int)Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).Life;
				if (_life != life2)
				{
					_life = life2;
					SetKaleidxScopeLife();
				}
				if (GameManager.IsInGame && !_isCallShutter && _life <= 0 && !GameManager.IsSafeLife)
				{
					Singleton<GamePlayManager>.Instance.SetTrackSkipFlag(_monitorIndex);
					if (!_isStartLifeZero)
					{
						_shutterKaleidxScope.PlayAnimation(KaleidxScopeShutterController.AnimState.Shutter_01);
						SoundManager.PlaySE(Cue.SE_KALEID_GAME_SHUTDOWN, _monitorIndex);
					}
					else
					{
						_shutterKaleidxScope.PlayAnimation(KaleidxScopeShutterController.AnimState.Loop_01);
					}
					_isCallShutter = true;
				}
			}
			if (_isCourse)
			{
				int life3 = (int)Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).Life;
				if (_life != life3)
				{
					_life = life3;
					SetCourseLife();
				}
				if (GameManager.IsInGame && !_isCallShutter && _life <= 0 && Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsCourseForceFail)
				{
					bool flag = true;
					if (!_isStartLifeZero || (_forceShutter ? true : false))
					{
						Singleton<GamePlayManager>.Instance.SetTrackSkipFlag(_monitorIndex);
						_shutter.gameObject.transform.parent.gameObject.SetActive(value: true);
						_shutter.gameObject.gameObject.SetActive(value: true);
						_shutter.Play("Shutter_01", 0, 0f);
						SoundManager.PlaySE(Cue.SE_GAME_SHUTDOWN, _monitorIndex);
						_isCallShutter = true;
					}
				}
			}
			if (_isLifeTrackSkip)
			{
				int life4 = (int)Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).Life;
				if (_life != life4)
				{
					_life = life4;
					SetTrackSkipLife();
				}
				if (GameManager.IsInGame && !_isCallShutter && _life <= 0)
				{
					Singleton<GamePlayManager>.Instance.SetTrackSkipFlag(_monitorIndex);
					_isCallShutter = true;
				}
			}
		}

		public static AchiveColorEnum GetAchiveColor(int achive, bool utageDoublePlayerScore)
		{
			MusicClearrankID clearRank = GameManager.GetClearRank(achive, utageDoublePlayerScore);
			if (clearRank < MusicClearrankID.Rank_A)
			{
				return AchiveColorEnum.UnderRankA;
			}
			if (clearRank < MusicClearrankID.Rank_SSS)
			{
				return AchiveColorEnum.UnderRankSSS;
			}
			return AchiveColorEnum.UpperAP;
		}

		public static OrderColorEnum GetRankColor(decimal achive)
		{
			if (achive >= 0m)
			{
				return OrderColorEnum.VsWin;
			}
			return OrderColorEnum.VsLose;
		}
	}
}
