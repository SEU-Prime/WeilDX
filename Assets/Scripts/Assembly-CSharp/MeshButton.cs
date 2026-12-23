using System;
using Manager;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CustomGraphic))]
public class MeshButton : Button, ICanvasRaycastFilter
{
	private bool isMouseButton;

	private Vector2[] vertexArray;

	private InputManager.TouchPanelArea touchArea;

	private Action<InputManager.TouchPanelArea> onTouchEvent;

	private Action<InputManager.TouchPanelArea> onTouchDownEvent;

	public InputManager.TouchPanelArea GetTouchPanelArea => touchArea;

	protected override void Awake()
	{
		touchArea = (InputManager.TouchPanelArea)Enum.Parse(typeof(InputManager.TouchPanelArea), base.name);
		RefreshProjection();
	}

	private Rect lastViewport;
	private Matrix4x4 lastTransform, lastProjection;
	private Camera projectionCamera;

	// The Game view can be resized after Awake, including while a touch is held.
	private void RefreshProjection()
	{
		var cam = Camera.main;
		if (!cam) { vertexArray = null; return; }
		var viewport = cam.pixelRect;
		var world = transform.localToWorldMatrix;
		var projection = cam.projectionMatrix * cam.worldToCameraMatrix;
		if (vertexArray != null && projectionCamera == cam && viewport == lastViewport &&
		    lastTransform == world && lastProjection == projection) return;
		var graphic = targetGraphic as CustomGraphic;
		if (graphic == null || graphic.vertex.Count < 3) { vertexArray = null; return; }
		if (vertexArray == null || vertexArray.Length != graphic.vertex.Count)
			vertexArray = new Vector2[graphic.vertex.Count];
		for (int i = 0; i < vertexArray.Length; i++)
			vertexArray[i] = RectTransformUtility.WorldToScreenPoint(cam, world.MultiplyPoint3x4(graphic.vertex[i]));
		lastViewport = viewport; lastTransform = world; lastProjection = projection; projectionCamera = cam;
	}

	private void Update()
	{
		isMouseButton = DebugInput.GetMouseButton(0);
	}

	public void SetTouchCallback(Action<InputManager.TouchPanelArea> OnTouchDown, Action<InputManager.TouchPanelArea> OnTouch)
	{
		onTouchEvent = OnTouch;
		onTouchDownEvent = OnTouchDown;
	}

	public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		bool flag = IsPointInPolygon(sp);
		if (flag && DebugInput.GetMouseButtonDown(0))
		{
			onTouchDownEvent(touchArea);
			base.onClick.Invoke();
		}
		else if (flag && isMouseButton)
		{
			onTouchEvent(touchArea);
			base.onClick.Invoke();
		}
		if (flag)
		{
			return isMouseButton;
		}
		return false;
	}

	public bool IsPointInPolygon(Vector2 point)
	{
		RefreshProjection();
		return vertexArray != null && lastViewport.Contains(point) && IsPointInPolygon(vertexArray, point);
	}

	private bool IsPointInPolygon(Vector2[] polygon, Vector2 point)
	{
		int num = polygon.Length;
		bool flag = false;
		float x = point.x;
		float y = point.y;
		Vector2 vector = polygon[num - 1];
		float x2 = vector.x;
		float y2 = vector.y;
		for (int i = 0; i < polygon.Length; i++)
		{
			float num2 = x2;
			float num3 = y2;
			Vector2 vector2 = polygon[i];
			x2 = vector2.x;
			y2 = vector2.y;
			flag ^= ((y2 > y) ^ (num3 > y)) && x - x2 < (y - y2) * (num2 - x2) / (num3 - y2);
		}
		return flag;
	}
}
