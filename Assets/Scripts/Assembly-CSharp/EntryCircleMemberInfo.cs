using DB;
using TMPro;
using UI;
using UnityEngine;

public class EntryCircleMemberInfo : MonoBehaviour
{
	private const int MaxDisplayNum = 5;

	[SerializeField]
	private MultipleImage rankUI;

	[SerializeField]
	private TextMeshProUGUI userName;

	[SerializeField]
	private TextMeshProUGUI pointText;

	public void SetRankUI(int rank)
	{
		if (rank > 0 && rank <= 5)
		{
			rankUI.ChangeSprite(rank - 1);
		}
	}

	public void SetUserName(string memberName)
	{
		userName.text = memberName;
	}

	public void SetPointText(int point)
	{
		pointText.text = string.Format(CircleTextID.Entry_CircleMemberPoint.GetName(), point);
	}
}
