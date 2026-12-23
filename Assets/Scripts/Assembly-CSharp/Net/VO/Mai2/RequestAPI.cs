using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct RequestAPI
	{
		public int count;

		public int size;

		public int msec;

		public int retry;

		public void Clear()
		{
			count = 0;
			size = 0;
			msec = 0;
			retry = 0;
		}
	}
}
