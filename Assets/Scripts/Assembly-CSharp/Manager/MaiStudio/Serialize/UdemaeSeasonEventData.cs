using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class UdemaeSeasonEventData : SerializeBase, ISerialize
	{
		public StringID name;

		public int seasonNo;

		public StringID openEventId;

		public StringID resultEventId;

		public StringID netOpenName;

		public string dataName;

		public UdemaeSeasonEventData()
		{
			name = new StringID();
			seasonNo = 0;
			openEventId = new StringID();
			resultEventId = new StringID();
			netOpenName = new StringID();
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.UdemaeSeasonEventData(UdemaeSeasonEventData sz)
		{
			Manager.MaiStudio.UdemaeSeasonEventData udemaeSeasonEventData = new Manager.MaiStudio.UdemaeSeasonEventData();
			udemaeSeasonEventData.Init(sz);
			return udemaeSeasonEventData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			openEventId.AddPath(parentPath);
			resultEventId.AddPath(parentPath);
			netOpenName.AddPath(parentPath);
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
