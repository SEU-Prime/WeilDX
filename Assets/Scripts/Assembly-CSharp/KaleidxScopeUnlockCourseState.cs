using System.Collections.Generic;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Process;
using UnityEngine;

public class KaleidxScopeUnlockCourseState : StateMachineBase<KaleidxScopeUnlockCourseState, KaleidxScopeUnlockCourseState.StateType>
{
	public enum StateType
	{
		FadeIn,
		GetWindow,
		TimeUp,
		Release
	}

	public class FadeIn : StateBase<KaleidxScopeUnlockCourseState, StateType>
	{
		public FadeIn(KaleidxScopeUnlockCourseState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockCourseMonitor kaleidxScopeUnlockCourseMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockCourseMonitor.entry)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
					if (userData != null)
					{
						MakeKaleidxScopeListFromUserData(kaleidxScopeUnlockCourseMonitor, userData);
					}
				}
			}
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			stateMachine.container.processManager.NotificationFadeIn();
			stateMachine.ChangeState(new GetWindow(stateMachine, StateType.GetWindow));
		}

		public override void OnExit()
		{
		}

		private void MakeKaleidxScopeListFromUserData(KaleidxScopeUnlockCourseMonitor monitor, UserData userData)
		{
			List<UserKaleidxScope> userKaleidxScopeList = userData.userKaleidxScopeList;
			monitor.unlockKaleidxScopeList.Clear();
			foreach (UserKaleidxScope item in userKaleidxScopeList)
			{
				KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(item.gateId);
				if (kaleidxScopeGate != null && kaleidxScopeGate.gateType != GateTypeID.LastBoss && item.isGateFound && item.isKeyFound && !item.isInfoWatched)
				{
					monitor.unlockKaleidxScopeList.Add(item);
				}
			}
		}
	}

	public class GetWindow : StateBase<KaleidxScopeUnlockCourseState, StateType>
	{
		private bool bothOver;

		private const float TimerDefault = 0f;

		private const float CanSkipTime = 1f;

		private const float WindowCoolDownTime = 1f;

		private const float AutoCloseTime = 10f;

		public GetWindow(KaleidxScopeUnlockCourseState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			bothOver = false;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockCourseMonitor kaleidxScopeUnlockCourseMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockCourseMonitor.entry)
				{
					kaleidxScopeUnlockCourseMonitor.showingWindow = false;
					kaleidxScopeUnlockCourseMonitor.showingWindowIndex = 0;
					kaleidxScopeUnlockCourseMonitor.timer = 0f;
					kaleidxScopeUnlockCourseMonitor.canSkip = false;
				}
			}
		}

		public override void OnUpdateInput()
		{
			if (bothOver)
			{
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockCourseMonitor kaleidxScopeUnlockCourseMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockCourseMonitor.entry && kaleidxScopeUnlockCourseMonitor.showingWindow && kaleidxScopeUnlockCourseMonitor.canSkip && InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
				{
					kaleidxScopeUnlockCourseMonitor.showingWindow = false;
					kaleidxScopeUnlockCourseMonitor.GetKaleidxScopeDialog().PlayAnimation(KaleidxScopeDialog.AnimState.Out);
					KaleidxScopeUnlockCourseButtonController buttonController = kaleidxScopeUnlockCourseMonitor.GetButtonController();
					buttonController.SetButtons(KaleidxScopeUnlockCourseButtonController.ButtonControlType.WindowOut);
					buttonController.SetAnimationActive(0);
					kaleidxScopeUnlockCourseMonitor.windowCoolDownTimer = 0f;
				}
			}
		}

		public override void OnUpdate()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockCourseMonitor kaleidxScopeUnlockCourseMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeUnlockCourseMonitor.entry || kaleidxScopeUnlockCourseMonitor.showingWindow)
				{
					continue;
				}
				if (kaleidxScopeUnlockCourseMonitor.showingWindowIndex >= kaleidxScopeUnlockCourseMonitor.unlockKaleidxScopeList.Count)
				{
					if (!BothOver())
					{
						stateMachine.ShowWaitWindowLower(i);
					}
				}
				else if (!(kaleidxScopeUnlockCourseMonitor.windowCoolDownTimer < 1f))
				{
					KaleidxScopeDialog kaleidxScopeDialog = kaleidxScopeUnlockCourseMonitor.GetKaleidxScopeDialog();
					UserKaleidxScope userKaleidxScope = kaleidxScopeUnlockCourseMonitor.unlockKaleidxScopeList[kaleidxScopeUnlockCourseMonitor.showingWindowIndex];
					KaleidxScopeDialog.SpriteType spriteType = ConvertGateIdToSpriteType(userKaleidxScope.gateId);
					KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(userKaleidxScope.gateId);
					kaleidxScopeDialog.SetUnlockChallenge(spriteType, kaleidxScopeGate.name.str);
					kaleidxScopeDialog.SetWindowType(KaleidxScopeDialog.WindowType.ChallengeKaleidxScope);
					kaleidxScopeDialog.PlayAnimation(KaleidxScopeDialog.AnimState.In);
					SoundManager.PlaySE(Cue.SE_KALEID_UNLOCK, i);
					kaleidxScopeUnlockCourseMonitor.showingWindow = true;
					kaleidxScopeUnlockCourseMonitor.showingWindowIndex++;
					kaleidxScopeUnlockCourseMonitor.timer = 0f;
					kaleidxScopeUnlockCourseMonitor.canSkip = false;
				}
			}
			for (int j = 0; j < 2; j++)
			{
				KaleidxScopeUnlockCourseMonitor kaleidxScopeUnlockCourseMonitor2 = stateMachine.monitorList[j];
				if (kaleidxScopeUnlockCourseMonitor2.entry && kaleidxScopeUnlockCourseMonitor2.showingWindow)
				{
					KaleidxScopeUnlockCourseButtonController buttonController = kaleidxScopeUnlockCourseMonitor2.GetButtonController();
					kaleidxScopeUnlockCourseMonitor2.timer += Time.deltaTime;
					if (kaleidxScopeUnlockCourseMonitor2.timer >= 1f && !kaleidxScopeUnlockCourseMonitor2.canSkip)
					{
						kaleidxScopeUnlockCourseMonitor2.canSkip = true;
						buttonController.SetButtons(KaleidxScopeUnlockCourseButtonController.ButtonControlType.WindowIn);
					}
					if (!(kaleidxScopeUnlockCourseMonitor2.timer < 10f))
					{
						kaleidxScopeUnlockCourseMonitor2.GetKaleidxScopeDialog().PlayAnimation(KaleidxScopeDialog.AnimState.Out);
						buttonController.SetButtons(KaleidxScopeUnlockCourseButtonController.ButtonControlType.WindowOut);
						buttonController.SetAnimationActive(0);
						kaleidxScopeUnlockCourseMonitor2.showingWindow = false;
					}
				}
			}
			for (int k = 0; k < 2; k++)
			{
				KaleidxScopeUnlockCourseMonitor kaleidxScopeUnlockCourseMonitor3 = stateMachine.monitorList[k];
				if (kaleidxScopeUnlockCourseMonitor3.entry && !kaleidxScopeUnlockCourseMonitor3.showingWindow && kaleidxScopeUnlockCourseMonitor3.windowCoolDownTimer < 1f)
				{
					kaleidxScopeUnlockCourseMonitor3.windowCoolDownTimer += Time.deltaTime;
				}
			}
			bothOver = BothOver();
			if (bothOver)
			{
				stateMachine.ChangeState(new TimeUp(stateMachine, StateType.TimeUp));
			}
		}

		public override void OnExit()
		{
		}

		private bool BothOver()
		{
			KaleidxScopeUnlockCourseMonitor kaleidxScopeUnlockCourseMonitor = stateMachine.monitorList[0];
			KaleidxScopeUnlockCourseMonitor kaleidxScopeUnlockCourseMonitor2 = stateMachine.monitorList[1];
			if (kaleidxScopeUnlockCourseMonitor.showingWindowIndex >= kaleidxScopeUnlockCourseMonitor.unlockKaleidxScopeList.Count && kaleidxScopeUnlockCourseMonitor2.showingWindowIndex >= kaleidxScopeUnlockCourseMonitor2.unlockKaleidxScopeList.Count && !kaleidxScopeUnlockCourseMonitor.showingWindow)
			{
				return !kaleidxScopeUnlockCourseMonitor2.showingWindow;
			}
			return false;
		}

		private KaleidxScopeDialog.SpriteType ConvertGateIdToSpriteType(int gateId)
		{
			KaleidxScopeDialog.SpriteType result = KaleidxScopeDialog.SpriteType.Kaleidx_01;
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate != null)
			{
				result = (KaleidxScopeDialog.SpriteType)kaleidxScopeGate.designDataId;
			}
			return result;
		}
	}

	public class TimeUp : StateBase<KaleidxScopeUnlockCourseState, StateType>
	{
		private float timer;

		private const float WaitTime = 1f;

		public TimeUp(KaleidxScopeUnlockCourseState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			timer = 0f;
		}

		public override void OnUpdateInput()
		{
		}

		public override void OnUpdate()
		{
			if (timer < 1f)
			{
				timer += Time.deltaTime;
			}
			else
			{
				stateMachine.ChangeState(new Release(stateMachine, StateType.Release));
			}
		}

		public override void OnExit()
		{
			for (int i = 0; i < 2; i++)
			{
				foreach (UserKaleidxScope unlockKaleidxScope in stateMachine.monitorList[i].unlockKaleidxScopeList)
				{
					unlockKaleidxScope.isInfoWatched = true;
				}
			}
			stateMachine.moveToNextProcess = true;
		}
	}

	public class Release : StateBase<KaleidxScopeUnlockCourseState, StateType>
	{
		public Release(KaleidxScopeUnlockCourseState _stateMachine, StateType _enumState)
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

	private List<KaleidxScopeUnlockCourseMonitor> monitorList = new List<KaleidxScopeUnlockCourseMonitor>();

	private ProcessDataContainer container;

	public bool timeUp { get; set; }

	public bool moveToNextProcess { get; private set; }

	public void Initalize(List<KaleidxScopeUnlockCourseMonitor> _monitorList, ProcessDataContainer _container)
	{
		monitorList = _monitorList;
		container = _container;
		timeUp = false;
		moveToNextProcess = false;
		ChangeState(new FadeIn(this, StateType.FadeIn));
	}

	private void ShowWaitWindowLower(int monitorIndex)
	{
		ProcessManager processManager = container.processManager;
		if (!processManager.IsOpening(monitorIndex, WindowPositionID.Lower))
		{
			processManager.EnqueueMessage(monitorIndex, WindowMessageID.PlayPreparationWait, WindowPositionID.Lower);
		}
	}
}
