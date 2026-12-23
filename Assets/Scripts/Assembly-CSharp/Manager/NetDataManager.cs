using System;
using System.Text.RegularExpressions;
using AMDaemon;
using MAI2.Util;
using Net.VO.Mai2;

namespace Manager
{
	public class NetDataManager : Singleton<NetDataManager>
	{
		private readonly NetUserData[] _netUserData;

		private readonly UserLoginResponseVO[] _loginVOs;

		public NetDataManager()
		{
			_netUserData = new NetUserData[2]
			{
				new NetUserData(),
				new NetUserData()
			};
			_loginVOs = new UserLoginResponseVO[2];
		}

		public void Initialize()
		{
			NetUserData[] netUserData = _netUserData;
			for (int i = 0; i < netUserData.Length; i++)
			{
				netUserData[i].Clear();
			}
			for (int j = 0; j < _loginVOs.Length; j++)
			{
				_loginVOs[j] = null;
			}
		}

		public NetUserData GetNetUserData(int index)
		{
			if (index < 0 || index >= _netUserData.Length)
			{
				return null;
			}
			return _netUserData[index];
		}

		public UserCourse[] GetUserCourses(int index)
		{
			return ((UserCourse[])GetNetUserData(index)?.CourseList.Clone()) ?? Array.Empty<UserCourse>();
		}

		public UserCharge[] GetUserCharges(int index)
		{
			return ((UserCharge[])GetNetUserData(index)?.ChargeList.Clone()) ?? Array.Empty<UserCharge>();
		}

		public UserMap[] GetUserMaps(int index)
		{
			return ((UserMap[])GetNetUserData(index)?.MapList.Clone()) ?? Array.Empty<UserMap>();
		}

		public Net.VO.Mai2.UserLoginBonus[] GetUserLoginBonuses(int index)
		{
			return ((Net.VO.Mai2.UserLoginBonus[])GetNetUserData(index)?.LoginBonusList.Clone()) ?? Array.Empty<Net.VO.Mai2.UserLoginBonus>();
		}

		public UserCharacter[] GetUserCharacters(int index)
		{
			return ((UserCharacter[])GetNetUserData(index)?.CharacterList.Clone()) ?? Array.Empty<UserCharacter>();
		}

		public UserGhost[] GetUserGhosts(int index)
		{
			return ((UserGhost[])GetNetUserData(index)?.GhostList.Clone()) ?? Array.Empty<UserGhost>();
		}

		public UserRating GetUserRating(int index)
		{
			return GetNetUserData(index)?.Rating.Clone() ?? default(UserRating);
		}

		public UserActivity GetUserActivity(int index)
		{
			return GetNetUserData(index)?.Activity.Clone() ?? default(UserActivity);
		}

		public UserRegion[] GetUserRegions(int index)
		{
			return ((UserRegion[])GetNetUserData(index)?.RegionList.Clone()) ?? Array.Empty<UserRegion>();
		}

		public UserRecommendRateMusic[] GetUserRateMusic(int index)
		{
			return ((UserRecommendRateMusic[])GetNetUserData(index)?.RateMusicList.Clone()) ?? Array.Empty<UserRecommendRateMusic>();
		}

		public UserFavoriteItem[] GetUserFavoriteMusic(int index)
		{
			return ((UserFavoriteItem[])GetNetUserData(index)?.FavoriteItemLists[(FavoriteItemKind)0].Clone()) ?? Array.Empty<UserFavoriteItem>();
		}

		public int[] GetUserSelectionMusic(int index)
		{
			return ((int[])GetNetUserData(index)?.SelectionMusicList.Clone()) ?? Array.Empty<int>();
		}

		public UserScoreRanking[] GetUserScoreRankings(int index)
		{
			return ((UserScoreRanking[])GetNetUserData(index)?.ScoreRanking.Clone()) ?? Array.Empty<UserScoreRanking>();
		}

		public UserFriendSeasonRanking[] GetUserFriendSeasonRankings(int index)
		{
			return ((UserFriendSeasonRanking[])GetNetUserData(index)?.FriendSeasonRankingList.Clone()) ?? Array.Empty<UserFriendSeasonRanking>();
		}

		public void SetLoginVO(int index, UserLoginResponseVO vo)
		{
			_loginVOs[index] = (UserLoginResponseVO)vo.Clone();
		}

		public UserLoginResponseVO GetLoginVO(int index)
		{
			return _loginVOs[index];
		}

		public ulong GetGuestLogId(int index)
		{
			ulong result = 0uL;
			string text = (index + 1).ToString("0");
			string s = Regex.Replace(AMDaemon.System.KeychipId.ShortValue, "[^0-9]", "");
			int result2 = 0;
			int.TryParse(s, out result2);
			string text2 = (result2 % 100000000).ToString("00000000");
			string text3 = Singleton<GamePlayManager>.Instance.GetGameScore(index, 0).UnixTime.ToString("0000000000");
			ulong.TryParse(text + text2 + text3, out result);
			return result;
		}
	}
}
