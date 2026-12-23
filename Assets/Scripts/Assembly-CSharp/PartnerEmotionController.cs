using UnityEngine;

public class PartnerEmotionController : MonoBehaviour
{
	[SerializeField]
	private Animator animator;

	private int HashStart = Animator.StringToHash("Start");

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void PlayAnimationOnceTime()
	{
		animator.SetTrigger(HashStart);
		animator.speed = 1f;
	}
}
