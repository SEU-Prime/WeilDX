using TMPro;
using UnityEngine;

public class UI_StampDateTime : MonoBehaviour
{
	[SerializeField]
	[Header("日付表示テキスト")]
	private TextMeshProUGUI _dateTimeText;

	public void Initialize(string dateTime)
	{
		_dateTimeText.text = dateTime;
	}
}
