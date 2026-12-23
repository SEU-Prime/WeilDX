using System.Collections;
using Mai2.Mai2Cue;
using Mai2.Voice_Partner_000001;
using Manager;
using Monitor.LoginBonus;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;

public class ShopPartnerGetWindow : EventWindowBase
{
	public enum State
	{
		Idle,
		FadeInEnter,
		FadeInLoop,
		FadeInEnd,
		WaitEnter,
		WaitLoop,
		WaitEnd,
		FadeOutEnter,
		FadeOutLoop,
		FadeOutEnd
	}

	[SerializeField]
	private RewardDetail rewardDetail;

	[SerializeField]
	private PlayableDirector playableDirector;

	[SerializeField]
	private Transform partnerRoot;

	[SerializeField]
	private TextMeshProUGUI partnerName;

	private State state;

	private int partnerId;

	private int naviCharaId;

	private int monitorId;

	private NavigationCharacter navigationCharacter;

	private float timer;

	private const float PlayPartnerVoiceWaitTime = 1.5f;

	private const float PlayPartnerDefaultAnimWaitTime = 1f;

	private void Awake()
	{
		state = State.Idle;
		partnerId = 0;
		naviCharaId = 0;
		timer = 0f;
	}

	private void Update()
	{
		switch (state)
		{
		case State.FadeInEnter:
			FadeInEnterProcess();
			break;
		case State.FadeInLoop:
			FadeInLoopProcess();
			break;
		case State.FadeInEnd:
			FadeInEndProcess();
			break;
		case State.WaitEnter:
			WaitEnterProcess();
			break;
		case State.WaitLoop:
			WaitLoopProcess();
			break;
		case State.WaitEnd:
			WaitEndProcess();
			break;
		case State.FadeOutEnter:
			FadeOutEnterProcess();
			break;
		case State.FadeOutLoop:
			FadeOutLoopProcess();
			break;
		case State.FadeOutEnd:
			FadeOutEndProcess();
			break;
		case State.Idle:
			break;
		}
	}

	public void Initalize(int _naviCharaId, int _partnerId, string _partnerName, int _monitorid)
	{
		state = State.Idle;
		naviCharaId = _naviCharaId;
		partnerId = _partnerId;
		monitorId = _monitorid;
		partnerName.text = _partnerName;
		timer = 0f;
		if (navigationCharacter != null)
		{
			Object.Destroy(navigationCharacter.gameObject);
		}
		NavigationCharacter component = AssetManager.Instance().GetNaviCharaPrefab(naviCharaId).GetComponent<NavigationCharacter>();
		navigationCharacter = Object.Instantiate(component, partnerRoot);
		playableDirector.extrapolationMode = DirectorWrapMode.Hold;
		playableDirector.time = 0.0;
	}

	public void SetVisable(bool visable)
	{
		base.gameObject.SetActive(visable);
	}

	public void ChangeState(State nextState)
	{
		state = nextState;
	}

	public State GetCurrentState()
	{
		return state;
	}

	public void SetNaviCharaId(int id)
	{
		naviCharaId = id;
	}

	public void SetMonitorId(int id)
	{
		monitorId = id;
	}

	public int GetPartnerId()
	{
		return partnerId;
	}

	private void FadeInEnterProcess()
	{
		rewardDetail.Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
		rewardDetail.SetActiveCloseButton(isActive: false);
		playableDirector.time = 0.0;
		SoundManager.PlaySE(Mai2.Mai2Cue.Cue.JINGLE_CHARA_GET, monitorId);
		SoundManager.SetPartnerVoiceCue(monitorId, partnerId);
		StartCoroutine(PlayPartnerVoice(monitorId));
		timer = 5f;
		state = State.FadeInLoop;
	}

	private void FadeInLoopProcess()
	{
		if (timer <= 0f)
		{
			state = State.FadeInEnd;
			return;
		}
		timer -= Time.deltaTime;
		playableDirector.time += Time.deltaTime;
		if (playableDirector.time > 5.0)
		{
			playableDirector.time = 5.0;
		}
	}

	private void FadeInEndProcess()
	{
		state = State.WaitEnter;
	}

	private void WaitEnterProcess()
	{
		timer = 10f;
		state = State.WaitLoop;
	}

	private void WaitLoopProcess()
	{
		if (timer <= 0f)
		{
			state = State.WaitEnd;
		}
		else
		{
			timer -= Time.deltaTime;
		}
	}

	private void WaitEndProcess()
	{
		playableDirector.initialTime = 5.0;
		playableDirector.Play();
		state = State.FadeOutEnter;
	}

	private void FadeOutEnterProcess()
	{
		state = State.FadeOutLoop;
	}

	private void FadeOutLoopProcess()
	{
		if (playableDirector.time >= playableDirector.duration)
		{
			state = State.FadeOutEnd;
		}
	}

	private void FadeOutEndProcess()
	{
	}

	public IEnumerator PlayPartnerVoice(int monitorId)
	{
		yield return new WaitForSeconds(1.5f);
		PlayPartnerFunLoopOnceTime();
		SoundManager.PlayPartnerVoice(Mai2.Voice_Partner_000001.Cue.VO_000249, monitorId);
	}

	public void PlayPartnerFunLoopOnceTime()
	{
		if (!(navigationCharacter == null))
		{
			navigationCharacter.Play(NavigationAnime.FunStartLoop, 0f);
			StartCoroutine(WaitTimeToDefault());
		}
	}

	private IEnumerator WaitTimeToDefault()
	{
		yield return new WaitForSeconds(1f);
		navigationCharacter.Play(NavigationAnime.Default, 0f);
	}
}
