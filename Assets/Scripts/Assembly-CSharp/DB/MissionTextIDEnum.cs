namespace DB
{
	public static class MissionTextIDEnum
	{
		private static readonly MissionTextTableRecord[] records = new MissionTextTableRecord[6]
		{
			new MissionTextTableRecord(0, "LoginLevel1", "ログインミッションLevel1", 0, 0, "登录1天"),
			new MissionTextTableRecord(1, "LoginLevel2", "ログインミッションLevel2", 0, 1, "登录2天"),
			new MissionTextTableRecord(2, "MusicLevel1", "楽曲プレイミッションLevel1", 1, 0, "游玩【{0}】的乐曲"),
			new MissionTextTableRecord(3, "MusicLevel2", "楽曲プレイミッションLevel2", 1, 1, "在等级【{0}】以上的乐曲中达到\r\n【{1}】级以上"),
			new MissionTextTableRecord(4, "BuddyLevel1", "バディミッションLevel1", 2, 0, "2人游戏"),
			new MissionTextTableRecord(5, "BuddyLevel2", "バディミッションLevel2", 2, 1, "在【{0}】的乐曲中达到\r\n【完全同步】以上")
		};

		public static bool IsActive(this MissionTextID self)
		{
			if (self >= MissionTextID.LoginLevel1 && self < MissionTextID.End)
			{
				return self != MissionTextID.LoginLevel1;
			}
			return false;
		}

		public static bool IsValid(this MissionTextID self)
		{
			if (self >= MissionTextID.LoginLevel1)
			{
				return self < MissionTextID.End;
			}
			return false;
		}

		public static void Clamp(this MissionTextID self)
		{
			if (self < MissionTextID.LoginLevel1)
			{
				self = MissionTextID.LoginLevel1;
			}
			else if ((int)self >= GetEnd())
			{
				self = (MissionTextID)GetEnd();
			}
		}

		public static int GetEnd(this MissionTextID self)
		{
			return GetEnd();
		}

		public static MissionTextID FindID(string enumName)
		{
			for (MissionTextID missionTextID = MissionTextID.LoginLevel1; missionTextID < MissionTextID.End; missionTextID++)
			{
				if (missionTextID.GetEnumName() == enumName)
				{
					return missionTextID;
				}
			}
			return MissionTextID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this MissionTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this MissionTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this MissionTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static MissionKindID GetKind(this MissionTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Kind;
			}
			return MissionKindID.Invalid;
		}

		public static MissionLevelID GetLevel(this MissionTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Level;
			}
			return MissionLevelID.Invalid;
		}

		public static string GetDetail(this MissionTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}
	}
}
