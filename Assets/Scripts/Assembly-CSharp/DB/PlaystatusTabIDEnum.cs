namespace DB
{
	public static class PlaystatusTabIDEnum
	{
		private static readonly PlaystatusTabTableRecord[] records = new PlaystatusTabTableRecord[6]
		{
			new PlaystatusTabTableRecord(0, "ClearNum", "通关的曲数", "", "", "", "UI_MSS_SortStatusimag_01_01"),
			new PlaystatusTabTableRecord(1, "Average", "平均达成率", "", "", "", "UI_MSS_SortStatusimag_01_02"),
			new PlaystatusTabTableRecord(2, "ClearRank", "通关评价", "", "", "", "UI_MSS_SortStatusimag_01_03"),
			new PlaystatusTabTableRecord(3, "FcAp", "FC / AP", "", "", "", "UI_MSS_SortStatusimag_01_04"),
			new PlaystatusTabTableRecord(4, "Sync", "同步", "", "", "", "UI_MSS_SortStatusimag_01_05"),
			new PlaystatusTabTableRecord(5, "DxScore", "DX分数", "", "", "", "UI_MSS_SortStatusimag_01_06")
		};

		public static bool IsActive(this PlaystatusTabID self)
		{
			if (self >= PlaystatusTabID.ClearNum && self < PlaystatusTabID.End)
			{
				return self != PlaystatusTabID.ClearNum;
			}
			return false;
		}

		public static bool IsValid(this PlaystatusTabID self)
		{
			if (self >= PlaystatusTabID.ClearNum)
			{
				return self < PlaystatusTabID.End;
			}
			return false;
		}

		public static void Clamp(this PlaystatusTabID self)
		{
			if (self < PlaystatusTabID.ClearNum)
			{
				self = PlaystatusTabID.ClearNum;
			}
			else if ((int)self >= GetEnd())
			{
				self = (PlaystatusTabID)GetEnd();
			}
		}

		public static int GetEnd(this PlaystatusTabID self)
		{
			return GetEnd();
		}

		public static PlaystatusTabID FindID(string enumName)
		{
			for (PlaystatusTabID playstatusTabID = PlaystatusTabID.ClearNum; playstatusTabID < PlaystatusTabID.End; playstatusTabID++)
			{
				if (playstatusTabID.GetEnumName() == enumName)
				{
					return playstatusTabID;
				}
			}
			return PlaystatusTabID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this PlaystatusTabID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this PlaystatusTabID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this PlaystatusTabID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this PlaystatusTabID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this PlaystatusTabID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this PlaystatusTabID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}

		public static string GetFilePath(this PlaystatusTabID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FilePath;
			}
			return "";
		}
	}
}
