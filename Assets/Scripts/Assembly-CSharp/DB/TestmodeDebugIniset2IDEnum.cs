namespace DB
{
	public static class TestmodeDebugIniset2IDEnum
	{
		private static readonly TestmodeDebugIniset2TableRecord[] records = new TestmodeDebugIniset2TableRecord[10]
		{
			new TestmodeDebugIniset2TableRecord(0, "Title0", "デバッグ：Ini編集(2/2)"),
			new TestmodeDebugIniset2TableRecord(1, "Label00", "強制Dxスコア（T）"),
			new TestmodeDebugIniset2TableRecord(2, "Label01", "強制Dxスコア（Y）"),
			new TestmodeDebugIniset2TableRecord(3, "Label02", "強制Dxスコア（U）"),
			new TestmodeDebugIniset2TableRecord(4, "Label03", "強制Dxスコア（I）"),
			new TestmodeDebugIniset2TableRecord(5, "Label04", "強制達成率（T）"),
			new TestmodeDebugIniset2TableRecord(6, "Label05", "強制達成率（Y）"),
			new TestmodeDebugIniset2TableRecord(7, "Label06", "強制達成率（U）"),
			new TestmodeDebugIniset2TableRecord(8, "Label07", "強制達成率（I）"),
			new TestmodeDebugIniset2TableRecord(9, "Label08", "終了")
		};

		public static bool IsActive(this TestmodeDebugIniset2ID self)
		{
			if (self >= TestmodeDebugIniset2ID.Title0 && self < TestmodeDebugIniset2ID.End)
			{
				return self != TestmodeDebugIniset2ID.Title0;
			}
			return false;
		}

		public static bool IsValid(this TestmodeDebugIniset2ID self)
		{
			if (self >= TestmodeDebugIniset2ID.Title0)
			{
				return self < TestmodeDebugIniset2ID.End;
			}
			return false;
		}

		public static void Clamp(this TestmodeDebugIniset2ID self)
		{
			if (self < TestmodeDebugIniset2ID.Title0)
			{
				self = TestmodeDebugIniset2ID.Title0;
			}
			else if ((int)self >= GetEnd())
			{
				self = (TestmodeDebugIniset2ID)GetEnd();
			}
		}

		public static int GetEnd(this TestmodeDebugIniset2ID self)
		{
			return GetEnd();
		}

		public static TestmodeDebugIniset2ID FindID(string enumName)
		{
			for (TestmodeDebugIniset2ID testmodeDebugIniset2ID = TestmodeDebugIniset2ID.Title0; testmodeDebugIniset2ID < TestmodeDebugIniset2ID.End; testmodeDebugIniset2ID++)
			{
				if (testmodeDebugIniset2ID.GetEnumName() == enumName)
				{
					return testmodeDebugIniset2ID;
				}
			}
			return TestmodeDebugIniset2ID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this TestmodeDebugIniset2ID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this TestmodeDebugIniset2ID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this TestmodeDebugIniset2ID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
