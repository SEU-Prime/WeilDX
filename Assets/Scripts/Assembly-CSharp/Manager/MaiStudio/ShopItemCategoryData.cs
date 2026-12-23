using Manager.MaiStudio.Serialize;

namespace Manager.MaiStudio
{
	public class ShopItemCategoryData : AccessorBase
	{
		public StringID name { get; private set; }

		public string genreName { get; private set; }

		public string genreNameTwoLine { get; private set; }

		public Color24 color { get; private set; }

		public string fileName { get; private set; }

		public int priority { get; private set; }

		public string dataName { get; private set; }

		public ShopItemCategoryData()
		{
			name = new StringID();
			genreName = "";
			genreNameTwoLine = "";
			color = new Color24();
			fileName = "";
			priority = 0;
			dataName = "";
		}

		public void Init(Manager.MaiStudio.Serialize.ShopItemCategoryData sz)
		{
			name = (StringID)sz.name;
			genreName = sz.genreName;
			genreNameTwoLine = sz.genreNameTwoLine;
			color = (Color24)sz.color;
			fileName = sz.fileName;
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
