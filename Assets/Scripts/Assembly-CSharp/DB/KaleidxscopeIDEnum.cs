namespace DB
{
	public static class KaleidxscopeIDEnum
	{
		private static readonly KaleidxscopeTableRecord[] records = new KaleidxscopeTableRecord[18]
		{
			new KaleidxscopeTableRecord(0, "ConfirmChallenge", "要挑战{0}吗？\r\n\r\n\r\n\r\n\r\n当前生命值：{1}"),
			new KaleidxscopeTableRecord(1, "MainRuleText", "出现极好及以下的判定会减少生命值哦！"),
			new KaleidxscopeTableRecord(2, "NowRuleText", "当前解锁规则"),
			new KaleidxscopeTableRecord(3, "GameOverText", "时游戏结束！"),
			new KaleidxscopeTableRecord(4, "NowLifeText", "当前生命值"),
			new KaleidxscopeTableRecord(5, "DiscoverGate", "发现了新的门\r\n试着寻找门的钥匙吧"),
			new KaleidxscopeTableRecord(6, "DiscoverKey", "发现了{0}"),
			new KaleidxscopeTableRecord(7, "UnlockChallenge", "可以挑战{0}了"),
			new KaleidxscopeTableRecord(8, "GetKey", "获得 {0}"),
			new KaleidxscopeTableRecord(9, "CanChallengeInfo", "没有更多可以挑战的门了\r\n敬请期待今后的更新内容"),
			new KaleidxscopeTableRecord(10, "LoseEventBaseText", "检测到系统异常\r\n继续运行可能会对7sRef的存续\r\n带来巨大影响\r\n"),
			new KaleidxscopeTableRecord(11, "LoseEventChallengeText", "\r\n\r\n\r\n\r\n真的要挑战吗？"),
			new KaleidxscopeTableRecord(12, "ConfirmChallengeHopeGate", "要挑战{0}吗？"),
			new KaleidxscopeTableRecord(13, "ClearHopeGate", "----"),
			new KaleidxscopeTableRecord(14, "OpenKALEIDXSCOPE", "系统已经重启\r\n可以重新挑战\r\nKALEIDXSCOPE了"),
			new KaleidxscopeTableRecord(15, "ChallengeKALEIDXSCOPE", "要开始最后的挑战吗？\r\n\r\n※该挑战只会游玩一首乐曲"),
			new KaleidxscopeTableRecord(16, "MasterKey", "万能钥匙"),
			new KaleidxscopeTableRecord(17, "DiscoverCenterTower", "发现了棱镜塔！")
		};

		public static bool IsActive(this KaleidxscopeID self)
		{
			if (self >= KaleidxscopeID.ConfirmChallenge && self < KaleidxscopeID.End)
			{
				return self != KaleidxscopeID.ConfirmChallenge;
			}
			return false;
		}

		public static bool IsValid(this KaleidxscopeID self)
		{
			if (self >= KaleidxscopeID.ConfirmChallenge)
			{
				return self < KaleidxscopeID.End;
			}
			return false;
		}

		public static void Clamp(this KaleidxscopeID self)
		{
			if (self < KaleidxscopeID.ConfirmChallenge)
			{
				self = KaleidxscopeID.ConfirmChallenge;
			}
			else if ((int)self >= GetEnd())
			{
				self = (KaleidxscopeID)GetEnd();
			}
		}

		public static int GetEnd(this KaleidxscopeID self)
		{
			return GetEnd();
		}

		public static KaleidxscopeID FindID(string enumName)
		{
			for (KaleidxscopeID kaleidxscopeID = KaleidxscopeID.ConfirmChallenge; kaleidxscopeID < KaleidxscopeID.End; kaleidxscopeID++)
			{
				if (kaleidxscopeID.GetEnumName() == enumName)
				{
					return kaleidxscopeID;
				}
			}
			return KaleidxscopeID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this KaleidxscopeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this KaleidxscopeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this KaleidxscopeID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
