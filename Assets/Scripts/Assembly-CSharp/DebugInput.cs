using UnityEngine;

public static class DebugInput
{
	public static bool GetKey(KeyCode name)
	{
		return Input.GetKey(name);
	}

	public static bool GetKeyDown(KeyCode name)
	{
		return Input.GetKeyDown(name);
	}

	public static bool GetKeyUp(KeyCode name)
	{
		return Input.GetKeyUp(name);
	}

	public static bool GetButton(string name)
	{
		return Input.GetButton(name);
	}

	public static bool GetButtonDown(string name)
	{
		return Input.GetButtonDown(name);
	}

	public static bool GetButtonUp(string name)
	{
		return Input.GetButtonUp(name);
	}

	public static bool GetMouseButton(int button)
	{
		return Input.GetMouseButton(button);
	}

	public static bool GetMouseButtonDown(int button)
	{
		return Input.GetMouseButtonDown(button);
	}

	public static bool GetMouseButtonUp(int button)
	{
		return Input.GetMouseButtonUp(button);
	}
}
