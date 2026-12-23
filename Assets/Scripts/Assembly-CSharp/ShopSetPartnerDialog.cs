using DB;
using TMPro;
using UnityEngine;

public class ShopSetPartnerDialog : MonoBehaviour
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
		FadeOutEnd,
		FadeInSetPartnerEnter,
		FadeInSetPartnerLoop,
		FadeInSetPartnerEnd,
		WaitSetPartnerEnter,
		WaitSetPartnerLoop,
		WaitSetPartnerEnd,
		FadeOutSetPartnerEnter,
		FadeOutSetPartnerLoop,
		FadeOutSetPartnerEnd,
		End
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private TextMeshProUGUI message;

	[SerializeField]
	private CanvasGroup canvasGroupBlur;

	private int blurSiblingBackUp;

	private State state;

	private int animInHash = Animator.StringToHash("In");

	private int animOutHash = Animator.StringToHash("Out");

	private float timer;

	private const float WaitTime = 5f;

	private const float WaitTimeSetPartnerFadeIn = 1f;

	private const float WaitTimeSetPartnerLoop = 5f;

	private void Awake()
	{
		state = State.Idle;
		timer = 0f;
		blurSiblingBackUp = 0;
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
		case State.FadeInSetPartnerEnter:
			FadeInSetPartnerEnterProcess();
			break;
		case State.FadeInSetPartnerLoop:
			FadeInSetPartnerLoopProcess();
			break;
		case State.FadeInSetPartnerEnd:
			FadeInSetPartnerEndProcess();
			break;
		case State.WaitSetPartnerEnter:
			WaitSetPartnerEnterProcess();
			break;
		case State.WaitSetPartnerLoop:
			WaitSetPartnerLoopProcess();
			break;
		case State.WaitSetPartnerEnd:
			WaitSetPartnerEndProcess();
			break;
		case State.FadeOutSetPartnerEnter:
			FadeOutSetPartnerEnterProcess();
			break;
		case State.FadeOutSetPartnerLoop:
			FadeOutSetPartnerLoopProcess();
			break;
		case State.FadeOutSetPartnerEnd:
			FadeOutSetPartnerEndProcess();
			break;
		case State.Idle:
			break;
		}
	}

	public void Initalize()
	{
		state = State.Idle;
		timer = 0f;
		blurSiblingBackUp = 0;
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

	private void FadeInEnterProcess()
	{
		animator.Play(animInHash, 0, 0f);
		if (canvasGroupBlur != null)
		{
			canvasGroupBlur.alpha = 1f;
			blurSiblingBackUp = canvasGroupBlur.transform.GetSiblingIndex();
			int siblingIndex = base.transform.GetSiblingIndex();
			canvasGroupBlur.transform.SetSiblingIndex(siblingIndex - 1);
		}
		message.text = CommonMessageID.LoginBonusAskPartnerSet.GetName();
		state = State.FadeInLoop;
	}

	private void FadeInLoopProcess()
	{
		if (EndOfPlayback(animator))
		{
			state = State.FadeInEnd;
		}
	}

	private void FadeInEndProcess()
	{
		state = State.WaitEnter;
	}

	private void WaitEnterProcess()
	{
		timer = 5f;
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
		state = State.FadeOutEnter;
	}

	private void FadeOutEnterProcess()
	{
		animator.Play(animOutHash, 0, 0f);
		state = State.FadeOutLoop;
	}

	private void FadeOutLoopProcess()
	{
		if (EndOfPlayback(animator))
		{
			if (canvasGroupBlur != null)
			{
				canvasGroupBlur.alpha = 0f;
				canvasGroupBlur.transform.SetSiblingIndex(blurSiblingBackUp);
			}
			state = State.FadeOutEnd;
		}
	}

	private void FadeOutEndProcess()
	{
	}

	private void FadeInSetPartnerEnterProcess()
	{
		animator.Play(animInHash, 0, 0f);
		if (canvasGroupBlur != null)
		{
			canvasGroupBlur.alpha = 1f;
			blurSiblingBackUp = canvasGroupBlur.transform.GetSiblingIndex();
			int siblingIndex = base.transform.GetSiblingIndex();
			canvasGroupBlur.transform.SetSiblingIndex(siblingIndex - 1);
		}
		message.text = CommonMessageID.LoginBonusPartnerSet.GetName();
		timer = 1f;
		state = State.FadeInSetPartnerLoop;
	}

	private void FadeInSetPartnerLoopProcess()
	{
		if (EndOfPlayback(animator) && timer <= 0f)
		{
			state = State.FadeInSetPartnerEnd;
		}
		timer -= Time.deltaTime;
	}

	private void FadeInSetPartnerEndProcess()
	{
		state = State.WaitSetPartnerEnter;
	}

	private void WaitSetPartnerEnterProcess()
	{
		timer = 5f;
		state = State.WaitSetPartnerLoop;
	}

	private void WaitSetPartnerLoopProcess()
	{
		if (timer <= 0f)
		{
			state = State.WaitSetPartnerEnd;
		}
		else
		{
			timer -= Time.deltaTime;
		}
	}

	private void WaitSetPartnerEndProcess()
	{
		state = State.FadeOutSetPartnerEnter;
	}

	private void FadeOutSetPartnerEnterProcess()
	{
		animator.Play(animOutHash, 0, 0f);
		state = State.FadeOutSetPartnerLoop;
	}

	private void FadeOutSetPartnerLoopProcess()
	{
		if (EndOfPlayback(animator))
		{
			if (canvasGroupBlur != null)
			{
				canvasGroupBlur.alpha = 0f;
				canvasGroupBlur.transform.SetSiblingIndex(blurSiblingBackUp);
			}
			state = State.FadeOutSetPartnerEnd;
		}
	}

	private void FadeOutSetPartnerEndProcess()
	{
	}

	private bool EndOfPlayback(Animator anim)
	{
		if (!(anim == null))
		{
			return anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;
		}
		return true;
	}
}
