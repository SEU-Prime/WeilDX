using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Monitor.UnlockMusic;
using UnityEngine;

namespace Process
{
	public class UnlockMusicProcess : ProcessBase
	{
		private enum UnlockMusicState : byte
		{
			Wait,
			GotoEnd,
			Disp,
			Released
		}

		private UnlockMusicMonitor[] _monitors;

		private UnlockMusicState _state;

		private List<UnlockMusicMonitor.InfoParam>[] infoList = new List<UnlockMusicMonitor.InfoParam>[2];

		public UnlockMusicProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnRelease()
		{
			if (_monitors == null)
			{
				return;
			}
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i] != null)
				{
					Object.Destroy(_monitors[i].gameObject);
				}
			}
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/UnlockMusic/UnlockMusicProcess");
			_monitors = new UnlockMusicMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<UnlockMusicMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<UnlockMusicMonitor>()
			};
			bool flag = false;
			int num = 0;
			for (int i = 0; i < Singleton<GamePlayManager>.Instance.GetScoreListCount(); i++)
			{
				GameScoreList[] gameScoresAllMember = Singleton<GamePlayManager>.Instance.GetGameScoresAllMember(i);
				if (!IsAnyLegend(gameScoresAllMember))
				{
					continue;
				}
				for (int j = 0; j < 4; j++)
				{
					if (gameScoresAllMember[j].IsEnable && gameScoresAllMember[j].IsHuman())
					{
						MusicData music = Singleton<DataManager>.Instance.GetMusic(gameScoresAllMember[j].SessionInfo.musicId);
						if (music.lockType == MusicLockType.Transmission)
						{
							flag = true;
							num = music.name.id;
							break;
						}
					}
				}
				if (flag)
				{
					break;
				}
			}
			bool flag2 = false;
			List<int> list = new List<int>();
			for (int k = 0; k < Singleton<GamePlayManager>.Instance.GetScoreListCount(); k++)
			{
				GameScoreList[] gameScoresAllMember2 = Singleton<GamePlayManager>.Instance.GetGameScoresAllMember(k);
				for (int l = 0; l < 4; l++)
				{
					if (gameScoresAllMember2[l].IsEnable && gameScoresAllMember2[l].IsHuman())
					{
						MusicData music2 = Singleton<DataManager>.Instance.GetMusic(gameScoresAllMember2[l].SessionInfo.musicId);
						if (music2.lockType == MusicLockType.NextGenTrans)
						{
							flag2 = true;
							list.Add(music2.name.id);
							break;
						}
					}
				}
			}
			UnlockMusicMonitor.InfoParam item = default(UnlockMusicMonitor.InfoParam);
			UnlockMusicMonitor.InfoParam item2 = default(UnlockMusicMonitor.InfoParam);
			UnlockMusicMonitor.InfoParam item3 = default(UnlockMusicMonitor.InfoParam);
			for (int m = 0; m < _monitors.Length; m++)
			{
				_monitors[m].Initialize(m, active: true);
				_monitors[m].SetAssetManager(container.assetManager);
				infoList[m] = new List<UnlockMusicMonitor.InfoParam>();
				infoList[m].Clear();
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(m);
				if (!userData.IsEntry)
				{
					continue;
				}
				if (flag && !userData.IsUnlockMusic(UserData.MusicUnlock.Base, num))
				{
					item.musicID = num;
					item.infoKind = UnlockMusicMonitor.InfoKind.Transmission;
					infoList[m].Add(item);
					userData.AddUnlockMusic(UserData.MusicUnlock.Base, num);
					userData.Activity.TransmissionMusicGet(num);
				}
				if (flag2 && GameManager.IsNormalMode && !GameManager.IsEventMode)
				{
					for (int n = 0; n < list.Count; n++)
					{
						if (!userData.IsUnlockMusic(UserData.MusicUnlock.Base, list[n]))
						{
							item2.musicID = list[n];
							item2.infoKind = UnlockMusicMonitor.InfoKind.Transmission;
							infoList[m].Add(item2);
							userData.AddUnlockMusic(UserData.MusicUnlock.Base, list[n]);
							userData.Activity.TransmissionMusicGet(list[n]);
						}
					}
				}
				foreach (int unlockMusic in Singleton<ScoreRankingManager>.Instance.GetUnlockMusicList(m))
				{
					if (!userData.IsUnlockMusic(UserData.MusicUnlock.Base, unlockMusic))
					{
						item3.musicID = unlockMusic;
						item3.infoKind = UnlockMusicMonitor.InfoKind.ScoreRanking;
						infoList[m].Add(item3);
						userData.AddUnlockMusic(UserData.MusicUnlock.Base, unlockMusic);
					}
				}
				_monitors[m].SetInfoList(infoList[m]);
			}
			if (infoList[0].Count == 0 && infoList[1].Count == 0)
			{
				_state = UnlockMusicState.GotoEnd;
			}
			else
			{
				container.processManager.NotificationFadeIn();
			}
		}

		public override void OnUpdate()
		{
			base.OnUpdate();
			switch (_state)
			{
			case UnlockMusicState.GotoEnd:
				_state = UnlockMusicState.Released;
				container.processManager.AddProcess(new GetPresentProcess(container, GetPresentProcess.GetPresentType.ALL), 50);
				container.processManager.ReleaseProcess(this);
				break;
			case UnlockMusicState.Wait:
				_state = UnlockMusicState.Disp;
				break;
			case UnlockMusicState.Disp:
				if (_monitors[0].IsState(UnlockMusicMonitor.DispState.End) && _monitors[1].IsState(UnlockMusicMonitor.DispState.End))
				{
					_state = UnlockMusicState.Released;
					container.processManager.AddProcess(new FadeProcess(container, this, new GetPresentProcess(container, GetPresentProcess.GetPresentType.ALL)), 50);
				}
				break;
			}
			UnlockMusicMonitor[] monitors = _monitors;
			for (int i = 0; i < monitors.Length; i++)
			{
				monitors[i].ViewUpdate();
			}
		}

		protected override void UpdateInput(int monitorId)
		{
		}

		public override void OnLateUpdate()
		{
		}

		public bool IsAnyLegend(GameScoreList[] list)
		{
			for (int i = 0; i < _monitors.Length; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				if (userData != null && userData.Detail.BanState != 0)
				{
					return false;
				}
			}
			for (int j = 0; j < _monitors.Length; j++)
			{
				GameScoreList gameScoreList = list[j];
				if (gameScoreList != null && gameScoreList.IsEnable && gameScoreList.IsHuman() && !gameScoreList.IsTrial() && UdemaeID.Class_LEGEND == gameScoreList.MaxDan)
				{
					return true;
				}
			}
			return false;
		}
	}
}
