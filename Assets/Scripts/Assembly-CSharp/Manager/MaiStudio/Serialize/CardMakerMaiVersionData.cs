using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class CardMakerMaiVersionData : SerializeBase, ISerialize
	{
		public StringID name;

		public int majorVersion;

		public int minorVersion;

		public int releaseVersion;

		public string dataName;

		public CardMakerMaiVersionData()
		{
			name = new StringID();
			majorVersion = 0;
			minorVersion = 0;
			releaseVersion = 0;
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.CardMakerMaiVersionData(CardMakerMaiVersionData sz)
		{
			Manager.MaiStudio.CardMakerMaiVersionData cardMakerMaiVersionData = new Manager.MaiStudio.CardMakerMaiVersionData();
			cardMakerMaiVersionData.Init(sz);
			return cardMakerMaiVersionData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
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
