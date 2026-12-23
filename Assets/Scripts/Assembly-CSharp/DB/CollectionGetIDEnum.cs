namespace DB
{
	public static class CollectionGetIDEnum
	{
		private static readonly CollectionGetTableRecord[] records = new CollectionGetTableRecord[1]
		{
			new CollectionGetTableRecord(0, "PresentNumText", "×{0}")
		};

		public static bool IsActive(this CollectionGetID self)
		{
			if (self >= CollectionGetID.PresentNumText && self < CollectionGetID.End)
			{
				return self != CollectionGetID.PresentNumText;
			}
			return false;
		}

		public static bool IsValid(this CollectionGetID self)
		{
			if (self >= CollectionGetID.PresentNumText)
			{
				return self < CollectionGetID.End;
			}
			return false;
		}

		public static void Clamp(this CollectionGetID self)
		{
			if (self < CollectionGetID.PresentNumText)
			{
				self = CollectionGetID.PresentNumText;
			}
			else if ((int)self >= GetEnd())
			{
				self = (CollectionGetID)GetEnd();
			}
		}

		public static int GetEnd(this CollectionGetID self)
		{
			return GetEnd();
		}

		public static CollectionGetID FindID(string enumName)
		{
			for (CollectionGetID collectionGetID = CollectionGetID.PresentNumText; collectionGetID < CollectionGetID.End; collectionGetID++)
			{
				if (collectionGetID.GetEnumName() == enumName)
				{
					return collectionGetID;
				}
			}
			return CollectionGetID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this CollectionGetID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this CollectionGetID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this CollectionGetID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
