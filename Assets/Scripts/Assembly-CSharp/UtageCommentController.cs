using UnityEngine;

public class UtageCommentController : MonoBehaviour
{
	[SerializeField]
	private CustomTextScroll _customTextScroll;

	public void SetText(string text)
	{
		_customTextScroll.SetData(text);
	}

	public void ViewUpdate()
	{
		_customTextScroll.ViewUpdate();
	}

	public void ResetPosition()
	{
		_customTextScroll.ResetPosition();
	}
}
