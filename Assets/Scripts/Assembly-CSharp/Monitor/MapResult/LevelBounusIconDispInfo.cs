namespace Monitor.MapResult
{
	public class LevelBounusIconDispInfo
	{
		public enum BonusKind
		{
			BonusKindTrack,
			BonusKindPassGrade,
			BonusKindTicketGrade,
			BonusKindMax
		}

		public int ID;

		public BonusKind bonusKind;

		public uint point;

		public uint total;

		public LevelBounusIconDispInfo()
		{
			ID = 0;
			bonusKind = BonusKind.BonusKindTrack;
			point = 0u;
			total = 0u;
		}
	}
}
