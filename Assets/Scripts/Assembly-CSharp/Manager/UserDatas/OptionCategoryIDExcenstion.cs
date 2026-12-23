using DB;

namespace Manager.UserDatas
{
	internal static class OptionCategoryIDExcenstion
	{
		public static int GetCategoryMax(this OptionCategoryID category)
		{
			return category switch
			{
				OptionCategoryID.SpeedSetting => 3, 
				OptionCategoryID.DesignSetting => 5, 
				OptionCategoryID.GameSetting => 7, 
				OptionCategoryID.JudgeSetting => 9, 
				OptionCategoryID.SoundSetting => 14, 
				_ => 0, 
			};
		}
	}
}
