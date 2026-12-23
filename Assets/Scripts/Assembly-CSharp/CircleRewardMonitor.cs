using System;
using System.Collections.Generic;
using DB;
using IO;
using MAI2.Util;
using Mai2.Voice_000001;
using Manager;
using Manager.MaiStudio;
using TMPro;
using UnityEngine;

public class CircleRewardMonitor : MonitorBase
{
	[SerializeField]
	private CollectionGetButtonController _buttonController;

	[SerializeField]
	private AnimationParts _bgAnimator;

	[SerializeField]
	private CollectionGetList _list;

	[SerializeField]
	private AnimationParts _messageAnimator;

	[SerializeField]
	private TextMeshProUGUI _message;

	[SerializeField]
	private TextMeshProUGUI _seasonText;

	[SerializeField]
	private TextMeshProUGUI _titleLavelText;

	[SerializeField]
	private CanvasGroup _blur;

	public List<WindowMessageID> _windowMessageList = new List<WindowMessageID>();

	private bool _isFirstInfo;

	private uint _infoTimer;

	public override void Initialize(int monIndex, bool active)
	{
		base.Initialize(monIndex, active);
		_titleLavelText.SetText(CircleTextID.CircleReward_TitleText.GetName());
		if (IsActive())
		{
			MechaManager.LedIf[monIndex].ButtonLedReset();
		}
		if (active)
		{
			_buttonController.Initialize(monIndex);
			SetVisibleBlur(!active);
		}
		SetVisible(active);
	}

	public void SetFixedWindowMessage(string message)
	{
		_message.text = message;
	}

	public void SetYearMonthText(int year, int month)
	{
		_seasonText.text = string.Format(CircleTextID.CircleReward_YearMonth.GetName(), year, month);
	}

	protected override void SetVisible(bool isActive)
	{
		Main.alpha = (isActive ? 1f : 0f);
		Sub.alpha = (isActive ? 1f : 0f);
	}

	public void StartAnimation(Action next, List<CirclePointRewardExData> circlePointRewardExDatas)
	{
		if (!_list.PrepareCircleReward(monitorIndex, circlePointRewardExDatas))
		{
			return;
		}
		UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
		if (userData.NewCirclePointRewardMile > 0 && !userData.Detail.ContentBit.IsFlagOn(ContentBitID.FirstGetMile))
		{
			_windowMessageList.Add(WindowMessageID.GetMileFirst);
			_isFirstInfo = true;
		}
		SoundManager.PlayVoice(Cue.VO_000155, base.MonitorIndex);
		_bgAnimator.Play("In", delegate
		{
			_messageAnimator.Play("In", delegate
			{
				_list.PrepareAddAnimation(next);
			});
		});
	}

	public void SetActiveButton()
	{
		_buttonController.SetVisible(true, default(int));
	}

	public void SetButtonAnimationActive()
	{
		_buttonController.SetAnimationActive(0);
	}

	public bool IsCloseInfo()
	{
		return _infoTimer == 0;
	}

	public bool IsActiveInfo()
	{
		return _isFirstInfo;
	}

	public void SetActiveInfo(bool isActive)
	{
		_isFirstInfo = isActive;
	}

	public void SetInfoTimer(uint timer)
	{
		_infoTimer = timer;
	}

	public override void ViewUpdate()
	{
		if (_infoTimer != 0)
		{
			_infoTimer--;
		}
		_list.PlayAddAnimation((float)GameManager.GetGameMSecAdd() / 1000f);
	}

	public void SetVisibleBlur(bool isActive)
	{
		_blur.alpha = (isActive ? 1f : 0f);
	}
}
