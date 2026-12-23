using System.Collections.Generic;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Net.VO.Mai2;
using Process;
using UnityEngine;

public class KaleidxScopeUnlockKeyState : StateMachineBase<KaleidxScopeUnlockKeyState, KaleidxScopeUnlockKeyState.StateType>
{
	public enum StateType
	{
		Fade,
		GetKey,
		TimeUp,
		Release
	}

	public class Fade : StateBase<KaleidxScopeUnlockKeyState, StateType>
	{
		public Fade(KaleidxScopeUnlockKeyState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockKeyMonitor kaleidxScopeUnlockKeyMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockKeyMonitor.entry)
				{
					UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
					if (userData != null)
					{
						MakeKeyListFromNewItemList(kaleidxScopeUnlockKeyMonitor, userData);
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
			stateMachine.ChangeState(new GetKey(stateMachine, StateType.GetKey));
		}

		public override void OnExit()
		{
		}

		private void MakeKeyListFromNewItemList(KaleidxScopeUnlockKeyMonitor monitor, UserData userData)
		{
			List<Manager.UserDatas.UserItem> newItemList = userData.NewItemList;
			List<Manager.UserDatas.UserItem> presentList = userData.PresentList;
			monitor.getKeyDataList.Clear();
			foreach (Manager.UserDatas.UserItem item in newItemList)
			{
				if (!item.isValid)
				{
					continue;
				}
				int itemId = 0;
				ItemKind itemType = ItemKind.Plate;
				Singleton<DataManager>.Instance.ConvertPresentID2Item(item.itemId, out itemId, out itemType);
				if (itemType == ItemKind.KaleidxScopeKey)
				{
					KaleidxScopeKeyData kaleidxScopeKey = Singleton<DataManager>.Instance.GetKaleidxScopeKey(itemId);
					if (kaleidxScopeKey != null)
					{
						monitor.getKeyDataList.Add(kaleidxScopeKey);
					}
				}
			}
			foreach (Manager.UserDatas.UserItem item2 in presentList)
			{
				if (item2.stock == 0 || !item2.isValid)
				{
					continue;
				}
				int itemId2 = 0;
				ItemKind itemType2 = ItemKind.Plate;
				Singleton<DataManager>.Instance.ConvertPresentID2Item(item2.itemId, out itemId2, out itemType2);
				if (itemType2 == ItemKind.KaleidxScopeKey)
				{
					KaleidxScopeKeyData kaleidxScopeKey2 = Singleton<DataManager>.Instance.GetKaleidxScopeKey(itemId2);
					if (kaleidxScopeKey2 != null)
					{
						monitor.getKeyDataList.Add(kaleidxScopeKey2);
						item2.stock = 0;
					}
				}
			}
		}
	}

	public class GetKey : StateBase<KaleidxScopeUnlockKeyState, StateType>
	{
		private bool bothOver;

		private const float TimerDefault = 0f;

		private const float CanSkipTime = 1f;

		private const float WindowCoolDownTime = 1f;

		private const float AutoCloseTime = 10f;

		public GetKey(KaleidxScopeUnlockKeyState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			bothOver = false;
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockKeyMonitor kaleidxScopeUnlockKeyMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockKeyMonitor.entry)
				{
					kaleidxScopeUnlockKeyMonitor.showingWindow = false;
					kaleidxScopeUnlockKeyMonitor.showingWindowIndex = 0;
					kaleidxScopeUnlockKeyMonitor.timer = 0f;
					kaleidxScopeUnlockKeyMonitor.canSkip = false;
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
				KaleidxScopeUnlockKeyMonitor kaleidxScopeUnlockKeyMonitor = stateMachine.monitorList[i];
				if (kaleidxScopeUnlockKeyMonitor.entry && kaleidxScopeUnlockKeyMonitor.showingWindow && kaleidxScopeUnlockKeyMonitor.canSkip && InputManager.GetButtonDown(i, InputManager.ButtonSetting.Button04))
				{
					kaleidxScopeUnlockKeyMonitor.showingWindow = false;
					kaleidxScopeUnlockKeyMonitor.GetKaleidxScopeDialog().PlayAnimation(KaleidxScopeDialog.AnimState.Out);
					KaleidxScopeUnlockKeyButtonController buttonController = kaleidxScopeUnlockKeyMonitor.GetButtonController();
					buttonController.SetButtons(KaleidxScopeUnlockKeyButtonController.ButtonControlType.WindowOut);
					buttonController.SetAnimationActive(0);
					kaleidxScopeUnlockKeyMonitor.windowCoolDownTimer = 0f;
				}
			}
		}

		public override void OnUpdate()
		{
			for (int i = 0; i < 2; i++)
			{
				KaleidxScopeUnlockKeyMonitor kaleidxScopeUnlockKeyMonitor = stateMachine.monitorList[i];
				if (!kaleidxScopeUnlockKeyMonitor.entry || kaleidxScopeUnlockKeyMonitor.showingWindow)
				{
					continue;
				}
				if (kaleidxScopeUnlockKeyMonitor.showingWindowIndex >= kaleidxScopeUnlockKeyMonitor.getKeyDataList.Count)
				{
					if (!BothOver())
					{
						stateMachine.ShowWaitWindowLower(i);
					}
				}
				else if (!(kaleidxScopeUnlockKeyMonitor.windowCoolDownTimer < 1f))
				{
					KaleidxScopeDialog kaleidxScopeDialog = kaleidxScopeUnlockKeyMonitor.GetKaleidxScopeDialog();
					KaleidxScopeKeyData kaleidxScopeKeyData = kaleidxScopeUnlockKeyMonitor.getKeyDataList[kaleidxScopeUnlockKeyMonitor.showingWindowIndex];
					KaleidxScopeDialog.SpriteType spriteType = ConvertKeyIdToSpriteType(kaleidxScopeKeyData.name.id);
					kaleidxScopeDialog.SetDiscoverKey(spriteType, kaleidxScopeKeyData.name.str);
					kaleidxScopeDialog.SetWindowType(KaleidxScopeDialog.WindowType.GetKey);
					kaleidxScopeDialog.PlayAnimation(KaleidxScopeDialog.AnimState.In);
					SoundManager.PlaySE(Cue.SE_KALEID_UNLOCK, i);
					kaleidxScopeUnlockKeyMonitor.showingWindow = true;
					kaleidxScopeUnlockKeyMonitor.showingWindowIndex++;
					kaleidxScopeUnlockKeyMonitor.timer = 0f;
					kaleidxScopeUnlockKeyMonitor.canSkip = false;
				}
			}
			for (int j = 0; j < 2; j++)
			{
				KaleidxScopeUnlockKeyMonitor kaleidxScopeUnlockKeyMonitor2 = stateMachine.monitorList[j];
				if (kaleidxScopeUnlockKeyMonitor2.entry && kaleidxScopeUnlockKeyMonitor2.showingWindow)
				{
					KaleidxScopeUnlockKeyButtonController buttonController = kaleidxScopeUnlockKeyMonitor2.GetButtonController();
					kaleidxScopeUnlockKeyMonitor2.timer += Time.deltaTime;
					if (kaleidxScopeUnlockKeyMonitor2.timer >= 1f && !kaleidxScopeUnlockKeyMonitor2.canSkip)
					{
						kaleidxScopeUnlockKeyMonitor2.canSkip = true;
						buttonController.SetButtons(KaleidxScopeUnlockKeyButtonController.ButtonControlType.WindowIn);
					}
					if (!(kaleidxScopeUnlockKeyMonitor2.timer < 10f))
					{
						kaleidxScopeUnlockKeyMonitor2.GetKaleidxScopeDialog().PlayAnimation(KaleidxScopeDialog.AnimState.Out);
						buttonController.SetButtons(KaleidxScopeUnlockKeyButtonController.ButtonControlType.WindowOut);
						buttonController.SetAnimationActive(0);
						kaleidxScopeUnlockKeyMonitor2.showingWindow = false;
					}
				}
			}
			for (int k = 0; k < 2; k++)
			{
				KaleidxScopeUnlockKeyMonitor kaleidxScopeUnlockKeyMonitor3 = stateMachine.monitorList[k];
				if (kaleidxScopeUnlockKeyMonitor3.entry && !kaleidxScopeUnlockKeyMonitor3.showingWindow && kaleidxScopeUnlockKeyMonitor3.windowCoolDownTimer < 1f)
				{
					kaleidxScopeUnlockKeyMonitor3.windowCoolDownTimer += Time.deltaTime;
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
			KaleidxScopeUnlockKeyMonitor kaleidxScopeUnlockKeyMonitor = stateMachine.monitorList[0];
			KaleidxScopeUnlockKeyMonitor kaleidxScopeUnlockKeyMonitor2 = stateMachine.monitorList[1];
			if (kaleidxScopeUnlockKeyMonitor.showingWindowIndex >= kaleidxScopeUnlockKeyMonitor.getKeyDataList.Count && kaleidxScopeUnlockKeyMonitor2.showingWindowIndex >= kaleidxScopeUnlockKeyMonitor2.getKeyDataList.Count && !kaleidxScopeUnlockKeyMonitor.showingWindow)
			{
				return !kaleidxScopeUnlockKeyMonitor2.showingWindow;
			}
			return false;
		}

		private KaleidxScopeDialog.SpriteType ConvertKeyIdToSpriteType(int keyId)
		{
			KaleidxScopeDialog.SpriteType result = KaleidxScopeDialog.SpriteType.Kaleidx_01;
			KaleidxScopeCourseData kaleidxScopeCourseByKeyId = Singleton<DataManager>.Instance.GetKaleidxScopeCourseByKeyId(keyId);
			if (kaleidxScopeCourseByKeyId == null)
			{
				return KaleidxScopeDialog.SpriteType.Kaleidx_01;
			}
			int id = kaleidxScopeCourseByKeyId.gateName.id;
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(id);
			if (kaleidxScopeGate != null)
			{
				result = (KaleidxScopeDialog.SpriteType)kaleidxScopeGate.designDataId;
			}
			return result;
		}
	}

	public class TimeUp : StateBase<KaleidxScopeUnlockKeyState, StateType>
	{
		private float timer;

		private const float WaitTime = 1f;

		public TimeUp(KaleidxScopeUnlockKeyState _stateMachine, StateType _enumState)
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
				KaleidxScopeUnlockKeyMonitor kaleidxScopeUnlockKeyMonitor = stateMachine.monitorList[i];
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				foreach (KaleidxScopeKeyData getKeyData in kaleidxScopeUnlockKeyMonitor.getKeyDataList)
				{
					userData.AddKaleidxScopeKey(getKeyData.name.id);
				}
			}
			stateMachine.moveToNextProcess = true;
		}
	}

	public class Release : StateBase<KaleidxScopeUnlockKeyState, StateType>
	{
		public Release(KaleidxScopeUnlockKeyState _stateMachine, StateType _enumState)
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

	private List<KaleidxScopeUnlockKeyMonitor> monitorList = new List<KaleidxScopeUnlockKeyMonitor>();

	private ProcessDataContainer container;

	public bool moveToNextProcess { get; private set; }

	public void Initalize(List<KaleidxScopeUnlockKeyMonitor> _monitorList, ProcessDataContainer _container)
	{
		monitorList = _monitorList;
		container = _container;
		moveToNextProcess = false;
		ChangeState(new Fade(this, StateType.Fade));
	}

	private void ShowWaitWindowLower(int monitorIndex)
	{
		ProcessManager processManager = container.processManager;
		if (!processManager.IsOpening(monitorIndex, WindowPositionID.Lower))
		{
			processManager.EnqueueMessage(monitorIndex, WindowMessageID.PlayPreparationWait, WindowPositionID.Lower);
		}
	}

	private void HideWaitWindowLower(int monitorIndex)
	{
		ProcessManager processManager = container.processManager;
		if (processManager.IsOpening(monitorIndex, WindowPositionID.Lower))
		{
			processManager.CloseWindow(monitorIndex, WindowPositionID.Lower);
		}
	}
}
