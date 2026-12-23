using UnityEngine;

public class SubBGController : MonoBehaviour
{
	[SerializeField]
	private GameObject _bgAnim;

	[SerializeField]
	private GameObject _bgSprite;

	private bool isAnimOn;

	public void Initialize(int monitorIndex, bool isActive)
	{
		isAnimOn = true;
	}

	public void SetViewAnimBG()
	{
		if (!isAnimOn)
		{
			_bgAnim.SetActive(value: true);
			_bgSprite.SetActive(value: false);
			isAnimOn = true;
		}
	}

	public void SetHideAnimBG()
	{
		if (isAnimOn)
		{
			_bgAnim.SetActive(value: false);
			_bgSprite.SetActive(value: true);
			isAnimOn = false;
		}
	}
}
