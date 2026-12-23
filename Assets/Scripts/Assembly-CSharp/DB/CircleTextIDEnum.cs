namespace DB
{
	public static class CircleTextIDEnum
	{
		private static readonly CircleTextTableRecord[] records = new CircleTextTableRecord[8]
		{
			new CircleTextTableRecord(0, "CircleReward_YearMonth", "{0}年{1}月"),
			new CircleTextTableRecord(1, "CircleFinalResult_RankNum", "{0}<size=5>\u3000</size><color=#074198><size=-15>位</color></size>"),
			new CircleTextTableRecord(2, "CircleFinalResult_PointNum", "{0}<size=5>\u3000</size><color=#074198><size=-8>PT</color></size>"),
			new CircleTextTableRecord(3, "Entry_CircleMemberPoint", "{0}<size=2>\u3000</size><color=#074198><size=-4>PT</color></size>\n"),
			new CircleTextTableRecord(4, "CircleReward_TitleText", "CiRCLE REWARD"),
			new CircleTextTableRecord(5, "CircleFinalResult_TitleText", "CiRCLE RESULT"),
			new CircleTextTableRecord(6, "CircleFinalResult_RankText", "名次"),
			new CircleTextTableRecord(7, "CircleFinalResult_PointText", "获得社团积分")
		};

		public static bool IsActive(this CircleTextID self)
		{
			if (self >= CircleTextID.CircleReward_YearMonth && self < CircleTextID.End)
			{
				return self != CircleTextID.CircleReward_YearMonth;
			}
			return false;
		}

		public static bool IsValid(this CircleTextID self)
		{
			if (self >= CircleTextID.CircleReward_YearMonth)
			{
				return self < CircleTextID.End;
			}
			return false;
		}

		public static void Clamp(this CircleTextID self)
		{
			if (self < CircleTextID.CircleReward_YearMonth)
			{
				self = CircleTextID.CircleReward_YearMonth;
			}
			else if ((int)self >= GetEnd())
			{
				self = (CircleTextID)GetEnd();
			}
		}

		public static int GetEnd(this CircleTextID self)
		{
			return GetEnd();
		}

		public static CircleTextID FindID(string enumName)
		{
			for (CircleTextID circleTextID = CircleTextID.CircleReward_YearMonth; circleTextID < CircleTextID.End; circleTextID++)
			{
				if (circleTextID.GetEnumName() == enumName)
				{
					return circleTextID;
				}
			}
			return CircleTextID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this CircleTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this CircleTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this CircleTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
