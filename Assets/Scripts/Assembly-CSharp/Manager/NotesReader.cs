using System;
using System.Collections.Generic;
using System.Linq;
using MAI2.Util;
using Note;
using UnityEngine;

namespace Manager
{
	public class NotesReader
	{
		private class BarData2
		{
			public BarData barData = new BarData();

			public MeterChangeData meterData = new MeterChangeData();
		}

		private readonly int[,] _mirrorPos = new int[4, 8]
		{
			{ 0, 1, 2, 3, 4, 5, 6, 7 },
			{ 7, 6, 5, 4, 3, 2, 1, 0 },
			{ 3, 2, 1, 0, 7, 6, 5, 4 },
			{ 4, 5, 6, 7, 0, 1, 2, 3 }
		};

		private readonly int[,] _mirrorPosTouchE = new int[4, 8]
		{
			{ 0, 1, 2, 3, 4, 5, 6, 7 },
			{ 0, 7, 6, 5, 4, 3, 2, 1 },
			{ 4, 3, 2, 1, 0, 7, 6, 5 },
			{ 4, 5, 6, 7, 0, 1, 2, 3 }
		};

		private readonly SlideType[,] mirrorSlide = new SlideType[4, 14]
		{
			{
				SlideType.Slide_None,
				SlideType.Slide_Straight,
				SlideType.Slide_Circle_L,
				SlideType.Slide_Circle_R,
				SlideType.Slide_Curve_L,
				SlideType.Slide_Curve_R,
				SlideType.Slide_Thunder_L,
				SlideType.Slide_Thunder_R,
				SlideType.Slide_Corner,
				SlideType.Slide_Bend_L,
				SlideType.Slide_Bend_R,
				SlideType.Slide_Skip_L,
				SlideType.Slide_Skip_R,
				SlideType.Slide_Fan
			},
			{
				SlideType.Slide_None,
				SlideType.Slide_Straight,
				SlideType.Slide_Circle_R,
				SlideType.Slide_Circle_L,
				SlideType.Slide_Curve_R,
				SlideType.Slide_Curve_L,
				SlideType.Slide_Thunder_R,
				SlideType.Slide_Thunder_L,
				SlideType.Slide_Corner,
				SlideType.Slide_Bend_R,
				SlideType.Slide_Bend_L,
				SlideType.Slide_Skip_R,
				SlideType.Slide_Skip_L,
				SlideType.Slide_Fan
			},
			{
				SlideType.Slide_None,
				SlideType.Slide_Straight,
				SlideType.Slide_Circle_R,
				SlideType.Slide_Circle_L,
				SlideType.Slide_Curve_R,
				SlideType.Slide_Curve_L,
				SlideType.Slide_Thunder_R,
				SlideType.Slide_Thunder_L,
				SlideType.Slide_Corner,
				SlideType.Slide_Bend_R,
				SlideType.Slide_Bend_L,
				SlideType.Slide_Skip_R,
				SlideType.Slide_Skip_L,
				SlideType.Slide_Fan
			},
			{
				SlideType.Slide_None,
				SlideType.Slide_Straight,
				SlideType.Slide_Circle_L,
				SlideType.Slide_Circle_R,
				SlideType.Slide_Curve_L,
				SlideType.Slide_Curve_R,
				SlideType.Slide_Thunder_L,
				SlideType.Slide_Thunder_R,
				SlideType.Slide_Corner,
				SlideType.Slide_Bend_L,
				SlideType.Slide_Bend_R,
				SlideType.Slide_Skip_L,
				SlideType.Slide_Skip_R,
				SlideType.Slide_Fan
			}
		};

		protected int _playerID;

		protected LoadType _loadType;

		protected NotesHeader _header = new NotesHeader();

		protected NotesComposition _composition = new NotesComposition();

		protected NotesData _note = new NotesData();

		protected NotesTotal _total = new NotesTotal();

		private BarData _barDataCleared = new BarData();

		public NotesReader()
		{
			init(0);
		}

		public void init(int playerID)
		{
			_loadType = LoadType.LOAD_INVALID;
			_header.clear();
			_composition.clear();
			_note.clear();
			_total.clear();
			_playerID = playerID;
		}

		public bool load(string fileName, LoadType loadType = LoadType.LOAD_FULL)
		{
			bool result = false;
			FormatType formatType = checkFormat(fileName);
			if (formatType == FormatType.FORMAT_MA2)
			{
				result = loadMa2(fileName, loadType);
			}
			return result;
		}

		private bool loadMa2(string fileName, LoadType loadType = LoadType.LOAD_FULL)
		{
			NotesRecord notesRecord = new NotesRecord();
			if (!notesRecord.load(fileName))
			{
				string musicScore = "";
				if (!Singleton<DLMusicScoreManager>.Instance.ExistsMusicScore(fileName, _playerID, out musicScore))
				{
					return false;
				}
				notesRecord.loadStr(musicScore);
			}
			bool result = loadMa2Main(fileName, notesRecord.getList(), loadType);
			_header._notesName = fileName;
			return result;
		}

		public bool loadDLMusicScore(string fileName, string musicScore, LoadType loadType = LoadType.LOAD_FULL)
		{
			NotesRecord notesRecord = new NotesRecord();
			notesRecord.addRecord(musicScore);
			bool result = loadMa2Main(fileName, notesRecord.getList(), loadType);
			_header._notesName = fileName;
			return result;
		}

		private bool loadMa2Main(string fileName, MA2RecordList records, LoadType loadType)
		{
			init(_playerID);
			_loadType = loadType;
			_header._notesName = fileName;
			int num = 1;
			foreach (MA2Record record in records)
			{
				bool flag = false;
				Ma2Category category = record.getType().getCategory();
				if (category == Ma2Category.MA2_Header || category == Ma2Category.MA2_Total)
				{
					flag = loadHeader(record);
				}
				else
				{
					flag = false;
				}
			}
			if (loadType == LoadType.LOAD_HEADER)
			{
				return true;
			}
			foreach (MA2Record record2 in records)
			{
				Ma2fileRecordID.Def type = record2.getType();
				if (type == Ma2fileRecordID.Def.BPM)
				{
					BPMChangeData bPMChangeData = new BPMChangeData();
					bPMChangeData.time.init(record2.getBar(), record2.getGrid(), this);
					bPMChangeData.bpm = record2.getF32(3u);
					_composition._bpmList.Add(bPMChangeData);
				}
			}
			calcBPMList();
			int noteIndex = 0;
			int slideIndex = 0;
			foreach (MA2Record record3 in records)
			{
				bool flag2 = false;
				switch (record3.getType().getCategory())
				{
				case Ma2Category.MA2_Composition:
					flag2 = loadComposition(record3, num);
					break;
				case Ma2Category.MA2_Note:
					flag2 = loadNote(record3, num, ref noteIndex, ref slideIndex);
					break;
				default:
					flag2 = false;
					break;
				case Ma2Category.MA2_Header:
				case Ma2Category.MA2_Total:
					break;
				}
				if (flag2)
				{
					num++;
				}
			}
			calcNoteTiming();
			calcEach();
			calcSlide();
			calcEndTiming();
			calcBPMInfo();
			calcBarList();
			calcSoflanList();
			calcClickList();
			calcTotal();
			return true;
		}

		public NotesHeader GetHeader()
		{
			return _header;
		}

		public NotesComposition GetCompositioin()
		{
			return _composition;
		}

		public NoteDataList GetNoteList()
		{
			return _note._noteData;
		}

		public List<TouchChainList> GetTouchChainList()
		{
			return _note._touchChainList;
		}

		public List<TouchChainList> GetTouchHoldChainList()
		{
			return _note._touchHoldChainList;
		}

		public NotesTotal GetTotal()
		{
			return _total;
		}

		public ClickDataList GetClickFirstList()
		{
			return _header.getClickFirstList(_composition._barList[1]);
		}

		public float GetBPM_Index(uint index)
		{
			if (index >= _composition._bpmList.Count())
			{
				return 150f;
			}
			return _composition._bpmList[(int)index].bpm;
		}

		public float GetBPM_Time(float msec)
		{
			for (int num = _composition._bpmList.Count - 1; num >= 0; num--)
			{
				BPMChangeData bPMChangeData = _composition._bpmList[num];
				if (!(bPMChangeData.time.msec > msec))
				{
					return bPMChangeData.bpm;
				}
			}
			if (_composition._bpmList.Count == 0)
			{
				return 120f;
			}
			return _composition._bpmList[0].bpm;
		}

		public float GetBPM_Frame(float frame)
		{
			return GetBPM_Time(frame * 16.666666f);
		}

		public bool GetMeter_Index(out int denomi, out int num, uint index)
		{
			if (index >= _composition._meterList.Count)
			{
				denomi = 4;
				num = 4;
				return false;
			}
			denomi = (int)_composition._meterList[(int)index].denomi;
			num = (int)_composition._meterList[(int)index].num;
			return true;
		}

		public bool GetMeter_Time(out int denomi, out int num, float msec)
		{
			if (_composition._meterList.Count == 0)
			{
				denomi = 4;
				num = 4;
				return false;
			}
			foreach (MeterChangeData item in Enumerable.Reverse(_composition._meterList))
			{
				if (!(item.time.msec > msec))
				{
					denomi = (int)item.denomi;
					num = (int)item.num;
					return true;
				}
			}
			denomi = (int)_composition._meterList[0].denomi;
			num = (int)_composition._meterList[0].num;
			return true;
		}

		public bool getMeter_Frame(out int denomi, out int num, float frame)
		{
			return GetMeter_Time(out denomi, out num, frame * 16.666666f);
		}

		public int getNoteNum()
		{
			return _note._noteData.Count();
		}

		public int getNoteIndexMax()
		{
			int num = -1;
			foreach (NoteData noteDatum in _note._noteData)
			{
				if (num < noteDatum.indexNote)
				{
					num = noteDatum.indexNote;
				}
			}
			return num;
		}

		public bool getNoteByIndex(uint index, out NoteData ans)
		{
			if (index > _note._noteData.Count())
			{
				ans = null;
				return false;
			}
			ans = _note._noteData[(int)index];
			return true;
		}

		public bool getNoteByTime(float from, float range, ref NoteDataList ans)
		{
			if (_note._noteData.Count == 0)
			{
				return false;
			}
			if (_note._noteData.Last().time.msec < from)
			{
				return false;
			}
			float num = from + range;
			if (_note._noteData.First().time.msec > num)
			{
				return false;
			}
			ans.Clear();
			foreach (NoteData noteDatum in _note._noteData)
			{
				if (noteDatum.time.msec >= from && noteDatum.time.msec <= num)
				{
					ans.Add(noteDatum);
				}
			}
			return !ans.Empty();
		}

		public int getResolution()
		{
			return _header._resolutionTime;
		}

		public void getNoteAll(ref NoteDataList ans)
		{
			ans.Clear();
			ans = _note._noteData;
		}

		public bool IsEnableTouchNotes()
		{
			return _header._touchNum != 0;
		}

		public int GetMaxNotes()
		{
			return _header._maxNotes;
		}

		public BarDataList getBarDataList(BarType type)
		{
			return _composition._barList[(int)type];
		}

		public BarData getBarData(BarType type, float msec)
		{
			BarData result = _barDataCleared;
			BarDataList barDataList = getBarDataList(type);
			if (barDataList.Empty())
			{
				return result;
			}
			for (int num = barDataList.Count() - 1; num >= 0; num--)
			{
				BarData barData = barDataList[num];
				if (!(barData.time.msec > msec))
				{
					result = barData;
					break;
				}
			}
			return result;
		}

		public BarData getBarNextData(BarType type, float msec)
		{
			BarDataList barDataList = getBarDataList(type);
			if (barDataList.Empty())
			{
				return null;
			}
			for (int i = 0; i < barDataList.Count; i++)
			{
				if (!(barDataList[i].time.msec <= msec))
				{
					return barDataList[i];
				}
			}
			return null;
		}

		public uint getBar(float msec)
		{
			return getBarData(BarType.GAMEBAR, msec).numTotal;
		}

		public uint getBeat(float msec, bool isInBar = true)
		{
			BarData barData = getBarData(BarType.GAMEBEAT04, msec);
			if (!isInBar)
			{
				return barData.numTotal;
			}
			return barData.numBar;
		}

		public bool isBar(float msecNow, float msecPre)
		{
			return getBar(msecNow) > getBar(msecPre);
		}

		public bool isBeat(float msecNow, float msecPre)
		{
			return getBeat(msecNow, isInBar: false) > getBeat(msecPre, isInBar: false);
		}

		public float getBarFloat(float msec, BarType type = BarType.GAMEBAR)
		{
			BarData barData = getBarData(type, msec);
			BarData barNextData = getBarNextData(type, msec);
			float num = barData.numTotal;
			if (barNextData != null)
			{
				float msec2 = barData.time.msec;
				float msec3 = barNextData.time.msec;
				if (msec3 > msec2)
				{
					num += (msec - msec2) / (msec3 - msec2);
				}
			}
			return num;
		}

		public float getSoflanSeqTiming(float currentMsec, float targetMsec)
		{
			if (_composition._soflanList.Empty())
			{
				return targetMsec;
			}
			if (currentMsec > targetMsec)
			{
				return targetMsec;
			}
			float num = targetMsec;
			foreach (SoflanData soflan in _composition._soflanList)
			{
				if (targetMsec <= soflan.time.msec)
				{
					break;
				}
				if (!(currentMsec >= soflan.end.msec))
				{
					float num2 = Math.Max(soflan.time.msec, currentMsec);
					float num3 = Math.Min(soflan.end.msec, targetMsec);
					if (!(num2 > num3))
					{
						num += (num3 - num2) * (soflan.speed - 1f);
					}
				}
			}
			return num;
		}

		public bool isSoflanding(float currentMsec)
		{
			if (_composition._soflanList.Empty())
			{
				return false;
			}
			foreach (SoflanData soflan in _composition._soflanList)
			{
				if (currentMsec <= soflan.time.msec)
				{
					break;
				}
				if (!(currentMsec >= soflan.end.msec) && soflan.speed == 0f)
				{
					return true;
				}
			}
			return false;
		}

		public float getAnimTiming(float currentMsec)
		{
			if (_composition._soflanList.Empty())
			{
				return currentMsec;
			}
			float num = currentMsec;
			foreach (SoflanData soflan in _composition._soflanList)
			{
				if (currentMsec <= soflan.time.msec)
				{
					break;
				}
				if (currentMsec >= soflan.end.msec)
				{
					num += (soflan.end.msec - soflan.time.msec) * (soflan.speed - 1f);
					continue;
				}
				num += (currentMsec - soflan.time.msec) * (soflan.speed - 1f);
				break;
			}
			return num;
		}

		public float getSoflanChange(float currentMsec)
		{
			if (_composition._soflanList.Empty())
			{
				return 1f;
			}
			SoflanData soflanData = null;
			SoflanData soflanData2 = null;
			foreach (SoflanData soflan in _composition._soflanList)
			{
				if (currentMsec + 1f < soflan.time.msec)
				{
					soflanData2 = soflan;
					break;
				}
				if (currentMsec - 1f >= soflan.end.msec)
				{
					soflanData = soflan;
					continue;
				}
				return soflan.speed;
			}
			if (soflanData != null && soflanData2 != null)
			{
				float num = Mathf.Max(soflanData2.time.msec - soflanData.end.msec, 1f);
				float num2 = Mathf.Max(Mathf.Min((currentMsec - soflanData.end.msec) / num, 1f), 0f);
				num2 = -2f * num2 * num2 * num2 + 3f * num2 * num2;
				return NoteUtil.getRate(soflanData.speed, soflanData2.speed, num2);
			}
			return 1f;
		}

		public SpecialEffectDataList getSpecialEffectDataList()
		{
			return _composition._effectList;
		}

		protected bool loadHeader(MA2Record rec)
		{
			bool result = true;
			switch (rec.getType())
			{
			case Ma2fileRecordID.Def.Begin:
			{
				for (uint num = 0u; num < 2; num++)
				{
					_header._version[num].str = rec.getStr(num + 1);
					string[] array = _header._version[num].str.Split('.');
					if (array.Count() == 3)
					{
						_header._version[num].major = int.Parse(array[0]);
						_header._version[num].minor = int.Parse(array[1]);
						_header._version[num].release = int.Parse(array[2]);
					}
					else
					{
						_header._version[num].major = 0;
						_header._version[num].minor = 0;
						_header._version[num].release = 0;
					}
				}
				break;
			}
			case Ma2fileRecordID.Def.BPM_DEF:
				_header._bpmInfo.firstBPM = rec.getF32(1u);
				_header._bpmInfo.defaultBPM = rec.getF32(2u);
				_header._bpmInfo.maxBPM = rec.getF32(3u);
				_header._bpmInfo.minBPM = rec.getF32(4u);
				result = false;
				break;
			case Ma2fileRecordID.Def.MET_DEF:
				_header._metInfo.denomi = (uint)rec.getS32(1u);
				_header._metInfo.num = (uint)rec.getS32(2u);
				break;
			case Ma2fileRecordID.Def.RESOLUTION:
				_header._resolutionTime = rec.getS32(1u);
				break;
			case Ma2fileRecordID.Def.CLK_DEF:
				_header._clickFirst = rec.getS32(1u);
				break;
			case Ma2fileRecordID.Def.FES_MODE:
				_header._isFes = rec.getS32(1u) > 0;
				break;
			case Ma2fileRecordID.Def.T_REC_TTP:
			case Ma2fileRecordID.Def.T_REC_THO:
				_header._touchNum += rec.getS32(1u);
				break;
			case Ma2fileRecordID.Def.T_NUM_ALL:
				_header._maxNotes = rec.getS32(1u);
				break;
			default:
				result = false;
				break;
			}
			return result;
		}

		protected bool loadComposition(MA2Record rec, int index)
		{
			bool result = true;
			NotesTime time = default(NotesTime);
			time.init(rec.getBar(), rec.getGrid(), this);
			switch (rec.getType())
			{
			case Ma2fileRecordID.Def.BPM:
				result = false;
				break;
			case Ma2fileRecordID.Def.MET:
			{
				MeterChangeData meterChangeData = new MeterChangeData();
				meterChangeData.time = time;
				meterChangeData.denomi = (uint)rec.getS32(3u);
				meterChangeData.num = (uint)rec.getS32(4u);
				_composition._meterList.Add(meterChangeData);
				break;
			}
			case Ma2fileRecordID.Def.CLK:
			{
				ClickData clickData = new ClickData();
				clickData.time = time;
				_composition._clickList.Add(clickData);
				break;
			}
			case Ma2fileRecordID.Def.SEF:
				if (Singleton<SpecialEffectManager>.Instance.IsInitializeSpecialEffect())
				{
					SpecialEffectData specialEffectData = new SpecialEffectData();
					specialEffectData.time = time;
					specialEffectData.effectID = rec.getS32(3u);
					_composition._effectList.Add(specialEffectData);
				}
				break;
			default:
				result = false;
				break;
			}
			return result;
		}

		protected bool loadNote(MA2Record rec, int index, ref int noteIndex, ref int slideIndex)
		{
			bool result = true;
			NotesTypeID notesTypeID = (NotesTypeID)rec.getType().getNotesTypeId();
			if (!notesTypeID.isValid())
			{
				return false;
			}
			NoteData noteData = new NoteData();
			noteData.type = notesTypeID;
			noteData.time.init(rec.getBar(), rec.getGrid(), this);
			noteData.end = noteData.time;
			noteData.startButtonPos = ConvertMirrorPosition(rec.getPos());
			noteData.index = index;
			int num = rec.getGrid() % 96;
			if (num == 0)
			{
				noteData.beatType = NoteData.BeatType.BeatType04;
			}
			else if (num % 48 == 0)
			{
				noteData.beatType = NoteData.BeatType.BeatType08;
			}
			else if (num % 24 == 0)
			{
				noteData.beatType = NoteData.BeatType.BeatType16;
			}
			else if (num % 16 == 0)
			{
				noteData.beatType = NoteData.BeatType.BeatType24;
			}
			else
			{
				noteData.beatType = NoteData.BeatType.BeatTypeOther;
			}
			noteData.indexNote = noteIndex;
			noteIndex++;
			switch (notesTypeID.getEnum())
			{
			case NotesTypeID.Def.Begin:
			case NotesTypeID.Def.Break:
			case NotesTypeID.Def.ExTap:
			case NotesTypeID.Def.Star:
			case NotesTypeID.Def.BreakStar:
			case NotesTypeID.Def.ExStar:
			case NotesTypeID.Def.ExBreakTap:
			case NotesTypeID.Def.ExBreakStar:
				_note._noteData.Add(noteData);
				break;
			case NotesTypeID.Def.TouchTap:
				noteData.touchArea = rec.getTouchTapSensorType();
				noteData.effect = rec.getTouchTapEffType();
				noteData.touchSize = rec.getTouchTapNoteSize();
				switch (noteData.touchArea)
				{
				case TouchSensorType.C:
					noteData.startButtonPos = 0;
					break;
				case TouchSensorType.E:
				case TouchSensorType.D:
					noteData.startButtonPos = ConvertMirrorTouchEPosition(rec.getPos());
					break;
				}
				_note._noteData.Add(noteData);
				break;
			case NotesTypeID.Def.TouchHold:
			{
				noteData.touchArea = rec.getTouchHoldSensorType();
				switch (noteData.touchArea)
				{
				case TouchSensorType.C:
					noteData.startButtonPos = 0;
					break;
				case TouchSensorType.E:
				case TouchSensorType.D:
					noteData.startButtonPos = ConvertMirrorTouchEPosition(rec.getPos());
					break;
				}
				noteData.effect = rec.getTouchHoldEffType();
				noteData.touchSize = rec.getTouchHoldNoteSize();
				int holdLen2 = rec.getHoldLen();
				noteData.end.init(rec.getBar(), rec.getGrid() + holdLen2, this);
				_note._noteData.Add(noteData);
				break;
			}
			case NotesTypeID.Def.Hold:
			case NotesTypeID.Def.ExHold:
			case NotesTypeID.Def.BreakHold:
			case NotesTypeID.Def.ExBreakHold:
			{
				int holdLen = rec.getHoldLen();
				noteData.end.init(rec.getBar(), rec.getGrid() + holdLen, this);
				_note._noteData.Add(noteData);
				break;
			}
			case NotesTypeID.Def.Slide:
			case NotesTypeID.Def.BreakSlide:
			case NotesTypeID.Def.ExSlide:
			case NotesTypeID.Def.ExBreakSlide:
			case NotesTypeID.Def.ConnectSlide:
			{
				noteData.indexSlide = slideIndex++;
				SlideData slideData = noteData.slideData;
				int slideWaitLen = rec.getSlideWaitLen();
				int slideShootLen = rec.getSlideShootLen();
				slideData.targetNote = ConvertMirrorPosition(rec.getSlideEndPos());
				slideData.shoot.time.init(rec.getBar(), rec.getGrid() + slideWaitLen, this);
				slideData.shoot.index = noteIndex;
				slideData.arrive.time.init(rec.getBar(), rec.getGrid() + slideWaitLen + slideShootLen, this);
				slideData.arrive.index = noteIndex;
				noteData.end = slideData.arrive.time;
				slideData.type = ConvertMirrorSlide(rec.getType().getSlideType());
				_note._noteData.Add(noteData);
				break;
			}
			default:
				result = false;
				break;
			}
			return result;
		}

		protected void calcEach()
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			for (int i = 0; i < _note._noteData.Count; i++)
			{
				NoteData noteData = _note._noteData[i];
				if (i + 1 >= _note._noteData.Count || 1 == 0)
				{
					continue;
				}
				for (int j = i + 1; j < _note._noteData.Count; j++)
				{
					NoteData noteData2 = _note._noteData[j];
					if (noteData.time < noteData2.time)
					{
						break;
					}
					if (!(noteData2.time == noteData.time) || !IsEach(noteData2.type, noteData.type))
					{
						continue;
					}
					noteData.isEach = true;
					noteData2.isEach = true;
					if (IsEachLink(noteData2.type, noteData.type))
					{
						if (noteData.parent == null)
						{
							noteData2.parent = noteData;
							noteData.indexEach = num++;
							noteData2.indexEach = noteData.indexEach;
							noteData.eachChild.Add(noteData2);
						}
					}
					else if (IsEachTouchTapLink(noteData2.type, noteData.type))
					{
						if (noteData.parent != null)
						{
							continue;
						}
						List<NoteData> list = new List<NoteData>();
						for (int k = j; k < _note._noteData.Count; k++)
						{
							NoteData noteData3 = _note._noteData[k];
							if (noteData.time < noteData3.time)
							{
								break;
							}
							if (IsEachTouchTapLink(noteData3.type, noteData.type))
							{
								list.Add(noteData3);
							}
						}
						int checkIndex = 0;
						List<NoteData> list2 = new List<NoteData>();
						list2.Clear();
						list2.Add(noteData);
						CalcTouchTapEachSub(list, list2, ref checkIndex);
						if (list2.Count <= 1)
						{
							list2.Clear();
							continue;
						}
						noteData.eachChild = list2;
						noteData.indexTouchGroup = num2++;
						noteData.indexEach = num++;
						TouchChainList touchChainList = new TouchChainList
						{
							RootNoteId = noteData.indexTouchGroup
						};
						foreach (NoteData item in list2)
						{
							item.parent = noteData;
							item.indexTouchGroup = noteData.indexTouchGroup;
							item.indexEach = noteData.indexEach;
							touchChainList.Add(item.indexNote);
						}
						_note._touchChainList.Add(touchChainList);
					}
					else
					{
						if (!IsEachTouchHoldLink(noteData2.type, noteData.type) || noteData.parent != null)
						{
							continue;
						}
						List<NoteData> list3 = new List<NoteData>();
						for (int l = j; l < _note._noteData.Count; l++)
						{
							NoteData noteData4 = _note._noteData[l];
							if (noteData.time < noteData4.time)
							{
								break;
							}
							if (IsEachTouchHoldLink(noteData4.type, noteData.type))
							{
								list3.Add(noteData4);
							}
						}
						int checkIndex2 = 0;
						List<NoteData> list4 = new List<NoteData>();
						list4.Clear();
						list4.Add(noteData);
						CalcTouchTapEachSub(list3, list4, ref checkIndex2);
						if (list4.Count <= 1)
						{
							list4.Clear();
							continue;
						}
						noteData.eachChild = list4;
						noteData.indexTouchGroup = num3++;
						noteData.indexEach = num++;
						TouchChainList touchChainList2 = new TouchChainList
						{
							RootNoteId = noteData.indexTouchGroup
						};
						foreach (NoteData item2 in list4)
						{
							item2.parent = noteData;
							item2.indexTouchGroup = noteData.indexTouchGroup;
							item2.indexEach = noteData.indexEach;
							touchChainList2.Add(item2.indexNote);
						}
						_note._touchHoldChainList.Add(touchChainList2);
					}
				}
			}
		}

		protected void CalcTouchTapEachSub(List<NoteData> tempList, List<NoteData> linkList, ref int checkIndex)
		{
			for (int i = 0; i < tempList.Count; i++)
			{
				if (IsTouchNext(tempList[i], linkList[checkIndex]) && !linkList.Contains(tempList[i]))
				{
					linkList.Add(tempList[i]);
				}
			}
			checkIndex++;
			if (linkList.Count > checkIndex)
			{
				CalcTouchTapEachSub(tempList, linkList, ref checkIndex);
			}
		}

		protected bool IsTouchNext(NoteData temp, NoteData link)
		{
			int linkButtonPos = link.startButtonPos;
			int tempButtonPos = temp.startButtonPos;
			bool result = false;
			int[] array = null;
			switch (link.touchArea)
			{
			case TouchSensorType.B:
				if (temp.touchArea == TouchSensorType.B)
				{
					array = new int[2] { 1, 7 };
				}
				else if (temp.touchArea == TouchSensorType.E)
				{
					array = new int[2] { 0, 1 };
				}
				else if (temp.touchArea == TouchSensorType.A)
				{
					array = new int[1];
				}
				else if (temp.touchArea == TouchSensorType.C)
				{
					array = new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 };
				}
				break;
			case TouchSensorType.E:
				if (temp.touchArea == TouchSensorType.B)
				{
					array = new int[2] { 0, 7 };
				}
				else if (temp.touchArea == TouchSensorType.A)
				{
					array = new int[2] { 0, 7 };
				}
				else if (temp.touchArea == TouchSensorType.D)
				{
					array = new int[1];
				}
				break;
			case TouchSensorType.A:
				if (temp.touchArea == TouchSensorType.B)
				{
					array = new int[1];
				}
				else if (temp.touchArea == TouchSensorType.E)
				{
					array = new int[2] { 0, 1 };
				}
				else if (temp.touchArea == TouchSensorType.D)
				{
					array = new int[2] { 0, 1 };
				}
				break;
			case TouchSensorType.D:
				if (temp.touchArea == TouchSensorType.A)
				{
					array = new int[2] { 0, 7 };
				}
				else if (temp.touchArea == TouchSensorType.E)
				{
					array = new int[1];
				}
				break;
			case TouchSensorType.C:
				if (temp.touchArea == TouchSensorType.B)
				{
					array = new int[8] { 0, 1, 2, 3, 4, 5, 6, 7 };
				}
				break;
			}
			if (array != null && array.Any((int t) => tempButtonPos == (t + linkButtonPos) % 8))
			{
				result = true;
			}
			return result;
		}

		protected void calcSlide()
		{
			for (int i = 0; i < _note._noteData.Count; i++)
			{
				NoteData noteData = _note._noteData[i];
				if (IsStar(noteData.type) && ((i + 1 < _note._noteData.Count) ? true : false))
				{
					for (int j = i + 1; j < _note._noteData.Count; j++)
					{
						NoteData noteData2 = _note._noteData[j];
						if (IsSlide(noteData2.type) && noteData2.time == noteData.time && noteData2.startButtonPos == noteData.startButtonPos)
						{
							noteData2.parent = noteData;
							noteData.child.Add(noteData2);
						}
					}
				}
				if (!IsSlideAll(noteData.type) || i + 1 >= _note._noteData.Count || 1 == 0)
				{
					continue;
				}
				int targetNote = noteData.slideData.targetNote;
				if (noteData.slideData != null)
				{
					targetNote = noteData.slideData.targetNote;
				}
				for (int k = i; k < _note._noteData.Count; k++)
				{
					NoteData noteData3 = _note._noteData[k];
					if (IsSlideAll(noteData3.type) && noteData3.time == noteData.end && noteData3.startButtonPos == targetNote && noteData3.parent == null)
					{
						noteData3.parent = noteData.parent;
						noteData.child.Add(noteData3);
						noteData3.isUsed = true;
						noteData3.isJudged = true;
						break;
					}
				}
			}
			for (int l = 0; l < _note._noteData.Count; l++)
			{
				NoteData noteData4 = _note._noteData[l];
				if (noteData4.type.isConnectSlide() && noteData4.parent == null)
				{
					noteData4.isUsed = true;
					noteData4.isJudged = true;
				}
			}
		}

		protected int ConvertMirrorPosition(int position)
		{
			return _mirrorPos[(int)Singleton<GamePlayManager>.Instance.GetGameScore(_playerID).UserOption.MirrorMode, position];
		}

		protected int ConvertMirrorTouchEPosition(int position)
		{
			return _mirrorPosTouchE[(int)Singleton<GamePlayManager>.Instance.GetGameScore(_playerID).UserOption.MirrorMode, position];
		}

		protected SlideType ConvertMirrorSlide(SlideType slide)
		{
			return mirrorSlide[(int)Singleton<GamePlayManager>.Instance.GetGameScore(_playerID).UserOption.MirrorMode, (int)slide];
		}

		protected int getProgJudgeGrid(float bpm, float boost)
		{
			float num = 4f * _header._progJudgeBPM * boost;
			int num2 = 384;
			while (bpm < num)
			{
				bpm *= 2f;
				num2 /= 2;
				if (num2 <= 3)
				{
					break;
				}
			}
			return num2;
		}

		protected void calcNoteTiming()
		{
			foreach (MeterChangeData meter in _composition._meterList)
			{
				meter.time.calcMsec(this);
			}
			foreach (SoflanData soflan in _composition._soflanList)
			{
				soflan.time.calcMsec(this);
			}
			foreach (ClickData click in _composition._clickList)
			{
				click.time.calcMsec(this);
			}
			BarDataList[] barList = _composition._barList;
			for (int i = 0; i < barList.Length; i++)
			{
				foreach (BarData item in barList[i])
				{
					item.time.calcMsec(this);
				}
			}
			foreach (SpecialEffectData effect in _composition._effectList)
			{
				effect.time.calcMsec(this);
			}
			foreach (NoteData noteDatum in _note._noteData)
			{
				noteDatum.time.calcMsec(this);
				noteDatum.end.calcMsec(this);
				NotesTypeID.Def @enum = noteDatum.type.getEnum();
				if (@enum == NotesTypeID.Def.Slide || (uint)(@enum - 14) <= 2u || @enum == NotesTypeID.Def.ConnectSlide)
				{
					noteDatum.slideData.time.calcMsec(this);
				}
			}
		}

		protected void calcEndTiming()
		{
			NotesTime notesTime = new NotesTime(getResolution() * 16);
			NotesTime a = new NotesTime(getResolution() * 16);
			NotesTime notesTime2 = new NotesTime(0);
			NotesTime a2 = new NotesTime(0);
			foreach (NoteData noteDatum in _note._noteData)
			{
				switch (noteDatum.type.getEnum())
				{
				case NotesTypeID.Def.Begin:
				case NotesTypeID.Def.Break:
				case NotesTypeID.Def.ExTap:
				case NotesTypeID.Def.Star:
				case NotesTypeID.Def.BreakStar:
				case NotesTypeID.Def.ExStar:
				case NotesTypeID.Def.TouchTap:
				case NotesTypeID.Def.ExBreakTap:
				case NotesTypeID.Def.ExBreakStar:
					notesTime = timeMin(notesTime, noteDatum.time);
					notesTime2 = timeMax(notesTime2, noteDatum.time);
					break;
				case NotesTypeID.Def.Hold:
				case NotesTypeID.Def.ExHold:
				case NotesTypeID.Def.BreakHold:
				case NotesTypeID.Def.ExBreakHold:
					notesTime = timeMin(notesTime, noteDatum.time);
					notesTime2 = timeMax(notesTime2, noteDatum.end);
					break;
				case NotesTypeID.Def.Slide:
				case NotesTypeID.Def.BreakSlide:
				case NotesTypeID.Def.ExSlide:
				case NotesTypeID.Def.ExBreakSlide:
				case NotesTypeID.Def.ConnectSlide:
					notesTime = timeMin(notesTime, noteDatum.time);
					notesTime2 = timeMax(notesTime2, noteDatum.end);
					break;
				case NotesTypeID.Def.TouchHold:
					notesTime = timeMin(notesTime, noteDatum.time);
					notesTime2 = timeMax(notesTime2, noteDatum.end);
					break;
				}
			}
			a = timeMin(a, notesTime);
			a2 = timeMax(a2, notesTime2);
			foreach (BPMChangeData bpm in _composition._bpmList)
			{
				a = timeMin(a, bpm.time);
				a2 = timeMax(a2, bpm.time);
			}
			foreach (MeterChangeData meter in _composition._meterList)
			{
				a = timeMin(a, meter.time);
				a2 = timeMax(a2, meter.time);
			}
			foreach (SoflanData soflan in _composition._soflanList)
			{
				a = timeMin(a, soflan.time);
				a2 = timeMax(a2, soflan.time);
			}
			foreach (ClickData click in _composition._clickList)
			{
				a = timeMin(a, click.time);
				a2 = timeMax(a2, click.time);
			}
			foreach (SpecialEffectData effect in _composition._effectList)
			{
				a = timeMin(a, effect.time);
				a2 = timeMax(a2, effect.time);
			}
			_composition._startGameTime = notesTime;
			_composition._startNotesTime = a;
			_composition._endGameTime = notesTime2;
			_composition._endNotesTime = a2;
		}

		protected void calcBPMList()
		{
			if (_composition._bpmList.Empty())
			{
				return;
			}
			_composition._bpmList.Sort((BPMChangeData x, BPMChangeData y) => x.time.CompareTo(y.time));
			NotesTime notesTime = default(NotesTime);
			float bpm = _composition._bpmList[0].bpm;
			notesTime.setMsec(Singleton<GamePlayManager>.Instance.GetGameScore(_playerID).UserOption.GetAdjustMSec());
			foreach (BPMChangeData bpm2 in _composition._bpmList)
			{
				NotesTime notesTime2 = bpm2.time - notesTime;
				float msec = notesTime.msec + notesTime2.getFourBeat(getResolution()) * 60000f / bpm;
				bpm2.time.setMsec(msec);
				notesTime = bpm2.time;
				bpm = bpm2.bpm;
			}
			List<NotesTime> list = new List<NotesTime>();
			foreach (MeterChangeData meter in _composition._meterList)
			{
				list.Add(meter.time);
			}
			foreach (SoflanData soflan in _composition._soflanList)
			{
				list.Add(soflan.time);
			}
			foreach (ClickData click in _composition._clickList)
			{
				list.Add(click.time);
			}
			foreach (SpecialEffectData effect in _composition._effectList)
			{
				list.Add(effect.time);
			}
			foreach (NoteData noteDatum in _note._noteData)
			{
				switch (noteDatum.type.getEnum())
				{
				case NotesTypeID.Def.Begin:
				case NotesTypeID.Def.Break:
				case NotesTypeID.Def.ExTap:
				case NotesTypeID.Def.Star:
				case NotesTypeID.Def.BreakStar:
				case NotesTypeID.Def.ExStar:
				case NotesTypeID.Def.TouchTap:
				case NotesTypeID.Def.ExBreakTap:
				case NotesTypeID.Def.ExBreakStar:
					list.Add(noteDatum.time);
					break;
				case NotesTypeID.Def.Hold:
				case NotesTypeID.Def.ExHold:
				case NotesTypeID.Def.BreakHold:
				case NotesTypeID.Def.ExBreakHold:
					list.Add(noteDatum.time);
					list.Add(noteDatum.end);
					break;
				case NotesTypeID.Def.Slide:
				case NotesTypeID.Def.BreakSlide:
				case NotesTypeID.Def.ExSlide:
				case NotesTypeID.Def.ExBreakSlide:
				case NotesTypeID.Def.ConnectSlide:
					list.Add(noteDatum.time);
					list.Add(noteDatum.end);
					list.Add(noteDatum.slideData.shoot.time);
					list.Add(noteDatum.slideData.arrive.time);
					break;
				case NotesTypeID.Def.TouchHold:
					list.Add(noteDatum.time);
					list.Add(noteDatum.end);
					break;
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				NotesTime value = list[i];
				value.calcMsec(this);
				list[i] = value;
			}
		}

		protected void calcBPMInfo()
		{
			BPMChangeDataList bpmList = _composition._bpmList;
			if (bpmList.Empty())
			{
				return;
			}
			bpmList.Sort((BPMChangeData x, BPMChangeData y) => x.time.CompareTo(y.time));
			BPMInfo bpmInfo = _header._bpmInfo;
			bpmInfo.minBPM = (bpmInfo.maxBPM = (bpmInfo.defaultBPM = (bpmInfo.firstBPM = bpmList[0].bpm)));
			if (bpmList.Count() == 1)
			{
				return;
			}
			Dictionary<int, float> dictionary = new Dictionary<int, float>();
			for (int i = 0; i < bpmList.Count(); i++)
			{
				BPMChangeData bPMChangeData = bpmList[i];
				float num = 0f;
				num = ((i != bpmList.Count() - 1) ? (bpmList[i + 1].time.msec - bPMChangeData.time.msec) : (_composition._endNotesTime.msec - bPMChangeData.time.msec));
				if (bpmInfo.maxBPM < bPMChangeData.bpm)
				{
					bpmInfo.maxBPM = bPMChangeData.bpm;
				}
				if (bpmInfo.minBPM > bPMChangeData.bpm)
				{
					bpmInfo.minBPM = bPMChangeData.bpm;
				}
				int key = (int)Math.Floor(bPMChangeData.bpm * 1000f + 0.5f);
				if (dictionary.ContainsKey(key))
				{
					dictionary[key] += num;
				}
				else
				{
					dictionary.Add(key, num);
				}
			}
			int num2 = 0;
			float num3 = 0f;
			int num4 = 0;
			foreach (KeyValuePair<int, float> item in dictionary)
			{
				if (num4++ == 0 || num3 < item.Value)
				{
					num2 = item.Key;
					num3 = item.Value;
				}
			}
			bpmInfo.defaultBPM = 0.001f * (float)num2;
		}

		protected void calcSoflanList()
		{
			_composition._soflanList.Sort((SoflanData x, SoflanData y) => x.time.CompareTo(y.time));
		}

		protected void calcClickList()
		{
			_composition._clickSeList.Clear();
			NotesTime notesTime = default(NotesTime);
			notesTime.init(0, _header._clickFirst, this);
			foreach (BarData item in _composition._barList[1])
			{
				if (item.time < notesTime)
				{
					ClickData clickData = new ClickData();
					clickData.time = item.time;
					_composition._clickSeList.Add(clickData);
					continue;
				}
				break;
			}
			foreach (ClickData click in _composition._clickList)
			{
				_composition._clickSeList.Add(click);
			}
			_composition._clickSeList.Sort((ClickData x, ClickData y) => x.time.CompareTo(y.time));
		}

		protected void calcTotal()
		{
			_total.clear();
			List<NotesTime> list = new List<NotesTime>();
			NoteDataList noteDataList = new NoteDataList();
			uint judgeScore = NoteScore.GetJudgeScore(NoteJudge.ETiming.Critical);
			uint judgeScore2 = NoteScore.GetJudgeScore(NoteJudge.ETiming.Critical, NoteScore.EScoreType.Hold);
			uint judgeScore3 = NoteScore.GetJudgeScore(NoteJudge.ETiming.Critical, NoteScore.EScoreType.Slide);
			uint judgeScore4 = NoteScore.GetJudgeScore(NoteJudge.ETiming.Critical, NoteScore.EScoreType.Break);
			uint judgeScore5 = NoteScore.GetJudgeScore(NoteJudge.ETiming.Critical, NoteScore.EScoreType.BreakBonus);
			foreach (NoteData noteDatum in _note._noteData)
			{
				NotesTypeID.Def @enum = noteDatum.type.getEnum();
				NotesTypeID type = noteDatum.type;
				_total._totalData[(int)@enum]++;
				switch (noteDatum.type.getEnum())
				{
				case NotesTypeID.Def.Begin:
				case NotesTypeID.Def.Break:
				case NotesTypeID.Def.ExTap:
				case NotesTypeID.Def.Star:
				case NotesTypeID.Def.BreakStar:
				case NotesTypeID.Def.ExStar:
				case NotesTypeID.Def.TouchTap:
				case NotesTypeID.Def.ExBreakTap:
				case NotesTypeID.Def.ExBreakStar:
					list.Add(noteDatum.time);
					break;
				case NotesTypeID.Def.Hold:
				case NotesTypeID.Def.ExHold:
				case NotesTypeID.Def.TouchHold:
				case NotesTypeID.Def.BreakHold:
				case NotesTypeID.Def.ExBreakHold:
				{
					list.Add(noteDatum.time);
					NoteData noteData = noteDatum;
					noteData.option = 1;
					noteDataList.Add(noteData);
					list.Add(noteData.time);
					break;
				}
				case NotesTypeID.Def.Slide:
				case NotesTypeID.Def.BreakSlide:
				case NotesTypeID.Def.ExSlide:
				case NotesTypeID.Def.ExBreakSlide:
					break;
				default:
					continue;
				}
				if (type.isBreak() || type.isExBreak())
				{
					_total._breakBonusScore += judgeScore5;
					_total._allPerfectScore += judgeScore4;
				}
				else if (type.isSlide())
				{
					_total._allPerfectScore += judgeScore3;
				}
				else if (type.isHold())
				{
					_total._allPerfectScore += judgeScore2;
				}
				else if (!type.isConnectSlide())
				{
					_total._allPerfectScore += judgeScore;
				}
			}
			_total._allPerfectPlusScore = _total._allPerfectScore + _total._breakBonusScore;
		}

		public void calcBarList()
		{
			int num = getResolution();
			if (num == 0)
			{
				num = 1920;
			}
			BarDataList[] barList = _composition._barList;
			for (int i = 0; i < barList.Length; i++)
			{
				barList[i].Clear();
			}
			_composition._meterList.Sort((MeterChangeData x, MeterChangeData y) => x.time.CompareTo(y.time));
			if (_composition._meterList.Count >= 2)
			{
				int num2 = 0;
				while (num2 < _composition._meterList.Count - 1)
				{
					if (_composition._meterList[num2].time == _composition._meterList[num2 + 1].time)
					{
						_composition._meterList.RemoveAt(num2);
					}
					else
					{
						num2++;
					}
				}
			}
			bool flag = false;
			if (!_composition._meterList.Empty() && _composition._meterList.First().time.grid == 0)
			{
				flag = true;
			}
			if (!flag)
			{
				MeterChangeData meterChangeData = new MeterChangeData();
				meterChangeData.time.init(0, 0, this);
				meterChangeData.num = _header._metInfo.num;
				meterChangeData.denomi = _header._metInfo.denomi;
				_composition._meterList.Insert(0, meterChangeData);
			}
			NotesTime endNotesTime = _composition._endNotesTime;
			uint num3 = (uint)(endNotesTime.grid / num + 2);
			for (uint num4 = 0u; num4 < num3; num4++)
			{
				BarData barData = new BarData();
				barData.numBar = 0u;
				barData.numTotal = num4;
				barData.time.init((int)num4, 0, this);
				_composition._barList[0].Add(barData);
			}
			uint num5 = 0u;
			for (int j = 0; j < _composition._barList[0].Count; j++)
			{
				BarData barData2 = _composition._barList[0][j];
				int grid = endNotesTime.grid;
				if (j + 1 < _composition._barList[0].Count)
				{
					grid = _composition._barList[0][j + 1].time.grid;
				}
				uint num6 = 0u;
				BarData barData3 = new BarData();
				barData3.numBar = num6;
				barData3.numTotal = num5;
				barData3.time = barData2.time;
				_composition._barList[1].Add(barData3);
				num6++;
				num5++;
				int num7 = num / 4;
				for (int k = barData2.time.grid + num7; k < grid; k += num7)
				{
					BarData barData4 = new BarData();
					barData4.numBar = num6;
					barData4.numTotal = num5;
					barData4.time.init(0, k, this);
					_composition._barList[1].Add(barData4);
					num6++;
					num5++;
				}
			}
			uint num8 = 0u;
			List<BarData2> list = new List<BarData2>();
			for (int l = 0; l < _composition._meterList.Count; l++)
			{
				MeterChangeData meterChangeData2 = _composition._meterList[l];
				int num9 = num * (endNotesTime.grid / num + 1) + 1;
				if (l + 1 < _composition._meterList.Count)
				{
					num9 = _composition._meterList[l + 1].time.grid;
				}
				BarData2 barData5 = new BarData2();
				barData5.meterData = meterChangeData2;
				BarData barData6 = barData5.barData;
				barData6.numBar = 0u;
				barData6.numTotal = num8;
				barData6.time = meterChangeData2.time;
				list.Add(barData5);
				num8++;
				if (meterChangeData2.num == 0 || meterChangeData2.denomi == 0)
				{
					break;
				}
				int num10 = (int)(num * meterChangeData2.num / meterChangeData2.denomi);
				for (int m = meterChangeData2.time.grid + num10; m < num9; m += num10)
				{
					BarData2 barData7 = new BarData2();
					barData7.meterData = meterChangeData2;
					barData7.barData.numBar = 0u;
					barData7.barData.numTotal = num8;
					barData7.barData.time.init(0, m, this);
					list.Add(barData7);
					num8++;
				}
			}
			foreach (BarData2 item in list)
			{
				_composition._barList[2].Add(item.barData);
			}
			uint num11 = 0u;
			for (int n = 0; n < list.Count; n++)
			{
				BarData2 barData8 = list[n];
				int grid2 = endNotesTime.grid;
				if (n + 1 < list.Count)
				{
					grid2 = list[n + 1].barData.time.grid;
				}
				uint num12 = 0u;
				BarData barData9 = new BarData();
				barData9.numBar = num12;
				barData9.numTotal = num11;
				barData9.time = barData8.barData.time;
				_composition._barList[3].Add(barData9);
				num11++;
				num12++;
				if (barData8.meterData.num != 0 && barData8.meterData.denomi != 0)
				{
					int num13 = (int)(num / barData8.meterData.denomi);
					for (int num14 = barData8.barData.time.grid + num13; num14 < grid2; num14 += num13)
					{
						BarData barData10 = new BarData();
						barData10.numBar = num12;
						barData10.numTotal = num11;
						barData10.time.init(0, num14, this);
						_composition._barList[3].Add(barData10);
						num11++;
						num12++;
					}
					continue;
				}
				break;
			}
		}

		protected FormatType checkFormat(string fileName)
		{
			return FormatType.FORMAT_MA2;
		}

		public float calcMsec(NotesTime timing)
		{
			foreach (BPMChangeData item in Enumerable.Reverse(_composition._bpmList))
			{
				if (!(item.time > timing))
				{
					return item.time.msec + (timing - item.time).getFourBeat(getResolution()) * 60000f / item.bpm;
				}
			}
			float num = Mathf.Max(_header._bpmInfo.firstBPM, 0.01f);
			return timing.getFourBeat(getResolution()) * 60000f / num + Singleton<GamePlayManager>.Instance.GetGameScore(_playerID).UserOption.GetAdjustMSec();
		}

		public float calcFrame(NotesTime timing)
		{
			return calcMsec(timing) * 0.06f;
		}

		public float calcGridByMsec(float msec)
		{
			if (_composition._bpmList.Empty())
			{
				return 0f;
			}
			BPMChangeData bPMChangeData = _composition._bpmList.First();
			foreach (BPMChangeData item in Enumerable.Reverse(_composition._bpmList))
			{
				if (!(item.time.msec > msec))
				{
					bPMChangeData = item;
					break;
				}
			}
			double num = (double)(msec - bPMChangeData.time.msec) * (double)getResolution() * (double)bPMChangeData.bpm / 240000.0;
			return (float)bPMChangeData.time.grid + (float)num;
		}

		public bool IsEach(NotesTypeID type1, NotesTypeID type2)
		{
			if (IsConnectNote(type1) || IsConnectNote(type2))
			{
				return false;
			}
			if (IsSlide(type1))
			{
				if (IsSlide(type2))
				{
					return true;
				}
			}
			else if (!IsSlide(type2))
			{
				return true;
			}
			return false;
		}

		public bool IsSlide(NotesTypeID type)
		{
			NotesTypeID.Def @enum = type.getEnum();
			if (@enum == NotesTypeID.Def.Slide || (uint)(@enum - 14) <= 2u)
			{
				return true;
			}
			return false;
		}

		public bool IsSlideAll(NotesTypeID type)
		{
			NotesTypeID.Def @enum = type.getEnum();
			if (@enum == NotesTypeID.Def.Slide || (uint)(@enum - 14) <= 2u || @enum == NotesTypeID.Def.ConnectSlide)
			{
				return true;
			}
			return false;
		}

		public bool IsStar(NotesTypeID type)
		{
			NotesTypeID.Def @enum = type.getEnum();
			if ((uint)(@enum - 6) <= 2u || @enum == NotesTypeID.Def.ExBreakStar)
			{
				return true;
			}
			return false;
		}

		public bool IsConnectNote(NotesTypeID type)
		{
			NotesTypeID.Def @enum = type.getEnum();
			if (@enum == NotesTypeID.Def.ConnectSlide)
			{
				return true;
			}
			return false;
		}

		public bool IsTouch(NotesTypeID type1)
		{
			NotesTypeID.Def @enum = type1.getEnum();
			if ((uint)(@enum - 9) <= 1u)
			{
				return true;
			}
			return false;
		}

		public bool IsTouchTap(NotesTypeID type1)
		{
			NotesTypeID.Def @enum = type1.getEnum();
			if (@enum == NotesTypeID.Def.TouchTap)
			{
				return true;
			}
			return false;
		}

		public bool IsTouchHold(NotesTypeID type1)
		{
			NotesTypeID.Def @enum = type1.getEnum();
			if (@enum == NotesTypeID.Def.TouchHold)
			{
				return true;
			}
			return false;
		}

		public bool IsNormalTap(NotesTypeID type1)
		{
			if (!IsSlideAll(type1))
			{
				return !IsTouch(type1);
			}
			return false;
		}

		public bool IsEachLink(NotesTypeID type1, NotesTypeID type2)
		{
			if (!IsNormalTap(type1))
			{
				return false;
			}
			if (!IsNormalTap(type2))
			{
				return false;
			}
			return true;
		}

		public bool IsEachTouchTapLink(NotesTypeID type1, NotesTypeID type2)
		{
			if (!IsTouchTap(type1))
			{
				return false;
			}
			if (!IsTouchTap(type2))
			{
				return false;
			}
			return true;
		}

		public bool IsEachTouchHoldLink(NotesTypeID type1, NotesTypeID type2)
		{
			if (!IsTouchHold(type1))
			{
				return false;
			}
			if (!IsTouchHold(type2))
			{
				return false;
			}
			return true;
		}

		protected void set(NotesReader r)
		{
			_loadType = r._loadType;
			_header = r._header;
			_composition = r._composition;
			_note = r._note;
			_total = r._total;
		}

		private NotesTime timeMin(NotesTime a, NotesTime b)
		{
			if (!(a < b))
			{
				return b;
			}
			return a;
		}

		private NotesTime timeMax(NotesTime a, NotesTime b)
		{
			if (!(a > b))
			{
				return b;
			}
			return a;
		}
	}
}
