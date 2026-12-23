namespace DB
{
	public static class MissionKindIDEnum
	{
		private static readonly MissionKindTableRecord[] records = new MissionKindTableRecord[3]
		{
			new MissionKindTableRecord(0, "Login", "ログイン"),
			new MissionKindTableRecord(1, "MusicPlay", "楽曲プレイ"),
			new MissionKindTableRecord(2, "Buddy", "バディ")
		};

		public static bool IsActive(this MissionKindID self)
		{
			if (self >= MissionKindID.Login && self < MissionKindID.End)
			{
				return self != MissionKindID.Login;
			}
			return false;
		}

		public static bool IsValid(this MissionKindID self)
		{
			if (self >= MissionKindID.Login)
			{
				return self < MissionKindID.End;
			}
			return false;
		}

		public static void Clamp(this MissionKindID self)
		{
			if (self < MissionKindID.Login)
			{
				self = MissionKindID.Login;
			}
			else if ((int)self >= GetEnd())
			{
				self = (MissionKindID)GetEnd();
			}
		}

		public static int GetEnd(this MissionKindID self)
		{
			return GetEnd();
		}

		public static MissionKindID FindID(string enumName)
		{
			for (MissionKindID missionKindID = MissionKindID.Login; missionKindID < MissionKindID.End; missionKindID++)
			{
				if (missionKindID.GetEnumName() == enumName)
				{
					return missionKindID;
				}
			}
			return MissionKindID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this MissionKindID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this MissionKindID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this MissionKindID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
