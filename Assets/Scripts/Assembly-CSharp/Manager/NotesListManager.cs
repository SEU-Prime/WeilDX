using System.Collections.Generic;
using MAI2.Util;
using MAI2System;
using Manager.MaiStudio;
using Manager.UserDatas;
using UnityEngine;
using Util;

namespace Manager
{
	public class NotesListManager : Singleton<NotesListManager>
	{
		private readonly SortedDictionary<int, NotesWrapper> _notesList = new SortedDictionary<int, NotesWrapper>();

		private readonly SortedDictionary<int, NotesWrapper> _strongScoreList = new SortedDictionary<int, NotesWrapper>();

		private int RankingMax = Singleton<MusicRankingManager>.Instance.GetRankingMaxNum();

		public SortedDictionary<int, NotesWrapper> GetNotesList()
		{
			return _notesList;
		}

		public SortedDictionary<int, NotesWrapper> GetStrongScoreList()
		{
			return _strongScoreList;
		}

		public void CreateScore()
		{
			CreateNormalNotes();
		}

		private void CreateNormalNotes()
		{
			CreateNormalNotesList();
		}

		private void CreateNormalNotesList()
		{
			Safe.ReadonlySortedDictionary<int, MusicData> musics = Singleton<DataManager>.Instance.GetMusics();
			List<MusicRankingManager.MusicRankingSt> rankings = Singleton<MusicRankingManager>.Instance.Rankings;
			_notesList.Clear();
			EventManager instance = Singleton<EventManager>.Instance;
			int[] array = new int[2]
			{
				GetTaskId(0),
				GetTaskId(1)
			};
			int[] array2 = new int[2]
			{
				GetChallengeId(0),
				GetChallengeId(1)
			};
			int[] array3 = new int[2] { -1, -1 };
			for (int i = 0; i < 2; i++)
			{
				if (array2[i] != -1)
				{
					ChallengeData challengeData = Singleton<DataManager>.Instance.GetChallengeData(array2[i]);
					if (challengeData != null && instance.IsOpenEvent(challengeData.EventName.id))
					{
						array3[i] = challengeData.Music.id;
					}
				}
			}
			foreach (KeyValuePair<int, MusicData> item3 in musics)
			{
				if (!Singleton<SystemConfig>.Instance.config.IsAllOpen && (!instance.IsOpenEvent(item3.Value.eventName.id) || Singleton<OperationManager>.Instance.IsGameNgMusicId(item3.Value.name.id)))
				{
					continue;
				}
				NotesWrapper notesWrapper = new NotesWrapper
				{
					Name = item3.Value.name,
					IsNewMusic = (instance.IsNewEvent(item3.Value.eventName.id) || instance.IsNewEvent(item3.Value.eventName2.id) || instance.IsNewEvent(item3.Value.subEventName.id))
				};
				notesWrapper.IsLong = item3.Value.longMusic == 1;
				notesWrapper.Ranking = -1;
				if (!GameManager.IsEventMode)
				{
					for (int j = 0; j < rankings.Count; j++)
					{
						if (rankings[j].MusicId == item3.Value.name.id)
						{
							if (j < RankingMax)
							{
								notesWrapper.Ranking = j + 1;
							}
							break;
						}
					}
				}
				for (int k = 0; k < 2; k++)
				{
					if (GameManager.IsFreedomMapSkip())
					{
						continue;
					}
					notesWrapper.IsFavouriteMusic[k] = IsFavouriteMusic(item3.Value.name.id, k);
					bool flag = IsMapBonus(item3.Value.name.id, k);
					if (!flag)
					{
						MusicData otherMusic = Singleton<DataManager>.Instance.GetOtherMusic(item3.Value.name.id);
						if (otherMusic != null)
						{
							flag = IsMapBonus(otherMusic.name.id, k);
						}
					}
					notesWrapper.IsMapBonus.Add(flag);
					notesWrapper.IsMapTaskMusic[k] = array[k] == item3.Value.name.id;
					if (array3[k] == item3.Value.name.id)
					{
						notesWrapper.ChallengeDetail[k] = ChallengeManager.GetChallengeDetail(array2[k]);
					}
				}
				foreach (KeyValuePair<int, ScoreRankingForMusicSeq> scoreRanking in Singleton<ScoreRankingManager>.Instance.ScoreRankings)
				{
					foreach (ScoreRankingMusicInfo musicInfo in scoreRanking.Value.MusicInfoList)
					{
						if (musicInfo.MusicID == item3.Value.name.id)
						{
							notesWrapper.ScoreRankings.Add(scoreRanking.Key);
							if (!musicInfo.IsLock)
							{
								notesWrapper.SpecialUnlock = true;
							}
						}
					}
				}
				if (item3.Value.name.id >= 20000 && item3.Value.name.id < 30000)
				{
					bool item = true;
					for (int l = 0; l < 6; l++)
					{
						notesWrapper.NotesList.Add(item3.Value.notesData[l]);
						notesWrapper.EventName.Add(item3.Value.eventName);
						notesWrapper.EventName2.Add(item3.Value.eventName2);
						notesWrapper.LockType.Add(item3.Value.lockType);
						notesWrapper.IsEnable.Add(item3.Value.notesData[l].isEnable);
						string musicScore = "";
						bool flag2 = Singleton<DLMusicScoreManager>.Instance.ExistsMusicScore(item3.Value, l, GameManager.TargetID.Left, out musicScore) && Singleton<DLMusicScoreManager>.Instance.ExistsMusicScore(item3.Value, l, GameManager.TargetID.Right, out musicScore);
						if (item3.Value.notesData[l].isEnable && !flag2)
						{
							item = false;
						}
						if (l == 5)
						{
							notesWrapper.IsUnlock.Add(IsUnlockStrong(item3.Value.name.id, 0) || IsUnlockStrong(item3.Value.name.id, 1));
							for (int m = 0; m < 2; m++)
							{
								notesWrapper.IsNeedUnlock[m].Add(!IsUnlockStrong(item3.Value.name.id, m));
							}
						}
						else
						{
							notesWrapper.IsEnable[l] = false;
							notesWrapper.IsUnlock.Add(item: false);
							for (int n = 0; n < 2; n++)
							{
								notesWrapper.IsNeedUnlock[n].Add(item: false);
							}
						}
						for (int num = 0; num < 2; num++)
						{
							notesWrapper.IsRating[num].Add(IsRaging(item3.Value.name.id, l, num));
							if (!IsAnyUserWarningState())
							{
								AddVsGhost(notesWrapper.VsGhost[num], item3.Value.name.id, l, num);
								AddMapGhost(notesWrapper.MapGhost[num], item3.Value.name.id, l, num);
								AddBossGhost(notesWrapper.BossGhost[num], item3.Value.name.id, l, num);
								AddReliefGhost(notesWrapper.ReliefGhost[num], item3.Value.name.id, l, num);
							}
						}
					}
					for (int num2 = 0; num2 < 6; num2++)
					{
						notesWrapper.IsExistsScore.Add(item);
					}
				}
				else
				{
					bool item2 = true;
					for (int num3 = 0; num3 < 6; num3++)
					{
						notesWrapper.NotesList.Add(item3.Value.notesData[num3]);
						notesWrapper.EventName.Add(item3.Value.eventName);
						notesWrapper.EventName2.Add(item3.Value.eventName2);
						notesWrapper.LockType.Add(item3.Value.lockType);
						notesWrapper.IsEnable.Add(item3.Value.notesData[num3].isEnable);
						string musicScore2 = "";
						bool flag3 = Singleton<DLMusicScoreManager>.Instance.ExistsMusicScore(item3.Value, num3, GameManager.TargetID.Left, out musicScore2) && Singleton<DLMusicScoreManager>.Instance.ExistsMusicScore(item3.Value, num3, GameManager.TargetID.Right, out musicScore2);
						if (item3.Value.notesData[num3].isEnable && !flag3)
						{
							item2 = false;
						}
						switch (num3)
						{
						case 3:
						{
							notesWrapper.IsUnlock.Add(IsUnlockMaster(item3.Value.name.id, 0, notesWrapper.SpecialUnlock) || IsUnlockMaster(item3.Value.name.id, 1, notesWrapper.SpecialUnlock));
							for (int num8 = 0; num8 < 2; num8++)
							{
								notesWrapper.IsNeedUnlock[num8].Add((!IsUnlockBase(item3.Value.name.id, num8) && item3.Value.lockType != 0) || !IsUnlockMaster(item3.Value.name.id, num8, specialUnlock: false, checkCardOpen: false));
							}
							break;
						}
						case 4:
							if (item3.Value.subLockType != 0)
							{
								notesWrapper.IsEnable[num3] = false;
								notesWrapper.IsUnlock.Add(item: false);
								for (int num9 = 0; num9 < 2; num9++)
								{
									notesWrapper.IsNeedUnlock[num9].Add(item: false);
								}
							}
							else if (!instance.IsOpenEvent(item3.Value.subEventName.id) && !Singleton<SystemConfig>.Instance.config.IsAllOpen && !Singleton<SpecialRomManager>.Instance.IsTornamentMode())
							{
								notesWrapper.IsEnable[num3] = false;
								notesWrapper.IsUnlock.Add(item: false);
								for (int num10 = 0; num10 < 2; num10++)
								{
									notesWrapper.IsNeedUnlock[num10].Add(item: false);
								}
							}
							else
							{
								notesWrapper.IsUnlock.Add(IsUnlockReMaster(item3.Value.name.id, 0, item3.Value.subEventName.id, notesWrapper.SpecialUnlock) || IsUnlockReMaster(item3.Value.name.id, 1, item3.Value.subEventName.id, notesWrapper.SpecialUnlock));
								for (int num11 = 0; num11 < 2; num11++)
								{
									notesWrapper.IsNeedUnlock[num11].Add((!IsUnlockBase(item3.Value.name.id, num11) && item3.Value.lockType != 0) || !IsUnlockReMaster(item3.Value.name.id, num11, item3.Value.subEventName.id, specialUnlock: false, checkCardOpen: false));
								}
							}
							break;
						case 5:
						{
							notesWrapper.IsEnable[num3] = false;
							notesWrapper.IsUnlock.Add(item: false);
							for (int num7 = 0; num7 < 2; num7++)
							{
								notesWrapper.IsNeedUnlock[num7].Add(item: false);
							}
							break;
						}
						default:
						{
							if (item3.Value.lockType == MusicLockType.Unlock || GameManager.IsKaleidxScopeMode)
							{
								notesWrapper.IsPlayable = true;
								notesWrapper.IsUnlock.Add(item: true);
								for (int num4 = 0; num4 < 2; num4++)
								{
									notesWrapper.IsNeedUnlock[num4].Add(item: false);
								}
								break;
							}
							if (instance.IsOpenEvent(item3.Value.eventName2.id))
							{
								notesWrapper.IsPlayable = true;
								notesWrapper.IsUnlock.Add(item: true);
								for (int num5 = 0; num5 < 2; num5++)
								{
									notesWrapper.IsNeedUnlock[num5].Add(item: false);
								}
								break;
							}
							notesWrapper.IsUnlock.Add(IsUnlockBase(item3.Value.name.id, 0, notesWrapper.SpecialUnlock) || IsUnlockBase(item3.Value.name.id, 1, notesWrapper.SpecialUnlock));
							for (int num6 = 0; num6 < 2; num6++)
							{
								notesWrapper.IsNeedUnlock[num6].Add(!IsUnlockBase(item3.Value.name.id, num6));
							}
							if (num3 == 0)
							{
								notesWrapper.IsPlayable = notesWrapper.IsUnlock[0];
							}
							break;
						}
						}
						for (int num12 = 0; num12 < 2; num12++)
						{
							notesWrapper.IsRating[num12].Add(IsRaging(item3.Value.name.id, num3, num12));
							if (!IsAnyUserWarningState())
							{
								AddVsGhost(notesWrapper.VsGhost[num12], item3.Value.name.id, num3, num12);
								AddMapGhost(notesWrapper.MapGhost[num12], item3.Value.name.id, num3, num12);
								AddBossGhost(notesWrapper.BossGhost[num12], item3.Value.name.id, num3, num12);
								AddReliefGhost(notesWrapper.ReliefGhost[num12], item3.Value.name.id, num3, num12);
							}
						}
					}
					for (int num13 = 0; num13 < 6; num13++)
					{
						notesWrapper.IsExistsScore.Add(item2);
					}
				}
				_notesList.Add(notesWrapper.Name.id, notesWrapper);
			}
		}

		public List<int> GetRandomMusic(int levelLower, int levelUpper, MusicDifficultyID diff, int num, bool includeUtage, bool includeLong)
		{
			List<int> list = new List<int>();
			foreach (NotesWrapper value in _notesList.Values)
			{
				if (!value.IsPlayable)
				{
					continue;
				}
				for (int i = 0; i < value.NotesList.Count; i++)
				{
					bool flag = false;
					if (i == (int)diff)
					{
						flag = true;
					}
					if (diff == MusicDifficultyID.Invalid)
					{
						flag = true;
					}
					if (diff == MusicDifficultyID.ReMaster && i == 3)
					{
						flag = true;
					}
					if (!flag || !value.NotesList[i].isEnable || (i == 4 && !value.IsEnable[4]) || value.LockType[i] == MusicLockType.Challenge || value.LockType[i] == MusicLockType.Transmission || value.LockType[i] == MusicLockType.KaleidScope || value.LockType[i] == MusicLockType.NextGenTrans || GameManager.IsSpecialMusic(value.Name.id))
					{
						continue;
					}
					int num2 = value.NotesList[i].level * 10 + value.NotesList[i].levelDecimal;
					if (levelLower <= num2 && num2 <= levelUpper)
					{
						int id = value.Name.id;
						if ((includeUtage || id < 100000) && (includeLong || !value.IsLong))
						{
							int item = id * 100 + i;
							list.Add(item);
						}
					}
				}
			}
			List<int> list2 = new List<int>();
			for (int j = 0; j < num; j++)
			{
				int index = Random.Range(0, list.Count);
				list2.Add(list[index]);
			}
			return list2;
		}

		private void SetVoidData(ref NotesWrapper notes)
		{
			notes.NotesList.Add(new Notes());
			notes.EventName.Add(new StringID());
			notes.LockType.Add(MusicLockType.Lock);
			notes.IsEnable.Add(item: false);
			notes.IsExistsScore.Add(item: false);
			notes.IsUnlock.Add(item: false);
			for (int i = 0; i < 2; i++)
			{
				notes.IsRating[i].Add(item: false);
				notes.IsNeedUnlock[i].Add(item: false);
			}
		}

		private bool IsEntry(int index)
		{
			return Singleton<UserDataManager>.Instance.GetUserData(index).IsEntry;
		}

		private bool IsGuest(int index)
		{
			return Singleton<UserDataManager>.Instance.GetUserData(index).IsGuest();
		}

		public bool IsUnlock(int index, int id)
		{
			EventManager instance = Singleton<EventManager>.Instance;
			MusicData music = Singleton<DataManager>.Instance.GetMusic(id);
			NotesWrapper notesWrapper = _notesList[id];
			if (music.lockType == MusicLockType.Unlock)
			{
				return true;
			}
			if (instance.IsOpenEvent(music.eventName2.id))
			{
				return true;
			}
			return IsUnlockBase(music.name.id, index, notesWrapper.SpecialUnlock, favouriteButton: true);
		}

		private bool IsUnlockBase(int id, int index, bool specialUnlock = false, bool favouriteButton = false)
		{
			if (IsEntry(index))
			{
				if (Singleton<SystemConfig>.Instance.config.IsAllOpen)
				{
					return true;
				}
				if (GameManager.IsCourseMode && !favouriteButton)
				{
					return true;
				}
				if (specialUnlock)
				{
					return true;
				}
				if (Singleton<UserDataManager>.Instance.GetUserData(index).MusicUnlockList.Contains(id))
				{
					return true;
				}
			}
			return false;
		}

		public bool HasMasterScore(int musicId, int index)
		{
			if (IsEntry(index))
			{
				if (musicId < 10000)
				{
					return true;
				}
				int num = 24000;
				int id = Singleton<DataManager>.Instance.GetMusic(musicId).AddVersion.id;
				if (Singleton<DataManager>.Instance.GetMusicVersion(id).version <= num)
				{
					return true;
				}
				if (Singleton<UserDataManager>.Instance.GetUserData(index).MusicUnlockMasterList.Contains(musicId))
				{
					return true;
				}
			}
			return false;
		}

		private bool IsUnlockMaster(int musicId, int index, bool specialUnlock, bool checkCardOpen = true)
		{
			if (IsEntry(index))
			{
				if (Singleton<SystemConfig>.Instance.config.IsAllOpen)
				{
					return true;
				}
				if (HasMasterScore(musicId, index))
				{
					return true;
				}
				if (GameManager.IsEventMode)
				{
					return true;
				}
				if (GameManager.IsCourseMode)
				{
					return true;
				}
				if (GameManager.IsKaleidxScopeMode)
				{
					return true;
				}
				if (specialUnlock)
				{
					return true;
				}
				if (checkCardOpen && GameManager.IsCardOpenMaster)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsUnlockMaster(int musicId, int monitorIndex)
		{
			return IsUnlockMaster(musicId, monitorIndex, specialUnlock: false);
		}

		public bool HasReMasterScore(int musicId, int index)
		{
			if (IsEntry(index))
			{
				if (musicId < 10000)
				{
					return true;
				}
				int num = 24000;
				int id = Singleton<DataManager>.Instance.GetMusic(musicId).AddVersion.id;
				if (Singleton<DataManager>.Instance.GetMusicVersion(id).version <= num)
				{
					return true;
				}
				if (Singleton<UserDataManager>.Instance.GetUserData(index).MusicUnlockReMasterList.Contains(musicId))
				{
					return true;
				}
			}
			return false;
		}

		private bool IsUnlockReMaster(int musicId, int index, int subEventId, bool specialUnlock, bool checkCardOpen = true)
		{
			if (IsEntry(index))
			{
				EventManager instance = Singleton<EventManager>.Instance;
				if (Singleton<SystemConfig>.Instance.config.IsAllOpen)
				{
					return true;
				}
				if (!instance.IsOpenEvent(subEventId))
				{
					return false;
				}
				if (HasReMasterScore(musicId, index))
				{
					return true;
				}
				if (GameManager.IsCourseMode)
				{
					return true;
				}
				if (GameManager.IsKaleidxScopeMode)
				{
					return true;
				}
				if (GameManager.IsEventMode)
				{
					return true;
				}
				if (checkCardOpen && GameManager.IsCardOpenMaster)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsUnlockReMaster(int musicId, int monitorIndex)
		{
			int id = Singleton<DataManager>.Instance.GetMusic(musicId).subEventName.id;
			return IsUnlockReMaster(musicId, monitorIndex, id, specialUnlock: false);
		}

		private bool IsUnlockStrong(int id, int index)
		{
			if (IsEntry(index))
			{
				if (Singleton<SystemConfig>.Instance.config.IsAllOpen)
				{
					return true;
				}
				if (GameManager.IsEventMode)
				{
					return true;
				}
				if (Singleton<UserDataManager>.Instance.GetUserData(index).MusicUnlockStrongList.Contains(id))
				{
					return true;
				}
			}
			return false;
		}

		private bool IsFavouriteMusic(int id, int index)
		{
			if (IsEntry(index) && !GameManager.IsEventMode && !IsGuest(index))
			{
				List<int> newFavoriteMusicList = Singleton<UserDataManager>.Instance.GetUserData(index).NewFavoriteMusicList;
				if (newFavoriteMusicList.Contains(id))
				{
					return true;
				}
				int item = ((id < 10000) ? (id + 10000) : (id - 10000));
				if (newFavoriteMusicList.Contains(item))
				{
					return true;
				}
			}
			return false;
		}

		private bool IsRaging(int id, int difficulty, int index)
		{
			if (IsEntry(index) && !GameManager.IsEventMode && !IsGuest(index) && Singleton<UserDataManager>.Instance.GetUserData(index).RatingList.Contains(id, difficulty))
			{
				if (GameManager.IsCardOpenRating[index])
				{
					return true;
				}
				_ = Singleton<SystemConfig>.Instance.config.IsAllOpen;
				return true;
			}
			return false;
		}

		private bool IsMapBonus(int musicId, int index)
		{
			if (IsEntry(index) && !GameManager.IsEventMode && !IsGuest(index))
			{
				MapData mapData = Singleton<DataManager>.Instance.GetMapData(Singleton<UserDataManager>.Instance.GetUserData(index).Detail.SelectMapID);
				if (mapData != null)
				{
					MapBonusMusicData mapBonusMusicData = Singleton<DataManager>.Instance.GetMapBonusMusicData(mapData.BonusMusicId.id);
					if (mapBonusMusicData != null)
					{
						foreach (StringID item in mapBonusMusicData.MusicIds.list)
						{
							if (item.id == musicId)
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		private int GetTaskId(int index)
		{
			if (IsEntry(index) && !GameManager.IsEventMode && !IsGuest(index))
			{
				int nowDistTreasureId = GetNowDistTreasureId(index);
				if (nowDistTreasureId != -1)
				{
					MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(nowDistTreasureId);
					if (mapTreasureData != null && mapTreasureData.TreasureType == MapTreasureType.MapTaskMusic)
					{
						return mapTreasureData.MusicId.id;
					}
				}
			}
			return -1;
		}

		private int GetChallengeId(int index)
		{
			if (IsEntry(index) && !GameManager.IsEventMode && !IsGuest(index))
			{
				int nowDistTreasureId = GetNowDistTreasureId(index);
				if (nowDistTreasureId != -1)
				{
					MapTreasureData mapTreasureData = Singleton<DataManager>.Instance.GetMapTreasureData(nowDistTreasureId);
					if (mapTreasureData != null && mapTreasureData.TreasureType == MapTreasureType.Challenge)
					{
						return mapTreasureData.Challenge.id;
					}
				}
			}
			return -1;
		}

		private int GetNowDistTreasureId(int index)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(index);
			MapData mapData = Singleton<DataManager>.Instance.GetMapData(userData.Detail.SelectMapID);
			if (mapData != null)
			{
				UserMapData userMapData = userData.MapList.Find((UserMapData m) => m.ID == userData.Detail.SelectMapID);
				if (userMapData != null)
				{
					uint distance = userMapData.Distance;
					foreach (MapTreasureExData treasureExData in mapData.TreasureExDatas)
					{
						if (treasureExData.Distance == distance && !GameManager.PlayResultParams[index].GetIsClearChallengeMusic())
						{
							return treasureExData.TreasureId.id;
						}
					}
				}
			}
			return -1;
		}

		private void AddVsGhost(List<GhostMatchData> list, int musicId, int difficulty, int index)
		{
			if (!IsEntry(index) || GameManager.IsEventMode)
			{
				return;
			}
			int num = 0;
			foreach (UserGhost vsGhost in Singleton<GhostManager>.Instance.GetVsGhostList(index))
			{
				if (vsGhost.Difficulty == difficulty && vsGhost.MusicId == musicId)
				{
					list.Add(new GhostMatchData
					{
						Difficulty = (MusicDifficultyID)difficulty,
						Target = (GhostManager.GhostTarget)((index == 0) ? (7 + num) : (25 + num))
					});
				}
				num++;
			}
		}

		private void AddMapGhost(List<GhostMatchData> list, int musicId, int difficulty, int index)
		{
			if (!IsEntry(index) || GameManager.IsEventMode)
			{
				return;
			}
			int num = 0;
			foreach (UserGhost mapGhost in Singleton<GhostManager>.Instance.GetMapGhostList(index))
			{
				if (mapGhost.Difficulty == difficulty && mapGhost.MusicId == musicId)
				{
					list.Add(new GhostMatchData
					{
						Difficulty = (MusicDifficultyID)difficulty,
						Target = (GhostManager.GhostTarget)((index == 0) ? (4 + num) : (22 + num))
					});
				}
				num++;
			}
		}

		private void AddBossGhost(List<GhostMatchData> list, int musicId, int difficulty, int index)
		{
			if (IsEntry(index) && !GameManager.IsEventMode)
			{
				UserGhost bossGhostList = Singleton<GhostManager>.Instance.GetBossGhostList(index);
				if (bossGhostList.Difficulty == difficulty && bossGhostList.MusicId == musicId)
				{
					list.Add(new GhostMatchData
					{
						Difficulty = (MusicDifficultyID)difficulty,
						Target = ((index != 0) ? GhostManager.GhostTarget.BossGhost_2P : GhostManager.GhostTarget.BossGhost_1P)
					});
				}
			}
		}

		private void AddReliefGhost(List<GhostMatchData> list, int musicId, int difficulty, int index)
		{
			if (IsEntry(index) && !GameManager.IsEventMode)
			{
				UserGhost reliefGhostList = Singleton<GhostManager>.Instance.GetReliefGhostList(index);
				if (reliefGhostList.Difficulty == difficulty && reliefGhostList.MusicId == musicId)
				{
					list.Add(new GhostMatchData
					{
						Difficulty = (MusicDifficultyID)difficulty,
						Target = ((index == 0) ? GhostManager.GhostTarget.ReliefGhost_1P : GhostManager.GhostTarget.ReliefGhost_2P)
					});
				}
			}
		}

		private bool IsAnyUserWarningState()
		{
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData != null && userData.Detail.BanState != 0)
				{
					return true;
				}
			}
			return false;
		}
	}
}
