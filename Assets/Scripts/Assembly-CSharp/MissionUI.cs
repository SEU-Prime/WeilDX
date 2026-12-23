using System;
using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Manager.UserDatas;
using TMPro;
using UI;
using UnityEngine;

public class MissionUI : MonoBehaviour
{
	[Serializable]
	public class MissionUIConfig
	{
		[SerializeField]
		private TextMeshProUGUI _missionText;

		[SerializeField]
		private TextMeshProUGUI _rewardNumText;

		[SerializeField]
		private GameObject _clearCover;

		[SerializeField]
		private GameObject _lockCover;

		public void Initialize()
		{
			_missionText.SetText("");
			_rewardNumText.SetText("0");
			_clearCover.SetActive(value: false);
			_lockCover.SetActive(value: false);
		}

		public void SetData(string text, UserMissionData userMissionData)
		{
			SetText(text);
			int[] missionReward = Singleton<MissionManager>.Instance.GetMissionReward(userMissionData);
			SetRewardNum(missionReward[1]);
			_clearCover.SetActive(userMissionData.ClearFlag);
			_lockCover.SetActive(!userMissionData.IsActive);
			if (missionReward[0] < 0)
			{
				_lockCover.SetActive(value: true);
			}
		}

		public void SetText(string text)
		{
			_missionText.SetText(text);
		}

		public void SetRewardNum(int num)
		{
			_rewardNumText.SetText(num.ToString());
		}
	}

	[SerializeField]
	private MultipleImage _missionType;

	[SerializeField]
	private MissionUIConfig[] _missionConfig;

	private void Awake()
	{
		MissionUIConfig[] missionConfig = _missionConfig;
		for (int i = 0; i < missionConfig.Length; i++)
		{
			missionConfig[i].Initialize();
		}
	}

	public void SetUserMissionData(int missionType, List<UserMissionData> userMissions)
	{
		_missionType.ChangeSprite(missionType);
		for (int i = 0; i < userMissions.Count; i++)
		{
			string missionText = Singleton<MissionManager>.Instance.GetMissionText(userMissions[i]);
			_missionConfig[i].SetData(missionText, userMissions[i]);
		}
	}
}
