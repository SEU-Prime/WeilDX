using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public class UserLogoutResponseVO : VOSerializer
	{
		public int returnCode;

		public string token;
	}
}
