namespace Manager
{
	public class NotesTypeID
	{
		public enum Def
		{
			Begin = 0,
			Tap = 0,
			Break = 1,
			ExTap = 2,
			Hold = 3,
			ExHold = 4,
			Slide = 5,
			Star = 6,
			BreakStar = 7,
			ExStar = 8,
			TouchTap = 9,
			TouchHold = 10,
			ExBreakTap = 11,
			BreakHold = 12,
			ExBreakHold = 13,
			BreakSlide = 14,
			ExSlide = 15,
			ExBreakSlide = 16,
			ExBreakStar = 17,
			ConnectSlide = 18,
			End = 19,
			Invalid = -1
		}

		public enum BaseDef
		{
			Begin = 0,
			Tap = 0,
			Hold = 1,
			Slide = 2,
			End = 3,
			Invalid = -1
		}

		private struct NotesType_Data
		{
			public int enumValue;

			public string enumName;

			public string name;

			public int sctTypeID;

			public int sdtTypeID;

			public BaseDef baseType;

			public NotesType_Data(int t_enumValue, string t_enumName, string t_name, int t_sctTypeID, int t_sdtTypeID, BaseDef t_baseType)
			{
				enumValue = t_enumValue;
				enumName = t_enumName;
				name = t_name;
				sctTypeID = t_sctTypeID;
				sdtTypeID = t_sdtTypeID;
				baseType = t_baseType;
			}
		}

		private Def _value;

		private static readonly NotesType_Data[] s_NotesType_Data = new NotesType_Data[19]
		{
			new NotesType_Data(0, "Tap", "タップ", 1, 1, BaseDef.Begin),
			new NotesType_Data(1, "Break", "ブレイク", 3, 3, BaseDef.Begin),
			new NotesType_Data(2, "ExTap", "EXタップ", 3, 3, BaseDef.Begin),
			new NotesType_Data(3, "Hold", "ホールド", 2, 2, BaseDef.Hold),
			new NotesType_Data(4, "ExHold", "EXホールド", 2, 2, BaseDef.Hold),
			new NotesType_Data(5, "Slide", "スライド", 0, 0, BaseDef.Slide),
			new NotesType_Data(6, "Star", "☆", 4, 4, BaseDef.Begin),
			new NotesType_Data(7, "BreakStar", "☆ブレイク", 5, 5, BaseDef.Begin),
			new NotesType_Data(8, "ExStar", "Ex☆", 5, 5, BaseDef.Begin),
			new NotesType_Data(9, "TouchTap", "タッチタップ", 6, 6, BaseDef.Begin),
			new NotesType_Data(10, "TouchHold", "タッチホールド", 7, 7, BaseDef.Hold),
			new NotesType_Data(10, "ExBreakTap", "Exブレイクタップ", 3, 3, BaseDef.Begin),
			new NotesType_Data(10, "BreakHold", "ブレイクホールド", 2, 2, BaseDef.Hold),
			new NotesType_Data(10, "ExBreakHold", "Exブレイクホールド", 2, 2, BaseDef.Hold),
			new NotesType_Data(10, "BreakSlide", "ブレイクスライド", 0, 0, BaseDef.Slide),
			new NotesType_Data(10, "EXSlide", "EXスライド", 0, 0, BaseDef.Slide),
			new NotesType_Data(10, "EXBreakSlide", "EXブレイクスライド", 0, 0, BaseDef.Slide),
			new NotesType_Data(10, "EXBreakStar", "EXブレイク☆", 5, 5, BaseDef.Begin),
			new NotesType_Data(10, "ConnectSlide", "接続スライド", 8, 8, BaseDef.Slide)
		};

		public static Def findID(string enumName)
		{
			for (int i = 0; i < 19; i++)
			{
				if (s_NotesType_Data[i].enumName == enumName)
				{
					return (Def)i;
				}
			}
			return Def.Invalid;
		}

		public NotesTypeID(Def val = Def.Invalid)
		{
			_value = val;
		}

		public NotesTypeID(NotesTypeID val)
		{
			_value = val._value;
		}

		public static explicit operator NotesTypeID(Def val)
		{
			return new NotesTypeID(val);
		}

		public void setValue(int value)
		{
			_value = (Def)value;
		}

		public Def getValue()
		{
			return _value;
		}

		public Def getEnum()
		{
			return _value;
		}

		public static NotesTypeID operator ++(NotesTypeID val)
		{
			NotesTypeID notesTypeID = new NotesTypeID(val);
			notesTypeID._value++;
			return notesTypeID;
		}

		public static NotesTypeID operator --(NotesTypeID val)
		{
			NotesTypeID notesTypeID = new NotesTypeID(val);
			notesTypeID._value--;
			return notesTypeID;
		}

		public static bool operator ==(NotesTypeID l, NotesTypeID r)
		{
			return l._value == r._value;
		}

		public static bool operator !=(NotesTypeID l, NotesTypeID r)
		{
			return l._value != r._value;
		}

		public static bool operator <(NotesTypeID l, NotesTypeID r)
		{
			return l._value < r._value;
		}

		public static bool operator <=(NotesTypeID l, NotesTypeID r)
		{
			return l._value <= r._value;
		}

		public static bool operator >(NotesTypeID l, NotesTypeID r)
		{
			return l._value > r._value;
		}

		public static bool operator >=(NotesTypeID l, NotesTypeID r)
		{
			return l._value >= r._value;
		}

		public override bool Equals(object o)
		{
			return (NotesTypeID)o == this;
		}

		public override int GetHashCode()
		{
			return (int)_value;
		}

		public void clamp()
		{
			if (_value < Def.Begin)
			{
				_value = Def.Begin;
			}
			if (_value >= Def.End)
			{
				_value = Def.ConnectSlide;
			}
		}

		public void setClampValue(int value)
		{
			setValue(value);
			clamp();
		}

		public int getClampValue()
		{
			int num = (int)_value;
			if (num < 0)
			{
				num = 0;
			}
			if (num >= 19)
			{
				num = 18;
			}
			return num;
		}

		public int getEnumValue()
		{
			if (isValid())
			{
				return s_NotesType_Data[(int)_value].enumValue;
			}
			return 0;
		}

		public string getEnumName()
		{
			if (isValid())
			{
				return s_NotesType_Data[(int)_value].enumName;
			}
			return "Invalid";
		}

		public string getName()
		{
			if (isValid())
			{
				return s_NotesType_Data[(int)_value].name;
			}
			return "Invalid";
		}

		public int getSctTypeID()
		{
			if (isValid())
			{
				return s_NotesType_Data[(int)_value].sctTypeID;
			}
			return 0;
		}

		public int getSdtTypeID()
		{
			if (isValid())
			{
				return s_NotesType_Data[(int)_value].sdtTypeID;
			}
			return 0;
		}

		public BaseDef getBaseType()
		{
			if (isValid())
			{
				return s_NotesType_Data[(int)_value].baseType;
			}
			return BaseDef.Invalid;
		}

		public bool isValid()
		{
			if (Def.Begin <= _value)
			{
				return _value < Def.End;
			}
			return false;
		}

		public bool isTap()
		{
			if (_value != 0 && Def.Break != _value && Def.ExTap != _value)
			{
				return Def.ExBreakTap == _value;
			}
			return true;
		}

		public bool isStar()
		{
			if (Def.Star != _value && Def.BreakStar != _value && Def.ExStar != _value)
			{
				return Def.ExBreakStar == _value;
			}
			return true;
		}

		public bool isEx()
		{
			if (Def.ExTap != _value && Def.ExHold != _value && Def.ExStar != _value && Def.ExSlide != _value)
			{
				return Def.ExSlide == _value;
			}
			return true;
		}

		public bool isBreak()
		{
			if (Def.Break != _value && Def.BreakHold != _value && Def.BreakStar != _value)
			{
				return Def.BreakSlide == _value;
			}
			return true;
		}

		public bool isExBreak()
		{
			if (Def.ExBreakTap != _value && Def.ExBreakHold != _value && Def.ExBreakStar != _value)
			{
				return Def.ExBreakSlide == _value;
			}
			return true;
		}

		public bool isHold()
		{
			if (Def.Hold != _value && Def.BreakHold != _value && Def.ExHold != _value && Def.ExBreakHold != _value)
			{
				return Def.TouchHold == _value;
			}
			return true;
		}

		public bool isSlide()
		{
			if (Def.Slide != _value && Def.BreakSlide != _value && Def.ExSlide != _value)
			{
				return Def.ExBreakSlide == _value;
			}
			return true;
		}

		public bool isConnectSlide()
		{
			return Def.ConnectSlide == _value;
		}

		public bool isAllSlide()
		{
			if (!isSlide())
			{
				return isConnectSlide();
			}
			return true;
		}

		public bool isTrail()
		{
			if (!isHold() && !isSlide())
			{
				return isConnectSlide();
			}
			return true;
		}

		public bool isTouch()
		{
			if (Def.TouchTap != _value)
			{
				return Def.TouchHold == _value;
			}
			return true;
		}

		public bool isTapScore()
		{
			if (_value != 0 && Def.ExTap != _value && Def.Star != _value && Def.ExStar != _value)
			{
				return Def.TouchTap == _value;
			}
			return true;
		}

		public bool isHoldScore()
		{
			if (Def.Hold != _value && Def.ExHold != _value)
			{
				return Def.TouchHold == _value;
			}
			return true;
		}

		public bool isSlideScore()
		{
			if (Def.Slide != _value)
			{
				return Def.ExSlide == _value;
			}
			return true;
		}

		public bool isBreakScore()
		{
			if (Def.Break != _value && Def.BreakStar != _value && Def.ExBreakTap != _value && Def.BreakHold != _value && Def.ExBreakHold != _value && Def.BreakSlide != _value && Def.ExBreakSlide != _value)
			{
				return Def.ExBreakStar == _value;
			}
			return true;
		}

		public static bool isValid(Def value)
		{
			if (Def.Begin <= value)
			{
				return value < Def.End;
			}
			return false;
		}

		public static bool isTap(Def value)
		{
			if (value != 0 && Def.Break != value && Def.ExTap != value)
			{
				return Def.ExBreakTap == value;
			}
			return true;
		}

		public static bool isStar(Def value)
		{
			if (Def.Star != value && Def.BreakStar != value && Def.ExStar != value)
			{
				return Def.ExBreakStar == value;
			}
			return true;
		}

		public static bool isEx(Def value)
		{
			if (Def.ExTap != value && Def.ExHold != value && Def.ExStar != value && Def.ExSlide != value)
			{
				return Def.ExSlide == value;
			}
			return true;
		}

		public static bool isBreak(Def value)
		{
			if (Def.Break != value && Def.BreakHold != value && Def.BreakStar != value)
			{
				return Def.BreakSlide == value;
			}
			return true;
		}

		public static bool isExBreak(Def value)
		{
			if (Def.ExBreakTap != value && Def.ExBreakHold != value && Def.ExBreakStar != value)
			{
				return Def.ExBreakSlide == value;
			}
			return true;
		}

		public static bool isHold(Def value)
		{
			if (Def.Hold != value && Def.BreakHold != value && Def.ExHold != value && Def.ExBreakHold != value)
			{
				return Def.TouchHold == value;
			}
			return true;
		}

		public static bool isSlide(Def value)
		{
			if (Def.Slide != value && Def.BreakSlide != value && Def.ExSlide != value)
			{
				return Def.ExBreakSlide == value;
			}
			return true;
		}

		public static bool isConnectSlide(Def value)
		{
			return Def.ConnectSlide == value;
		}

		public static bool isAllSlide(Def value)
		{
			if (!isSlide(value))
			{
				return isConnectSlide(value);
			}
			return true;
		}

		public static bool isTrail(Def value)
		{
			if (!isHold(value) && !isSlide(value))
			{
				return isConnectSlide(value);
			}
			return true;
		}

		public static bool isTouch(Def value)
		{
			if (Def.TouchTap != value)
			{
				return Def.TouchHold == value;
			}
			return true;
		}

		public static bool isTapScore(Def value)
		{
			if (value != 0 && Def.ExTap != value && Def.Star != value && Def.ExStar != value)
			{
				return Def.TouchTap == value;
			}
			return true;
		}

		public static bool isHoldScore(Def value)
		{
			if (Def.Hold != value && Def.ExHold != value)
			{
				return Def.TouchHold == value;
			}
			return true;
		}

		public static bool isSlideScore(Def value)
		{
			if (Def.Slide != value)
			{
				return Def.ExSlide == value;
			}
			return true;
		}

		public static bool isBreakScore(Def value)
		{
			if (Def.Break != value && Def.BreakStar != value && Def.ExBreakTap != value && Def.BreakHold != value && Def.ExBreakHold != value && Def.BreakSlide != value && Def.ExBreakSlide != value)
			{
				return Def.ExBreakStar == value;
			}
			return true;
		}
	}
}
