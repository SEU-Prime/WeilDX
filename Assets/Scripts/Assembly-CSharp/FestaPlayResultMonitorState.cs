using System;
using System.Collections.Generic;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using UnityEngine;
using Util;

public class FestaPlayResultMonitorState : StateMachineBase<FestaPlayResultMonitorState, FestaPlayResultMonitorState.StateType>
{
	public enum StateType
	{
		ShowPoint,
		TintBonus,
		TintTicketBoost,
		ShowBonus,
		AddBonus,
		ShowFestaTotalPoint,
		AllDone,
		WaitAndGoNext,
		PleaseWait,
		ReleaseWait
	}

	public class ShowPoint : StateBase<FestaPlayResultMonitorState, StateType>
	{
		private bool hasBonusPoint;

		private bool hasTicketBoost;

		private float waitTime = 1.25f;

		private const float ticketWaitTime = 2f;

		public ShowPoint(FestaPlayResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			FestaPlayResultMonitor monitor = stateMachine.monitor;
			FestaPointIconListController pointIconListController = monitor.GetPointIconListController();
			List<FestaManager.FestaPoint> festaPointList = monitor.festaPointList;
			List<FestaManager.FestaBonus> festaBonusList = monitor.festaBonusList;
			List<FestaPointIconController.IconSpriteType> list = new List<FestaPointIconController.IconSpriteType>();
			for (int i = 0; i < festaPointList.Count; i++)
			{
				FestaManager.FestaPoint festaPoint = festaPointList[i];
				switch (festaPoint.type)
				{
				case FestaManager.PointType.MusicClear:
					if (festaPoint.hasPoint)
					{
						pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.MusicClear, FestaPointIconController.IconSpriteType.MusicClear);
						list.Add(FestaPointIconController.IconSpriteType.MusicClear);
					}
					else
					{
						pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.MusicClear, FestaPointIconController.IconSpriteType.GrayMusicClear);
						list.Add(FestaPointIconController.IconSpriteType.GrayMusicClear);
					}
					pointIconListController.SetPointNum(FestaPointIconListController.Index.MusicClear, festaPoint.num);
					break;
				case FestaManager.PointType.Rally:
					if (festaPoint.hasPoint)
					{
						pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.Rally, FestaPointIconController.IconSpriteType.Rally);
						list.Add(FestaPointIconController.IconSpriteType.Rally);
					}
					else
					{
						pointIconListController.SetVisable(FestaPointIconListController.Index.Rally, visable: false);
						list.Add(FestaPointIconController.IconSpriteType.GrayRally);
					}
					pointIconListController.SetPointNum(FestaPointIconListController.Index.Rally, festaPoint.num);
					break;
				case FestaManager.PointType.Daliy:
					if (festaPoint.hasPoint)
					{
						pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.Daliy, FestaPointIconController.IconSpriteType.GrayDaliy);
						pointIconListController.SetPointNum(FestaPointIconListController.Index.Daliy, festaPoint.num);
					}
					else
					{
						pointIconListController.SetVisable(FestaPointIconListController.Index.Daliy, visable: false);
					}
					list.Add(FestaPointIconController.IconSpriteType.GrayDaliy);
					break;
				case FestaManager.PointType.Bonus2P:
					pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.Bonus2P, FestaPointIconController.IconSpriteType.GrayBonus2P);
					list.Add(FestaPointIconController.IconSpriteType.GrayBonus2P);
					if (festaPoint.hasPoint)
					{
						pointIconListController.SetPointNum(FestaPointIconListController.Index.Bonus2P, festaPoint.num);
					}
					break;
				}
			}
			for (int j = 0; j < festaBonusList.Count; j++)
			{
				FestaManager.FestaBonus festaBonus = festaBonusList[j];
				if (festaBonus.type != 0)
				{
					continue;
				}
				pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.Ticket, FestaPointIconController.IconSpriteType.GrayTicket);
				list.Add(FestaPointIconController.IconSpriteType.GrayTicket);
				if (festaBonus.hasBonus)
				{
					int useTicketId = Singleton<TicketManager>.Instance.GetUseTicketId(monitor.MonitorIndex);
					TicketData ticket = Singleton<DataManager>.Instance.GetTicket(useTicketId);
					if (ticket != null)
					{
						FestaPointIconController.TicketSpriteType ticketSpriteTypeFromTicketData = FestaPointIconController.GetTicketSpriteTypeFromTicketData(ticket);
						pointIconListController.ChangeTicketSprite(FestaPointIconListController.Index.Ticket, ticketSpriteTypeFromTicketData);
						pointIconListController.SetBonusNum(FestaPointIconListController.Index.Ticket, festaBonus.times);
					}
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				pointIconListController.SetEffectObjectVisable((FestaPointIconListController.Index)k, visable: false);
				pointIconListController.UpdateTicketShowState((FestaPointIconListController.Index)k, list[k]);
				pointIconListController.UpdatePointAndBonusShowState((FestaPointIconListController.Index)k, list[k]);
			}
			FestaPlayResultController playResultController = monitor.GetPlayResultController();
			playResultController.SetSeasonTitle(Singleton<FestaManager>.Instance.seasonNum);
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitor.MonitorIndex);
			playResultController.SetUserTotalFestaPoint(userData.userFestaData.currentTotalFestaPoint);
			FestaPlayResultCircleDataController circleDataController = monitor.GetCircleDataController();
			FestaSideData festaSide = Singleton<DataManager>.Instance.GetFestaSide(userData.userFestaData.festaSideId);
			circleDataController.SetUpdateDate(userData.userFestaData.circleRecordDate);
			circleDataController.SetFestaSideName((festaSide == null) ? "" : festaSide.name.str);
			circleDataController.SetRankInPlace(userData.userFestaData.circleRankInFestaSide);
			circleDataController.SetTotalFestaPointInPlace(userData.userFestaData.circleTotalFestaPoint);
			if (festaSide != null)
			{
				circleDataController.SetFestaSideColor(Utility.ConvertColor(festaSide.color));
			}
			bool flag = userData.userFestaData.circleTotalFestaPoint >= Singleton<FestaManager>.Instance.openFestaData.rewardBorder;
			circleDataController.SetUntilRewardPointVisable(!flag);
			if (!flag)
			{
				circleDataController.SetUntilRewardPoint(Singleton<FestaManager>.Instance.openFestaData.rewardBorder - userData.userFestaData.circleTotalFestaPoint);
			}
			int num = 0;
			for (int l = 0; l < festaPointList.Count; l++)
			{
				FestaManager.FestaPoint festaPoint2 = festaPointList[l];
				FestaManager.PointType type = festaPoint2.type;
				if ((uint)(type - 2) <= 1u)
				{
					num += festaPoint2.num;
				}
			}
			if (num > 0)
			{
				hasBonusPoint = true;
			}
			if (monitor.totalBonus > 0)
			{
				hasTicketBoost = true;
			}
			playResultController.SetFestaPoint(monitor.totalPoint - num);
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
				if (hasBonusPoint)
				{
					stateMachine.ChangeState(new TintBonus(stateMachine, StateType.TintBonus));
				}
				else if (hasTicketBoost)
				{
					stateMachine.ChangeState(new WaitAndGoNext(stateMachine, StateType.WaitAndGoNext, 2f, StateType.TintTicketBoost));
				}
				else
				{
					stateMachine.ChangeState(new ShowFestaTotalPoint(stateMachine, StateType.ShowFestaTotalPoint));
				}
			}
		}

		public override void OnExit()
		{
		}
	}

	public class TintBonus : StateBase<FestaPlayResultMonitorState, StateType>
	{
		private float waitTime = 1.25f;

		private float waitMultipleIconChange = 4f / 15f;

		private bool skiped;

		private bool hasBonus;

		public TintBonus(FestaPlayResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			FestaPlayResultMonitor monitor = stateMachine.monitor;
			FestaPointIconListController pointIconListController = monitor.GetPointIconListController();
			List<FestaManager.FestaPoint> festaPointList = monitor.festaPointList;
			for (int i = 0; i < festaPointList.Count; i++)
			{
				FestaManager.FestaPoint festaPoint = festaPointList[i];
				FestaPointIconListController.Index indexType = FestaPointIconListController.Index.MusicClear;
				bool flag = false;
				switch (festaPoint.type)
				{
				case FestaManager.PointType.Daliy:
					indexType = FestaPointIconListController.Index.Daliy;
					flag = true;
					break;
				case FestaManager.PointType.Bonus2P:
					indexType = FestaPointIconListController.Index.Bonus2P;
					flag = true;
					break;
				}
				if (festaPoint.hasPoint && flag)
				{
					pointIconListController.SetEffectObjectVisable(indexType, visable: true);
					pointIconListController.PlayAnimation(indexType, FestaPointIconController.AnimState.In);
				}
			}
			monitor.GetButtonController().SetButtons(FestaPlayResultButtonController.ButtonControlType.ShowSkip);
			if (monitor.totalBonus > 0)
			{
				hasBonus = true;
			}
		}

		public override void OnUpdateInput()
		{
			if (!(waitTime <= 0f) && InputManager.GetButtonDown(stateMachine.monitor.MonitorIndex, InputManager.ButtonSetting.Button04))
			{
				skiped = true;
				FestaPlayResultButtonController buttonController = stateMachine.monitor.GetButtonController();
				buttonController.SetButtons(FestaPlayResultButtonController.ButtonControlType.PushedSkip);
				buttonController.SetAnimationActive(0);
			}
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			float num = waitMultipleIconChange;
			if (waitMultipleIconChange > 0f)
			{
				waitMultipleIconChange -= Time.deltaTime;
			}
			if (waitTime <= 0f && !skiped)
			{
				if (hasBonus)
				{
					stateMachine.ChangeState(new TintTicketBoost(stateMachine, StateType.TintTicketBoost));
				}
				else
				{
					stateMachine.ChangeState(new ShowFestaTotalPoint(stateMachine, StateType.ShowFestaTotalPoint));
				}
			}
			else if (skiped)
			{
				stateMachine.ChangeState(new AllDone(stateMachine, StateType.AllDone));
			}
			if (!(waitMultipleIconChange <= 0f) || !(num > 0f) || skiped)
			{
				return;
			}
			FestaPlayResultMonitor monitor = stateMachine.monitor;
			FestaPointIconListController pointIconListController = monitor.GetPointIconListController();
			List<FestaManager.FestaPoint> festaPointList = monitor.festaPointList;
			for (int i = 0; i < festaPointList.Count; i++)
			{
				FestaManager.FestaPoint festaPoint = festaPointList[i];
				FestaPointIconListController.Index indexType = FestaPointIconListController.Index.MusicClear;
				FestaPointIconController.IconSpriteType spriteType = FestaPointIconController.IconSpriteType.MusicClear;
				switch (festaPoint.type)
				{
				case FestaManager.PointType.Daliy:
					indexType = FestaPointIconListController.Index.Daliy;
					spriteType = FestaPointIconController.IconSpriteType.Daliy;
					break;
				case FestaManager.PointType.Bonus2P:
					indexType = FestaPointIconListController.Index.Bonus2P;
					spriteType = FestaPointIconController.IconSpriteType.Bonus2P;
					break;
				}
				if (festaPoint.hasPoint)
				{
					pointIconListController.ChangeIconSprite(indexType, spriteType);
					pointIconListController.UpdatePointAndBonusShowState(indexType, spriteType);
					pointIconListController.UpdateTicketShowState(indexType, spriteType);
				}
			}
			monitor.GetPlayResultController().SetFestaPoint(monitor.totalPoint);
			SoundManager.PlaySE(Cue.SE_FESTA_BONUS, monitor.MonitorIndex);
		}

		public override void OnExit()
		{
		}
	}

	public class TintTicketBoost : StateBase<FestaPlayResultMonitorState, StateType>
	{
		private float waitTime = 1.75f;

		private float waitMultipleIconChange = 4f / 15f;

		private bool skiped;

		public TintTicketBoost(FestaPlayResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			FestaPlayResultMonitor monitor = stateMachine.monitor;
			FestaPointIconListController pointIconListController = monitor.GetPointIconListController();
			List<FestaManager.FestaBonus> festaBonusList = monitor.festaBonusList;
			for (int i = 0; i < festaBonusList.Count; i++)
			{
				FestaManager.FestaBonus festaBonus = festaBonusList[i];
				FestaPointIconListController.Index indexType = FestaPointIconListController.Index.MusicClear;
				if (festaBonus.type == FestaManager.BonusType.Ticket)
				{
					indexType = FestaPointIconListController.Index.Ticket;
				}
				if (festaBonus.hasBonus)
				{
					pointIconListController.SetEffectObjectVisable(indexType, visable: true);
					pointIconListController.PlayAnimation(indexType, FestaPointIconController.AnimState.In);
				}
			}
		}

		public override void OnUpdateInput()
		{
			if (!(waitTime <= 0f) && InputManager.GetButtonDown(stateMachine.monitor.MonitorIndex, InputManager.ButtonSetting.Button04))
			{
				skiped = true;
				FestaPlayResultButtonController buttonController = stateMachine.monitor.GetButtonController();
				buttonController.SetButtons(FestaPlayResultButtonController.ButtonControlType.PushedSkip);
				buttonController.SetAnimationActive(0);
			}
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			float num = waitMultipleIconChange;
			if (waitMultipleIconChange > 0f)
			{
				waitMultipleIconChange -= Time.deltaTime;
			}
			if (waitTime <= 0f && !skiped)
			{
				stateMachine.ChangeState(new ShowBonus(stateMachine, StateType.ShowBonus));
			}
			else if (skiped)
			{
				stateMachine.ChangeState(new AllDone(stateMachine, StateType.AllDone));
			}
			if (!(waitMultipleIconChange <= 0f) || !(num > 0f) || skiped)
			{
				return;
			}
			FestaPlayResultMonitor monitor = stateMachine.monitor;
			FestaPointIconListController pointIconListController = monitor.GetPointIconListController();
			List<FestaManager.FestaBonus> festaBonusList = monitor.festaBonusList;
			for (int i = 0; i < festaBonusList.Count; i++)
			{
				FestaManager.FestaBonus festaBonus = festaBonusList[i];
				FestaPointIconListController.Index indexType = FestaPointIconListController.Index.MusicClear;
				FestaPointIconController.IconSpriteType spriteType = FestaPointIconController.IconSpriteType.MusicClear;
				if (festaBonus.type == FestaManager.BonusType.Ticket)
				{
					indexType = FestaPointIconListController.Index.Ticket;
					spriteType = FestaPointIconController.IconSpriteType.Ticket;
				}
				if (festaBonus.hasBonus)
				{
					pointIconListController.ChangeIconSprite(indexType, spriteType);
					pointIconListController.UpdatePointAndBonusShowState(indexType, spriteType);
					pointIconListController.UpdateTicketShowState(indexType, spriteType);
				}
			}
			SoundManager.PlaySE(Cue.SE_FESTA_BONUS_DX, monitor.MonitorIndex);
		}

		public override void OnExit()
		{
		}
	}

	public class ShowBonus : StateBase<FestaPlayResultMonitorState, StateType>
	{
		private float waitTime = 1f;

		private float seWaitTime = 1f / 12f;

		private bool skiped;

		public ShowBonus(FestaPlayResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			FestaPlayResultMonitor monitor = stateMachine.monitor;
			FestaPlayResultController playResultController = monitor.GetPlayResultController();
			playResultController.SetFestaBonus(monitor.totalBonus);
			playResultController.PlayAnimation(FestaPlayResultController.AnimState.InBonusWindow);
		}

		public override void OnUpdateInput()
		{
			if (!(waitTime <= 0f) && InputManager.GetButtonDown(stateMachine.monitor.MonitorIndex, InputManager.ButtonSetting.Button04))
			{
				skiped = true;
				FestaPlayResultButtonController buttonController = stateMachine.monitor.GetButtonController();
				buttonController.SetButtons(FestaPlayResultButtonController.ButtonControlType.PushedSkip);
				buttonController.SetAnimationActive(0);
			}
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			float num = seWaitTime;
			if (seWaitTime > 0f)
			{
				seWaitTime -= Time.deltaTime;
			}
			if (num > 0f && seWaitTime <= 0f && !skiped)
			{
				SoundManager.PlaySE(Cue.SE_STAMP_GET_PITCHUP, stateMachine.monitor.MonitorIndex);
			}
			if (waitTime <= 0f && !skiped)
			{
				stateMachine.ChangeState(new AddBonus(stateMachine, StateType.AddBonus));
			}
			else if (skiped)
			{
				stateMachine.ChangeState(new AllDone(stateMachine, StateType.AllDone));
			}
		}

		public override void OnExit()
		{
		}
	}

	public class AddBonus : StateBase<FestaPlayResultMonitorState, StateType>
	{
		private float waitTime = 2f;

		private bool skiped;

		public AddBonus(FestaPlayResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			FestaPlayResultMonitor monitor = stateMachine.monitor;
			monitor.GetPlayResultController().SetFestaPoint(monitor.finalPoint);
			SoundManager.PlaySE(Cue.SE_FESTA_POINT, monitor.MonitorIndex);
		}

		public override void OnUpdateInput()
		{
			if (!(waitTime <= 0f) && InputManager.GetButtonDown(stateMachine.monitor.MonitorIndex, InputManager.ButtonSetting.Button04))
			{
				skiped = true;
				FestaPlayResultButtonController buttonController = stateMachine.monitor.GetButtonController();
				buttonController.SetButtons(FestaPlayResultButtonController.ButtonControlType.PushedSkip);
				buttonController.SetAnimationActive(0);
			}
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			if (waitTime <= 0f && !skiped)
			{
				stateMachine.ChangeState(new ShowFestaTotalPoint(stateMachine, StateType.ShowFestaTotalPoint));
			}
			else if (skiped)
			{
				stateMachine.ChangeState(new AllDone(stateMachine, StateType.AllDone));
			}
		}

		public override void OnExit()
		{
		}
	}

	public class ShowFestaTotalPoint : StateBase<FestaPlayResultMonitorState, StateType>
	{
		private float waitTime = 1f;

		private bool skiped;

		public ShowFestaTotalPoint(FestaPlayResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			stateMachine.monitor.GetPlayResultController().PlayAnimation(FestaPlayResultController.AnimState.InCircleData);
		}

		public override void OnUpdateInput()
		{
			if (!(waitTime <= 0f) && InputManager.GetButtonDown(stateMachine.monitor.MonitorIndex, InputManager.ButtonSetting.Button04))
			{
				skiped = true;
				FestaPlayResultButtonController buttonController = stateMachine.monitor.GetButtonController();
				buttonController.SetButtons(FestaPlayResultButtonController.ButtonControlType.PushedSkip);
				buttonController.SetAnimationActive(0);
			}
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			if (waitTime <= 0f && !skiped)
			{
				stateMachine.ChangeState(new AllDone(stateMachine, StateType.AllDone));
			}
			else if (skiped)
			{
				stateMachine.ChangeState(new AllDone(stateMachine, StateType.AllDone));
			}
		}

		public override void OnExit()
		{
			if (!skiped)
			{
				stateMachine.monitor.GetButtonController().SetButtons(FestaPlayResultButtonController.ButtonControlType.PushedSkip);
			}
		}
	}

	public class AllDone : StateBase<FestaPlayResultMonitorState, StateType>
	{
		private float inputLockTime = 1f;

		private bool goToNext;

		public AllDone(FestaPlayResultMonitorState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			FestaPlayResultMonitor monitor = stateMachine.monitor;
			FestaPlayResultController playResultController = monitor.GetPlayResultController();
			FestaPointIconListController pointIconListController = monitor.GetPointIconListController();
			playResultController.PlayAnimation(FestaPlayResultController.AnimState.Loop);
			List<FestaManager.FestaPoint> festaPointList = monitor.festaPointList;
			List<FestaManager.FestaBonus> festaBonusList = monitor.festaBonusList;
			List<FestaPointIconController.IconSpriteType> list = new List<FestaPointIconController.IconSpriteType>();
			for (int i = 0; i < festaPointList.Count; i++)
			{
				FestaManager.FestaPoint festaPoint = festaPointList[i];
				switch (festaPoint.type)
				{
				case FestaManager.PointType.MusicClear:
					if (festaPoint.hasPoint)
					{
						pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.MusicClear, FestaPointIconController.IconSpriteType.MusicClear);
						list.Add(FestaPointIconController.IconSpriteType.MusicClear);
					}
					else
					{
						pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.MusicClear, FestaPointIconController.IconSpriteType.GrayMusicClear);
						list.Add(FestaPointIconController.IconSpriteType.GrayMusicClear);
					}
					break;
				case FestaManager.PointType.Rally:
					if (festaPoint.hasPoint)
					{
						pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.Rally, FestaPointIconController.IconSpriteType.Rally);
						list.Add(FestaPointIconController.IconSpriteType.Rally);
					}
					else
					{
						pointIconListController.SetVisable(FestaPointIconListController.Index.Rally, visable: false);
						list.Add(FestaPointIconController.IconSpriteType.GrayRally);
					}
					break;
				case FestaManager.PointType.Daliy:
					if (festaPoint.hasPoint)
					{
						pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.Daliy, FestaPointIconController.IconSpriteType.Daliy);
						list.Add(FestaPointIconController.IconSpriteType.Daliy);
					}
					else
					{
						pointIconListController.SetVisable(FestaPointIconListController.Index.Daliy, visable: false);
						list.Add(FestaPointIconController.IconSpriteType.GrayDaliy);
					}
					break;
				case FestaManager.PointType.Bonus2P:
					if (festaPoint.hasPoint)
					{
						pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.Bonus2P, FestaPointIconController.IconSpriteType.Bonus2P);
						list.Add(FestaPointIconController.IconSpriteType.Bonus2P);
					}
					else
					{
						pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.Bonus2P, FestaPointIconController.IconSpriteType.GrayBonus2P);
						list.Add(FestaPointIconController.IconSpriteType.GrayBonus2P);
					}
					break;
				}
			}
			for (int j = 0; j < festaBonusList.Count; j++)
			{
				FestaManager.FestaBonus festaBonus = festaBonusList[j];
				if (festaBonus.type == FestaManager.BonusType.Ticket)
				{
					if (festaBonus.hasBonus)
					{
						pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.Ticket, FestaPointIconController.IconSpriteType.Ticket);
						list.Add(FestaPointIconController.IconSpriteType.Ticket);
					}
					else
					{
						pointIconListController.ChangeIconSprite(FestaPointIconListController.Index.Ticket, FestaPointIconController.IconSpriteType.GrayTicket);
						list.Add(FestaPointIconController.IconSpriteType.GrayTicket);
					}
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				pointIconListController.SetEffectObjectVisable((FestaPointIconListController.Index)k, visable: false);
				pointIconListController.UpdateTicketShowState((FestaPointIconListController.Index)k, list[k]);
				pointIconListController.UpdatePointAndBonusShowState((FestaPointIconListController.Index)k, list[k]);
			}
			playResultController.SetFestaPoint(monitor.finalPoint);
		}

		public override void OnUpdateInput()
		{
			if (!(inputLockTime > 0f) && InputManager.GetButtonDown(stateMachine.monitor.MonitorIndex, InputManager.ButtonSetting.Button04))
			{
				goToNext = true;
				FestaPlayResultButtonController buttonController = stateMachine.monitor.GetButtonController();
				buttonController.SetButtons(FestaPlayResultButtonController.ButtonControlType.PushedNext);
				buttonController.SetAnimationActive(0);
			}
		}

		public override void OnUpdate()
		{
			float num = inputLockTime;
			if (inputLockTime > 0f)
			{
				inputLockTime -= Time.deltaTime;
			}
			if (inputLockTime <= 0f && num > 0f)
			{
				stateMachine.monitor.GetButtonController().SetButtons(FestaPlayResultButtonController.ButtonControlType.GoToNext);
			}
			if (goToNext)
			{
				stateMachine.ChangeState(new PleaseWait(stateMachine, StateType.PleaseWait));
			}
		}

		public override void OnExit()
		{
		}
	}

	public class PleaseWait : StateBase<FestaPlayResultMonitorState, StateType>
	{
		public PleaseWait(FestaPlayResultMonitorState _stateMachine, StateType _enumState)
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

	public class WaitAndGoNext : StateBase<FestaPlayResultMonitorState, StateType>
	{
		private float waitTime;

		private bool skiped;

		private StateType nextStateType = StateType.WaitAndGoNext;

		private Dictionary<StateType, Func<StateBase<FestaPlayResultMonitorState, StateType>>> stateFactory;

		public WaitAndGoNext(FestaPlayResultMonitorState _stateMachine, StateType _enumState, float _waitTime, StateType _nextState)
			: base(_stateMachine, _enumState)
		{
			waitTime = _waitTime;
			nextStateType = _nextState;
			stateFactory = new Dictionary<StateType, Func<StateBase<FestaPlayResultMonitorState, StateType>>>
			{
				{
					StateType.ShowPoint,
					() => new ShowPoint(stateMachine, StateType.ShowPoint)
				},
				{
					StateType.TintBonus,
					() => new TintBonus(stateMachine, StateType.TintBonus)
				},
				{
					StateType.TintTicketBoost,
					() => new TintTicketBoost(stateMachine, StateType.TintTicketBoost)
				},
				{
					StateType.ShowBonus,
					() => new ShowBonus(stateMachine, StateType.ShowBonus)
				},
				{
					StateType.AddBonus,
					() => new AddBonus(stateMachine, StateType.AddBonus)
				},
				{
					StateType.ShowFestaTotalPoint,
					() => new ShowFestaTotalPoint(stateMachine, StateType.ShowFestaTotalPoint)
				}
			};
		}

		public override void OnEnter()
		{
		}

		public override void OnUpdateInput()
		{
			if (!(waitTime <= 0f) && InputManager.GetButtonDown(stateMachine.monitor.MonitorIndex, InputManager.ButtonSetting.Button04))
			{
				skiped = true;
				FestaPlayResultButtonController buttonController = stateMachine.monitor.GetButtonController();
				buttonController.SetButtons(FestaPlayResultButtonController.ButtonControlType.PushedSkip);
				buttonController.SetAnimationActive(0);
			}
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			if (waitTime <= 0f && !skiped)
			{
				StateBase<FestaPlayResultMonitorState, StateType> stateInstance = GetStateInstance(nextStateType);
				stateMachine.ChangeState(stateInstance);
			}
			else if (skiped)
			{
				stateMachine.ChangeState(new AllDone(stateMachine, StateType.AllDone));
			}
		}

		public override void OnExit()
		{
		}

		private StateBase<FestaPlayResultMonitorState, StateType> GetStateInstance(StateType stateType)
		{
			if (stateFactory.TryGetValue(stateType, out var value))
			{
				return value();
			}
			throw new ArgumentException($"ステート {stateType} が state factory に定義されていません");
		}
	}

	public class ReleaseWait : StateBase<FestaPlayResultMonitorState, StateType>
	{
		public ReleaseWait(FestaPlayResultMonitorState _stateMachine, StateType _enumState)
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

	private FestaPlayResultMonitor monitor;

	public void Initalize(FestaPlayResultMonitor _monitor)
	{
		monitor = _monitor;
	}
}
