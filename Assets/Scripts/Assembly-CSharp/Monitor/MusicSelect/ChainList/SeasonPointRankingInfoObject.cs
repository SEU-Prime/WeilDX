using DB;
using TMPro;
using UnityEngine;

namespace Monitor.MusicSelect.ChainList
{
	public class SeasonPointRankingInfoObject : MonoBehaviour
	{
		[SerializeField]
		[Header("シーズンNo.")]
		private TextMeshProUGUI _seasonNo;

		[SerializeField]
		[Header("開催期間")]
		private TextMeshProUGUI _openDate;

		[SerializeField]
		[Header("現在のポイント")]
		private TextMeshProUGUI _nowPoint;

		[SerializeField]
		[Header("spのオブジェクト")]
		private GameObject _spObj;

		[SerializeField]
		[Header("集計中のオブジェクト")]
		private GameObject _countingObj;

		[SerializeField]
		[Header("報酬テキスト")]
		private TextMeshProUGUI _rewardText;

		[SerializeField]
		[Header("アニメーション")]
		private Animator _mainAnim;

		[SerializeField]
		[Header("DBテキスト")]
		private TextMeshProUGUI _textSeason;

		[SerializeField]
		private TextMeshProUGUI _textSeasonPointTitle;

		private bool _isFadeIn;

		private void Awake()
		{
			base.gameObject.SetActive(value: false);
		}

		public void SetSeasonInfo(int seasonNo, string openDate, int point, string rewardText)
		{
			_seasonNo.text = seasonNo.ToString();
			_openDate.text = openDate;
			_rewardText.text = rewardText;
			_nowPoint.text = point.ToString();
			if (point > 0)
			{
				_nowPoint.gameObject.SetActive(value: true);
				_spObj.SetActive(value: true);
				_countingObj.SetActive(value: false);
			}
			else
			{
				_nowPoint.gameObject.SetActive(value: false);
				_spObj.SetActive(value: false);
				_countingObj.SetActive(value: true);
			}
			_textSeason.text = CommonMessageID.FriendSeason.GetName();
			_textSeasonPointTitle.text = CommonMessageID.FriendSeasonTotalSeasonPoint.GetName();
		}

		public void FadeIn()
		{
			if (!_isFadeIn)
			{
				_mainAnim.Play("In");
				_isFadeIn = true;
			}
		}

		public void FadeOut()
		{
			if (_isFadeIn)
			{
				_mainAnim.Play("Out");
				_isFadeIn = false;
			}
		}
	}
}
