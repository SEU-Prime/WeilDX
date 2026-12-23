using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Monitor.LoginBonus;
using TMPro;
using UnityEngine;

namespace Monitor.CircleFinalResult
{
	public class CircleFinalResultMonitor : MonitorBase
	{
		private enum ButtonEnum
		{
			Button04
		}

		public const int Prize_TopRank_1 = 10;

		public const int Prize_TopRank_2 = 30;

		private const string TITLE_SPRITE_PATH = "Common/Sprites/Thumb/UI_CMN_Usertitle_Thumb";

		[SerializeField]
		[Header("メインの表示物切り替え")]
		private GameObject _finishResultMain;

		[SerializeField]
		[Header("メインのアニメーター")]
		private Animator _finishResultAnim;

		[SerializeField]
		[Header("テキストセット")]
		private TextMeshProUGUI _seasonText;

		[SerializeField]
		private TextMeshProUGUI _circleRankText;

		[SerializeField]
		private TextMeshProUGUI _circlePointText;

		[SerializeField]
		private TextMeshProUGUI _circlePrizeInfoRankText;

		[SerializeField]
		private TextMeshProUGUI _titleLavelText;

		[SerializeField]
		private TextMeshProUGUI _rankLavelText;

		[SerializeField]
		private TextMeshProUGUI _circlePointLavelText;

		[SerializeField]
		[Header("サークルプレート")]
		private CircleRankController _circleRankImage;

		[SerializeField]
		[Header("ボタンコントローラー")]
		private CircleFinalResultButtonController _buttonController;

		[SerializeField]
		[Header("ブラーオブジェクト")]
		private GameObject _blurObject;

		[SerializeField]
		[Header("ゲットウィンドウ")]
		private CollectionWindow _collectionWindow;

		private int _circleRank;

		public override void Initialize(int monIndex, bool active)
		{
			base.Initialize(monIndex, active);
			_buttonController.Initialize(monIndex);
			_titleLavelText.SetText(CircleTextID.CircleFinalResult_TitleText.GetName());
			_rankLavelText.SetText(CircleTextID.CircleFinalResult_RankText.GetName());
			_circlePointLavelText.SetText(CircleTextID.CircleFinalResult_PointText.GetName());
		}

		public override void ViewUpdate()
		{
			if (IsActive())
			{
				UpdateButtonAnimation();
			}
		}

		public void SetMainVisible(bool visible)
		{
			_finishResultMain.SetActive(visible);
		}

		public void SetYearMonthText(int year, int month)
		{
			_seasonText.text = string.Format(CircleTextID.CircleReward_YearMonth.GetName(), year, month);
		}

		public void SetRankPointText(int circleRank, int circlePoint)
		{
			_circleRankText.text = string.Format(CircleTextID.CircleFinalResult_RankNum.GetName(), circleRank);
			_circlePointText.text = string.Format(CircleTextID.CircleFinalResult_PointNum.GetName(), circlePoint);
		}

		public void SetPrizeRankText(int prizeRank)
		{
			_circlePrizeInfoRankText.text = prizeRank.ToString();
		}

		public void SetCirclePlateData(string circleName, CircleClassID circleClassID)
		{
			_circleRankImage.SetCircleName(circleName);
			_circleRankImage.SetCircleClassColor(circleClassID);
		}

		public void SetRewardData(RewardItemType rewardItemType, int itemId)
		{
			RewardDetail rewardDetail = null;
			switch (rewardItemType)
			{
			case RewardItemType.Character:
			{
				CharaData chara = Singleton<DataManager>.Instance.GetChara(itemId);
				Texture2D characterTexture2D = AssetManager.Instance().GetCharacterTexture2D(chara.thumbnailName);
				Sprite collectSprite6 = Sprite.Create(characterTexture2D, new Rect(0f, 0f, characterTexture2D.width, characterTexture2D.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
				_collectionWindow.SetIcon(collectSprite6, chara.name.str);
				rewardDetail = _collectionWindow.GetComponent<RewardDetail>();
				break;
			}
			case RewardItemType.Title:
			{
				TitleData title = Singleton<DataManager>.Instance.GetTitle(itemId);
				Sprite collectSprite5 = Resources.Load<Sprite>("Common/Sprites/Thumb/UI_CMN_Usertitle_Thumb");
				_collectionWindow.SetIcon(collectSprite5, title.name.str);
				rewardDetail = _collectionWindow.GetComponent<RewardDetail>();
				break;
			}
			case RewardItemType.Plate:
			{
				PlateData plate = Singleton<DataManager>.Instance.GetPlate(itemId);
				Texture2D plateTexture2D = AssetManager.Instance().GetPlateTexture2D(plate.GetID());
				Sprite collectSprite4 = Sprite.Create(plateTexture2D, new Rect(0f, 0f, plateTexture2D.width, plateTexture2D.height), new Vector2(0.5f, 0.5f));
				_collectionWindow.SetNamePlate(collectSprite4, plate.name.str);
				rewardDetail = _collectionWindow.GetComponent<RewardDetail>();
				break;
			}
			case RewardItemType.Icon:
			{
				IconData icon = Singleton<DataManager>.Instance.GetIcon(itemId);
				Texture2D iconTexture2D = AssetManager.Instance().GetIconTexture2D(monitorIndex, icon.GetID());
				Sprite collectSprite3 = Sprite.Create(iconTexture2D, new Rect(0f, 0f, iconTexture2D.width, iconTexture2D.height), new Vector2(0.5f, 0.5f));
				_collectionWindow.SetIcon(collectSprite3, icon.name.str);
				rewardDetail = _collectionWindow.GetComponent<RewardDetail>();
				break;
			}
			case RewardItemType.Frame:
			{
				FrameData frame = Singleton<DataManager>.Instance.GetFrame(itemId);
				Texture2D frameTexture2D = AssetManager.Instance().GetFrameTexture2D(frame.GetID());
				Sprite collectSprite2 = Sprite.Create(frameTexture2D, new Rect(0f, 0f, frameTexture2D.width, frameTexture2D.height), new Vector2(0.5f, 0.5f));
				_collectionWindow.SetFrame(collectSprite2, frame.name.str);
				rewardDetail = _collectionWindow.GetComponent<RewardDetail>();
				break;
			}
			case RewardItemType.Ticket:
			{
				TicketData ticket = Singleton<DataManager>.Instance.GetTicket(itemId);
				Sprite collectSprite = Resources.Load<Sprite>("Common/Sprites/Ticket/" + ticket.filename);
				_collectionWindow.SetIcon(collectSprite, ticket.detail);
				_collectionWindow.SetInfo(CommonMessageID.TicketDiscardInfo.GetName());
				rewardDetail = _collectionWindow.GetComponent<RewardDetail>();
				break;
			}
			}
			if (rewardDetail != null)
			{
				rewardDetail.Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
			}
		}

		public bool IsAnimationEnd()
		{
			return _finishResultAnim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;
		}

		public void StartNormalFadeIn()
		{
			_finishResultAnim.Play("In");
			SoundManager.PlaySE(Cue.SE_RESULT_TAISEN_WINDOW, monitorIndex);
		}

		public void StartNormalLoop()
		{
			_finishResultAnim.Play("Loop");
		}

		public void SetCollectionWindowActive(bool visible)
		{
			_collectionWindow.gameObject.SetActive(visible);
		}

		public void StartCollectionWindowFadeIn()
		{
			_collectionWindow.gameObject.SetActive(value: true);
			_collectionWindow.Play2(null);
			SoundManager.PlaySE(Cue.JINGLE_MAP_GET_02, monitorIndex);
			_blurObject.SetActive(value: true);
		}

		public void StartCollectionWindowFadeOut()
		{
			_collectionWindow.Skip();
			_blurObject.SetActive(value: false);
		}

		public void StartTopRankFadeIn()
		{
			_finishResultAnim.Play("In_INF");
			SoundManager.PlaySE(Cue.SE_RESULT_TAISEN_WINDOW, monitorIndex);
		}

		public void StartTopRankLoop()
		{
			_finishResultAnim.Play("Loop_INF");
		}

		public void PlayRankingSE()
		{
			SoundManager.PlaySE(Cue.SE_RESULT_TAISEN_SP_01, monitorIndex);
		}

		public void PlayStampSE()
		{
			SoundManager.PlaySE(Cue.SE_STAMP_GET, base.MonitorIndex);
		}

		private void UpdateButtonAnimation()
		{
			if (isPlayerActive)
			{
				_buttonController.ViewUpdate(GameManager.GetGameMSecAdd());
			}
		}

		public void SetOkButtonVisible(bool visible)
		{
			_buttonController.SetVisible(visible, default(int));
		}

		public void SetButtonNext()
		{
			_buttonController.ChangeButtonType(InputManager.ButtonSetting.Button04, ButtonControllerBase.FlatButtonType.Next);
		}

		public void SetButtonSkip()
		{
			_buttonController.ChangeButtonType(InputManager.ButtonSetting.Button04, ButtonControllerBase.FlatButtonType.Skip);
		}

		public void PlayButtonAnimation()
		{
			_buttonController.SetAnimationActive(0);
		}
	}
}
