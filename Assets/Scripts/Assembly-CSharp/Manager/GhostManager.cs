using System.Collections.Generic;
using System.Linq;
using MAI2.Util;
using Manager.MaiStudio;
using Manager.UserDatas;
using UnityEngine;

namespace Manager
{
	public class GhostManager : Singleton<GhostManager>
	{
		public enum GhostTarget
		{
			BossGhost_1P = 0,
			BossGhost_2P = 1,
			ReliefGhost_1P = 2,
			ReliefGhost_2P = 3,
			MapGhost1_1P = 4,
			MapGhost2_1P = 5,
			MapGhost3_1P = 6,
			VsGhost1_1P = 7,
			VsGhost2_1P = 8,
			VsGhost3_1P = 9,
			VsGhost4_1P = 10,
			VsGhost5_1P = 11,
			VsGhost6_1P = 12,
			VsGhost7_1P = 13,
			VsGhost8_1P = 14,
			VsGhost9_1P = 15,
			VsGhost10_1P = 16,
			VsGhost11_1P = 17,
			VsGhost12_1P = 18,
			VsGhost13_1P = 19,
			VsGhost14_1P = 20,
			VsGhost15_1P = 21,
			MapGhost1_2P = 22,
			MapGhost2_2P = 23,
			MapGhost3_2P = 24,
			VsGhost1_2P = 25,
			VsGhost2_2P = 26,
			VsGhost3_2P = 27,
			VsGhost4_2P = 28,
			VsGhost5_2P = 29,
			VsGhost6_2P = 30,
			VsGhost7_2P = 31,
			VsGhost8_2P = 32,
			VsGhost9_2P = 33,
			VsGhost10_2P = 34,
			VsGhost11_2P = 35,
			VsGhost12_2P = 36,
			VsGhost13_2P = 37,
			VsGhost14_2P = 38,
			VsGhost15_2P = 39,
			End = 40,
			START_1P = 4,
			START_2P = 22,
			END_1P = 21,
			END_2P = 39
		}

		public enum GhostType
		{
			Global = 0,
			Map = 1,
			Boss = 2,
			End = 3,
			Invalid = -1
		}

		public const int VsGhostDLMax = 15;

		public const int VsGhostDispMax = 15;

		private readonly List<UserGhost>[] _vsGhostList = new List<UserGhost>[2]
		{
			new List<UserGhost>(),
			new List<UserGhost>()
		};

		private readonly List<UserGhost>[] _vsGhostRawList = new List<UserGhost>[2]
		{
			new List<UserGhost>(),
			new List<UserGhost>()
		};

		private const int MapGhostMax = 3;

		private readonly List<UserGhost>[] _mapGhostList = new List<UserGhost>[2]
		{
			new List<UserGhost>(),
			new List<UserGhost>()
		};

		private readonly UserGhost[] _bossGhost = new UserGhost[2]
		{
			new UserGhost(),
			new UserGhost()
		};

		private readonly UserGhost[] _reliefGhost = new UserGhost[2]
		{
			new UserGhost(),
			new UserGhost()
		};

		private readonly bool[] _usedReliefGhost = new bool[2];

		public List<UserGhost> GetVsGhostList(int monitorIndex)
		{
			return _vsGhostList[monitorIndex];
		}

		public List<UserGhost> GetMapGhostList(int monitorIndex)
		{
			return _mapGhostList[monitorIndex];
		}

		public UserGhost GetBossGhostList(int monitorIndex)
		{
			return _bossGhost[monitorIndex];
		}

		public UserGhost GetReliefGhostList(int monitorIndex)
		{
			return _reliefGhost[monitorIndex];
		}

		public UserGhost GetGhostToEnum(GhostTarget target)
		{
			return target switch
			{
				GhostTarget.BossGhost_1P => _bossGhost[0], 
				GhostTarget.BossGhost_2P => _bossGhost[1], 
				GhostTarget.ReliefGhost_1P => _reliefGhost[0], 
				GhostTarget.ReliefGhost_2P => _reliefGhost[1], 
				GhostTarget.MapGhost1_1P => _mapGhostList[0][0], 
				GhostTarget.MapGhost2_1P => _mapGhostList[0][1], 
				GhostTarget.MapGhost3_1P => _mapGhostList[0][2], 
				GhostTarget.MapGhost1_2P => _mapGhostList[1][0], 
				GhostTarget.MapGhost2_2P => _mapGhostList[1][1], 
				GhostTarget.MapGhost3_2P => _mapGhostList[1][2], 
				GhostTarget.VsGhost1_1P => _vsGhostList[0][0], 
				GhostTarget.VsGhost2_1P => _vsGhostList[0][1], 
				GhostTarget.VsGhost3_1P => _vsGhostList[0][2], 
				GhostTarget.VsGhost4_1P => _vsGhostList[0][3], 
				GhostTarget.VsGhost5_1P => _vsGhostList[0][4], 
				GhostTarget.VsGhost6_1P => _vsGhostList[0][5], 
				GhostTarget.VsGhost7_1P => _vsGhostList[0][6], 
				GhostTarget.VsGhost8_1P => _vsGhostList[0][7], 
				GhostTarget.VsGhost9_1P => _vsGhostList[0][8], 
				GhostTarget.VsGhost10_1P => _vsGhostList[0][9], 
				GhostTarget.VsGhost11_1P => _vsGhostList[0][10], 
				GhostTarget.VsGhost12_1P => _vsGhostList[0][11], 
				GhostTarget.VsGhost13_1P => _vsGhostList[0][12], 
				GhostTarget.VsGhost14_1P => _vsGhostList[0][13], 
				GhostTarget.VsGhost15_1P => _vsGhostList[0][14], 
				GhostTarget.VsGhost1_2P => _vsGhostList[1][0], 
				GhostTarget.VsGhost2_2P => _vsGhostList[1][1], 
				GhostTarget.VsGhost3_2P => _vsGhostList[1][2], 
				GhostTarget.VsGhost4_2P => _vsGhostList[1][3], 
				GhostTarget.VsGhost5_2P => _vsGhostList[1][4], 
				GhostTarget.VsGhost6_2P => _vsGhostList[1][5], 
				GhostTarget.VsGhost7_2P => _vsGhostList[1][6], 
				GhostTarget.VsGhost8_2P => _vsGhostList[1][7], 
				GhostTarget.VsGhost9_2P => _vsGhostList[1][8], 
				GhostTarget.VsGhost10_2P => _vsGhostList[1][9], 
				GhostTarget.VsGhost11_2P => _vsGhostList[1][10], 
				GhostTarget.VsGhost12_2P => _vsGhostList[1][11], 
				GhostTarget.VsGhost13_2P => _vsGhostList[1][12], 
				GhostTarget.VsGhost14_2P => _vsGhostList[1][13], 
				GhostTarget.VsGhost15_2P => _vsGhostList[1][14], 
				_ => null, 
			};
		}

		public static bool IsYourGhost(GhostTarget target, int index)
		{
			if (index == 0)
			{
				switch (target)
				{
				case GhostTarget.BossGhost_1P:
				case GhostTarget.ReliefGhost_1P:
				case GhostTarget.MapGhost1_1P:
				case GhostTarget.MapGhost2_1P:
				case GhostTarget.MapGhost3_1P:
				case GhostTarget.VsGhost1_1P:
				case GhostTarget.VsGhost2_1P:
				case GhostTarget.VsGhost3_1P:
				case GhostTarget.VsGhost4_1P:
				case GhostTarget.VsGhost5_1P:
				case GhostTarget.VsGhost6_1P:
				case GhostTarget.VsGhost7_1P:
				case GhostTarget.VsGhost8_1P:
				case GhostTarget.VsGhost9_1P:
				case GhostTarget.VsGhost10_1P:
				case GhostTarget.VsGhost11_1P:
				case GhostTarget.VsGhost12_1P:
				case GhostTarget.VsGhost13_1P:
				case GhostTarget.VsGhost14_1P:
				case GhostTarget.VsGhost15_1P:
					return true;
				}
			}
			else if (1 == index)
			{
				switch (target)
				{
				case GhostTarget.BossGhost_2P:
				case GhostTarget.ReliefGhost_2P:
				case GhostTarget.MapGhost1_2P:
				case GhostTarget.MapGhost2_2P:
				case GhostTarget.MapGhost3_2P:
				case GhostTarget.VsGhost1_2P:
				case GhostTarget.VsGhost2_2P:
				case GhostTarget.VsGhost3_2P:
				case GhostTarget.VsGhost4_2P:
				case GhostTarget.VsGhost5_2P:
				case GhostTarget.VsGhost6_2P:
				case GhostTarget.VsGhost7_2P:
				case GhostTarget.VsGhost8_2P:
				case GhostTarget.VsGhost9_2P:
				case GhostTarget.VsGhost10_2P:
				case GhostTarget.VsGhost11_2P:
				case GhostTarget.VsGhost12_2P:
				case GhostTarget.VsGhost13_2P:
				case GhostTarget.VsGhost14_2P:
				case GhostTarget.VsGhost15_2P:
					return true;
				}
			}
			return false;
		}

		public void VsGhostUsed(GhostTarget target, int monitorIndex)
		{
			UserGhost ghostToEnum = GetGhostToEnum(target);
			_vsGhostRawList[monitorIndex].Remove(ghostToEnum);
		}

		public void LegendReliefUsed(int monitorIndex)
		{
			_usedReliefGhost[monitorIndex] = true;
		}

		public void UpdateGhost()
		{
			UpdateVsGhost();
			UpdateMapGhost();
			UpdateBossGhost();
			UpdateReliefGhost();
		}

		public void ResetGhostServerData(int monitorIndex)
		{
			_vsGhostRawList[monitorIndex].Clear();
		}

		public void ResetGhostServerData()
		{
			for (int i = 0; i < _vsGhostRawList.Length; i++)
			{
				ResetGhostServerData(i);
			}
			for (int j = 0; j < _usedReliefGhost.Length; j++)
			{
				_usedReliefGhost[j] = false;
			}
		}

		public int GetGhostServerDataNum()
		{
			int num = 0;
			for (int i = 0; i < _vsGhostRawList.Length; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
				{
					num += _vsGhostRawList[i].Count;
				}
			}
			return num;
		}

		public void AddGhostData(int monitorIndex, UserGhost data)
		{
			_vsGhostRawList[monitorIndex].Add(data);
		}

		public int GetGhostCount(int monitorIndex)
		{
			return _vsGhostRawList[monitorIndex].Count;
		}

		public void GhostRandomSet()
		{
			for (int i = 0; i < _vsGhostRawList.Length; i++)
			{
				List<UserGhost> list = new List<UserGhost>();
				while (_vsGhostRawList[i].Count != 0)
				{
					int index = Random.Range(0, _vsGhostRawList[i].Count);
					UserGhost item = _vsGhostRawList[i][index];
					list.Add(item);
					_vsGhostRawList[i].RemoveAt(index);
				}
				_vsGhostRawList[i].Clear();
				foreach (UserGhost item2 in list)
				{
					_vsGhostRawList[i].Add(item2);
				}
			}
		}

		private void UpdateVsGhost()
		{
			for (int i = 0; i < 2; i++)
			{
				_vsGhostList[i].Clear();
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && !Singleton<UserDataManager>.Instance.GetUserData(i).IsGuest())
				{
					List<UserGhost> list = _vsGhostRawList[i].Where((UserGhost x) => !x.IsUsed).ToList();
					list.Sort((UserGhost a, UserGhost b) => b.ClassValue - a.ClassValue);
					_vsGhostList[i] = list;
				}
			}
		}

		private void UpdateMapGhost()
		{
			for (int i = 0; i < 2; i++)
			{
				List<UserGhost> list = _mapGhostList[i];
				list.Clear();
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				UserExtend extend = userData.Extend;
				if (!userData.IsEntry || Singleton<UserDataManager>.Instance.GetUserData(i).IsGuest())
				{
					continue;
				}
				foreach (MapEncountNpc encountMapNpc in extend.EncountMapNpcList)
				{
					MapOtomodachiData mapOtomodachiData = Singleton<DataManager>.Instance.GetMapOtomodachiData(encountMapNpc.NpcId);
					if (mapOtomodachiData != null)
					{
						int npcId = encountMapNpc.NpcId;
						int musicId = encountMapNpc.MusicId;
						int classValue = ((mapOtomodachiData.Rate < 0) ? userData.RatingList.Udemae.ClassValue : mapOtomodachiData.Rate);
						int npcParamBoss = UserUdemae.GetRateToUdemaeID(classValue).GetNpcParamBoss();
						UdemaeBossData udemaeBoss = Singleton<DataManager>.Instance.GetUdemaeBoss(npcParamBoss);
						int id = udemaeBoss.difficulty.id;
						int achieve = udemaeBoss.achieve;
						int achieveUnder = udemaeBoss.achieveUnder;
						int max = achieve;
						int min = achieveUnder;
						MusicDifficultyID musicDifficultyID = (MusicDifficultyID)id;
						if (musicDifficultyID == MusicDifficultyID.ReMaster)
						{
							MusicData music = Singleton<DataManager>.Instance.GetMusic(musicId);
							if (music == null || !music.notesData[4].isEnable || !Singleton<EventManager>.Instance.IsOpenEvent(music.subEventName.id))
							{
								musicDifficultyID = MusicDifficultyID.Master;
							}
						}
						int num = Random.Range(min, max);
						list.Add(new UserGhost
						{
							Id = (ulong)npcId,
							Type = UserGhost.GhostType.MapNpc,
							Name = mapOtomodachiData.name.str,
							IconId = mapOtomodachiData.Silhouette.id,
							TitleId = mapOtomodachiData.Title.id,
							PlateId = 1,
							Rate = 0,
							MusicId = musicId,
							Difficulty = (int)musicDifficultyID,
							Achievement = num,
							Rank = GetRank(num),
							CourseRank = (uint)udemaeBoss.daniId.id,
							ClassValue = classValue,
							ClassRank = (uint)UserUdemae.GetRateToUdemaeID(classValue)
						});
					}
					if (list.Count >= 3)
					{
						break;
					}
				}
			}
		}

		private void UpdateBossGhost()
		{
			for (int i = 0; i < 2; i++)
			{
				UserGhost userGhost = _bossGhost[i];
				userGhost.Clear();
				if (!Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry || Singleton<UserDataManager>.Instance.GetUserData(i).IsGuest())
				{
					continue;
				}
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				bool flag = userData.RatingList.Udemae.IsBossBattleEnable();
				int classValue = userData.RatingList.Udemae.ClassValue;
				if (!flag)
				{
					continue;
				}
				UdemaeBossData bossData = userData.RatingList.Udemae.GetBossData();
				if (bossData == null)
				{
					continue;
				}
				bool flag2 = true;
				if (UserUdemae.GetRateToUdemaeID(classValue + 10000) == UdemaeID.Class_LEGEND)
				{
					MusicData music = Singleton<DataManager>.Instance.GetMusic(bossData.music.id);
					if (music == null || (music != null && !Singleton<EventManager>.Instance.IsOpenEvent(music.eventName.id)))
					{
						flag2 = false;
					}
				}
				if (flag2)
				{
					userGhost.Id = (ulong)bossData.GetID();
					userGhost.Type = UserGhost.GhostType.Boss;
					userGhost.Name = bossData.notesDesigner.str;
					userGhost.IconId = 100;
					userGhost.TitleId = 11;
					userGhost.PlateId = 11;
					userGhost.Rate = bossData.rating;
					userGhost.CourseRank = (uint)bossData.daniId.id;
					userGhost.MusicId = bossData.music.id;
					userGhost.Difficulty = bossData.difficulty.id;
					int achieveUnder = bossData.achieveUnder;
					int achieve = bossData.achieve;
					userGhost.Rank = GetRank(userGhost.Achievement = Random.Range(achieveUnder, achieve));
					userGhost.ClassRank = (uint)UserUdemae.GetRateToUdemaeID(userGhost.ClassValue = classValue + 10000);
				}
			}
		}

		private void UpdateReliefGhost()
		{
			for (int i = 0; i < 2; i++)
			{
				UserGhost userGhost = _reliefGhost[i];
				userGhost.Clear();
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && !Singleton<UserDataManager>.Instance.GetUserData(i).IsGuest() && !_usedReliefGhost[i])
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
					UdemaeBossData reliefData = userData.RatingList.Udemae.GetReliefData();
					if (reliefData != null && !userData.IsUnlockMusic(UserData.MusicUnlock.Base, reliefData.music.id))
					{
						userGhost.Id = (ulong)reliefData.GetID();
						userGhost.Type = UserGhost.GhostType.Relief;
						userGhost.Name = reliefData.notesDesigner.str;
						userGhost.IconId = 100;
						userGhost.TitleId = 11;
						userGhost.PlateId = 11;
						userGhost.Rate = reliefData.rating;
						userGhost.CourseRank = (uint)reliefData.daniId.id;
						userGhost.MusicId = reliefData.music.id;
						userGhost.Difficulty = reliefData.difficulty.id;
						int achieveUnder = reliefData.achieveUnder;
						int achieve = reliefData.achieve;
						int achieve2 = (userGhost.Achievement = Random.Range(achieveUnder, achieve));
						bool isRandom = achieveUnder != achieve;
						userGhost.Rank = GetRank(achieve2, isRandom);
						userGhost.ClassRank = (uint)UserUdemae.GetRateToUdemaeID(userGhost.ClassValue = 250000);
					}
				}
			}
		}

		public static MusicClearrankID GetRank(int achieve, bool isRandom = true)
		{
			int num = Random.Range(0, 1);
			if (!isRandom)
			{
				num = 0;
			}
			if (achieve < 800000)
			{
				return MusicClearrankID.Rank_A;
			}
			if (achieve >= 800000 && achieve < 900000)
			{
				return (MusicClearrankID)(5 + num);
			}
			if (achieve >= 900000 && achieve < 940000)
			{
				return (MusicClearrankID)(6 + num);
			}
			if (achieve >= 940000 && achieve < 970000)
			{
				return (MusicClearrankID)(7 + num);
			}
			if (achieve >= 970000 && achieve < 990000)
			{
				return (MusicClearrankID)(8 + num * 2);
			}
			if (achieve >= 990000 && achieve < 1000000)
			{
				return (MusicClearrankID)(10 + num * 2);
			}
			if (achieve >= 1000000 && achieve < 1005000)
			{
				return (MusicClearrankID)(12 + num);
			}
			if (achieve >= 1005000 && achieve < 1010000)
			{
				return (MusicClearrankID)(13 + num);
			}
			return MusicClearrankID.End;
		}
	}
}
