using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class FestaData : SerializeBase, ISerialize
	{
		public StringID name;

		public int collaboration;

		public int seasonNum;

		public string festaTitle;

		public StringID festaSide01;

		public StringID festaSide02;

		public StringID festaSide03;

		public int musicClearPoint;

		public int rallyPoint1st;

		public int rallyPoint2nd;

		public int rallyPoint3rd;

		public int bonusPoint2p;

		public int daliyBonus;

		public int rewardBorder;

		public RewardItemType rewardType;

		public int rewardId;

		public StringID openEventId;

		public StringID resultEventId;

		public string themeInfoFile;

		public string rewardInfoFile;

		public StringID netOpenName;

		public StringID releaseTagName;

		public string finalResultFile;

		public string rightFile;

		public int priority;

		public string dataName;

		public FestaData()
		{
			name = new StringID();
			collaboration = 0;
			seasonNum = 0;
			festaTitle = "";
			festaSide01 = new StringID();
			festaSide02 = new StringID();
			festaSide03 = new StringID();
			musicClearPoint = 0;
			rallyPoint1st = 0;
			rallyPoint2nd = 0;
			rallyPoint3rd = 0;
			bonusPoint2p = 0;
			daliyBonus = 0;
			rewardBorder = 0;
			rewardType = RewardItemType.Partner;
			rewardId = 0;
			openEventId = new StringID();
			resultEventId = new StringID();
			themeInfoFile = "";
			rewardInfoFile = "";
			netOpenName = new StringID();
			releaseTagName = new StringID();
			finalResultFile = "";
			rightFile = "";
			priority = 0;
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.FestaData(FestaData sz)
		{
			Manager.MaiStudio.FestaData festaData = new Manager.MaiStudio.FestaData();
			festaData.Init(sz);
			return festaData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			festaSide01.AddPath(parentPath);
			festaSide02.AddPath(parentPath);
			festaSide03.AddPath(parentPath);
			openEventId.AddPath(parentPath);
			resultEventId.AddPath(parentPath);
			netOpenName.AddPath(parentPath);
			releaseTagName.AddPath(parentPath);
		}

		public int GetID()
		{
			return name.id;
		}

		public void SetPriority(int pri)
		{
			priority = pri;
		}

		public bool IsDisable()
		{
			return false;
		}
	}
}
