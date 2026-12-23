using System.Collections.Generic;
using DB;
using MAI2.Util;
using Manager.MaiStudio;
using Manager.UserDatas;

namespace Manager
{
	public class MissionManager : Singleton<MissionManager>
	{
		public enum MissionRewardIndex
		{
			Type,
			Count
		}

		public bool[] IsMissionClear { get; set; } = new bool[2];


		public void Clear()
		{
			for (int i = 0; i < 2; i++)
			{
				IsMissionClear[i] = false;
			}
		}

		public int[] GetMissionReward(UserMissionData missionData)
		{
			MissionData missionData2 = Singleton<DataManager>.Instance.GetMissionData(missionData);
			if (missionData2 != null)
			{
				return new int[2]
				{
					(int)missionData2.PresentType,
					missionData2.Count
				};
			}
			return new int[2] { -1, -1 };
		}

		public string GetMissionText(UserMissionData missionData)
		{
			string text = "";
			for (int i = 0; i < 6; i++)
			{
				MissionTextID self = (MissionTextID)i;
				if (missionData.Type == (int)self.GetKind() && missionData.Difficulty == (int)self.GetLevel())
				{
					text = self.GetDetail();
				}
			}
			switch ((MissionTypeID)missionData.Type)
			{
			case MissionTypeID.MusicPlay:
				if (missionData.Difficulty == 0)
				{
					int targetGenreTableId2 = missionData.TargetGenreTableId;
					MusicGenreData musicGenre2 = Singleton<DataManager>.Instance.GetMusicGenre(101 + targetGenreTableId2);
					text = string.Format(text, musicGenre2.genreName);
				}
				if (missionData.Difficulty == 1)
				{
					MusicLevelData musicLevel = Singleton<DataManager>.Instance.GetMusicLevel(missionData.TargetGenreTableId);
					string text2 = ((MusicClearrankID)missionData.ConditionGenreTableId).ToString();
					string genreName = musicLevel.genreName;
					genreName = genreName.Replace("等级 ", "");
					text2 = text2.Replace("Rank_", "");
					text2 = text2.Replace("P", "+");
					text = string.Format(text, genreName, text2);
				}
				break;
			case MissionTypeID.Buddy:
				if (missionData.Difficulty == 1)
				{
					int targetGenreTableId = missionData.TargetGenreTableId;
					MusicGenreData musicGenre = Singleton<DataManager>.Instance.GetMusicGenre(101 + targetGenreTableId);
					text = string.Format(text, musicGenre.genreName);
				}
				break;
			}
			return text;
		}

		private void AchieveReward(int monitorIndex, UserMissionData userMissionData)
		{
			int[] missionReward = GetMissionReward(userMissionData);
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
			PresentTypeID presentTypeID = (PresentTypeID)missionReward[0];
			if (presentTypeID == PresentTypeID.Mile)
			{
				userData.AddMissionAchieveMile(missionReward[1]);
			}
		}

		public bool IsCheckClear(int monitorIndex, MissionTypeID missionTypeID, bool isMusicPlay = false)
		{
			if (!Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).IsActiveMission() || GameManager.IsEventMode)
			{
				return false;
			}
			bool flag = false;
			switch (missionTypeID)
			{
			case MissionTypeID.Login:
				flag = IsCheckLoginMission(monitorIndex);
				break;
			case MissionTypeID.MusicPlay:
				flag = IsCheckMusicMission(monitorIndex, isMusicPlay);
				break;
			case MissionTypeID.Buddy:
				flag = IsCheckBuddyMission(monitorIndex, isMusicPlay);
				break;
			}
			if (flag)
			{
				IsMissionClear[monitorIndex] = true;
			}
			return flag;
		}

		private bool IsCheckLoginMission(int monitorIndex)
		{
			bool flag = false;
			Dictionary<int, List<UserMissionData>> missionList = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).MissionList;
			if (!missionList.ContainsKey(0))
			{
				return false;
			}
			foreach (UserMissionData item in missionList[0])
			{
				if (item.IsActive && !item.ClearFlag)
				{
					item.ClearFlag = true;
					flag = true;
					AchieveReward(monitorIndex, item);
				}
				if (flag && !item.IsActive && !item.ClearFlag)
				{
					item.IsActive = true;
					break;
				}
			}
			return flag;
		}

		private bool IsCheckMusicMission(int monitorIndex, bool isMusicPlay)
		{
			if (!isMusicPlay)
			{
				return false;
			}
			bool flag = false;
			Dictionary<int, List<UserMissionData>> missionList = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).MissionList;
			GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex);
			if (gameScore.IsSpecialMusic)
			{
				return false;
			}
			if (!missionList.ContainsKey(1))
			{
				return false;
			}
			foreach (UserMissionData item in missionList[1])
			{
				if (item.IsActive && !item.ClearFlag)
				{
					MusicData musicData = null;
					switch ((Manager.MaiStudio.MissionLevelID)item.Difficulty)
					{
					case Manager.MaiStudio.MissionLevelID.Level1:
						musicData = Singleton<DataManager>.Instance.GetMusic(gameScore.SessionInfo.musicId);
						if (musicData.GetID() < 100000)
						{
							flag = musicData.genreName.id == 101 + item.TargetGenreTableId;
						}
						break;
					case Manager.MaiStudio.MissionLevelID.Level2:
					{
						musicData = Singleton<DataManager>.Instance.GetMusic(gameScore.SessionInfo.musicId);
						Singleton<DataManager>.Instance.GetMusicLevel(item.TargetGenreTableId);
						MusicClearrankID conditionGenreTableId = (MusicClearrankID)item.ConditionGenreTableId;
						MusicClearrankID clearRank = GameManager.GetClearRank(gameScore.Achivement, utageDoublePlayerScore: false);
						if (musicData.GetID() < 100000)
						{
							flag = musicData.notesData[gameScore.SessionInfo.difficulty].musicLevelID >= item.TargetGenreTableId && conditionGenreTableId <= clearRank;
						}
						break;
					}
					}
					if (flag)
					{
						item.ClearFlag = true;
						flag = true;
						AchieveReward(monitorIndex, item);
					}
				}
				if (flag && !item.IsActive && !item.ClearFlag)
				{
					item.IsActive = true;
					break;
				}
			}
			return flag;
		}

		private bool IsCheckBuddyMission(int monitorIndex, bool isMusicPlay)
		{
			bool flag = false;
			Dictionary<int, List<UserMissionData>> missionList = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).MissionList;
			if (!missionList.ContainsKey(2))
			{
				return false;
			}
			foreach (UserMissionData item in missionList[2])
			{
				if (item.IsActive && !item.ClearFlag)
				{
					switch ((Manager.MaiStudio.MissionLevelID)item.Difficulty)
					{
					case Manager.MaiStudio.MissionLevelID.Level1:
						flag = Singleton<UserDataManager>.Instance.IsBuddyMissionActive();
						break;
					case Manager.MaiStudio.MissionLevelID.Level2:
					{
						if (!isMusicPlay || !Singleton<UserDataManager>.Instance.IsBuddyMissionActive())
						{
							return false;
						}
						GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex);
						if (gameScore.IsSpecialMusic)
						{
							return false;
						}
						MusicData music = Singleton<DataManager>.Instance.GetMusic(gameScore.SessionInfo.musicId);
						PlaySyncflagID syncType = Singleton<GamePlayManager>.Instance.GetSyncType(monitorIndex);
						if (music.GetID() < 100000)
						{
							flag = syncType >= PlaySyncflagID.ChainLow && syncType < PlaySyncflagID.SyncPlay && music.genreName.id == 101 + item.TargetGenreTableId;
						}
						break;
					}
					}
					if (flag)
					{
						item.ClearFlag = true;
						flag = true;
						AchieveReward(monitorIndex, item);
					}
				}
				if (flag && !item.IsActive && !item.ClearFlag)
				{
					item.IsActive = true;
					break;
				}
			}
			return flag;
		}
	}
}
