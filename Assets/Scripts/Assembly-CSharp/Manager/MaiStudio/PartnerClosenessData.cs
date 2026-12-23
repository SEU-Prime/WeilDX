using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class PartnerClosenessData : AccessorBase
	{
		public StringID name { get; private set; }

		public StringID partnerName { get; private set; }

		public int closeness { get; private set; }

		public PartnerRewardType partnerRewardType { get; private set; }

		public StringID CharacterId { get; private set; }

		public StringID MusicId { get; private set; }

		public StringID NamePlate { get; private set; }

		public StringID Frame { get; private set; }

		public StringID Title { get; private set; }

		public StringID Icon { get; private set; }

		public string dataName { get; private set; }

		public PartnerClosenessData()
		{
			name = new StringID();
			partnerName = new StringID();
			closeness = 0;
			partnerRewardType = (PartnerRewardType)0;
			CharacterId = new StringID();
			MusicId = new StringID();
			NamePlate = new StringID();
			Frame = new StringID();
			Title = new StringID();
			Icon = new StringID();
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.PartnerClosenessData sz)
		{
			name = (StringID)sz.name;
			partnerName = (StringID)sz.partnerName;
			closeness = sz.closeness;
			partnerRewardType = sz.partnerRewardType;
			CharacterId = (StringID)sz.CharacterId;
			MusicId = (StringID)sz.MusicId;
			NamePlate = (StringID)sz.NamePlate;
			Frame = (StringID)sz.Frame;
			Title = (StringID)sz.Title;
			Icon = (StringID)sz.Icon;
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
