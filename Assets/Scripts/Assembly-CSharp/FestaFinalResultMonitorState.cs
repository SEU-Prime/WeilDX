using System.Collections.Generic;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Net.VO.Mai2;
using UnityEngine;
using Util;

public class FestaFinalResultMonitorState : StateMachineBase<FestaFinalResultMonitorState, FestaFinalResultMonitorState.StateType>
{
	public enum StateType
	{
		ShowWinInfo,
		ShowResultDetail,
		EndResultDetail,
		GetReward,
		PleaseWait,
		ReleaseWait
	}

	public class ShowWinInfo : StateBase<FestaFinalResultMonitorState, StateType>
	{
		private float waitTime = 5f;

		public ShowWinInfo(FestaFinalResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			FestaFinalResultMonitor monitor = stateMachine.monitor;
			FestaFinalResultWinFestaSideListController winFestaSideListController = monitor.GetWinFestaSideListController();
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitor.MonitorIndex);
			GameResultFestaData gameResultFestaData = Singleton<OperationManager>.Instance.GetGameFesta().gameResultFestaData;
			Manager.UserDatas.UserResultFestaData userResultFestaData = userData.userResultFestaData;
			for (int i = 0; i < gameResultFestaData.resultFestaSideDataList.Length; i++)
			{
				ResultFestaSideData resultFestaSideData = gameResultFestaData.resultFestaSideDataList[i];
				if (resultFestaSideData.rank > 1)
				{
					winFestaSideListController.SetFestaSideVisable(i, visable: false);
					continue;
				}
				Manager.MaiStudio.FestaSideData festaSide = Singleton<DataManager>.Instance.GetFestaSide(resultFestaSideData.festaSideId);
				if (festaSide != null)
				{
					winFestaSideListController.SetFestaSideVisable(i, visable: true);
					winFestaSideListController.SetFestaSideName(i, festaSide.name.str);
					winFestaSideListController.SetFestaSideColor(i, Utility.ConvertColor(festaSide.color));
				}
			}
			FestaFinalResultAssetController assetController = monitor.GetAssetController();
			assetController.SetFestaImage(Singleton<FestaManager>.Instance.openFestaResultData);
			assetController.SetFestaRightsImage(Singleton<FestaManager>.Instance.openFestaResultData);
			assetController.SetFestaTitle(Singleton<FestaManager>.Instance.festaTitle);
			SortedList<int, Manager.MaiStudio.FestaSideData> sortedList = new SortedList<int, Manager.MaiStudio.FestaSideData>();
			Dictionary<int, ResultFestaSideData> dictionary = new Dictionary<int, ResultFestaSideData>();
			for (int j = 0; j < gameResultFestaData.resultFestaSideDataList.Length; j++)
			{
				ResultFestaSideData value = gameResultFestaData.resultFestaSideDataList[j];
				Manager.MaiStudio.FestaSideData festaSide2 = Singleton<DataManager>.Instance.GetFestaSide(value.festaSideId);
				if (festaSide2 != null)
				{
					sortedList.Add(festaSide2.priority, festaSide2);
					dictionary.Add(value.festaSideId, value);
				}
			}
			FestaFinalResultFestaSideListController festaSideListController = monitor.GetFestaSideListController();
			for (int k = 0; k < sortedList.Count; k++)
			{
				int key = sortedList.Keys[k];
				Manager.MaiStudio.FestaSideData festaSideData = sortedList[key];
				if (dictionary.ContainsKey(festaSideData.name.id))
				{
					ResultFestaSideData resultFestaSideData2 = dictionary[festaSideData.name.id];
					festaSideListController.SetFestaSideName(k, festaSideData.name.str);
					festaSideListController.SetFestaSideColor(k, Utility.ConvertColor(festaSideData.color));
					festaSideListController.ChangeRankSprite(k, FestaFinalResultFestaSideController.ConvertRankToRankSpriteType(resultFestaSideData2.rank));
					festaSideListController.SetFestaSideRate(k, resultFestaSideData2.advantagePercent);
					festaSideListController.SetWinImageVisable(k, resultFestaSideData2.rank <= 1 && resultFestaSideData2.festaSideId == userResultFestaData.festaSideId);
					festaSideListController.SetYourTeamVisable(k, festaSideData.name.id == userResultFestaData.festaSideId);
				}
			}
			FestaFinalResultCircleRankController circleRankController = monitor.GetCircleRankController();
			Manager.MaiStudio.FestaSideData festaSide3 = Singleton<DataManager>.Instance.GetFestaSide(userResultFestaData.festaSideId);
			circleRankController.SetRankInPlace(userResultFestaData.circleRankInFestaSide);
			if (festaSide3 != null)
			{
				circleRankController.SetFestaSideColor(Utility.ConvertColor(festaSide3.color));
			}
			circleRankController.SetCircleRankData(CircleClassID.White, userResultFestaData.circleName, userResultFestaData.circleRankInFestaSide);
			FestaFinalResultController finalResultController = monitor.GetFinalResultController();
			finalResultController.PlayAnimation(FestaFinalResultController.AnimState.InOutWinWindow);
			finalResultController.SetTitle(Singleton<FestaManager>.Instance.seasonNum);
			finalResultController.SetTheme(Singleton<FestaManager>.Instance.festaTitle);
			SoundManager.PlaySE(Cue.SE_FESTA_FINAL_SCORE, monitor.MonitorIndex);
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			if (waitTime <= 0f)
			{
				stateMachine.ChangeState(new ShowResultDetail(stateMachine, StateType.ShowResultDetail));
			}
		}

		public override void OnExit()
		{
		}
	}

	public class ShowResultDetail : StateBase<FestaFinalResultMonitorState, StateType>
	{
		private float waitTime = 10f;

		private float waitTimeCanSkip = 1f;

		private bool skiped;

		public ShowResultDetail(FestaFinalResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			FestaFinalResultMonitor monitor = stateMachine.monitor;
			FestaFinalResultController finalResultController = monitor.GetFinalResultController();
			if (monitor.isWinner)
			{
				finalResultController.PlayAnimation(FestaFinalResultController.AnimState.InWinFestaSide);
			}
			else
			{
				finalResultController.PlayAnimation(FestaFinalResultController.AnimState.InLoseFestaSide);
			}
		}

		public override void OnUpdateInput()
		{
			if (!(waitTime <= 0f) && !(waitTimeCanSkip > 0f) && InputManager.GetButtonDown(stateMachine.monitor.MonitorIndex, InputManager.ButtonSetting.Button04))
			{
				waitTime = 0f;
				skiped = true;
				FestaFinalResultButtonController buttonController = stateMachine.monitor.GetButtonController();
				buttonController.SetButtons(FestaFinalResultButtonController.ButtonControlType.PushedNext);
				buttonController.SetAnimationActive(0);
			}
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			if (waitTime <= 0f)
			{
				stateMachine.ChangeState(new EndResultDetail(stateMachine, StateType.EndResultDetail));
			}
			float num = waitTimeCanSkip;
			if (waitTimeCanSkip > 0f)
			{
				waitTimeCanSkip -= Time.deltaTime;
			}
			if (num > 0f && waitTimeCanSkip <= 0f)
			{
				stateMachine.monitor.GetButtonController().SetButtons(FestaFinalResultButtonController.ButtonControlType.GoToNext);
			}
		}

		public override void OnExit()
		{
			if (!skiped)
			{
				stateMachine.monitor.GetButtonController().SetButtons(FestaFinalResultButtonController.ButtonControlType.PushedNext);
			}
		}
	}

	public class EndResultDetail : StateBase<FestaFinalResultMonitorState, StateType>
	{
		private float waitTime = 1f;

		private bool canGetMusic;

		public EndResultDetail(FestaFinalResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			FestaFinalResultMonitor monitor = stateMachine.monitor;
			FestaFinalResultController finalResultController = monitor.GetFinalResultController();
			if (monitor.isWinner)
			{
				finalResultController.PlayAnimation(FestaFinalResultController.AnimState.OutWinFestaSide);
			}
			else
			{
				finalResultController.PlayAnimation(FestaFinalResultController.AnimState.OutLoseFestaSide);
			}
			if (monitor.finalRewardDataList.Find((FestaRankingRewardExData item) => item.rewardType == RewardItemType.MusicNew) != null)
			{
				canGetMusic = true;
			}
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			if (waitTime <= 0f)
			{
				if (canGetMusic)
				{
					stateMachine.ChangeState(new GetReward(stateMachine, StateType.GetReward));
				}
				else
				{
					stateMachine.ChangeState(new PleaseWait(stateMachine, StateType.PleaseWait));
				}
			}
		}

		public override void OnExit()
		{
		}
	}

	public class GetReward : StateBase<FestaFinalResultMonitorState, StateType>
	{
		private float waitTime = 5f;

		private float waitTimeCanSkip = 2f;

		private bool skiped;

		public GetReward(FestaFinalResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			FestaFinalResultMonitor monitor = stateMachine.monitor;
			MusicWindow musicWindow = monitor.GetMusicWindow();
			FestaRankingRewardExData festaRankingRewardExData = monitor.finalRewardDataList.Find((FestaRankingRewardExData item) => item.rewardType == RewardItemType.MusicNew);
			MusicData music = Singleton<DataManager>.Instance.GetMusic(festaRankingRewardExData.rewardId);
			string str = music.name.str;
			Texture2D jacketTexture2D = monitor.assetManager.GetJacketTexture2D(music.jacketFile);
			Sprite jacket = Sprite.Create(jacketTexture2D, new Rect(0f, 0f, jacketTexture2D.width, jacketTexture2D.height), new Vector2(0.5f, 0.5f));
			musicWindow.gameObject.SetActive(value: true);
			musicWindow.Set(jacket, str);
			musicWindow.Play(null);
			SoundManager.PlaySE(Cue.JINGLE_MAP_GET, monitor.MonitorIndex);
		}

		public override void OnUpdateInput()
		{
			if (!(waitTime <= 0f) && !(waitTimeCanSkip > 0f) && InputManager.GetButtonDown(stateMachine.monitor.MonitorIndex, InputManager.ButtonSetting.Button04))
			{
				waitTime = 0f;
				skiped = true;
				FestaFinalResultButtonController buttonController = stateMachine.monitor.GetButtonController();
				buttonController.SetButtons(FestaFinalResultButtonController.ButtonControlType.PushedSkip);
				buttonController.SetAnimationActive(0);
			}
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			if (waitTime <= 0f)
			{
				stateMachine.ChangeState(new PleaseWait(stateMachine, StateType.PleaseWait));
			}
			float num = waitTimeCanSkip;
			if (waitTimeCanSkip > 0f)
			{
				waitTimeCanSkip -= Time.deltaTime;
			}
			if (num > 0f && waitTimeCanSkip <= 0f)
			{
				stateMachine.monitor.GetButtonController().SetButtons(FestaFinalResultButtonController.ButtonControlType.ShowSkip);
			}
		}

		public override void OnExit()
		{
			FestaFinalResultMonitor monitor = stateMachine.monitor;
			monitor.GetMusicWindow().Skip();
			if (!skiped)
			{
				monitor.GetButtonController().SetButtons(FestaFinalResultButtonController.ButtonControlType.PushedSkip);
			}
		}
	}

	public class PleaseWait : StateBase<FestaFinalResultMonitorState, StateType>
	{
		public PleaseWait(FestaFinalResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
		}

		public override void OnExit()
		{
		}
	}

	public class ReleaseWait : StateBase<FestaFinalResultMonitorState, StateType>
	{
		public ReleaseWait(FestaFinalResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
		}

		public override void OnExit()
		{
		}
	}

	private FestaFinalResultMonitor monitor;

	public void Initalize(FestaFinalResultMonitor _monitor)
	{
		monitor = _monitor;
	}
}
