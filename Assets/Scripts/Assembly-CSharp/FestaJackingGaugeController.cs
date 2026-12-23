using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Net.VO.Mai2;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Util;

public class FestaJackingGaugeController : MonoBehaviour
{
	public enum FestaSideID
	{
		Festa01,
		Festa02,
		Festa03,
		Max
	}

	[SerializeField]
	private List<CustomImage> festaSideList;

	[SerializeField]
	private TextMeshProUGUI jackingSideText;

	[SerializeField]
	private GameObject normalGaugeObj;

	[SerializeField]
	private GameObject drawGaugeObj;

	[SerializeField]
	private Image jackingFestaSideOutline;

	private void Start()
	{
		SetFestaSideUI();
	}

	public void SetFestaSideUI()
	{
		if (!Singleton<FestaManager>.Instance.isOpenFesta || festaSideList.Count < 3)
		{
			return;
		}
		GameFestaData gameFestaData = Singleton<OperationManager>.Instance.GetGameFesta().gameFestaData;
		Net.VO.Mai2.FestaSideData[] festaSideDataList = gameFestaData.festaSideDataList;
		if (festaSideDataList.Length < 3)
		{
			return;
		}
		SortedList<int, Manager.MaiStudio.FestaSideData> sortedList = new SortedList<int, Manager.MaiStudio.FestaSideData>();
		Dictionary<int, Net.VO.Mai2.FestaSideData> dictionary = new Dictionary<int, Net.VO.Mai2.FestaSideData>();
		for (int i = 0; i < festaSideDataList.Length; i++)
		{
			Net.VO.Mai2.FestaSideData value = festaSideDataList[i];
			Manager.MaiStudio.FestaSideData festaSide = Singleton<DataManager>.Instance.GetFestaSide(value.festaSideId);
			if (festaSide == null)
			{
				return;
			}
			sortedList.Add(festaSide.priority, festaSide);
			dictionary.Add(value.festaSideId, value);
		}
		List<float> list = new List<float>();
		bool isDraw = Singleton<FestaManager>.Instance.isDraw;
		for (int j = 0; j < 3; j++)
		{
			list.Add((float)dictionary[sortedList.Values[j].name.id].advantagePercent / 100f);
			if (isDraw)
			{
				list[j] = 1f / 3f;
			}
		}
		float num = 0f;
		for (int k = 0; k < 3; k++)
		{
			list[k] = Mathf.Clamp(list[k], 0.04f, 1f);
			num += list[k];
		}
		for (int l = 0; l < 3; l++)
		{
			list[l] = list[l] / num * 1f;
		}
		for (int m = 0; m < 3; m++)
		{
			switch (m)
			{
			case 0:
			case 2:
				list[m] -= 0.005f;
				break;
			case 1:
				list[m] -= 0.01f;
				break;
			}
		}
		for (int n = 0; n < 3; n++)
		{
			CustomImage customImage = festaSideList[n];
			switch (n)
			{
			case 0:
			case 2:
				customImage.fillAmount = list[n];
				break;
			case 1:
			{
				customImage.rectTransform.localScale = new Vector2(list[n], 1f);
				float x = (list[0] - list[2]) * 0.5f * customImage.rectTransform.sizeDelta.x;
				customImage.rectTransform.localPosition = new Vector3(x, 0f, 0f);
				break;
			}
			}
			customImage.color = Utility.ConvertColor(sortedList.Values[n].color);
		}
		normalGaugeObj.SetActive(!isDraw);
		drawGaugeObj.SetActive(isDraw);
		if (!isDraw)
		{
			int jackingFestaSideId = gameFestaData.jackingFestaSideId;
			int priority = Singleton<DataManager>.Instance.GetFestaSide(jackingFestaSideId).priority;
			jackingFestaSideOutline.color = Utility.ConvertColor(sortedList[priority].color);
			jackingSideText.SetText(sortedList[priority].name.str);
		}
	}
}
