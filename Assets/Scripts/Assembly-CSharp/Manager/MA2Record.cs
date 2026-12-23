using System.Collections.Generic;

namespace Manager
{
	public class MA2Record
	{
		private static readonly string[] tag_touchSensorType = new string[5] { "B", "C", "E", "A", "D" };

		private static readonly string[] tag_noteSize = new string[2] { "M1", "L1" };

		public Ma2fileRecordID.Def _recID;

		public List<string> _str = new List<string>();

		private static readonly string[] tagTotal = new string[30]
		{
			"T_REC_TAP", "T_REC_BRK", "T_REC_XTP", "T_REC_HLD", "T_REC_XHO", "T_REC_STR", "T_REC_BST", "T_REC_XST", "T_REC_TTP", "T_REC_THO",
			"T_REC_SLD", "T_REC_ALL", "T_NUM_TAP", "T_NUM_BRK", "T_NUM_HLD", "T_NUM_SLD", "T_NUM_ALL", "T_JUDGE_TAP", "T_JUDGE_HLD", "T_JUDGE_SLD",
			"T_JUDGE_ALL", "TTM_EACHPAIRS", "TTM_SCR_TAP", "TTM_SCR_BRK", "TTM_SCR_HLD", "TTM_SCR_SLD", "TTM_SCR_ALL", "TTM_SCR_S", "TTM_SCR_SS", "TTM_RAT_ACV"
		};

		public static void static_assert()
		{
		}

		public MA2Record()
		{
			init("");
		}

		public MA2Record(string src)
		{
			init(src);
		}

		public bool init(string str)
		{
			_recID = Ma2fileRecordID.Def.Invalid;
			_str.Clear();
			if (string.IsNullOrEmpty(str))
			{
				return false;
			}
			int num = 0;
			int num2;
			while (true)
			{
				num2 = str.IndexOf("\t", num);
				if (num2 < 0)
				{
					break;
				}
				_str.Add(str.Substring(num, num2 - num));
				num = num2 + "\t".Length;
			}
			num2 = str.IndexOf("\n", num);
			if (num2 >= 0)
			{
				_str.Add(str.Substring(num, num2 - num));
			}
			else
			{
				_str.Add(str.Substring(num, str.Length - num));
			}
			if (_str.Count == 0)
			{
				return false;
			}
			_recID = ma2tag2Rec(_str[0]);
			return _recID.isValid();
		}

		public string getBase()
		{
			string text = string.Empty;
			for (int i = 0; i < _str.Count; i++)
			{
				text += _str[i];
				if (i == _str.Count - 1)
				{
					break;
				}
				text += "\t";
			}
			return text;
		}

		public Ma2fileRecordID.Def getType()
		{
			return _recID;
		}

		public string getStr(uint index)
		{
			if (index >= _str.Count)
			{
				return "";
			}
			return _str[(int)index];
		}

		public int getS32(uint index)
		{
			return getS32(index, 0);
		}

		public int getS32(uint index, int defaultVal)
		{
			if (index >= _str.Count)
			{
				return defaultVal;
			}
			Ma2fileParamID.Def paramIDFromRec = getParamIDFromRec(_recID, (int)index);
			if (!paramIDFromRec.isValid())
			{
				return defaultVal;
			}
			if (paramIDFromRec.isAvailableInt())
			{
				if (_str[(int)index].Length == 0)
				{
					return defaultVal;
				}
				if (!int.TryParse(_str[(int)index], out var result))
				{
					return 0;
				}
				return result;
			}
			if (paramIDFromRec.isAvailableSensor())
			{
				return (int)ma2tag2TouchSensorType(_str[(int)index]);
			}
			if (paramIDFromRec.isAvailableNoteSize())
			{
				return (int)ma2tag2NoteSize(_str[(int)index]);
			}
			return defaultVal;
		}

		public float getF32(uint index)
		{
			if (index >= _str.Count)
			{
				return 0f;
			}
			Ma2fileParamID.Def paramIDFromRec = getParamIDFromRec(_recID, (int)index);
			if (!paramIDFromRec.isValid())
			{
				return 0f;
			}
			if (!paramIDFromRec.isAvailableFloat())
			{
				return 0f;
			}
			if (_str[(int)index].Length == 0)
			{
				return 0f;
			}
			if (!float.TryParse(_str[(int)index], out var result))
			{
				return 0f;
			}
			return result;
		}

		public int getBar()
		{
			return getS32(1u);
		}

		public int getGrid()
		{
			return getS32(2u);
		}

		public int getPos()
		{
			return getS32(3u);
		}

		public int getHoldLen()
		{
			return getS32(4u);
		}

		public TouchSensorType getTouchTapSensorType()
		{
			return ma2tag2TouchSensorType(getStr(4u));
		}

		public TouchSensorType getTouchHoldSensorType()
		{
			return ma2tag2TouchSensorType(getStr(5u));
		}

		public TouchEffectType getTouchTapEffType()
		{
			return ma2tag2TouchEffType(getS32(5u, -1));
		}

		public TouchEffectType getTouchHoldEffType()
		{
			return ma2tag2TouchEffType(getS32(6u, -1));
		}

		public NoteSize getTouchTapNoteSize()
		{
			return ma2tag2NoteSize(getStr(6u));
		}

		public NoteSize getTouchHoldNoteSize()
		{
			return ma2tag2NoteSize(getStr(7u));
		}

		public int getSlideWaitLen()
		{
			return getS32(4u);
		}

		public int getSlideShootLen()
		{
			return getS32(5u);
		}

		public int getSlideEndPos()
		{
			return getS32(6u);
		}

		public uint OLD_getSlideLen()
		{
			return (uint)getS32(4u);
		}

		public uint OLD_getSlideEndPos()
		{
			return (uint)getS32(5u);
		}

		public int getTotalNum()
		{
			return getS32(1u);
		}

		public static bool operator <(MA2Record me, MA2Record other)
		{
			if (me.getS32(1u) != other.getS32(1u))
			{
				return me.getS32(1u) < other.getS32(1u);
			}
			if (me.getS32(2u) != other.getS32(2u))
			{
				return me.getS32(2u) < other.getS32(2u);
			}
			if (me.getS32(3u) != other.getS32(3u))
			{
				return me.getS32(3u) < other.getS32(3u);
			}
			if (me.getS32(4u) != other.getS32(4u))
			{
				return me.getS32(4u) < other.getS32(4u);
			}
			if (me.getType() != other.getType())
			{
				return me.getType() < other.getType();
			}
			if (me.getS32(5u) != other.getS32(5u))
			{
				return me.getS32(5u) < other.getS32(5u);
			}
			if (me.getS32(6u) != other.getS32(6u))
			{
				return me.getS32(6u) < other.getS32(6u);
			}
			if (me.getS32(7u) != other.getS32(7u))
			{
				return me.getS32(7u) < other.getS32(7u);
			}
			return false;
		}

		public static bool operator >(MA2Record me, MA2Record other)
		{
			if (me.getS32(1u) != other.getS32(1u))
			{
				return me.getS32(1u) > other.getS32(1u);
			}
			if (me.getS32(2u) != other.getS32(2u))
			{
				return me.getS32(2u) > other.getS32(2u);
			}
			if (me.getS32(3u) != other.getS32(3u))
			{
				return me.getS32(3u) > other.getS32(3u);
			}
			if (me.getS32(4u) != other.getS32(4u))
			{
				return me.getS32(4u) > other.getS32(4u);
			}
			if (me.getType() != other.getType())
			{
				return me.getType() > other.getType();
			}
			if (me.getS32(5u) != other.getS32(5u))
			{
				return me.getS32(5u) > other.getS32(5u);
			}
			if (me.getS32(6u) != other.getS32(6u))
			{
				return me.getS32(6u) > other.getS32(6u);
			}
			if (me.getS32(7u) != other.getS32(7u))
			{
				return me.getS32(7u) > other.getS32(7u);
			}
			return false;
		}

		public static bool operator ==(MA2Record me, MA2Record other)
		{
			if (me.getS32(0u) != other.getS32(0u))
			{
				return false;
			}
			if (me.getS32(1u) != other.getS32(1u))
			{
				return false;
			}
			if (me.getS32(2u) != other.getS32(2u))
			{
				return false;
			}
			if (me.getS32(3u) != other.getS32(3u))
			{
				return false;
			}
			if (me.getS32(4u) != other.getS32(4u))
			{
				return false;
			}
			if (me.getS32(5u) != other.getS32(5u))
			{
				return false;
			}
			if (me.getS32(6u) != other.getS32(6u))
			{
				return false;
			}
			if (me.getS32(7u) != other.getS32(7u))
			{
				return false;
			}
			return true;
		}

		public static bool operator !=(MA2Record me, MA2Record other)
		{
			return !(me == other);
		}

		public override bool Equals(object o)
		{
			return (MA2Record)o == this;
		}

		public override int GetHashCode()
		{
			return _str.GetHashCode();
		}

		private static Ma2fileParamID.Def getParamIDFromRec(Ma2fileRecordID.Def rec, int index)
		{
			Ma2fileParamID.Def result = Ma2fileParamID.Def.Invalid;
			if (!rec.isValid())
			{
				return result;
			}
			if (index < 0 || index >= rec.getParamNum())
			{
				return result;
			}
			switch (index)
			{
			case 0:
				result = Ma2fileParamID.Def.Begin;
				break;
			case 1:
				result = rec.getParam2();
				break;
			case 2:
				result = rec.getParam3();
				break;
			case 3:
				result = rec.getParam4();
				break;
			case 4:
				result = rec.getParam5();
				break;
			case 5:
				result = rec.getParam6();
				break;
			case 6:
				result = rec.getParam7();
				break;
			case 7:
				result = rec.getParam8();
				break;
			}
			return result;
		}

		private static Ma2fileRecordID.Def ma2tag2Rec(string tag)
		{
			return Ma2fileRecordID.findID(tag);
		}

		private static TouchSensorType ma2tag2TouchSensorType(string tag)
		{
			if (tag.Length == 0)
			{
				return TouchSensorType.B;
			}
			for (int i = 0; i < 5; i++)
			{
				if (tag_touchSensorType[i] == tag)
				{
					return (TouchSensorType)i;
				}
			}
			return TouchSensorType.B;
		}

		private static TouchEffectType ma2tag2TouchEffType(int effType)
		{
			if (effType <= -1 || 2 <= effType)
			{
				return TouchEffectType.None;
			}
			return (TouchEffectType)effType;
		}

		private static NoteSize ma2tag2NoteSize(string tag)
		{
			if (tag.Length == 0)
			{
				return NoteSize.M1;
			}
			for (int i = 0; i < 2; i++)
			{
				if (tag_noteSize[i] == tag)
				{
					return (NoteSize)i;
				}
			}
			return NoteSize.M1;
		}

		public static string ma2_VERSION(int rom_major, int rom_minor, int rom_release, int conv_major, int conv_minor, int conv_release)
		{
			return $"VERSION\t{rom_major}.{rom_minor:00}.{rom_release:00}\t{conv_major}.{conv_minor:00}.{conv_release:00}\n";
		}

		public static string ma2_FES_MODE(bool isFesMode)
		{
			return $"FES_MODE\t{(isFesMode ? 1 : 0)}\n";
		}

		public static string ma2_BPM_DEF(float firstBPM, float defaultBPM, float maxBPM, float minBPM)
		{
			return $"BPM_DEF\t{firstBPM,7:0.000}\t{defaultBPM,7:0.000}\t{maxBPM,7:0.000}\t{minBPM,7:0.000}\n";
		}

		public static string ma2_MET_DEF(uint denomi, uint num)
		{
			return $"MET_DEF\t{denomi}\t{num}\n";
		}

		public static string ma2_RESOLUTION(uint resolution)
		{
			return $"RESOLUTION\t{resolution}\n";
		}

		public static string ma2_CLK_DEF(uint clickFirst)
		{
			return $"CLK_DEF\t{clickFirst}\n";
		}

		public static string ma2_COMPATIBLE_CODE(string code)
		{
			return $"COMPATIBLE_CODE\t{code}\n";
		}

		public static string ma2_BPM(int bar, int grid, float bpm)
		{
			return $"BPM\t{bar}\t{grid}\t{bpm,7:0.000}\n";
		}

		public static string ma2_MET(int bar, int beat, uint denomi, uint num)
		{
			return $"MET\t{bar}\t{beat}\t{denomi}\t{num}\n";
		}

		public static string ma2_CLK(int bar, int beat)
		{
			return $"CLK\t{bar}\t{beat}\n";
		}

		public static string ma2_TAP(int bar, int beat, int pos)
		{
			return $"TAP\t{bar}\t{beat}\t{pos}\n";
		}

		public static string ma2_BRK(int bar, int beat, int pos)
		{
			return $"BRK\t{bar}\t{beat}\t{pos}\n";
		}

		public static string ma2_XTP(int bar, int beat, int pos)
		{
			return $"XTP\t{bar}\t{beat}\t{pos}\n";
		}

		public static string ma2_HLD(int bar, int beat, int pos, int len)
		{
			return $"HLD\t{bar}\t{beat}\t{pos}\t{len}\n";
		}

		public static string ma2_XHO(int bar, int beat, int pos, int len)
		{
			return $"XHO\t{bar}\t{beat}\t{pos}\t{len}\n";
		}

		public static string ma2_STR(int bar, int beat, int pos)
		{
			return $"STR\t{bar}\t{beat}\t{pos}\n";
		}

		public static string ma2_BST(int bar, int beat, int pos)
		{
			return $"BST\t{bar}\t{beat}\t{pos}\n";
		}

		public static string ma2_XST(int bar, int beat, int pos)
		{
			return $"XST\t{bar}\t{beat}\t{pos}\n";
		}

		public static string ma2_TTP(int bar, int beat, int pos, TouchSensorType sensor, TouchEffectType effType, NoteSize noteSize)
		{
			return $"TTP\t{bar}\t{beat}\t{pos}\t{tag_touchSensorType[(int)sensor]}\t{(int)effType}\t{tag_noteSize[(int)noteSize]}\n";
		}

		public static string ma2_THO(int bar, int beat, int pos, int len, TouchSensorType sensor, TouchEffectType effType, NoteSize noteSize)
		{
			return $"THO\t{bar}\t{beat}\t{pos}\t{len}\t{tag_touchSensorType[(int)sensor]}\t{(int)effType}\t{tag_noteSize[(int)noteSize]}\n";
		}

		public static string ma2_SLD(int bar, int beat, int pos, int waitLen, int shootLen, int targetNote, Ma2fileRecordID.Def type)
		{
			if (type < Ma2fileRecordID.Def.SI_)
			{
				return string.Empty;
			}
			return $"{type.getEnumName()}\t{bar}\t{beat}\t{pos}\t{waitLen}\t{shootLen}\t{targetNote}\n";
		}

		public static string ma2_XXTAP(int bar, int beat, int pos, Ma2fileRecordID.Def type)
		{
			return $"{type.getEnumName()}\t{bar}\t{beat}\t{pos}\n";
		}

		public static string ma2_XXHLD(int bar, int beat, int pos, int len, Ma2fileRecordID.Def type)
		{
			return $"{type.getEnumName()}\t{bar}\t{beat}\t{pos}\t{len}\n";
		}

		public static string ma2_XXSTR(int bar, int beat, int pos, Ma2fileRecordID.Def type)
		{
			return $"{type.getEnumName()}\t{bar}\t{beat}\t{pos}\n";
		}

		public static string ma2_XXTTP(int bar, int beat, int pos, TouchSensorType sensor, TouchEffectType effType, NoteSize noteSize, Ma2fileRecordID.Def type)
		{
			return $"{type.getEnumName()}\t{bar}\t{beat}\t{pos}\t{tag_touchSensorType[(int)sensor]}\t{(int)effType}\t{tag_noteSize[(int)noteSize]}\n";
		}

		public static string ma2_XXTHO(int bar, int beat, int pos, int len, TouchSensorType sensor, TouchEffectType effType, NoteSize noteSize, Ma2fileRecordID.Def type)
		{
			return $"{type.getEnumName()}\t{bar}\t{beat}\t{pos}\t{len}\t{tag_touchSensorType[(int)sensor]}\t{(int)effType}\t{tag_noteSize[(int)noteSize]}\n";
		}

		public static string ma2_XXSLD(int bar, int beat, int pos, int waitLen, int shootLen, int targetNote, Ma2fileRecordID.Def type)
		{
			if (type < Ma2fileRecordID.Def.NMSI_ || type > Ma2fileRecordID.Def.CNSF_)
			{
				return string.Empty;
			}
			return $"{type.getEnumName()}\t{bar}\t{beat}\t{pos}\t{waitLen}\t{shootLen}\t{targetNote}\n";
		}

		public static string ma2_TOTAL(TotalType_MA2 kind, uint data)
		{
			return $"{tagTotal[(int)kind]}\t{data}\n";
		}
	}
}
