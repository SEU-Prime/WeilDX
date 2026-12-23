namespace Monitor.LoginBonus
{
	public class CommonValue
	{
		public float start;

		public float current;

		public float end;

		public float diff;

		public CommonValue()
		{
			start = 0f;
			current = 0f;
			end = 0f;
			diff = 0f;
		}

		public bool UpdateValue()
		{
			bool result = false;
			if (diff == 0f)
			{
				return true;
			}
			current += diff;
			if (diff > 0f && current >= end)
			{
				current = end;
				result = true;
			}
			else if (diff < 0f && current <= end)
			{
				current = end;
				result = true;
			}
			return result;
		}
	}
}
