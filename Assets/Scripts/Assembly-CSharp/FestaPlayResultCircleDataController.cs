using DB;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FestaPlayResultCircleDataController : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI updateDate;

	[SerializeField]
	private Image festaSideColor;

	[SerializeField]
	private TextMeshProUGUI festaSideName;

	[SerializeField]
	private TextMeshProUGUI rankInPlaceNum;

	[SerializeField]
	private TextMeshProUGUI rankInPlaceText;

	[SerializeField]
	private TextMeshProUGUI totalFestaPointInPlace;

	[SerializeField]
	private TextMeshProUGUI totalFestaPointInPlaceText;

	[SerializeField]
	private TextMeshProUGUI untilRewardPoint;

	[SerializeField]
	private GameObject rewardBaseObj;

	[SerializeField]
	private TextMeshProUGUI title;

	private void Awake()
	{
		title.SetText(CirclefestaID.PlayResultCircleDataTitle.GetName());
		rankInPlaceText.SetText(CirclefestaID.PlayResultRankInPlaceText.GetName());
		totalFestaPointInPlaceText.SetText(CirclefestaID.TotalFestaPointInPlaceText.GetName());
	}

	public void SetUpdateDate(string date)
	{
		string text = string.Format(CirclefestaID.PlayResultUpdateDate.GetName(), date);
		updateDate.SetText(text);
	}

	public void SetFestaSideName(string name)
	{
		festaSideName.SetText(name);
	}

	public void SetRankInPlace(int num)
	{
		string text = string.Format(CirclefestaID.PlayResultRankInPlaceNum.GetName(), (num == 0) ? "-" : num.ToString("N0"));
		rankInPlaceNum.SetText(text);
	}

	public void SetTotalFestaPointInPlace(int num)
	{
		string text = string.Format(CirclefestaID.TotalFestaPointInPlaceNum.GetName(), num.ToString("N0"));
		totalFestaPointInPlace.SetText(text);
	}

	public void SetUntilRewardPoint(int num)
	{
		string text = string.Format(CirclefestaID.PlayResultRewardPoint.GetName(), num.ToString("N0"));
		untilRewardPoint.SetText(text);
	}

	public void SetUntilRewardPointVisable(bool visable)
	{
		rewardBaseObj.SetActive(visable);
	}

	public void SetFestaSideColor(Color color)
	{
		festaSideColor.color = color;
	}
}
