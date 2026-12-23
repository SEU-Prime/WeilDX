using System;
using MAI2.Util;
using MAI2System;
using Manager;
using Manager.MaiStudio;
using Monitor.Game;
using TMPro;
using Timeline;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class MusicInfomationController : MonoBehaviour
{
	[SerializeField]
	private GameObject musicJacketRoot;

	[SerializeField]
	private Image musicJacketBgImage;

	[SerializeField]
	[Header("1P or 2P")]
	private GameObject singlePlayObject;

	[SerializeField]
	private GameObject multiPlayObject;

	[SerializeField]
	[Header("2P通常 or 大会モード")]
	private GameObject multiNormalObject;

	[SerializeField]
	private GameObject multiTournamentObject;

	[SerializeField]
	[Header("基本情報")]
	private RawImage musicJacket;

	[SerializeField]
	private CustomTextScroll MusicNameText;

	[SerializeField]
	private Image difficultyImage;

	[SerializeField]
	[Header("難易度レベル")]
	private SpriteCounter _difficultySingle;

	[SerializeField]
	private SpriteCounter _difficultyDouble;

	[SerializeField]
	private MultipleImage _noiseLevel;

	[SerializeField]
	private Image _levelTextImage;

	[SerializeField]
	[Header("譜面タイプ")]
	private MultipleImage _scoreKind;

	[SerializeField]
	private GameObject _scoreKindUtage;

	[SerializeField]
	private GameObject _scoreKindUtageDoublePlayerMark;

	[SerializeField]
	private TextMeshProUGUI _utageText;

	[SerializeField]
	private GameObject _utageQuestionMarkSingleDigit;

	[SerializeField]
	private GameObject _utageQuestionMarkDoubleDigit;

	[SerializeField]
	[Header("達成率")]
	private AchievementCounterObject _singleAchievementCounter;

	[SerializeField]
	private AchievementCounterObject _multiAchievementCounter;

	[SerializeField]
	[Header("順位")]
	private MultipleImage rankText;

	[SerializeField]
	[Header("大会順位")]
	private MultipleImage rankTournamentText;

	[SerializeField]
	[Header("大会用 達成率差分整数部")]
	private SpriteCounter _achieveNum;

	private SpriteCounter _achieveNumMain;

	[SerializeField]
	[Header("大会用 達成率差分小数部")]
	private SpriteCounter _achieveNumDenomi;

	private SpriteCounter _achieveNumDenomiMain;

	[SerializeField]
	[Header("シンクロ")]
	private SpriteCounter syncText;

	[SerializeField]
	private SpriteCounter syncTextOutline;

	[SerializeField]
	[Header("ロング")]
	private GameObject longMusicObject;

	[SerializeField]
	private GameObject longMusicUtageObject;

	[SerializeField]
	private GameObject achievementCover;

	[SerializeField]
	private GameObject syncCover;

	[SerializeField]
	private GameObject achievement2PCover;

	private RectTransform _rectTransform;

	private bool _isSpecialMusic;

	private RandomMojibakeText _randomMojibake;

	public RectTransform RectTransform => _rectTransform ?? (_rectTransform = GetComponent<RectTransform>());

	private void Awake()
	{
		_achieveNumMain = _achieveNum.transform.GetChild(0).gameObject.GetComponent<SpriteCounter>();
		_achieveNumDenomiMain = _achieveNumDenomi.transform.GetChild(0).gameObject.GetComponent<SpriteCounter>();
		_noiseLevel.gameObject.SetActive(value: false);
		_isSpecialMusic = false;
	}

	public void SetMusicData(MessageMusicData data)
	{
		if (data == null)
		{
			return;
		}
		bool isUtage = data.MusicId >= 100000;
		musicJacket.texture = data.Jacket;
		MusicNameText.SetData(data.Name);
		if (achievementCover != null)
		{
			achievementCover.SetActive(value: false);
		}
		if (syncCover != null)
		{
			syncCover.SetActive(value: false);
		}
		if (achievement2PCover != null)
		{
			achievement2PCover.SetActive(value: false);
		}
		_singleAchievementCounter.gameObject.SetActive(value: true);
		_multiAchievementCounter.gameObject.SetActive(value: true);
		rankText.gameObject.SetActive(value: true);
		syncText.gameObject.SetActive(value: true);
		syncTextOutline.gameObject.SetActive(value: true);
		_isSpecialMusic = false;
		if (GameManager.IsKaleidxScopeMode)
		{
			if (Singleton<KaleidxScopeManager>.Instance.IsHideMusicData())
			{
				if (_randomMojibake == null)
				{
					_randomMojibake = base.gameObject.AddComponent<RandomMojibakeText>();
				}
				_randomMojibake.initialize(MusicNameText, 20, isRandomAnim: false);
				_isSpecialMusic = true;
			}
			if (Singleton<KaleidxScopeManager>.Instance.IsSpecialMusicTrack())
			{
				_singleAchievementCounter.gameObject.SetActive(value: false);
				_multiAchievementCounter.gameObject.SetActive(value: false);
				rankText.gameObject.SetActive(value: false);
				syncText.gameObject.SetActive(value: false);
				syncTextOutline.gameObject.SetActive(value: false);
				if (achievementCover != null)
				{
					achievementCover.SetActive(value: true);
				}
				if (syncCover != null)
				{
					syncCover.SetActive(value: true);
				}
				if (achievement2PCover != null)
				{
					achievement2PCover.SetActive(value: true);
				}
			}
		}
		Setlevel(data.LevelID, data.MusicDifficultyID, isUtage);
		SetScoreKind(data.Kind, isUtage, data.UtagePlayStyle == UtagePlayStyle.DoublePlayerScore);
		_utageText.text = data.UtageKanji;
		ResetMusicNameScrollPosition();
		SetDifficulty((MusicDifficultyID)data.MusicDifficultyID, isUtage);
		if (GameManager.IsKaleidxScopeMode)
		{
			longMusicObject.SetActive(value: false);
			longMusicUtageObject.SetActive(value: false);
		}
		else if (GameManager.IsUtage)
		{
			longMusicObject.SetActive(value: false);
			longMusicUtageObject.SetActive(data.LongMusic);
		}
		else
		{
			longMusicObject.SetActive(data.LongMusic);
			longMusicUtageObject.SetActive(value: false);
		}
	}

	public void SetGameData(MessageGamePlayData data)
	{
		SetDiff(data.Diff);
		SetAchievement(data.Score);
		SetUtageDoublePLayerScore(data.UtageDoublePlayerScore);
		SetRank(data.Rank);
		SetSync(data.Sync);
	}

	public void SetDifficulty(MusicDifficultyID difficulty, bool isUtage)
	{
		string text = "";
		text = difficulty switch
		{
			MusicDifficultyID.Basic => "BSC", 
			MusicDifficultyID.Advanced => "ADV", 
			MusicDifficultyID.Expert => "EXP", 
			MusicDifficultyID.Master => "MST", 
			MusicDifficultyID.ReMaster => "MST_Re", 
			_ => "TYI", 
		};
		if (isUtage)
		{
			text = "UTG";
		}
		difficultyImage.sprite = Resources.Load<Sprite>("Process/Common/Sprites/UpperMonitor/UI_UPE_MBase_" + text);
		musicJacketBgImage.sprite = Resources.Load<Sprite>("Process/Common/Sprites/UpperMonitor/UI_UPE_MusicJacket_Base_" + text);
	}

	public void ResetMusicNameScrollPosition()
	{
		MusicNameText.ResetPosition();
	}

	public void SetVisibles(bool isSingle)
	{
		if (isSingle)
		{
			musicJacketRoot.SetActive(value: true);
			singlePlayObject.SetActive(value: true);
			multiPlayObject.SetActive(value: false);
		}
		else
		{
			musicJacketRoot.SetActive(!GameManager.IsEventMode);
			singlePlayObject.SetActive(value: false);
			multiPlayObject.SetActive(value: true);
			multiNormalObject.SetActive(!SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.IsEventMode);
			multiTournamentObject.SetActive(SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.gameSetting.IsEventMode);
		}
	}

	public void Setlevel(int levelID, int difficulty, bool isUtage)
	{
		string levelNum = ((MusicLevelID)levelID).GetLevelNum();
		Sprite[] array = CommonPrefab.GetMusicLevelSprites(difficulty);
		if (isUtage)
		{
			array = CommonPrefab.GetUtageMusicLevelSprites();
		}
		_difficultySingle.SetSpriteSheet(array);
		_difficultyDouble.SetSpriteSheet(array);
		_levelTextImage.sprite = array[14];
		int num = (levelNum.Contains("+") ? (levelNum.Length - 1) : levelNum.Length);
		if (2 <= num)
		{
			_difficultyDouble.gameObject.SetActive(value: true);
			_difficultyDouble.ChangeText(levelNum.PadRight(3));
			_difficultySingle.gameObject.SetActive(value: false);
		}
		else
		{
			_difficultySingle.gameObject.SetActive(value: true);
			_difficultySingle.ChangeText(levelNum.PadRight(3));
			_difficultyDouble.gameObject.SetActive(value: false);
		}
		if (isUtage)
		{
			if (2 <= num)
			{
				_utageQuestionMarkSingleDigit.SetActive(value: false);
				_utageQuestionMarkDoubleDigit.SetActive(value: true);
			}
			else
			{
				_utageQuestionMarkSingleDigit.SetActive(value: true);
				_utageQuestionMarkDoubleDigit.SetActive(value: false);
			}
		}
		else
		{
			_utageQuestionMarkSingleDigit.SetActive(value: false);
			_utageQuestionMarkDoubleDigit.SetActive(value: false);
		}
		if (_isSpecialMusic)
		{
			_noiseLevel.gameObject.SetActive(value: true);
			_noiseLevel.ChangeSprite(difficulty);
		}
		else
		{
			_noiseLevel.gameObject.SetActive(value: false);
		}
	}

	public void SetScoreKind(ConstParameter.ScoreKind kind, bool isUtage, bool utageDoublePlayerScore)
	{
		switch (kind)
		{
		case ConstParameter.ScoreKind.Deluxe:
			_scoreKind.ChangeSprite(0);
			break;
		case ConstParameter.ScoreKind.Standard:
			_scoreKind.ChangeSprite(1);
			break;
		}
		_scoreKind.gameObject.SetActive(!isUtage);
		_scoreKindUtage.SetActive(isUtage);
		_scoreKindUtageDoublePlayerMark.SetActive(utageDoublePlayerScore);
	}

	public void SetAchievement(uint score)
	{
		if (singlePlayObject.activeSelf)
		{
			_singleAchievementCounter.SetAchievement(0u, score);
			_singleAchievementCounter.OnClipTailEnd();
		}
		else if (multiPlayObject.activeSelf)
		{
			_multiAchievementCounter.SetAchievement(0u, score);
			_multiAchievementCounter.OnClipTailEnd();
		}
	}

	public void SetUtageDoublePLayerScore(bool utageDoublePlayerScore)
	{
		if (multiPlayObject.activeSelf)
		{
			_multiAchievementCounter.SetUtageDoublePLayerScore(utageDoublePlayerScore);
		}
	}

	public void SetRank(uint order)
	{
		if (multiPlayObject.activeSelf)
		{
			rankText.ChangeSprite((int)order);
			rankTournamentText.ChangeSprite((int)order);
		}
	}

	public void SetSync(uint sync)
	{
		if (multiPlayObject.activeSelf)
		{
			syncText.ChangeText(StringEx.ToStringInt((int)sync, ' ', 4));
			syncTextOutline.ChangeText(StringEx.ToStringInt((int)sync, ' ', 4));
		}
	}

	public void SetDiff(int diff)
	{
		if (GameManager.IsEventMode)
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			if (diff / 10000 == 0 && diff < 0)
			{
				text = Convert.ToString(-diff).PadLeft(8, '0');
				text2 = "  -0";
				text3 = "." + text.Substring(4, 4) + "%";
			}
			else
			{
				text = Convert.ToString(diff).PadLeft(8, '0');
				text2 = $"{(diff / 10000).ToString(),4}";
				text3 = "." + text.Substring(4, 4) + "%";
			}
			_achieveNum.ChangeText(text2);
			_achieveNumMain.ChangeText(text2);
			_achieveNumDenomi.ChangeText(text3);
			_achieveNumDenomiMain.ChangeText(text3);
			int rankColor = (int)GameAchiveNum.GetRankColor(diff);
			_achieveNumMain.SetColor(CommonScriptable.GetColorSetting().GameGaugeNumColor[rankColor]);
			_achieveNumDenomiMain.SetColor(CommonScriptable.GetColorSetting().GameGaugeNumColor[rankColor]);
		}
	}

	public void ViewUpdate()
	{
		MusicNameText.ViewUpdate();
	}

	public void ResetInfomation()
	{
		musicJacket.texture = null;
		MusicNameText.SetData("");
		_difficultySingle.ChangeText("0 ", "0 ");
		_difficultyDouble.ChangeText("00 ", "#0 ");
		SetAchievement(0u);
		SetUtageDoublePLayerScore(utageDoublePlayerScore: false);
		SetRank(1u);
		SetSync(0u);
		SetDiff(0);
		SetVisibles(isSingle: true);
	}
}
