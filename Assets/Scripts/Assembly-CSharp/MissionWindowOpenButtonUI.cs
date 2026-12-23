using UI;
using UnityEngine;

public class MissionWindowOpenButtonUI : MonoBehaviour
{
	public enum ButtonType
	{
		WindowOpen,
		WindowClose
	}

	[SerializeField]
	private MultipleImage _buttonImage;

	[SerializeField]
	private Animator _buttonAnim;

	public void Initialize()
	{
		SetMissionWindowOpenButtonAnim("Disabled", isOpenWindow: false);
	}

	public void SetMissionWindowOpenButtonAnim(string key, bool isOpenWindow)
	{
		_buttonAnim.SetTrigger(key);
		_buttonImage.ChangeSprite(isOpenWindow ? 1 : 0);
	}
}
