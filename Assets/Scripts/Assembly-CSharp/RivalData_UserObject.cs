using Manager.UserDatas;
using TMPro;
using UI;
using UnityEngine;

public class RivalData_UserObject : MonoBehaviour
{
	[SerializeField]
	[Header("ユーザー名")]
	private TextMeshProUGUI _userNameText;

	[SerializeField]
	[Header("達成率表示の親オブジェクト")]
	private GameObject _achivementObject;

	[SerializeField]
	[Header("達成率表示")]
	private TextMeshProUGUI _achivementInt;

	[SerializeField]
	private TextMeshProUGUI _achivementDecimal;

	[SerializeField]
	[Header("でらっくスコア表示の親オブジェクト")]
	private GameObject _deluxScoreObject;

	[SerializeField]
	[Header("でらっくスコア表示")]
	private TextMeshProUGUI _deluxScore;

	[SerializeField]
	private MultipleImage _deluxScoreIcon;

	[SerializeField]
	[Header("下地(自身のスコアの場合表示)")]
	private GameObject _baseMyScore;

	[SerializeField]
	[Header("下地(順位によって色が変わる)")]
	private MultipleImage _base;

	[SerializeField]
	[Header("順位")]
	private MultipleImage _order;

	public void SetRivalScore(UserRivalScoreData rivalScoreData, RivalDataObject.RivalScoreType rivalScoreType)
	{
		if (!rivalScoreData.isView)
		{
			return;
		}
		_userNameText.SetText(rivalScoreData.UserName);
		_baseMyScore.SetActive(rivalScoreData.isMyScore);
		_base.ChangeSprite(rivalScoreData.Rank);
		_order.ChangeSprite(rivalScoreData.Rank);
		_achivementObject.SetActive(rivalScoreType == RivalDataObject.RivalScoreType.Achivement);
		_deluxScoreObject.SetActive(rivalScoreType == RivalDataObject.RivalScoreType.DeluxScore);
		if (rivalScoreType == RivalDataObject.RivalScoreType.Achivement || rivalScoreType != RivalDataObject.RivalScoreType.DeluxScore)
		{
			if (rivalScoreData.Achievement >= 0)
			{
				int num = rivalScoreData.Achievement / 10000;
				_achivementInt.SetText(num.ToString());
				_achivementDecimal.SetText("." + rivalScoreData.Achievement.ToString("0000000").Substring(3, 4));
			}
			else
			{
				_achivementInt.SetText("");
				_achivementDecimal.SetText("―");
			}
		}
		else
		{
			if (rivalScoreData.Deluxscore >= 0)
			{
				_deluxScore.SetText(rivalScoreData.Deluxscore.ToString());
			}
			else
			{
				_deluxScore.SetText("―");
			}
			_deluxScoreIcon.ChangeSprite((int)rivalScoreData.DeluxcoreRankRate);
		}
	}
}
