using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class UdemaeSeasonRewardData : AccessorBase
	{
		public StringID name { get; private set; }

		public StringID seasonId { get; private set; }

		public RewardType rewardKind { get; private set; }

		public int rewardParam { get; private set; }

		public RewardItemType itemType { get; private set; }

		public StringID PartnerId { get; private set; }

		public StringID CharacterId { get; private set; }

		public StringID MusicId { get; private set; }

		public StringID TitleId { get; private set; }

		public StringID PlateId { get; private set; }

		public StringID IconId { get; private set; }

		public StringID FrameId { get; private set; }

		public StringID TicketId { get; private set; }

		public StringID itemId { get; private set; }

		public string dataName { get; private set; }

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

		public void Init(Manager.MaiStudio.Serialize.UdemaeSeasonRewardData sz)
		{
			name = (StringID)sz.name;
			seasonId = (StringID)sz.seasonId;
			rewardKind = sz.rewardKind;
			rewardParam = sz.rewardParam;
			itemType = sz.itemType;
			PartnerId = (StringID)sz.PartnerId;
			CharacterId = (StringID)sz.CharacterId;
			MusicId = (StringID)sz.MusicId;
			TitleId = (StringID)sz.TitleId;
			PlateId = (StringID)sz.PlateId;
			IconId = (StringID)sz.IconId;
			FrameId = (StringID)sz.FrameId;
			TicketId = (StringID)sz.TicketId;
			itemId = (StringID)sz.itemId;
			dataName = sz.dataName;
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
