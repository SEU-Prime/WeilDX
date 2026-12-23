using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using UI;
using UnityEngine;

public class KaleidxScopeFadeController : MonoBehaviour
{
	public enum AnimState
	{
		In,
		Out,
		Out_02,
		Out_03,
		In_Hope,
		TouchOut,
		Idle_All,
		ED_in,
		ED_out,
		Black_in,
		Black_out
	}

	public enum SpriteType
	{
		Kalidx_01,
		Kalidx_02,
		Kalidx_03,
		Kalidx_04,
		Kalidx_05,
		Kalidx_06,
		Kalidx_07,
		Kalidx_08,
		Kalidx_09,
		Kalidx_10
	}

	public enum BackGroundType
	{
		Normal,
		Black
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private MultipleImage multipleIcon;

	[SerializeField]
	private MultipleImage multipleBg;

	private List<int> animHashList = new List<int>();

	private void Awake()
	{
		animHashList.Add(Animator.StringToHash("In"));
		animHashList.Add(Animator.StringToHash("Out"));
		animHashList.Add(Animator.StringToHash("Out_02"));
		animHashList.Add(Animator.StringToHash("Out_03"));
		animHashList.Add(Animator.StringToHash("In_Hope"));
		animHashList.Add(Animator.StringToHash("TouchOut"));
		animHashList.Add(Animator.StringToHash("Idle_All"));
		animHashList.Add(Animator.StringToHash("ED_in"));
		animHashList.Add(Animator.StringToHash("ED_out"));
		animHashList.Add(Animator.StringToHash("Black_in"));
		animHashList.Add(Animator.StringToHash("Black_out"));
	}

	public void PlayAnimation(AnimState animState)
	{
		if (animState >= AnimState.In && (int)animState < animHashList.Count)
		{
			if (!animator.gameObject.activeSelf)
			{
				animator.gameObject.SetActive(value: true);
			}
			animator.SetTrigger(animHashList[(int)animState]);
		}
	}

	public void SetAnimSpeed(float speed)
	{
		animator.speed = speed;
	}

	public bool PlayEnded()
	{
		return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;
	}

	public bool PlayEnded(AnimState animState)
	{
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.shortNameHash == animHashList[(int)animState])
		{
			return currentAnimatorStateInfo.normalizedTime >= 1f;
		}
		return false;
	}

	public void SetSpriteType(SpriteType type)
	{
		if (type >= SpriteType.Kalidx_01 || (int)type < multipleIcon.MultiSprites.Count)
		{
			multipleIcon.ChangeSprite((int)type);
		}
	}

	public void SetBackGroundType(BackGroundType type)
	{
		if (type >= BackGroundType.Normal || (int)type < multipleBg.MultiSprites.Count)
		{
			multipleBg.ChangeSprite((int)type);
		}
	}

	public static SpriteType ConvertgateIdToSpriteType(int gateId)
	{
		SpriteType result = SpriteType.Kalidx_01;
		KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
		if (kaleidxScopeGate != null)
		{
			result = (SpriteType)kaleidxScopeGate.designDataId;
		}
		return result;
	}

	public static BackGroundType ConvertPhaseIdToBackGroundType(KaleidxScopeManager.KaleidxScopePhase phaseId)
	{
		BackGroundType result = BackGroundType.Normal;
		if (phaseId >= KaleidxScopeManager.KaleidxScopePhase.AllClear)
		{
			result = BackGroundType.Normal;
		}
		else if (phaseId >= KaleidxScopeManager.KaleidxScopePhase.CenterTowerCleared)
		{
			result = BackGroundType.Black;
		}
		return result;
	}
}
