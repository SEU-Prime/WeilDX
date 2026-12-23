using System.Collections.Generic;
using MAI2.Util;
using MAI2System;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Process;

public class KaleidxScopeFadeState : StateMachineBase<KaleidxScopeFadeState, KaleidxScopeFadeState.StateType>
{
	public enum StateType
	{
		FadeIn,
		WaitLoad,
		FadeOut,
		Release
	}

	public class FadeIn : StateBase<KaleidxScopeFadeState, StateType>
	{
		public FadeIn(KaleidxScopeFadeState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			int gateId = Singleton<KaleidxScopeManager>.Instance.gateId;
			for (int i = 0; i < 2; i++)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
				stateMachine.isEntry[i] = userData.IsEntry;
				stateMachine.kaleidxPhase[i] = Singleton<KaleidxScopeManager>.Instance.GetUserKaleidxScopePhase(userData);
				if (stateMachine.kaleidxPhase[i] == KaleidxScopeManager.KaleidxScopePhase.AllClear)
				{
					if (!Singleton<KaleidxScopeManager>.Instance.watchedBackGroundSwitchingScene[i])
					{
						stateMachine.kaleidxPhase[i] = KaleidxScopeManager.KaleidxScopePhase.LastBoss;
					}
				}
				else if (stateMachine.kaleidxPhase[i] == KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared && !Singleton<KaleidxScopeManager>.Instance.watchedBackGroundSwitchingScene[i])
				{
					stateMachine.kaleidxPhase[i] = KaleidxScopeManager.KaleidxScopePhase.FoundCenterTower;
				}
			}
			bool flag = false;
			for (int j = 0; j < 2; j++)
			{
				int num = j;
				if (!stateMachine.isEntry[j])
				{
					num = ((j == 0) ? 1 : 0);
				}
				if (Singleton<KaleidxScopeManager>.Instance.IsExTrack && !Singleton<KaleidxScopeManager>.Instance.IsExTrackPlayed)
				{
					flag = true;
					stateMachine.mainControllerList[j].PlayAnimation(KaleidxScopeFadeController.AnimState.ED_in);
					stateMachine.subControllerList[j].PlayAnimation(KaleidxScopeSubFadeController.AnimState.ED_in);
					continue;
				}
				KaleidxScopeFadeController kaleidxScopeFadeController = stateMachine.mainControllerList[j];
				KaleidxScopeSubFadeController kaleidxScopeSubFadeController = stateMachine.subControllerList[j];
				if (Singleton<KaleidxScopeManager>.Instance.IsBlackOutFade)
				{
					kaleidxScopeFadeController.PlayAnimation(KaleidxScopeFadeController.AnimState.Black_in);
					kaleidxScopeSubFadeController.PlayAnimation(KaleidxScopeSubFadeController.AnimState.Black_in);
					continue;
				}
				KaleidxScopeFadeController.SpriteType spriteType = KaleidxScopeFadeController.ConvertgateIdToSpriteType(gateId);
				KaleidxScopeFadeController.BackGroundType backGroundType = KaleidxScopeFadeController.ConvertPhaseIdToBackGroundType(stateMachine.kaleidxPhase[num]);
				kaleidxScopeFadeController.SetSpriteType(spriteType);
				kaleidxScopeFadeController.SetBackGroundType(backGroundType);
				kaleidxScopeFadeController.PlayAnimation(KaleidxScopeFadeController.AnimState.In);
				KaleidxScopeSubFadeController.SpriteType spriteType2 = KaleidxScopeSubFadeController.ConvertgateIdToSpriteType(gateId);
				KaleidxScopeSubFadeController.BackGroundType backGroundType2 = KaleidxScopeSubFadeController.ConvertPhaseIdToBackGroundType(stateMachine.kaleidxPhase[num]);
				kaleidxScopeSubFadeController.SetSpriteType(spriteType2);
				kaleidxScopeSubFadeController.SetBackGroundType(backGroundType2);
				kaleidxScopeSubFadeController.PlayAnimation(KaleidxScopeSubFadeController.AnimState.In);
			}
			if (Singleton<KaleidxScopeManager>.Instance.IsBlackOutFade)
			{
				Singleton<KaleidxScopeManager>.Instance.IsBlackOutFade = false;
			}
			if (flag)
			{
				for (int k = 0; k < 2; k++)
				{
					SoundManager.PlaySE(Cue.SE_KALEID_THANK_YOU_FOR_PLAYING, k);
				}
				Singleton<KaleidxScopeManager>.Instance.SetIsExTrackPlayed(isExTrack: true);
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
			stateMachine.ChangeState(new WaitLoad(stateMachine, StateType.WaitLoad));
		}

		public override void OnExit()
		{
		}
	}

	public class WaitLoad : StateBase<KaleidxScopeFadeState, StateType>
	{
		public WaitLoad(KaleidxScopeFadeState _stateMachine, StateType _enumState)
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

	public class FadeOut : StateBase<KaleidxScopeFadeState, StateType>
	{
		private bool waitFrame = true;

		private bool _isLastTrackFade;

		public FadeOut(KaleidxScopeFadeState _stateMachine, StateType _enumState, bool isLastTrackFade = false)
			: base(_stateMachine, _enumState)
		{
			_isLastTrackFade = isLastTrackFade;
		}

		public override void OnEnter()
		{
			KaleidxScopeFadeController.AnimState animState = ((!_isLastTrackFade) ? KaleidxScopeFadeController.AnimState.Out : KaleidxScopeFadeController.AnimState.Out_02);
			for (int i = 0; i < 2; i++)
			{
				if (Singleton<KaleidxScopeManager>.Instance.IsExTrack)
				{
					stateMachine.mainControllerList[i].PlayAnimation(KaleidxScopeFadeController.AnimState.ED_out);
					stateMachine.subControllerList[i].PlayAnimation(KaleidxScopeSubFadeController.AnimState.ED_out);
					continue;
				}
				if (_isLastTrackFade && Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Boss))
				{
					animState = KaleidxScopeFadeController.AnimState.Out_03;
				}
				stateMachine.mainControllerList[i].PlayAnimation(animState);
				stateMachine.subControllerList[i].PlayAnimation(KaleidxScopeSubFadeController.AnimState.Out);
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

	public class Release : StateBase<KaleidxScopeFadeState, StateType>
	{
		public Release(KaleidxScopeFadeState _stateMachine, StateType _enumState)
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

	protected bool isReleaseCustomMaterial = true;

	protected bool isAddProcess;

	public bool[] isEntry = new bool[2];

	public KaleidxScopeManager.KaleidxScopePhase[] kaleidxPhase = new KaleidxScopeManager.KaleidxScopePhase[2];

	public bool canRelease { get; private set; }

	public void Initalize(ProcessDataContainer _container, ProcessBase _fromProcess, ProcessBase _toProcess, List<KaleidxScopeFadeController> _mainControllerList, List<KaleidxScopeSubFadeController> _subControllerList, bool _isReleaseCustomMaterial)
	{
		container = _container;
		mainControllerList = _mainControllerList;
		subControllerList = _subControllerList;
		fromProcess = _fromProcess;
		toProcess = _toProcess;
		isReleaseCustomMaterial = _isReleaseCustomMaterial;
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
			if (isReleaseCustomMaterial)
			{
				CustomMaterial.RemoveAll();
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
