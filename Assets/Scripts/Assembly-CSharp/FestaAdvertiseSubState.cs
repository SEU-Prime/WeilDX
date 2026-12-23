using System.Collections.Generic;
using Monitor;
using Process;
using UnityEngine;

public class FestaAdvertiseSubState : StateMachineBase<FestaAdvertiseSubState, FestaAdvertiseSubState.StateType>
{
	public enum StateType
	{
		PLayLoopAnim,
		OpenFesta,
		JackingSideInfo,
		Transition
	}

	public class PLayLoopAnim : StateBase<FestaAdvertiseSubState, StateType>
	{
		public PLayLoopAnim(FestaAdvertiseSubState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < stateMachine.monitorList.Count; i++)
			{
				stateMachine.monitorList[i].GetFestaSubController().PlayAnimation(FestaAdvertiseSubController.AnimState.Loop);
			}
		}

		public override void OnUpdate()
		{
			stateMachine.ChangeState(new OpenFesta(stateMachine, StateType.OpenFesta));
		}

		public override void OnExit()
		{
		}
	}

	public class OpenFesta : StateBase<FestaAdvertiseSubState, StateType>
	{
		private float waitTime = 7f;

		public OpenFesta(FestaAdvertiseSubState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < stateMachine.monitorList.Count; i++)
			{
				stateMachine.monitorList[i].GetFestaSubController().ChangeSubInfo(FestaAdvertiseSubController.SubInfoType.OpenFesta);
			}
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			else
			{
				stateMachine.ChangeState(new Transition(stateMachine, StateType.Transition, Transition.NextInfoType.JackingSide));
			}
		}

		public override void OnExit()
		{
		}
	}

	public class JackingSideInfo : StateBase<FestaAdvertiseSubState, StateType>
	{
		private float waitTime = 7f;

		public JackingSideInfo(FestaAdvertiseSubState _stateMachine, StateType _enumState)
			: base(_stateMachine, _enumState)
		{
		}

		public override void OnEnter()
		{
			for (int i = 0; i < stateMachine.monitorList.Count; i++)
			{
				FestaAdvertiseSubController festaSubController = stateMachine.monitorList[i].GetFestaSubController();
				switch (i)
				{
				case 0:
					festaSubController.ChangeSubInfo(FestaAdvertiseSubController.SubInfoType.JackingSide);
					break;
				case 1:
					festaSubController.ChangeSubInfo(FestaAdvertiseSubController.SubInfoType.JackingGauge);
					break;
				}
			}
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
			}
			else
			{
				stateMachine.ChangeState(new Transition(stateMachine, StateType.Transition, Transition.NextInfoType.OpenFesta));
			}
		}

		public override void OnExit()
		{
		}
	}

	public class Transition : StateBase<FestaAdvertiseSubState, StateType>
	{
		public enum NextInfoType
		{
			OpenFesta,
			JackingSide,
			Max
		}

		private float waitTime = 37f / 60f;

		private NextInfoType nextInfoType;

		public Transition(FestaAdvertiseSubState _stateMachine, StateType _enumState, NextInfoType _nextInfoType)
			: base(_stateMachine, _enumState)
		{
			nextInfoType = _nextInfoType;
		}

		public override void OnEnter()
		{
			for (int i = 0; i < stateMachine.monitorList.Count; i++)
			{
				stateMachine.monitorList[i].GetSubTransitionController().PlayAnimation(FestaAdvertiseSubTransitionController.AnimState.Play);
			}
		}

		public override void OnUpdate()
		{
			if (waitTime > 0f)
			{
				waitTime -= Time.deltaTime;
				return;
			}
			switch (nextInfoType)
			{
			case NextInfoType.OpenFesta:
				stateMachine.ChangeState(new OpenFesta(stateMachine, StateType.OpenFesta));
				break;
			case NextInfoType.JackingSide:
				stateMachine.ChangeState(new JackingSideInfo(stateMachine, StateType.JackingSideInfo));
				break;
			}
		}

		public override void OnExit()
		{
		}
	}

	private List<AdvertiseMonitor> monitorList = new List<AdvertiseMonitor>();

	public void Initalize(List<AdvertiseMonitor> _monitorList, ProcessDataContainer _container)
	{
		monitorList = _monitorList;
		ChangeState(new PLayLoopAnim(this, StateType.PLayLoopAnim));
	}
}
