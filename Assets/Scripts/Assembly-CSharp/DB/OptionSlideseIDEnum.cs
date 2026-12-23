namespace DB
{
	public static class OptionSlideseIDEnum
	{
		private static readonly OptionSlideseTableRecord[] records = new OptionSlideseTableRecord[31]
		{
			new OptionSlideseTableRecord(0, "Se1", "默认", "", "", "", "SE_GAME_SLIDE_000001", 1, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(1, "Se2", "犬", "", "", "", "SE_GAME_SLIDE_000002", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(2, "Se4", "刀", "", "", "", "SE_GAME_SLIDE_000004", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(3, "Se10", "铃鼓", "", "", "", "SE_GAME_SLIDE_000010", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(4, "Se12", "歌舞伎", "", "", "", "SE_GAME_SLIDE_000012", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(5, "Se32", "空手道", "", "", "", "SE_GAME_SLIDE_000032", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(6, "Se17", "中二节奏", "", "", "", "SE_GAME_SLIDE_000017", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(7, "Se18", "音击", "", "", "", "SE_GAME_SLIDE_000018", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(8, "Se26", "でらっくま", "", "", "", "SE_GAME_SLIDE_000026", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(9, "Se9", "はっぴー", "", "", "", "SE_GAME_SLIDE_000009", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(10, "Se8", "MI・TSU・YO・SHI", "", "", "", "SE_GAME_SLIDE_000008", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(11, "Se38", "maimai Ver.1.0", "", "", "", "SE_GAME_SLIDE_000038", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(12, "Se39", "洗衣祭2014 第1天", "", "", "", "SE_GAME_SLIDE_000039", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(13, "Se40", "洗衣祭2014 第2天", "", "", "", "SE_GAME_SLIDE_000040", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(14, "Se13", "SEGA", "", "", "", "SE_GAME_SLIDE_000013", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(15, "Se41", "SEGA SATURN", "", "", "", "SE_GAME_SLIDE_000041", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(16, "Se11", "DARTSLIVE", "", "", "", "SE_GAME_SLIDE_000011", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(17, "Se15", "DIVA  音效A", "", "", "", "SE_GAME_SLIDE_000015", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(18, "Se42", "DIVA  音效B", "", "", "", "SE_GAME_SLIDE_000042", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(19, "Se5", "SONIC(DASH)", "", "", "", "SE_GAME_SLIDE_000005", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(20, "Se6", "SONIC(GATE)", "", "", "", "SE_GAME_SLIDE_000006", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(21, "Se7", "PSO SOUND", "", "", "", "SE_GAME_SLIDE_000007", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(22, "Se14", "PUYOPUYO", "", "", "", "SE_GAME_SLIDE_000014", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(23, "Se43", "SAMBA DE AMIGO", "", "", "", "SE_GAME_SLIDE_000043", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(24, "Se44", "VIRTUAL-ON", "", "", "", "SE_GAME_SLIDE_000044", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(25, "Se45", "Virtua Fighter", "", "", "", "SE_GAME_SLIDE_000045", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(26, "Se46", "JACKY", "", "", "", "SE_GAME_SLIDE_000046", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(27, "Se47", "An×An", "", "", "", "SE_GAME_SLIDE_000047", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(28, "Se48", "Rub Rabbits", "", "", "", "SE_GAME_SLIDE_000048", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(29, "Se49", "CODE OF JOKER", "", "", "", "SE_GAME_SLIDE_000049", 0, "UI_OPT_E_24_01"),
			new OptionSlideseTableRecord(30, "Se50", "H×T 声呐", "", "", "", "SE_GAME_SLIDE_000050", 0, "UI_OPT_E_24_01")
		};

		public static bool IsActive(this OptionSlideseID self)
		{
			if (self >= OptionSlideseID.Se1 && self < OptionSlideseID.End)
			{
				return self != OptionSlideseID.Se1;
			}
			return false;
		}

		public static bool IsValid(this OptionSlideseID self)
		{
			if (self >= OptionSlideseID.Se1)
			{
				return self < OptionSlideseID.End;
			}
			return false;
		}

		public static void Clamp(this OptionSlideseID self)
		{
			if (self < OptionSlideseID.Se1)
			{
				self = OptionSlideseID.Se1;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionSlideseID)GetEnd();
			}
		}

		public static int GetEnd(this OptionSlideseID self)
		{
			return GetEnd();
		}

		public static OptionSlideseID FindID(string enumName)
		{
			for (OptionSlideseID optionSlideseID = OptionSlideseID.Se1; optionSlideseID < OptionSlideseID.End; optionSlideseID++)
			{
				if (optionSlideseID.GetEnumName() == enumName)
				{
					return optionSlideseID;
				}
			}
			return OptionSlideseID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}

		public static string GetSeEnum(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].SeEnum;
			}
			return "";
		}

		public static bool IsDefault(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].isDefault;
			}
			return false;
		}

		public static string GetFilePath(this OptionSlideseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FilePath;
			}
			return "";
		}
	}
}
