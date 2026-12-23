namespace DB
{
	public static class OptionTapSuccessSeIDEnum
	{
		private static readonly OptionTapSuccessSeTableRecord[] records = new OptionTapSuccessSeTableRecord[8]
		{
			new OptionTapSuccessSeTableRecord(0, "Se1", "默认", "", "", "", "SE_GAME_CRITICAL_PERFECT", "SE_GAME_PERFECT", "SE_GAME_GREAT", "SE_GAME_GOOD", 1, "UI_OPT_E_24_01"),
			new OptionTapSuccessSeTableRecord(1, "Se2", "拍手", "", "", "", "SE_GAME_CRITICAL_PERFECT_000002", "SE_GAME_CRITICAL_PERFECT_000002", "SE_GAME_GREAT_000002", "SE_GAME_GOOD_000002", 0, "UI_OPT_E_24_01"),
			new OptionTapSuccessSeTableRecord(2, "Se3", "雨水", "", "", "", "SE_GAME_CRITICAL_PERFECT_000003", "SE_GAME_CRITICAL_PERFECT_000003", "SE_GAME_GREAT_000003", "SE_GAME_GOOD_000003", 0, "UI_OPT_E_24_01"),
			new OptionTapSuccessSeTableRecord(3, "Se4", "木块", "", "", "", "SE_GAME_CRITICAL_PERFECT_000004", "SE_GAME_CRITICAL_PERFECT_000004", "SE_GAME_GREAT_000004", "SE_GAME_GOOD_000004", 0, "UI_OPT_E_24_01"),
			new OptionTapSuccessSeTableRecord(4, "Se5", "铃铛", "", "", "", "SE_GAME_CRITICAL_PERFECT_000005", "SE_GAME_CRITICAL_PERFECT_000005", "SE_GAME_GREAT_000005", "SE_GAME_GOOD_000005", 0, "UI_OPT_E_24_01"),
			new OptionTapSuccessSeTableRecord(5, "Se6", "低鼓&镲片", "", "", "", "SE_GAME_CRITICAL_PERFECT_000006", "SE_GAME_CRITICAL_PERFECT_000006", "SE_GAME_GREAT_000006", "SE_GAME_GOOD_000006", 0, "UI_OPT_E_24_01"),
			new OptionTapSuccessSeTableRecord(6, "Se7", "中二节奏", "", "", "", "SE_GAME_CRITICAL_PERFECT_000007", "SE_GAME_CRITICAL_PERFECT_000007", "SE_GAME_GREAT_000007", "SE_GAME_GOOD_000007", 0, "UI_OPT_E_24_01"),
			new OptionTapSuccessSeTableRecord(7, "Se8", "音击", "", "", "", "SE_GAME_CRITICAL_PERFECT_000008", "SE_GAME_CRITICAL_PERFECT_000008", "SE_GAME_GREAT_000008", "SE_GAME_GOOD_000008", 0, "UI_OPT_E_24_01")
		};

		public static bool IsActive(this OptionTapSuccessSeID self)
		{
			if (self >= OptionTapSuccessSeID.Se1 && self < OptionTapSuccessSeID.End)
			{
				return self != OptionTapSuccessSeID.Se1;
			}
			return false;
		}

		public static bool IsValid(this OptionTapSuccessSeID self)
		{
			if (self >= OptionTapSuccessSeID.Se1)
			{
				return self < OptionTapSuccessSeID.End;
			}
			return false;
		}

		public static void Clamp(this OptionTapSuccessSeID self)
		{
			if (self < OptionTapSuccessSeID.Se1)
			{
				self = OptionTapSuccessSeID.Se1;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionTapSuccessSeID)GetEnd();
			}
		}

		public static int GetEnd(this OptionTapSuccessSeID self)
		{
			return GetEnd();
		}

		public static OptionTapSuccessSeID FindID(string enumName)
		{
			for (OptionTapSuccessSeID optionTapSuccessSeID = OptionTapSuccessSeID.Se1; optionTapSuccessSeID < OptionTapSuccessSeID.End; optionTapSuccessSeID++)
			{
				if (optionTapSuccessSeID.GetEnumName() == enumName)
				{
					return optionTapSuccessSeID;
				}
			}
			return OptionTapSuccessSeID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionTapSuccessSeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionTapSuccessSeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this OptionTapSuccessSeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionTapSuccessSeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionTapSuccessSeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionTapSuccessSeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}

		public static string GetSeEnumCritical(this OptionTapSuccessSeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].SeEnumCritical;
			}
			return "";
		}

		public static string GetSeEnumPerfect(this OptionTapSuccessSeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].SeEnumPerfect;
			}
			return "";
		}

		public static string GetSeEnumGreat(this OptionTapSuccessSeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].SeEnumGreat;
			}
			return "";
		}

		public static string GetSeEnumGood(this OptionTapSuccessSeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].SeEnumGood;
			}
			return "";
		}

		public static bool IsDefault(this OptionTapSuccessSeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].isDefault;
			}
			return false;
		}

		public static string GetFilePath(this OptionTapSuccessSeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FilePath;
			}
			return "";
		}
	}
}
