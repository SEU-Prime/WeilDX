using System;

namespace Net.VO.Mai2
{
	[Serializable]
	public struct UserMissionData
	{
		public int type;

		public int difficulty;

		public int targetGenreId;

		public int targetGenreTableId;

		public int conditionGenreId;

		public int conditionGenreTableId;

		public bool clearFlag;
	}
}
