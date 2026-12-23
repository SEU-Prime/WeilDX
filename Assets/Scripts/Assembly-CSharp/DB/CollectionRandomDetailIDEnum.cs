namespace DB
{
	public static class CollectionRandomDetailIDEnum
	{
		private static readonly CollectionRandomDetailTableRecord[] records = new CollectionRandomDetailTableRecord[2]
		{
			new CollectionRandomDetailTableRecord(0, "ALL", "每次游戏将从\r\n所有收藏中随机设置！"),
			new CollectionRandomDetailTableRecord(1, "Favorite", "每次游戏将从\r\n收藏夹中随机设置！")
		};

		public static bool IsActive(this CollectionRandomDetailID self)
		{
			if (self >= CollectionRandomDetailID.ALL && self < CollectionRandomDetailID.End)
			{
				return self != CollectionRandomDetailID.ALL;
			}
			return false;
		}

		public static bool IsValid(this CollectionRandomDetailID self)
		{
			if (self >= CollectionRandomDetailID.ALL)
			{
				return self < CollectionRandomDetailID.End;
			}
			return false;
		}

		public static void Clamp(this CollectionRandomDetailID self)
		{
			if (self < CollectionRandomDetailID.ALL)
			{
				self = CollectionRandomDetailID.ALL;
			}
			else if ((int)self >= GetEnd())
			{
				self = (CollectionRandomDetailID)GetEnd();
			}
		}

		public static int GetEnd(this CollectionRandomDetailID self)
		{
			return GetEnd();
		}

		public static CollectionRandomDetailID FindID(string enumName)
		{
			for (CollectionRandomDetailID collectionRandomDetailID = CollectionRandomDetailID.ALL; collectionRandomDetailID < CollectionRandomDetailID.End; collectionRandomDetailID++)
			{
				if (collectionRandomDetailID.GetEnumName() == enumName)
				{
					return collectionRandomDetailID;
				}
			}
			return CollectionRandomDetailID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this CollectionRandomDetailID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this CollectionRandomDetailID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this CollectionRandomDetailID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
