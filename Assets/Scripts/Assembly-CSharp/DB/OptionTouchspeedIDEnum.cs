namespace DB
{
	public static class OptionTouchspeedIDEnum
	{
		private static readonly OptionTouchspeedTableRecord[] records = new OptionTouchspeedTableRecord[38]
		{
			new OptionTouchspeedTableRecord(0, "Speed1_0", 175f, "1.00 ", "1.00 ", "比标准速度慢", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(1, "Speed1_25", 183f, "1.25 ", "1.25 ", "比标准速度慢", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(2, "Speed1_5", 200f, "1.50 ", "1.50 ", "比标准速度慢", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(3, "Speed1_75", 212f, "1.75 ", "1.75 ", "比标准速度慢", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(4, "Speed2_0", 225f, "2.00 ", "2.00 ", "推荐给选择BASIC的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(5, "Speed2_25", 237f, "2.25 ", "2.25 ", "推荐给选择BASIC的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(6, "Speed2_5", 250f, "2.50 ", "2.50 ", "推荐给选择BASIC的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(7, "Speed2_75", 262f, "2.75 ", "2.75 ", "推荐给选择BASIC的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(8, "Speed3_0", 275f, "3.00 ", "3.00 ", "推荐给选择ADVANCED的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(9, "Speed3_25", 283f, "3.25 ", "3.25 ", "推荐给选择ADVANCED的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(10, "Speed3_5", 300f, "3.50 ", "3.50 ", "推荐给选择ADVANCED的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(11, "Speed3_75", 312f, "3.75 ", "3.75 ", "推荐给选择ADVANCED的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(12, "Speed4_0", 325f, "4.00 ", "4.00 ", "推荐给选择ADVANCED的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(13, "Speed4_25", 337f, "4.25 ", "4.25 ", "推荐给选择ADVANCED的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(14, "Speed4_5", 350f, "4.50 ", "4.50 ", "推荐给选择EXPERT的玩家", "", "UI_OPT_A_02_01", 1),
			new OptionTouchspeedTableRecord(15, "Speed4_75", 375f, "4.75 ", "4.75 ", "推荐给选择EXPERT的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(16, "Speed5_0", 400f, "5.00 ", "5.00 ", "推荐给选择EXPERT的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(17, "Speed5_25", 425f, "5.25 ", "5.25 ", "推荐给选择EXPERT的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(18, "Speed5_5", 450f, "5.50 ", "5.50 ", "推荐给选择EXPERT的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(19, "Speed5_75", 475f, "5.75 ", "5.75 ", "推荐给选择EXPERT的玩家", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(20, "Speed6_0", 500f, "6.00 ", "6.00 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(21, "Speed6_25", 525f, "6.25 ", "6.25 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(22, "Speed6_5", 550f, "6.50 ", "6.50 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(23, "Speed6_75", 575f, "6.75 ", "6.75 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(24, "Speed7_0", 600f, "7.00 ", "7.00 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(25, "Speed7_25", 625f, "7.25 ", "7.25 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(26, "Speed7_5", 650f, "7.50 ", "7.50 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(27, "Speed7_75", 675f, "7.75 ", "7.75 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(28, "Speed8_0", 700f, "8.00 ", "8.00 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(29, "Speed8_25", 725f, "8.25 ", "8.25 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(30, "Speed8_5", 750f, "8.50 ", "8.50 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(31, "Speed8_75", 775f, "8.75 ", "8.75 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(32, "Speed9_0", 800f, "9.00 ", "9.00 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(33, "Speed9_25", 825f, "9.25 ", "9.25 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(34, "Speed9_5", 850f, "9.50 ", "9.50 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(35, "Speed9_75", 875f, "9.75 ", "9.75 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(36, "Speed10_0", 900f, "10.00 ", "10.00 ", "请按照喜好设定速度", "", "UI_OPT_A_02_01", 0),
			new OptionTouchspeedTableRecord(37, "Speed_Sonic", 5000f, "索尼克", "SONIC", "注意！ 光环只会显示一瞬间", "", "UI_OPT_A_02_01", 0)
		};

		public static bool IsActive(this OptionTouchspeedID self)
		{
			if (self >= OptionTouchspeedID.Speed1_0 && self < OptionTouchspeedID.End)
			{
				return self != OptionTouchspeedID.Speed1_0;
			}
			return false;
		}

		public static bool IsValid(this OptionTouchspeedID self)
		{
			if (self >= OptionTouchspeedID.Speed1_0)
			{
				return self < OptionTouchspeedID.End;
			}
			return false;
		}

		public static void Clamp(this OptionTouchspeedID self)
		{
			if (self < OptionTouchspeedID.Speed1_0)
			{
				self = OptionTouchspeedID.Speed1_0;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionTouchspeedID)GetEnd();
			}
		}

		public static int GetEnd(this OptionTouchspeedID self)
		{
			return GetEnd();
		}

		public static OptionTouchspeedID FindID(string enumName)
		{
			for (OptionTouchspeedID optionTouchspeedID = OptionTouchspeedID.Speed1_0; optionTouchspeedID < OptionTouchspeedID.End; optionTouchspeedID++)
			{
				if (optionTouchspeedID.GetEnumName() == enumName)
				{
					return optionTouchspeedID;
				}
			}
			return OptionTouchspeedID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionTouchspeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionTouchspeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static float GetValue(this OptionTouchspeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Value;
			}
			return 0f;
		}

		public static string GetName(this OptionTouchspeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionTouchspeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionTouchspeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionTouchspeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}

		public static string GetFilePath(this OptionTouchspeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FilePath;
			}
			return "";
		}

		public static bool IsDefault(this OptionTouchspeedID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].isDefault;
			}
			return false;
		}
	}
}
