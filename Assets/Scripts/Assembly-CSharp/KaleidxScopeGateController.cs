using System.Collections.Generic;
using UI;
using UnityEngine;

public class KaleidxScopeGateController : MonoBehaviour
{
	public enum BaseType
	{
		Normal,
		Dummy,
		CenterTowerPositionCenter,
		None
	}

	public enum EffectType
	{
		Normal,
		CenterTowerPositionCenter
	}

	public enum GateSpriteType
	{
		Kaleidx_01,
		Kaleidx_02,
		Kaleidx_03,
		Kaleidx_04,
		Kaleidx_05,
		Kaleidx_06,
		Kaleidx_07
	}

	public enum AnimState
	{
		None,
		Close,
		Open,
		Clear,
		OpenDoor,
		EnableOpen,
		DisableOpen,
		EnableClear,
		DisableClear,
		TouchClose,
		OpenNoTouchUI,
		ClearNoTouchUI,
		CenterDoorOut
	}

	public enum GateState
	{
		None,
		Close,
		Open,
		Clear
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	[Header("マルチプルイメージ")]
	private MultipleImage multipleImageBase;

	[SerializeField]
	private MultipleImage multipleImageGateNone;

	[SerializeField]
	private MultipleImage multipleImageGateClose;

	[SerializeField]
	private MultipleImage multipleImageGateOpen;

	[SerializeField]
	private MultipleImage multipleImageGateClear;

	[SerializeField]
	private MultipleImage multipleImageGateOpenEffect;

	[SerializeField]
	private MultipleImage multipleImageGateOpenCenterCircleEffect;

	[SerializeField]
	private MultipleImage multipleImageGateClearEffect;

	[SerializeField]
	[Header("下地表示切り替え")]
	private GameObject baseObject;

	[SerializeField]
	private GameObject baseDummyObject;

	[SerializeField]
	private GameObject baseCenterTowerPositionCenterObject;

	[SerializeField]
	private GameObject touchToChallenageObject;

	[SerializeField]
	[Header("エフェクト表示切り替え")]
	private GameObject effNormal;

	[SerializeField]
	private GameObject effCenterTowerPositionCenter;

	private List<int> animHashList = new List<int>();

	public bool initalized { get; set; }

	public GateState gateState { get; set; }

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("None"));
		animHashList.Add(Animator.StringToHash("Close"));
		animHashList.Add(Animator.StringToHash("Open"));
		animHashList.Add(Animator.StringToHash("Clear"));
		animHashList.Add(Animator.StringToHash("OpenDoor"));
		animHashList.Add(Animator.StringToHash("EnableOpen"));
		animHashList.Add(Animator.StringToHash("DisableOpen"));
		animHashList.Add(Animator.StringToHash("EnableClear"));
		animHashList.Add(Animator.StringToHash("DisableClear"));
		animHashList.Add(Animator.StringToHash("TouchClose"));
		animHashList.Add(Animator.StringToHash("OpenNoTouchUI"));
		animHashList.Add(Animator.StringToHash("ClearNoTouchUI"));
		animHashList.Add(Animator.StringToHash("CenterDoorOut"));
	}

	public void ChangeSprite(GateSpriteType gateSpriteType)
	{
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < multipleImageBase.MultiSprites.Count)
		{
			multipleImageBase.ChangeSprite((int)gateSpriteType);
		}
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < multipleImageGateNone.MultiSprites.Count)
		{
			multipleImageGateNone.ChangeSprite((int)gateSpriteType);
		}
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < multipleImageGateClose.MultiSprites.Count)
		{
			multipleImageGateClose.ChangeSprite((int)gateSpriteType);
		}
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < multipleImageGateOpen.MultiSprites.Count)
		{
			multipleImageGateOpen.ChangeSprite((int)gateSpriteType);
		}
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < multipleImageGateClear.MultiSprites.Count)
		{
			multipleImageGateClear.ChangeSprite((int)gateSpriteType);
		}
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < multipleImageGateOpenEffect.MultiSprites.Count)
		{
			multipleImageGateOpenEffect.ChangeSprite((int)gateSpriteType);
		}
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < multipleImageGateOpenCenterCircleEffect.MultiSprites.Count)
		{
			multipleImageGateOpenCenterCircleEffect.ChangeSprite((int)gateSpriteType);
		}
		if (gateSpriteType >= GateSpriteType.Kaleidx_01 && (int)gateSpriteType < multipleImageGateClearEffect.MultiSprites.Count)
		{
			multipleImageGateClearEffect.ChangeSprite((int)gateSpriteType);
		}
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.None && (int)animState < animHashList.Count)
		{
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void SetBaseType(BaseType baseType)
	{
		switch (baseType)
		{
		case BaseType.Normal:
			baseObject.SetActive(value: true);
			baseDummyObject.SetActive(value: false);
			baseCenterTowerPositionCenterObject.SetActive(value: false);
			break;
		case BaseType.Dummy:
			baseObject.SetActive(value: false);
			baseDummyObject.SetActive(value: true);
			baseCenterTowerPositionCenterObject.SetActive(value: false);
			break;
		case BaseType.CenterTowerPositionCenter:
			baseObject.SetActive(value: false);
			baseDummyObject.SetActive(value: false);
			baseCenterTowerPositionCenterObject.SetActive(value: true);
			break;
		case BaseType.None:
			baseObject.SetActive(value: false);
			baseDummyObject.SetActive(value: false);
			baseCenterTowerPositionCenterObject.SetActive(value: false);
			break;
		}
	}

	public void SetEffectType(EffectType effectType)
	{
		switch (effectType)
		{
		case EffectType.Normal:
			effNormal.SetActive(value: true);
			effCenterTowerPositionCenter.SetActive(value: false);
			break;
		case EffectType.CenterTowerPositionCenter:
			effNormal.SetActive(value: false);
			effCenterTowerPositionCenter.SetActive(value: true);
			break;
		}
	}

	public void SetTouchToChallenageVisable(bool visable)
	{
		touchToChallenageObject.SetActive(visable);
	}
}
