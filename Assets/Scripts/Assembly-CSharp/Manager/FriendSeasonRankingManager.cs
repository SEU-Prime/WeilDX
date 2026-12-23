using System.Collections.Generic;
using System.Linq;
using MAI2.Util;
using Manager.MaiStudio;
using Manager.UserDatas;

namespace Manager
{
	public class FriendSeasonRankingManager : Singleton<FriendSeasonRankingManager>
	{
		public struct RewardItem
		{
			public int point;

			public int itemKind;

			public int itemId;
		}

		public class EventData
		{
			public int seasonId;

			public int seasonNo;

			public long eventStartUnixTime;

			public long eventEndUnixTime;

			public long resultStartUnixTime;

			public long resultEndUnixTime;

			public List<RewardItem> pointReward;

			public List<RewardItem> rankReward;

			public EventData()
			{
				seasonId = -1;
				seasonNo = -1;
				eventStartUnixTime = -1L;
				eventEndUnixTime = -1L;
				resultStartUnixTime = -1L;
				resultEndUnixTime = -1L;
				pointReward = new List<RewardItem>();
				rankReward = new List<RewardItem>();
				pointReward.Clear();
				rankReward.Clear();
			}
		}

		public void Initialize()
		{
		}

		public int GetOpenSeasonRankingID()
		{
			IEnumerable<int> enumerable = from t in Singleton<DataManager>.Instance.GetUdemaeSeasonEvents()
				where Singleton<EventManager>.Instance.IsOpenEvent(t.Value.openEventId.id)
				select t.Key;
			int result = -1;
			foreach (int item in enumerable)
			{
				result = item;
			}
			return result;
		}

		public int GetResultSeasonRankingID()
		{
			IEnumerable<int> enumerable = from t in Singleton<DataManager>.Instance.GetUdemaeSeasonEvents()
				where Singleton<EventManager>.Instance.IsOpenEvent(t.Value.resultEventId.id)
				select t.Key;
			int result = -1;
			foreach (int item in enumerable)
			{
				result = item;
			}
			return result;
		}

		public EventData GetSeasonEventData(int seasonId)
		{
			EventData eventData = new EventData();
			UdemaeSeasonEventData udemaeSeasonEvent = Singleton<DataManager>.Instance.GetUdemaeSeasonEvent(seasonId);
			if (udemaeSeasonEvent != null)
			{
				eventData.seasonId = udemaeSeasonEvent.name.id;
				eventData.seasonNo = udemaeSeasonEvent.seasonNo;
				OpenEventData eventData2 = Singleton<EventManager>.Instance.GetEventData(udemaeSeasonEvent.openEventId.id);
				OpenEventData eventData3 = Singleton<EventManager>.Instance.GetEventData(udemaeSeasonEvent.resultEventId.id);
				eventData.eventStartUnixTime = eventData2.StartUnixTime;
				eventData.eventEndUnixTime = eventData2.EndUnixTime;
				eventData.resultStartUnixTime = eventData3.StartUnixTime;
				eventData.resultEndUnixTime = eventData3.EndUnixTime;
				RewardItem item = default(RewardItem);
				foreach (UdemaeSeasonRewardData item2 in from t in Singleton<DataManager>.Instance.GetUdemaeSeasonRewards()
					where seasonId == t.Value.seasonId.id
					select t.Value)
				{
					item.point = item2.rewardParam;
					item.itemKind = (int)item2.itemType;
					item.itemId = GetItemID(item2);
					switch (item2.rewardKind)
					{
					case RewardType.Point:
						eventData.pointReward.Add(item);
						break;
					case RewardType.Ranking:
						eventData.rankReward.Add(item);
						break;
					}
				}
				eventData.pointReward.Sort((RewardItem a, RewardItem b) => a.point - b.point);
				eventData.rankReward.Sort((RewardItem a, RewardItem b) => a.point - b.point);
				return eventData;
			}
			return null;
		}

		public EventData GetOpenSeasonEventData()
		{
			return GetSeasonEventData(GetOpenSeasonRankingID());
		}

		public bool IsOpenFriendEvent()
		{
			return GetOpenSeasonEventData() != null;
		}

		public EventData GetResultSeasonEventData()
		{
			return GetSeasonEventData(GetResultSeasonRankingID());
		}

		public int GetNextRewardPoint(int playerIndex, int getPoint = 0)
		{
			int result = 0;
			IEnumerable<UserFriendSeasonRanking> source = from t in Singleton<UserDataManager>.Instance.GetUserData(playerIndex).FriendSeasonRankingList
				where GetOpenSeasonRankingID() == t.seasonId
				select (t);
			int num = 0;
			if (source.Count() != 0)
			{
				num = source.First().point + getPoint;
			}
			List<RewardItem> list = GetOpenSeasonEventData()?.pointReward;
			if (list != null)
			{
				foreach (RewardItem item in list)
				{
					if (num < item.point)
					{
						GetItemEnable(playerIndex, item.itemKind, item.itemId);
						result = item.point;
						break;
					}
				}
			}
			return result;
		}

		public int GetRewardRanking()
		{
			int num = 0;
			EventData resultSeasonEventData = GetResultSeasonEventData();
			if (resultSeasonEventData != null)
			{
				foreach (RewardItem item in resultSeasonEventData.rankReward)
				{
					if (num < item.point)
					{
						num = item.point;
					}
				}
			}
			return num;
		}

		private int GetItemID(UdemaeSeasonRewardData usrd)
		{
			int result = 0;
			switch (usrd.itemType)
			{
			case RewardItemType.Partner:
				result = usrd.PartnerId.id;
				break;
			case RewardItemType.Character:
				result = usrd.CharacterId.id;
				break;
			case RewardItemType.MusicNew:
				result = usrd.MusicId.id;
				break;
			case RewardItemType.Title:
				result = usrd.TitleId.id;
				break;
			case RewardItemType.Plate:
				result = usrd.PlateId.id;
				break;
			case RewardItemType.Icon:
				result = usrd.IconId.id;
				break;
			case RewardItemType.Frame:
				result = usrd.FrameId.id;
				break;
			case RewardItemType.Ticket:
				result = usrd.TicketId.id;
				break;
			}
			return result;
		}

		public List<RewardItem> GetRewardPointItemList(int playerIndex, int point)
		{
			List<RewardItem> list = new List<RewardItem>();
			IEnumerable<UserFriendSeasonRanking> source = from t in Singleton<UserDataManager>.Instance.GetUserData(playerIndex).FriendSeasonRankingList
				where GetOpenSeasonRankingID() == t.seasonId
				select (t);
			int num = 0;
			if (source.Count() != 0)
			{
				num = source.First().point;
			}
			List<RewardItem> list2 = GetOpenSeasonEventData()?.pointReward;
			if (list2 != null)
			{
				foreach (RewardItem item2 in list2)
				{
					if (num < item2.point && item2.point <= point)
					{
						if (GetItemEnable(playerIndex, item2.itemKind, item2.itemId))
						{
							list.Add(item2);
							continue;
						}
						RewardItem item = default(RewardItem);
						item.itemKind = 7;
						item.itemId = 11001;
						list.Add(item);
					}
				}
			}
			return list;
		}

		public List<RewardItem> GetRewardRankItemList(int playerIndex)
		{
			List<RewardItem> list = new List<RewardItem>();
			IEnumerable<UserFriendSeasonRanking> source = from t in Singleton<UserDataManager>.Instance.GetUserData(playerIndex).FriendSeasonRankingList
				where GetResultSeasonRankingID() == t.seasonId
				select (t);
			int num = 0;
			if (source.Count() != 0)
			{
				num = source.First().rank;
			}
			List<RewardItem> list2 = GetResultSeasonEventData()?.rankReward;
			if (list2 != null)
			{
				foreach (RewardItem item in list2)
				{
					if (num <= item.point && GetItemEnable(playerIndex, item.itemKind, item.itemId))
					{
						list.Add(item);
					}
				}
			}
			return list;
		}

		public int GetResultRank(int playerIndex)
		{
			IEnumerable<UserFriendSeasonRanking> source = from t in Singleton<UserDataManager>.Instance.GetUserData(playerIndex).FriendSeasonRankingList
				where GetResultSeasonRankingID() == t.seasonId
				select (t);
			int result = -1;
			if (source.Count() != 0 && source.First().rewardGet)
			{
				result = source.First().rank;
			}
			return result;
		}

		public int GetResultNo()
		{
			EventData resultSeasonEventData = GetResultSeasonEventData();
			int result = -1;
			if (resultSeasonEventData != null)
			{
				result = resultSeasonEventData.seasonNo;
			}
			return result;
		}

		private bool GetItemEnable(int playerIndex, int itemKind, int itemId)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(playerIndex);
			bool result = false;
			switch (itemKind)
			{
			case 0:
				result = userData.PartnerList.Find((UserItem t) => t.itemId == itemId) == null;
				break;
			case 1:
				result = userData.CharaList.Find((UserChara t) => t.ID == itemId) == null;
				break;
			case 2:
				result = !userData.MusicUnlockList.Contains(itemId);
				break;
			case 3:
				result = userData.TitleList.Find((UserItem t) => t.itemId == itemId) == null;
				break;
			case 4:
				result = userData.PlateList.Find((UserItem t) => t.itemId == itemId) == null;
				break;
			case 5:
				result = userData.IconList.Find((UserItem t) => t.itemId == itemId) == null;
				break;
			case 6:
				result = userData.FrameList.Find((UserItem t) => t.itemId == itemId) == null;
				break;
			case 7:
				result = true;
				break;
			}
			return result;
		}
	}
}
