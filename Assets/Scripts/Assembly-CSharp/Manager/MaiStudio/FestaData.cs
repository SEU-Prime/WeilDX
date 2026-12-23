using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class FestaData : AccessorBase
	{
		public StringID name { get; private set; }

		public int collaboration { get; private set; }

		public int seasonNum { get; private set; }

		public string festaTitle { get; private set; }

		public StringID festaSide01 { get; private set; }

		public StringID festaSide02 { get; private set; }

		public StringID festaSide03 { get; private set; }

		public int musicClearPoint { get; private set; }

		public int rallyPoint1st { get; private set; }

		public int rallyPoint2nd { get; private set; }

		public int rallyPoint3rd { get; private set; }

		public int bonusPoint2p { get; private set; }

		public int daliyBonus { get; private set; }

		public int rewardBorder { get; private set; }

		public RewardItemType rewardType { get; private set; }

		public int rewardId { get; private set; }

		public StringID openEventId { get; private set; }

		public StringID resultEventId { get; private set; }

		public string themeInfoFile { get; private set; }

		public string rewardInfoFile { get; private set; }

		public StringID netOpenName { get; private set; }

		public StringID releaseTagName { get; private set; }

		public string finalResultFile { get; private set; }

		public string rightFile { get; private set; }

		public int priority { get; private set; }

		public string dataName { get; private set; }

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

		public void Init(Manager.MaiStudio.Serialize.FestaData sz)
		{
			name = (StringID)sz.name;
			collaboration = sz.collaboration;
			seasonNum = sz.seasonNum;
			festaTitle = sz.festaTitle;
			festaSide01 = (StringID)sz.festaSide01;
			festaSide02 = (StringID)sz.festaSide02;
			festaSide03 = (StringID)sz.festaSide03;
			musicClearPoint = sz.musicClearPoint;
			rallyPoint1st = sz.rallyPoint1st;
			rallyPoint2nd = sz.rallyPoint2nd;
			rallyPoint3rd = sz.rallyPoint3rd;
			bonusPoint2p = sz.bonusPoint2p;
			daliyBonus = sz.daliyBonus;
			rewardBorder = sz.rewardBorder;
			rewardType = sz.rewardType;
			rewardId = sz.rewardId;
			openEventId = (StringID)sz.openEventId;
			resultEventId = (StringID)sz.resultEventId;
			themeInfoFile = sz.themeInfoFile;
			rewardInfoFile = sz.rewardInfoFile;
			netOpenName = (StringID)sz.netOpenName;
			releaseTagName = (StringID)sz.releaseTagName;
			finalResultFile = sz.finalResultFile;
			rightFile = sz.rightFile;
			priority = sz.priority;
			dataName = sz.dataName;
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
