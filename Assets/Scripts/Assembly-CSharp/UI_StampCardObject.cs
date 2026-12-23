using UI;
using UnityEngine;

public class UI_StampCardObject : UI_StampBase
{
	[SerializeField]
	[Header("虫眼鏡アイコンアニメーター")]
	private Animator _zoomAnimator;

	[SerializeField]
	[Header("スタンプカード下地")]
	private MultipleImage _stampCardRBack_Base;

	[SerializeField]
	private MultipleImage _stampCardR_Base;

	[SerializeField]
	private MultipleImage _stampCardL_Base;

	[SerializeField]
	[Header("スタンプカード")]
	private MultipleImage _stampCard;

	[SerializeField]
	[Header("日付")]
	private UI_StampDateTime _dateTime;

	public override void Initialize(int id, string dateTime)
	{
		_stampCardRBack_Base.ChangeSprite(id);
		_stampCardR_Base.ChangeSprite(id);
		_stampCardL_Base.ChangeSprite(id);
		_stampCard.ChangeSprite(id);
		_dateTime.gameObject.SetActive(dateTime != "");
		_dateTime.Initialize(dateTime);
	}

	public void SetActiveZoomIcon(bool isActive)
	{
		if (_zoomAnimator.gameObject.activeSelf != isActive)
		{
			_zoomAnimator.gameObject.SetActive(isActive);
		}
	}

	public void Play(int hash)
	{
		_zoomAnimator.Play(hash);
	}
}
