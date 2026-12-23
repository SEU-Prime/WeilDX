using System.Collections;
using TMPro;
using UnityEngine;

public class PartnerRoomGauge : MonoBehaviour
{
	[SerializeField]
	private Animator animator;

	[SerializeField]
	[Header("親密度加算値")]
	private TextMeshProUGUI intimateAdditionNumText;

	[SerializeField]
	[Header("表示用親密度")]
	private TextMeshProUGUI intimateNumText;

	[SerializeField]
	[Header("パートナー名")]
	private CustomTextScroll partnerName;

	private float normalizedTime;

	private int startNum;

	private int endNum;

	private bool startAnimation;

	private int HashCountUp = Animator.StringToHash("CountUp");

	private void Start()
	{
		StopIntimateAnimation(0f);
	}

	private void Update()
	{
		UpdateAddIntimate();
		partnerName.ViewUpdate();
	}

	public void SetPartnerName(string name)
	{
		partnerName.ResetPosition();
		partnerName.SetData(name);
	}

	public void UpdateDisplayIntimateNumText(int displayIntimateNum)
	{
		intimateNumText.text = displayIntimateNum.ToString();
	}

	public void StartIntimateAnimation(int start, int end)
	{
		animator.SetTrigger(HashCountUp);
		animator.speed = 1f;
		StartCoroutine(StartAddIntimate(start, end, 1f / 12f));
	}

	private IEnumerator StartAddIntimate(int start, int end, float delayTime)
	{
		yield return new WaitForSeconds(delayTime);
		normalizedTime = 0f;
		startNum = start;
		endNum = end;
		intimateAdditionNumText.text = "+" + (endNum - startNum);
		startAnimation = true;
	}

	private IEnumerator StopIntimateAnimation(float delayTime)
	{
		yield return new WaitForSeconds(delayTime);
		animator.speed = 0f;
	}

	private void UpdateAddIntimate()
	{
		if (startAnimation)
		{
			float num = 50f;
			normalizedTime += Time.deltaTime * 60f / num;
			if (normalizedTime > 1f)
			{
				normalizedTime = 1f;
				startAnimation = false;
			}
			int num2 = (int)Mathf.Lerp(startNum, endNum, normalizedTime);
			intimateNumText.text = num2.ToString();
		}
	}
}
