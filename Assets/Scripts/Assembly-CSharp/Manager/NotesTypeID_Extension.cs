namespace Manager
{
	public static class NotesTypeID_Extension
	{
		public static bool isValid(this NotesTypeID.Def val)
		{
			if (NotesTypeID.Def.Begin <= val)
			{
				return val < NotesTypeID.Def.End;
			}
			return false;
		}

		public static string getEnumName(this NotesTypeID.Def val)
		{
			return new NotesTypeID(val).getEnumName();
		}

		public static NotesTypeID.BaseDef getBaseType(this NotesTypeID.Def val)
		{
			return new NotesTypeID(val).getBaseType();
		}

		public static NotesTypeID.Def getEnum(this NotesTypeID.Def val)
		{
			return new NotesTypeID(val).getEnum();
		}

		public static int getSctTypeID(this NotesTypeID.Def val)
		{
			return new NotesTypeID(val).getSctTypeID();
		}

		public static int getSdtTypeID(this NotesTypeID.Def val)
		{
			return new NotesTypeID(val).getSdtTypeID();
		}

		public static bool isTouch(this NotesTypeID.Def val)
		{
			return NotesTypeID.isTouch(val);
		}

		public static bool isTap(this NotesTypeID.Def val)
		{
			return NotesTypeID.isTap(val);
		}

		public static bool isStar(this NotesTypeID.Def val)
		{
			return NotesTypeID.isStar(val);
		}

		public static bool isEx(this NotesTypeID.Def val)
		{
			return NotesTypeID.isEx(val);
		}

		public static bool isBreak(this NotesTypeID.Def val)
		{
			return NotesTypeID.isBreak(val);
		}

		public static bool isExBreak(this NotesTypeID.Def val)
		{
			return NotesTypeID.isExBreak(val);
		}

		public static bool isHold(this NotesTypeID.Def val)
		{
			return NotesTypeID.isHold(val);
		}

		public static bool isSlide(this NotesTypeID.Def val)
		{
			return NotesTypeID.isSlide(val);
		}

		public static bool isConnectSlide(this NotesTypeID.Def val)
		{
			return NotesTypeID.isConnectSlide(val);
		}

		public static bool isAllSlide(this NotesTypeID.Def val)
		{
			return NotesTypeID.isAllSlide(val);
		}

		public static bool isTrail(this NotesTypeID.Def val)
		{
			return NotesTypeID.isTrail(val);
		}

		public static bool isTapScore(this NotesTypeID.Def val)
		{
			return NotesTypeID.isTapScore(val);
		}

		public static bool isHoldScore(this NotesTypeID.Def val)
		{
			return NotesTypeID.isHoldScore(val);
		}

		public static bool isSlideScore(this NotesTypeID.Def val)
		{
			return NotesTypeID.isSlideScore(val);
		}

		public static bool isBreakScore(this NotesTypeID.Def val)
		{
			return NotesTypeID.isBreakScore(val);
		}
	}
}
