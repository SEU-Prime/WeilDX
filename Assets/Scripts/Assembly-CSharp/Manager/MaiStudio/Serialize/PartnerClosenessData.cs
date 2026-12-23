using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class PartnerClosenessData : SerializeBase, ISerialize
	{
		public StringID name;

		public StringID partnerName;

		public int closeness;

		public PartnerRewardType partnerRewardType;

		public StringID CharacterId;

		public StringID MusicId;

		public StringID NamePlate;

		public StringID Frame;

		public StringID Title;

		public StringID Icon;

		public string dataName;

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

		public static explicit operator Manager.MaiStudio.PartnerClosenessData(PartnerClosenessData sz)
		{
			Manager.MaiStudio.PartnerClosenessData partnerClosenessData = new Manager.MaiStudio.PartnerClosenessData();
			partnerClosenessData.Init(sz);
			return partnerClosenessData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			partnerName.AddPath(parentPath);
			CharacterId.AddPath(parentPath);
			MusicId.AddPath(parentPath);
			NamePlate.AddPath(parentPath);
			Frame.AddPath(parentPath);
			Title.AddPath(parentPath);
			Icon.AddPath(parentPath);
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
