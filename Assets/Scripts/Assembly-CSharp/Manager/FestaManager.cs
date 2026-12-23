using System.Collections.Generic;
using System.Linq;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager.MaiStudio;
using Manager.UserDatas;
using Net.VO.Mai2;
using UnityEngine;
using Util;

namespace Manager
{
	public class FestaManager : Singleton<FestaManager>
	{
		public enum PointType
		{
			MusicClear,
			Rally,
			Daliy,
			Bonus2P,
			Max
		}

		public enum BonusType
		{
			Ticket,
			Max
		}

		public class FestaPoint
		{
			public PointType type;

			public bool hasPoint;

			public int num;

			public FestaPoint(PointType pointType)
			{
				type = pointType;
				hasPoint = false;
				num = 0;
			}
		}

		public class FestaBonus
		{
			public BonusType type;

			public bool hasBonus;

			public int times;

			public FestaBonus(BonusType bonusType)
			{
				type = bonusType;
				hasBonus = false;
				times = 1;
			}
		}

		public bool isOpenFesta { get; private set; }

		public FestaData openFestaData { get; private set; } = new FestaData();


		public bool isOpenFestaResult { get; private set; }

		public FestaData openFestaResultData { get; private set; } = new FestaData();


		public int seasonNum { get; private set; }

		public string festaTitle { get; private set; } = "";


		public bool isDraw { get; private set; }

		public Color jackingFestaColor { get; private set; }

		public void Initalize()
		{
			isOpenFesta = false;
			openFestaData = null;
			isOpenFestaResult = false;
			openFestaResultData = null;
			if (GameManager.IsEventMode)
			{
				return;
			}
			GameFestaData gameFestaData = Singleton<OperationManager>.Instance.GetGameFesta().gameFestaData;
			Safe.ReadonlySortedDictionary<int, FestaData> festas = Singleton<DataManager>.Instance.GetFestas();
			foreach (KeyValuePair<int, FestaData> item in festas)
			{
				if (Singleton<EventManager>.Instance.IsOpenEvent(item.Value.openEventId.id))
				{
					isOpenFesta = true;
					openFestaData = item.Value;
					seasonNum = openFestaData.seasonNum;
					festaTitle = openFestaData.festaTitle;
					break;
				}
			}
			int jackingFestaSideId = gameFestaData.jackingFestaSideId;
			Manager.MaiStudio.FestaSideData festaSide = Singleton<DataManager>.Instance.GetFestaSide(jackingFestaSideId);
			isDraw = true;
			if (festaSide != null)
			{
				for (int i = 0; i < gameFestaData.festaSideDataList.Length; i++)
				{
					if (gameFestaData.festaSideDataList[i].advantagePercent > 0)
					{
						isDraw = false;
						break;
					}
				}
			}
			if (!isDraw)
			{
				jackingFestaColor = Utility.ConvertColor(festaSide.colorLed);
			}
			foreach (KeyValuePair<int, FestaData> item2 in festas)
			{
				if (Singleton<EventManager>.Instance.IsOpenEvent(item2.Value.resultEventId.id))
				{
					isOpenFestaResult = true;
					openFestaResultData = item2.Value;
					seasonNum = openFestaResultData.seasonNum;
					festaTitle = openFestaResultData.festaTitle;
					break;
				}
			}
		}

		public bool IsFestaAppearance()
		{
			return isOpenFesta;
		}

		public bool CanAttendFesta(int monitorIndex)
		{
			bool result = false;
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
			if (userData == null)
			{
				return result;
			}
			if (!userData.IsAimeUser())
			{
				return result;
			}
			if (userData.userFestaData.eventId != openFestaData.openEventId.id)
			{
				return result;
			}
			if (userData.userFestaData.circleId == -1)
			{
				return result;
			}
			if (userData.userFestaData.festaSideId == -1)
			{
				return result;
			}
			return true;
		}

		public bool AttendedResultFesta(int monitorIndex)
		{
			bool result = false;
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
			if (userData == null)
			{
				return result;
			}
			if (!userData.IsAimeUser())
			{
				return result;
			}
			if (userData.userResultFestaData.eventId != openFestaResultData.resultEventId.id)
			{
				return result;
			}
			if (userData.userResultFestaData.circleId == -1)
			{
				return result;
			}
			if (userData.userResultFestaData.festaSideId == -1)
			{
				return result;
			}
			if (userData.userResultFestaData.resultRewardGet)
			{
				return result;
			}
			return true;
		}

		public bool CanAnyUserWatchFestaResult()
		{
			for (int i = 0; i < 2; i++)
			{
				if (AttendedResultFesta(i))
				{
					return true;
				}
			}
			return false;
		}

		public bool JudgeMusicClearPoint(GameScoreList[] gameScoreList, FestaData festaData, ref int clearPoint, ref int clearLongMusicCount)
		{
			bool result = false;
			clearPoint = 0;
			clearLongMusicCount = 0;
			foreach (GameScoreList gameScoreList2 in gameScoreList)
			{
				if (gameScoreList2.IsClear)
				{
					result = true;
					clearPoint += festaData.musicClearPoint;
					if (gameScoreList2.IsLongMusic)
					{
						clearPoint += festaData.musicClearPoint;
						clearLongMusicCount++;
					}
				}
			}
			return result;
		}

		public bool JudgeRallyPoint(FestaData festaData, int teamRanking, ref int rallyPoint)
		{
			bool result = false;
			rallyPoint = 0;
			if (!Singleton<OperationManager>.Instance.GetGameFesta().gameFestaData.isRallyPeriod)
			{
				return result;
			}
			List<int> list = new List<int>();
			list.Add(festaData.rallyPoint1st);
			list.Add(festaData.rallyPoint2nd);
			list.Add(festaData.rallyPoint3rd);
			teamRanking--;
			if (teamRanking >= 0 && teamRanking < list.Count)
			{
				rallyPoint = list[teamRanking];
			}
			if (rallyPoint > 0)
			{
				result = true;
			}
			return result;
		}

		public bool JudgeTicketBonus(int ticketId, ref int ticketBonusTimes)
		{
			bool result = false;
			ticketBonusTimes = 0;
			TicketData ticket = Singleton<DataManager>.Instance.GetTicket(ticketId);
			if (ticket != null && ticket.festaPointPercent > 100)
			{
				result = true;
				ticketBonusTimes = ticket.festaPointPercent / 100;
			}
			return result;
		}

		public bool JudgeBonusPoint2P(FestaData festaData, ref int bonusPoint2PTimes)
		{
			bool result = false;
			bonusPoint2PTimes = 0;
			if (Singleton<UserDataManager>.Instance.IsDoubleUser())
			{
				result = true;
				bonusPoint2PTimes = festaData.bonusPoint2p;
			}
			return result;
		}

		public bool JudgeDaliyBonus(FestaData festaData, UserData userData, ref int daliyBonusTimes)
		{
			bool result = false;
			daliyBonusTimes = 0;
			if (!userData.userFestaData.isDailyBonus)
			{
				result = true;
				daliyBonusTimes = festaData.daliyBonus;
			}
			return result;
		}

		public List<FestaRankingRewardExData> GetFinalFestaRewardList(UserData userData, ref bool win)
		{
			List<FestaRankingRewardExData> list = new List<FestaRankingRewardExData>();
			if (userData.userResultFestaData == null)
			{
				return list;
			}
			Manager.UserDatas.UserResultFestaData userResultFestaData = userData.userResultFestaData;
			Manager.MaiStudio.FestaSideData festaSide = Singleton<DataManager>.Instance.GetFestaSide(userResultFestaData.festaSideId);
			if (festaSide == null)
			{
				return list;
			}
			FestaRankingRewardData festaRankingReward = Singleton<DataManager>.Instance.GetFestaRankingReward(festaSide.festaRankingRewardList.id);
			if (festaRankingReward == null)
			{
				return list;
			}
			win = false;
			ResultFestaSideData[] resultFestaSideDataList = Singleton<OperationManager>.Instance.GetGameFesta().gameResultFestaData.resultFestaSideDataList;
			for (int i = 0; i < resultFestaSideDataList.Length; i++)
			{
				ResultFestaSideData resultFestaSideData = resultFestaSideDataList[i];
				if (resultFestaSideData.festaSideId == userResultFestaData.festaSideId && resultFestaSideData.rank == 1)
				{
					win = true;
				}
			}
			int circleRankInFestaSide = userResultFestaData.circleRankInFestaSide;
			foreach (FestaRankingRewardExData festaRankingRewardExData in festaRankingReward.FestaRankingRewardExDatas)
			{
				if ((circleRankInFestaSide <= festaRankingRewardExData.rankLimit || festaRankingRewardExData.rankLimit == -1) && (!festaRankingRewardExData.rewardOnWin || win))
				{
					if (!festaRankingRewardExData.noDuplicateReceipt)
					{
						list.Add(festaRankingRewardExData);
					}
					else if (!list.Any((FestaRankingRewardExData item) => item.rewardType == festaRankingRewardExData.rewardType))
					{
						list.Add(festaRankingRewardExData);
					}
				}
			}
			return list;
		}

		public Cue GetEntryBgmEnum()
		{
			Cue result = Cue.BGM_ENTRY;
			if (IsFestaAppearance())
			{
				result = Cue.BGM_ENTRY_FESTA;
			}
			return result;
		}
	}
}
