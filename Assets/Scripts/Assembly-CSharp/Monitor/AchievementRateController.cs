using System;
using Process;
using TMPro;
using UnityEngine;

namespace Monitor
{
	public class AchievementRateController : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _integer;

		[SerializeField]
		private TextMeshProUGUI _decimal4;

		private int _monitorIndex;

		private IMusicSelectProcess _selectProcess;

		public void Initialize(IMusicSelectProcess selectProcess, int monitorIndex)
		{
			_monitorIndex = monitorIndex;
			_selectProcess = selectProcess;
		}

		public void SetActive(bool active)
		{
			base.gameObject.SetActive(active);
		}

		public void SetTargetRate(uint targetRate)
		{
			if (targetRate > 1010000u) targetRate = 1010000u;
			string text = Convert.ToString(targetRate).PadLeft(7, '0');
			string text2 = (targetRate / 10000).ToString();
			string text3 = text.Substring(3, 4);
			_integer.text = text2;
			_decimal4.text = text3;
		}
	}
}
