using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class UdemaeSeasonRewardData : SerializeBase, ISerialize
	{
		public StringID name;

		public StringID seasonId;

		public RewardType rewardKind;

		public int rewardParam;

		public RewardItemType itemType;

		public StringID PartnerId;

		public StringID CharacterId;

		public StringID MusicId;

		public StringID TitleId;

		public StringID PlateId;

		public StringID IconId;

		public StringID FrameId;

		public StringID TicketId;

		public StringID itemId;

		public string dataName;

		public UdemaeSeasonRewardData()
		{
			name = new StringID();
			seasonId = new StringID();
			rewardKind = RewardType.Point;
			rewardParam = 0;
			itemType = RewardItemType.Partner;
			PartnerId = new StringID();
			CharacterId = new StringID();
			MusicId = new StringID();
			TitleId = new StringID();
			PlateId = new StringID();
			IconId = new StringID();
			FrameId = new StringID();
			TicketId = new StringID();
			itemId = new StringID();
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.UdemaeSeasonRewardData(UdemaeSeasonRewardData sz)
		{
			Manager.MaiStudio.UdemaeSeasonRewardData udemaeSeasonRewardData = new Manager.MaiStudio.UdemaeSeasonRewardData();
			udemaeSeasonRewardData.Init(sz);
			return udemaeSeasonRewardData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			seasonId.AddPath(parentPath);
			PartnerId.AddPath(parentPath);
			CharacterId.AddPath(parentPath);
			MusicId.AddPath(parentPath);
			TitleId.AddPath(parentPath);
			PlateId.AddPath(parentPath);
			IconId.AddPath(parentPath);
			FrameId.AddPath(parentPath);
			TicketId.AddPath(parentPath);
			itemId.AddPath(parentPath);
		}

		public int GetID()
		{
			return name.id;
		}

		public void SetPriority(int pri)
		{
		}

		public bool IsDisable()
		{
			return false;
		}
	}
}
