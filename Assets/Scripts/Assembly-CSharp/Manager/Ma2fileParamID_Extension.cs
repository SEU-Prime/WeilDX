namespace Manager
{
	public static class Ma2fileParamID_Extension
	{
		public static bool isValid(this Ma2fileParamID.Def val)
		{
			if (Ma2fileParamID.Def.Begin <= val)
			{
				return val < Ma2fileParamID.Def.End;
			}
			return false;
		}

		public static bool isAvailableInt(this Ma2fileParamID.Def val)
		{
			return new Ma2fileParamID(val).isAvailableInt();
		}

		public static bool isAvailableFloat(this Ma2fileParamID.Def val)
		{
			return new Ma2fileParamID(val).isAvailableFloat();
		}

		public static bool isAvailableSensor(this Ma2fileParamID.Def val)
		{
			return new Ma2fileParamID(val).isAvailableSensor();
		}

		public static bool isAvailableNoteSize(this Ma2fileParamID.Def val)
		{
			return new Ma2fileParamID(val).isAvailableNoteSize();
		}
	}
}
