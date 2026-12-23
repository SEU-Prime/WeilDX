using UnityEngine;

public class KaleidxScopeResultTextController : MonoBehaviour
{
	[SerializeField]
	private GameObject clearTextObject;

	[SerializeField]
	private GameObject failedTextObject;

	[SerializeField]
	private GameObject effectObject;

	[SerializeField]
	[Header("中国版Object")]
	private GameObject clearTextCHNObject;

	[SerializeField]
	private GameObject failedTextCHNObject;

	[SerializeField]
	private GameObject effectCHNObject;

	public void SetClearTextVisable(bool visable)
	{
		clearTextObject.SetActive(visable);
		clearTextCHNObject.SetActive(visable);
	}

	public void SetFailedTextVisable(bool visable)
	{
		failedTextObject.SetActive(visable);
		failedTextCHNObject.SetActive(visable);
	}

	public void SetEffectVisable(bool visable)
	{
		effectObject.SetActive(visable);
		effectCHNObject.SetActive(visable);
	}
}
