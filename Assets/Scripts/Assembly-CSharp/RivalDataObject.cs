using Manager.UserDatas;
using UI;
using UnityEngine;

public class RivalDataObject : MonoBehaviour
{
	public enum RivalScoreType
	{
		Achivement,
		DeluxScore,
		None
	}

	[SerializeField]
	[Header("アニメーション")]
	private Animator _rivalScoreAnimator;

	[SerializeField]
	[Header("ベース下地")]
	private MultipleImage _rivalScoreBaseImage;

	[SerializeField]
	private GameObject _rivalScoreBaseArrow;

	[SerializeField]
	[Header("スコア表示位置")]
	private Transform[] _rivalScoreObjPosList = new Transform[4];

	[SerializeField]
	[Header("スコア表示用")]
	private GameObject _rivalScorePrefab;

	private UserRivalScoreDataList _rivalScoreDataList;

	private RivalData_UserObject[] _rivalDataUserObjectList = new RivalData_UserObject[4];

	private RivalScoreType _rivalScoreType;

	private GameObject viewObject;

	public void Initialize()
	{
		for (int i = 0; i < _rivalScoreObjPosList.Length; i++)
		{
			_rivalDataUserObjectList[i] = Object.Instantiate(_rivalScorePrefab, _rivalScoreObjPosList[i]).GetComponent<RivalData_UserObject>();
		}
		_rivalScoreBaseImage.ChangeSprite(0);
		viewObject = base.transform.GetChild(0).gameObject;
	}

	public void SetActive(bool isActive)
	{
		isActive = isActive && IsViewRivalScore();
		if (GetActive() != isActive)
		{
			viewObject.SetActive(isActive);
		}
	}

	public bool GetActive()
	{
		return viewObject.activeSelf;
	}

	public bool IsViewRivalScore()
	{
		if (_rivalScoreDataList == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < _rivalScoreDataList.Count; i++)
		{
			if (_rivalScoreDataList[i].isView)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void SetRivalScore(ref UserRivalScoreDataList rivalScoreDataList, RivalScoreType rivalScoreType)
	{
		_rivalScoreDataList = rivalScoreDataList;
		UpdateRivalScoreViewData(rivalScoreType);
	}

	public void SetRivalScoreViewType(RivalScoreType rivalScoreType)
	{
		_rivalScoreType = rivalScoreType;
	}

	public void UpdateRivalScoreViewData(RivalScoreType rivalScoreType)
	{
		SetRivalScoreViewType(rivalScoreType);
		UpdateRivalScoreViewData();
	}

	public void UpdateRivalScoreViewData()
	{
		SortRivalScoreList(_rivalScoreType);
		for (int i = 0; i < _rivalScoreDataList.Count; i++)
		{
			_rivalScoreObjPosList[i].gameObject.SetActive(_rivalScoreDataList[i].isView);
			_rivalDataUserObjectList[i].SetRivalScore(_rivalScoreDataList[i], _rivalScoreType);
		}
	}

	public void PlayAnimation(string animationKey)
	{
		_rivalScoreAnimator.SetTrigger(animationKey);
	}

	public bool IsFinishedAnimation(string animationKey)
	{
		AnimatorStateInfo currentAnimatorStateInfo = _rivalScoreAnimator.GetCurrentAnimatorStateInfo(0);
		int num = Animator.StringToHash(animationKey);
		if (currentAnimatorStateInfo.fullPathHash != Animator.StringToHash(animationKey) || !(currentAnimatorStateInfo.normalizedTime >= 1f))
		{
			return currentAnimatorStateInfo.fullPathHash != num;
		}
		return true;
	}

	public void SortRivalScoreList(RivalScoreType rivalScoreType)
	{
		_rivalScoreDataList.InitRivalScoreRank();
		switch (rivalScoreType)
		{
		case RivalScoreType.Achivement:
			_rivalScoreDataList.Sort(UserRivalScoreData.CompRivalScoreAchievement);
			_rivalScoreDataList.SetRivalScoreRankAchivement();
			break;
		case RivalScoreType.DeluxScore:
			_rivalScoreDataList.Sort(UserRivalScoreData.CompRivalScoreDeluxscoreMax);
			_rivalScoreDataList.SetRivalScoreRankDeluxScore();
			break;
		}
	}

	public void ChangeRivalScoreBaseImage()
	{
		if (_rivalScoreType == RivalScoreType.None)
		{
			_rivalScoreBaseImage.gameObject.SetActive(value: false);
			_rivalScoreBaseArrow.gameObject.SetActive(value: false);
		}
		else
		{
			_rivalScoreBaseImage.gameObject.SetActive(value: true);
			_rivalScoreBaseArrow.gameObject.SetActive(value: true);
			_rivalScoreBaseImage.ChangeSprite((int)_rivalScoreType);
		}
		UpdateRivalScoreViewData();
	}
}
