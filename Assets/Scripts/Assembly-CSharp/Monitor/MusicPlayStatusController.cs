using System;
using DB;
using Manager;
using Process;
using TMPro;
using UnityEngine;

namespace Monitor
{
	public class MusicPlayStatusController : MonoBehaviour
	{
		[SerializeField]
		private GameObject _rankAll;

		[SerializeField]
		private GameObject _fcAp;

		[SerializeField]
		private GameObject _sync;

		[SerializeField]
		private GameObject _dxScore;

		[SerializeField]
		private GameObject _average;

		[SerializeField]
		private GameObject _clearNum;

		[SerializeField]
		[Header("DBテキスト")]
		private TextMeshProUGUI _averageText;

		[SerializeField]
		private TextMeshProUGUI _clearText;

		private PlaystatusTabID _nowType;

		private GameObject[] _dispType = new GameObject[6];

		private int _monitorIndex;

		private int _category = -1;

		private IMusicSelectProcess _selectProcess;

		public void Initialize(IMusicSelectProcess selectProcess, int monitorIndex)
		{
			_monitorIndex = monitorIndex;
			_averageText.text = CommonMessageID.MusicPlayStatusAverage.GetName();
			_clearText.text = CommonMessageID.MusicPlayStatusClear.GetName();
			_average.transform.GetChild(0).gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(300f, 48f);
			_average.transform.GetChild(0).GetChild(0).gameObject.transform.localPosition = new Vector3(-125f, 1f, 0f);
			_average.transform.GetChild(0).GetChild(1).gameObject.transform.localPosition = new Vector3(-48f, 1f, 0f);
			_average.transform.GetChild(0).GetChild(1).gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(145f, 20f);
			_average.transform.GetChild(0).GetChild(2).gameObject.transform.localPosition += new Vector3(20f, 0f, 0f);
			_average.transform.GetChild(0).GetChild(3).gameObject.transform.localPosition += new Vector3(20f, 0f, 0f);
			_average.transform.GetChild(0).GetChild(4).gameObject.transform.localPosition += new Vector3(20f, 0f, 0f);
			_average.transform.GetChild(0).GetChild(5).gameObject.transform.localPosition += new Vector3(20f, 0f, 0f);
			_clearNum.transform.GetChild(0).GetChild(0).gameObject.transform.localPosition = new Vector3(-125f, 1f, 0f);
			_clearNum.transform.GetChild(0).GetChild(1).gameObject.transform.localPosition = new Vector3(-48f, 1f, 0f);
			_clearNum.transform.GetChild(0).GetChild(1).gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(145f, 20f);
			_dispType[2] = _rankAll;
			_dispType[3] = _fcAp;
			_dispType[4] = _sync;
			_dispType[5] = _dxScore;
			_dispType[1] = _average;
			_dispType[0] = _clearNum;
			GameObject[] dispType = _dispType;
			for (int i = 0; i < dispType.Length; i++)
			{
				dispType[i].SetActive(value: false);
			}
			_selectProcess = selectProcess;
		}

		public void SetActive(bool active)
		{
			base.gameObject.SetActive(active);
		}

		public void SetType(PlaystatusTabID type)
		{
			_dispType[(int)_nowType].SetActive(value: false);
			_dispType[(int)type].SetActive(value: true);
			_nowType = type;
		}

		private void SetNumString(int num, int total, ref string text)
		{
			if (num == total)
			{
				text = "全部!";
			}
			else
			{
				text = num.ToString();
			}
		}

		public void SetData(bool forceSet = false)
		{
			int currentCategorySelect = _selectProcess.CurrentCategorySelect;
			MusicSelectProcess.GenreSelectData genreSelectData = _selectProcess.GetGenreSelectData(_monitorIndex, 0);
			if ((genreSelectData != null && _category != currentCategorySelect) || forceSet)
			{
				_category = currentCategorySelect;
				int totalMusicNum = genreSelectData.totalMusicNum;
				string text = "";
				SetNumString(genreSelectData.GetOverRankNum(MusicClearrankID.Rank_A), totalMusicNum, ref text);
				_rankAll.transform.GetChild(0).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.GetOverRankNum(MusicClearrankID.Rank_S), totalMusicNum, ref text);
				_rankAll.transform.GetChild(1).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.GetOverRankNum(MusicClearrankID.Rank_SP), totalMusicNum, ref text);
				_rankAll.transform.GetChild(2).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.GetOverRankNum(MusicClearrankID.Rank_SS), totalMusicNum, ref text);
				_rankAll.transform.GetChild(3).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.GetOverRankNum(MusicClearrankID.Rank_SSP), totalMusicNum, ref text);
				_rankAll.transform.GetChild(4).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.GetOverRankNum(MusicClearrankID.Rank_SSS), totalMusicNum, ref text);
				_rankAll.transform.GetChild(5).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.GetOverRankNum(MusicClearrankID.Rank_SSSP), totalMusicNum, ref text);
				_rankAll.transform.GetChild(6).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.fcNum, totalMusicNum, ref text);
				_fcAp.transform.GetChild(0).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.fcpNum, totalMusicNum, ref text);
				_fcAp.transform.GetChild(1).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.apNum, totalMusicNum, ref text);
				_fcAp.transform.GetChild(2).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.appNum, totalMusicNum, ref text);
				_fcAp.transform.GetChild(3).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.spNum, totalMusicNum, ref text);
				_sync.transform.GetChild(0).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.fsNum, totalMusicNum, ref text);
				_sync.transform.GetChild(1).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.fspNum, totalMusicNum, ref text);
				_sync.transform.GetChild(2).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.fsdNum, totalMusicNum, ref text);
				_sync.transform.GetChild(3).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.fsdpNum, totalMusicNum, ref text);
				_sync.transform.GetChild(4).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.GetOverDxScoreNum(DeluxcorerankrateID.Rank_01), totalMusicNum, ref text);
				_dxScore.transform.GetChild(0).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.GetOverDxScoreNum(DeluxcorerankrateID.Rank_02), totalMusicNum, ref text);
				_dxScore.transform.GetChild(1).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.GetOverDxScoreNum(DeluxcorerankrateID.Rank_03), totalMusicNum, ref text);
				_dxScore.transform.GetChild(2).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.GetOverDxScoreNum(DeluxcorerankrateID.Rank_04), totalMusicNum, ref text);
				_dxScore.transform.GetChild(3).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				SetNumString(genreSelectData.GetOverDxScoreNum(DeluxcorerankrateID.Rank_05), totalMusicNum, ref text);
				_dxScore.transform.GetChild(4).GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
				uint num = genreSelectData.totalAchivement / (uint)genreSelectData.totalMusicNum;
				string text2 = Convert.ToString(num).PadLeft(7, '0');
				string text3 = (num / 10000).ToString();
				string text4 = text2.Substring(3, 4);
				_average.transform.GetChild(0).GetChild(2).gameObject.GetComponent<TextMeshProUGUI>().text = text3;
				_average.transform.GetChild(0).GetChild(4).gameObject.GetComponent<TextMeshProUGUI>().text = text4;
				_clearNum.transform.GetChild(0).GetChild(2).gameObject.GetComponent<TextMeshProUGUI>().text = genreSelectData.GetOverRankNum(MusicClearrankID.Rank_A).ToString();
				_clearNum.transform.GetChild(0).GetChild(4).gameObject.GetComponent<TextMeshProUGUI>().text = genreSelectData.totalMusicNum.ToString();
			}
		}

		private void Update()
		{
			int num = (int)_nowType;
			if (DebugInput.GetKeyDown(KeyCode.UpArrow))
			{
				num--;
			}
			else if (DebugInput.GetKeyDown(KeyCode.DownArrow))
			{
				num++;
			}
			if (num < 0)
			{
				num = 5;
			}
			else if (num > 5)
			{
				num = 0;
			}
			if (num != (int)_nowType)
			{
				SetType((PlaystatusTabID)num);
				SetData(forceSet: true);
			}
		}
	}
}
