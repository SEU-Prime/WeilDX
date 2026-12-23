using System.Collections.Generic;
using DB;
using Manager;
using UnityEngine;

public class TicketFeatureListController : MonoBehaviour
{
	public enum FeatureType
	{
		MapDistance,
		CharacterLevelUp,
		UnlockMasterAndReMaster,
		FestaBonus,
		Max
	}

	[SerializeField]
	private List<TicketFeatureController> ticketFeatureListController = new List<TicketFeatureController>();

	private readonly Dictionary<FeatureType, TicketFeatureController.IconSpriteType> FeatureTypeToIconTypeTable = new Dictionary<FeatureType, TicketFeatureController.IconSpriteType>
	{
		{
			FeatureType.MapDistance,
			TicketFeatureController.IconSpriteType.MapDistance
		},
		{
			FeatureType.CharacterLevelUp,
			TicketFeatureController.IconSpriteType.CharacterLevelUp
		},
		{
			FeatureType.UnlockMasterAndReMaster,
			TicketFeatureController.IconSpriteType.UnlockMasterAndReMaster
		},
		{
			FeatureType.FestaBonus,
			TicketFeatureController.IconSpriteType.FestaBonus
		}
	};

	private readonly Dictionary<FeatureType, CommonMessageID> FeatureTypeToCommonMessageTable = new Dictionary<FeatureType, CommonMessageID>
	{
		{
			FeatureType.MapDistance,
			CommonMessageID.TicketBigInfo01
		},
		{
			FeatureType.CharacterLevelUp,
			CommonMessageID.TicketBigInfo02
		},
		{
			FeatureType.UnlockMasterAndReMaster,
			CommonMessageID.TicketBigInfo03
		},
		{
			FeatureType.FestaBonus,
			CommonMessageID.TicketBigInfo04
		}
	};

	public void SetTicketFeatures(TicketSelectData ticketSelectData)
	{
		for (int i = 0; i < 4; i++)
		{
			SetFeature(ticketSelectData, (FeatureType)i);
		}
	}

	private void SetFeature(TicketSelectData ticketSelectData, FeatureType featureType)
	{
		if (featureType < FeatureType.MapDistance || (int)featureType >= ticketFeatureListController.Count)
		{
			return;
		}
		int key = 0;
		bool flag = false;
		switch (featureType)
		{
		case FeatureType.MapDistance:
			key = ticketSelectData.areaPercent;
			break;
		case FeatureType.CharacterLevelUp:
			key = ticketSelectData.charaMagnification;
			break;
		case FeatureType.UnlockMasterAndReMaster:
			flag = ticketSelectData.ticketKind == TicketKind.Paid;
			break;
		case FeatureType.FestaBonus:
			key = ticketSelectData.festaPointPercent;
			break;
		}
		TicketFeatureController.TimesSpriteType timesSpriteType = TicketFeatureController.TimesSpriteType.Disable;
		if (TicketFeatureController.PercentToTimesTable.ContainsKey(key))
		{
			timesSpriteType = TicketFeatureController.PercentToTimesTable[key];
		}
		TicketFeatureController ticketFeatureController = ticketFeatureListController[(int)featureType];
		if (timesSpriteType == TicketFeatureController.TimesSpriteType.Disable && !flag)
		{
			ticketFeatureController.gameObject.SetActive(value: false);
			return;
		}
		ticketFeatureController.gameObject.SetActive(value: true);
		ticketFeatureController.SetTimesVisable(featureType != FeatureType.UnlockMasterAndReMaster);
		ticketFeatureController.SetTimes(timesSpriteType);
		TicketFeatureController.IconSpriteType icon = TicketFeatureController.IconSpriteType.MapDistance;
		if (FeatureTypeToIconTypeTable.ContainsKey(featureType))
		{
			icon = FeatureTypeToIconTypeTable[featureType];
		}
		ticketFeatureController.SetIcon(icon);
		CommonMessageID self = CommonMessageID.TicketBigInfo01;
		if (FeatureTypeToCommonMessageTable.ContainsKey(featureType))
		{
			self = FeatureTypeToCommonMessageTable[featureType];
		}
		ticketFeatureController.SetFeatureText(self.GetName());
		ticketFeatureController.RebuildLayout();
	}
}
