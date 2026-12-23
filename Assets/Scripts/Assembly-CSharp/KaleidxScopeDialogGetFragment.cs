using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class KaleidxScopeDialogGetFragment : MonoBehaviour
{
	public enum AnimState
	{
		In,
		Out
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	[Header("表示・非表示制御")]
	private GameObject allUiObject;

	[SerializeField]
	[Header("表示内容制御")]
	private TextMeshProUGUI text;

	private List<int> animHashList = new List<int>();

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("In"));
		animHashList.Add(Animator.StringToHash("Out"));
		allUiObject.SetActive(value: false);
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			if (!allUiObject.activeSelf)
			{
				allUiObject.SetActive(value: true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void SetText(string _text)
	{
		text.SetText(_text);
	}
}
