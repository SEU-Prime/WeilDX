public class StateBase<T1, T2> where T1 : StateMachineBase<T1, T2>
{
	protected T1 stateMachine;

	private T2 enumState;

	public StateBase(T1 _stateMachine, T2 _enumState)
	{
		stateMachine = _stateMachine;
		enumState = _enumState;
	}

	public virtual void OnEnter()
	{
	}

	public virtual void OnUpdateInput()
	{
	}

	public virtual void OnUpdate()
	{
	}

	public virtual void OnExit()
	{
	}

	public T2 GetCurrentState()
	{
		return enumState;
	}
}
