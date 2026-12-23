namespace DB
{
	public static class OptionOutframedisplayIDEnum
	{
		private static readonly OptionOutframedisplayTableRecord[] records = new OptionOutframedisplayTableRecord[8]
		{
			new OptionOutframedisplayTableRecord(0, "OFF", "关", "", "", "", "UI_OPT_F_34_01", 0),
			new OptionOutframedisplayTableRecord(1, "AchievementPlus", "达成率（+型）", "", "", "", "UI_OPT_F_34_02", 1),
			new OptionOutframedisplayTableRecord(2, "AchievementMinus1", "达成率（-型1）", "", "", "", "UI_OPT_F_34_03", 0),
			new OptionOutframedisplayTableRecord(3, "AchievementMinus2", "达成率（-型2）", "", "", "", "UI_OPT_F_34_04", 0),
			new OptionOutframedisplayTableRecord(4, "DxScorePlus", "DX分数（+型）", "", "", "", "UI_OPT_F_34_05", 0),
			new OptionOutframedisplayTableRecord(5, "DxScoreMinus", "DX分数（-型）", "", "", "", "UI_OPT_F_34_06", 0),
			new OptionOutframedisplayTableRecord(6, "FastLate", "快/慢", "", "", "", "UI_OPT_F_34_07", 0),
			new OptionOutframedisplayTableRecord(7, "Judge", "判定细节", "", "", "", "UI_OPT_F_34_08", 0)
		};

		public static bool IsActive(this OptionOutframedisplayID self)
		{
			if (self >= OptionOutframedisplayID.OFF && self < OptionOutframedisplayID.End)
			{
				return self != OptionOutframedisplayID.OFF;
			}
			return false;
		}

		public static bool IsValid(this OptionOutframedisplayID self)
		{
			if (self >= OptionOutframedisplayID.OFF)
			{
				return self < OptionOutframedisplayID.End;
			}
			return false;
		}

		public static void Clamp(this OptionOutframedisplayID self)
		{
			if (self < OptionOutframedisplayID.OFF)
			{
				self = OptionOutframedisplayID.OFF;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionOutframedisplayID)GetEnd();
			}
		}

		public static int GetEnd(this OptionOutframedisplayID self)
		{
			return GetEnd();
		}

		public static OptionOutframedisplayID FindID(string enumName)
		{
			for (OptionOutframedisplayID optionOutframedisplayID = OptionOutframedisplayID.OFF; optionOutframedisplayID < OptionOutframedisplayID.End; optionOutframedisplayID++)
			{
				if (optionOutframedisplayID.GetEnumName() == enumName)
				{
					return optionOutframedisplayID;
				}
			}
			return OptionOutframedisplayID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionOutframedisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionOutframedisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this OptionOutframedisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionOutframedisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionOutframedisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionOutframedisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}

		public static string GetFilePath(this OptionOutframedisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FilePath;
			}
			return "";
		}

		public static bool IsDefault(this OptionOutframedisplayID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].isDefault;
			}
			return false;
		}
	}
}
