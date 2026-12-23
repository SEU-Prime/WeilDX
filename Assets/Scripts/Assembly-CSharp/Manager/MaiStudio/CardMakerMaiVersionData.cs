using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class CardMakerMaiVersionData : AccessorBase
	{
		public StringID name { get; private set; }

		public int majorVersion { get; private set; }

		public int minorVersion { get; private set; }

		public int releaseVersion { get; private set; }

		public string dataName { get; private set; }

		public CardMakerMaiVersionData()
		{
			name = new StringID();
			majorVersion = 0;
			minorVersion = 0;
			releaseVersion = 0;
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.CardMakerMaiVersionData sz)
		{
			name = (StringID)sz.name;
			majorVersion = sz.majorVersion;
			minorVersion = sz.minorVersion;
			releaseVersion = sz.releaseVersion;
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
