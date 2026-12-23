namespace DB
{
	public static class ShopTextIDEnum
	{
		private static readonly ShopTextTableRecord[] records = new ShopTextTableRecord[4]
		{
			new ShopTextTableRecord(0, "ShopCaption", "收集舞里程并交换物品吧"),
			new ShopTextTableRecord(1, "ShopCaptionMini", "来交换物品吧"),
			new ShopTextTableRecord(2, "MaiMaile", "舞里程"),
			new ShopTextTableRecord(3, "Possession", "持有数量：")
		};

		public static bool IsActive(this ShopTextID self)
		{
			if (self >= ShopTextID.ShopCaption && self < ShopTextID.End)
			{
				return self != ShopTextID.ShopCaption;
			}
			return false;
		}

		public static bool IsValid(this ShopTextID self)
		{
			if (self >= ShopTextID.ShopCaption)
			{
				return self < ShopTextID.End;
			}
			return false;
		}

		public static void Clamp(this ShopTextID self)
		{
			if (self < ShopTextID.ShopCaption)
			{
				self = ShopTextID.ShopCaption;
			}
			else if ((int)self >= GetEnd())
			{
				self = (ShopTextID)GetEnd();
			}
		}

		public static int GetEnd(this ShopTextID self)
		{
			return GetEnd();
		}

		public static ShopTextID FindID(string enumName)
		{
			for (ShopTextID shopTextID = ShopTextID.ShopCaption; shopTextID < ShopTextID.End; shopTextID++)
			{
				if (shopTextID.GetEnumName() == enumName)
				{
					return shopTextID;
				}
			}
			return ShopTextID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this ShopTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this ShopTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this ShopTextID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}
	}
}
