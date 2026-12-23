using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using TMPro;
using UI;
using UnityEngine;

public class TimelineRoot : MonoBehaviour
{
	private enum TextureName
	{
		Played,
		NoPlay
	}

	[Header("楽曲下地")]
	[SerializeField]
	private MultipleImage _lv_Base;

	[Header("達成率")]
	[SerializeField]
	private MultipleImage _achivement_Base;

	[SerializeField]
	private TextMeshProUGUI _achivement_Text;

	[SerializeField]
	private TextMeshProUGUI _achivement_decimal_Text;

	[SerializeField]
	private TextMeshProUGUI _achivement_percent_Text;

	[Header("クリアランク")]
	[SerializeField]
	private MultipleImage _clearRank_Base;

	[SerializeField]
	private MultipleImage _clearRank_Image;

	[Header("でらっくスコア")]
	[SerializeField]
	private GameObject _deluxScore_Obj;

	[SerializeField]
	private GameObject _deluxScore_BaseObj;

	[SerializeField]
	private GameObject _deluxScore_StarObj;

	[SerializeField]
	private TextMeshProUGUI _deluxScore_Best;

	[SerializeField]
	private TextMeshProUGUI _deluxScore_Max;

	[SerializeField]
	private Animator _deluxScore_Anim;

	[Header("ノーツデザイナー名")]
	[SerializeField]
	private CustomTextScroll _noteDesignerName_Text;

	[Header("BPM")]
	[SerializeField]
	private TextMeshProUGUI _BPM_Text;

	[Header("コンボメダル")]
	[SerializeField]
	private MultipleImage _comboRank_Image;

	[Header("Syncメダル")]
	[SerializeField]
	private MultipleImage _syncRank_Image;

	[Header("DBテキスト")]
	[SerializeField]
	private TextMeshProUGUI _notesDesignerTitle_Text;

	public void Initialise(MusicData musicData, int monitorIndex)
	{
		int num = -1;
		uint num2 = 0u;
		uint dxScoreMax = 0u;
		bool flag = false;
		MusicClearrankID musicClearrankID = MusicClearrankID.Invalid;
		PlayComboflagID index = PlayComboflagID.None;
		PlaySyncflagID index2 = PlaySyncflagID.None;
		int num3 = GameManager.SelectDifficultyID[monitorIndex];
		UserScore value = null;
		Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).ScoreDic[num3].TryGetValue(musicData.GetID(), out value);
		if (value != null)
		{
			flag = true;
			num = (int)value.achivement;
			musicClearrankID = GameManager.GetClearRank(num, musicData.utagePlayStyle == UtagePlayStyle.DoublePlayerScore);
			index = value.combo;
			index2 = value.sync;
			num2 = value.deluxscore;
			dxScoreMax = (uint)(musicData.notesData[num3].maxNotes * 3);
		}
		_lv_Base.ChangeSprite(num3);
		if (musicData.GetID() >= 100000)
		{
			_lv_Base.ChangeSprite(10);
		}
		_achivement_Base.ChangeSprite((!flag) ? 1 : 0);
		_clearRank_Base.ChangeSprite((!flag) ? 1 : 0);
		if (num >= 0)
		{
			_achivement_Text.gameObject.SetActive(value: true);
			_achivement_decimal_Text.gameObject.SetActive(value: true);
			_achivement_percent_Text.gameObject.SetActive(value: true);
			int num4 = num / 10000;
			_achivement_Text.SetText(num4.ToString());
			_achivement_decimal_Text.SetText("." + num.ToString("0000000").Substring(3, 4));
		}
		else
		{
			_achivement_Text.gameObject.SetActive(value: false);
			_achivement_decimal_Text.gameObject.SetActive(value: false);
			_achivement_percent_Text.gameObject.SetActive(value: false);
		}
		if (musicClearrankID != MusicClearrankID.Invalid)
		{
			_clearRank_Image.gameObject.SetActive(value: true);
			_clearRank_Image.ChangeSprite((int)musicClearrankID);
		}
		else
		{
			_clearRank_Image.gameObject.SetActive(value: false);
		}
		if (num2 != 0)
		{
			_deluxScore_Obj.SetActive(value: true);
			_deluxScore_Best.SetText(num2.ToString());
			_deluxScore_Max.SetText(dxScoreMax.ToString());
			SetDeluxScoreAnimation(num2, dxScoreMax);
		}
		else
		{
			_deluxScore_Obj.SetActive(value: false);
		}
		string str = musicData.notesData[num3].notesDesigner.str;
		SetNotesDesignerName(num3, str);
		SetBPM(musicData.bpm);
		_comboRank_Image.ChangeSprite((int)index);
		_syncRank_Image.ChangeSprite((int)index2);
		Vector2 sizeDelta = _noteDesignerName_Text.GetComponent<RectTransform>().sizeDelta;
		_noteDesignerName_Text.GetComponent<RectTransform>().sizeDelta = new Vector2(sizeDelta.x, sizeDelta.y + 4f);
		_notesDesignerTitle_Text.text = CommonMessageID.NotesDesignerTitle.GetName();
	}

	private void SetDeluxScoreAnimation(uint dxScore, uint dxScoreMax)
	{
		_deluxScore_BaseObj.SetActive(value: true);
		_deluxScore_StarObj.SetActive(value: true);
		if (dxScoreMax != 0)
		{
			switch (GameManager.GetDeluxcoreRank((int)(dxScore * 100 / dxScoreMax)))
			{
			case DeluxcorerankrateID.Rank_00:
				_deluxScore_Anim.Play("Star_None");
				_deluxScore_BaseObj.SetActive(value: false);
				_deluxScore_StarObj.SetActive(value: false);
				break;
			case DeluxcorerankrateID.Rank_01:
				_deluxScore_Anim.Play("DXScore_01");
				break;
			case DeluxcorerankrateID.Rank_02:
				_deluxScore_Anim.Play("DXScore_02");
				break;
			case DeluxcorerankrateID.Rank_03:
				_deluxScore_Anim.Play("DXScore_03");
				break;
			case DeluxcorerankrateID.Rank_04:
				_deluxScore_Anim.Play("DXScore_04");
				break;
			case DeluxcorerankrateID.Rank_05:
				_deluxScore_Anim.Play("DXScore_05");
				break;
			default:
				_deluxScore_Anim.Play("Star_None");
				_deluxScore_BaseObj.SetActive(value: false);
				_deluxScore_StarObj.SetActive(value: false);
				break;
			}
		}
		else
		{
			_deluxScore_Anim.Play("Star_None");
			_deluxScore_BaseObj.SetActive(value: false);
			_deluxScore_StarObj.SetActive(value: false);
		}
	}

	private void SetNotesDesignerName(int difficulty, string notesDesignerName)
	{
		if (_noteDesignerName_Text != null)
		{
			if (difficulty <= 1 && notesDesignerName == "")
			{
				_noteDesignerName_Text.SetData("-");
			}
			else
			{
				_noteDesignerName_Text.SetData(notesDesignerName);
			}
		}
	}

	private void SetBPM(int bpm)
	{
		if (_BPM_Text != null)
		{
			if (bpm >= 0)
			{
				_BPM_Text.text = "BPM " + bpm.ToString("000");
			}
			else
			{
				_BPM_Text.text = "BPM ???";
			}
		}
	}

	private void Update()
	{
		_noteDesignerName_Text.ViewUpdate();
	}
}
