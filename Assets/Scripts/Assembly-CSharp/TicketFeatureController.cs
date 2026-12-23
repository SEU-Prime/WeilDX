using System.Collections.Generic;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class TicketFeatureController : MonoBehaviour
{
	public enum IconSpriteType
	{
		MapDistance,
		CharacterLevelUp,
		UnlockMasterAndReMaster,
		FestaBonus,
		Max
	}

	public enum TimesSpriteType
	{
		Disable,
		OnePointFiveTimes,
		TwoTimes,
		ThreeTimes,
		FourTimes,
		FiveTimes,
		SixTimes,
		Max
	}

	[SerializeField]
	private MultipleImage iconImage;

	[SerializeField]
	private MultipleImage timesImage;

	[SerializeField]
	private TextMeshProUGUI featureText;

	[SerializeField]
	private HorizontalLayoutGroup horizontalLayoutGroup;

	public static readonly Dictionary<int, TimesSpriteType> PercentToTimesTable = new Dictionary<int, TimesSpriteType>
	{
		{
			100,
			TimesSpriteType.Disable
		},
		{
			150,
			TimesSpriteType.OnePointFiveTimes
		},
		{
			200,
			TimesSpriteType.TwoTimes
		},
		{
			300,
			TimesSpriteType.ThreeTimes
		},
		{
			400,
			TimesSpriteType.FourTimes
		},
		{
			500,
			TimesSpriteType.FiveTimes
		},
		{
			600,
			TimesSpriteType.SixTimes
		}
	};

	public void SetIcon(IconSpriteType spriteType)
	{
		if ((int)spriteType < iconImage.MultiSprites.Count)
		{
			iconImage.ChangeSprite((int)spriteType);
		}
	}

	public void SetTimes(TimesSpriteType spriteType)
	{
		if ((int)spriteType < timesImage.MultiSprites.Count)
		{
			timesImage.ChangeSprite((int)spriteType);
		}
	}

	public void SetTimesVisable(bool visable)
	{
		timesImage.gameObject.SetActive(visable);
	}

	public void SetFeatureText(string text)
	{
		featureText.SetText(text);
	}

	public void RebuildLayout()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(horizontalLayoutGroup.GetComponent<RectTransform>());
	}
}
