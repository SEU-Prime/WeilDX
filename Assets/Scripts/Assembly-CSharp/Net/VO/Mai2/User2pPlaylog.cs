using System;
using System.Collections.Generic;

namespace Net.VO.Mai2
{
	[Serializable]
	public class User2pPlaylog
	{
		public ulong userId1;

		public ulong userId2;

		public string userName1;

		public string userName2;

		public int regionId;

		public int placeId;

		public List<User2pPlaylogDetail> user2pPlaylogDetailList;
	}
}
