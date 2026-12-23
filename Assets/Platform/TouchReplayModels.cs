using System;
using System.Collections.Generic;

namespace Manager.Replay
{
	[Serializable]
	internal sealed class ReplayMetadata
	{
		public string Id;
		public string Title;
		public string Artist;
		public string RecordedUtc;
		public string AudioPath;
		public string ChartIdentity;
		public string JacketFile;
		public string ThumbnailFile;
		public string PlayerOne;
		public string PlayerTwo;
		public int MusicId;
		public int CueId;
		public int MusicStartChartMsec;
		public int Difficulty;
		public int ScreenWidth;
		public int ScreenHeight;
		public int PlayerCount;
		public bool IsAutoPlay;
		public bool IsCustomChart;
		public bool IsComplete;
		public ReplayPlayerChartSnapshot[] PlayerCharts = new ReplayPlayerChartSnapshot[2];
		public int NoteSpeed;
		public int TouchSpeed;
		public int SlideSpeed;
		public int NoteSize;
		public int TouchSize;
		public int SlideSize;
		public int MirrorMode;
		public int AdjustTiming;
		public int JudgeTiming;
		public int OutlineDesign;
		public int TapDesign;
		public int HoldDesign;
		public int SlideDesign;
		public int StarDesign;
		public int DispJudge;
		public int DispJudgePosition;
		public int DispTouchJudgePosition;
		public int BackgroundBrightness;
		public bool TrollRandomNoteSize;
		public float NoteScale;
		public bool HasCustomLayout;
		public bool HasTouchPresentation;
		public bool HideTouchCircle;
		public bool TouchGlowRim;
		public bool TouchCenterCross;
		public ReplayOptionSnapshot[] PlayerOptions = new ReplayOptionSnapshot[2];
	}

	[Serializable]
	internal struct ReplayPlayerChartSnapshot
	{
		public bool IsEntry;
		public int MusicId;
		public int Difficulty;
		public string ChartIdentity;
		public int MaxNotes;
		public int BestAchievement;
		public bool IsUtageCoop;
	}

	[Serializable]
	internal struct ReplayOptionSnapshot
	{
		public int NoteSpeed, TouchSpeed, SlideSpeed, NoteSize, TouchSize, SlideSize;
		public int MirrorMode, AdjustTiming, JudgeTiming, OutlineDesign, TapDesign, HoldDesign, SlideDesign, StarDesign;
		public int DispJudge, DispJudgePosition, DispTouchJudgePosition, BackgroundBrightness;
		public int DispCenter, OutFrameType, DispChain, DispRate, BarDisp, TouchEffect, StarRotate;
	}

	[Serializable]
	internal struct ReplayPlayerState
	{
		public uint TotalScore;
		public uint DxScore;
		public uint TheoryDxScore;
		public uint TheoryScore;
		public uint Combo;
		public uint MaxCombo;
		public uint Chain;
		public uint MaxChain;
		public uint Critical;
		public uint Perfect;
		public uint Great;
		public uint Good;
		public uint Miss;
		public uint Fast;
		public uint Late;
		public uint Life;
		public int ComboType;
		public int NowComboType;
		public decimal Achievement;
		public decimal AchievementMinus1;
		public decimal AchievementMinus2;
		public decimal TheoryAchievementDiff;
		public bool IsEnabled;
	}

	[Serializable]
	internal struct ReplayTouchState
	{
		public int FingerId;
		public float RawX;
		public float RawY;
		public float PreviousRawX;
		public float PreviousRawY;
		public float LogicalX;
		public float LogicalY;
		public float Radius;
		public float VisualRadius;
		public float PreviousVisualRadius;
		public float PreviousX;
		public float PreviousY;
		public float PreviousRadius;
		public bool RawPositionOnOverlay;
		public bool PreviousRawPositionOnOverlay;
		public bool HasPreviousPosition;
		public bool IsNewPress;
		public bool IsReleased;
		public float Alpha;
	}

	[Serializable]
	internal struct ReplayJudgement
	{
		public long TimeMicroseconds;
		public int Player;
		public int NoteIndex;
		public int ScoreType;
		public int Timing;
		public double ChartTimeMsec;
	}

	[Serializable]
	internal struct ReplayAudioEvent
	{
		public long TimeMicroseconds;
		public int AcbId;
		public int PlayerId;
		public int Target;
		public int CueId;
		public float Volume;
		public bool IsLoop;
		public bool IsStart;
		public int StartTimeMsec;
	}

	[Serializable]
	internal struct ReplayNoteVisual
	{
		public long TimeMicroseconds;
		public int Player;
		public int NoteIndex;
		public int NoteKind;
		public float RandomScale;
	}

	[Serializable]
	internal struct ReplaySlideState
	{
		public int Player;
		public int NoteIndex;
		public int HitIndex0;
		public int HitIndex1;
		public int HitIndex2;
		public int HitSubIndex0;
		public int HitSubIndex1;
		public int HitSubIndex2;
		public byte HitInMask;
	}

	[Serializable]
	internal struct ReplayHoldState
	{
		public int Player;
		public int NoteIndex;
		public bool HeadJudged;
		public bool HasBodyState;
		public bool Held;
	}

	[Serializable]
	internal struct ReplayEffectEvent
	{
		public long TimeMicroseconds;
		public int Player;
		public int EffectId;
		public bool IsActive;
		public float Parameter0;
		public float Parameter1;
		public float Parameter2;
		public int Variant;
		public float PositionX;
		public float PositionY;
		public float PositionZ;
	}

	[Serializable]
	internal struct ReplaySurfacePlacement
	{
		public float CenterX;
		public float CenterY;
		public float Width;
		public float Height;
		public float Rotation;
		public bool Visible;
	}

	[Serializable]
	internal sealed class ReplayFrame
	{
		public long TimeMicroseconds;
		public double ChartTimeMsec;
		public float MusicPositionMsec;
		public bool MusicStarted;
		public float DeltaSeconds;
		public ulong PanelDownPlayerOne;
		public ulong PanelDownPlayerTwo;
		public ulong PanelHeldPlayerOne;
		public ulong PanelHeldPlayerTwo;
		public ulong PanelUsedPlayerOne;
		public ulong PanelUsedPlayerTwo;
		public byte ButtonDownPlayerOne;
		public byte ButtonDownPlayerTwo;
		public byte ButtonHeldPlayerOne;
		public byte ButtonHeldPlayerTwo;
		public ReplayPlayerState[] Players = new ReplayPlayerState[2];
		public ReplayTouchState[] Touches = Array.Empty<ReplayTouchState>();
		public ReplayJudgement[] Judgements = Array.Empty<ReplayJudgement>();
		public ReplayAudioEvent[] AudioEvents = Array.Empty<ReplayAudioEvent>();
		public ReplayNoteVisual[] NoteVisuals = Array.Empty<ReplayNoteVisual>();
		public ReplayEffectEvent[] Effects = Array.Empty<ReplayEffectEvent>();
		public ReplaySurfacePlacement[] SurfaceLayout = Array.Empty<ReplaySurfacePlacement>();
		public ReplaySlideState[] SlideStates = Array.Empty<ReplaySlideState>();
		public ReplayHoldState[] HoldStates = Array.Empty<ReplayHoldState>();
	}

	[Serializable]
	internal sealed class ReplayCheckpoint
	{
		public long TimeMicroseconds;
		public int FrameIndex;
		public int JudgementIndex;
		public ReplayPlayerState[] Players;
		public ReplayTouchState[] Touches;
		public ReplayNoteVisual[] NoteVisuals;
		public ReplayJudgement[] Judgements;
		public ReplayEffectEvent[] ActiveEffects;
	}

	[Serializable]
	internal sealed class ReplayChunk
	{
		public long StartMicroseconds;
		public long EndMicroseconds;
		public List<ReplayFrame> Frames = new List<ReplayFrame>(96);
		public List<ReplayJudgement> Judgements = new List<ReplayJudgement>(8);
		public List<ReplayAudioEvent> AudioEvents = new List<ReplayAudioEvent>(8);
		public List<ReplayNoteVisual> NoteVisuals = new List<ReplayNoteVisual>(8);
		public List<ReplayEffectEvent> Effects = new List<ReplayEffectEvent>(4);
		public List<ReplayCheckpoint> Checkpoints = new List<ReplayCheckpoint>(1);
}

	[Serializable]
	internal sealed class ReplayDocument
	{
		public ReplayMetadata Metadata;
		public readonly List<ReplayChunk> Chunks = new List<ReplayChunk>();
		public bool IsRecovered;
		public long DurationMicroseconds;

		public ReplayFrame GetFrameAt(long timeMicroseconds)
		{
			ReplayFrame best = null;
			for (int c = 0; c < Chunks.Count; c++)
			{
				List<ReplayFrame> frames = Chunks[c].Frames;
				int low = 0;
				int high = frames.Count - 1;
				while (low <= high)
				{
					int middle = low + ((high - low) >> 1);
					if (frames[middle].TimeMicroseconds <= timeMicroseconds)
					{
						best = frames[middle];
						low = middle + 1;
					}
					else high = middle - 1;
				}
				if (frames.Count > 0 && frames[0].TimeMicroseconds > timeMicroseconds) break;
			}
			return best;
		}

		public ReplayCheckpoint GetCheckpointAt(long timeMicroseconds)
		{
			ReplayCheckpoint best = null;
			for (int c = 0; c < Chunks.Count; c++)
			{
				List<ReplayCheckpoint> checkpoints = Chunks[c].Checkpoints;
				for (int i = 0; i < checkpoints.Count; i++)
				{
					if (checkpoints[i].TimeMicroseconds > timeMicroseconds) return best;
					best = checkpoints[i];
				}
			}
			return best;
		}

	}
}
