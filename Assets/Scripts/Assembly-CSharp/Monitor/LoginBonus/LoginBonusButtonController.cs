using Mai2.Mai2Cue;
using Manager;
using UI;
using UnityEngine;

namespace Monitor.LoginBonus
{
	public class LoginBonusButtonController : ButtonControllerBase
	{
		[SerializeField]
		private Sprite[] _sprites;

		public LoginBonusMonitor.GroupState _nextGroupID = LoginBonusMonitor.GroupState.GroupNone;

		public override void Initialize(int monitorIndex)
		{
			base.Initialize(monitorIndex);
			CommonButtons = new CommonButtonObject[_positions.Length];
			FlatButtonType type = FlatButtonType.Ok;
			CommonButtons[0] = Object.Instantiate(CommonPrefab.GetFlatButtonObject(), _positions[0]);
			CommonButtons[0].Initialize(MonitorIndex, InputManager.ButtonSetting.Button04, ButtonControllerBase.GetFlatButtonParam(type).LedColor);
			CommonButtons[0].SetSymbol(ButtonControllerBase.GetFlatButtonParam(type).Image, isFlip: false);
			CommonButtons[0].SetSE(ButtonControllerBase.GetFlatButtonParam(type).Cue);
			CommonButtons[1] = Object.Instantiate(CommonPrefab.GetCirclebuButtonObject(), _positions[1]);
			CommonButtons[1].Initialize(monitorIndex, InputManager.ButtonSetting.Button03, CommonButtonObject.LedColors.White);
			CommonButtons[1].SetSymbolStartDisable(ButtonControllerBase.ArrowSprite, isFlip: false);
			CommonButtons[1].SetSE(Cue.SE_SYS_CURSOR);
			CommonButtons[2] = Object.Instantiate(CommonPrefab.GetCirclebuButtonObject(), _positions[2]);
			CommonButtons[2].Initialize(monitorIndex, InputManager.ButtonSetting.Button06, CommonButtonObject.LedColors.White);
			CommonButtons[2].SetSymbolStartDisable(ButtonControllerBase.ArrowSprite, isFlip: true);
			CommonButtons[2].SetSE(Cue.SE_SYS_CURSOR);
			type = FlatButtonType.StampCard02;
			CommonButtons[3] = Object.Instantiate(CommonPrefab.GetFlatButtonObject(), _positions[3]);
			CommonButtons[3].Initialize(monitorIndex, InputManager.ButtonSetting.Button02, ButtonControllerBase.GetFlatButtonParam(type).LedColor);
			CommonButtons[3].SetSymbol(ButtonControllerBase.GetFlatButtonParam(type).Image, isFlip: false);
			CommonButtons[3].SetSE(Cue.SE_SYS_CURSOR);
			type = FlatButtonType.No;
			CommonButtons[4] = Object.Instantiate(CommonPrefab.GetFlatButtonObject(), _positions[4]);
			CommonButtons[4].Initialize(MonitorIndex, InputManager.ButtonSetting.Button05, ButtonControllerBase.GetFlatButtonParam(type).LedColor);
			CommonButtons[4].SetSymbol(ButtonControllerBase.GetFlatButtonParam(type).Image, isFlip: false);
			CommonButtons[4].SetSE(ButtonControllerBase.GetFlatButtonParam(type).Cue);
		}

		public void ChangeSkipButtonType()
		{
			int num = 0;
			FlatButtonType type = FlatButtonType.Skip;
			CommonButtons[num].SetSymbol(ButtonControllerBase.GetFlatButtonParam(type).Image, isFlip: false);
			CommonButtons[num].ChangeColor(ButtonControllerBase.GetFlatButtonParam(type).LedColor);
			CommonButtons[num].SetSE(ButtonControllerBase.GetFlatButtonParam(type).Cue);
		}

		public void ChangeYesButtonType()
		{
			int num = 0;
			FlatButtonType type = FlatButtonType.Yes;
			CommonButtons[num].SetSymbol(ButtonControllerBase.GetFlatButtonParam(type).Image, isFlip: false);
			CommonButtons[num].ChangeColor(ButtonControllerBase.GetFlatButtonParam(type).LedColor);
			CommonButtons[num].SetSE(ButtonControllerBase.GetFlatButtonParam(type).Cue);
		}

		public void ChangeOKButtonType()
		{
			int num = 0;
			FlatButtonType type = FlatButtonType.Ok;
			CommonButtons[num].SetSymbol(ButtonControllerBase.GetFlatButtonParam(type).Image, isFlip: false);
			CommonButtons[num].ChangeColor(ButtonControllerBase.GetFlatButtonParam(type).LedColor);
			CommonButtons[num].SetSE(ButtonControllerBase.GetFlatButtonParam(type).Cue);
		}

		public void ChangeCategoryButtonType(LoginBonusMonitor.GroupState group, bool isFlip = true)
		{
			int num = 3;
			bool flag = false;
			FlatButtonType type = FlatButtonType.StampCard02;
			if (isFlip)
			{
				switch (group)
				{
				case LoginBonusMonitor.GroupState.Group1:
					_nextGroupID = LoginBonusMonitor.GroupState.Group2;
					flag = true;
					break;
				case LoginBonusMonitor.GroupState.Group2:
					_nextGroupID = LoginBonusMonitor.GroupState.Group1;
					flag = true;
					break;
				}
			}
			else if ((uint)group <= 1u)
			{
				_nextGroupID = group;
				flag = true;
			}
			if (flag)
			{
				switch (_nextGroupID)
				{
				case LoginBonusMonitor.GroupState.Group1:
					type = FlatButtonType.StampCard02;
					break;
				case LoginBonusMonitor.GroupState.Group2:
					type = FlatButtonType.StampCard01;
					break;
				}
				CommonButtons[num].SetSymbol(ButtonControllerBase.GetFlatButtonParam(type).Image, isFlip: false);
				CommonButtons[num].ChangeColor(ButtonControllerBase.GetFlatButtonParam(type).LedColor, nowFlash: true);
				CommonButtons[num].SetSE(ButtonControllerBase.GetFlatButtonParam(type).Cue);
			}
		}

		public void SyncButtonViewUpdate(float gameMsecAdd)
		{
			if (IsActive)
			{
				SyncTimer += gameMsecAdd / 1000f;
				int num = 0;
				num = 1;
				if (CommonButtons[num] != null)
				{
					CommonButtons[num].ViewUpdate(SyncTimer);
				}
				num = 2;
				if (CommonButtons[num] != null)
				{
					CommonButtons[num].ViewUpdate(SyncTimer);
				}
				if (SyncTimer > 1f)
				{
					SyncTimer = 0f;
				}
			}
		}
	}
}
