using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;

namespace Monitor
{
	public class QuickRetry
	{
		private int _monitorIndex;

		private double _pushTimer;

		private const double PushTime = 2000.0;

		private const double WaitTime = 500.0;

		private int _pushPhase;

		private bool _execQuickRetry;

		public void Initialize(int monitorIndex)
		{
			_monitorIndex = monitorIndex;
			_pushTimer = 0.0;
			_pushPhase = -1;
			_execQuickRetry = false;
		}

		public virtual void Execute()
		{
			if (_execQuickRetry)
			{
				return;
			}
			bool flag = IsQuickRetryEnable();
			if (InputManager.GetButtonPush(_monitorIndex, InputManager.ButtonSetting.Button03) && InputManager.GetButtonPush(_monitorIndex, InputManager.ButtonSetting.Button04) && InputManager.GetButtonPush(_monitorIndex, InputManager.ButtonSetting.Button05) && InputManager.GetButtonPush(_monitorIndex, InputManager.ButtonSetting.Button06) && Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetTheoryAchivement() != 0m && !Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsAllJudged() && flag)
			{
				_pushTimer += GameManager.GetGameMSecAddD();
				if (_pushTimer >= 500.0)
				{
					double num = _pushTimer - 500.0;
					if (_pushPhase < (int)(num / 1000.0))
					{
						_pushPhase = (int)(num / 1000.0);
						SoundManager.PlayGameSE(Cue.SE_SYS_COUNT, _monitorIndex, 1f);
						int pushPhase = _pushPhase;
					}
					if (2000.0 <= num)
					{
						_execQuickRetry = true;
						Singleton<GamePlayManager>.Instance.SetQuickRetryFrag(flag: true);
					}
				}
			}
			else
			{
				ResetPhase();
			}
			_ = _execQuickRetry;
		}

		public void ResetPhase()
		{
			_pushTimer = 0.0;
			_pushPhase = -1;
		}

		private bool IsQuickRetryEnable()
		{
			bool result = false;
			if (GameManager.IsFreedomMode && GameManager.GetFreedomModeMSec() > 0 && !GameManager.IsUtage)
			{
				result = true;
			}
			return result;
		}

		public int GetPushPhase()
		{
			return _pushPhase;
		}
	}
}
