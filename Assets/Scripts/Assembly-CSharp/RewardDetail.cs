using DB;
using Monitor.LoginBonus;
using TMPro;
using UI;
using UnityEngine;

public class RewardDetail : MonoBehaviour
{
	[SerializeField]
	[Header("報酬インフォテキスト")]
	private TextMeshProUGUI _infoText;

	[SerializeField]
	[Header("フレームイメージ")]
	private MultipleImage _frameImage;

	[SerializeField]
	[Header("閉じるボタン")]
	private GameObject _closeButtonObj;

	private Animator _closeButtonAnim;

	private GameObject _closeButtonImageObj;

	public void Initialize(LoginBonusMonitor.CollectionInfoType collectionInfoType)
	{
		_infoText.text = "未定義または未実装のタイプです";
		switch (collectionInfoType)
		{
		case LoginBonusMonitor.CollectionInfoType.CollectionGet:
			_infoText.text = CommonMessageID.CollectionWindowTextCollection.GetName();
			break;
		case LoginBonusMonitor.CollectionInfoType.StampItem:
			_infoText.text = CommonMessageID.CollectionWindowTextStamp.GetName();
			break;
		case LoginBonusMonitor.CollectionInfoType.ItemGet:
			_infoText.text = CommonMessageID.CollectionWindowTextItem.GetName();
			break;
		}
		_frameImage.ChangeSprite((int)collectionInfoType);
		_closeButtonObj.SetActive(value: true);
		_closeButtonImageObj = _closeButtonObj.transform.GetChild(0).gameObject;
		_closeButtonAnim = _closeButtonObj.GetComponent<Animator>();
		PlayanimationCloseButton("Loop");
		SetActiveCloseButton(isActive: false);
	}

	public void PlayanimationCloseButton(string state)
	{
		_closeButtonAnim.Play(state);
	}

	public void SetActiveCloseButton(bool isActive)
	{
		_closeButtonImageObj.SetActive(isActive);
	}
}
