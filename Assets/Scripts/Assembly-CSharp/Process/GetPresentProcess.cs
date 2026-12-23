using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Monitor.GetPresent;
using Net.VO.Mai2;
using Process.MusicSelectInfo;
using Process.TicketSelect;
using UnityEngine;

namespace Process
{
	public class GetPresentProcess : ProcessBase
	{
		public enum GetPresentType
		{
			None,
			Ticket,
			Music,
			ALL
		}

		private enum GetPresentState : byte
		{
			Wait,
			GotoEnd,
			Disp,
			Released
		}

		private GetPresentMonitor[] _monitors;

		private GetPresentState _state;

		private GetPresentType _type;

		private readonly List<int>[] infoList = new List<int>[2];

		public GetPresentProcess(ProcessDataContainer dataContainer, GetPresentType type)
			: base(dataContainer)
		{
			_type = type;
		}

		public override void OnAddProcess()
		{
		}

		public override void OnRelease()
		{
			if (_monitors == null)
			{
				return;
			}
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i] != null)
				{
					Object.Destroy(_monitors[i].gameObject);
				}
			}
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/GetPresent/GetPresentProcess");
			_monitors = new GetPresentMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<GetPresentMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<GetPresentMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].Initialize(i, active: true);
				_monitors[i].SetAssetManager(container.assetManager);
				infoList[i] = new List<int>();
				infoList[i].Clear();
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (!userData.IsEntry || userData.IsGuest())
				{
					continue;
				}
				foreach (Manager.UserDatas.UserItem present in userData.PresentList)
				{
					GetCollection(i, present);
				}
				foreach (Manager.UserDatas.UserItem newItem in userData.NewItemList)
				{
					GetCollection(i, newItem);
				}
				userData.FestaBorderRewardList.Clear();
				CreateFestaBorderRewardListOpenFesta(userData);
				CreateFestaBorderRewardListFestaResult(userData);
				foreach (Manager.UserDatas.UserItem festaBorderReward in userData.FestaBorderRewardList)
				{
					GetCollection(i, festaBorderReward);
				}
				_monitors[i].SetInfoList(infoList[i]);
			}
			if (infoList[0].Count == 0 && infoList[1].Count == 0)
			{
				_state = GetPresentState.GotoEnd;
			}
			else
			{
				container.processManager.NotificationFadeIn();
			}
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_state)
			{
			case GetPresentState.GotoEnd:
				_state = GetPresentState.Released;
				switch (_type)
				{
				case GetPresentType.Ticket:
					container.processManager.AddProcess(new TicketSelectProcess(container), 50);
					break;
				case GetPresentType.Music:
					if (!Singleton<UserDataManager>.Instance.IsPlayCountEnouth(3))
					{
						container.processManager.AddProcess(new TutorialSelectProces(container), 50);
					}
					else
					{
						container.processManager.AddProcess(new MusicSelectInfoProcess(container), 50);
					}
					break;
				case GetPresentType.ALL:
					container.processManager.AddProcess(new CollectionGetProcess(container), 50);
					break;
				}
				container.processManager.ReleaseProcess(this);
				break;
			case GetPresentState.Wait:
				_state = GetPresentState.Disp;
				break;
			case GetPresentState.Disp:
				if (_monitors[0].IsState(GetPresentMonitor.DispState.End) && _monitors[1].IsState(GetPresentMonitor.DispState.End))
				{
					_state = GetPresentState.Released;
					switch (_type)
					{
					case GetPresentType.Ticket:
						container.processManager.AddProcess(new FadeProcess(container, this, new TicketSelectProcess(container)), 50);
						break;
					case GetPresentType.Music:
						container.processManager.AddProcess(new FadeProcess(container, this, new MusicSelectInfoProcess(container)), 50);
						break;
					case GetPresentType.ALL:
						container.processManager.AddProcess(new FadeProcess(container, this, new CollectionGetProcess(container)), 50);
						break;
					}
				}
				break;
			}
			GetPresentMonitor[] monitors = _monitors;
			for (int i = 0; i < monitors.Length; i++)
			{
				monitors[i].ViewUpdate();
			}
		}

		protected override void UpdateInput(int monitorId)
		{
		}

		public override void OnLateUpdate()
		{
		}

		private void GetCollection(int monitorId, Manager.UserDatas.UserItem item)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorId);
			if (item.stock <= 0 || !item.isValid)
			{
				return;
			}
			ItemKind itemType = (ItemKind)0;
			int itemId = 0;
			bool flag = false;
			if (!Singleton<DataManager>.Instance.ConvertPresentID2Item(item.itemId, out itemId, out itemType))
			{
				return;
			}
			switch (itemType)
			{
			case ItemKind.Music:
				if (_type == GetPresentType.ALL || _type == GetPresentType.Music)
				{
					flag = userData.AddUnlockMusic(UserData.MusicUnlock.Base, itemId);
					item.stock = 0;
				}
				break;
			case ItemKind.Ticket:
				if (_type == GetPresentType.ALL || _type == GetPresentType.Ticket)
				{
					int stock = 0;
					flag = Singleton<TicketManager>.Instance.checkAndSaveAddPresentTicket(monitorId, itemId, item.stock, out stock, addNewGet: true);
					item.stock = stock;
				}
				break;
			case ItemKind.Icon:
				if (_type == GetPresentType.ALL)
				{
					flag = userData.AddCollections(UserData.Collection.Icon, itemId, addNewGet: true);
					item.stock = 0;
				}
				break;
			case ItemKind.Plate:
				if (_type == GetPresentType.ALL)
				{
					flag = userData.AddCollections(UserData.Collection.Plate, itemId, addNewGet: true);
					item.stock = 0;
				}
				break;
			case ItemKind.Frame:
				if (_type == GetPresentType.ALL)
				{
					flag = userData.AddCollections(UserData.Collection.Frame, itemId, addNewGet: true);
					item.stock = 0;
				}
				break;
			case ItemKind.Character:
				if (_type == GetPresentType.ALL)
				{
					flag = userData.AddCollections(UserData.Collection.Chara, itemId, addNewGet: true);
					item.stock = 0;
				}
				break;
			case ItemKind.Title:
				if (_type == GetPresentType.ALL)
				{
					flag = userData.AddCollections(UserData.Collection.Title, itemId, addNewGet: true);
					item.stock = 0;
				}
				break;
			case ItemKind.Partner:
				if (_type == GetPresentType.ALL)
				{
					flag = userData.AddCollections(UserData.Collection.Partner, itemId, addNewGet: true);
					item.stock = 0;
				}
				break;
			case ItemKind.Mile:
				if (_type == GetPresentType.ALL)
				{
					flag = false;
					userData.AddPresentMile(item.stock);
					item.stock = 0;
				}
				break;
			case ItemKind.IntimateItem:
				if (_type == GetPresentType.ALL)
				{
					flag = false;
					userData.AddIntimateItem(item.stock, addNewGet: true);
					item.stock = 0;
				}
				break;
			}
			if (flag)
			{
				infoList[monitorId].Add(item.itemId);
			}
		}

		private void CreateFestaBorderRewardListOpenFesta(UserData userData)
		{
			if (!Singleton<FestaManager>.Instance.isOpenFesta)
			{
				return;
			}
			Manager.UserDatas.UserFestaData userFestaData = userData.userFestaData;
			if (userFestaData.circleId == -1 || userFestaData.festaSideId == -1)
			{
				return;
			}
			FestaData openFestaData = Singleton<FestaManager>.Instance.openFestaData;
			if (userFestaData.receivedRewardBorder >= openFestaData.rewardBorder || userFestaData.circleTotalFestaPoint < openFestaData.rewardBorder)
			{
				return;
			}
			userData.userFestaUpdateData.eventId = Singleton<FestaManager>.Instance.openFestaData.openEventId.id;
			userData.userFestaUpdateData.receivedRewardBorder = openFestaData.rewardBorder;
			int presentId;
			switch (openFestaData.rewardType)
			{
			case RewardItemType.Partner:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Ticket, openFestaData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.Character:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Character, openFestaData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.MusicNew:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Music, openFestaData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.Title:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Title, openFestaData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.Plate:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Plate, openFestaData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.Icon:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Icon, openFestaData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.Frame:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Frame, openFestaData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.Ticket:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Ticket, openFestaData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.MaiMile:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Mile, openFestaData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			}
		}

		private void CreateFestaBorderRewardListFestaResult(UserData userData)
		{
			if (!Singleton<FestaManager>.Instance.isOpenFestaResult)
			{
				return;
			}
			Manager.UserDatas.UserResultFestaData userResultFestaData = userData.userResultFestaData;
			if (userResultFestaData.circleId == -1 || userResultFestaData.festaSideId == -1)
			{
				return;
			}
			FestaData openFestaResultData = Singleton<FestaManager>.Instance.openFestaResultData;
			if (userResultFestaData.receivedRewardBorder >= openFestaResultData.rewardBorder || userResultFestaData.circleTotalFestaPoint < openFestaResultData.rewardBorder)
			{
				return;
			}
			userData.userResultFestaUpdateData.eventId = Singleton<FestaManager>.Instance.openFestaResultData.resultEventId.id;
			userData.userResultFestaUpdateData.receivedRewardBorder = openFestaResultData.rewardBorder;
			int presentId;
			switch (openFestaResultData.rewardType)
			{
			case RewardItemType.Partner:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Ticket, openFestaResultData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.Character:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Character, openFestaResultData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.MusicNew:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Music, openFestaResultData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.Title:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Title, openFestaResultData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.Plate:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Plate, openFestaResultData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.Icon:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Icon, openFestaResultData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.Frame:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Frame, openFestaResultData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.Ticket:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Ticket, openFestaResultData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			case RewardItemType.MaiMile:
				if (Singleton<DataManager>.Instance.ConvertItem2PresentID(ItemKind.Mile, openFestaResultData.rewardId, out presentId))
				{
					userData.FestaBorderRewardList.Add(new Manager.UserDatas.UserItem(presentId));
				}
				break;
			}
		}
	}
}
