using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RebornStarController : MonoBehaviour
{
	public enum AnimState
	{
		PopUp,
		LevelUp
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private TextMeshProUGUI reincarnationNumText;

	private List<int> animHashList = new List<int>();

	private void Awake()
	{
		Initalize();
	}

	public void Initalize()
	{
		animHashList.Add(Animator.StringToHash("PopUp"));
		animHashList.Add(Animator.StringToHash("LevelUp"));
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.PopUp && (int)animState < animHashList.Count)
		{
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void SetReincarnationNum(uint num)
	{
		reincarnationNumText.SetText(num.ToString());
	}

	public void SetVisable(bool visable)
	{
		base.gameObject.SetActive(visable);
	}
}
