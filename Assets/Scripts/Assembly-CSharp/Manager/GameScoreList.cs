using System.Collections.Generic;
using System.Linq;
using DB;
using Datas.DebugData;
using Game;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager.MaiStudio;
using Manager.Party.Party;
using Manager.UserDatas;

namespace Manager
{
	public class GameScoreList
	{
		public bool IsEnable;

		public ulong UserID;

		public string UserName;

		public UserData.UserIDType UserType;

		public uint TheoryChain;

		public bool IsChallenge;

		public bool IsCourse;

		public bool IsLifeTrackSkip;

		public bool IsKaleidxScope;

		public bool IsExTrack;

		public bool IsCourseForceFail;

		public bool IsLifeZero;

		private uint _missPoints = 1u;

		private uint _prevCriticalNum;

		private uint _prevPerfectNum;

		private uint _prevGreatNum;

		private uint _prevGoodNum;

		private uint _prevMissNum;

		private uint _nowCriticalNum;

		private uint _nowPerfectNum;

		private uint _nowGreatNum;

		private uint _nowGoodNum;

		private uint _nowMissNum;

		private readonly int _monitorIndex;

		private JudgeResultSt[] _judgeResultList;

		private readonly uint[,] _resultList = new uint[6, 15];

		private readonly uint[] _totalJudgeList = new uint[6];

		private readonly uint[] _totalJudgeListUtageDoublePlayer = new uint[6];

		public NotesTotal ScoreTotal;

		public SessionInfo SessionInfo;

		public bool IsTrackSkip;

		public bool IsClear;

		public uint VsRank;

		public UserOption UserOption;

		public int SelectCategoryID;

		public bool RandomSelect;

		public bool IsLongMusic;

		public bool IsSpecialMusic;

		public int[] CharaSlot = new int[5];

		public uint[] CharaLevel = new uint[5];

		public uint[] CharaAwake = new uint[5];

		public List<RivalData> Rival = new List<RivalData>();

		public bool IsFriendBattle;

		public bool IsRivalBoss;

		public long UnixTime { get; private set; }

		public int TrackNo { get; private set; }

		public int PlayerIndex { get; private set; }

		public uint CriticalNum { get; private set; }

		public uint PerfectNum { get; private set; }

		public uint GreatNum { get; private set; }

		public uint GoodNum { get; private set; }

		public uint MissNum { get; private set; }

		public uint TrueCriticalNum { get; private set; }

		public uint TruePerfectNum { get; private set; }

		public decimal TheoryIgnoreBreakAchivement { get; private set; }

		public decimal TheoryBreakAchivement { get; private set; }

		public decimal AchivementIgnoreBreak { get; private set; }

		public decimal AchivementBreakOnly { get; private set; }

		public uint TotalScore { get; private set; }

		public uint TheoryScore { get; private set; }

		public bool ResetCombo { get; private set; }

		public uint Combo { get; private set; }

		public uint MaxCombo { get; private set; }

		public uint TheoryCombo { get; private set; }

		public PlayComboflagID ComboType { get; private set; }

		public PlayComboflagID NowComboType { get; private set; }

		public PlaySyncflagID SyncType { get; set; }

		public uint ComboAddThisFrame { get; private set; }

		public uint Chain { get; private set; }

		public uint MaxChain { get; private set; }

		public uint Fast { get; private set; }

		public uint Late { get; private set; }

		public uint Life { get; private set; }

		public uint StartLife { get; private set; }

		public decimal PreAchivement { get; private set; }

		public decimal Achivement { get; private set; }

		public uint PreDxScore { get; private set; }

		public uint DxScore { get; private set; }

		public uint TheoryDxScore { get; private set; }

		public uint PreMusicRate { get; private set; }

		public uint MusicRate { get; private set; }

		public uint PreDanRate { get; private set; }

		public uint DanRate { get; private set; }

		public UdemaeID PreDan { get; private set; }

		public UdemaeID Dan { get; private set; }

		public UdemaeID MaxDan { get; private set; }

		public uint PreUdemaeValue { get; private set; }

		public uint PreClassValue { get; private set; }

		public uint ClassValue { get; private set; }

		public bool IsHuman()
		{
			return UserData.IsHuman(UserType);
		}

		public bool IsTrial()
		{
			return UserData.IsTrial(UserType);
		}

		public bool IsGhost()
		{
			return UserData.IsGhost(UserType);
		}

		public bool IsNpc()
		{
			return UserData.IsNpc(UserType);
		}

		public bool IsBoss()
		{
			return UserData.IsBoss(UserType);
		}

		public uint PreRating()
		{
			return PreDanRate + PreMusicRate;
		}

		public uint Rating()
		{
			return DanRate + MusicRate;
		}

		public GameScoreList(int index)
		{
			_monitorIndex = index;
		}

		public bool CheckResultNum(int resultNum)
		{
			return NotesManager.Instance(_monitorIndex).getReader().GetNoteList()
				.Count == resultNum;
		}

		public void SetForceAchivement_Battle(float achivement)
		{
			decimal targetAchieve = (decimal)achivement;
			NoteJudge.ETiming[] array = new NoteJudge.ETiming[8]
			{
				NoteJudge.ETiming.Critical,
				NoteJudge.ETiming.LatePerfect,
				NoteJudge.ETiming.LatePerfect2nd,
				NoteJudge.ETiming.LateGreat,
				NoteJudge.ETiming.LateGreat2nd,
				NoteJudge.ETiming.LateGreat3rd,
				NoteJudge.ETiming.LateGood,
				NoteJudge.ETiming.TooLate
			};
			uint noteNum = ScoreTotal._totalData[11] + ScoreTotal._totalData[17] + ScoreTotal._totalData[13] + ScoreTotal._totalData[16];
			uint num = ScoreTotal._totalData[1] + ScoreTotal._totalData[7] + ScoreTotal._totalData[12] + ScoreTotal._totalData[14];
			uint num2 = ScoreTotal._totalData[15];
			uint num3 = ScoreTotal._totalData[5];
			uint num4 = ScoreTotal._totalData[4];
			uint num5 = ScoreTotal._totalData[3] + ScoreTotal._totalData[10];
			uint num6 = ScoreTotal._totalData[2] + ScoreTotal._totalData[8];
			uint num7 = ScoreTotal._totalData[0] + ScoreTotal._totalData[6] + ScoreTotal._totalData[9];
			NotesTypeID.Def downerKind = NotesTypeID.Def.ExBreakTap;
			if (num7 != 0)
			{
				downerKind = NotesTypeID.Def.Begin;
			}
			else if (num5 != 0)
			{
				downerKind = NotesTypeID.Def.Hold;
			}
			else if (num4 != 0)
			{
				downerKind = NotesTypeID.Def.ExHold;
			}
			else if (num3 != 0)
			{
				downerKind = NotesTypeID.Def.Slide;
			}
			else if (num6 != 0)
			{
				downerKind = NotesTypeID.Def.ExTap;
			}
			else if (num2 != 0)
			{
				downerKind = NotesTypeID.Def.ExSlide;
			}
			else if (num != 0)
			{
				downerKind = NotesTypeID.Def.Break;
			}
			uint normalScore = 0u;
			uint bonusScore = 0u;
			uint normalTheoryScore = 0u;
			uint bonusTheoryScore = 0u;
			uint[] judgeNum = new uint[array.Length];
			uint[] useJudgeNum = new uint[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				judgeNum[i] = 0u;
				useJudgeNum[i] = 0u;
			}
			ProcessCalcJudgeBreak(ref normalScore, ref bonusScore, ref normalTheoryScore, ref bonusTheoryScore, ref judgeNum, noteNum, targetAchieve, array, NotesTypeID.Def.ExBreakTap);
			uint[] judgeNum2 = new uint[array.Length];
			uint[] useJudgeNum2 = new uint[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				judgeNum2[j] = 0u;
				useJudgeNum2[j] = 0u;
			}
			ProcessCalcJudgeBreak(ref normalScore, ref bonusScore, ref normalTheoryScore, ref bonusTheoryScore, ref judgeNum2, num, targetAchieve, array, NotesTypeID.Def.Break);
			decimal bonusAchieve = default(decimal);
			if (bonusTheoryScore != 0)
			{
				bonusAchieve = (decimal)bonusScore / (decimal)bonusTheoryScore;
			}
			uint[] judgeNum3 = new uint[array.Length];
			uint[] useJudgeNum3 = new uint[array.Length];
			for (int k = 0; k < array.Length; k++)
			{
				judgeNum3[k] = 0u;
				useJudgeNum3[k] = 0u;
			}
			ProcessCalcJudge(ref normalTheoryScore, ref normalScore, ref judgeNum3, bonusAchieve, num2, targetAchieve, array, downerKind, NotesTypeID.Def.ExSlide);
			uint[] judgeNum4 = new uint[array.Length];
			uint[] useJudgeNum4 = new uint[array.Length];
			for (int l = 0; l < array.Length; l++)
			{
				judgeNum4[l] = 0u;
				useJudgeNum4[l] = 0u;
			}
			ProcessCalcJudge(ref normalTheoryScore, ref normalScore, ref judgeNum4, bonusAchieve, num4, targetAchieve, array, downerKind, NotesTypeID.Def.ExHold);
			uint[] judgeNum5 = new uint[array.Length];
			uint[] useJudgeNum5 = new uint[array.Length];
			for (int m = 0; m < array.Length; m++)
			{
				judgeNum5[m] = 0u;
				useJudgeNum5[m] = 0u;
			}
			ProcessCalcJudge(ref normalTheoryScore, ref normalScore, ref judgeNum5, bonusAchieve, num6, targetAchieve, array, downerKind, NotesTypeID.Def.ExTap);
			uint[] judgeNum6 = new uint[array.Length];
			uint[] useJudgeNum6 = new uint[array.Length];
			for (int n = 0; n < array.Length; n++)
			{
				judgeNum6[n] = 0u;
				useJudgeNum6[n] = 0u;
			}
			ProcessCalcJudge(ref normalTheoryScore, ref normalScore, ref judgeNum6, bonusAchieve, num3, targetAchieve, array, downerKind, NotesTypeID.Def.Slide);
			uint[] judgeNum7 = new uint[array.Length];
			uint[] useJudgeNum7 = new uint[array.Length];
			for (int num8 = 0; num8 < array.Length; num8++)
			{
				judgeNum7[num8] = 0u;
				useJudgeNum7[num8] = 0u;
			}
			ProcessCalcJudge(ref normalTheoryScore, ref normalScore, ref judgeNum7, bonusAchieve, num5, targetAchieve, array, downerKind, NotesTypeID.Def.Hold);
			uint[] judgeNum8 = new uint[array.Length];
			uint[] useJudgeNum8 = new uint[array.Length];
			for (int num9 = 0; num9 < array.Length; num9++)
			{
				judgeNum8[num9] = 0u;
				useJudgeNum8[num9] = 0u;
			}
			ProcessCalcJudge(ref normalTheoryScore, ref normalScore, ref judgeNum8, bonusAchieve, num7, targetAchieve, array, downerKind, NotesTypeID.Def.Begin);
			NoteDataList noteList = NotesManager.Instance(_monitorIndex).getReader().GetNoteList();
			foreach (NoteData item in noteList)
			{
				if (item.type.getEnum() == NotesTypeID.Def.ExBreakTap || item.type.getEnum() == NotesTypeID.Def.ExBreakStar || item.type.getEnum() == NotesTypeID.Def.ExBreakHold || item.type.getEnum() == NotesTypeID.Def.ExBreakSlide)
				{
					NoteJudge.ETiming timing = distoributionNotes(ref judgeNum, ref useJudgeNum, array);
					NoteScore.EScoreType kind = GamePlayManager.NoteType2ScoreType(item.type);
					SetResult(item.indexNote, kind, timing);
				}
			}
			foreach (NoteData item2 in noteList)
			{
				if (item2.type.getEnum() == NotesTypeID.Def.Break || item2.type.getEnum() == NotesTypeID.Def.BreakStar || item2.type.getEnum() == NotesTypeID.Def.BreakHold || item2.type.getEnum() == NotesTypeID.Def.BreakSlide)
				{
					NoteJudge.ETiming timing2 = distoributionNotes(ref judgeNum2, ref useJudgeNum2, array);
					NoteScore.EScoreType kind2 = GamePlayManager.NoteType2ScoreType(item2.type);
					SetResult(item2.indexNote, kind2, timing2);
				}
			}
			foreach (NoteData item3 in noteList)
			{
				if (item3.type.getEnum() == NotesTypeID.Def.ExSlide)
				{
					NoteJudge.ETiming timing3 = distoributionNotes(ref judgeNum3, ref useJudgeNum3, array);
					NoteScore.EScoreType kind3 = GamePlayManager.NoteType2ScoreType(item3.type);
					SetResult(item3.indexNote, kind3, timing3);
				}
			}
			foreach (NoteData item4 in noteList)
			{
				if (item4.type.getEnum() == NotesTypeID.Def.ExHold)
				{
					NoteJudge.ETiming timing4 = distoributionNotes(ref judgeNum4, ref useJudgeNum4, array);
					NoteScore.EScoreType kind4 = GamePlayManager.NoteType2ScoreType(item4.type);
					SetResult(item4.indexNote, kind4, timing4);
				}
			}
			foreach (NoteData item5 in noteList)
			{
				if (item5.type.getEnum() == NotesTypeID.Def.ExTap || item5.type.getEnum() == NotesTypeID.Def.ExStar)
				{
					NoteJudge.ETiming timing5 = distoributionNotes(ref judgeNum5, ref useJudgeNum5, array);
					NoteScore.EScoreType kind5 = GamePlayManager.NoteType2ScoreType(item5.type);
					SetResult(item5.indexNote, kind5, timing5);
				}
			}
			foreach (NoteData item6 in noteList)
			{
				if (item6.type.getEnum() == NotesTypeID.Def.Slide)
				{
					NoteJudge.ETiming timing6 = distoributionNotes(ref judgeNum6, ref useJudgeNum6, array);
					NoteScore.EScoreType kind6 = GamePlayManager.NoteType2ScoreType(item6.type);
					SetResult(item6.indexNote, kind6, timing6);
				}
			}
			foreach (NoteData item7 in noteList)
			{
				if (item7.type.getEnum() == NotesTypeID.Def.Hold || item7.type.getEnum() == NotesTypeID.Def.TouchHold)
				{
					NoteJudge.ETiming timing7 = distoributionNotes(ref judgeNum7, ref useJudgeNum7, array);
					NoteScore.EScoreType kind7 = GamePlayManager.NoteType2ScoreType(item7.type);
					SetResult(item7.indexNote, kind7, timing7);
				}
			}
			foreach (NoteData item8 in noteList)
			{
				if (item8.type.getEnum() == NotesTypeID.Def.Begin || item8.type.getEnum() == NotesTypeID.Def.Star || item8.type.getEnum() == NotesTypeID.Def.TouchTap)
				{
					NoteJudge.ETiming timing8 = distoributionNotes(ref judgeNum8, ref useJudgeNum8, array);
					NoteScore.EScoreType kind8 = GamePlayManager.NoteType2ScoreType(item8.type);
					SetResult(item8.indexNote, kind8, timing8);
				}
			}
		}

		private void ProcessCalcJudgeBreak(ref uint normalScore, ref uint bonusScore, ref uint normalTheoryScore, ref uint bonusTheoryScore, ref uint[] judgeNum, uint noteNum, decimal targetAchieve, NoteJudge.ETiming[] scoreTable, NotesTypeID.Def type)
		{
			for (int i = 0; i < noteNum; i++)
			{
				normalTheoryScore += NoteScore.GetJudgeScore(scoreTable[0], NoteScore.EScoreType.Break);
				bonusTheoryScore += NoteScore.GetJudgeScore(scoreTable[0], NoteScore.EScoreType.BreakBonus);
				int num = 0;
				foreach (NoteJudge.ETiming item in scoreTable.Reverse())
				{
					if (type.isExBreak() && item != NoteJudge.ETiming.Critical && item != NoteJudge.ETiming.TooLate)
					{
						num++;
						continue;
					}
					uint num2 = normalScore + NoteScore.GetJudgeScore(item, NoteScore.EScoreType.Break);
					uint num3 = bonusScore + NoteScore.GetJudgeScore(item, NoteScore.EScoreType.BreakBonus);
					decimal num4 = 0.0m;
					num4 = ((bonusTheoryScore != 0) ? ((decimal)num2 / (decimal)normalTheoryScore * 100.0m + (decimal)num3 / (decimal)bonusTheoryScore) : ((decimal)num2 / (decimal)normalTheoryScore * 100.0m));
					if (num4 >= targetAchieve || item == NoteJudge.ETiming.Critical)
					{
						normalScore = num2;
						bonusScore = num3;
						judgeNum[scoreTable.Length - num - 1]++;
						break;
					}
					num++;
				}
			}
		}

		private void ProcessCalcJudge(ref uint normalTheoryScore, ref uint normalScore, ref uint[] judgeNum, decimal bonusAchieve, uint noteNum, decimal targetAchieve, NoteJudge.ETiming[] scoreTable, NotesTypeID.Def downerKind, NotesTypeID.Def type)
		{
			for (int i = 0; i < noteNum; i++)
			{
				normalTheoryScore += NoteScore.GetJudgeScore(scoreTable[0], GamePlayManager.NoteType2ScoreType(type));
				int num = 0;
				if (downerKind == type)
				{
					foreach (NoteJudge.ETiming eTiming in scoreTable)
					{
						if (!type.isEx() || eTiming == NoteJudge.ETiming.Critical || eTiming == NoteJudge.ETiming.TooLate)
						{
							uint num2 = normalScore + NoteScore.GetJudgeScore(eTiming, GamePlayManager.NoteType2ScoreType(type));
							if ((decimal)num2 / (decimal)normalTheoryScore * 100.0m + bonusAchieve < targetAchieve || eTiming == NoteJudge.ETiming.TooLate)
							{
								normalScore = num2;
								judgeNum[num]++;
								break;
							}
						}
						num++;
					}
					continue;
				}
				foreach (NoteJudge.ETiming item in scoreTable.Reverse())
				{
					if (!type.isEx() || item == NoteJudge.ETiming.Critical || item == NoteJudge.ETiming.TooLate)
					{
						uint num3 = normalScore + NoteScore.GetJudgeScore(item, GamePlayManager.NoteType2ScoreType(type));
						if ((decimal)num3 / (decimal)normalTheoryScore * 100.0m + bonusAchieve >= targetAchieve || item == NoteJudge.ETiming.Critical)
						{
							normalScore = num3;
							judgeNum[scoreTable.Length - num - 1]++;
							break;
						}
					}
					num++;
				}
			}
		}

		private NoteJudge.ETiming distoributionNotes(ref uint[] judgeNum, ref uint[] useJudgeNum, NoteJudge.ETiming[] scoreTable)
		{
			NoteJudge.ETiming result = NoteJudge.ETiming.TooLate;
			float num = 1000f;
			int num2 = 0;
			for (int i = 0; i < useJudgeNum.Length; i++)
			{
				if (judgeNum[i] != 0)
				{
					float num3 = (float)useJudgeNum[i] / (float)judgeNum[i];
					float num4 = (float)(useJudgeNum[i] + 1) / (float)judgeNum[i];
					float num5 = num3 + num4;
					if (num5 < num)
					{
						num = num5;
						result = scoreTable[i];
						num2 = i;
					}
				}
			}
			useJudgeNum[num2]++;
			return result;
		}

		public void SetForceAchivementLowAP()
		{
			foreach (NoteData note in NotesManager.Instance(_monitorIndex).getReader().GetNoteList())
			{
				if (note.type.isConnectSlide())
				{
					note.isJudged = true;
					continue;
				}
				NoteJudge.ETiming timing = NoteJudge.ETiming.LatePerfect2nd;
				NoteScore.EScoreType kind = GamePlayManager.NoteType2ScoreType(note.type);
				SetResult(note.indexNote, kind, timing);
			}
		}

		public void SetForceAchivement1Miss()
		{
			NoteDataList noteList = NotesManager.Instance(_monitorIndex).getReader().GetNoteList();
			bool flag = false;
			foreach (NoteData item in noteList)
			{
				if (item.type.isConnectSlide())
				{
					item.isJudged = true;
					continue;
				}
				NoteJudge.ETiming timing = NoteJudge.ETiming.Critical;
				if (!flag)
				{
					timing = NoteJudge.ETiming.TooLate;
					flag = true;
				}
				NoteScore.EScoreType kind = GamePlayManager.NoteType2ScoreType(item.type);
				SetResult(item.indexNote, kind, timing);
			}
		}

		public void SetForceAchivement(int achivement, int dxscore)
		{
		}

		public void SetGhostData(UserGhost ghost)
		{
			NoteDataList noteList = NotesManager.Instance(_monitorIndex).getReader().GetNoteList();
			IsEnable = true;
			UserID = ghost.Id;
			UserName = ghost.Name;
			UserType = UserData.UserIDType.Ghost;
			for (int i = 0; i < noteList.Count; i++)
			{
				NoteScore.EScoreType kind = GamePlayManager.NoteType2ScoreType(noteList[i].type);
				SetResult(noteList[i].indexNote, kind, (NoteJudge.ETiming)ghost.GetResultIndexTo(i));
			}
		}

		public void SetResult(int index, NoteScore.EScoreType kind, NoteJudge.ETiming timing)
		{
			if (!IsEnable)
			{
				return;
			}
			NotesReader reader = NotesManager.Instance(_monitorIndex).getReader();
			NoteData noteData = reader.GetNoteList()[index];
			if (noteData.isJudged)
			{
				return;
			}
			noteData.isJudged = true;
			if (IsTrackSkip)
			{
				timing = NoteJudge.ETiming.TooLate;
				if (IsChallenge || IsLifeTrackSkip)
				{
					Life = 0u;
				}
			}
			if (kind == NoteScore.EScoreType.Touch && noteData.indexTouchGroup != -1)
			{
				List<TouchChainList> touchChainList = reader.GetTouchChainList();
				touchChainList[noteData.indexTouchGroup].EndCount++;
				touchChainList[noteData.indexTouchGroup].ChainJudge = timing;
			}
			_judgeResultList[index].UpdateScore(_monitorIndex, kind, timing);
			if (timing == NoteJudge.ETiming.TooFast || timing == NoteJudge.ETiming.TooLate)
			{
				Combo = 0u;
				ResetCombo = true;
				ComboAddThisFrame = 0u;
			}
			else
			{
				Combo++;
				ComboAddThisFrame++;
			}
			if (MaxCombo < Combo)
			{
				MaxCombo = Combo;
			}
			switch (UserOption.DispJudge)
			{
			case OptionDispjudgeID.Type3B:
			case OptionDispjudgeID.Type3C:
			case OptionDispjudgeID.Type3D:
				switch (timing)
				{
				case NoteJudge.ETiming.FastGood:
				case NoteJudge.ETiming.FastGreat3rd:
				case NoteJudge.ETiming.FastGreat2nd:
				case NoteJudge.ETiming.FastGreat:
				case NoteJudge.ETiming.FastPerfect2nd:
				case NoteJudge.ETiming.FastPerfect:
					Fast++;
					break;
				case NoteJudge.ETiming.LatePerfect:
				case NoteJudge.ETiming.LatePerfect2nd:
				case NoteJudge.ETiming.LateGreat:
				case NoteJudge.ETiming.LateGreat2nd:
				case NoteJudge.ETiming.LateGreat3rd:
				case NoteJudge.ETiming.LateGood:
					Late++;
					break;
				}
				break;
			case OptionDispjudgeID.Type1E:
			case OptionDispjudgeID.Type2E:
				switch (timing)
				{
				case NoteJudge.ETiming.FastGood:
				case NoteJudge.ETiming.FastGreat3rd:
				case NoteJudge.ETiming.FastGreat2nd:
				case NoteJudge.ETiming.FastGreat:
					Fast++;
					break;
				case NoteJudge.ETiming.LateGreat:
				case NoteJudge.ETiming.LateGreat2nd:
				case NoteJudge.ETiming.LateGreat3rd:
				case NoteJudge.ETiming.LateGood:
					Late++;
					break;
				case NoteJudge.ETiming.FastPerfect2nd:
				case NoteJudge.ETiming.FastPerfect:
					if (kind == NoteScore.EScoreType.Break)
					{
						Fast++;
					}
					break;
				case NoteJudge.ETiming.LatePerfect:
				case NoteJudge.ETiming.LatePerfect2nd:
					if (kind == NoteScore.EScoreType.Break)
					{
						Late++;
					}
					break;
				case NoteJudge.ETiming.Critical:
					break;
				}
				break;
			case OptionDispjudgeID.Type2F:
				switch (timing)
				{
				case NoteJudge.ETiming.FastGood:
				case NoteJudge.ETiming.FastGreat3rd:
				case NoteJudge.ETiming.FastGreat2nd:
				case NoteJudge.ETiming.FastGreat:
					Fast++;
					break;
				case NoteJudge.ETiming.FastPerfect2nd:
				case NoteJudge.ETiming.FastPerfect:
					if (kind == NoteScore.EScoreType.Break)
					{
						Fast++;
					}
					break;
				case NoteJudge.ETiming.LateGreat:
				case NoteJudge.ETiming.LateGreat2nd:
				case NoteJudge.ETiming.LateGreat3rd:
				case NoteJudge.ETiming.LateGood:
					Late++;
					break;
				case NoteJudge.ETiming.LatePerfect:
				case NoteJudge.ETiming.LatePerfect2nd:
					if (kind == NoteScore.EScoreType.Break)
					{
						Late++;
					}
					break;
				case NoteJudge.ETiming.Critical:
					break;
				}
				break;
			case OptionDispjudgeID.Type4E:
				switch (timing)
				{
				case NoteJudge.ETiming.FastGood:
				case NoteJudge.ETiming.FastGreat3rd:
				case NoteJudge.ETiming.FastGreat2nd:
				case NoteJudge.ETiming.FastGreat:
				case NoteJudge.ETiming.FastPerfect2nd:
				case NoteJudge.ETiming.FastPerfect:
					if (kind == NoteScore.EScoreType.Break)
					{
						Fast++;
					}
					break;
				case NoteJudge.ETiming.LatePerfect:
				case NoteJudge.ETiming.LatePerfect2nd:
				case NoteJudge.ETiming.LateGreat:
				case NoteJudge.ETiming.LateGreat2nd:
				case NoteJudge.ETiming.LateGreat3rd:
				case NoteJudge.ETiming.LateGood:
					if (kind == NoteScore.EScoreType.Break)
					{
						Late++;
					}
					break;
				}
				break;
			default:
				switch (timing)
				{
				case NoteJudge.ETiming.FastGood:
				case NoteJudge.ETiming.FastGreat3rd:
				case NoteJudge.ETiming.FastGreat2nd:
				case NoteJudge.ETiming.FastGreat:
					Fast++;
					break;
				case NoteJudge.ETiming.LateGreat:
				case NoteJudge.ETiming.LateGreat2nd:
				case NoteJudge.ETiming.LateGreat3rd:
				case NoteJudge.ETiming.LateGood:
					Late++;
					break;
				}
				break;
			}
		}

		public uint GetJudgeNumOfJudgeType(NoteJudge.ETiming timing)
		{
			if (!IsEnable)
			{
				return 0u;
			}
			uint num = 0u;
			JudgeResultSt[] judgeResultList = _judgeResultList;
			for (int i = 0; i < judgeResultList.Length; i++)
			{
				JudgeResultSt judgeResultSt = judgeResultList[i];
				if (judgeResultSt.Judged && judgeResultSt.Timing == (int)timing)
				{
					num++;
				}
			}
			return num;
		}

		public uint GetDeluxeScoreAll()
		{
			if (!IsEnable)
			{
				return 0u;
			}
			return DxScore;
		}

		public int GetDeluxeScoreMinusAll()
		{
			if (!IsEnable)
			{
				return 0;
			}
			return (int)(DxScore - TheoryDxScore);
		}

		public decimal GetAchivement()
		{
			if (!IsEnable)
			{
				return 0m;
			}
			return Achivement;
		}

		public decimal GetDecAchivement()
		{
			if (!IsEnable)
			{
				return 0m;
			}
			decimal num = 100.0m;
			if (SessionInfo.isUtageCoop)
			{
				num *= 2m;
			}
			return num - GetTheoryAchivementIgnoreBreakDiff() + GetAchivementBreak();
		}

		public decimal GetDecTheoryAchivement()
		{
			if (!IsEnable)
			{
				return 0m;
			}
			decimal num = 101.0m;
			if (SessionInfo.isUtageCoop)
			{
				num *= 2m;
			}
			return num - GetTheoryAchivementDiff();
		}

		public decimal GetAchivementIgnoreBreak()
		{
			if (!IsEnable)
			{
				return 0m;
			}
			return AchivementIgnoreBreak;
		}

		public decimal GetAchivementBreak()
		{
			if (!IsEnable)
			{
				return 0m;
			}
			return AchivementBreakOnly;
		}

		public decimal GetTheoryAchivement()
		{
			if (!IsEnable)
			{
				return 0m;
			}
			return TheoryIgnoreBreakAchivement + TheoryBreakAchivement;
		}

		public decimal GetTheoryAchivementIgnoreBreak()
		{
			if (!IsEnable)
			{
				return 0m;
			}
			return TheoryIgnoreBreakAchivement;
		}

		public decimal GetTheoryAchivementBreak()
		{
			if (!IsEnable)
			{
				return 0m;
			}
			return TheoryBreakAchivement;
		}

		public decimal GetTheoryAchivementDiff()
		{
			if (!IsEnable)
			{
				return 0m;
			}
			return GetTheoryAchivement() - GetAchivement();
		}

		public decimal GetTheoryAchivementIgnoreBreakDiff()
		{
			if (!IsEnable)
			{
				return 0m;
			}
			return GetTheoryAchivementIgnoreBreak() - GetAchivementIgnoreBreak();
		}

		public decimal GetTheoryAchivementBreakDiff()
		{
			if (!IsEnable)
			{
				return 0m;
			}
			return GetAchivementBreak() - GetAchivementBreak();
		}

		public JudgeResultSt GetScoreAt(int index)
		{
			return _judgeResultList[index];
		}

		public int GetScoreLength()
		{
			return _judgeResultList.Length;
		}

		public void Initialize(int monitorIndex, bool isParty)
		{
			NotesManager notesManager = NotesManager.Instance(monitorIndex);
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
			IsEnable = true;
			UserID = userData.Detail.UserID;
			UserName = userData.Detail.UserName;
			UserType = userData.UserType;
			Achivement = 0m;
			AchivementIgnoreBreak = 0m;
			AchivementBreakOnly = 0m;
			TheoryIgnoreBreakAchivement = 0m;
			TheoryBreakAchivement = 0m;
			TotalScore = 0u;
			TheoryScore = 0u;
			DxScore = 0u;
			TheoryDxScore = 0u;
			VsRank = 0u;
			ResetCombo = true;
			ComboAddThisFrame = 0u;
			Combo = 0u;
			MaxCombo = 0u;
			ComboType = PlayComboflagID.None;
			NowComboType = PlayComboflagID.None;
			SyncType = PlaySyncflagID.None;
			Chain = 0u;
			MaxChain = 0u;
			Fast = 0u;
			Late = 0u;
			Life = 0u;
			IsChallenge = false;
			IsCourse = false;
			IsCourseForceFail = false;
			IsLifeTrackSkip = false;
			IsLifeZero = false;
			_prevCriticalNum = 0u;
			_prevPerfectNum = 0u;
			_prevGreatNum = 0u;
			_prevGoodNum = 0u;
			_prevMissNum = 0u;
			_nowCriticalNum = 0u;
			_nowPerfectNum = 0u;
			_nowGreatNum = 0u;
			_nowGoodNum = 0u;
			_nowMissNum = 0u;
			MusicRate = 0u;
			DanRate = 0u;
			UserOption = new UserOption(userData.Option);
			SelectCategoryID = userData.Extend.CategoryIndex;
			userData.Detail.CharaSlot.CopyTo(CharaSlot, 0);
			int i;
			for (i = 0; i < CharaSlot.Length; i++)
			{
				CharaLevel[i] = 0u;
				CharaAwake[i] = 0u;
				if (CharaSlot[i] == 0)
				{
					continue;
				}
				try
				{
					UserChara userChara = userData.CharaList.FirstOrDefault((UserChara x) => x.ID == CharaSlot[i]);
					CharaLevel[i] = userChara.Level;
					CharaAwake[i] = userChara.Awakening;
				}
				catch
				{
				}
			}
			if (GameManager.IsTutorial)
			{
				UserOption.InitializeTutorial();
			}
			notesManager.initialize();
			MusicDifficultyID musicDifficultyID = (MusicDifficultyID)GameManager.SelectDifficultyID[monitorIndex];
			if ((uint)musicDifficultyID <= 4u)
			{
				if (GameManager.SelectMusicID[monitorIndex] < 100000)
				{
					InitalizeNormal(monitorIndex);
				}
				else
				{
					InitalizeUtage(monitorIndex);
				}
			}
			TrackNo = (int)GameManager.MusicTrackNumber;
			notesManager.loadScore(SessionInfo);
			ScoreTotal = notesManager.getReader().GetTotal();
			PreAchivement = 0m;
			PreDxScore = 0u;
			UserScore value = null;
			userData.ScoreDic[SessionInfo.difficulty].TryGetValue(SessionInfo.musicId, out value);
			if (value != null)
			{
				PreAchivement = (int)value.achivement;
				PreDxScore = value.deluxscore;
			}
			PreUdemaeValue = (uint)userData.RatingList.Udemae.ClassValue;
			PreClassValue = (uint)userData.RatingList.Udemae.ClassValue;
			PreDan = userData.RatingList.Udemae.ClassID;
			MaxDan = userData.RatingList.Udemae.MaxClassID;
			PreMusicRate = userData.Detail.MusicRating;
			PreDanRate = userData.Detail.GradeRating;
			if (!IsHuman())
			{
				ClassValue = (uint)userData.RatingList.Udemae.ClassValue;
				MusicRate = userData.Detail.Rating;
				DanRate = 0u;
			}
			IsFriendBattle = false;
			IsRivalBoss = false;
			IsTrackSkip = false;
			_judgeResultList = new JudgeResultSt[ScoreTotal.GetAllNoteNumWithSpechialNotes()];
			for (int j = 0; j < _judgeResultList.Length; j++)
			{
				_judgeResultList[j].Judged = false;
				if (j < notesManager.getReader().GetNoteList().Count && notesManager.getReader().GetNoteList()[j].type.isConnectSlide())
				{
					_judgeResultList[j].Judged = true;
					_judgeResultList[j].Timing = 15;
					_judgeResultList[j].Type = NoteScore.EScoreType.End;
				}
			}
			for (int k = 0; k < 6; k++)
			{
				for (int l = 0; l < 15; l++)
				{
					_resultList[k, l] = 0u;
				}
			}
			_totalJudgeList[0] = ScoreTotal.GetTapNum();
			_totalJudgeList[3] = ScoreTotal.GetBreakNum();
			_totalJudgeList[1] = ScoreTotal.GetHoldNum();
			_totalJudgeList[2] = ScoreTotal.GetSlideNum();
			_totalJudgeList[4] = ScoreTotal.GetTouchNum();
			_totalJudgeListUtageDoublePlayer[0] = ScoreTotal.GetTapNum();
			_totalJudgeListUtageDoublePlayer[3] = ScoreTotal.GetBreakNum();
			_totalJudgeListUtageDoublePlayer[1] = ScoreTotal.GetHoldNum();
			_totalJudgeListUtageDoublePlayer[2] = ScoreTotal.GetSlideNum();
			_totalJudgeListUtageDoublePlayer[4] = ScoreTotal.GetTouchNum();
			TheoryCombo = ScoreTotal.GetAllNoteNum();
			TheoryScore = ScoreTotal._allPerfectPlusScore;
			UnixTime = TimeManager.GetNowUnixTime();
			if (isParty)
			{
				if (Manager.Party.Party.Party.Get().IsHost())
				{
					PlayerIndex = monitorIndex;
				}
				else if (monitorIndex < 2)
				{
					PlayerIndex = monitorIndex + 2;
				}
				else
				{
					PlayerIndex = monitorIndex - 2;
				}
			}
			else
			{
				PlayerIndex = monitorIndex;
			}
		}

		public void InitializeHideScore(int monitorIndex, bool isParty)
		{
			Achivement = 0m;
			AchivementIgnoreBreak = 0m;
			AchivementBreakOnly = 0m;
			TheoryIgnoreBreakAchivement = 0m;
			TheoryBreakAchivement = 0m;
			TotalScore = 0u;
			TheoryScore = 0u;
			DxScore = 0u;
			TheoryDxScore = 0u;
			TheoryChain = 0u;
			TheoryCombo = 0u;
			VsRank = 0u;
			ResetCombo = true;
			ComboAddThisFrame = 0u;
			Combo = 0u;
			MaxCombo = 0u;
			ComboType = PlayComboflagID.None;
			NowComboType = PlayComboflagID.None;
			SyncType = PlaySyncflagID.None;
			Chain = 0u;
			MaxChain = 0u;
			Fast = 0u;
			Late = 0u;
			Life = 0u;
			IsChallenge = false;
			IsCourse = false;
			IsCourseForceFail = false;
			IsLifeTrackSkip = false;
			IsLifeZero = false;
			CriticalNum = 0u;
			PerfectNum = 0u;
			GreatNum = 0u;
			GoodNum = 0u;
			MissNum = 0u;
			_prevCriticalNum = 0u;
			_prevPerfectNum = 0u;
			_prevGreatNum = 0u;
			_prevGoodNum = 0u;
			_prevMissNum = 0u;
			_nowCriticalNum = 0u;
			_nowPerfectNum = 0u;
			_nowGreatNum = 0u;
			_nowGoodNum = 0u;
			_nowMissNum = 0u;
			MusicRate = 0u;
			DanRate = 0u;
			PreAchivement = 0m;
			PreDxScore = 0u;
			IsFriendBattle = false;
			IsRivalBoss = false;
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 15; j++)
				{
					_resultList[i, j] = 0u;
				}
			}
			_totalJudgeList[0] = 0u;
			_totalJudgeList[3] = 0u;
			_totalJudgeList[1] = 0u;
			_totalJudgeList[2] = 0u;
			_totalJudgeList[4] = 0u;
			_totalJudgeListUtageDoublePlayer[0] = 0u;
			_totalJudgeListUtageDoublePlayer[3] = 0u;
			_totalJudgeListUtageDoublePlayer[1] = 0u;
			_totalJudgeListUtageDoublePlayer[2] = 0u;
			_totalJudgeListUtageDoublePlayer[4] = 0u;
		}

		private void InitalizeNormal(int monitorIndex)
		{
			MusicData music = Singleton<DataManager>.Instance.GetMusic(GameManager.SelectMusicID[monitorIndex]);
			SessionInfo = new SessionInfo
			{
				musicId = GameManager.SelectMusicID[monitorIndex],
				notesData = music?.notesData[GameManager.SelectDifficultyID[monitorIndex]],
				difficulty = GameManager.SelectDifficultyID[monitorIndex],
				isTutorial = GameManager.IsTutorial,
				isAdvDemo = GameManager.IsAdvDemo,
				dPScoreFilePathAdd = "",
				isUtageCoop = false,
				utageKanjiText = "",
				longMusic = (music != null && Singleton<DataManager>.Instance.IsLong(music.longMusic))
			};
		}

		private void InitalizeUtage(int monitorIndex)
		{
			MusicData music = Singleton<DataManager>.Instance.GetMusic(GameManager.SelectMusicID[monitorIndex]);
			SessionInfo = new SessionInfo
			{
				musicId = GameManager.SelectMusicID[monitorIndex],
				notesData = ((7 >= GameManager.SelectMusicID[monitorIndex]) ? null : music.notesData[GameManager.SelectDifficultyID[monitorIndex]]),
				difficulty = GameManager.SelectDifficultyID[monitorIndex],
				isTutorial = GameManager.IsTutorial,
				isAdvDemo = GameManager.IsAdvDemo,
				dPScoreFilePathAdd = "",
				isUtageCoop = false,
				utageKanjiText = ((7 >= GameManager.SelectMusicID[monitorIndex]) ? "" : music.utageKanjiName),
				longMusic = Singleton<DataManager>.Instance.IsLong(music.longMusic)
			};
			UtagePlayStyle utagePlayStyle = music.utagePlayStyle;
			if (utagePlayStyle != 0 && utagePlayStyle == UtagePlayStyle.DoublePlayerScore)
			{
				SessionInfo.isUtageCoop = true;
				switch (monitorIndex)
				{
				case 0:
					SessionInfo.dPScoreFilePathAdd = "_L.ma2";
					break;
				case 1:
					SessionInfo.dPScoreFilePathAdd = "_R.ma2";
					break;
				}
			}
		}

		public void AdjustUtageScoreData(GameScoreList otherSideScore)
		{
			if (SessionInfo.isUtageCoop && otherSideScore != null)
			{
				NotesTotal scoreTotal = otherSideScore.ScoreTotal;
				_totalJudgeList[0] = ScoreTotal.GetTapNum() + scoreTotal.GetTapNum();
				_totalJudgeList[3] = ScoreTotal.GetBreakNum() + scoreTotal.GetBreakNum();
				_totalJudgeList[1] = ScoreTotal.GetHoldNum() + scoreTotal.GetHoldNum();
				_totalJudgeList[2] = ScoreTotal.GetSlideNum() + scoreTotal.GetSlideNum();
				_totalJudgeList[4] = ScoreTotal.GetTouchNum() + scoreTotal.GetTouchNum();
				TheoryCombo = ScoreTotal.GetAllNoteNum() + scoreTotal.GetAllNoteNum();
				TheoryScore = ScoreTotal._allPerfectPlusScore + scoreTotal._allPerfectPlusScore;
			}
		}

		public void InitCriticalPerfectChallenge()
		{
			_nowCriticalNum = TrueCriticalNum;
			_nowPerfectNum = TruePerfectNum;
			_nowGreatNum = GreatNum;
			_nowGoodNum = GoodNum;
			_nowMissNum = MissNum;
			_prevCriticalNum = _nowCriticalNum;
			_prevPerfectNum = _nowPerfectNum;
			_prevGreatNum = _nowGreatNum;
			_prevGoodNum = _nowGoodNum;
			_prevMissNum = _nowMissNum;
		}

		public void CalcUpdate()
		{
			if (!IsEnable || (Singleton<UserDataManager>.Instance.GetUserData(_monitorIndex).IsHuman() && _monitorIndex >= 2))
			{
				return;
			}
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 15; j++)
				{
					_resultList[i, j] = 0u;
				}
			}
			uint num = 0u;
			uint num2 = 0u;
			uint num3 = 0u;
			uint num4 = 0u;
			uint num5 = 0u;
			JudgeResultSt[] judgeResultList = _judgeResultList;
			for (int k = 0; k < judgeResultList.Length; k++)
			{
				JudgeResultSt judgeResultSt = judgeResultList[k];
				if (judgeResultSt.Type != NoteScore.EScoreType.End)
				{
					_resultList[(int)judgeResultSt.Type, judgeResultSt.Timing]++;
					num += judgeResultSt.Score;
					num3 += judgeResultSt.TheoryScore;
					num2 += judgeResultSt.ScoreBonus;
					num4 += judgeResultSt.TheoryScoreBonus;
					num5 += judgeResultSt.Deluxe;
				}
			}
			ComboType = PlayComboflagID.None;
			NowComboType = PlayComboflagID.None;
			CriticalNum = GetJudgeNumOfJudgeType(NoteJudge.ETiming.Critical);
			TrueCriticalNum = CriticalNum;
			PerfectNum = GetJudgeNumOfJudgeType(NoteJudge.ETiming.FastPerfect2nd) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.FastPerfect) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.LatePerfect) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.LatePerfect2nd);
			TruePerfectNum = PerfectNum;
			GreatNum = GetJudgeNumOfJudgeType(NoteJudge.ETiming.FastGreat3rd) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.FastGreat2nd) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.FastGreat) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.LateGreat3rd) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.LateGreat2nd) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.LateGreat);
			GoodNum = GetJudgeNumOfJudgeType(NoteJudge.ETiming.FastGood) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.LateGood);
			MissNum = GetJudgeNumOfJudgeType(NoteJudge.ETiming.TooFast) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.TooLate);
			uint num6 = CriticalNum + PerfectNum + GreatNum + GoodNum + MissNum;
			if (!UserOption.DispJudge.IsCritical())
			{
				PerfectNum += CriticalNum;
				CriticalNum = 0u;
			}
			AchivementIgnoreBreak = 0m;
			AchivementBreakOnly = 0m;
			TheoryIgnoreBreakAchivement = 0m;
			TheoryBreakAchivement = 0m;
			decimal num7 = 100.0m;
			decimal num8 = 1.0m;
			if (ScoreTotal._allPerfectScore != 0)
			{
				if (ScoreTotal._breakBonusScore == 0)
				{
					AchivementIgnoreBreak = (decimal)num / (decimal)ScoreTotal._allPerfectScore * num7;
					TheoryIgnoreBreakAchivement = (decimal)num3 / (decimal)ScoreTotal._allPerfectScore * num7;
				}
				else
				{
					AchivementIgnoreBreak = (decimal)num / (decimal)ScoreTotal._allPerfectScore * num7;
					AchivementBreakOnly = (decimal)num2 / (decimal)ScoreTotal._breakBonusScore * num8;
					TheoryIgnoreBreakAchivement = (decimal)num3 / (decimal)ScoreTotal._allPerfectScore * num7;
					TheoryBreakAchivement = (decimal)num4 / (decimal)ScoreTotal._breakBonusScore * num8;
				}
			}
			Achivement = AchivementIgnoreBreak + AchivementBreakOnly;
			TotalScore = num + num2;
			TheoryScore = num3 + num4;
			DxScore = num5;
			TheoryDxScore = num6 * 3;
			if (MissNum == 0 && TheoryCombo != 0)
			{
				if (GetAchivement() == 101.0m || (ScoreTotal._breakBonusScore == 0 && GetAchivement() == 100.0m))
				{
					ComboType = PlayComboflagID.AllPerfectPlus;
				}
				else if (TheoryCombo == PerfectNum + CriticalNum)
				{
					ComboType = PlayComboflagID.AllPerfect;
				}
				else if (TheoryCombo == PerfectNum + CriticalNum + GreatNum)
				{
					ComboType = PlayComboflagID.Gold;
				}
				else if (TheoryCombo == PerfectNum + CriticalNum + GreatNum + GoodNum)
				{
					ComboType = PlayComboflagID.Silver;
				}
			}
			if (MissNum != 0)
			{
				NowComboType = PlayComboflagID.None;
			}
			else if (GoodNum != 0)
			{
				NowComboType = PlayComboflagID.Silver;
			}
			else if (GreatNum != 0)
			{
				NowComboType = PlayComboflagID.Gold;
			}
			else if (TotalScore != TheoryScore)
			{
				NowComboType = PlayComboflagID.AllPerfect;
			}
			else
			{
				NowComboType = PlayComboflagID.AllPerfectPlus;
			}
			CourseData courseData = Singleton<CourseManager>.Instance.GetCourseData();
			if (IsCourse && courseData != null)
			{
				_prevCriticalNum = _nowCriticalNum;
				_prevPerfectNum = _nowPerfectNum;
				_prevGreatNum = _nowGreatNum;
				_prevGoodNum = _nowGoodNum;
				_prevMissNum = _nowMissNum;
				_nowCriticalNum = CriticalNum;
				_nowPerfectNum = PerfectNum;
				_nowGreatNum = GreatNum;
				_nowGoodNum = GoodNum;
				_nowMissNum = MissNum;
				uint num9 = 0u;
				uint num10 = 0u;
				uint num11 = 0u;
				uint num12 = 0u;
				if (_nowCriticalNum > _prevCriticalNum)
				{
					_ = _nowCriticalNum;
					_ = _prevCriticalNum;
				}
				if (_nowPerfectNum > _prevPerfectNum)
				{
					num9 = _nowPerfectNum - _prevPerfectNum;
					num9 *= (uint)courseData.perfectDamage;
				}
				if (_nowGreatNum > _prevGreatNum)
				{
					num10 = _nowGreatNum - _prevGreatNum;
					num10 *= (uint)courseData.greatDamage;
				}
				if (_nowGoodNum > _prevGoodNum)
				{
					num11 = _nowGoodNum - _prevGoodNum;
					num11 *= (uint)courseData.goodDamage;
				}
				if (_nowMissNum > _prevMissNum)
				{
					num12 = _nowMissNum - _prevMissNum;
					num12 *= (uint)courseData.missDamage;
				}
				uint num13 = num9 + num10 + num11 + num12;
				if (num13 != 0)
				{
					if (num13 > Life)
					{
						Life = 0u;
					}
					else
					{
						Life -= num13;
					}
					int num14 = 0;
					num14 = ((PlayerIndex % 2 != 0) ? 1 : 0);
					if (!IsLifeZero)
					{
						OptionVolumeID damageSeVolume = Singleton<GamePlayManager>.Instance.GetGameScore(num14).UserOption.DamageSeVolume;
						SoundManager.PlayGameSE(Cue.SE_GAME_DAMAGE_01, num14, damageSeVolume.GetValue());
					}
					if (!IsLifeZero && Life == 0)
					{
						IsLifeZero = true;
					}
				}
			}
			if (IsChallenge || IsLifeTrackSkip || IsKaleidxScope)
			{
				uint num15 = 0u;
				uint num16 = 0u;
				uint num17 = 0u;
				uint num18 = 0u;
				uint num19 = 0u;
				if (!Singleton<KaleidxScopeManager>.Instance.IsChallengeExLife)
				{
					_prevCriticalNum = _nowCriticalNum;
					_prevPerfectNum = _nowPerfectNum;
					_prevGreatNum = _nowGreatNum;
					_prevGoodNum = _nowGoodNum;
					_prevMissNum = _nowMissNum;
					_nowCriticalNum = CriticalNum;
					_nowPerfectNum = PerfectNum;
					_nowGreatNum = GreatNum;
					_nowGoodNum = GoodNum;
					_nowMissNum = MissNum;
					if (_nowCriticalNum > _prevCriticalNum)
					{
						_ = _nowCriticalNum;
						_ = _prevCriticalNum;
					}
					if (_nowPerfectNum > _prevPerfectNum)
					{
						num15 = _nowPerfectNum - _prevPerfectNum;
					}
					if (_nowGreatNum > _prevGreatNum)
					{
						num16 = _nowGreatNum - _prevGreatNum;
					}
					if (_nowGoodNum > _prevGoodNum)
					{
						num17 = _nowGoodNum - _prevGoodNum;
					}
					if (_nowMissNum > _prevMissNum)
					{
						num18 = _nowMissNum - _prevMissNum;
					}
					num19 = (num16 + num17 + num18) * _missPoints;
				}
				else
				{
					_prevCriticalNum = _nowCriticalNum;
					_prevPerfectNum = _nowPerfectNum;
					_prevGreatNum = _nowGreatNum;
					_prevGoodNum = _nowGoodNum;
					_prevMissNum = _nowMissNum;
					_nowCriticalNum = TrueCriticalNum;
					_nowPerfectNum = TruePerfectNum;
					_nowGreatNum = GreatNum;
					_nowGoodNum = GoodNum;
					_nowMissNum = MissNum;
					if (_nowCriticalNum > _prevCriticalNum)
					{
						_ = _nowCriticalNum;
						_ = _prevCriticalNum;
					}
					if (_nowPerfectNum > _prevPerfectNum)
					{
						num15 = _nowPerfectNum - _prevPerfectNum;
					}
					if (_nowGreatNum > _prevGreatNum)
					{
						num16 = _nowGreatNum - _prevGreatNum;
					}
					if (_nowGoodNum > _prevGoodNum)
					{
						num17 = _nowGoodNum - _prevGoodNum;
					}
					if (_nowMissNum > _prevMissNum)
					{
						num18 = _nowMissNum - _prevMissNum;
					}
					KaleidxScopeGateExLifePhaseExData exLifePhase = Singleton<KaleidxScopeManager>.Instance.GetExLifePhase();
					num15 *= (uint)exLifePhase.subLife[0];
					num16 *= (uint)exLifePhase.subLife[1];
					num17 *= (uint)exLifePhase.subLife[2];
					num18 *= (uint)exLifePhase.subLife[3];
					num19 = (num15 + num16 + num17 + num18) * _missPoints;
				}
				if (num19 != 0)
				{
					if (num19 > Life)
					{
						Life = 0u;
					}
					else
					{
						Life -= num19;
					}
					int num20 = 0;
					num20 = ((PlayerIndex % 2 != 0) ? 1 : 0);
					if (!IsLifeZero && !Singleton<GamePlayManager>.Instance._isLoseEventClear)
					{
						OptionVolumeID damageSeVolume2 = Singleton<GamePlayManager>.Instance.GetGameScore(num20).UserOption.DamageSeVolume;
						SoundManager.PlayGameSE(Cue.SE_GAME_DAMAGE_01, num20, damageSeVolume2.GetValue());
					}
					if (!IsLifeZero && Life == 0)
					{
						IsLifeZero = true;
					}
				}
			}
			IsClear = GameManager.GetClearRank(GetAchivement(), utageDoublePlayerScore: false) >= MusicClearrankID.Rank_A;
		}

		public void CalcUpdateUtageSpecial(GameScoreList otherSideScore)
		{
			if (!IsEnable || (Singleton<UserDataManager>.Instance.GetUserData(_monitorIndex).IsHuman() && _monitorIndex >= 2) || otherSideScore == null)
			{
				return;
			}
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 15; j++)
				{
					_resultList[i, j] = 0u;
				}
			}
			uint num = 0u;
			uint num2 = 0u;
			uint num3 = 0u;
			uint num4 = 0u;
			uint num5 = 0u;
			JudgeResultSt[] judgeResultList = _judgeResultList;
			for (int k = 0; k < judgeResultList.Length; k++)
			{
				JudgeResultSt judgeResultSt = judgeResultList[k];
				if (judgeResultSt.Type != NoteScore.EScoreType.End)
				{
					_resultList[(int)judgeResultSt.Type, judgeResultSt.Timing]++;
					num += judgeResultSt.Score;
					num3 += judgeResultSt.TheoryScore;
					num2 += judgeResultSt.ScoreBonus;
					num4 += judgeResultSt.TheoryScoreBonus;
					num5 += judgeResultSt.Deluxe;
				}
			}
			int scoreLength = otherSideScore.GetScoreLength();
			for (int l = 0; l < scoreLength; l++)
			{
				JudgeResultSt scoreAt = otherSideScore.GetScoreAt(l);
				if (scoreAt.Type != NoteScore.EScoreType.End)
				{
					num += scoreAt.Score;
					num3 += scoreAt.TheoryScore;
					num2 += scoreAt.ScoreBonus;
					num4 += scoreAt.TheoryScoreBonus;
					num5 += scoreAt.Deluxe;
				}
			}
			ComboType = PlayComboflagID.None;
			NowComboType = PlayComboflagID.None;
			CriticalNum = GetCriticalNum();
			TrueCriticalNum = CriticalNum;
			PerfectNum = GetPerfectNum();
			TruePerfectNum = PerfectNum;
			GreatNum = GetGreatNum();
			GoodNum = GetGoodNum();
			MissNum = GetMissNum();
			uint num6 = CriticalNum + otherSideScore.GetCriticalNum();
			uint num7 = PerfectNum + otherSideScore.GetPerfectNum();
			uint num8 = GreatNum + otherSideScore.GetGreatNum();
			uint num9 = GoodNum + otherSideScore.GetGoodNum();
			uint num10 = MissNum + otherSideScore.GetMissNum();
			uint num11 = num6 + num7 + num8 + num9 + num10;
			if (!UserOption.DispJudge.IsCritical())
			{
				PerfectNum += CriticalNum;
				CriticalNum = 0u;
				num7 += num6;
				num6 = 0u;
			}
			AchivementIgnoreBreak = 0m;
			AchivementBreakOnly = 0m;
			TheoryIgnoreBreakAchivement = 0m;
			TheoryBreakAchivement = 0m;
			NotesTotal notesTotal = new NotesTotal(ScoreTotal);
			notesTotal += otherSideScore.ScoreTotal;
			TheoryCombo = TheoryChain;
			decimal num12 = 200.0m;
			decimal num13 = 2.0m;
			if (notesTotal._allPerfectScore != 0)
			{
				if (notesTotal._breakBonusScore == 0)
				{
					AchivementIgnoreBreak = (decimal)num / (decimal)notesTotal._allPerfectScore * num12;
					TheoryIgnoreBreakAchivement = (decimal)num3 / (decimal)notesTotal._allPerfectScore * num12;
				}
				else
				{
					AchivementIgnoreBreak = (decimal)num / (decimal)notesTotal._allPerfectScore * num12;
					AchivementBreakOnly = (decimal)num2 / (decimal)notesTotal._breakBonusScore * num13;
					TheoryIgnoreBreakAchivement = (decimal)num3 / (decimal)notesTotal._allPerfectScore * num12;
					TheoryBreakAchivement = (decimal)num4 / (decimal)notesTotal._breakBonusScore * num13;
				}
			}
			Achivement = AchivementIgnoreBreak + AchivementBreakOnly;
			TotalScore = num + num2;
			TheoryScore = num3 + num4;
			DxScore = num5;
			TheoryDxScore = num11 * 3;
			if (MissNum == 0 && TheoryCombo != 0)
			{
				if (GetAchivement() == 202.0m || (notesTotal._breakBonusScore == 0 && GetAchivement() == 200.0m))
				{
					ComboType = PlayComboflagID.AllPerfectPlus;
				}
				else if (TheoryCombo == num7 + num6)
				{
					ComboType = PlayComboflagID.AllPerfect;
				}
				else if (TheoryCombo == num7 + num6 + num8)
				{
					ComboType = PlayComboflagID.Gold;
				}
				else if (TheoryCombo == num7 + num6 + num8 + num9)
				{
					ComboType = PlayComboflagID.Silver;
				}
			}
			if (MissNum != 0)
			{
				NowComboType = PlayComboflagID.None;
			}
			else if (GoodNum != 0)
			{
				NowComboType = PlayComboflagID.Silver;
			}
			else if (GreatNum != 0)
			{
				NowComboType = PlayComboflagID.Gold;
			}
			else if (GoodNum != 0)
			{
				NowComboType = PlayComboflagID.AllPerfect;
			}
			else
			{
				NowComboType = PlayComboflagID.AllPerfectPlus;
			}
			if (IsChallenge || IsLifeTrackSkip || IsKaleidxScope)
			{
				_prevCriticalNum = _nowCriticalNum;
				_prevPerfectNum = _nowPerfectNum;
				_prevGreatNum = _nowGreatNum;
				_prevGoodNum = _nowGoodNum;
				_prevMissNum = _nowMissNum;
				_nowCriticalNum = num6;
				_nowPerfectNum = num7;
				_nowGreatNum = num8;
				_nowGoodNum = num9;
				_nowMissNum = num10;
				uint num14 = 0u;
				uint num15 = 0u;
				uint num16 = 0u;
				if (_nowCriticalNum > _prevCriticalNum)
				{
					_ = _nowCriticalNum;
					_ = _prevCriticalNum;
				}
				if (_nowPerfectNum > _prevPerfectNum)
				{
					_ = _nowPerfectNum;
					_ = _prevPerfectNum;
				}
				if (_nowGreatNum > _prevGreatNum)
				{
					num14 = _nowGreatNum - _prevGreatNum;
				}
				if (_nowGoodNum > _prevGoodNum)
				{
					num15 = _nowGoodNum - _prevGoodNum;
				}
				if (_nowMissNum > _prevMissNum)
				{
					num16 = _nowMissNum - _prevMissNum;
				}
				uint num17 = (num14 + num15 + num16) * _missPoints;
				if (num17 != 0)
				{
					if (num17 > Life)
					{
						Life = 0u;
					}
					else
					{
						Life -= num17;
					}
					int num18 = 0;
					num18 = ((PlayerIndex % 2 != 0) ? 1 : 0);
					if (!IsLifeZero)
					{
						OptionVolumeID damageSeVolume = Singleton<GamePlayManager>.Instance.GetGameScore(num18).UserOption.DamageSeVolume;
						SoundManager.PlayGameSE(Cue.SE_GAME_DAMAGE_01, num18, damageSeVolume.GetValue());
					}
					if (!IsLifeZero && Life == 0)
					{
						IsLifeZero = true;
					}
				}
			}
			IsClear = GameManager.GetClearRank(GetAchivement(), utageDoublePlayerScore: true) >= MusicClearrankID.Rank_A;
		}

		public uint GetCriticalNum()
		{
			return GetJudgeNumOfJudgeType(NoteJudge.ETiming.Critical);
		}

		public uint GetPerfectNum()
		{
			return GetJudgeNumOfJudgeType(NoteJudge.ETiming.FastPerfect2nd) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.FastPerfect) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.LatePerfect) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.LatePerfect2nd);
		}

		public uint GetGreatNum()
		{
			return GetJudgeNumOfJudgeType(NoteJudge.ETiming.FastGreat3rd) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.FastGreat2nd) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.FastGreat) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.LateGreat3rd) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.LateGreat2nd) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.LateGreat);
		}

		public uint GetGoodNum()
		{
			return GetJudgeNumOfJudgeType(NoteJudge.ETiming.FastGood) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.LateGood);
		}

		public uint GetMissNum()
		{
			return GetJudgeNumOfJudgeType(NoteJudge.ETiming.TooFast) + GetJudgeNumOfJudgeType(NoteJudge.ETiming.TooLate);
		}

		public void UpdateAfter()
		{
			if (IsEnable)
			{
				ComboAddThisFrame = 0u;
				ResetCombo = false;
			}
		}

		public uint GetJudgeNum(NoteScore.EScoreType kind, NoteJudge.ETiming timing)
		{
			if (!IsEnable)
			{
				return 0u;
			}
			return _resultList[(int)kind, (int)timing];
		}

		public uint GetJudgeTotalNum(NoteScore.EScoreType kind)
		{
			if (!IsEnable)
			{
				return 0u;
			}
			return _totalJudgeList[(int)kind];
		}

		public uint GetJudgeTotalNumUtageDoublePlayer(NoteScore.EScoreType kind)
		{
			if (!IsEnable)
			{
				return 0u;
			}
			return _totalJudgeListUtageDoublePlayer[(int)kind];
		}

		public uint GetJudgeNum(NoteScore.EScoreType kind, NoteJudge.JudgeBox timing)
		{
			if (!IsEnable)
			{
				return 0u;
			}
			switch (timing)
			{
			case NoteJudge.JudgeBox.Miss:
				return _resultList[(int)kind, 0] + _resultList[(int)kind, 14];
			case NoteJudge.JudgeBox.Good:
				return _resultList[(int)kind, 1] + _resultList[(int)kind, 13];
			case NoteJudge.JudgeBox.Great:
				return _resultList[(int)kind, 2] + _resultList[(int)kind, 3] + _resultList[(int)kind, 4] + _resultList[(int)kind, 10] + _resultList[(int)kind, 11] + _resultList[(int)kind, 12];
			case NoteJudge.JudgeBox.Perfect:
				if (UserOption.DispJudge.IsCritical())
				{
					return _resultList[(int)kind, 5] + _resultList[(int)kind, 6] + _resultList[(int)kind, 8] + _resultList[(int)kind, 9];
				}
				return _resultList[(int)kind, 5] + _resultList[(int)kind, 6] + _resultList[(int)kind, 8] + _resultList[(int)kind, 9] + _resultList[(int)kind, 7];
			case NoteJudge.JudgeBox.Critical:
				if (UserOption.DispJudge.IsCritical())
				{
					return _resultList[(int)kind, 7];
				}
				return 0u;
			default:
				return 0u;
			}
		}

		public uint GetJudgeBreakNum(NoteJudge.JudgeBox timing)
		{
			NoteScore.EScoreType eScoreType = NoteScore.EScoreType.Break;
			if (!IsEnable)
			{
				return 0u;
			}
			return timing switch
			{
				NoteJudge.JudgeBox.Miss => _resultList[(int)eScoreType, 0] + _resultList[(int)eScoreType, 14], 
				NoteJudge.JudgeBox.Good => _resultList[(int)eScoreType, 1] + _resultList[(int)eScoreType, 13], 
				NoteJudge.JudgeBox.Great => _resultList[(int)eScoreType, 2] + _resultList[(int)eScoreType, 3] + _resultList[(int)eScoreType, 4] + _resultList[(int)eScoreType, 10] + _resultList[(int)eScoreType, 11] + _resultList[(int)eScoreType, 12], 
				NoteJudge.JudgeBox.Perfect => _resultList[(int)eScoreType, 5] + _resultList[(int)eScoreType, 6] + _resultList[(int)eScoreType, 8] + _resultList[(int)eScoreType, 9], 
				NoteJudge.JudgeBox.Critical => _resultList[(int)eScoreType, 7], 
				_ => 0u, 
			};
		}

		public void FinishPlay(GameScoreList otherSideScore)
		{
			if (!IsEnable)
			{
				return;
			}
			foreach (NoteData note in NotesManager.Instance(_monitorIndex).getReader().GetNoteList())
			{
				if (!note.isJudged)
				{
					NoteScore.EScoreType kind = GamePlayManager.NoteType2ScoreType(note.type);
					SetResult(note.indexNote, kind, NoteJudge.ETiming.TooLate);
				}
			}
			if (SessionInfo.isUtageCoop && Singleton<UserDataManager>.Instance.IsDoubleUser())
			{
				CalcUpdateUtageSpecial(otherSideScore);
			}
			else
			{
				CalcUpdate();
			}
		}

		public void FinishPlayGhost()
		{
			if (!IsEnable || IsHuman())
			{
				return;
			}
			NotesReader reader = NotesManager.Instance(_monitorIndex).getReader();
			UserGhost myGhost = Singleton<UserDataManager>.Instance.GetUserData(2L).MyGhost;
			foreach (NoteData note in reader.GetNoteList())
			{
				if (!note.isJudged)
				{
					NoteScore.EScoreType kind = GamePlayManager.NoteType2ScoreType(note.type);
					SetResult(note.indexNote, kind, (NoteJudge.ETiming)myGhost.GetResultIndexTo(note.indexNote));
				}
			}
			CalcUpdate();
			if (Singleton<GamePlayManager>.Instance.IsQuickRetry())
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry && GameManager.SelectGhostID[i] != GhostManager.GhostTarget.End)
				{
					UserGhost ghostToEnum = Singleton<GhostManager>.Instance.GetGhostToEnum(GameManager.SelectGhostID[i]);
					if (ghostToEnum != null)
					{
						ghostToEnum.Achievement = GameManager.ConvAchiveDecimalToInt(Achivement);
						break;
					}
				}
			}
		}

		public bool IsAllJudged()
		{
			if (!IsEnable)
			{
				return true;
			}
			int num = 0;
			JudgeResultSt[] judgeResultList = _judgeResultList;
			for (int i = 0; i < judgeResultList.Length; i++)
			{
				if (judgeResultList[i].Judged)
				{
					num++;
				}
			}
			return num == _judgeResultList.Length;
		}

		public bool SetChain(uint value)
		{
			Chain = value;
			if (MaxChain < Chain)
			{
				MaxChain = Chain;
			}
			return true;
		}

		public bool SetComboForce(uint value)
		{
			Combo = value;
			if (MaxCombo < Combo)
			{
				MaxCombo = Combo;
			}
			return true;
		}

		public bool SetLife(uint value)
		{
			Life = value;
			return true;
		}

		public bool SetStartLife(uint value)
		{
			StartLife = value;
			if (StartLife == 0)
			{
				IsLifeZero = true;
			}
			return true;
		}

		public void SetPlayAfterRate(int musicRate, int danRate, UdemaeID dan, int classValue)
		{
			MusicRate = (uint)musicRate;
			DanRate = (uint)danRate;
			Dan = dan;
			ClassValue = (uint)classValue;
			if (MaxDan < Dan)
			{
				MaxDan = Dan;
			}
		}

		public void AddRival(int rivalID, string name, int difficulty)
		{
			Rival.Add(new RivalData(rivalID, name, difficulty));
		}

		public void SetTrackSkip()
		{
			IsTrackSkip = true;
		}

		public bool GetTrackSkip()
		{
			return IsTrackSkip;
		}

		public void OverridePartyScore(int achieve, int rank, int chain, int maxChain, int comboType, int nowComboType, bool trackSkip)
		{
			Achivement = GameManager.ConvAchiveIntToDecimal(achieve);
			VsRank = (uint)rank;
			Chain = (uint)chain;
			MaxChain = (uint)maxChain;
			ComboType = (PlayComboflagID)comboType;
			NowComboType = (PlayComboflagID)nowComboType;
			IsTrackSkip = trackSkip;
		}

		public void DebugSetData(int playerIndex, int trackIndex, DebugGameScoreList scoreList, bool isParty)
		{
			Initialize(playerIndex, isParty);
			DebugGameScoreListData debugGameScoreListData = scoreList.GameScoreData[trackIndex];
			PerfectNum = debugGameScoreListData.Perfect;
			GreatNum = debugGameScoreListData.Great;
			GoodNum = debugGameScoreListData.Good;
			MissNum = debugGameScoreListData.Miss;
			Late = debugGameScoreListData.Late;
			Fast = debugGameScoreListData.Fast;
			Combo = debugGameScoreListData.Combo;
			DxScore = debugGameScoreListData.DxScore;
			MaxCombo = debugGameScoreListData.Combo;
			MaxChain = debugGameScoreListData.Chain;
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(playerIndex);
			UserOption = new UserOption(userData.Option);
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 15; j++)
				{
					_resultList[i, j] = 0u;
				}
			}
		}
	}
}
