using MAI2.Util;
using Manager;
using UnityEngine;

namespace Monitor
{
	public class AdvertiseMonitor : MonitorBase
	{
		private CanvasGroup _titleObject;

		[SerializeField]
		private LogoObj _logoObj;

		[SerializeField]
		private Animator _logoAnimator;

		[SerializeField]
		private Animator _titleAnimator;

		[SerializeField]
		private GameObject _eventModeObject;

		[SerializeField]
		private TournamentInfo _tournamentInfo;

		[SerializeField]
		private Animator _bpmAnimator;

		[SerializeField]
		private Animator _bpmCharaAnimator;

		[SerializeField]
		private BGController _commonBG;

		[SerializeField]
		private BGController _festaBG;

		[SerializeField]
		private GameObject _festaAdvertiseSub;

		[SerializeField]
		private GameObject _festaAdvertiseFestaOpen;

		[SerializeField]
		private FestaAdvertiseSubController festaAdvertiseSubController;

		[SerializeField]
		private FestaAdvertiseSubTransitionController subTransitionController;

		public override void Initialize(int monIndex, bool active)
		{
			base.Initialize(monIndex, active);
			_logoObj.SetMonitorIndex(monIndex);
			_tournamentInfo.SetInit();
			SetFestaBGActive(Singleton<FestaManager>.Instance.IsFestaAppearance());
		}

		public override void ViewUpdate()
		{
		}

		public bool IsLogoAnimationEnd()
		{
			AnimatorStateInfo currentAnimatorStateInfo = _logoAnimator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.shortNameHash == AnimDefine.AnimInOutHash)
			{
				return currentAnimatorStateInfo.normalizedTime >= 1f;
			}
			return false;
		}

		public bool IsTitleAnimationEnd()
		{
			AnimatorStateInfo currentAnimatorStateInfo = _titleAnimator.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.shortNameHash == AnimDefine.AnimInOutHash)
			{
				return currentAnimatorStateInfo.normalizedTime >= 1f;
			}
			return false;
		}

		public void PlayTitleLogo()
		{
			_eventModeObject.SetActive(GameManager.IsEventMode);
			_titleAnimator.SetTrigger(AnimDefine.AnimInOutHash);
		}

		public void PlayLogo()
		{
			_eventModeObject.SetActive(GameManager.IsEventMode);
			_logoAnimator.SetTrigger(AnimDefine.AnimInOutHash);
		}

		public void AllStop()
		{
			_logoAnimator.SetTrigger(AnimDefine.AnimIdleHash);
			_titleAnimator.SetTrigger(AnimDefine.AnimIdleHash);
		}

		public void SetAnimeBPM(int bpm)
		{
			if (!(_bpmAnimator == null) && !(_bpmCharaAnimator == null))
			{
				float speed = (float)bpm / 60f;
				_bpmAnimator.speed = speed;
				_bpmAnimator.Play("loop", 0, 0f);
				_bpmCharaAnimator.speed = speed;
				_bpmCharaAnimator.Play("TitleLoop", 0, 0f);
			}
		}

		public void SetFestaBGActive(bool isFestaActive)
		{
			_festaBG.gameObject.SetActive(isFestaActive);
			_commonBG.gameObject.SetActive(!isFestaActive);
			if (isFestaActive)
			{
				_festaBG.Initialize();
			}
			else
			{
				_commonBG.Initialize();
			}
			_festaAdvertiseSub.SetActive(isFestaActive);
			_festaAdvertiseFestaOpen.SetActive(isFestaActive);
		}

		public FestaAdvertiseSubController GetFestaSubController()
		{
			return festaAdvertiseSubController;
		}

		public FestaAdvertiseSubTransitionController GetSubTransitionController()
		{
			return subTransitionController;
		}
	}
}
