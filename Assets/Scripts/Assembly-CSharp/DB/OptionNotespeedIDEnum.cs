namespace DB
{
	public static class OptionNotespeedIDEnum
	{
		private static readonly OptionNotespeedTableRecord[] records = new OptionNotespeedTableRecord[38]
		{
			new OptionNotespeedTableRecord(0, "Speed1_0", 200f, "1.00", "1.00", "比标准速度慢", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(1, "Speed_1_25", 225f, "1.25", "1.25", "比标准速度慢", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(2, "Speed1_5", 250f, "1.50", "1.50", "比标准速度慢", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(3, "Speed_1_75", 275f, "1.75", "1.75", "比标准速度慢", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(4, "Speed2_0", 300f, "2.00", "2.00", "推荐给选择BASIC的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(5, "Speed_2_25", 325f, "2.25", "2.25", "推荐给选择BASIC的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(6, "Speed2_5", 350f, "2.50", "2.50", "推荐给选择BASIC的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(7, "Speed_2_75", 375f, "2.75", "2.75", "推荐给选择BASIC的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(8, "Speed3_0", 400f, "3.00", "3.00", "推荐给选择ADVANCED的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(9, "Speed_3_25", 425f, "3.25", "3.25", "推荐给选择ADVANCED的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(10, "Speed3_5", 450f, "3.50", "3.50", "推荐给选择ADVANCED的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(11, "Speed_3_75", 475f, "3.75", "3.75", "推荐给选择ADVANCED的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(12, "Speed4_0", 500f, "4.00", "4.00", "推荐给选择ADVANCED的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(13, "Speed_4_25", 525f, "4.25", "4.25", "推荐给选择ADVANCED的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(14, "Speed4_5", 550f, "4.50", "4.50", "推荐给选择EXPERT的玩家", "", "UI_OPT_A_01_01", 1),
			new OptionNotespeedTableRecord(15, "Speed_4_75", 575f, "4.75", "4.75", "推荐给选择EXPERT的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(16, "Speed5_0", 600f, "5.00", "5.00", "推荐给选择EXPERT的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(17, "Speed_5_25", 625f, "5.25", "5.25", "推荐给选择EXPERT的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(18, "Speed5_5", 650f, "5.50", "5.50", "推荐给选择EXPERT的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(19, "Speed_5_75", 675f, "5.75", "5.75", "推荐给选择EXPERT的玩家", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(20, "Speed6_0", 700f, "6.00", "6.00", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(21, "Speed_6_25", 725f, "6.25", "6.25", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(22, "Speed6_5", 750f, "6.50", "6.50", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(23, "Speed_6_75", 775f, "6.75", "6.75", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(24, "Speed7_0", 800f, "7.00", "7.00", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(25, "Speed7_25", 825f, "7.25", "7.25", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(26, "Speed7_5", 850f, "7.50", "7.50", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(27, "Speed7_75", 875f, "7.75", "7.75", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(28, "Speed8_0", 900f, "8.00", "8.00", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(29, "Speed8_25", 925f, "8.25", "8.25", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(30, "Speed8_5", 950f, "8.50", "8.50", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(31, "Speed8_75", 975f, "8.75", "8.75", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(32, "Speed9_0", 1000f, "9.00", "9.00", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(33, "Speed9_25", 1025f, "9.25", "9.25", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(34, "Speed9_5", 1050f, "9.50", "9.50", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(35, "Speed9_75", 1075f, "9.75", "9.75", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(36, "Speed10_0", 1100f, "10.00", "10.00", "请按照喜好设定速度", "", "UI_OPT_A_01_01", 0),
			new OptionNotespeedTableRecord(37, "Speed_Sonic", 5000f, "索尼克", "SONIC", "注意！ 光环只会显示一瞬间", "", "UI_OPT_A_01_01", 0)
		};

		public static bool IsActive(this OptionNotespeedID self)
		{
			if (self >= OptionNotespeedID.Speed1_0 && self < OptionNotespeedID.End)
			{
				return self != OptionNotespeedID.Speed1_0;
			}
			return false;
		}

		public static bool IsValid(this OptionNotespeedID self)
		{
			if (self >= OptionNotespeedID.Speed1_0)
			{
				return self < OptionNotespeedID.End;
			}
			return false;
		}

		public static void Clamp(this OptionNotespeedID self)
		{
			if (self < OptionNotespeedID.Speed1_0)
			{
				self = OptionNotespeedID.Speed1_0;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionNotespeedID)GetEnd();
			}
		}

		public static int GetEnd(this OptionNotespeedID self)
		{
			return GetEnd();
		}

		public static OptionNotespeedID FindID(string enumName)
		{
			for (OptionNotespeedID optionNotespeedID = OptionNotespeedID.Speed1_0; optionNotespeedID < OptionNotespeedID.End; optionNotespeedID++)
			{
				if (optionNotespeedID.GetEnumName() == enumName)
				{
					return optionNotespeedID;
				}
			}
			return OptionNotespeedID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionNotespeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionNotespeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static float GetValue(this OptionNotespeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Value;
			}
			return 0f;
		}

		public static string GetName(this OptionNotespeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionNotespeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionNotespeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionNotespeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}

		public static string GetFilePath(this OptionNotespeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FilePath;
			}
			return "";
		}

		public static bool IsDefault(this OptionNotespeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].isDefault;
			}
			return false;
		}
	}
}
