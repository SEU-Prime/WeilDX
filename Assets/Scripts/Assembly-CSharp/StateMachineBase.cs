using UnityEngine;

public class StateMachineBase<T1, T2> : MonoBehaviour where T1 : StateMachineBase<T1, T2>
{
	private StateBase<T1, T2> currentState;

	private StateBase<T1, T2> nextState;

	public bool manualUpdate { get; set; }

	public bool ChangeState(StateBase<T1, T2> _nextState)
	{
		if (_nextState == null)
		{
			return false;
		}
		nextState = _nextState;
		return true;
	}

	private void Update()
	{
		if (!manualUpdate)
		{
			UpdateProcess();
		}
	}

	private void UpdateProcess()
	{
		if (nextState != null)
		{
			if (currentState != null)
			{
				currentState.OnExit();
			}
			currentState = nextState;
			currentState.OnEnter();
			nextState = null;
		}
		if (currentState != null)
		{
			currentState.OnUpdateInput();
			currentState.OnUpdate();
		}
	}

	public T2 GetCurrentState()
	{
		if (currentState != null)
		{
			return currentState.GetCurrentState();
		}
		return default(T2);
	}

	public void ManualUpdate()
	{
		if (manualUpdate)
		{
			UpdateProcess();
		}
	}
}
