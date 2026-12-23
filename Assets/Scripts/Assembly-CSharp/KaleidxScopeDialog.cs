using System.Collections.Generic;
using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using TMPro;
using UI;
using UnityEngine;

public class KaleidxScopeDialog : MonoBehaviour
{
	public enum WindowType
	{
		GetKey,
		GetGate,
		ChallengeKaleidxScope,
		TextOnly,
		LoseEvent,
		LastBoss
	}

	public enum AnimState
	{
		In,
		Out,
		In_01,
		Out_01
	}

	public enum SpriteType
	{
		Kaleidx_01,
		Kaleidx_02,
		Kaleidx_03,
		Kaleidx_04,
		Kaleidx_05,
		Kaleidx_06,
		Kaleidx_07
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	[Header("表示・非表示制御")]
	private GameObject blurObject;

	[SerializeField]
	private GameObject allUiObject;

	[SerializeField]
	private GameObject textObject;

	[SerializeField]
	private GameObject textEventObject;

	[SerializeField]
	private GameObject getKeyObject;

	[SerializeField]
	private GameObject getGateObject;

	[SerializeField]
	private GameObject challengeKaleidxScopeObject;

	[SerializeField]
	private GameObject baseNormalObject;

	[SerializeField]
	private GameObject baseEventObject;

	[SerializeField]
	private GameObject baseEventObject_2;

	[SerializeField]
	[Header("表示内容制御")]
	private TextMeshProUGUI textOnly;

	[SerializeField]
	private TextMeshProUGUI eventBaseText;

	[SerializeField]
	private List<TextMeshProUGUI> eventTexts;

	[SerializeField]
	private MultipleImage door;

	[SerializeField]
	private TextMeshProUGUI doorText;

	[SerializeField]
	private MultipleImage key;

	[SerializeField]
	private TextMeshProUGUI keyText;

	[SerializeField]
	private MultipleImage challenge;

	[SerializeField]
	private TextMeshProUGUI challengeText;

	private WindowType windowType;

	private List<int> animHashList = new List<int>();

	public AnimState state { get; private set; } = AnimState.Out;


	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("In"));
		animHashList.Add(Animator.StringToHash("Out"));
		animHashList.Add(Animator.StringToHash("In_01"));
		animHashList.Add(Animator.StringToHash("Out_01"));
		blurObject.SetActive(value: false);
		allUiObject.SetActive(value: false);
	}

	public void SetWindowType(WindowType type)
	{
		windowType = type;
		switch (windowType)
		{
		case WindowType.GetKey:
			textObject.SetActive(value: false);
			textEventObject.SetActive(value: false);
			getKeyObject.SetActive(value: true);
			getGateObject.SetActive(value: false);
			challengeKaleidxScopeObject.SetActive(value: false);
			baseNormalObject.SetActive(value: true);
			baseEventObject.SetActive(value: false);
			baseEventObject_2.SetActive(value: false);
			break;
		case WindowType.GetGate:
			textObject.SetActive(value: false);
			textEventObject.SetActive(value: false);
			getKeyObject.SetActive(value: false);
			getGateObject.SetActive(value: true);
			challengeKaleidxScopeObject.SetActive(value: false);
			baseNormalObject.SetActive(value: true);
			baseEventObject.SetActive(value: false);
			baseEventObject_2.SetActive(value: false);
			break;
		case WindowType.ChallengeKaleidxScope:
			textObject.SetActive(value: false);
			textEventObject.SetActive(value: false);
			getKeyObject.SetActive(value: false);
			getGateObject.SetActive(value: false);
			challengeKaleidxScopeObject.SetActive(value: true);
			baseNormalObject.SetActive(value: true);
			baseEventObject.SetActive(value: false);
			baseEventObject_2.SetActive(value: false);
			break;
		case WindowType.TextOnly:
			textObject.SetActive(value: true);
			textEventObject.SetActive(value: false);
			getKeyObject.SetActive(value: false);
			getGateObject.SetActive(value: false);
			challengeKaleidxScopeObject.SetActive(value: false);
			baseNormalObject.SetActive(value: true);
			baseEventObject.SetActive(value: false);
			baseEventObject_2.SetActive(value: false);
			break;
		case WindowType.LoseEvent:
			textObject.SetActive(value: false);
			textEventObject.SetActive(value: true);
			getKeyObject.SetActive(value: false);
			getGateObject.SetActive(value: false);
			challengeKaleidxScopeObject.SetActive(value: false);
			baseNormalObject.SetActive(value: false);
			baseEventObject.SetActive(value: true);
			baseEventObject_2.SetActive(value: false);
			break;
		case WindowType.LastBoss:
			textObject.SetActive(value: true);
			textEventObject.SetActive(value: false);
			getKeyObject.SetActive(value: false);
			getGateObject.SetActive(value: false);
			challengeKaleidxScopeObject.SetActive(value: false);
			baseNormalObject.SetActive(value: false);
			baseEventObject.SetActive(value: false);
			baseEventObject_2.SetActive(value: true);
			break;
		}
	}

	public void SetConfirmChallengeText(int gateId)
	{
		KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
		if (kaleidxScopeGate != null)
		{
			int lifeSelectGateFase = Singleton<KaleidxScopeManager>.Instance.GetLifeSelectGateFase(gateId);
			string text = string.Format(KaleidxscopeID.ConfirmChallenge.GetName(), kaleidxScopeGate.name.str, lifeSelectGateFase);
			textOnly.SetText(text);
		}
	}

	public void SetConfirmChallengeHopeGateText(int gateId)
	{
		KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
		if (kaleidxScopeGate != null)
		{
			string text = string.Format(KaleidxscopeID.ConfirmChallengeHopeGate.GetName(), kaleidxScopeGate.name.str);
			textOnly.SetText(text);
		}
	}

	public void SetClearHopeGateText()
	{
		textOnly.SetText(KaleidxscopeID.ClearHopeGate.GetName());
	}

	public void SetOpenLastBossGateText()
	{
		textOnly.SetText(KaleidxscopeID.OpenKALEIDXSCOPE.GetName());
	}

	public void SetConfirmLastBossGateText()
	{
		textOnly.SetText(KaleidxscopeID.ChallengeKALEIDXSCOPE.GetName());
	}

	public void SetConfirmLoseEventChallengeText()
	{
		eventBaseText.SetText(KaleidxscopeID.LoseEventBaseText.GetName());
		string text = KaleidxscopeID.LoseEventChallengeText.GetName();
		for (int i = 0; i < eventTexts.Count; i++)
		{
			eventTexts[i].SetText(text);
		}
	}

	public void SetCanChallengeText()
	{
		string text = string.Format(KaleidxscopeID.CanChallengeInfo.GetName());
		textOnly.SetText(text);
	}

	public void SetDiscoverGate(SpriteType spriteType)
	{
		if (spriteType >= SpriteType.Kaleidx_01 && (int)spriteType < door.MultiSprites.Count)
		{
			door.ChangeSprite((int)spriteType);
		}
		string text = KaleidxscopeID.DiscoverGate.GetName();
		if (spriteType == SpriteType.Kaleidx_07)
		{
			text = KaleidxscopeID.DiscoverCenterTower.GetName();
		}
		doorText.SetText(text);
	}

	public void SetDiscoverKey(SpriteType spriteType, string keyName)
	{
		if (spriteType >= SpriteType.Kaleidx_01 && (int)spriteType < key.MultiSprites.Count)
		{
			key.ChangeSprite((int)spriteType);
		}
		string text = string.Format(KaleidxscopeID.DiscoverKey.GetName(), keyName);
		keyText.SetText(text);
	}

	public void SetUnlockChallenge(SpriteType spriteType, string gateName)
	{
		if (spriteType >= SpriteType.Kaleidx_01 && (int)spriteType < challenge.MultiSprites.Count)
		{
			challenge.ChangeSprite((int)spriteType);
		}
		string text = string.Format(KaleidxscopeID.UnlockChallenge.GetName(), gateName);
		challengeText.SetText(text);
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			if (!blurObject.activeSelf)
			{
				blurObject.SetActive(value: true);
			}
			if (!allUiObject.activeSelf)
			{
				allUiObject.SetActive(value: true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
			state = animState;
		}
	}
}
