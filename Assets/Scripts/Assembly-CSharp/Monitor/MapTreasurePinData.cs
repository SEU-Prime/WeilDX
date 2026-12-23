using Manager.MaiStudio;

namespace Monitor
{
	public class MapTreasurePinData
	{
		public int Distance { get; private set; }

		public MapTreasureFlag Flag { get; private set; }

		public StringID TreasureId { get; private set; }

		public MapTreasurePinData()
		{
			Distance = 0;
			Flag = MapTreasureFlag.None;
			TreasureId = new StringID();
		}

		public void SetData(int distance, MapTreasureFlag flag, StringID treasureID)
		{
			Distance = distance;
			Flag = flag;
			TreasureId = treasureID;
		}
	}
}
