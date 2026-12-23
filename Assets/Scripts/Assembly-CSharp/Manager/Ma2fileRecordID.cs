namespace Manager
{
	public class Ma2fileRecordID
	{
		private struct Ma2fileRecord_Data
		{
			public int enumValue;

			public string enumName;

			public string name;

			public NotesTypeID.Def typeId;

			public SlideType slideType;

			public int paramNum;

			public Ma2Category category;

			public int param2;

			public int param3;

			public int param4;

			public int param5;

			public int param6;

			public int param7;

			public int param8;

			public Ma2fileRecord_Data(int t_enumValue, string t_enumName, string t_name, NotesTypeID.Def t_typeId, SlideType t_slideType, int t_paramNum, Ma2Category t_category, int t_param2, int t_param3, int t_param4, int t_param5, int t_param6, int t_param7, int t_param8)
			{
				enumValue = t_enumValue;
				enumName = t_enumName;
				name = t_name;
				typeId = t_typeId;
				slideType = t_slideType;
				paramNum = t_paramNum;
				category = t_category;
				param2 = t_param2;
				param3 = t_param3;
				param4 = t_param4;
				param5 = t_param5;
				param6 = t_param6;
				param7 = t_param7;
				param8 = t_param8;
			}
		}

		public enum Def
		{
			Begin = 0,
			VERSION = 0,
			FES_MODE = 1,
			BPM_DEF = 2,
			MET_DEF = 3,
			RESOLUTION = 4,
			CLK_DEF = 5,
			COMPATIBLE_CODE = 6,
			BPM = 7,
			MET = 8,
			CLK = 9,
			SEF = 10,
			TAP = 11,
			BRK = 12,
			XTP = 13,
			HLD = 14,
			XHO = 15,
			STR = 16,
			BST = 17,
			XST = 18,
			TTP = 19,
			THO = 20,
			SI_ = 21,
			SCL = 22,
			SCR = 23,
			SUL = 24,
			SUR = 25,
			SSL = 26,
			SSR = 27,
			SV_ = 28,
			SXL = 29,
			SXR = 30,
			SLL = 31,
			SLR = 32,
			SF_ = 33,
			T_REC_TAP = 34,
			T_REC_BRK = 35,
			T_REC_XTP = 36,
			T_REC_HLD = 37,
			T_REC_XHO = 38,
			T_REC_STR = 39,
			T_REC_BST = 40,
			T_REC_XST = 41,
			T_REC_TTP = 42,
			T_REC_THO = 43,
			T_REC_SLD = 44,
			T_REC_ALL = 45,
			T_NUM_TAP = 46,
			T_NUM_BRK = 47,
			T_NUM_HLD = 48,
			T_NUM_SLD = 49,
			T_NUM_ALL = 50,
			T_JUDGE_TAP = 51,
			T_JUDGE_HLD = 52,
			T_JUDGE_SLD = 53,
			T_JUDGE_ALL = 54,
			NMTAP = 55,
			BRTAP = 56,
			EXTAP = 57,
			BXTAP = 58,
			NMHLD = 59,
			BRHLD = 60,
			EXHLD = 61,
			BXHLD = 62,
			NMSTR = 63,
			BRSTR = 64,
			EXSTR = 65,
			BXSTR = 66,
			NMTTP = 67,
			NMTHO = 68,
			NMSI_ = 69,
			BRSI_ = 70,
			EXSI_ = 71,
			BXSI_ = 72,
			CNSI_ = 73,
			NMSCL = 74,
			BRSCL = 75,
			EXSCL = 76,
			BXSCL = 77,
			CNSCL = 78,
			NMSCR = 79,
			BRSCR = 80,
			EXSCR = 81,
			BXSCR = 82,
			CNSCR = 83,
			NMSUL = 84,
			BRSUL = 85,
			EXSUL = 86,
			BXSUL = 87,
			CNSUL = 88,
			NMSUR = 89,
			BRSUR = 90,
			EXSUR = 91,
			BXSUR = 92,
			CNSUR = 93,
			NMSSL = 94,
			BRSSL = 95,
			EXSSL = 96,
			BXSSL = 97,
			CNSSL = 98,
			NMSSR = 99,
			BRSSR = 100,
			EXSSR = 101,
			BXSSR = 102,
			CNSSR = 103,
			NMSV_ = 104,
			BRSV_ = 105,
			EXSV_ = 106,
			BXSV_ = 107,
			CNSV_ = 108,
			NMSXL = 109,
			BRSXL = 110,
			EXSXL = 111,
			BXSXL = 112,
			CNSXL = 113,
			NMSXR = 114,
			BRSXR = 115,
			EXSXR = 116,
			BXSXR = 117,
			CNSXR = 118,
			NMSLL = 119,
			BRSLL = 120,
			EXSLL = 121,
			BXSLL = 122,
			CNSLL = 123,
			NMSLR = 124,
			BRSLR = 125,
			EXSLR = 126,
			BXSLR = 127,
			CNSLR = 128,
			NMSF_ = 129,
			BRSF_ = 130,
			EXSF_ = 131,
			BXSF_ = 132,
			CNSF_ = 133,
			TTM_EACHPAIRS = 134,
			TTM_SCR_TAP = 135,
			TTM_SCR_BRK = 136,
			TTM_SCR_HLD = 137,
			TTM_SCR_SLD = 138,
			TTM_SCR_ALL = 139,
			TTM_SCR_S = 140,
			TTM_SCR_SS = 141,
			TTM_RAT_ACV = 142,
			End = 143,
			Invalid = -1
		}

		private static readonly Ma2fileRecord_Data[] s_Ma2fileRecord_Data = new Ma2fileRecord_Data[143]
		{
			new Ma2fileRecord_Data(0, "VERSION", "バージョン", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 3, Ma2Category.MA2_Header, 0, 0, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(1, "FES_MODE", "宴モード", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Header, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(2, "BPM_DEF", "基本BPM", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 5, Ma2Category.MA2_Header, 1, 1, 1, 1, 1, -1, -1),
			new Ma2fileRecord_Data(3, "MET_DEF", "基本拍数", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 3, Ma2Category.MA2_Header, 2, 2, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(4, "RESOLUTION", "解像度", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Header, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(5, "CLK_DEF", "初期クリック", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Header, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(6, "COMPATIBLE_CODE", "互換コード", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Header, 0, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(7, "BPM", "BPM変更", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Composition, 2, 2, 1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(8, "MET", "拍変更", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 5, Ma2Category.MA2_Composition, 2, 2, 2, 2, -1, -1, -1),
			new Ma2fileRecord_Data(9, "CLK", "クリック音", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 3, Ma2Category.MA2_Composition, 2, 2, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(10, "SEF", "特殊演出", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Composition, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(11, "TAP", "タップ", NotesTypeID.Def.Begin, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(12, "BRK", "ブレイク", NotesTypeID.Def.Break, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(13, "XTP", "EXタップ", NotesTypeID.Def.ExTap, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(14, "HLD", "ホールド", NotesTypeID.Def.Hold, SlideType.Slide_INVALID, 5, Ma2Category.MA2_Note, 2, 2, 2, 2, -1, -1, -1),
			new Ma2fileRecord_Data(15, "XHO", "EXホールド", NotesTypeID.Def.ExHold, SlideType.Slide_INVALID, 5, Ma2Category.MA2_Note, 2, 2, 2, 2, -1, -1, -1),
			new Ma2fileRecord_Data(16, "STR", "☆", NotesTypeID.Def.Star, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(17, "BST", "ブレイク☆", NotesTypeID.Def.BreakStar, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(18, "XST", "EX☆", NotesTypeID.Def.ExStar, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(19, "TTP", "タッチタップ", NotesTypeID.Def.TouchTap, SlideType.Slide_INVALID, 7, Ma2Category.MA2_Note, 2, 2, 2, 3, 2, 4, -1),
			new Ma2fileRecord_Data(20, "THO", "タッチホールド", NotesTypeID.Def.TouchHold, SlideType.Slide_INVALID, 8, Ma2Category.MA2_Note, 2, 2, 2, 2, 3, 2, 4),
			new Ma2fileRecord_Data(21, "SI_", "スライド：直線", NotesTypeID.Def.Slide, SlideType.Slide_Straight, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(22, "SCL", "スライド：外周L", NotesTypeID.Def.Slide, SlideType.Slide_Circle_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(23, "SCR", "スライド：外周R", NotesTypeID.Def.Slide, SlideType.Slide_Circle_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(24, "SUL", "スライド：U字L", NotesTypeID.Def.Slide, SlideType.Slide_Curve_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(25, "SUR", "スライド：U字R", NotesTypeID.Def.Slide, SlideType.Slide_Curve_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(26, "SSL", "スライド：雷L", NotesTypeID.Def.Slide, SlideType.Slide_Thunder_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(27, "SSR", "スライド：雷R", NotesTypeID.Def.Slide, SlideType.Slide_Thunder_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(28, "SV_", "スライド：V字", NotesTypeID.Def.Slide, SlideType.Slide_Corner, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(29, "SXL", "スライド：〆字L", NotesTypeID.Def.Slide, SlideType.Slide_Bend_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(30, "SXR", "スライド：〆字R", NotesTypeID.Def.Slide, SlideType.Slide_Bend_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(31, "SLL", "スライド：L字L", NotesTypeID.Def.Slide, SlideType.Slide_Skip_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(32, "SLR", "スライド：L字R", NotesTypeID.Def.Slide, SlideType.Slide_Skip_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(33, "SF_", "スライド：扇", NotesTypeID.Def.Slide, SlideType.Slide_Fan, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(34, "T_REC_TAP", "レコード数(TAP)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(35, "T_REC_BRK", "レコード数(BRK)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(36, "T_REC_XTP", "レコード数(XTP)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(37, "T_REC_HLD", "レコード数(HLD)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(38, "T_REC_XHO", "レコード数(XHO)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(39, "T_REC_STR", "レコード数(STR)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(40, "T_REC_BST", "レコード数(BST)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(41, "T_REC_XST", "レコード数(XST)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(42, "T_REC_TTP", "レコード数(TTP)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(43, "T_REC_THO", "レコード数(THO)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(44, "T_REC_SLD", "レコード数(SLD)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(45, "T_REC_ALL", "レコード数(ALL)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(46, "T_NUM_TAP", "アクション回数(TAP)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(47, "T_NUM_BRK", "アクション回数(BRK)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(48, "T_NUM_HLD", "アクション回数(HLD)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(49, "T_NUM_SLD", "アクション回数(SLD)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(50, "T_NUM_ALL", "アクション回数(ALL)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(51, "T_JUDGE_TAP", "判定数(TAP)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(52, "T_JUDGE_HLD", "判定数(HLD)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(53, "T_JUDGE_SLD", "判定数(SLD)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(54, "T_JUDGE_ALL", "判定数(ALL)", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(55, "NMTAP", "通常タップ", NotesTypeID.Def.Begin, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(56, "BRTAP", "ブレイクタップ", NotesTypeID.Def.Break, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(57, "EXTAP", "EXタップ", NotesTypeID.Def.ExTap, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(58, "BXTAP", "EXブレイクタップ", NotesTypeID.Def.ExBreakTap, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(59, "NMHLD", "通常ホールド", NotesTypeID.Def.Hold, SlideType.Slide_INVALID, 5, Ma2Category.MA2_Note, 2, 2, 2, 2, -1, -1, -1),
			new Ma2fileRecord_Data(60, "BRHLD", "ブレイクホールド", NotesTypeID.Def.BreakHold, SlideType.Slide_INVALID, 5, Ma2Category.MA2_Note, 2, 2, 2, 2, -1, -1, -1),
			new Ma2fileRecord_Data(61, "EXHLD", "EXホールド", NotesTypeID.Def.ExHold, SlideType.Slide_INVALID, 5, Ma2Category.MA2_Note, 2, 2, 2, 2, -1, -1, -1),
			new Ma2fileRecord_Data(62, "BXHLD", "EXブレイクホールド", NotesTypeID.Def.ExBreakHold, SlideType.Slide_INVALID, 5, Ma2Category.MA2_Note, 2, 2, 2, 2, -1, -1, -1),
			new Ma2fileRecord_Data(63, "NMSTR", "通常☆", NotesTypeID.Def.Star, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(64, "BRSTR", "ブレイク☆", NotesTypeID.Def.BreakStar, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(65, "EXSTR", "EX☆", NotesTypeID.Def.ExStar, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(66, "BXSTR", "EXブレイク☆", NotesTypeID.Def.ExBreakStar, SlideType.Slide_INVALID, 4, Ma2Category.MA2_Note, 2, 2, 2, -1, -1, -1, -1),
			new Ma2fileRecord_Data(67, "NMTTP", "通常タッチタップ", NotesTypeID.Def.TouchTap, SlideType.Slide_INVALID, 7, Ma2Category.MA2_Note, 2, 2, 2, 3, 2, 4, -1),
			new Ma2fileRecord_Data(68, "NMTHO", "通常タッチホールド", NotesTypeID.Def.TouchHold, SlideType.Slide_INVALID, 8, Ma2Category.MA2_Note, 2, 2, 2, 2, 3, 2, 4),
			new Ma2fileRecord_Data(69, "NMSI_", "通常スライド：直線", NotesTypeID.Def.Slide, SlideType.Slide_Straight, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(70, "BRSI_", "ブレイクスライド：直線", NotesTypeID.Def.BreakSlide, SlideType.Slide_Straight, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(71, "EXSI_", "EXスライド：直線", NotesTypeID.Def.ExSlide, SlideType.Slide_Straight, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(72, "BXSI_", "EXブレイクスライド：直線", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Straight, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(73, "CNSI_", "接続スライド：直線", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Straight, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(74, "NMSCL", "通常スライド：外周L", NotesTypeID.Def.Slide, SlideType.Slide_Circle_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(75, "BRSCL", "ブレイクスライド：外周L", NotesTypeID.Def.BreakSlide, SlideType.Slide_Circle_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(76, "EXSCL", "EXスライド：外周L", NotesTypeID.Def.ExSlide, SlideType.Slide_Circle_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(77, "BXSCL", "EXブレイクスライド：外周L", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Circle_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(78, "CNSCL", "接続スライド：外周L", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Circle_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(79, "NMSCR", "通常スライド：外周R", NotesTypeID.Def.Slide, SlideType.Slide_Circle_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(80, "BRSCR", "ブレイクスライド：外周R", NotesTypeID.Def.BreakSlide, SlideType.Slide_Circle_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(81, "EXSCR", "EXスライド：外周R", NotesTypeID.Def.ExSlide, SlideType.Slide_Circle_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(82, "BXSCR", "EXブレイクスライド：外周R", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Circle_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(83, "CNSCR", "接続スライド：外周R", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Circle_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(84, "NMSUL", "通常スライド：U字L", NotesTypeID.Def.Slide, SlideType.Slide_Curve_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(85, "BRSUL", "ブレイクスライド：U字L", NotesTypeID.Def.BreakSlide, SlideType.Slide_Curve_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(86, "EXSUL", "EXスライド：U字L", NotesTypeID.Def.ExSlide, SlideType.Slide_Curve_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(87, "BXSUL", "EXブレイクスライド：U字L", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Curve_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(88, "CNSUL", "接続スライド：U字L", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Curve_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(89, "NMSUR", "通常スライド：U字R", NotesTypeID.Def.Slide, SlideType.Slide_Curve_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(90, "BRSUR", "ブレイクスライド：U字R", NotesTypeID.Def.BreakSlide, SlideType.Slide_Curve_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(91, "EXSUR", "EXスライド：U字R", NotesTypeID.Def.ExSlide, SlideType.Slide_Curve_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(92, "BXSUR", "EXブレイクスライド：U字R", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Curve_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(93, "CNSUR", "接続スライド：U字R", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Curve_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(94, "NMSSL", "通常スライド：雷L", NotesTypeID.Def.Slide, SlideType.Slide_Thunder_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(95, "BRSSL", "ブレイクスライド：雷L", NotesTypeID.Def.BreakSlide, SlideType.Slide_Thunder_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(96, "EXSSL", "EXスライド：雷L", NotesTypeID.Def.ExSlide, SlideType.Slide_Thunder_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(97, "BXSSL", "EXブレイクスライド：雷L", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Thunder_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(98, "CNSSL", "接続スライド：雷L", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Thunder_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(99, "NMSSR", "通常スライド：雷R", NotesTypeID.Def.Slide, SlideType.Slide_Thunder_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(100, "BRSSR", "ブレイクスライド：雷R", NotesTypeID.Def.BreakSlide, SlideType.Slide_Thunder_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(101, "EXSSR", "EXスライド：雷R", NotesTypeID.Def.ExSlide, SlideType.Slide_Thunder_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(102, "BXSSR", "EXブレイクスライド：雷R", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Thunder_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(103, "CNSSR", "接続スライド：雷R", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Thunder_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(104, "NMSV_", "通常スライド：V字", NotesTypeID.Def.Slide, SlideType.Slide_Corner, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(105, "BRSV_", "ブレイクスライド：V字", NotesTypeID.Def.BreakSlide, SlideType.Slide_Corner, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(106, "EXSV_", "EXスライド：V字", NotesTypeID.Def.ExSlide, SlideType.Slide_Corner, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(107, "BXSV_", "EXブレイクスライド：V字", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Corner, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(108, "CNSV_", "接続スライド：V字", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Corner, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(109, "NMSXL", "通常スライド：〆字L", NotesTypeID.Def.Slide, SlideType.Slide_Bend_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(110, "BRSXL", "ブレイクスライド：〆字L", NotesTypeID.Def.BreakSlide, SlideType.Slide_Bend_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(111, "EXSXL", "EXスライド：〆字L", NotesTypeID.Def.ExSlide, SlideType.Slide_Bend_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(112, "BXSXL", "EXブレイクスライド：〆字L", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Bend_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(113, "CNSXL", "接続スライド：〆字L", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Bend_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(114, "NMSXR", "通常スライド：〆字R", NotesTypeID.Def.Slide, SlideType.Slide_Bend_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(115, "BRSXR", "ブレイクスライド：〆字R", NotesTypeID.Def.BreakSlide, SlideType.Slide_Bend_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(116, "EXSXR", "EXスライド：〆字R", NotesTypeID.Def.ExSlide, SlideType.Slide_Bend_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(117, "BXSXR", "EXブレイクスライド：〆字R", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Bend_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(118, "CNSXR", "接続スライド：〆字R", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Bend_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(119, "NMSLL", "通常スライド：L字L", NotesTypeID.Def.Slide, SlideType.Slide_Skip_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(120, "BRSLL", "ブレイクスライド：L字L", NotesTypeID.Def.BreakSlide, SlideType.Slide_Skip_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(121, "EXSLL", "EXスライド：L字L", NotesTypeID.Def.ExSlide, SlideType.Slide_Skip_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(122, "BXSLL", "EXブレイクスライド：L字L", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Skip_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(123, "CNSLL", "接続スライド：L字L", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Skip_L, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(124, "NMSLR", "通常スライド：L字R", NotesTypeID.Def.Slide, SlideType.Slide_Skip_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(125, "BRSLR", "ブレイクスライド：L字R", NotesTypeID.Def.BreakSlide, SlideType.Slide_Skip_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(126, "EXSLR", "EXスライド：L字R", NotesTypeID.Def.ExSlide, SlideType.Slide_Skip_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(127, "BXSLR", "EXブレイクスライド：L字R", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Skip_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(128, "CNSLR", "接続スライド：L字R", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Skip_R, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(129, "NMSF_", "通常スライド：扇", NotesTypeID.Def.Slide, SlideType.Slide_Fan, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(130, "BRSF_", "ブレイクスライド：扇", NotesTypeID.Def.BreakSlide, SlideType.Slide_Fan, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(131, "EXSF_", "EXスライド：扇", NotesTypeID.Def.ExSlide, SlideType.Slide_Fan, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(132, "BXSF_", "EXブレイクスライド：扇", NotesTypeID.Def.ExBreakSlide, SlideType.Slide_Fan, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(133, "CNSF_", "接続スライド：扇", NotesTypeID.Def.ConnectSlide, SlideType.Slide_Fan, 7, Ma2Category.MA2_Note, 2, 2, 2, 2, 2, 2, -1),
			new Ma2fileRecord_Data(134, "TTM_EACHPAIRS", "eachペア数", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(135, "TTM_SCR_TAP", "TAPスコア", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(136, "TTM_SCR_BRK", "BREAKスコア", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(137, "TTM_SCR_HLD", "HOLDスコア", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(138, "TTM_SCR_SLD", "スライドスコア", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(139, "TTM_SCR_ALL", "合計スコア", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(140, "TTM_SCR_S", "RankSスコア", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(141, "TTM_SCR_SS", "TTM_SCR_SS", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1),
			new Ma2fileRecord_Data(142, "TTM_RAT_ACV", "TTM_RAT_ACV", NotesTypeID.Def.Invalid, SlideType.Slide_INVALID, 2, Ma2Category.MA2_Total, 2, -1, -1, -1, -1, -1, -1)
		};

		private Def _value;

		public static Def findID(string enumName)
		{
			for (int i = 0; i < 143; i++)
			{
				if (s_Ma2fileRecord_Data[i].enumName == enumName)
				{
					return (Def)i;
				}
			}
			return Def.Invalid;
		}

		public Ma2fileRecordID(Def val = Def.Invalid)
		{
			_value = val;
		}

		public Ma2fileRecordID(Ma2fileRecordID val)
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

		public static Ma2fileRecordID operator ++(Ma2fileRecordID val)
		{
			Ma2fileRecordID ma2fileRecordID = new Ma2fileRecordID(val);
			ma2fileRecordID._value++;
			return ma2fileRecordID;
		}

		public static Ma2fileRecordID operator --(Ma2fileRecordID val)
		{
			Ma2fileRecordID ma2fileRecordID = new Ma2fileRecordID(val);
			ma2fileRecordID._value--;
			return ma2fileRecordID;
		}

		public static bool operator ==(Ma2fileRecordID l, Ma2fileRecordID r)
		{
			return l._value == r._value;
		}

		public static bool operator !=(Ma2fileRecordID l, Ma2fileRecordID r)
		{
			return l._value != r._value;
		}

		public static bool operator <(Ma2fileRecordID l, Ma2fileRecordID r)
		{
			return l._value < r._value;
		}

		public static bool operator <=(Ma2fileRecordID l, Ma2fileRecordID r)
		{
			return l._value <= r._value;
		}

		public static bool operator >(Ma2fileRecordID l, Ma2fileRecordID r)
		{
			return l._value > r._value;
		}

		public static bool operator >=(Ma2fileRecordID l, Ma2fileRecordID r)
		{
			return l._value >= r._value;
		}

		public override bool Equals(object o)
		{
			return (Ma2fileRecordID)o == this;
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
				_value = Def.TTM_RAT_ACV;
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
			if (num >= 143)
			{
				num = 142;
			}
			return num;
		}

		public int getEnumValue()
		{
			if (isValid())
			{
				return s_Ma2fileRecord_Data[(int)_value].enumValue;
			}
			return 0;
		}

		public string getEnumName()
		{
			if (isValid())
			{
				return s_Ma2fileRecord_Data[(int)_value].enumName;
			}
			return "";
		}

		public string getName()
		{
			if (isValid())
			{
				return s_Ma2fileRecord_Data[(int)_value].name;
			}
			return "";
		}

		public NotesTypeID.Def getNotesTypeId()
		{
			if (isValid())
			{
				return s_Ma2fileRecord_Data[(int)_value].typeId;
			}
			return NotesTypeID.Def.Invalid;
		}

		public SlideType getSlideType()
		{
			if (isValid())
			{
				return s_Ma2fileRecord_Data[(int)_value].slideType;
			}
			return SlideType.Slide_INVALID;
		}

		public int getParamNum()
		{
			if (isValid())
			{
				return s_Ma2fileRecord_Data[(int)_value].paramNum;
			}
			return 0;
		}

		public bool isValid()
		{
			if (Def.Begin <= _value)
			{
				return _value < Def.End;
			}
			return false;
		}

		public Ma2Category getCategory()
		{
			if (isValid())
			{
				return s_Ma2fileRecord_Data[(int)_value].category;
			}
			return Ma2Category.MA2_INVALID;
		}

		public Ma2fileParamID.Def getParam2()
		{
			if (isValid())
			{
				return (Ma2fileParamID.Def)s_Ma2fileRecord_Data[(int)_value].param2;
			}
			return Ma2fileParamID.Def.Invalid;
		}

		public Ma2fileParamID.Def getParam3()
		{
			if (isValid())
			{
				return (Ma2fileParamID.Def)s_Ma2fileRecord_Data[(int)_value].param3;
			}
			return Ma2fileParamID.Def.Invalid;
		}

		public Ma2fileParamID.Def getParam4()
		{
			if (isValid())
			{
				return (Ma2fileParamID.Def)s_Ma2fileRecord_Data[(int)_value].param4;
			}
			return Ma2fileParamID.Def.Invalid;
		}

		public Ma2fileParamID.Def getParam5()
		{
			if (isValid())
			{
				return (Ma2fileParamID.Def)s_Ma2fileRecord_Data[(int)_value].param5;
			}
			return Ma2fileParamID.Def.Invalid;
		}

		public Ma2fileParamID.Def getParam6()
		{
			if (isValid())
			{
				return (Ma2fileParamID.Def)s_Ma2fileRecord_Data[(int)_value].param6;
			}
			return Ma2fileParamID.Def.Invalid;
		}

		public Ma2fileParamID.Def getParam7()
		{
			if (isValid())
			{
				return (Ma2fileParamID.Def)s_Ma2fileRecord_Data[(int)_value].param7;
			}
			return Ma2fileParamID.Def.Invalid;
		}

		public Ma2fileParamID.Def getParam8()
		{
			if (isValid())
			{
				return (Ma2fileParamID.Def)s_Ma2fileRecord_Data[(int)_value].param8;
			}
			return Ma2fileParamID.Def.Invalid;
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
