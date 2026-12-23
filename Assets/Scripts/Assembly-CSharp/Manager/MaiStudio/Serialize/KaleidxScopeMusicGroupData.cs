using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class KaleidxScopeMusicGroupData : SerializeBase, ISerialize
	{
		public StringID name;

		public StringsCollection musicIds;

		public string dataName;

		public KaleidxScopeMusicGroupData()
		{
			name = new StringID();
			musicIds = new StringsCollection();
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.KaleidxScopeMusicGroupData(KaleidxScopeMusicGroupData sz)
		{
			Manager.MaiStudio.KaleidxScopeMusicGroupData kaleidxScopeMusicGroupData = new Manager.MaiStudio.KaleidxScopeMusicGroupData();
			kaleidxScopeMusicGroupData.Init(sz);
			return kaleidxScopeMusicGroupData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			musicIds.AddPath(parentPath);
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
