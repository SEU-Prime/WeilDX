using Manager;
using UI;
using UnityEngine;

public class FestaFinalResultButtonController : ButtonControllerBase
{
	public enum ButtonId
	{
		Btn04
	}

	public enum ButtonControlType
	{
		Initialize,
		ShowSkip,
		PushedSkip,
		GoToNext,
		PushedNext,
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

	public void ChangeFlatButtonDefine(int index, int spriteNum)
	{
		if (CommonButtons[index] != null)
		{
			CommonButtons[index].SetSprite(ButtonControllerBase.GetFlatButtonParam((FlatButtonType)spriteNum).Image, isFlip: false);
			CommonButtons[index].SetFlatButtonSynbolType((FlatButtonType)spriteNum);
			CommonButtons[index].ChangeColor(ButtonControllerBase.GetFlatButtonParam((FlatButtonType)spriteNum).LedColor, nowFlash: true);
			CommonButtons[index].SetSE(ButtonControllerBase.GetFlatButtonParam((FlatButtonType)spriteNum).Cue);
		}
	}

	public void SetButtons(ButtonControlType buttonControlType)
	{
		switch (buttonControlType)
		{
		case ButtonControlType.Initialize:
			CommonButtons[0].SetActiveImmediateButton(isActive: false);
			break;
		case ButtonControlType.ShowSkip:
			CommonButtons[0].SetActiveButton(isActive: true);
			ChangeFlatButtonDefine(0, 4);
			break;
		case ButtonControlType.PushedSkip:
			CommonButtons[0].SetActiveButton(isActive: false);
			break;
		case ButtonControlType.GoToNext:
			CommonButtons[0].SetActiveButton(isActive: true);
			ChangeFlatButtonDefine(0, 5);
			break;
		case ButtonControlType.PushedNext:
			CommonButtons[0].SetActiveButton(isActive: false);
			break;
		}
	}
}
