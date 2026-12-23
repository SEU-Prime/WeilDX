using DB;

public class PlayResultParam
{
	private bool IsClearChallengeMusic;

	private bool IsPlayBonusMusic;

	private bool IsTrialPlayBonus;

	private bool IsMultiPlayBonus;

	private PlaySyncflagID SyncflagID = PlaySyncflagID.Invalid;

	private PlayComboflagID ComboflagID = PlayComboflagID.Invalid;

	public bool GetIsClearChallengeMusic()
	{
		return IsClearChallengeMusic;
	}

	public void SetIsClearChallengeMusic(bool isClear)
	{
		IsClearChallengeMusic = isClear;
	}

	public void SetIsPlayBonusMusic(bool isPlayBonusMusic)
	{
		IsPlayBonusMusic = isPlayBonusMusic;
	}

	public bool GetIsPlayBonusMusic()
	{
		return IsPlayBonusMusic;
	}

	public void SetIsTrialPlayBonus(bool isTrialPlayBonus)
	{
		IsTrialPlayBonus = isTrialPlayBonus;
	}

	public bool GetIsTrialPlayBonus()
	{
		return IsTrialPlayBonus;
	}

	public void SetIsMultiPlayBonus(bool isMultiPlayBonus)
	{
		IsMultiPlayBonus = isMultiPlayBonus;
	}

	public bool GetIsMultiPlayBonus()
	{
		return IsMultiPlayBonus;
	}

	public PlaySyncflagID GetSyncflagID()
	{
		return SyncflagID;
	}

	public void SetSyncflagID(PlaySyncflagID sync)
	{
		if (sync == PlaySyncflagID.SyncPlay)
		{
			if (SyncflagID == PlaySyncflagID.None)
			{
				SyncflagID = sync;
			}
		}
		else if (SyncflagID == PlaySyncflagID.SyncPlay)
		{
			if (sync != 0)
			{
				SyncflagID = sync;
			}
		}
		else if (SyncflagID < sync)
		{
			SyncflagID = sync;
		}
	}

	public PlayComboflagID GetComboflagID()
	{
		return ComboflagID;
	}

	public void SetPlayComboflagID(PlayComboflagID combo)
	{
		if (ComboflagID < combo)
		{
			ComboflagID = combo;
		}
	}

	public void Clear()
	{
		IsClearChallengeMusic = false;
		IsPlayBonusMusic = false;
		IsTrialPlayBonus = false;
		IsMultiPlayBonus = false;
		SyncflagID = PlaySyncflagID.Invalid;
		ComboflagID = PlayComboflagID.Invalid;
	}
}
