namespace Manager
{
	public class SpecialEffectData : TimingBase
	{
		public bool Played;

		public int effectID;

		public SpecialEffectData()
		{
			init();
		}

		public new void init()
		{
			base.init();
			effectID = 0;
		}
	}
}
