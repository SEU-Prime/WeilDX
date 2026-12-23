using DB;
using TMPro;
using UnityEngine;

namespace Process
{
	public class WindowParam
	{
		public bool changePosition;

		public WindowPositionID positionID;

		public bool changeKind;

		public WindowKindID kindID;

		public bool changeSize;

		public WindowSizeID sizeID;

		public bool hideTitle;

		public bool replaceTitle;

		public string title;

		public bool alignment;

		public TextAlignmentOptions alignmentOption;

		public bool replaceText;

		public string text;

		public bool insertImage;

		public string imageName;

		public bool directSprite;

		public Sprite sprite;

		public WindowParam()
		{
			changePosition = false;
			positionID = WindowPositionID.Middle;
			changeKind = false;
			kindID = WindowKindID.Common;
			changeSize = false;
			sizeID = WindowSizeID.Middle;
			hideTitle = false;
			replaceTitle = false;
			title = "";
			alignment = false;
			alignmentOption = TextAlignmentOptions.Center;
			replaceText = false;
			text = "";
			insertImage = false;
			imageName = "";
			directSprite = false;
			sprite = null;
		}
	}
}
