using System.Collections.Generic;
using IO;
using MAI2.Util;
using MAI2System;
using Mai2.Mai2Cue;
using Manager;
using Process;
using UnityEngine;

public class InputtableFadeState : StateMachineBase<InputtableFadeState, InputtableFadeState.StateType>
{
	public enum StateType
	{
		FadeIn,
		Update,
		WaitLoad,
		FadeOut,
		Release
	}

	public class FadeIn : StateBase<InputtableFadeState, StateType>
	{
		public FadeIn(InputtableFadeState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			SoundManager.PlayBGM(Cue.BGM_KALEID_AFTER_PANDORA, 2);
			_ = Singleton<KaleidxScopeManager>.Instance.gateId;
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				stateMachine.isEntry[i] = userData.IsEntry;
				stateMachine.kaleidxPhase[i] = Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData);
				stateMachine.isInputtable[i] = stateMachine.isEntry[i] && stateMachine.kaleidxPhase[i] == KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate && Singleton<KaleidxScopeManager>.Instance.restLifeList[i] > 0;
				for (int j = 0; j < 8; j++)
				{
					MechaManager.LedIf[i].SetColorButton((byte)j, new Color32(0, 0, 0, byte.MaxValue));
				}
			}
			for (int k = 0; k < 2; k++)
			{
				KaleidxScopeFadeController kaleidxScopeFadeController = stateMachine.mainControllerList[k];
				KaleidxScopeSubFadeController kaleidxScopeSubFadeController = stateMachine.subControllerList[k];
				if (stateMachine.isInputtable[k])
				{
					kaleidxScopeFadeController.PlayAnimation(KaleidxScopeFadeController.AnimState.In_Hope);
				}
				else
				{
					kaleidxScopeFadeController.PlayAnimation(KaleidxScopeFadeController.AnimState.Idle_All);
					stateMachine.isFinishedFadeOut[k] = true;
				}
				kaleidxScopeSubFadeController.PlayAnimation(KaleidxScopeSubFadeController.AnimState.Black_in);
			}
		}

		public override void OnUpdate()
		{
			for (int i = 0; i < 2; i++)
			{
				if (!stateMachine.mainControllerList[i].PlayEnded() || !stateMachine.subControllerList[i].PlayEnded())
				{
					return;
				}
			}
			stateMachine.ChangeState(new Update(stateMachine, StateType.Update));
		}

		public override void OnExit()
		{
		}
	}

	public class Update : StateBase<InputtableFadeState, StateType>
	{
		private List<InputManager.TouchPanelArea> touchPanelAreas = new List<InputManager.TouchPanelArea>
		{
			InputManager.TouchPanelArea.C1,
			InputManager.TouchPanelArea.C2
		};

		private bool[] _isTouched = new bool[2];

		private bool timeUp;

		private const float MaxTime = 30f;

		private float timer;

		private bool isCountTimer;

		public Update(InputtableFadeState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			timeUp = false;
			isCountTimer = true;
			timer = 0f;
		}

		public override void OnUpdate()
		{
			if (isCountTimer && !timeUp)
			{
				timer += Time.deltaTime;
			}
			timeUp = timer >= 30f;
			for (int i = 0; i < 2; i++)
			{
				if (stateMachine.isInputtable[i])
				{
					UpdateTouchPanelInput(i);
				}
			}
			if (!timeUp || (timeUp && !isCountTimer))
			{
				for (int j = 0; j < 2; j++)
				{
					if (!stateMachine.isFinishedFadeOut[j] && stateMachine.mainControllerList[j].PlayEnded(KaleidxScopeFadeController.AnimState.TouchOut))
					{
						stateMachine.isFinishedFadeOut[j] = true;
					}
				}
				if (stateMachine.isFinishedFadeOut[0] && stateMachine.isFinishedFadeOut[1])
				{
					stateMachine.ChangeState(new WaitLoad(stateMachine, StateType.WaitLoad));
				}
				return;
			}
			for (int k = 0; k < 2; k++)
			{
				if (!_isTouched[k] && stateMachine.isInputtable[k])
				{
					_isTouched[k] = true;
					stateMachine.mainControllerList[k].PlayAnimation(KaleidxScopeFadeController.AnimState.TouchOut);
					SoundManager.PlaySE(Cue.SE_KALEID_AFTER_PANDORA, k);
				}
			}
			isCountTimer = false;
			timer = 0f;
		}

		public override void OnExit()
		{
		}

		private void UpdateTouchPanelInput(int monitorIndex)
		{
			if (_isTouched[monitorIndex])
			{
				return;
			}
			if (stateMachine.isEntry[monitorIndex] && stateMachine.kaleidxPhase[monitorIndex] == KaleidxScopeManager.KaleidxScopePhase.OpenHopeGate && Singleton<KaleidxScopeManager>.Instance.restLifeList[monitorIndex] > 0)
			{
				for (int i = 0; i < touchPanelAreas.Count; i++)
				{
					if (InputManager.GetTouchPanelAreaDown(monitorIndex, touchPanelAreas[i]))
					{
						_isTouched[monitorIndex] = true;
						stateMachine.mainControllerList[monitorIndex].PlayAnimation(KaleidxScopeFadeController.AnimState.TouchOut);
						SoundManager.PlaySE(Cue.SE_KALEID_AFTER_PANDORA, monitorIndex);
						break;
					}
				}
			}
			else
			{
				_isTouched[monitorIndex] = true;
			}
		}
	}

	public class WaitLoad : StateBase<InputtableFadeState, StateType>
	{
		public WaitLoad(InputtableFadeState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			stateMachine.ProcessingProcess();
		}

		public override void OnUpdate()
		{
		}

		public override void OnExit()
		{
		}
	}

	public class FadeOut : StateBase<InputtableFadeState, StateType>
	{
		private bool waitFrame = true;

		private bool _isLastTrackFade;

		public FadeOut(InputtableFadeState _stateMachine, StateType _enumState, bool isLastTrackFade = false)
			: base(_stateMachine, _enumState)
		{
			_isLastTrackFade = isLastTrackFade;
		}

		public override void OnEnter()
		{
			for (int i = 0; i < 2; i++)
			{
				stateMachine.mainControllerList[i].PlayAnimation(KaleidxScopeFadeController.AnimState.Out);
				stateMachine.subControllerList[i].PlayAnimation(KaleidxScopeSubFadeController.AnimState.Black_out);
			}
		}

		public override void OnUpdate()
		{
			if (waitFrame)
			{
				waitFrame = false;
				return;
			}
			for (int i = 0; i < 2; i++)
			{
				if (!stateMachine.mainControllerList[i].PlayEnded() || !stateMachine.subControllerList[i].PlayEnded())
				{
					return;
				}
			}
			stateMachine.ChangeState(new Release(stateMachine, StateType.Release));
		}

		public override void OnExit()
		{
			stateMachine.canRelease = true;
		}
	}

	public class Release : StateBase<InputtableFadeState, StateType>
	{
		public Release(InputtableFadeState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
		}

		public override void OnUpdate()
		{
		}

		public override void OnExit()
		{
		}
	}

	private List<KaleidxScopeFadeController> mainControllerList = new List<KaleidxScopeFadeController>();

	private List<KaleidxScopeSubFadeController> subControllerList = new List<KaleidxScopeSubFadeController>();

	private ProcessDataContainer container;

	protected ProcessBase fromProcess;

	protected ProcessBase toProcess;

	protected bool isAddProcess;

	public bool[] isEntry = new bool[2];

	public bool[] isInputtable = new bool[2];

	public bool[] isFinishedFadeOut = new bool[2];

	public KaleidxScopeManager.KaleidxScopePhase[] kaleidxPhase = new KaleidxScopeManager.KaleidxScopePhase[2];

	public bool canRelease { get; private set; }

	public void Initalize(ProcessDataContainer _container, ProcessBase _fromProcess, ProcessBase _toProcess, List<KaleidxScopeFadeController> _mainControllerList, List<KaleidxScopeSubFadeController> _subControllerList)
	{
		container = _container;
		mainControllerList = _mainControllerList;
		subControllerList = _subControllerList;
		fromProcess = _fromProcess;
		toProcess = _toProcess;
		canRelease = false;
		ChangeState(new FadeIn(this, StateType.FadeIn));
	}

	public void ProcessingProcess()
	{
		if (!isAddProcess)
		{
			if (fromProcess != null)
			{
				container.processManager.ReleaseProcess(fromProcess);
			}
			SystemConfig.unloadUnusedAndGC();
			if (toProcess != null)
			{
				container.processManager.AddProcess(toProcess, 20);
			}
			isAddProcess = true;
		}
	}
}
