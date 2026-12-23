namespace Manager
{
	public class Ma2fileParamID
	{
		private struct Ma2fileParam_Data
		{
			public int enumValue;

			public string enumName;

			public string name;

			public int availableStrFlag;

			public int availableIntFlag;

			public int availableFloatFlag;

			public int availableSensorFlag;

			public int availableNotesSizeFlag;

			public Ma2fileParam_Data(int t_enumValue, string t_enumName, string t_name, int t_availableStrFlag, int t_availableIntFlag, int t_availableFloatFlag, int t_availableSensorFlag, int t_availableNotesSizeFlag)
			{
				enumValue = t_enumValue;
				enumName = t_enumName;
				name = t_name;
				availableStrFlag = t_availableStrFlag;
				availableIntFlag = t_availableIntFlag;
				availableFloatFlag = t_availableFloatFlag;
				availableSensorFlag = t_availableSensorFlag;
				availableNotesSizeFlag = t_availableNotesSizeFlag;
			}
		}

		public enum Def
		{
			Begin = 0,
			STRING = 0,
			FLOAT = 1,
			INT = 2,
			SENSOR = 3,
			NOTESSIZE = 4,
			End = 5,
			Invalid = -1
		}

		private static readonly Ma2fileParam_Data[] s_Ma2fileParam_Data = new Ma2fileParam_Data[5]
		{
			new Ma2fileParam_Data(0, "STRING", "文字列", 1, 0, 0, 0, 0),
			new Ma2fileParam_Data(1, "FLOAT", "小数点", 0, 0, 1, 0, 0),
			new Ma2fileParam_Data(2, "INT", "整数", 0, 1, 0, 0, 0),
			new Ma2fileParam_Data(3, "SENSOR", "センサー", 1, 0, 0, 1, 0),
			new Ma2fileParam_Data(4, "NOTESSIZE", "ノーツサイズ", 1, 0, 0, 0, 1)
		};

		private Def _value;

		public static Def findID(string enumName)
		{
			for (int i = 0; i < 5; i++)
			{
				if (s_Ma2fileParam_Data[i].enumName == enumName)
				{
					return (Def)i;
				}
			}
			return Def.Invalid;
		}

		public Ma2fileParamID(Def val = Def.Invalid)
		{
			_value = val;
		}

		public Ma2fileParamID(Ma2fileParamID val)
		{
			_value = val._value;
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

		public static Ma2fileParamID operator ++(Ma2fileParamID val)
		{
			Ma2fileParamID ma2fileParamID = new Ma2fileParamID(val);
			ma2fileParamID._value++;
			return ma2fileParamID;
		}

		public static Ma2fileParamID operator --(Ma2fileParamID val)
		{
			Ma2fileParamID ma2fileParamID = new Ma2fileParamID(val);
			ma2fileParamID._value--;
			return ma2fileParamID;
		}

		public static bool operator ==(Ma2fileParamID l, Ma2fileParamID r)
		{
			return l._value == r._value;
		}

		public static bool operator !=(Ma2fileParamID l, Ma2fileParamID r)
		{
			return l._value != r._value;
		}

		public static bool operator <(Ma2fileParamID l, Ma2fileParamID r)
		{
			return l._value < r._value;
		}

		public static bool operator <=(Ma2fileParamID l, Ma2fileParamID r)
		{
			return l._value <= r._value;
		}

		public static bool operator >(Ma2fileParamID l, Ma2fileParamID r)
		{
			return l._value > r._value;
		}

		public static bool operator >=(Ma2fileParamID l, Ma2fileParamID r)
		{
			return l._value >= r._value;
		}

		public override bool Equals(object o)
		{
			return (Ma2fileParamID)o == this;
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
				_value = Def.NOTESSIZE;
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
			if (num >= 5)
			{
				num = 4;
			}
			return num;
		}

		public int getEnumValue()
		{
			if (isValid())
			{
				return s_Ma2fileParam_Data[(int)_value].enumValue;
			}
			return 0;
		}

		public string getEnumName()
		{
			if (isValid())
			{
				return s_Ma2fileParam_Data[(int)_value].enumName;
			}
			return "";
		}

		public string getName()
		{
			if (isValid())
			{
				return s_Ma2fileParam_Data[(int)_value].name;
			}
			return "";
		}

		public bool isAvailableStr()
		{
			if (isValid())
			{
				return s_Ma2fileParam_Data[(int)_value].availableStrFlag == 1;
			}
			return false;
		}

		public bool isAvailableInt()
		{
			if (isValid())
			{
				return s_Ma2fileParam_Data[(int)_value].availableIntFlag == 1;
			}
			return false;
		}

		public bool isAvailableFloat()
		{
			if (isValid())
			{
				return s_Ma2fileParam_Data[(int)_value].availableFloatFlag == 1;
			}
			return false;
		}

		public bool isAvailableSensor()
		{
			if (isValid())
			{
				return s_Ma2fileParam_Data[(int)_value].availableSensorFlag == 1;
			}
			return false;
		}

		public bool isAvailableNoteSize()
		{
			if (isValid())
			{
				return s_Ma2fileParam_Data[(int)_value].availableNotesSizeFlag == 1;
			}
			return false;
		}

		public bool isValid()
		{
			if (Def.Begin <= _value)
			{
				return _value < Def.End;
			}
			return false;
		}

		public override string ToString()
		{
			if (!isValid())
			{
				return "INVALID";
			}
			return getEnumName();
		}
	}
}
