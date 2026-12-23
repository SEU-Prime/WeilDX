using DB;
using TMPro;
using UnityEngine;

namespace Monitor.MusicSelect.OtherParts
{
	public class ScoreAttackRuleInfo : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _text1;

		[SerializeField]
		private TextMeshProUGUI _text2;

		[SerializeField]
		private TextMeshProUGUI _text3;

		public void Initialize()
		{
			_text1.SetText(CommonMessageID.ScoreAttackRuleInfo1.GetName());
			_text2.SetText(CommonMessageID.ScoreAttackRuleInfo2.GetName());
			_text3.SetText(CommonMessageID.ScoreAttackRuleInfo3.GetName());
		}
	}
}
