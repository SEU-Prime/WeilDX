// Read-only subset of the supplied LuoMi170 ReplayStorage. No writer, retention or recovery.
using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Collections.Generic;
namespace Manager.Replay
{
	internal static class ReplayStorage
	{
		internal const int FileMagic = 0x52504d4c;
		internal const int FormatVersion = 15;
		private const int LegacyFormatVersion = 7;
		private const int PreviousFormatVersion = 8;
		private const int PlayerChartFormatVersion = 9;
		private const int HudSnapshotFormatVersion = 10;
		private const int TouchPresentationFormatVersion = 11;
		private const int SlideStateFormatVersion = 12;
		private const int HoldStateFormatVersion = 13;
		private const int JacketPathFormatVersion = 14;
		private const int TouchGrowFormatVersion = 15;
		private const int BlockMagic = 0x4250524c;
		private const int FooterMagic = 0x4650524c;
		private const int MaximumBlockBytes = 64 * 1024 * 1024;
		private const string Extension = ".luomireplay";
		private static readonly uint[] CrcTable = BuildCrcTable();
		public static bool TryRead(string path, out ReplayDocument document)
		{
			document = null;
			try
			{
				using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				using (BinaryReader reader = new BinaryReader(stream, Encoding.UTF8))
				{
					if (reader.ReadInt32() != FileMagic) return false;
					int version = reader.ReadInt32();
					if (!IsSupportedVersion(version)) return false;
					ReplayDocument loaded = new ReplayDocument { Metadata = ReadMetadata(reader, version) };
					long totalBytes = 0;
                    bool hasFooter = false;
					while (stream.Position < stream.Length)
					{
						long recordStart = stream.Position;
						if (stream.Length - stream.Position < 4) break;
						int magic = reader.ReadInt32();
						if (magic == FooterMagic)
						{
						if (stream.Length - stream.Position < 9) break;
						loaded.Metadata.IsComplete = reader.ReadBoolean();
						loaded.DurationMicroseconds = reader.ReadInt64();
						hasFooter = true;
						break;
						}
						if (magic != BlockMagic || stream.Length - stream.Position < 28) break;
						long start = reader.ReadInt64();
						long end = reader.ReadInt64();
						int rawLength = reader.ReadInt32();
						int compressedLength = reader.ReadInt32();
						uint crc = reader.ReadUInt32();
						if (rawLength < 0 || rawLength > MaximumBlockBytes || compressedLength < 0 || compressedLength > stream.Length - stream.Position) break;
						totalBytes += rawLength;
                        if (compressedLength > MaximumBlockBytes || totalBytes > 128L * 1024 * 1024) return false;
                        byte[] compressed = reader.ReadBytes(compressedLength);
						if (compressed.Length != compressedLength) break;
						byte[] raw = Decompress(compressed, rawLength);
						if (Crc32(raw) != crc) break;
						ReplayChunk chunk = ReadChunk(raw, version);
						chunk.StartMicroseconds = start;
						chunk.EndMicroseconds = end;
						loaded.Chunks.Add(chunk);
						loaded.DurationMicroseconds = Math.Max(loaded.DurationMicroseconds, end);
						if (stream.Position <= recordStart) break;
					}
					loaded.IsRecovered = !hasFooter || !loaded.Metadata.IsComplete;
					document = loaded;
					return loaded.Chunks.Count > 0;
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogWarning("Replay could not be read: " + exception.Message);
			}
			return false;
		}

		private static ReplayMetadata ReadMetadata(BinaryReader reader, int version)
		{
			ReplayMetadata metadata = new ReplayMetadata
			{
				Id = ReadString(reader), Title = ReadString(reader), Artist = ReadString(reader),
				RecordedUtc = ReadString(reader), AudioPath = ReadString(reader), ChartIdentity = ReadString(reader),
				PlayerOne = ReadString(reader), PlayerTwo = ReadString(reader), MusicId = reader.ReadInt32(),
				CueId = reader.ReadInt32(), MusicStartChartMsec = reader.ReadInt32(), Difficulty = reader.ReadInt32(), ScreenWidth = reader.ReadInt32(),
				ScreenHeight = reader.ReadInt32(), PlayerCount = reader.ReadInt32(), IsAutoPlay = reader.ReadBoolean(),
				IsCustomChart = reader.ReadBoolean(), IsComplete = reader.ReadBoolean(),
				NoteSpeed = reader.ReadInt32(), TouchSpeed = reader.ReadInt32(), SlideSpeed = reader.ReadInt32(),
				NoteSize = reader.ReadInt32(), TouchSize = reader.ReadInt32(), SlideSize = reader.ReadInt32(),
				MirrorMode = reader.ReadInt32(), AdjustTiming = reader.ReadInt32(), JudgeTiming = reader.ReadInt32(),
				OutlineDesign = reader.ReadInt32(), TapDesign = reader.ReadInt32(), HoldDesign = reader.ReadInt32(), SlideDesign = reader.ReadInt32(), StarDesign = reader.ReadInt32(),
				DispJudge = reader.ReadInt32(), DispJudgePosition = reader.ReadInt32(), DispTouchJudgePosition = reader.ReadInt32(), BackgroundBrightness = reader.ReadInt32(),
				TrollRandomNoteSize = reader.ReadBoolean(), NoteScale = reader.ReadSingle(), HasCustomLayout = reader.ReadBoolean(),
				PlayerOptions = new ReplayOptionSnapshot[] { ReadOption(reader), ReadOption(reader) }
			};
			if (version >= PlayerChartFormatVersion)
			{
				metadata.PlayerCharts = new ReplayPlayerChartSnapshot[2];
				for (int i = 0; i < 2; i++)
					metadata.PlayerCharts[i] = new ReplayPlayerChartSnapshot
					{
						IsEntry = reader.ReadBoolean(),
						MusicId = reader.ReadInt32(),
						Difficulty = reader.ReadInt32(),
						ChartIdentity = ReadString(reader),
						MaxNotes = version >= HudSnapshotFormatVersion ? reader.ReadInt32() : 0,
						BestAchievement = version >= HudSnapshotFormatVersion ? reader.ReadInt32() : 0,
						IsUtageCoop = version >= HudSnapshotFormatVersion && reader.ReadBoolean()
					};
			}
			else
			{
				// Versions 7/8 stored one selected chart and inferred entry from a
				// contiguous count. Keep those files readable, while new recordings
				// preserve each physical player's chart and entry flag explicitly.
				metadata.PlayerCharts = new ReplayPlayerChartSnapshot[2];
				for (int i = 0; i < 2; i++)
					metadata.PlayerCharts[i] = new ReplayPlayerChartSnapshot
					{
						IsEntry = i < Math.Max(1, Math.Min(2, metadata.PlayerCount)),
						MusicId = metadata.MusicId,
						Difficulty = metadata.Difficulty,
						ChartIdentity = metadata.ChartIdentity
					};
			}
			if (version >= TouchPresentationFormatVersion)
			{
				metadata.HasTouchPresentation = reader.ReadBoolean();
				metadata.HideTouchCircle = reader.ReadBoolean();
				metadata.TouchGlowRim = reader.ReadBoolean();
				metadata.TouchCenterCross = reader.ReadBoolean();
			}
			if (version >= JacketPathFormatVersion)
			{
				metadata.JacketFile = ReadString(reader);
				metadata.ThumbnailFile = ReadString(reader);
			}
			return metadata;
		}

		private static bool IsSupportedVersion(int version)
		{
			return version == LegacyFormatVersion || version == PreviousFormatVersion || version == PlayerChartFormatVersion ||
				version == HudSnapshotFormatVersion || version == TouchPresentationFormatVersion || version == SlideStateFormatVersion ||
				version == HoldStateFormatVersion || version == FormatVersion;
		}

		private static ReplayOptionSnapshot ReadOption(BinaryReader reader)
		{
			return new ReplayOptionSnapshot
			{
				NoteSpeed = reader.ReadInt32(), TouchSpeed = reader.ReadInt32(), SlideSpeed = reader.ReadInt32(),
				NoteSize = reader.ReadInt32(), TouchSize = reader.ReadInt32(), SlideSize = reader.ReadInt32(),
				MirrorMode = reader.ReadInt32(), AdjustTiming = reader.ReadInt32(), JudgeTiming = reader.ReadInt32(),
				OutlineDesign = reader.ReadInt32(), TapDesign = reader.ReadInt32(), HoldDesign = reader.ReadInt32(), SlideDesign = reader.ReadInt32(), StarDesign = reader.ReadInt32(),
				DispJudge = reader.ReadInt32(), DispJudgePosition = reader.ReadInt32(), DispTouchJudgePosition = reader.ReadInt32(), BackgroundBrightness = reader.ReadInt32(),
				DispCenter = reader.ReadInt32(), OutFrameType = reader.ReadInt32(), DispChain = reader.ReadInt32(), DispRate = reader.ReadInt32(),
				BarDisp = reader.ReadInt32(), TouchEffect = reader.ReadInt32(), StarRotate = reader.ReadInt32()
			};
		}

		private static ReplayChunk ReadChunk(byte[] raw, int version)
		{
			ReplayChunk chunk = new ReplayChunk();
			using (MemoryStream stream = new MemoryStream(raw, false))
		using (BinaryReader reader = new BinaryReader(stream, Encoding.UTF8))
		{
				int frameCount = ReadCount(reader, 60000);
				for (int i = 0; i < frameCount; i++) chunk.Frames.Add(ReadFrame(reader, version));
				int noteVisualCount = ReadCount(reader, 1000000);
				for (int i = 0; i < noteVisualCount; i++) chunk.NoteVisuals.Add(ReadNoteVisual(reader));
				int effectCount = ReadCount(reader, 1000000);
				for (int i = 0; i < effectCount; i++) chunk.Effects.Add(ReadEffect(reader));
				int checkpointCount = ReadCount(reader, 1200);
				for (int i = 0; i < checkpointCount; i++) chunk.Checkpoints.Add(ReadCheckpoint(reader, version));
				if (stream.Position != stream.Length) throw new InvalidDataException("Replay block has trailing bytes.");
			}
			return chunk;
		}

		private static ReplayFrame ReadFrame(BinaryReader reader, int version)
		{
			long timeMicroseconds = reader.ReadInt64();
			double chartTimeMsec = reader.ReadDouble();
			float musicPositionMsec = reader.ReadSingle();
			bool musicStarted = version >= PreviousFormatVersion ? reader.ReadBoolean() : true;
			ReplayFrame frame = new ReplayFrame
			{
				TimeMicroseconds = timeMicroseconds, ChartTimeMsec = chartTimeMsec, MusicPositionMsec = musicPositionMsec, MusicStarted = musicStarted, DeltaSeconds = reader.ReadSingle(),
				PanelDownPlayerOne = reader.ReadUInt64(), PanelDownPlayerTwo = reader.ReadUInt64(),
				PanelHeldPlayerOne = reader.ReadUInt64(), PanelHeldPlayerTwo = reader.ReadUInt64(),
				PanelUsedPlayerOne = reader.ReadUInt64(), PanelUsedPlayerTwo = reader.ReadUInt64(),
				ButtonDownPlayerOne = reader.ReadByte(), ButtonDownPlayerTwo = reader.ReadByte(),
				ButtonHeldPlayerOne = reader.ReadByte(), ButtonHeldPlayerTwo = reader.ReadByte(),
				Players = new ReplayPlayerState[2]
			};
			for (int i = 0; i < 2; i++) frame.Players[i] = ReadPlayer(reader, version);
			int count = ReadCount(reader, 256);
			frame.Touches = new ReplayTouchState[count];
			for (int i = 0; i < count; i++) frame.Touches[i] = ReadTouch(reader, version);
			count = ReadCount(reader, 4096);
			frame.Judgements = new ReplayJudgement[count];
			for (int i = 0; i < count; i++) frame.Judgements[i] = ReadJudgement(reader);
			count = ReadCount(reader, 1024);
			frame.AudioEvents = new ReplayAudioEvent[count];
			for (int i = 0; i < count; i++) frame.AudioEvents[i] = ReadAudioEvent(reader);
			count = ReadCount(reader, 4096);
			frame.NoteVisuals = new ReplayNoteVisual[count];
			for (int i = 0; i < count; i++) frame.NoteVisuals[i] = ReadNoteVisual(reader);
			count = ReadCount(reader, 4096);
			frame.Effects = new ReplayEffectEvent[count];
			for (int i = 0; i < count; i++) frame.Effects[i] = ReadEffect(reader);
			count = ReadCount(reader, 16);
			frame.SurfaceLayout = new ReplaySurfacePlacement[count];
			for (int i = 0; i < count; i++) frame.SurfaceLayout[i] = ReadLayout(reader);
			if (version >= SlideStateFormatVersion)
			{
				count = ReadCount(reader, 4096);
				frame.SlideStates = new ReplaySlideState[count];
				for (int i = 0; i < count; i++) frame.SlideStates[i] = ReadSlideState(reader);
			}
			if (version >= HoldStateFormatVersion)
			{
				count = ReadCount(reader, 4096);
				frame.HoldStates = new ReplayHoldState[count];
				for (int i = 0; i < count; i++) frame.HoldStates[i] = ReadHoldState(reader);
			}
			return frame;
		}

		private static ReplayCheckpoint ReadCheckpoint(BinaryReader reader, int version)
		{
			ReplayCheckpoint checkpoint = new ReplayCheckpoint
			{
				TimeMicroseconds = reader.ReadInt64(), FrameIndex = reader.ReadInt32(), JudgementIndex = reader.ReadInt32(),
				Players = new ReplayPlayerState[2]
			};
			for (int i = 0; i < 2; i++) checkpoint.Players[i] = ReadPlayer(reader, version);
			int count = ReadCount(reader, 256);
			checkpoint.Touches = new ReplayTouchState[count];
			for (int i = 0; i < count; i++) checkpoint.Touches[i] = ReadTouch(reader, version);
			count = ReadCount(reader, 1000000);
			checkpoint.NoteVisuals = new ReplayNoteVisual[count];
			for (int i = 0; i < count; i++) checkpoint.NoteVisuals[i] = ReadNoteVisual(reader);
			count = ReadCount(reader, 1000000);
			checkpoint.Judgements = new ReplayJudgement[count];
			for (int i = 0; i < count; i++) checkpoint.Judgements[i] = ReadJudgement(reader);
			count = ReadCount(reader, 4096);
			checkpoint.ActiveEffects = new ReplayEffectEvent[count];
			for (int i = 0; i < count; i++) checkpoint.ActiveEffects[i] = ReadEffect(reader);
			return checkpoint;
		}

		private static ReplayPlayerState ReadPlayer(BinaryReader reader, int version)
		{
			ReplayPlayerState value = new ReplayPlayerState
			{
				TotalScore = reader.ReadUInt32(), DxScore = reader.ReadUInt32(), TheoryScore = reader.ReadUInt32(),
				Combo = reader.ReadUInt32(), MaxCombo = reader.ReadUInt32(), Chain = reader.ReadUInt32(), MaxChain = reader.ReadUInt32(),
				Critical = reader.ReadUInt32(), Perfect = reader.ReadUInt32(), Great = reader.ReadUInt32(), Good = reader.ReadUInt32(), Miss = reader.ReadUInt32(),
				Fast = reader.ReadUInt32(), Late = reader.ReadUInt32(), Life = reader.ReadUInt32(), ComboType = reader.ReadInt32(), NowComboType = reader.ReadInt32(),
				Achievement = reader.ReadDecimal(), IsEnabled = reader.ReadBoolean()
			};
			if (version >= HudSnapshotFormatVersion)
			{
				value.TheoryDxScore = reader.ReadUInt32();
				value.AchievementMinus1 = reader.ReadDecimal();
				value.AchievementMinus2 = reader.ReadDecimal();
				value.TheoryAchievementDiff = reader.ReadDecimal();
			}
			return value;
		}

		private static ReplayTouchState ReadTouch(BinaryReader reader, int version)
		{
			ReplayTouchState value = new ReplayTouchState
			{
				FingerId = reader.ReadInt32(), RawX = reader.ReadSingle(), RawY = reader.ReadSingle(), PreviousRawX = reader.ReadSingle(), PreviousRawY = reader.ReadSingle(),
				LogicalX = reader.ReadSingle(), LogicalY = reader.ReadSingle(), Radius = reader.ReadSingle(), VisualRadius = reader.ReadSingle(), PreviousVisualRadius = reader.ReadSingle(),
				PreviousX = reader.ReadSingle(), PreviousY = reader.ReadSingle(), PreviousRadius = reader.ReadSingle()
			};
			if (version >= TouchGrowFormatVersion)
			{
				value.RawPositionOnOverlay = reader.ReadBoolean();
				value.PreviousRawPositionOnOverlay = reader.ReadBoolean();
				value.HasPreviousPosition = reader.ReadBoolean();
				value.IsNewPress = reader.ReadBoolean();
				value.IsReleased = reader.ReadBoolean();
				value.Alpha = reader.ReadSingle();
			}
			else
			{
				// Detach/recovery transitions belonged to the removed anchored follow
				// scheme; old files still store the eight floats before the flags.
				for (int i = 0; i < 8; i++) reader.ReadSingle();
				value.RawPositionOnOverlay = reader.ReadBoolean();
				value.PreviousRawPositionOnOverlay = reader.ReadBoolean();
				value.HasPreviousPosition = reader.ReadBoolean();
				value.IsNewPress = reader.ReadBoolean();
				value.IsReleased = reader.ReadBoolean();
				reader.ReadBoolean();
				reader.ReadBoolean();
				value.Alpha = reader.ReadSingle();
			}
			return value;
		}

		private static ReplayJudgement ReadJudgement(BinaryReader reader)
		{
			return new ReplayJudgement { TimeMicroseconds = reader.ReadInt64(), Player = reader.ReadInt32(), NoteIndex = reader.ReadInt32(), ScoreType = reader.ReadInt32(), Timing = reader.ReadInt32(), ChartTimeMsec = reader.ReadDouble() };
		}

		private static ReplayAudioEvent ReadAudioEvent(BinaryReader reader)
		{
			return new ReplayAudioEvent { TimeMicroseconds = reader.ReadInt64(), AcbId = reader.ReadInt32(), PlayerId = reader.ReadInt32(), Target = reader.ReadInt32(),
				CueId = reader.ReadInt32(), Volume = reader.ReadSingle(), IsLoop = reader.ReadBoolean(), IsStart = reader.ReadBoolean(), StartTimeMsec = reader.ReadInt32() };
		}

		private static ReplayNoteVisual ReadNoteVisual(BinaryReader reader)
		{
			return new ReplayNoteVisual { TimeMicroseconds = reader.ReadInt64(), Player = reader.ReadInt32(), NoteIndex = reader.ReadInt32(), NoteKind = reader.ReadInt32(), RandomScale = reader.ReadSingle() };
		}

		private static ReplayEffectEvent ReadEffect(BinaryReader reader)
		{
			return new ReplayEffectEvent { TimeMicroseconds = reader.ReadInt64(), Player = reader.ReadInt32(), EffectId = reader.ReadInt32(), IsActive = reader.ReadBoolean(), Parameter0 = reader.ReadSingle(), Parameter1 = reader.ReadSingle(), Parameter2 = reader.ReadSingle(), Variant = reader.ReadInt32(), PositionX = reader.ReadSingle(), PositionY = reader.ReadSingle(), PositionZ = reader.ReadSingle() };
		}

		private static ReplaySurfacePlacement ReadLayout(BinaryReader reader)
		{
			return new ReplaySurfacePlacement { CenterX = reader.ReadSingle(), CenterY = reader.ReadSingle(), Width = reader.ReadSingle(), Height = reader.ReadSingle(), Rotation = reader.ReadSingle(), Visible = reader.ReadBoolean() };
		}

		private static ReplayHoldState ReadHoldState(BinaryReader reader)
		{
			ReplayHoldState state = new ReplayHoldState { Player = reader.ReadInt32(), NoteIndex = reader.ReadInt32() };
			byte flags = reader.ReadByte();
			state.HeadJudged = (flags & 1) != 0;
			state.HasBodyState = (flags & 2) != 0;
			state.Held = (flags & 4) != 0;
			return state;
		}

		private static ReplaySlideState ReadSlideState(BinaryReader reader)
		{
			return new ReplaySlideState
			{
				Player = reader.ReadInt32(), NoteIndex = reader.ReadInt32(),
				HitIndex0 = reader.ReadInt32(), HitIndex1 = reader.ReadInt32(), HitIndex2 = reader.ReadInt32(),
				HitSubIndex0 = reader.ReadInt32(), HitSubIndex1 = reader.ReadInt32(), HitSubIndex2 = reader.ReadInt32(),
				HitInMask = reader.ReadByte()
			};
		}

		private static int ReadCount(BinaryReader reader, int max)
		{
			int value = reader.ReadInt32();
			if (value < 0 || value > max) throw new InvalidDataException("Replay count is outside the supported range.");
			return value;
		}

		private static string ReadString(BinaryReader reader)
		{
			int length = reader.ReadInt32();
			if (length < 0 || length > 16384) throw new InvalidDataException("Replay metadata string is too long.");
			byte[] bytes = reader.ReadBytes(length);
			if (bytes.Length != length) throw new EndOfStreamException();
			return Encoding.UTF8.GetString(bytes);
		}

		private static byte[] Decompress(byte[] compressed, int expectedLength)
		{
			using (MemoryStream input = new MemoryStream(compressed, false))
			using (DeflateStream decompressor = new DeflateStream(input, CompressionMode.Decompress))
			using (MemoryStream output = new MemoryStream(expectedLength))
			{
				byte[] buffer = new byte[8192];
				int read;
				while ((read = decompressor.Read(buffer, 0, buffer.Length)) > 0)
				{
					if (output.Length + read > expectedLength) throw new InvalidDataException("Replay block expands beyond its declared size.");
					output.Write(buffer, 0, read);
				}
				if (output.Length != expectedLength) throw new InvalidDataException("Replay block length does not match its header.");
				return output.ToArray();
			}
		}

		private static uint Crc32(byte[] bytes)
		{
			uint crc = 0xffffffffu;
			for (int i = 0; i < bytes.Length; i++) crc = CrcTable[(crc ^ bytes[i]) & 0xff] ^ (crc >> 8);
			return ~crc;
		}

		private static uint[] BuildCrcTable()
		{
			uint[] table = new uint[256];
			for (uint i = 0; i < table.Length; i++)
			{
				uint value = i;
				for (int bit = 0; bit < 8; bit++) value = (value & 1) != 0 ? 0xedb88320u ^ (value >> 1) : value >> 1;
				table[i] = value;
			}
			return table;
		}
	}
}
