using UnityEngine;

public class UtageEqualizerUnit : MonoBehaviour
{
	[SerializeField]
	private Animator _animator;

	private string _animationName = "Volume";

	private int _animationHash;

	private void Start()
	{
		_animationHash = Animator.StringToHash(_animationName);
		_animator.speed = 0f;
	}

	public void SetVolume(float normalizedTime)
	{
		_animator.Play(_animationHash, 0, normalizedTime);
	}

	public void ResetVolume()
	{
		_animator.Play(_animationHash, 0, 0f);
	}
}
