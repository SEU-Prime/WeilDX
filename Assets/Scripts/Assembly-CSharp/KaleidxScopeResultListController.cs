using System.Collections.Generic;
using TMPro;
using Timeline;
using UnityEngine;

public class KaleidxScopeResultListController : MonoBehaviour
{
	[SerializeField]
	private List<KOP_ResultTrackData> kopResultTrackDataList;

	[SerializeField]
	private AchievementCounterObject achievementCounterObject;

	[SerializeField]
	private SpriteCounter lifeNumKaleidxScope;

	[SerializeField]
	private TextMeshProUGUI deluxeScoreText;

	public void SetTrackDatasVisable(int totalTrackNum)
	{
		for (int i = 0; i < kopResultTrackDataList.Count; i++)
		{
			kopResultTrackDataList[i].gameObject.SetActive(i < totalTrackNum);
		}
	}

	public List<KOP_ResultTrackData> GetResultTrackDatas()
	{
		return kopResultTrackDataList;
	}

	public void SetTotalAchievement(uint achievement)
	{
		achievementCounterObject.SetAchievement(0u, achievement);
		achievementCounterObject.OnClipTailEnd();
	}

	public void SetTotalDeluxeScore(int totalDeluxeScore)
	{
		deluxeScoreText.SetText(totalDeluxeScore.ToString());
	}

	public void SetKaleidxScopeLife(int life)
	{
		string text = life.ToString("D000");
		if (life > 999)
		{
			text = "999";
		}
		lifeNumKaleidxScope.ChangeText(text);
		if (life < 100)
		{
			lifeNumKaleidxScope.FrameList[2].Scale = 0f;
			lifeNumKaleidxScope.FrameList[0].RelativePosition.x = 52f;
			lifeNumKaleidxScope.FrameList[1].RelativePosition.x = 24f;
			if (life < 10)
			{
				lifeNumKaleidxScope.FrameList[1].Scale = 0f;
				lifeNumKaleidxScope.FrameList[0].RelativePosition.x = 74f;
			}
		}
	}
}
