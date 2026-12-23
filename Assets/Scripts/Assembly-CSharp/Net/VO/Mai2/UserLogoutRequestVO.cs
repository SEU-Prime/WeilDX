using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserLogoutRequestVO : VOSerializer
	{
		public ulong userId;

		public string accessCode;

		public int regionId;

		public int placeId;

		public string clientId;

		public long loginDateTime;

		public int type;

		public string token;
	}
}
