using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MiniTabPanel : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup _canvasGroup;

	[SerializeField]
	private Image _bgImage;

	[SerializeField]
	private TextMeshProUGUI _categoryNameText;

	private static int _prepareLogCount;
	public void Prepare(Color bgColor, string categoryName)
	{
		if (_prepareLogCount < 20) { _prepareLogCount++; UnityEngine.Debug.Log("[SDGBDEBUG] MiniTab prepare log [" + categoryName + "] textObj=" + (_categoryNameText == null ? "NULL" : _categoryNameText.name)); }
		_bgImage.color = bgColor;
		_categoryNameText.text = categoryName;
	}

	public void SetVisible(bool isActive)
	{
		_canvasGroup.alpha = (isActive ? 1 : 0);
	}
}
