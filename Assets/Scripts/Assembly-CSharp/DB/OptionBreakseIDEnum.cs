namespace DB
{
	public static class OptionBreakseIDEnum
	{
		private static readonly OptionBreakseTableRecord[] records = new OptionBreakseTableRecord[31]
		{
			new OptionBreakseTableRecord(0, "Se1", "默认", "", "", "", "SE_GAME_BREAK_01_000001", "SE_GAME_BREAK_02_000001", 1, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(1, "Se2", "犬", "", "", "", "SE_GAME_BREAK_01_000002", "SE_GAME_BREAK_02_000002", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(2, "Se4", "刀", "", "", "", "SE_GAME_BREAK_01_000004", "SE_GAME_BREAK_02_000004", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(3, "Se10", "铃鼓", "", "", "", "SE_GAME_BREAK_01_000010", "SE_GAME_BREAK_02_000010", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(4, "Se12", "歌舞伎", "", "", "", "SE_GAME_BREAK_01_000012", "SE_GAME_BREAK_02_000012", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(5, "Se32", "空手道", "", "", "", "SE_GAME_BREAK_01_000032", "SE_GAME_BREAK_02_000032", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(6, "Se17", "中二节奏", "", "", "", "SE_GAME_BREAK_01_000017", "SE_GAME_BREAK_02_000017", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(7, "Se18", "音击", "", "", "", "SE_GAME_BREAK_01_000018", "SE_GAME_BREAK_02_000018", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(8, "Se26", "でらっくま", "", "", "", "SE_GAME_BREAK_01_000026", "SE_GAME_BREAK_02_000026", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(9, "Se9", "はっぴー", "", "", "", "SE_GAME_BREAK_01_000009", "SE_GAME_BREAK_02_000009", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(10, "Se8", "MI・TSU・YO・SHI", "", "", "", "SE_GAME_BREAK_01_000008", "SE_GAME_BREAK_02_000008", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(11, "Se38", "maimai Ver.1.0", "", "", "", "SE_GAME_BREAK_01_000038", "SE_GAME_BREAK_02_000038", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(12, "Se39", "洗衣祭2014 第1天", "", "", "", "SE_GAME_BREAK_01_000039", "SE_GAME_BREAK_02_000039", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(13, "Se40", "洗衣祭2014 第2天", "", "", "", "SE_GAME_BREAK_01_000040", "SE_GAME_BREAK_02_000040", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(14, "Se13", "SEGA", "", "", "", "SE_GAME_BREAK_01_000013", "SE_GAME_BREAK_02_000013", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(15, "Se41", "SEGA SATURN", "", "", "", "SE_GAME_BREAK_01_000041", "SE_GAME_BREAK_02_000041", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(16, "Se11", "DARTSLIVE", "", "", "", "SE_GAME_BREAK_01_000011", "SE_GAME_BREAK_02_000011", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(17, "Se15", "DIVA  音效A", "", "", "", "SE_GAME_BREAK_01_000015", "SE_GAME_BREAK_02_000015", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(18, "Se42", "DIVA  音效B", "", "", "", "SE_GAME_BREAK_01_000042", "SE_GAME_BREAK_02_000042", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(19, "Se5", "SONIC(RING)", "", "", "", "SE_GAME_BREAK_01_000005", "SE_GAME_BREAK_02_000005", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(20, "Se6", "SONIC（EMERALD）", "", "", "", "SE_GAME_BREAK_01_000006", "SE_GAME_BREAK_02_000006", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(21, "Se7", "PSO SOUND", "", "", "", "SE_GAME_BREAK_01_000007", "SE_GAME_BREAK_02_000007", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(22, "Se14", "PUYOPUYO", "", "", "", "SE_GAME_BREAK_01_000014", "SE_GAME_BREAK_02_000014", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(23, "Se43", "SAMBA DE AMIGO", "", "", "", "SE_GAME_BREAK_01_000043", "SE_GAME_BREAK_02_000043", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(24, "Se44", "VIRTUAL-ON", "", "", "", "SE_GAME_BREAK_01_000044", "SE_GAME_BREAK_02_000044", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(25, "Se45", "Virtua Fighter", "", "", "", "SE_GAME_BREAK_01_000045", "SE_GAME_BREAK_02_000045", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(26, "Se46", "JACKY", "", "", "", "SE_GAME_BREAK_01_000046", "SE_GAME_BREAK_02_000046", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(27, "Se47", "An×An", "", "", "", "SE_GAME_BREAK_01_000047", "SE_GAME_BREAK_02_000047", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(28, "Se48", "Rub Rabbits", "", "", "", "SE_GAME_BREAK_01_000048", "SE_GAME_BREAK_02_000048", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(29, "Se49", "CODE OF JOKER", "", "", "", "SE_GAME_BREAK_01_000049", "SE_GAME_BREAK_02_000049", 0, "UI_OPT_E_24_01"),
			new OptionBreakseTableRecord(30, "S50", "H×T 奖牌", "", "", "", "SE_GAME_BREAK_01_000050", "SE_GAME_BREAK_02_000050", 0, "UI_OPT_E_24_01")
		};

		public static bool IsActive(this OptionBreakseID self)
		{
			if (self >= OptionBreakseID.Se1 && self < OptionBreakseID.End)
			{
				return self != OptionBreakseID.Se1;
			}
			return false;
		}

		public static bool IsValid(this OptionBreakseID self)
		{
			if (self >= OptionBreakseID.Se1)
			{
				return self < OptionBreakseID.End;
			}
			return false;
		}

		public static void Clamp(this OptionBreakseID self)
		{
			if (self < OptionBreakseID.Se1)
			{
				self = OptionBreakseID.Se1;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionBreakseID)GetEnd();
			}
		}

		public static int GetEnd(this OptionBreakseID self)
		{
			return GetEnd();
		}

		public static OptionBreakseID FindID(string enumName)
		{
			for (OptionBreakseID optionBreakseID = OptionBreakseID.Se1; optionBreakseID < OptionBreakseID.End; optionBreakseID++)
			{
				if (optionBreakseID.GetEnumName() == enumName)
				{
					return optionBreakseID;
				}
			}
			return OptionBreakseID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionBreakseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionBreakseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this OptionBreakseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionBreakseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionBreakseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionBreakseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}

		public static string GetSeGoodEnum(this OptionBreakseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].SeGoodEnum;
			}
			return "";
		}

		public static string GetSeBadEnum(this OptionBreakseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].SeBadEnum;
			}
			return "";
		}

		public static bool IsDefault(this OptionBreakseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].isDefault;
			}
			return false;
		}

		public static string GetFilePath(this OptionBreakseID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FilePath;
			}
			return "";
		}
	}
}
