using Manager;
using UI;
using UnityEngine;

public class KaleidxScopeButtonController : ButtonControllerBase
{
	public enum ButtonId
	{
		Btn04,
		Btn05
	}

	public enum ButtonControlType
	{
		Initialize,
		OpenWindow,
		CloseWindow,
		ConfirmWindow,
		Max
	}

	public override void Initialize(int monitorIndex)
	{
		base.Initialize(monitorIndex);
		CommonButtons = new CommonButtonObject[_positions.Length];
		CommonButtons[0] = Object.Instantiate(CommonPrefab.GetFlatButtonObject(), _positions[0]);
		CommonButtons[0].Initialize(MonitorIndex, InputManager.ButtonSetting.Button04, ButtonControllerBase.GetFlatButtonParam(FlatButtonType.Yes).LedColor);
		CommonButtons[0].SetSymbol(ButtonControllerBase.GetFlatButtonParam(FlatButtonType.Yes).Image, isFlip: false);
		CommonButtons[0].SetSE(ButtonControllerBase.GetFlatButtonParam(FlatButtonType.Yes).Cue);
		CommonButtons[1] = Object.Instantiate(CommonPrefab.GetFlatButtonObject(), _positions[1]);
		CommonButtons[1].Initialize(MonitorIndex, InputManager.ButtonSetting.Button05, ButtonControllerBase.GetFlatButtonParam(FlatButtonType.No).LedColor);
		CommonButtons[1].SetSymbol(ButtonControllerBase.GetFlatButtonParam(FlatButtonType.No).Image, isFlip: false);
		CommonButtons[1].SetSE(ButtonControllerBase.GetFlatButtonParam(FlatButtonType.No).Cue);
		SetButtons(ButtonControlType.Initialize);
	}

	public void ChangeFlatButtonSymbol(int index, int spriteNum)
	{
		if (CommonButtons[index] != null)
		{
			CommonButtons[index].SetSymbol(ButtonControllerBase.GetFlatButtonParam(spriteNum).Image, isFlip: false);
			CommonButtons[index].ChangeColor(ButtonControllerBase.GetFlatButtonParam(spriteNum).LedColor);
			CommonButtons[index].SetSE(ButtonControllerBase.GetFlatButtonParam(spriteNum).Cue);
		}
	}

	public void SetButtons(ButtonControlType buttonControlType)
	{
		switch (buttonControlType)
		{
		case ButtonControlType.Initialize:
			CommonButtons[0].SetActiveImmediateButton(isActive: false);
			CommonButtons[1].SetActiveImmediateButton(isActive: false);
			break;
		case ButtonControlType.OpenWindow:
			CommonButtons[0].SetActiveButton(isActive: true);
			CommonButtons[1].SetActiveButton(isActive: true);
			break;
		case ButtonControlType.CloseWindow:
			CommonButtons[0].SetActiveButton(isActive: false);
			CommonButtons[1].SetActiveButton(isActive: false);
			break;
		case ButtonControlType.ConfirmWindow:
			CommonButtons[0].SetActiveButton(isActive: true);
			CommonButtons[1].SetActiveButton(isActive: false);
			break;
		}
	}
}
