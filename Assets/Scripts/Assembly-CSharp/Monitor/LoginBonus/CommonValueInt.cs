namespace Monitor.LoginBonus
{
	public class CommonValueInt
	{
		public int start;

		public int current;

		public int end;

		public int diff;

		public CommonValueInt()
		{
			start = 0;
			current = 0;
			end = 0;
			diff = 0;
		}

		public bool UpdateValue()
		{
			bool result = false;
			if (diff == 0)
			{
				return true;
			}
			current += diff;
			if (diff > 0 && current >= end)
			{
				current = end;
				result = true;
			}
			else if (diff < 0 && current <= end)
			{
				current = end;
				result = true;
			}
			return result;
		}
	}
}
