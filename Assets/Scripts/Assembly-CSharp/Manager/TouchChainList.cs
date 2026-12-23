using System.Collections.Generic;
using Monitor;
using UnityEngine;

namespace Manager
{
	public class TouchChainList : List<int>
	{
		public int RootNoteId;

		public List<TouchSensorType> touchSensorTypeList = new List<TouchSensorType>();

		public int EndCount;

		public NoteJudge.ETiming ChainJudge = NoteJudge.ETiming.TooLate;

		public List<TouchHoldC> touchHoldList = new List<TouchHoldC>();

		public const float ChainBorder = 0.51f;

		public bool Empty()
		{
			return base.Count <= 0;
		}

		public bool IsChainJudge()
		{
			return EndCount >= Mathf.CeilToInt((float)base.Count * 0.51f);
		}

		public bool IsTouchHoldChainJudge()
		{
			int num = 0;
			for (int i = 0; i < touchHoldList.Count; i++)
			{
				if (touchHoldList[i].GetTriggerOn)
				{
					num++;
				}
			}
			return num >= Mathf.CeilToInt((float)base.Count * 0.51f);
		}
	}
}
