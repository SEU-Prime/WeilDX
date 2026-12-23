using Monitor;
using UnityEngine;

namespace Process
{
	public class RetryWaitProcess : ProcessBase
	{
		public enum RetryWaitSequence
		{
			Wait,
			Release
		}

		private RetryWaitSequence _state;

		private int _count;

		private RetryWaitMonitor[] _monitors;

		public RetryWaitProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			GameObject prefs = Resources.Load<GameObject>("Process/RetryWait/RetryWaitProcess");
			_monitors = new RetryWaitMonitor[2]
			{
				CreateInstanceAndSetParent(prefs, container.LeftMonitor).GetComponent<RetryWaitMonitor>(),
				CreateInstanceAndSetParent(prefs, container.RightMonitor).GetComponent<RetryWaitMonitor>()
			};
			for (int i = 0; i < _monitors.Length; i++)
			{
				_monitors[i].Initialize(i, active: true);
			}
		}

		public override void OnUpdate()
		{
			if (_state != 0)
			{
				_ = 1;
				return;
			}
			_count++;
			if (_count >= 15)
			{
				container.processManager.AddProcess(new GameProcess(container), 50);
				container.processManager.ReleaseProcess(this);
				_state = RetryWaitSequence.Release;
			}
		}

		public override void OnLateUpdate()
		{
		}

		public override void OnRelease()
		{
			for (int i = 0; i < _monitors.Length; i++)
			{
				if (_monitors[i] != null)
				{
					Object.Destroy(_monitors[i].gameObject);
				}
			}
		}
	}
}
