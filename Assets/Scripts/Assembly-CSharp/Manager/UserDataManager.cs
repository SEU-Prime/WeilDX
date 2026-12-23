using System.Collections.Generic;
using System.Linq;
using DB;
using Datas.DebugData;
using MAI2.Util;
using Manager.MaiStudio;
using Manager.UserDatas;
using Util;

namespace Manager
{
	public class UserDataManager : Singleton<UserDataManager>
	{
		private readonly UserData[] _userData = new UserData[4];

		public UserData GetUserData(long index)
		{
			if (index >= _userData.Length)
			{
				return null;
			}
			return _userData[index];
		}

		public UserData GetUserDataByID(ulong userId)
		{
			for (int i = 0; i < _userData.Length; i++)
			{
				if (userId == _userData[i].Detail.UserID)
				{
					return _userData[i];
				}
			}
			return null;
		}

		public void SetPartyUserData(int index, long userId, string userName)
		{
			index = 2 + index;
			if (index < _userData.Length)
			{
				_userData[index].Detail.UserID = (ulong)userId;
				_userData[index].Detail.UserName = userName;
			}
		}

		public void SetGuestContentBit(long index)
		{
			if (index < 4)
			{
				for (int i = 0; i < 31; i++)
				{
					_userData[index].Detail.ContentBit.SetFlag((ContentBitID)i, ((ContentBitID)i).IsGuestIgnore());
				}
			}
		}

		public void SetDefault(long index)
		{
			if (index >= 4)
			{
				return;
			}
			UserDetail detail = GetUserData(index).Detail;
			detail.EquipIconID = 1;
			detail.EquipTitleID = 1;
			detail.EquipPlateID = 1;
			detail.EquipPartnerID = 1;
			detail.EquipFrameID = 1;
			detail.ViewIconID = 1;
			detail.ViewTitleID = 1;
			detail.ViewPlateID = 1;
			detail.ViewFrameID = 1;
			detail.SelectMapID = 1;
			UserExtend extend = GetUserData(index).Extend;
			extend.ExtendContendBit.SetFlag(ExtendContentBitID.PhotoAgree, flag: true);
			extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCodeRead, flag: false);
			extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCharaSelect, flag: false);
			extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoIconPhotoShoot, flag: true);
			foreach (KeyValuePair<int, IconData> item in from x in Singleton<DataManager>.Instance.GetIcons()
				where x.Value.isDefault
				select x)
			{
				GetUserData(index).AddCollections(UserData.Collection.Icon, item.Value.GetID());
			}
			foreach (KeyValuePair<int, PlateData> item2 in from x in Singleton<DataManager>.Instance.GetPlates()
				where x.Value.isDefault
				select x)
			{
				GetUserData(index).AddCollections(UserData.Collection.Plate, item2.Value.GetID());
			}
			foreach (KeyValuePair<int, TitleData> item3 in from x in Singleton<DataManager>.Instance.GetTitles()
				where x.Value.isDefault
				select x)
			{
				GetUserData(index).AddCollections(UserData.Collection.Title, item3.Value.GetID());
			}
			foreach (KeyValuePair<int, PartnerData> item4 in from x in Singleton<DataManager>.Instance.GetPartners()
				where x.Value.isDefault
				select x)
			{
				GetUserData(index).AddCollections(UserData.Collection.Partner, item4.Value.GetID());
			}
			foreach (KeyValuePair<int, FrameData> item5 in from x in Singleton<DataManager>.Instance.GetFrames()
				where x.Value.isDefault
				select x)
			{
				GetUserData(index).AddCollections(UserData.Collection.Frame, item5.Value.GetID());
			}
			UserData.UserIDType userType = GetUserData(index).UserType;
			if (userType == UserData.UserIDType.New)
			{
				extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCodeRead, flag: false);
				extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCharaSelect, flag: true);
			}
		}

		public void Reformat_For_SPLASH(long index)
		{
			UserOption option = GetUserData(index).Option;
			OptionVolumeID @default = option.DamageSeVolume.GetDefault();
			option.DamageSeVolume = @default;
		}

		public void Reformat_For_SPLASH_PLUS(long index)
		{
			UserOption option = GetUserData(index).Option;
			OptionDisprateID @default = option.DispRate.GetDefault();
			option.DispRate = @default;
		}

		public void Reformat_For_UNIVERSE(long index)
		{
		}

		public void Reformat_For_UNIVERSE_PLUS(long index)
		{
		}

		public void Reformat_For_FESTiVAL(long index)
		{
			UserOption option = GetUserData(index).Option;
			OptionVolumeAnswerSoundID @default = option.AnsVolume.GetDefault();
			option.AnsVolume = @default;
			OptionBreakseID default2 = option.BreakSe.GetDefault();
			option.BreakSe = default2;
			OptionSlideseID default3 = option.SlideSe.GetDefault();
			option.SlideSe = default3;
			OptionTapSuccessSeID default4 = option.TapSe.GetDefault();
			option.TapSe = default4;
		}

		public void Reformat_For_DX2023(long index)
		{
			UserOption option = GetUserData(index).Option;
			option.InitGame();
			option.InitJudge();
			option.InitDesign();
			option.InitSound();
			option.InitOther();
		}

		public void Reformat_For_DX2024(long index)
		{
			Reformat_For_FESTiVAL_PLUS(index);
			Reformat_For_BUDDiES(index);
		}

		public void Reformat_For_DX2025(long index)
		{
			Reformat_For_BUDDiES_PLUS(index);
			Reformat_For_PRiSM(index);
		}

		public void Reformat_For_DX2026(long index)
		{
			Reformat_For_PRiSM_PLUS(index);
		}

		public void Reformat_For_DX2027(long index)
		{
			Reformat_For_CiRCLE(index);
		}

		public void Reformat_For_FESTiVAL_PLUS(long index)
		{
			UserOption option = GetUserData(index).Option;
			OptionCenterdisplayID @default = option.DispCenter.GetDefault();
			option.DispCenter = @default;
			OptionOutframedisplayID default2 = option.OutFrameType.GetDefault();
			option.OutFrameType = default2;
			OptionVolumeID default3 = option.TouchVolume.GetDefault();
			option.TouchVolume = default3;
		}

		public void Reformat_For_BUDDiES(long index)
		{
			UserOption option = GetUserData(index).Option;
			OptionNotespeedID @default = option.NoteSpeed.GetDefault();
			option.NoteSpeed = @default;
			OptionTouchspeedID default2 = option.TouchSpeed.GetDefault();
			option.TouchSpeed = default2;
		}

		public void Reformat_For_BUDDiES_PLUS(long index)
		{
			GetUserData(index).Extend.ExtendContendBit.SetFlag(ExtendContentBitID.GotoCodeRead, flag: false);
		}

		public void Reformat_For_PRiSM(long index)
		{
			UserData userData = GetUserData(index);
			userData.Extend.SortCategorySetting = SortTabID.Genre;
			userData.Extend.SortMusicSetting = SortMusicID.ID;
			foreach (KeyValuePair<int, MusicData> music in Singleton<DataManager>.Instance.GetMusics())
			{
				if (music.Value.utagePlayStyle == UtagePlayStyle.DoublePlayerScore && music.Key >= 100000)
				{
					userData.ScoreDic[0].TryGetValue(music.Key, out var value);
					if (value != null && value.achivement >= 2020000 && value.combo == PlayComboflagID.AllPerfect)
					{
						value.combo = PlayComboflagID.AllPerfectPlus;
					}
				}
			}
		}

		public void Reformat_For_PRiSM_PLUS(long index)
		{
			UserData userData = GetUserData(index);
			UserOption option = userData.Option;
			OptionMoviebrightnessID @default = option.Brightness.GetDefault();
			option.Brightness = @default;
			OptionTrackskipID default2 = option.TrackSkip.GetDefault();
			option.TrackSkip = default2;
			OptionDispjudgeID default3 = option.DispJudge.GetDefault();
			option.DispJudge = default3;
			foreach (KeyValuePair<int, MusicData> music in Singleton<DataManager>.Instance.GetMusics())
			{
				if (music.Value.utagePlayStyle != UtagePlayStyle.DoublePlayerScore || music.Key < 100000)
				{
					continue;
				}
				userData.ScoreDic[0].TryGetValue(music.Key, out var value);
				if (value == null)
				{
					continue;
				}
				switch (value.combo)
				{
				case PlayComboflagID.AllPerfect:
					if (value.achivement >= 2020000)
					{
						value.combo = PlayComboflagID.AllPerfectPlus;
					}
					break;
				case PlayComboflagID.AllPerfectPlus:
					if (value.achivement < 2020000)
					{
						value.combo = PlayComboflagID.AllPerfect;
					}
					break;
				}
			}
		}

		public void Reformat_For_CiRCLE(long index)
		{
			UserData userData = GetUserData(index);
			MusicData music = Singleton<DataManager>.Instance.GetMusic(11879);
			if (music == null)
			{
				return;
			}
			int iD = music.GetID();
			for (int i = 0; i < 6; i++)
			{
				userData.ScoreDic[i].TryGetValue(iD, out var value);
				if (value != null)
				{
					value = new UserScore(iD);
					userData.ScoreDic[i][iD] = value;
				}
			}
		}

		public UserDataManager()
		{
			for (int i = 0; i < 4; i++)
			{
				_userData[i] = new UserData();
			}
		}

		public void SetDebugUserData(long index, DebugUserData data)
		{
			if (index < _userData.Length)
			{
				_userData[index] = data.GetUserData();
				Singleton<MapMaster>.Instance.SetDebugData((int)index, data.mapList);
			}
		}

		public bool IsPlayCountEnouth(int count)
		{
			for (int i = 0; i < 2; i++)
			{
				if (!IsPlayCountEnouth(i, count))
				{
					return false;
				}
			}
			return true;
		}

		public bool IsPlayCountEnouth(int index, int count)
		{
			if (GetUserData(index).IsEntry && GetUserData(index).Detail.PlayCount < count)
			{
				return false;
			}
			return true;
		}

		public bool IsSingleUser()
		{
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				if (GetUserData(i).IsEntry)
				{
					num++;
				}
			}
			return num == 1;
		}

		public bool IsDoubleUser()
		{
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				if (GetUserData(i).IsEntry)
				{
					num++;
				}
			}
			return num == 2;
		}

		public bool IsDoubleAimeUser()
		{
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				UserData userData = GetUserData(i);
				if (userData.IsEntry && userData.UserType >= UserData.UserIDType.New && userData.UserType <= UserData.UserIDType.Exist)
				{
					num++;
				}
			}
			return num == 2;
		}

		public bool IsBuddyMissionActive()
		{
			int num = 0;
			for (int i = 0; i < 4; i++)
			{
				UserData userData = GetUserData(i);
				if (userData.IsEntry && userData.UserType >= UserData.UserIDType.Guest && userData.UserType <= UserData.UserIDType.Exist)
				{
					num++;
				}
			}
			return num >= 2;
		}

		public bool IsSkipAddFriendProcess()
		{
			for (int i = 0; i < 2; i++)
			{
				if (GetUserData(i).Detail.FriendRegistSkip == 1)
				{
					return true;
				}
			}
			return false;
		}
	}
}
