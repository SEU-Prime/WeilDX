namespace DB
{
	public static class OptionCateSoundIDEnum
	{
		private static readonly OptionCateSoundTableRecord[] records = new OptionCateSoundTableRecord[14]
		{
			new OptionCateSoundTableRecord(0, "Ans_Vol", "正解音音量", "", "设定以正确时机拍打到\n音符时的音效音量\r\n", ""),
			new OptionCateSoundTableRecord(1, "Tap_SuccessSe", "TAP(点击)成功音效", "", "切换TAP(点击)成功时的音效", ""),
			new OptionCateSoundTableRecord(2, "Tap_Judge", "音符判定音效", "", "设置播放音效的判定范围", ""),
			new OptionCateSoundTableRecord(3, "Tap_Vol", "音符判定音量", "", "设定TAP(点击)･HOLD(长按)音符的判定音量", ""),
			new OptionCateSoundTableRecord(4, "Break_Se", "BREAK(绝赞)判定音", "", "切换BREAK(绝赞)判定的判定音效", ""),
			new OptionCateSoundTableRecord(5, "Break_Vol", "BREAK(绝赞)音符音量", "", "设定BREAK(绝赞)音符的音量", ""),
			new OptionCateSoundTableRecord(6, "Ex_Se", "EX判定音", "", "切换EX判定音的音效", ""),
			new OptionCateSoundTableRecord(7, "Ex_Vol", "EX判定音量", "", "设定EX音符的判定音量", ""),
			new OptionCateSoundTableRecord(8, "Slide_Se", "SLIDE(滑动)音", "", "切换SLIDE(滑动)时的音效", ""),
			new OptionCateSoundTableRecord(9, "Slide_Vol", "SLIDE(滑动)时的音量", "", "设定SLIDE(滑动)时的音量", ""),
			new OptionCateSoundTableRecord(10, "BreakSlide_Vol", "BREAK(绝赞)SLIDE(滑动)时的音量", "", "设定BREAK(绝赞)SLIDE(滑动)音符的音量", ""),
			new OptionCateSoundTableRecord(11, "Touch_Vol", "TOUCH(触摸)音量", "", "设定TOUCH(触摸)和\r\nTOUCH HOLD(长按触摸)的音量", ""),
			new OptionCateSoundTableRecord(12, "TouchHold_Vol", "TOUCH EFFECT(触摸效果)音量", "", "设定TOUCH EFFECT(触摸效果)的音量", ""),
			new OptionCateSoundTableRecord(13, "DamageSe_Vol", "伤害音音量", "", "可以设定完美挑战曲，段位认定模式下\r\n受到伤害时触发的效果音音量", "")
		};

		public static bool IsActive(this OptionCateSoundID self)
		{
			if (self >= OptionCateSoundID.Ans_Vol && self < OptionCateSoundID.End)
			{
				return self != OptionCateSoundID.Ans_Vol;
			}
			return false;
		}

		public static bool IsValid(this OptionCateSoundID self)
		{
			if (self >= OptionCateSoundID.Ans_Vol)
			{
				return self < OptionCateSoundID.End;
			}
			return false;
		}

		public static void Clamp(this OptionCateSoundID self)
		{
			if (self < OptionCateSoundID.Ans_Vol)
			{
				self = OptionCateSoundID.Ans_Vol;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionCateSoundID)GetEnd();
			}
		}

		public static int GetEnd(this OptionCateSoundID self)
		{
			return GetEnd();
		}

		public static OptionCateSoundID FindID(string enumName)
		{
			for (OptionCateSoundID optionCateSoundID = OptionCateSoundID.Ans_Vol; optionCateSoundID < OptionCateSoundID.End; optionCateSoundID++)
			{
				if (optionCateSoundID.GetEnumName() == enumName)
				{
					return optionCateSoundID;
				}
			}
			return OptionCateSoundID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionCateSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionCateSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this OptionCateSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionCateSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionCateSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionCateSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}
	}
}
