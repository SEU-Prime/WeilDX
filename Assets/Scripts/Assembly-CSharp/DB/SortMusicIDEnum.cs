namespace DB
{
	public static class SortMusicIDEnum
	{
		private static readonly SortMusicTableRecord[] records = new SortMusicTableRecord[9]
		{
			new SortMusicTableRecord(0, "ID", "按推荐度排序", "", "按对应种类的推荐度排序", "", "UI_MSS_Sortimage_01_01"),
			new SortMusicTableRecord(1, "Name", "按乐曲名排序", "", "按日语→英语→数字→符号的顺序排序", "", "UI_MSS_Sortimage_01_06"),
			new SortMusicTableRecord(2, "Level", "按等级排序", "", "按等级从低到高排序", "", "UI_MSS_Sortimage_01_04"),
			new SortMusicTableRecord(3, "Release", "按添加日期排序", "", "按日语→英语→数字→符号的顺序排序", "", "UI_MSS_Sortimage_01_09"),
			new SortMusicTableRecord(4, "BPM", "按BPM顺序", "", "BPMの低い順に並びます", "", "UI_MSS_Sortimage_01_08"),
			new SortMusicTableRecord(5, "Rank", "按评价排序", "", "按评价从低到高排序", "", "UI_MSS_Sortimage_01_02"),
			new SortMusicTableRecord(6, "ApFc", "按AP/FC图标排序", "", "按无→FC→GFC→AP→AP+的顺序排序", "", "UI_MSS_Sortimage_01_05"),
			new SortMusicTableRecord(7, "Sync", "按同步率排序", "", "按无→多种游戏成绩→99%→100%的顺序排序", "", "UI_MSS_Sortimage_01_03"),
			new SortMusicTableRecord(8, "DxScore", "按DX分数顺序", "", "星の数が少ない順で並びます", "", "UI_MSS_Sortimage_01_07")
		};

		public static bool IsActive(this SortMusicID self)
		{
			if (self >= SortMusicID.ID && self < SortMusicID.End)
			{
				return self != SortMusicID.ID;
			}
			return false;
		}

		public static bool IsValid(this SortMusicID self)
		{
			if (self >= SortMusicID.ID)
			{
				return self < SortMusicID.End;
			}
			return false;
		}

		public static void Clamp(this SortMusicID self)
		{
			if (self < SortMusicID.ID)
			{
				self = SortMusicID.ID;
			}
			else if ((int)self >= GetEnd())
			{
				self = (SortMusicID)GetEnd();
			}
		}

		public static int GetEnd(this SortMusicID self)
		{
			return GetEnd();
		}

		public static SortMusicID FindID(string enumName)
		{
			for (SortMusicID sortMusicID = SortMusicID.ID; sortMusicID < SortMusicID.End; sortMusicID++)
			{
				if (sortMusicID.GetEnumName() == enumName)
				{
					return sortMusicID;
				}
			}
			return SortMusicID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this SortMusicID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this SortMusicID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this SortMusicID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this SortMusicID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this SortMusicID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this SortMusicID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}

		public static string GetFilePath(this SortMusicID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FilePath;
			}
			return "";
		}
	}
}
