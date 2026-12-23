namespace DB
{
	public static class OptionVolumeAnswerSoundIDEnum
	{
		private static readonly OptionVolumeAnswerSoundTableRecord[] records = new OptionVolumeAnswerSoundTableRecord[11]
		{
			new OptionVolumeAnswerSoundTableRecord(0, "Mute", 0f, "关", "", "", "", "UI_OPT_E_23_01", 0),
			new OptionVolumeAnswerSoundTableRecord(1, "Vol1", 0.1f, "1", "", "", "", "UI_OPT_E_23_02", 0),
			new OptionVolumeAnswerSoundTableRecord(2, "Vol2", 0.2f, "2", "", "", "", "UI_OPT_E_23_02", 0),
			new OptionVolumeAnswerSoundTableRecord(3, "Vol3", 0.3f, "3", "", "", "", "UI_OPT_E_23_03", 0),
			new OptionVolumeAnswerSoundTableRecord(4, "Vol4", 0.4f, "4", "", "", "", "UI_OPT_E_23_03", 0),
			new OptionVolumeAnswerSoundTableRecord(5, "Vol5", 0.5f, "5", "", "", "", "UI_OPT_E_23_04", 0),
			new OptionVolumeAnswerSoundTableRecord(6, "Vol6", 0.6f, "6", "", "", "", "UI_OPT_E_23_04", 1),
			new OptionVolumeAnswerSoundTableRecord(7, "Vol7", 0.7f, "7", "", "", "", "UI_OPT_E_23_05", 0),
			new OptionVolumeAnswerSoundTableRecord(8, "Vol8", 0.8f, "8", "", "", "", "UI_OPT_E_23_05", 0),
			new OptionVolumeAnswerSoundTableRecord(9, "Vol9", 0.9f, "9", "", "", "", "UI_OPT_E_23_06", 0),
			new OptionVolumeAnswerSoundTableRecord(10, "Vol10", 1f, "10", "", "", "", "UI_OPT_E_23_06", 0)
		};

		public static bool IsActive(this OptionVolumeAnswerSoundID self)
		{
			if (self >= OptionVolumeAnswerSoundID.Mute && self < OptionVolumeAnswerSoundID.End)
			{
				return self != OptionVolumeAnswerSoundID.Mute;
			}
			return false;
		}

		public static bool IsValid(this OptionVolumeAnswerSoundID self)
		{
			if (self >= OptionVolumeAnswerSoundID.Mute)
			{
				return self < OptionVolumeAnswerSoundID.End;
			}
			return false;
		}

		public static void Clamp(this OptionVolumeAnswerSoundID self)
		{
			if (self < OptionVolumeAnswerSoundID.Mute)
			{
				self = OptionVolumeAnswerSoundID.Mute;
			}
			else if ((int)self >= GetEnd())
			{
				self = (OptionVolumeAnswerSoundID)GetEnd();
			}
		}

		public static int GetEnd(this OptionVolumeAnswerSoundID self)
		{
			return GetEnd();
		}

		public static OptionVolumeAnswerSoundID FindID(string enumName)
		{
			for (OptionVolumeAnswerSoundID optionVolumeAnswerSoundID = OptionVolumeAnswerSoundID.Mute; optionVolumeAnswerSoundID < OptionVolumeAnswerSoundID.End; optionVolumeAnswerSoundID++)
			{
				if (optionVolumeAnswerSoundID.GetEnumName() == enumName)
				{
					return optionVolumeAnswerSoundID;
				}
			}
			return OptionVolumeAnswerSoundID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this OptionVolumeAnswerSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this OptionVolumeAnswerSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static float GetValue(this OptionVolumeAnswerSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Value;
			}
			return 0f;
		}

		public static string GetName(this OptionVolumeAnswerSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this OptionVolumeAnswerSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static string GetDetail(this OptionVolumeAnswerSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Detail;
			}
			return "";
		}

		public static string GetDetailEx(this OptionVolumeAnswerSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].DetailEx;
			}
			return "";
		}

		public static string GetFilePath(this OptionVolumeAnswerSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FilePath;
			}
			return "";
		}

		public static bool IsDefault(this OptionVolumeAnswerSoundID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].isDefault;
			}
			return false;
		}
	}
}
