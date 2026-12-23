using System.Collections.Generic;
using DB;
using MAI2.Util;
using Manager;
using Manager.UserDatas;
using UnityEngine;

public class EntryCircleInfoController : MonoBehaviour
{
	[SerializeField]
	private CircleRankController circleInfo;

	[SerializeField]
	private EntryCircleMemberInfo[] circleMemberInfos;

	public void SetCircleInfo(int monitorIndex)
	{
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
		circleInfo.SetCircleClassColor((CircleClassID)userData.userCircleDataResult.circleClass);
		circleInfo.SetCircleName(userData.userCircleDataResult.circleName);
	}

	public void SetCircleMemberRanking(int monitorIndex)
	{
		List<CirclePointRanking> circlePointRankingList = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).userCircleDataResult.circlePointRankingList;
		EntryCircleMemberInfo[] array = circleMemberInfos;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(value: false);
		}
		foreach (CirclePointRanking item in circlePointRankingList)
		{
			int num = item.rank - 1;
			if (num >= 0 && num < circleMemberInfos.Length)
			{
				EntryCircleMemberInfo obj = circleMemberInfos[num];
				obj.gameObject.SetActive(value: true);
				obj.SetRankUI(item.rank);
				obj.SetUserName(item.userName);
				obj.SetPointText(item.point);
			}
		}
	}
}
