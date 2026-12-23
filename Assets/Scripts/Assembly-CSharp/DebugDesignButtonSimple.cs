using UnityEngine;
using UnityEngine.UI;

public class DebugDesignButtonSimple : MonoBehaviour
{
	private int _pushIndex = -1;

	private int _defaultIndex = -1;

	private Color _defaultNormalColor;

	private Color _defaultHighlightedColor;

	public void Awake()
	{
		Button component = GetComponent<Button>();
		_defaultNormalColor = component.colors.normalColor;
		_defaultHighlightedColor = component.colors.pressedColor;
	}

	public void SetListenerIndex(int index)
	{
		GetComponent<Button>().GetComponent<Button>().onClick.AddListener(delegate
		{
			OnClick(index);
		});
		_defaultIndex = index;
	}

	public void OnClick(int pushIndex)
	{
		_pushIndex = pushIndex;
	}

	public int getPushIndex()
	{
		int pushIndex = _pushIndex;
		if (_pushIndex != -1)
		{
			GetComponent<Image>().color = _defaultHighlightedColor;
		}
		_pushIndex = -1;
		return pushIndex;
	}

	public void SetNormalColor(int noChangeIndex)
	{
		Image component = GetComponent<Image>();
		if (noChangeIndex != _defaultIndex)
		{
			component.color = _defaultNormalColor;
		}
		else
		{
			component.color = _defaultHighlightedColor;
		}
	}
}
