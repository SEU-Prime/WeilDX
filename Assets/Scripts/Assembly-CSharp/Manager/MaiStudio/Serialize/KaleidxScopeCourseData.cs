using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class KaleidxScopeCourseData : SerializeBase, ISerialize
	{
		public StringID name;

		public StringID gateName;

		public StringID keyName;

		public StringID musicGroup01Name;

		public StringID musicGroup02Name;

		public StringID musicGroup03Name;

		public StringID getMusicName;

		public string clearMessage;

		public StringID iconName;

		public StringID eventName;

		public StringID netOpenName;

		public int priority;

		public string dataName;

		public KaleidxScopeCourseData()
		{
			name = new StringID();
			gateName = new StringID();
			keyName = new StringID();
			musicGroup01Name = new StringID();
			musicGroup02Name = new StringID();
			musicGroup03Name = new StringID();
			getMusicName = new StringID();
			clearMessage = "";
			iconName = new StringID();
			eventName = new StringID();
			netOpenName = new StringID();
			priority = 0;
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.KaleidxScopeCourseData(KaleidxScopeCourseData sz)
		{
			Manager.MaiStudio.KaleidxScopeCourseData kaleidxScopeCourseData = new Manager.MaiStudio.KaleidxScopeCourseData();
			kaleidxScopeCourseData.Init(sz);
			return kaleidxScopeCourseData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			gateName.AddPath(parentPath);
			keyName.AddPath(parentPath);
			musicGroup01Name.AddPath(parentPath);
			musicGroup02Name.AddPath(parentPath);
			musicGroup03Name.AddPath(parentPath);
			getMusicName.AddPath(parentPath);
			iconName.AddPath(parentPath);
			eventName.AddPath(parentPath);
			netOpenName.AddPath(parentPath);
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
