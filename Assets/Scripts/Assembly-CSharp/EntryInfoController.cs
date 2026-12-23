using DB;
using TMPro;
using UnityEngine;

public class EntryInfoController : MonoBehaviour
{
	[SerializeField]
	private GameObject circleParent;

	[SerializeField]
	private EntryCircleInfoController circleInfo;

	[SerializeField]
	[Header("DBテキスト")]
	private TextMeshProUGUI _textEntryNomalWait;

	[SerializeField]
	private TextMeshProUGUI _textCircleNomalWait;

	private void Awake()
	{
		_textEntryNomalWait.text = WindowMessageID.EntryDisplayPleaseWait.GetTitle();
		_textCircleNomalWait.text = WindowMessageID.EntryDisplayPleaseWait.GetTitle();
	}

	public void SetCircleParentActive(bool isActive)
	{
		circleParent.SetActive(isActive);
	}

	public void SetCircleInfo(int monitorIndex)
	{
		circleInfo.SetCircleInfo(monitorIndex);
	}

	public void SetCircleMemberRanking(int monitorIndex)
	{
		circleInfo.SetCircleMemberRanking(monitorIndex);
	}
}
