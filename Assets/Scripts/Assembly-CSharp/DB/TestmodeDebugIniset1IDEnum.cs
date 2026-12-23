namespace DB
{
	public static class TestmodeDebugIniset1IDEnum
	{
		private static readonly TestmodeDebugIniset1TableRecord[] records = new TestmodeDebugIniset1TableRecord[15]
		{
			new TestmodeDebugIniset1TableRecord(0, "Title0", "デバッグ：Ini編集(1/2)"),
			new TestmodeDebugIniset1TableRecord(1, "Label00", "デバッグ表示"),
			new TestmodeDebugIniset1TableRecord(2, "Label01", "全曲全譜面解放"),
			new TestmodeDebugIniset1TableRecord(3, "Label02", "全コレクション獲得"),
			new TestmodeDebugIniset1TableRecord(4, "Label03", "全キャラ獲得"),
			new TestmodeDebugIniset1TableRecord(5, "Label04", "最大トラック数(0～4=>0なら無効)"),
			new TestmodeDebugIniset1TableRecord(6, "Label05", "譜面チェックモード"),
			new TestmodeDebugIniset1TableRecord(7, "Label06", "イベント開催上書き"),
			new TestmodeDebugIniset1TableRecord(8, "Label07", "マップ進行距離(0なら無効)"),
			new TestmodeDebugIniset1TableRecord(9, "Label08", "全マップ完走"),
			new TestmodeDebugIniset1TableRecord(10, "Label09", "ゴーストの達成率(0なら無効)"),
			new TestmodeDebugIniset1TableRecord(11, "Label10", "ゴーストの腕前(0なら無効)"),
			new TestmodeDebugIniset1TableRecord(12, "Label11", "キャラ合計覚醒数"),
			new TestmodeDebugIniset1TableRecord(13, "Label12", "強制フェスタ背景"),
			new TestmodeDebugIniset1TableRecord(14, "Label13", "次のページへ")
		};

		public static bool IsActive(this TestmodeDebugIniset1ID self)
		{
			if (self >= TestmodeDebugIniset1ID.Title0 && self < TestmodeDebugIniset1ID.End)
			{
				return self != TestmodeDebugIniset1ID.Title0;
			}
			return false;
		}

		public static bool IsValid(this TestmodeDebugIniset1ID self)
		{
			if (self >= TestmodeDebugIniset1ID.Title0)
			{
				return self < TestmodeDebugIniset1ID.End;
			}
			return false;
		}

		public static void Clamp(this TestmodeDebugIniset1ID self)
		{
			if (self < TestmodeDebugIniset1ID.Title0)
			{
				self = TestmodeDebugIniset1ID.Title0;
			}
			else if ((int)self >= GetEnd())
			{
				self = (TestmodeDebugIniset1ID)GetEnd();
			}
		}

		public static int GetEnd(this TestmodeDebugIniset1ID self)
		{
			return GetEnd();
		}

		public static TestmodeDebugIniset1ID FindID(string enumName)
		{
			for (TestmodeDebugIniset1ID testmodeDebugIniset1ID = TestmodeDebugIniset1ID.Title0; testmodeDebugIniset1ID < TestmodeDebugIniset1ID.End; testmodeDebugIniset1ID++)
			{
				if (testmodeDebugIniset1ID.GetEnumName() == enumName)
				{
					return testmodeDebugIniset1ID;
				}
			}
			return TestmodeDebugIniset1ID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this TestmodeDebugIniset1ID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this TestmodeDebugIniset1ID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this TestmodeDebugIniset1ID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
