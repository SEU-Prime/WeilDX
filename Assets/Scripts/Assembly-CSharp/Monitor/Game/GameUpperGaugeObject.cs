using TMPro;
using UnityEngine;

namespace Monitor.Game
{
	public class GameUpperGaugeObject : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI[] _TextList;

		public void SetText(int listIndex, string text)
		{
			if (_TextList.Length > listIndex)
			{
				_TextList[listIndex].text = text;
			}
		}

		public void SetColor(int listIndex, Color color)
		{
			if (_TextList.Length > listIndex)
			{
				_TextList[listIndex].color = color;
			}
		}
	}
}
