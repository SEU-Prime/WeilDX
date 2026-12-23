using System.Collections.Generic;
using DB;
using MAI2.Util;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FestaInfoController : MonoBehaviour
{
	public enum AnimState
	{
		In,
		Out,
		Max
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private TextMeshProUGUI dateText;

	[SerializeField]
	private TextMeshProUGUI festaSideTitle01;

	[SerializeField]
	private TextMeshProUGUI festaSideTitle02;

	[SerializeField]
	private TextMeshProUGUI festaSideName;

	[SerializeField]
	private Image festaBase;

	private List<int> animHashList = new List<int>();

	public AnimState nowState { get; private set; } = AnimState.Out;


	private void Awake()
	{
		animHashList.Add(AnimDefine.AnimInHash);
		animHashList.Add(AnimDefine.AnimOutHash);
		festaSideTitle01.SetText(CirclefestaID.MusicSelectFestaTitle01.GetName());
		festaSideTitle02.SetText(CirclefestaID.MusicSelectFestaTitle02.GetName());
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			animator.SetTrigger(animHashList[(int)animState]);
			nowState = animState;
		}
	}

	public void SetDate(int eventId)
	{
		OpenEventData eventData = Singleton<EventManager>.Instance.GetEventData(eventId);
		string text = TimeManager.GetDateTime(eventData.StartUnixTime).ToString("yyyy/MM/dd");
		string text2 = TimeManager.GetDateTime(eventData.EndUnixTime).ToString("yyyy/MM/dd");
		string text3 = text + "～" + text2;
		dateText.SetText(text3);
	}

	public void SetFestaSideName(string text)
	{
		festaSideName.SetText(text);
	}

	public void SetFestaColor(Color color)
	{
		festaBase.color = color;
	}

	public void SetVisable(bool visable)
	{
		base.gameObject.SetActive(visable);
	}
}
