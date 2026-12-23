using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class KaleidxScopeKeyData : SerializeBase, ISerialize
	{
		public StringID name;

		public StringID gateName;

		public StringID eventName;

		public StringID releaseTagName;

		public StringID netOpenName;

		public int priority;

		public string dataName;

		public KaleidxScopeKeyData()
		{
			name = new StringID();
			gateName = new StringID();
			eventName = new StringID();
			releaseTagName = new StringID();
			netOpenName = new StringID();
			priority = 0;
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.KaleidxScopeKeyData(KaleidxScopeKeyData sz)
		{
			Manager.MaiStudio.KaleidxScopeKeyData kaleidxScopeKeyData = new Manager.MaiStudio.KaleidxScopeKeyData();
			kaleidxScopeKeyData.Init(sz);
			return kaleidxScopeKeyData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			gateName.AddPath(parentPath);
			eventName.AddPath(parentPath);
			releaseTagName.AddPath(parentPath);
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
