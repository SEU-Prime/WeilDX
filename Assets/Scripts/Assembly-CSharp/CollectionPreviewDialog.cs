using DB;
using TMPro;
using UnityEngine;

public class CollectionPreviewDialog : MonoBehaviour
{
	public enum State
	{
		Idle,
		FadeInEnter,
		FadeInLoop,
		WaitLoop,
		FadeOutEnter,
		FadeOutLoop,
		Exit,
		End
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private TextMeshProUGUI title;

	[SerializeField]
	private TextMeshProUGUI fukidashi;

	[SerializeField]
	private CanvasGroup canvasGroupBlur;

	private int animIdleHash = Animator.StringToHash("Idle");

	private int animInHash = Animator.StringToHash("In");

	private int animLoopHash = Animator.StringToHash("Loop");

	private int animOutHash = Animator.StringToHash("Out");

	private float timer;

	private const float WaitTime = 7f;

	[field: SerializeField]
	public State state { get; private set; }

	private void Awake()
	{
		title.text = CommonMessageID.CollectionPreview_Title.GetName();
		fukidashi.text = CommonMessageID.CollectionPreview_Fukidashi.GetName();
		Initialize();
	}

	private void Update()
	{
		switch (state)
		{
		case State.FadeInEnter:
			animator.Play(animInHash, 0, 0f);
			state = State.FadeInLoop;
			break;
		case State.FadeInLoop:
			if (EndOfPlayback(animator))
			{
				animator.Play(animLoopHash, 0, 0f);
				timer = 7f;
				state = State.WaitLoop;
			}
			break;
		case State.WaitLoop:
			if (EndOfPlayback(animator) && timer <= 0f)
			{
				EndAskDialog();
			}
			timer -= Time.deltaTime;
			break;
		case State.FadeOutEnter:
			state = State.FadeOutLoop;
			break;
		case State.FadeOutLoop:
			if (EndOfPlayback(animator))
			{
				animator.Play(animIdleHash, 0, 0f);
				state = State.Exit;
			}
			break;
		case State.Exit:
			state = State.Idle;
			break;
		case State.Idle:
			break;
		}
	}

	public void Initialize()
	{
		timer = 0f;
		state = State.Idle;
	}

	public void StartAskDialog()
	{
		Initialize();
		base.gameObject.SetActive(value: true);
		state = State.FadeInEnter;
	}

	public void EndAskDialog()
	{
		animator.Play(animOutHash, 0, 0f);
		state = State.FadeOutEnter;
	}

	public void SetVisibility(bool visibility)
	{
		base.gameObject.SetActive(visibility);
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
