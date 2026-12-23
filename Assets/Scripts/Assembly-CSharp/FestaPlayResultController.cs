using System.Collections.Generic;
using DB;
using TMPro;
using UnityEngine;

public class FestaPlayResultController : MonoBehaviour
{
	public enum AnimState
	{
		InBonusWindow,
		InCircleData,
		Loop,
		Max
	}

	[SerializeField]
	private Animator animator;

	private List<int> animHashList = new List<int>();

	[SerializeField]
	private TextMeshProUGUI seasonTitleText;

	[SerializeField]
	private TextMeshProUGUI festaResultTitleText;

	[SerializeField]
	private TextMeshProUGUI getFestaPointText;

	[SerializeField]
	private TextMeshProUGUI festaPointUnitText;

	[SerializeField]
	private TextMeshProUGUI personalTotalPointText;

	[SerializeField]
	private TextMeshProUGUI festaPointText;

	[SerializeField]
	private TextMeshProUGUI userTotalFestaPointText;

	[SerializeField]
	private TextMeshProUGUI festaBonusText;

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("InBonusWindow"));
		animHashList.Add(Animator.StringToHash("InCircleData"));
		animHashList.Add(AnimDefine.AnimLoopHash);
		festaResultTitleText.SetText(CirclefestaID.FestaResultTitle.GetName());
		getFestaPointText.SetText(CirclefestaID.GetFestaPoint.GetName());
		festaPointUnitText.SetText(CirclefestaID.FestaPointUnit.GetName());
		personalTotalPointText.SetText(CirclefestaID.PersonalTotalPoint.GetName());
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.InBonusWindow && (int)animState < animHashList.Count)
		{
			if (!animator.gameObject.activeSelf)
			{
				animator.gameObject.SetActive(value: true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void SetSeasonTitle(int num)
	{
		string text = string.Format(CirclefestaID.SeasonTitle.GetName(), num.ToString());
		seasonTitleText.SetText(text);
	}

	public void SetFestaPoint(int num)
	{
		festaPointText.SetText(num.ToString("N0"));
	}

	public void SetUserTotalFestaPoint(int num)
	{
		string text = string.Format(CirclefestaID.UserTotalFestaPoint.GetName(), num.ToString("N0"));
		userTotalFestaPointText.SetText(text);
	}

	public void SetFestaBonus(int num)
	{
		string text = string.Format(CirclefestaID.FestaBonus.GetName(), num.ToString("N0"));
		festaBonusText.SetText(text);
	}
}
