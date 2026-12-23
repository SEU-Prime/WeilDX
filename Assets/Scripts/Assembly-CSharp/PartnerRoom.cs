using System.Collections;
using System.Text;
using DB;
using TMPro;
using UI;
using UnityEngine;

public class PartnerRoom : MonoBehaviour
{
	public enum AnimationType
	{
		In,
		DialogIn,
		DialogOut,
		Out
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	[Header("プレゼント数")]
	private TextMeshProUGUI presentNumText;

	[SerializeField]
	[Header("プレゼント個数単位")]
	private TextMeshProUGUI presentNumUnitText;

	[SerializeField]
	[Header("あげる")]
	private TextMeshProUGUI givePresentText;

	[SerializeField]
	[Header("アイテム所持数")]
	private TextMeshProUGUI intimateItemNumText;

	[SerializeField]
	[Header("所持数テキスト")]
	private TextMeshProUGUI intimateItemPossessionText;

	[SerializeField]
	[Header("プレゼント個数単位（所持数側）")]
	private TextMeshProUGUI presentNumPossessionUnitText;

	[SerializeField]
	[Header("親密度ゲージ")]
	private PartnerRoomGauge partnerRoomGauge;

	[SerializeField]
	[Header("プレゼント確認メッセージ")]
	private TextMeshProUGUI presentConfirmMessage;

	[SerializeField]
	[Header("ナビキャラ生成目標")]
	private Transform _naviCharaRoot;

	[SerializeField]
	[Header("パートナー親密度上昇演出")]
	private PartnerEmotionController partnerEmotionController;

	[SerializeField]
	[Header("コレクション獲得ウィンドウ")]
	private CollectionWindow collectionWindow;

	[SerializeField]
	[Header("親密度アイテム+ボタン")]
	private CommonButtonObject intimateButtonPlus;

	[SerializeField]
	[Header("親密度アイテム-ボタン")]
	private CommonButtonObject intimateButtonMinus;

	[SerializeField]
	[Header("次の報酬ゲットまで")]
	private PresentTarget presentTarget;

	[SerializeField]
	[Header("次の報酬ゲットまでテキスト")]
	private TextMeshProUGUI presentTargetText;

	[SerializeField]
	[Header("あと")]
	private TextMeshProUGUI moreText;

	private NavigationCharacter _navigationCharacter;

	private int displayIntimateNum;

	private static readonly int HashIn = Animator.StringToHash("In");

	private static readonly int HashDialogIn = Animator.StringToHash("DialogIn");

	private static readonly int HashDialogOut = Animator.StringToHash("DialogOut");

	private static readonly int HashOut = Animator.StringToHash("Out");

	private const float WaitTimeAnimToDefault = 1.3333334f;

	private void Start()
	{
		RectTransform component = presentNumText.GetComponent<RectTransform>();
		component.anchoredPosition = new Vector2(component.anchoredPosition.x + 22f, component.anchoredPosition.y);
		presentNumUnitText.SetText("");
		givePresentText.SetText("");
		presentTargetText.SetText(PartnerRoomTextID.UntilNextReward.GetName());
		moreText.SetText(PartnerRoomTextID.More.GetName());
		intimateItemPossessionText.SetText(PartnerRoomTextID.Possession.GetName());
		presentNumPossessionUnitText.SetText(PartnerRoomTextID.PresentNumber.GetName());
	}

	private void Update()
	{
	}

	public void SetAnim(AnimationType type)
	{
		switch (type)
		{
		case AnimationType.In:
			animator.SetTrigger(HashIn);
			break;
		case AnimationType.DialogIn:
			animator.SetTrigger(HashDialogIn);
			break;
		case AnimationType.DialogOut:
			animator.SetTrigger(HashDialogOut);
			break;
		case AnimationType.Out:
			animator.SetTrigger(HashOut);
			break;
		}
	}

	public void InPartnerRoom()
	{
		base.gameObject.SetActive(value: true);
		SetAnim(AnimationType.In);
	}

	public void OutPartnerRoom()
	{
		SetAnim(AnimationType.Out);
	}

	public void InPartnerDialog()
	{
		SetAnim(AnimationType.DialogIn);
	}

	public void OutPartnerDialog()
	{
		SetAnim(AnimationType.DialogOut);
	}

	public void CreatePartner(int partnerId)
	{
		if (_navigationCharacter != null)
		{
			Object.Destroy(_navigationCharacter.gameObject);
		}
		NavigationCharacter component = AssetManager.Instance().GetNaviCharaPrefab(partnerId).GetComponent<NavigationCharacter>();
		_navigationCharacter = Object.Instantiate(component, _naviCharaRoot);
	}

	public void PlayPartnerFunLoopOnceTime()
	{
		if (!(_navigationCharacter == null))
		{
			_navigationCharacter.Play(NavigationAnime.FunStartLoop, 0f);
			StartCoroutine(WaitTimeToDefault());
		}
	}

	public void PlayPartnerFunStart()
	{
		if (!(_navigationCharacter == null))
		{
			_navigationCharacter.Play(NavigationAnime.FunStart, 0f);
		}
	}

	private IEnumerator WaitTimeToDefault()
	{
		yield return new WaitForSeconds(1.3333334f);
		_navigationCharacter.Play(NavigationAnime.Default, 0f);
	}

	public void SetPartnerName(string name)
	{
		partnerRoomGauge.SetPartnerName(name);
	}

	public void StartIntimateAnimation(int startNum, int endNum)
	{
		partnerRoomGauge.StartIntimateAnimation(startNum, endNum);
	}

	public void SetPresentNumText(int presentNum)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(PartnerRoomTextID.Give.GetName());
		stringBuilder.Append(" ");
		stringBuilder.Append(presentNum.ToString());
		stringBuilder.Append(" ");
		stringBuilder.Append(PartnerRoomTextID.PresentNumber.GetName());
		presentNumText.text = stringBuilder.ToString();
	}

	public void SetIntimateItemNumText(int intimateItemNum)
	{
		intimateItemNumText.text = intimateItemNum.ToString();
	}

	public void SetPresentConfirmMessageText(string partnerName, int presentNum)
	{
		presentConfirmMessage.text = string.Format(CommonMessageID.ConfirmationOfGiftGiving.GetName(), partnerName, presentNum.ToString());
	}

	public void PlayPartnerEmotionEffectOnceTime()
	{
		partnerEmotionController.PlayAnimationOnceTime();
	}

	public void UpdateDisplayIntimateNumText(int displayIntimateNum)
	{
		partnerRoomGauge.UpdateDisplayIntimateNumText(displayIntimateNum);
	}

	public CollectionWindow GetCollectionWindow()
	{
		return collectionWindow;
	}

	public CommonButtonObject GetIntimateButtonPlus()
	{
		return intimateButtonPlus;
	}

	public CommonButtonObject GetIntimateButtonMinus()
	{
		return intimateButtonMinus;
	}

	public void SetPresentTargetVisable(bool visable)
	{
		presentTarget.gameObject.SetActive(visable);
	}

	public void SetPresentTargetNum(int num)
	{
		presentTarget.SetTargetNum(num);
	}
}
