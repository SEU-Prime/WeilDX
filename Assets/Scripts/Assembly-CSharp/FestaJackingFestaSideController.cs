using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Util;

public class FestaJackingFestaSideController : MonoBehaviour
{
	[SerializeField]
	private Image festaSideBg;

	[SerializeField]
	private TextMeshProUGUI festaSideName;

	[SerializeField]
	private GameObject normalObj;

	[SerializeField]
	private GameObject drawObj;

	[SerializeField]
	private TextMeshProUGUI festaSideNameDraw;

	private void Start()
	{
		SetJeckingFestaSide();
	}

	public void SetJeckingFestaSide()
	{
		if (!Singleton<FestaManager>.Instance.isOpenFesta)
		{
			return;
		}
		int jackingFestaSideId = Singleton<OperationManager>.Instance.GetGameFesta().gameFestaData.jackingFestaSideId;
		bool isDraw = Singleton<FestaManager>.Instance.isDraw;
		normalObj.SetActive(!isDraw);
		drawObj.SetActive(isDraw);
		if (!isDraw)
		{
			FestaSideData festaSide = Singleton<DataManager>.Instance.GetFestaSide(jackingFestaSideId);
			if (festaSide != null)
			{
				festaSideBg.color = Utility.ConvertColor(festaSide.color);
				festaSideName.SetText(festaSide.name.str);
			}
		}
		else
		{
			festaSideNameDraw.SetText(CirclefestaID.FestaSideNameDrawText.GetName());
		}
	}
}
