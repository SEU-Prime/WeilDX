using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using DB;
using IO;
using MAI2.Util;
using MAI2System;
using Mai2.Voice_000001;
using Manager;
using Manager.UserDatas;
using Net.VO.Mai2;
using UnityEngine;

namespace Monitor.MusicSelectInfo
{
	public class MusicSelectInfoMonitor : MonitorBase
	{
		public enum InfoStatus
		{
			None,
			Disp,
			Finish,
			Max
		}

		public struct WindowDataSt
		{
			public WindowMessageID windowId;

			public Cue cue;
		}

		private InfoStatus _entryStatus;

		[SerializeField]
		private MusicSelectInfoButtonController _buttonController;

		private List<WindowDataSt> infoList = new List<WindowDataSt>();

		private Stopwatch timer = new Stopwatch();

		public bool TimeUp()
		{
			return timer.ElapsedMilliseconds > 10000;
		}

		public bool IsFinish()
		{
			return _entryStatus == InfoStatus.Finish;
		}

		public void SetStatus(InfoStatus stat)
		{
			_entryStatus = stat;
		}

		public WindowDataSt GetNowMessageId()
		{
			return infoList[0];
		}

		public override void Initialize(int monIndex, bool active)
		{
			base.Initialize(monIndex, active);
			if (IsActive())
			{
				MechaManager.LedIf[monIndex].ButtonLedReset();
			}
			if (!active)
			{
				Main.gameObject.SetActive(value: false);
				Sub.gameObject.SetActive(value: false);
				SetStatus(InfoStatus.Finish);
				return;
			}
			_buttonController.Initialize(monIndex);
			_buttonController.SetVisibleImmediate(false, 3);
			infoList.Clear();
			if (!GameManager.IsCourseMode && !GameManager.IsKaleidxScopeMode)
			{
				if (!GameManager.IsEventMode && 1 == GameManager.MusicTrackNumber)
				{
					Manager.UserDatas.UserDetail detail = Singleton<UserDataManager>.Instance.GetUserData(monIndex).Detail;
					switch (detail.PlayCount)
					{
					case 0:
						infoList.Add(new WindowDataSt
						{
							windowId = WindowMessageID.MusicSelectFirst,
							cue = Cue.VO_000077
						});
						infoList.Add(new WindowDataSt
						{
							windowId = WindowMessageID.PlayReadyFirst,
							cue = Cue.VO_000205
						});
						break;
					case 1:
						infoList.Add(new WindowDataSt
						{
							windowId = WindowMessageID.DxStandardFirst,
							cue = Cue.VO_000183
						});
						break;
					case 10:
						infoList.Add(new WindowDataSt
						{
							windowId = WindowMessageID.OtomodachiFirst,
							cue = Cue.VO_000228
						});
						break;
					}
					int playCount = detail.PlayCount;
					int[] userSelectionMusic = Singleton<NetDataManager>.Instance.GetUserSelectionMusic(monIndex);
					if (!detail.ContentBit.IsFlagOn(ContentBitID.FirstSelectionMusic) && playCount >= 10 && userSelectionMusic.Length != 0)
					{
						infoList.Add(new WindowDataSt
						{
							windowId = WindowMessageID.SelectionMusicFirst,
							cue = Cue.VO_000228
						});
						detail.ContentBit.SetFlag(ContentBitID.FirstSelectionMusic, flag: true);
					}
					uint rating = detail.Rating;
					Net.VO.Mai2.UserRecommendRateMusic[] userRateMusic = Singleton<NetDataManager>.Instance.GetUserRateMusic(monIndex);
					if (!detail.ContentBit.IsFlagOn(ContentBitID.FirstRateMusic) && rating >= 4000 && userRateMusic.Length != 0)
					{
						infoList.Add(new WindowDataSt
						{
							windowId = WindowMessageID.RateMusicFirst,
							cue = Cue.VO_000228
						});
						detail.ContentBit.SetFlag(ContentBitID.FirstRateMusic, flag: true);
					}
					if (!detail.ContentBit.IsFlagOn(ContentBitID.FirstRateCategory) && GameManager.IsCardOpenRating[monIndex])
					{
						infoList.Add(new WindowDataSt
						{
							windowId = WindowMessageID.RateCategoryFirst,
							cue = Cue.VO_000228
						});
						detail.ContentBit.SetFlag(ContentBitID.FirstRateCategory, flag: true);
					}
					if (GameManager.IsFreedomMode)
					{
						infoList.Add(new WindowDataSt
						{
							windowId = WindowMessageID.FreedomFirst,
							cue = Cue.VO_000228
						});
					}
					FriendSeasonRankingManager.EventData eventData = Singleton<FriendSeasonRankingManager>.Instance.GetOpenSeasonEventData();
					if (eventData != null)
					{
						int ghostServerDataNum = Singleton<GhostManager>.Instance.GetGhostServerDataNum();
						UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monIndex);
						IEnumerable<Manager.UserDatas.UserFriendSeasonRanking> source = from t in userData.FriendSeasonRankingList
							where eventData.seasonId == t.seasonId
							select (t);
						int num = 0;
						if (source.Count() != 0)
						{
							num = source.First().point;
						}
						if (num == 0 && !userData.IsGuest() && ghostServerDataNum > 0)
						{
							infoList.Add(new WindowDataSt
							{
								windowId = WindowMessageID.SeasonStartPointGet,
								cue = Cue.VO_000228
							});
						}
					}
				}
				if (!GameManager.ShowedUtageInformation[monIndex] && !GameManager.IsEventMode)
				{
					ConstParameter.ResultOfUnlockUtageJudgement[] array = new ConstParameter.ResultOfUnlockUtageJudgement[2];
					GameManager.CanUnlockUtageTotalJudgement(out array[0], out array[1]);
					ConstParameter.ResultOfUnlockUtageJudgement resultOfUnlockUtageJudgement = array[monIndex];
					if ((uint)(resultOfUnlockUtageJudgement - 1) <= 1u)
					{
						infoList.Add(new WindowDataSt
						{
							windowId = WindowMessageID.UnlockUtage,
							cue = Cue.VO_000228
						});
						Singleton<UserDataManager>.Instance.GetUserData(monIndex).Detail.ContentBit.SetFlag(ContentBitID.FirstUnlockUtage, flag: true);
						GameManager.ShowedUtageInformation[monIndex] = true;
					}
				}
			}
			if (infoList.Count == 0)
			{
				SetStatus(InfoStatus.Finish);
			}
			else
			{
				SetStatus(InfoStatus.Disp);
			}
		}

		public void Next()
		{
			timer.Restart();
			if (infoList.Count > 0)
			{
				infoList.RemoveAt(0);
			}
			if (infoList.Count == 0)
			{
				SetStatus(InfoStatus.Finish);
			}
		}

		public void Play()
		{
			timer.Restart();
			_buttonController.SetVisible(true, 3);
		}

		public void PushButton()
		{
			_buttonController.SetAnimationActive(3);
		}

		public void Stop()
		{
			_buttonController.SetAnimationActive(3);
			_buttonController.SetVisible(false, 3);
		}

		public override void ViewUpdate()
		{
		}
	}
}
