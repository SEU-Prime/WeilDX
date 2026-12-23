using UI;
using UnityEngine;

public class UI_StampObject : UI_StampBase
{
	[SerializeField]
	[Header("スタンプ下地")]
	private MultipleImage _stamp_Base;

	[SerializeField]
	[Header("スタンプ")]
	private MultipleImage _stamp_Active;

	public override void Initialize(int id, string dateTime = "")
	{
		_stamp_Base.ChangeSprite(id);
		_stamp_Active.ChangeSprite(id);
	}
}
