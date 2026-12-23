namespace Manager
{
	public static class Ma2fileRecordID_Extension
	{
		public static bool isValid(this Ma2fileRecordID.Def val)
		{
			if (Ma2fileRecordID.Def.Begin <= val)
			{
				return val < Ma2fileRecordID.Def.End;
			}
			return false;
		}

		public static int getParamNum(this Ma2fileRecordID.Def val)
		{
			return new Ma2fileRecordID(val).getParamNum();
		}

		public static Ma2fileParamID.Def getParam2(this Ma2fileRecordID.Def val)
		{
			return new Ma2fileRecordID(val).getParam2();
		}

		public static Ma2fileParamID.Def getParam3(this Ma2fileRecordID.Def val)
		{
			return new Ma2fileRecordID(val).getParam3();
		}

		public static Ma2fileParamID.Def getParam4(this Ma2fileRecordID.Def val)
		{
			return new Ma2fileRecordID(val).getParam4();
		}

		public static Ma2fileParamID.Def getParam5(this Ma2fileRecordID.Def val)
		{
			return new Ma2fileRecordID(val).getParam5();
		}

		public static Ma2fileParamID.Def getParam6(this Ma2fileRecordID.Def val)
		{
			return new Ma2fileRecordID(val).getParam6();
		}

		public static Ma2fileParamID.Def getParam7(this Ma2fileRecordID.Def val)
		{
			return new Ma2fileRecordID(val).getParam7();
		}

		public static Ma2fileParamID.Def getParam8(this Ma2fileRecordID.Def val)
		{
			return new Ma2fileRecordID(val).getParam8();
		}

		public static string getEnumName(this Ma2fileRecordID.Def val)
		{
			return new Ma2fileRecordID(val).getEnumName();
		}

		public static Ma2Category getCategory(this Ma2fileRecordID.Def val)
		{
			return new Ma2fileRecordID(val).getCategory();
		}

		public static NotesTypeID.Def getNotesTypeId(this Ma2fileRecordID.Def val)
		{
			return new Ma2fileRecordID(val).getNotesTypeId();
		}

		public static SlideType getSlideType(this Ma2fileRecordID.Def val)
		{
			return new Ma2fileRecordID(val).getSlideType();
		}
	}
}
