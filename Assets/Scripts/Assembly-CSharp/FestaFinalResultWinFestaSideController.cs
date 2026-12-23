using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FestaFinalResultWinFestaSideController : MonoBehaviour
{
	[SerializeField]
	private Image festaSideColor;

	[SerializeField]
	private TextMeshProUGUI festaSideName;

	public void SetFestaSideColor(Color color)
	{
		festaSideColor.color = color;
	}

	public void SetFestaSideName(string text)
	{
		festaSideName.SetText(text);
	}
}
