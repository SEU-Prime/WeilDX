namespace DB
{
	public static class MissionLevelIDEnum
	{
		private static readonly MissionLevelTableRecord[] records = new MissionLevelTableRecord[2]
		{
			new MissionLevelTableRecord(0, "Level1", "レベル1"),
			new MissionLevelTableRecord(1, "Level2", "レベル2")
		};

		public static bool IsActive(this MissionLevelID self)
		{
			if (self >= MissionLevelID.Level1 && self < MissionLevelID.End)
			{
				return self != MissionLevelID.Level1;
			}
			return false;
		}

		public static bool IsValid(this MissionLevelID self)
		{
			if (self >= MissionLevelID.Level1)
			{
				return self < MissionLevelID.End;
			}
			return false;
		}

		public static void Clamp(this MissionLevelID self)
		{
			if (self < MissionLevelID.Level1)
			{
				self = MissionLevelID.Level1;
			}
			else if ((int)self >= GetEnd())
			{
				self = (MissionLevelID)GetEnd();
			}
		}

		public static int GetEnd(this MissionLevelID self)
		{
			return GetEnd();
		}

		public static MissionLevelID FindID(string enumName)
		{
			for (MissionLevelID missionLevelID = MissionLevelID.Level1; missionLevelID < MissionLevelID.End; missionLevelID++)
			{
				if (missionLevelID.GetEnumName() == enumName)
				{
					return missionLevelID;
				}
			}
			return MissionLevelID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this MissionLevelID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this MissionLevelID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this MissionLevelID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
