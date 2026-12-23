using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using UnityEngine;

namespace Monitor
{
	public class TrackSkip : MonoBehaviour
	{
		private int _monitorIndex;

		private Animator _anim;

		private double _pushTimer;

		private const double PushTime = 3000.0;

		private const double WaitTime = 500.0;

		private int _pushPhase;

		private int _myBest;

		private int _rivalBest;

		private bool _execTrackSkip;

		private string _animNameLoop = "In_Loop_CHN";

		public static float AnimationSpeed { get; } = 1f;


		private void Awake()
		{
			_anim = base.gameObject.GetComponent<Animator>();
			_anim.speed = AnimationSpeed;
			base.gameObject.SetActive(value: false);
		}

		public void Initialize(int monitorIndex, int myBest, int rivalBest)
		{
			_monitorIndex = monitorIndex;
			_pushTimer = 0.0;
			_pushPhase = -1;
			_execTrackSkip = false;
			_myBest = myBest;
			_rivalBest = rivalBest;
			base.gameObject.SetActive(value: false);
			if (GameManager.IsCourseMode && Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).UserOption.TrackSkip != 0)
			{
				Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).UserOption.TrackSkip = OptionTrackskipID.Push;
			}
		}

		public virtual void Execute()
		{
			if (_execTrackSkip)
			{
				return;
			}
			bool flag = IsTrackSkipEnable();
			bool flag2 = IsPushButtonTrackSkipEnable();
			switch (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).UserOption.TrackSkip)
			{
			case OptionTrackskipID.Push:
				if (InputManager.GetButtonPush(_monitorIndex, InputManager.ButtonSetting.Button02) && InputManager.GetButtonPush(_monitorIndex, InputManager.ButtonSetting.Button03) && InputManager.GetButtonPush(_monitorIndex, InputManager.ButtonSetting.Button06) && InputManager.GetButtonPush(_monitorIndex, InputManager.ButtonSetting.Button07) && Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetTheoryAchivement() != 0m && !Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsAllJudged() && flag2)
				{
					_pushTimer += GameManager.GetGameMSecAddD();
					if (_pushTimer >= 500.0)
					{
						double num = _pushTimer - 500.0;
						int num2 = (int)(num / 1000.0);
						if (_pushPhase < num2)
						{
							_pushPhase = num2;
							SoundManager.PlayGameSE(Cue.SE_SYS_COUNT, _monitorIndex, 1f);
							int pushPhase = _pushPhase;
						}
						if (3000.0 <= num)
						{
							_execTrackSkip = true;
							Singleton<GamePlayManager>.Instance.SetTrackSkipFlag(_monitorIndex);
						}
					}
				}
				else
				{
					ResetPhase();
				}
				break;
			case OptionTrackskipID.AutoS:
				if (101.0m - (decimal)MusicClearrankID.Rank_S.GetAchvement() / 10000m - Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetTheoryAchivementDiff() < 0m && flag)
				{
					_execTrackSkip = true;
					Singleton<GamePlayManager>.Instance.SetTrackSkipFlag(_monitorIndex);
				}
				break;
			case OptionTrackskipID.AutoSS:
				if (101.0m - (decimal)MusicClearrankID.Rank_SS.GetAchvement() / 10000m - Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetTheoryAchivementDiff() < 0m && flag)
				{
					_execTrackSkip = true;
					Singleton<GamePlayManager>.Instance.SetTrackSkipFlag(_monitorIndex);
				}
				break;
			case OptionTrackskipID.AutoSSS:
				if (101.0m - (decimal)MusicClearrankID.Rank_SSS.GetAchvement() / 10000m - Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetTheoryAchivementDiff() < 0m && flag)
				{
					_execTrackSkip = true;
					Singleton<GamePlayManager>.Instance.SetTrackSkipFlag(_monitorIndex);
				}
				break;
			case OptionTrackskipID.AutoBest:
				if (101.0m - (decimal)_myBest / 10000m - Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetTheoryAchivementDiff() < 0m && flag)
				{
					_execTrackSkip = true;
					Singleton<GamePlayManager>.Instance.SetTrackSkipFlag(_monitorIndex);
				}
				break;
			case OptionTrackskipID.AutoRivalScore:
				if (101.0m - (decimal)_rivalBest / 10000m - Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).GetTheoryAchivementDiff() < 0m && flag)
				{
					_execTrackSkip = true;
					Singleton<GamePlayManager>.Instance.SetTrackSkipFlag(_monitorIndex);
				}
				break;
			case OptionTrackskipID.AutoLife300:
			case OptionTrackskipID.AutoLife100:
			case OptionTrackskipID.AutoLife50:
			case OptionTrackskipID.AutoLife10:
			case OptionTrackskipID.AutoLife1:
				if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsTrackSkip && flag)
				{
					_execTrackSkip = true;
				}
				break;
			}
			if (_execTrackSkip)
			{
				PlayAnim();
			}
		}

		public void ResetPhase()
		{
			_pushTimer = 0.0;
			_pushPhase = -1;
		}

		private bool IsTrackSkipEnable()
		{
			if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsChallenge)
			{
				return false;
			}
			if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsCourse)
			{
				return false;
			}
			if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsKaleidxScope)
			{
				return false;
			}
			if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsExTrack)
			{
				return false;
			}
			return true;
		}

		private bool IsPushButtonTrackSkipEnable()
		{
			if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsChallenge)
			{
				return false;
			}
			if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsCourse)
			{
				if (Singleton<CourseManager>.Instance.GetCourseData() != null && Singleton<CourseManager>.Instance.GetCourseData().courseMode.id != 2 && Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).Life == 0)
				{
					return true;
				}
				return false;
			}
			if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsKaleidxScope)
			{
				return false;
			}
			if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsExTrack)
			{
				return false;
			}
			return true;
		}

		public int GetPushPhase()
		{
			return _pushPhase;
		}

		private void PlayAnim()
		{
			SoundManager.PlaySE(Cue.SE_GAME_TRACK_SKIP, _monitorIndex);
			base.gameObject.SetActive(value: true);
			_anim.Play(_animNameLoop);
		}
	}
}
