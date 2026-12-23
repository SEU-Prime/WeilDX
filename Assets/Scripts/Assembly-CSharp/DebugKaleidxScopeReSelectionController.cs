using System.Collections.Generic;
using System.Text;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using TMPro;
using UnityEngine;

public class DebugKaleidxScopeReSelectionController : MonoBehaviour
{
	[SerializeField]
	private GameObject visableControlObject;

	[SerializeField]
	private TextMeshProUGUI text;

	public void SetVisable(bool visable)
	{
		visableControlObject.SetActive(visable);
	}

	public void UpdateText(int monitorIndex)
	{
		StringBuilder stringBuilder = new StringBuilder("カレイドスコープ課題曲(Kで再抽選)");
		stringBuilder.Append("\n");
		List<int> list = Singleton<KaleidxScopeManager>.Instance.scoreIdList[monitorIndex];
		int num = 1;
		foreach (int item in list)
		{
			stringBuilder.Append(num.ToString());
			stringBuilder.Append("曲目：");
			num++;
			int id = item / 100;
			MusicData music = Singleton<DataManager>.Instance.GetMusic(id);
			if (music != null)
			{
				stringBuilder.Append(music.name.str);
			}
			else
			{
				stringBuilder.Append("楽曲情報の取得が失敗しました！");
			}
			stringBuilder.Append("\n");
		}
		text.SetText(stringBuilder.ToString());
	}
}
