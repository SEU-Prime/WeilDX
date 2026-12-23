using System;
using System.Collections;
using Monitor.MapResult.Parts;
using UI;
using UnityEngine;

public class CharaParts : MonoBehaviour
{
	[SerializeField]
	private MultipleImage _baseImage;

	[SerializeField]
	private MultiImage _faceImage;

	[SerializeField]
	private MultiImage _effectImage;

	[SerializeField]
	private MultipleImage _frameImage;

	[SerializeField]
	private MultipleImage _levelImage;

	[SerializeField]
	[Header("デコレート")]
	private GameObject _decorateObject;

	[SerializeField]
	private AwakeIconController _awakeIconController;

	[SerializeField]
	private OdoSpriteText _levelOdoSprite;

	[SerializeField]
	private Animator _levelPopUpAnimator;

	[SerializeField]
	private GameObject _metreArrowObj;

	[SerializeField]
	[Header("本体のアニメーター")]
	private Animator _animator;

	[SerializeField]
	private Animator _levelUpAnimator;

	[SerializeField]
	private Animator _AwakeAnimator;

	[SerializeField]
	[Header("リーダー")]
	private GameObject _leaderObject;

	private StateAnimController _stateController;

	[SerializeField]
	private RebornStarController rebornStarController;

	private GameObject _releaseMarkObj;

	private Animator _effectAnim;

	private int _nextLevel;

	public Animator GetLevelAnimator()
	{
		return _levelUpAnimator;
	}

	public void SetParts(Sprite face, float gaugeAmount, int level, int awakeNum, uint reincarnationNum, bool isLeader = false)
	{
		SetCharacter(face);
		_baseImage.ChangeSprite(awakeNum);
		_frameImage.ChangeSprite(awakeNum);
		_levelImage.ChangeSprite(awakeNum);
		_awakeIconController.Prepare(gaugeAmount, awakeNum);
		if (_levelPopUpAnimator != null)
		{
			_levelPopUpAnimator.Play("Idle");
		}
		_stateController = _animator.GetBehaviour<StateAnimController>();
		_frameImage.gameObject.SetActive(value: true);
		_leaderObject.SetActive(isLeader);
		SetLevel(level);
		SetReincarnation(reincarnationNum);
	}

	public void SetCharacter(Sprite face)
	{
		_leaderObject.SetActive(value: false);
		if (_faceImage != null)
		{
			MultiImage faceImage = _faceImage;
			Sprite sprite2 = (_effectImage.sprite = face);
			faceImage.sprite = sprite2;
		}
	}

	public void SetRebornVisable(bool visable)
	{
		rebornStarController.SetVisable(visable);
	}

	public void SetVisivleMetreArrow(bool isActive)
	{
		if (_metreArrowObj != null)
		{
			_metreArrowObj.SetActive(isActive);
		}
	}

	public void SetReleaseMark(GameObject obj, Animator effect, int slotIndex)
	{
		_releaseMarkObj = obj;
		_releaseMarkObj.SetActive(value: false);
		_effectAnim = effect;
		if (_metreArrowObj != null)
		{
			_metreArrowObj.transform.localEulerAngles = Vector3.zero;
			_metreArrowObj.transform.Rotate(0f, 0f, 50f + (float)slotIndex * -50f * 0.5f);
		}
	}

	public void SetLevel(int level)
	{
		if (_levelOdoSprite != null)
		{
			_levelOdoSprite.SetOdoText(level);
		}
	}

	public void SetReincarnation(uint reincarnationNum)
	{
		if (reincarnationNum != 0)
		{
			rebornStarController.SetVisable(visable: true);
			rebornStarController.SetReincarnationNum(reincarnationNum);
		}
		else
		{
			rebornStarController.SetVisable(visable: false);
		}
	}

	public void PlayReincarnationFirstTime(uint reincarnationNum)
	{
		SetReincarnation(reincarnationNum);
		rebornStarController.PlayAnimation(RebornStarController.AnimState.PopUp);
	}

	public void PlayReincarnation(uint reincarnationNum)
	{
		rebornStarController.PlayAnimation(RebornStarController.AnimState.LevelUp);
		StartCoroutine(ChangeReincarnationNum(reincarnationNum));
	}

	private IEnumerator ChangeReincarnationNum(uint reincarnationNum)
	{
		yield return new WaitForSeconds(0.75f);
		SetReincarnation(reincarnationNum);
	}

	public void SetVisibleDecorate(bool isVisible)
	{
		if (_decorateObject != null)
		{
			_decorateObject.SetActive(isVisible);
		}
		if (isVisible)
		{
			_animator.Play(Animator.StringToHash("Chara_Active_Party_Loop"), 0, 0f);
		}
		else
		{
			_animator.Play(Animator.StringToHash("Chara_Active_Join_Loop"), 0, 0f);
		}
	}

	public void SetBlank()
	{
		_frameImage.gameObject.SetActive(value: false);
		if (_animator.gameObject.activeSelf && _animator.gameObject.activeInHierarchy)
		{
			_leaderObject.SetActive(value: false);
			_animator.Play("Chara_NoActive");
		}
	}

	public void SetNextLevel(int level)
	{
		_nextLevel = level;
	}

	public void PlayLevelUp()
	{
		_levelUpAnimator.Play("LevelUP");
		SetLevel(_nextLevel);
	}

	public void PlayAwake(int awakeNum)
	{
		_baseImage.ChangeSprite(awakeNum);
		_frameImage.ChangeSprite(awakeNum);
		_levelImage.ChangeSprite(awakeNum);
		_awakeIconController.ChangeBaseImage(awakeNum);
		_AwakeAnimator.Play("PopUp");
	}

	public void PlayJoinParty()
	{
		_animator.Play("Chara_Active_Join_In");
		_effectAnim?.Play("In");
	}

	public void PlayJoinParty(Action next)
	{
		_animator.Play("Chara_Active_Join_In");
		_effectAnim?.Play("In");
		int hashCode = Animator.StringToHash("Base Layer.Chara_Active_Join_In");
		SetExit(hashCode, next);
	}

	public void SetExit(int hashCode, Action action)
	{
		_stateController.SetExitParts(action, hashCode);
	}

	public void Pressed()
	{
		_animator?.SetTrigger("Pressed");
	}

	public void Loop()
	{
		_animator?.SetTrigger("Loop");
	}

	public GameObject GetOdoSpriteText()
	{
		return _levelOdoSprite.gameObject;
	}

	public GameObject GetAwakeIconControllerObj()
	{
		return _awakeIconController.gameObject;
	}
}
