namespace DB
{
	public static class NgwordJpIDEnum
	{
		private static readonly NgwordJpTableRecord[] records = new NgwordJpTableRecord[14]
		{
			new NgwordJpTableRecord(0, "NgWord_001", "ａｓｓ"),
			new NgwordJpTableRecord(1, "NgWord_002", "ｂｔ"),
			new NgwordJpTableRecord(2, "NgWord_003", "ｃａｏ"),
			new NgwordJpTableRecord(3, "NgWord_004", "ｆｕｃ"),
			new NgwordJpTableRecord(4, "NgWord_005", "ｆｕｋ"),
			new NgwordJpTableRecord(5, "NgWord_006", "ｆｖｃ"),
			new NgwordJpTableRecord(6, "NgWord_007", "ｊｂ"),
			new NgwordJpTableRecord(7, "NgWord_008", "ｋａｏ"),
			new NgwordJpTableRecord(8, "NgWord_009", "ｎｍｄ"),
			new NgwordJpTableRecord(9, "NgWord_010", "ｎｎｄ"),
			new NgwordJpTableRecord(10, "NgWord_011", "ｒｉ"),
			new NgwordJpTableRecord(11, "NgWord_012", "ｓｂ"),
			new NgwordJpTableRecord(12, "NgWord_013", "ｓｅｘ"),
			new NgwordJpTableRecord(13, "NgWord_014", "ｔｍｄ")
		};

		public static bool IsActive(this NgwordJpID self)
		{
			if (self >= NgwordJpID.NgWord_001 && self < NgwordJpID.End)
			{
				return self != NgwordJpID.NgWord_001;
			}
			return false;
		}

		public static bool IsValid(this NgwordJpID self)
		{
			if (self >= NgwordJpID.NgWord_001)
			{
				return self < NgwordJpID.End;
			}
			return false;
		}

		public static void Clamp(this NgwordJpID self)
		{
			if (self < NgwordJpID.NgWord_001)
			{
				self = NgwordJpID.NgWord_001;
			}
			else if ((int)self >= GetEnd())
			{
				self = (NgwordJpID)GetEnd();
			}
		}

		public static int GetEnd(this NgwordJpID self)
		{
			return GetEnd();
		}

		public static NgwordJpID FindID(string enumName)
		{
			for (NgwordJpID ngwordJpID = NgwordJpID.NgWord_001; ngwordJpID < NgwordJpID.End; ngwordJpID++)
			{
				if (ngwordJpID.GetEnumName() == enumName)
				{
					return ngwordJpID;
				}
			}
			return NgwordJpID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this NgwordJpID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this NgwordJpID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this NgwordJpID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
