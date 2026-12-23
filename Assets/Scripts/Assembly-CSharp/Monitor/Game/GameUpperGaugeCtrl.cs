using System;
using DB;
using Game;
using MAI2.Util;
using Manager;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor.Game
{
	public class GameUpperGaugeCtrl : MonoBehaviour
	{
		private enum GaugeTextColor
		{
			VsWin,
			VsLose,
			Achive
		}

		private enum EnumSyncImage
		{
			FS,
			FSp,
			FSD,
			FSDp
		}

		private enum EnumJudgeTiming
		{
			Fast,
			Late
		}

		public enum EnumJudgeBox
		{
			Miss,
			Good,
			Great,
			Perfect,
			Critical,
			End
		}

		private const int SHOW_SYNC_ACHIEVE_1 = 1;

		[SerializeField]
		[Header("達成率表示")]
		private GameObject _achivementObj;

		[SerializeField]
		[Header("でらっくスコア表示")]
		private GameObject _dxScoreObj;

		[SerializeField]
		[Header("でらっくスコアランク表示")]
		private MultipleImage _gaugeDxScoreObj;

		private int _dxScoreMax;

		[SerializeField]
		[Header("FAST/LATE表示")]
		private GameObject _judgeTimingObj;

		[SerializeField]
		[Header("判定表示")]
		private GameObject _judgeObj;

		[SerializeField]
		[Header("クリティカル判定表示1")]
		private GameObject _judgeDetailObj;

		[SerializeField]
		private GameObject _baseObj;

		[SerializeField]
		private GameObject _gaugeImageObj;

		[SerializeField]
		private Image _gaugeColorObj;

		[SerializeField]
		[Header("スコアランク表示(オプション次第で消える)")]
		private MultipleImage _gaugeRankObj;

		[SerializeField]
		[Header("VS表示(オプション次第で消える)")]
		private MultipleImage _gaugeVsObj;

		[SerializeField]
		[Header("Sync表示(オプション次第で消える)")]
		private MultipleImage _syncPattern;

		[Header("テキスト翻訳")]
		[SerializeField]
		private TextMeshProUGUI _textJudgeTimingFast;

		[SerializeField]
		private TextMeshProUGUI _textJudgeTimingLate;

		[SerializeField]
		private TextMeshProUGUI _textJudgeA_Perfect;

		[SerializeField]
		private TextMeshProUGUI _textJudgeA_Great;

		[SerializeField]
		private TextMeshProUGUI _textJudgeA_Good;

		[SerializeField]
		private TextMeshProUGUI _textJudgeA_Miss;

		[SerializeField]
		private TextMeshProUGUI _textJudgeB_Critical;

		[SerializeField]
		private TextMeshProUGUI _textJudgeB_Perfect;

		[SerializeField]
		private TextMeshProUGUI _textJudgeB_Great;

		[SerializeField]
		private TextMeshProUGUI _textJudgeB_Good;

		[SerializeField]
		private TextMeshProUGUI _textJudgeB_Miss;

		private GameUpperGaugeObject _executeTextObj;

		private int[] _preData;

		private int _preRankData = -1;

		private int _monitorIndex;

		private OptionOutframedisplayID _displayOutframe;

		private const float MaskRotatePer = -17.4f;

		private bool _isSingle;

		private bool _isGhost;

		private bool _isJudgeDetail;

		private bool _isUpdateRank = true;

		private bool _isUpdateVSRank;

		public void AllHide()
		{
			_syncPattern.gameObject.SetActive(value: false);
			SetActiveAchivement(isActive: false);
			_dxScoreObj.SetActive(value: false);
			_judgeTimingObj.SetActive(value: false);
			_judgeObj.SetActive(value: false);
			_judgeDetailObj.SetActive(value: false);
		}

		public void Initialize(int monIndex)
		{
			_monitorIndex = monIndex;
			_isSingle = Singleton<UserDataManager>.Instance.GetUserData(_monitorIndex).IsTrial() || Singleton<GamePlayManager>.Instance.GetPlayerIgnoreNpcNumWithoutSpecialPlay() == 1;
			_isGhost = Singleton<GamePlayManager>.Instance.IsGhostFlag();
			_displayOutframe = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).UserOption.OutFrameType;
			if (_isGhost)
			{
				_displayOutframe = OptionOutframedisplayID.AchievementPlus;
			}
			if (GameManager.IsKaleidxScopeMode)
			{
				GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex);
				if (gameScore != null && gameScore.IsSpecialMusic)
				{
					_displayOutframe = OptionOutframedisplayID.OFF;
				}
			}
			_isUpdateVSRank = !_isSingle && _displayOutframe == OptionOutframedisplayID.AchievementPlus;
			_gaugeRankObj.gameObject.SetActive(!_isUpdateVSRank);
			_gaugeVsObj.gameObject.SetActive(_isUpdateVSRank);
			ReplaceCHNText();
			switch (_displayOutframe)
			{
			case OptionOutframedisplayID.OFF:
				_baseObj.SetActive(value: false);
				break;
			case OptionOutframedisplayID.AchievementPlus:
			case OptionOutframedisplayID.AchievementMinus1:
			case OptionOutframedisplayID.AchievementMinus2:
				SetActiveAchivement(isActive: true);
				_preData = new int[1] { -1 };
				break;
			case OptionOutframedisplayID.DxScorePlus:
			case OptionOutframedisplayID.DxScoreMinus:
			{
				_dxScoreObj.SetActive(value: true);
				_gaugeDxScoreObj.gameObject.SetActive(value: true);
				_gaugeRankObj.gameObject.SetActive(value: false);
				_gaugeVsObj.gameObject.SetActive(value: false);
				SessionInfo sessionInfo = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SessionInfo;
				_dxScoreMax = sessionInfo.notesData.maxNotes * 3;
				_executeTextObj = _dxScoreObj.GetComponent<GameUpperGaugeObject>();
				_preData = new int[1] { -1 };
				break;
			}
			case OptionOutframedisplayID.FastLate:
				_judgeTimingObj.SetActive(value: true);
				_executeTextObj = _judgeTimingObj.GetComponent<GameUpperGaugeObject>();
				_preData = new int[2] { -1, -1 };
				break;
			case OptionOutframedisplayID.Judge:
				_gaugeRankObj.gameObject.SetActive(value: false);
				_gaugeVsObj.gameObject.SetActive(value: false);
				_dxScoreObj.SetActive(value: false);
				_isUpdateRank = false;
				_isJudgeDetail = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).UserOption.DispJudge.IsCritical();
				if (_isJudgeDetail)
				{
					_judgeDetailObj.SetActive(value: true);
					_executeTextObj = _judgeDetailObj.GetComponent<GameUpperGaugeObject>();
					_preData = new int[5] { -1, -1, -1, -1, -1 };
				}
				else
				{
					_judgeObj.SetActive(value: true);
					_executeTextObj = _judgeObj.GetComponent<GameUpperGaugeObject>();
					_preData = new int[4] { -1, -1, -1, -1 };
				}
				initJudgeColor();
				break;
			default:
				SetActiveAchivement(isActive: true);
				_preData = new int[1] { -1 };
				break;
			}
		}

		private void initJudgeColor()
		{
			for (int i = 0; i < 5; i++)
			{
				_executeTextObj.SetColor(i, Color.white);
			}
		}

		public void Execute()
		{
			if (_displayOutframe == OptionOutframedisplayID.OFF)
			{
				return;
			}
			bool isUtageCoop = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SessionInfo.isUtageCoop;
			int num = (int)Singleton<GamePlayManager>.Instance.GetAchivement(_monitorIndex);
			int achivement = num;
			MusicClearrankID clearRank = GameManager.GetClearRank(num, isUtageCoop);
			if (isUtageCoop)
			{
				achivement = num / 2;
			}
			ExecuteLeftGauge(achivement, clearRank);
			if (_isGhost)
			{
				ExecuteAchivementGhost();
				ExecuteRank(clearRank);
				return;
			}
			switch (_displayOutframe)
			{
			case OptionOutframedisplayID.AchievementMinus1:
				num = (int)Singleton<GamePlayManager>.Instance.GetDecAchivement(_monitorIndex);
				clearRank = GameManager.GetClearRank(num, isUtageCoop);
				goto default;
			case OptionOutframedisplayID.AchievementMinus2:
				num = (int)Singleton<GamePlayManager>.Instance.GetDecTheoryAchivement(_monitorIndex);
				clearRank = GameManager.GetClearRank(num, isUtageCoop);
				goto default;
			case OptionOutframedisplayID.DxScorePlus:
				ExecuteDxScore((int)Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetDeluxeScoreAll());
				break;
			case OptionOutframedisplayID.DxScoreMinus:
				ExecuteDxScoreDec();
				break;
			case OptionOutframedisplayID.FastLate:
				ExecuteFastLate();
				break;
			case OptionOutframedisplayID.Judge:
				ExecuteJudge();
				break;
			default:
				ExecuteAchivement(num);
				break;
			}
			if (_isUpdateRank)
			{
				ExecuteRank(clearRank);
			}
		}

		private void SetActiveAchivement(bool isActive)
		{
			_achivementObj.SetActive(isActive);
			_executeTextObj = _achivementObj.GetComponent<GameUpperGaugeObject>();
		}

		private void ExecuteLeftGauge(int achivement, MusicClearrankID clearRank)
		{
			float num = -17.4f * ((float)achivement / 1000000f);
			if (float.IsNaN(Math.Abs(num)) || float.IsInfinity(Math.Abs(num)))
			{
				num = -0.01f;
			}
			_gaugeImageObj.transform.localRotation = Quaternion.AngleAxis(num, Vector3.forward);
			switch (clearRank)
			{
			case MusicClearrankID.Rank_D:
				_gaugeColorObj.color = CommonScriptable.GetColorSetting().GameGaugeColor[0];
				break;
			case MusicClearrankID.Rank_C:
				_gaugeColorObj.color = CommonScriptable.GetColorSetting().GameGaugeColor[1];
				break;
			case MusicClearrankID.Rank_B:
			case MusicClearrankID.Rank_BB:
			case MusicClearrankID.Rank_BBB:
				_gaugeColorObj.color = CommonScriptable.GetColorSetting().GameGaugeColor[2];
				break;
			case MusicClearrankID.Rank_A:
			case MusicClearrankID.Rank_AA:
			case MusicClearrankID.Rank_AAA:
				_gaugeColorObj.color = CommonScriptable.GetColorSetting().GameGaugeColor[3];
				break;
			case MusicClearrankID.Rank_S:
			case MusicClearrankID.Rank_SP:
			case MusicClearrankID.Rank_SS:
			case MusicClearrankID.Rank_SSP:
				_gaugeColorObj.color = CommonScriptable.GetColorSetting().GameGaugeColor[4];
				break;
			case MusicClearrankID.Rank_SSS:
			case MusicClearrankID.Rank_SSSP:
				_gaugeColorObj.color = CommonScriptable.GetColorSetting().GameGaugeColor[5];
				break;
			}
			PlaySyncflagID playSyncflagID = Singleton<GamePlayManager>.Instance.CheckSyncResult(_monitorIndex);
			int num2 = -1;
			switch (playSyncflagID)
			{
			case PlaySyncflagID.ChainLow:
				num2 = 0;
				break;
			case PlaySyncflagID.ChainHi:
				num2 = 1;
				break;
			case PlaySyncflagID.SyncLow:
				num2 = 2;
				break;
			case PlaySyncflagID.SyncHi:
				num2 = 3;
				break;
			}
			if (num2 != -1 && achivement >= 1)
			{
				_syncPattern.gameObject.SetActive(value: true);
				_syncPattern.ChangeSprite(num2);
			}
			else
			{
				_syncPattern.gameObject.SetActive(value: false);
			}
		}

		private void ExecuteRank(MusicClearrankID clearRank)
		{
			if (_isUpdateVSRank)
			{
				uint vsRank = Singleton<GamePlayManager>.Instance.GetVsRank(_monitorIndex);
				_gaugeVsObj.ChangeSprite((int)vsRank);
			}
			else if (clearRank != (MusicClearrankID)_preRankData)
			{
				_gaugeRankObj.ChangeSprite((int)clearRank);
				_preRankData = (int)clearRank;
			}
		}

		private void ExecuteAchivement(int achivement)
		{
			if (achivement != _preData[0])
			{
				string text = Convert.ToString(achivement).PadLeft(7, '0');
				_executeTextObj.SetText(0, $"{(achivement / 10000).ToString(),3}.{text.Substring(3, 4)}%");
				_executeTextObj.SetColor(0, CommonScriptable.GetColorSetting().GameGaugeNumColor[2]);
				_preData[0] = achivement;
			}
		}

		private void ExecuteAchivementGhost()
		{
			int num = Singleton<GamePlayManager>.Instance.GetGhostVsDiff(_monitorIndex);
			if (num != _preData[0])
			{
				string text = "";
				Color color;
				if (num >= 0)
				{
					string text2 = Convert.ToString(num).PadLeft(7, '0');
					text = $"+{(num / 10000).ToString(),3}.{text2.Substring(3, 4)}%";
					color = CommonScriptable.GetColorSetting().GameGaugeNumColor[0];
				}
				else
				{
					num = Math.Abs(num);
					string text3 = Convert.ToString(num).PadLeft(7, '0');
					text = $"-{(num / 10000).ToString(),3}.{text3.Substring(3, 4)}%";
					color = CommonScriptable.GetColorSetting().GameGaugeNumColor[1];
				}
				_executeTextObj.SetText(0, text);
				_executeTextObj.SetColor(0, color);
				_preData[0] = num;
			}
		}

		private void ExecuteFastLate()
		{
			GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex);
			if (_preData[0] != (int)gameScore.Fast)
			{
				string text = Convert.ToString(gameScore.Fast).PadLeft(4, ' ');
				_executeTextObj.SetText(0, text);
				_preData[0] = (int)gameScore.Fast;
			}
			if (_preData[1] != (int)gameScore.Late)
			{
				string text2 = Convert.ToString(gameScore.Late).PadLeft(4, ' ');
				_executeTextObj.SetText(1, text2);
				_preData[1] = (int)gameScore.Late;
			}
		}

		private void ExecuteJudge()
		{
			GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex);
			if (_preData[0] != (int)gameScore.MissNum)
			{
				if (_preData[0] == 0)
				{
					_executeTextObj.SetColor(0, CommonScriptable.GetColorSetting().GameOutFrameJudgeColor[0]);
				}
				else if (gameScore.MissNum == 0)
				{
					_executeTextObj.SetColor(0, Color.white);
				}
				string text = Convert.ToString(gameScore.MissNum).PadLeft(4, ' ');
				_executeTextObj.SetText(0, text);
				_preData[0] = (int)gameScore.MissNum;
			}
			if (_preData[1] != (int)gameScore.GoodNum)
			{
				if (_preData[1] == 0)
				{
					_executeTextObj.SetColor(1, CommonScriptable.GetColorSetting().GameOutFrameJudgeColor[1]);
				}
				else if (gameScore.GoodNum == 0)
				{
					_executeTextObj.SetColor(1, Color.white);
				}
				string text2 = Convert.ToString(gameScore.GoodNum).PadLeft(4, ' ');
				_executeTextObj.SetText(1, text2);
				_preData[1] = (int)gameScore.GoodNum;
			}
			if (_preData[2] != (int)gameScore.GreatNum)
			{
				if (_preData[2] == 0)
				{
					_executeTextObj.SetColor(2, CommonScriptable.GetColorSetting().GameOutFrameJudgeColor[2]);
				}
				else if (gameScore.GreatNum == 0)
				{
					_executeTextObj.SetColor(2, Color.white);
				}
				string text3 = Convert.ToString(gameScore.GreatNum).PadLeft(4, ' ');
				_executeTextObj.SetText(2, text3);
				_preData[2] = (int)gameScore.GreatNum;
			}
			if (_preData[3] != (int)gameScore.PerfectNum)
			{
				if (_preData[3] == 0)
				{
					_executeTextObj.SetColor(3, CommonScriptable.GetColorSetting().GameOutFrameJudgeColor[3]);
				}
				else if (gameScore.PerfectNum == 0)
				{
					_executeTextObj.SetColor(3, Color.white);
				}
				string text4 = Convert.ToString(gameScore.PerfectNum).PadLeft(4, ' ');
				_executeTextObj.SetText(3, text4);
				_preData[3] = (int)gameScore.PerfectNum;
			}
			if (_isJudgeDetail && _preData[4] != (int)gameScore.CriticalNum)
			{
				if (_preData[4] == 0)
				{
					_executeTextObj.SetColor(4, CommonScriptable.GetColorSetting().GameOutFrameJudgeColor[4]);
				}
				else if (gameScore.CriticalNum == 0)
				{
					_executeTextObj.SetColor(4, Color.white);
				}
				string text5 = Convert.ToString(gameScore.CriticalNum).PadLeft(4, ' ');
				_executeTextObj.SetText(4, text5);
				_preData[4] = (int)gameScore.CriticalNum;
			}
		}

		private void ExecuteDxScoreDec()
		{
			int deluxeScoreMinusAll = Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetDeluxeScoreMinusAll();
			int dxScore = _dxScoreMax + deluxeScoreMinusAll;
			ExecuteDxScore(dxScore);
		}

		private void ExecuteDxScore(int dxScore)
		{
			if (_preData[0] != dxScore)
			{
				DeluxcorerankrateID deluxcoreRank = GameManager.GetDeluxcoreRank(dxScore * 100 / _dxScoreMax);
				string text = $"{dxScore}/{_dxScoreMax}";
				_executeTextObj.SetText(0, text);
				_gaugeDxScoreObj.ChangeSprite((int)deluxcoreRank);
				_preData[0] = dxScore;
			}
		}

		private void ReplaceCHNText()
		{
			_textJudgeTimingFast.text = "快";
			_textJudgeTimingLate.text = "慢";
			_textJudgeB_Critical.text = "<size=90%>CRITICAL非常</size>";
			TextMeshProUGUI textJudgeA_Perfect = _textJudgeA_Perfect;
			string text2 = (_textJudgeB_Perfect.text = "<size=90%>PERFECT完美</size>");
			textJudgeA_Perfect.text = text2;
			TextMeshProUGUI textJudgeA_Great = _textJudgeA_Great;
			text2 = (_textJudgeB_Great.text = "<size=90%>GREAT极好</size>");
			textJudgeA_Great.text = text2;
			TextMeshProUGUI textJudgeA_Good = _textJudgeA_Good;
			text2 = (_textJudgeB_Good.text = "<size=90%>GOOD良好</size>");
			textJudgeA_Good.text = text2;
			TextMeshProUGUI textJudgeA_Miss = _textJudgeA_Miss;
			text2 = (_textJudgeB_Miss.text = "<size=90%>MISS错误</size>");
			textJudgeA_Miss.text = text2;
		}
	}
}
