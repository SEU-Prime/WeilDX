using DB;
using Process;
using UnityEngine;

public class FixedWindow : CommonWindow
{
	public void Prepare(WindowMessageID id, Vector3 position, WindowParam param = null)
	{
		CommonPrepare(id, id.GetPosition(), param);
		SetPosition(position);
	}
}
