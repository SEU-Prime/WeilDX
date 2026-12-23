using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class DelayLog
	{
		public int dlRequests;

		public int dlSize;

		public int dlRetry;

		public int loginMsec;

		public int saveMsec;

		public int reductionMusic;

		public int reductionItem;

		public RequestAPI[] request = new RequestAPI[26];

		public DelayLog()
		{
			Clear();
		}

		public void Clear()
		{
			dlRequests = 0;
			dlSize = 0;
			dlRetry = 0;
			loginMsec = 0;
			saveMsec = 0;
			reductionMusic = 0;
			reductionItem = 0;
			for (int i = 0; i < 26; i++)
			{
				request[i].Clear();
			}
		}
	}
}
