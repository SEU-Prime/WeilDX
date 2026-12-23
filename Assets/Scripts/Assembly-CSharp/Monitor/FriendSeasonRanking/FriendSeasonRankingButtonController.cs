using Manager;
using UI;
using UnityEngine;

namespace Monitor.FriendSeasonRanking
{
	public class FriendSeasonRankingButtonController : ButtonControllerBase
	{
		public enum CommonButtonIndex
		{
			Button04
		}

		[SerializeField]
		private Sprite[] _sprites;

		public override void Initialize(int monitorIndex)
		{
			base.Initialize(monitorIndex);
			CommonButtons = new CommonButtonObject[_positions.Length];
			FlatButtonType type = FlatButtonType.Skip;
			CommonButtons[0] = Object.Instantiate(CommonPrefab.GetFlatButtonObject(), _positions[0]);
			CommonButtons[0].Initialize(MonitorIndex, InputManager.ButtonSetting.Button04, ButtonControllerBase.GetFlatButtonParam(type).LedColor);
			CommonButtons[0].SetSymbol(ButtonControllerBase.GetFlatButtonParam(type).Image, isFlip: false);
			CommonButtons[0].SetSE(ButtonControllerBase.GetFlatButtonParam(type).Cue);
		}

		public void ChangeButtonType(InputManager.ButtonSetting buttonSetting, FlatButtonType type)
		{
			int num = 0;
			if (buttonSetting == InputManager.ButtonSetting.Button04)
			{
				num = 0;
			}
			ButtonInformation flatButtonParam = ButtonControllerBase.GetFlatButtonParam(type);
			CommonButtons[num].Initialize(MonitorIndex, buttonSetting, flatButtonParam.LedColor);
			CommonButtons[num].SetSymbol(flatButtonParam.Image, isFlip: false);
			CommonButtons[num].SetSE(flatButtonParam.Cue);
		}
	}
}
