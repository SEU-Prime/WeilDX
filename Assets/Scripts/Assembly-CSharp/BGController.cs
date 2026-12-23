using UnityEngine;

public class BGController : MonoBehaviour
{
	[SerializeField]
	private Canvas _bgCanvas;

	[SerializeField]
	private Animator _bpmAnim;

	public Canvas GetBGCanvas()
	{
		return _bgCanvas;
	}

	public Animator GetBPMAnim()
	{
		return _bpmAnim;
	}

	public void Initialize()
	{
		if (!(_bgCanvas == null))
		{
			_bgCanvas.overrideSorting = true;
			_bgCanvas.sortingLayerName = "BackGround";
			_bgCanvas.sortingOrder = 0;
		}
	}
}
