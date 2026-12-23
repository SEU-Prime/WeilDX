using System;

namespace Manager.MaiStudio.Serialize
{
	[Serializable]
	public class MapTreasureData : SerializeBase, ISerialize
	{
		public StringID name;

		public MapTreasureType TreasureType;

		public StringID CharacterId;

		public StringID MusicId;

		public int Numeric;

		public StringID NamePlate;

		public StringID Frame;

		public StringID Title;

		public StringID Icon;

		public StringID Challenge;

		public StringID Present;

		public StringID Gate;

		public StringID Key;

		public string dataName;

		public MapTreasureData()
		{
			name = new StringID();
			TreasureType = (MapTreasureType)0;
			CharacterId = new StringID();
			MusicId = new StringID();
			Numeric = 0;
			NamePlate = new StringID();
			Frame = new StringID();
			Title = new StringID();
			Icon = new StringID();
			Challenge = new StringID();
			Present = new StringID();
			Gate = new StringID();
			Key = new StringID();
			dataName = "";
		}

		public static explicit operator Manager.MaiStudio.MapTreasureData(MapTreasureData sz)
		{
			Manager.MaiStudio.MapTreasureData mapTreasureData = new Manager.MaiStudio.MapTreasureData();
			mapTreasureData.Init(sz);
			return mapTreasureData;
		}

		public override void AddPath(string parentPath)
		{
			name.AddPath(parentPath);
			CharacterId.AddPath(parentPath);
			MusicId.AddPath(parentPath);
			NamePlate.AddPath(parentPath);
			Frame.AddPath(parentPath);
			Title.AddPath(parentPath);
			Icon.AddPath(parentPath);
			Challenge.AddPath(parentPath);
			Present.AddPath(parentPath);
			Gate.AddPath(parentPath);
			Key.AddPath(parentPath);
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
