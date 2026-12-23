using System;
using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Net.VO.Mai2;
using TMPro;
using UnityEngine;

public class MissionWindowUI : MonoBehaviour
{
	[SerializeField]
	private MissionUI[] _missionUIs;

	[SerializeField]
	private TextMeshProUGUI _dateTime;

	[SerializeField]
	private TextMeshProUGUI _clearText;

	private int _nowClearMissionNum;

	private int _maxMissionNum;

	private Animator _animator;

	public void Initialize(int monitorIndex)
	{
		_nowClearMissionNum = 0;
		_maxMissionNum = 0;
		_animator = GetComponent<Animator>();
		_animator.Play("Out", 0, 1f);
		Dictionary<int, List<Manager.UserDatas.UserMissionData>> missionList = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).MissionList;
		GameWeeklyData gameWeeklyData = Singleton<OperationManager>.Instance.GetGameWeeklyData();
		bool flag = true;
		DateTime result = DateTime.MinValue;
		DateTime dateTime = DateTime.MinValue;
		if (DateTime.TryParse(gameWeeklyData.updateDate, out result))
		{
			DayOfWeek dayOfWeek = result.DayOfWeek;
			result = result.AddDays((double)(7 - dayOfWeek));
			dateTime = result;
		}
		else
		{
			flag = false;
		}
		for (int i = 0; i < missionList.Count; i++)
		{
			List<Manager.UserDatas.UserMissionData> list = missionList[i];
			if (flag)
			{
				foreach (Manager.UserDatas.UserMissionData item in list)
				{
					MissionData missionData = Singleton<DataManager>.Instance.GetMissionData(item);
					long eventEndUnixTime = Singleton<EventManager>.Instance.GetEventEndUnixTime(missionData.eventName.id);
					if (eventEndUnixTime > 0)
					{
						DateTime dateTime2 = DateTimeOffset.FromUnixTimeSeconds(eventEndUnixTime).LocalDateTime.AddDays(-1.0);
						if (dateTime > dateTime2)
						{
							dateTime = dateTime2;
						}
					}
				}
			}
			_missionUIs[i].SetUserMissionData(i, list);
			for (int j = 0; j < list.Count; j++)
			{
				_maxMissionNum++;
				if (list[j].ClearFlag)
				{
					_nowClearMissionNum++;
				}
			}
		}
		if (flag)
		{
			_dateTime.SetText(string.Format("到{0}/{1}/{2}({3})为止", dateTime.Year, dateTime.Month, dateTime.Day, dateTime.ToString("ddd")));
		}
		else
		{
			_dateTime.SetText("");
		}
		_clearText.SetText($"已完成 {_nowClearMissionNum}/{_maxMissionNum}");
	}

	public void Open()
	{
		_animator.Play("In", 0, 0f);
	}

	public void Close()
	{
		_animator.Play("Out", 0, 0f);
	}

	public bool IsEndAnimation()
	{
		if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
		{
			return true;
		}
		return false;
	}
}
