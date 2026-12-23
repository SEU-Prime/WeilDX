public class MessageGamePlayData
{
	public uint Score { get; private set; }

	public uint Rank { get; private set; }

	public uint Sync { get; private set; }

	public int Diff { get; private set; }

	public bool UtageDoublePlayerScore { get; private set; }

	public MessageGamePlayData(uint score, uint rank, uint sync, int diff, bool utageDoublePlayerScore)
	{
		SetData(score, rank, sync, diff, utageDoublePlayerScore);
	}

	public void SetData(uint score, uint rank, uint sync, int diff, bool utageDoublePlayerScore)
	{
		Score = score;
		Rank = rank;
		Sync = sync;
		Diff = diff;
		UtageDoublePlayerScore = utageDoublePlayerScore;
	}

	public void SetData(MessageGamePlayData data)
	{
		Score = data.Score;
		Rank = data.Rank;
		Sync = data.Sync;
		Diff = data.Diff;
		UtageDoublePlayerScore = data.UtageDoublePlayerScore;
	}

	public static bool operator ==(MessageGamePlayData a, MessageGamePlayData b)
	{
		if (a.Score == b.Score && a.Rank == b.Rank && a.Sync == b.Sync)
		{
			return a.Diff == b.Diff;
		}
		return false;
	}

	public static bool operator !=(MessageGamePlayData a, MessageGamePlayData b)
	{
		if (a.Score == b.Score && a.Rank == b.Rank && a.Sync == b.Sync)
		{
			return a.Diff != b.Diff;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
