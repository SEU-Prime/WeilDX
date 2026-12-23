namespace DB
{
	public static class CircleClassIDEnum
	{
		private static readonly CircleClassTableRecord[] records = new CircleClassTableRecord[9]
		{
			new CircleClassTableRecord(0, "White", 0, 0f, 0, "None", 0),
			new CircleClassTableRecord(1, "Green", 2000, 0f, 0, "None", 0),
			new CircleClassTableRecord(2, "Yellow", 4000, 0f, 0, "None", 0),
			new CircleClassTableRecord(3, "Red", 7000, 0f, 0, "None", 0),
			new CircleClassTableRecord(4, "Violet", 10000, 0f, 0, "None", 0),
			new CircleClassTableRecord(5, "Bronze", 10000, 70f, 0, "None", 0),
			new CircleClassTableRecord(6, "Silver", 10000, 40f, 0, "None", 0),
			new CircleClassTableRecord(7, "Gold", 10000, 20f, 0, "None", 0),
			new CircleClassTableRecord(8, "Rainbow", 0, 0f, 10, "Title", 600012)
		};

		public static bool IsActive(this CircleClassID self)
		{
			if (self >= CircleClassID.White && self < CircleClassID.End)
			{
				return self != CircleClassID.White;
			}
			return false;
		}

		public static bool IsValid(this CircleClassID self)
		{
			if (self >= CircleClassID.White)
			{
				return self < CircleClassID.End;
			}
			return false;
		}

		public static void Clamp(this CircleClassID self)
		{
			if (self < CircleClassID.White)
			{
				self = CircleClassID.White;
			}
			else if ((int)self >= GetEnd())
			{
				self = (CircleClassID)GetEnd();
			}
		}

		public static int GetEnd(this CircleClassID self)
		{
			return GetEnd();
		}

		public static CircleClassID FindID(string enumName)
		{
			for (CircleClassID circleClassID = CircleClassID.White; circleClassID < CircleClassID.End; circleClassID++)
			{
				if (circleClassID.GetEnumName() == enumName)
				{
					return circleClassID;
				}
			}
			return CircleClassID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this CircleClassID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this CircleClassID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static int GetRequiredPoint(this CircleClassID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].RequiredPoint;
			}
			return 0;
		}

		public static float GetPercentage(this CircleClassID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Percentage;
			}
			return 0f;
		}

		public static int GetRequiredRank(this CircleClassID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].RequiredRank;
			}
			return 0;
		}

		public static string GetRewardType(this CircleClassID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].RewardType;
			}
			return "";
		}

		public static int GetRewardID(this CircleClassID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].RewardID;
			}
			return 0;
		}
	}
}
