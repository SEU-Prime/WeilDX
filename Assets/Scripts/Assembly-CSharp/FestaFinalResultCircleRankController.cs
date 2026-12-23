using DB;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FestaFinalResultCircleRankController : MonoBehaviour
{
	[SerializeField]
	private Image festaSideColor;

	[SerializeField]
	private TextMeshProUGUI rankInPlace;

	[SerializeField]
	private TextMeshProUGUI title;

	[SerializeField]
	private TextMeshProUGUI rankTitle;

	[SerializeField]
	private CircleRankController circleRankController;

	[SerializeField]
	private GameObject circleRankObj;

	private void Awake()
	{
		title.SetText(CirclefestaID.FinalResultTitle.GetName());
		rankTitle.SetText(CirclefestaID.FinalResultRankTitle.GetName());
	}

	public void SetFestaSideColor(Color color)
	{
		festaSideColor.color = color;
	}

	public void SetRankInPlace(int num)
	{
		string text = string.Format(CirclefestaID.FinalResultRankInPlace.GetName(), (num <= 0) ? "-" : num.ToString("N0"));
		rankInPlace.SetText(text);
	}

	public void SetCircleRankData(CircleClassID circleClassID, string circleName, int rankInPlace)
	{
		if (rankInPlace <= 0)
		{
			SetCircleRankVisable(visable: false);
			return;
		}
		SetCircleRankVisable(visable: true);
		circleRankController.SetCircleClassColor(circleClassID);
		circleRankController.SetCircleName(circleName);
	}

	private void SetCircleRankVisable(bool visable)
	{
		circleRankObj.SetActive(visable);
	}
}
