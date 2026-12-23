using System;
using System.Collections;
using DB;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Monitor.LoginBonus;
using Process.FriendSeasonRanking;
using TMPro;
using UnityEngine;

namespace Monitor.FriendSeasonRanking
{
	public class FriendSeasonRankingMonitor : MonitorBase
	{
		private enum ButtonEnum
		{
			Button04
		}

		public enum RewardKind
		{
			None,
			Collection,
			Music
		}

		private const string TITLE_SPRITE_PATH = "Common/Sprites/Thumb/UI_CMN_Usertitle_Thumb";

		[SerializeField]
		[Header("メインの表示物切り替え")]
		private GameObject _progressResultMain;

		[SerializeField]
		private GameObject _finishResultMain;

		[SerializeField]
		[Header("メインのアニメーター")]
		private Animator _progressResultAnim;

		[SerializeField]
		private Animator _finishResultAnim;

		[SerializeField]
		[Header("シーズンNo.")]
		private SpriteCounter _progressSeasonNum;

		[SerializeField]
		private SpriteCounter _finishSeasonNum;

		[SerializeField]
		[Header("合計シーズンポイント")]
		private SpriteCounter[] _progressTotalPoint;

		[SerializeField]
		private SpriteCounter[] _finishTotalPoint;

		[SerializeField]
		[Header("シーズンランキング")]
		private SpriteCounter[] _progressRaking;

		[SerializeField]
		private SpriteCounter[] _finishRaking;

		[SerializeField]
		private SpriteCounter[] _finishRakingOutline;

		[SerializeField]
		[Header("シーズンランキング土台")]
		private GameObject[] _progressRakingBase;

		[SerializeField]
		private GameObject[] _finishRakingBase;

		[SerializeField]
		[Header("報酬オブジェクト")]
		private GameObject _rankRewardObj;

		[SerializeField]
		private GameObject _pointGetRewardObj;

		[SerializeField]
		private GameObject _pointNextRewardObj;

		[SerializeField]
		[Header("報酬テキスト")]
		private TextMeshProUGUI _finishRewardText;

		[SerializeField]
		private TextMeshProUGUI _finishRewardRankText;

		[SerializeField]
		private TextMeshProUGUI _progressRewardPointText;

		[SerializeField]
		[Header("プレイポイント")]
		private TextMeshProUGUI _progressPlayPoint;

		[SerializeField]
		[Header("勝利ポイント")]
		private TextMeshProUGUI _progressWinPoint;

		[SerializeField]
		[Header("最終結果1位のエフェクト")]
		private GameObject _finishFirstEffect;

		[SerializeField]
		[Header("最終結果100位のエフェクト")]
		private GameObject _finishHandredEffect;

		[SerializeField]
		[Header("ボタンコントローラー")]
		private FriendSeasonRankingButtonController _buttonController;

		[SerializeField]
		[Header("ブラーオブジェクト")]
		private GameObject _blurObject;

		[SerializeField]
		[Header("ゲットウィンドウ")]
		private CollectionWindow _collectionWindow;

		[SerializeField]
		private MusicWindow _musicWindow;

		[SerializeField]
		[Header("開幕ボーナス")]
		private GameObject _openBonusWindow;

		private bool _isProgressResult;

		private RewardKind _rewardKind;

		private uint _rank;

		private uint _nextRewardPoint;

		private uint _beforePoint;

		private uint _afterPoint;

		private const int CountUpFrame = 10;

		public override void Initialize(int monIndex, bool active)
		{
			base.Initialize(monIndex, active);
			_buttonController.Initialize(monIndex);
		}

		public override void ViewUpdate()
		{
			if (IsActive())
			{
				UpdateButtonAnimation();
			}
		}

		public void SetSeasonPointRankingData(FriendSeasonRankingProcess.ShowResultInfo resultInfo)
		{
			if (resultInfo.isProgressResult)
			{
				_isProgressResult = true;
			}
			_nextRewardPoint = resultInfo.rewardPoint;
			_progressSeasonNum.ChangeText(resultInfo.seasonNo.ToString().PadLeft(2));
			_finishSeasonNum.ChangeText(resultInfo.seasonNo.ToString().PadLeft(2));
			_beforePoint = resultInfo.nowPoint - resultInfo.playPoint - resultInfo.winPoint;
			_afterPoint = resultInfo.nowPoint;
			if (_beforePoint >= 100000)
			{
				_beforePoint = 99999u;
			}
			if (_afterPoint >= 100000)
			{
				_afterPoint = 99999u;
			}
			int num = ((_beforePoint != 0) ? ((int)Math.Log10(_beforePoint)) : 0);
			for (int i = 0; i < _progressTotalPoint.Length; i++)
			{
				if (num == i)
				{
					_progressTotalPoint[i].ChangeText(_beforePoint.ToString());
					_progressTotalPoint[i].gameObject.SetActive(value: true);
				}
				else
				{
					_progressTotalPoint[i].gameObject.SetActive(value: false);
				}
			}
			for (int j = 0; j < _finishTotalPoint.Length; j++)
			{
				if (num == j)
				{
					_finishTotalPoint[j].ChangeText(_beforePoint.ToString());
					_finishTotalPoint[j].gameObject.SetActive(value: true);
				}
				else
				{
					_finishTotalPoint[j].gameObject.SetActive(value: false);
				}
			}
			int num2 = ((resultInfo.rank != 0) ? ((int)Math.Log10(resultInfo.rank)) : (-1));
			_rank = resultInfo.rank;
			for (int k = 0; k < _progressRaking.Length; k++)
			{
				if (num2 == k)
				{
					_progressRaking[k].ChangeText(resultInfo.rank.ToString());
					_progressRakingBase[k].SetActive(value: true);
				}
				else
				{
					_progressRaking[k].gameObject.SetActive(value: false);
					_progressRakingBase[k].SetActive(value: false);
				}
			}
			for (int l = 0; l < _finishRaking.Length; l++)
			{
				if (num2 == l)
				{
					_finishRaking[l].ChangeText(resultInfo.rank.ToString());
					_finishRakingOutline[l].ChangeText(resultInfo.rank.ToString());
					_finishRakingBase[l].SetActive(value: true);
				}
				else
				{
					_finishRaking[l].gameObject.SetActive(value: false);
					_finishRakingOutline[l].gameObject.SetActive(value: false);
					_finishRakingBase[l].SetActive(value: false);
				}
			}
			if (resultInfo.rank == 1)
			{
				_finishFirstEffect.gameObject.SetActive(value: true);
			}
			else
			{
				_finishFirstEffect.gameObject.SetActive(value: false);
			}
			if (resultInfo.rank <= 100)
			{
				_finishHandredEffect.gameObject.SetActive(value: true);
			}
			else
			{
				_finishHandredEffect.gameObject.SetActive(value: false);
			}
			_finishRewardText.text = resultInfo.rewardText;
			_finishRewardRankText.text = resultInfo.rewardRank.ToString();
			_progressRewardPointText.text = resultInfo.rewardPoint.ToString().PadRight(2);
			_progressPlayPoint.text = "+" + resultInfo.playPoint.ToString().PadRight(2);
			_progressWinPoint.text = "+" + resultInfo.winPoint.ToString().PadRight(2);
			_rankRewardObj.SetActive(value: false);
			_pointGetRewardObj.SetActive(value: false);
			_pointNextRewardObj.SetActive(value: false);
			_progressResultMain.SetActive(value: false);
			_finishResultMain.SetActive(value: false);
		}

		public void HideOpenBonus()
		{
			_openBonusWindow.SetActive(value: false);
		}

		public void SetRewardData(int itemType, int itemId)
		{
			RewardDetail rewardDetail = null;
			switch (itemType)
			{
			case 1:
			{
				CharaData chara = Singleton<DataManager>.Instance.GetChara(itemId);
				Texture2D characterTexture2D = AssetManager.Instance().GetCharacterTexture2D(chara.thumbnailName);
				Sprite collectSprite = Sprite.Create(characterTexture2D, new Rect(0f, 0f, characterTexture2D.width, characterTexture2D.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
				_collectionWindow.SetIcon(collectSprite, chara.name.str);
				rewardDetail = _collectionWindow.GetComponent<RewardDetail>();
				_rewardKind = RewardKind.Collection;
				break;
			}
			case 2:
			{
				Texture2D jacketTexture2D = AssetManager.Instance().GetJacketTexture2D(itemId);
				Sprite jacket = Sprite.Create(jacketTexture2D, new Rect(0f, 0f, jacketTexture2D.width, jacketTexture2D.height), new Vector2(0.5f, 0.5f));
				string musicName = Singleton<DataManager>.Instance.GetMusic(itemId)?.name.str;
				_musicWindow.Set(jacket, musicName);
				string infoText = ((itemId < 10000) ? CommonMessageID.LoginBonusReleaseNotesStandard.GetName() : CommonMessageID.LoginBonusReleaseNotesDelux.GetName());
				_musicWindow.SetInfoText(infoText);
				_rewardKind = RewardKind.Music;
				break;
			}
			case 3:
			{
				TitleData title = Singleton<DataManager>.Instance.GetTitle(itemId);
				Sprite collectSprite5 = Resources.Load<Sprite>("Common/Sprites/Thumb/UI_CMN_Usertitle_Thumb");
				_collectionWindow.SetIcon(collectSprite5, title.name.str);
				rewardDetail = _collectionWindow.GetComponent<RewardDetail>();
				_rewardKind = RewardKind.Collection;
				break;
			}
			case 4:
			{
				PlateData plate = Singleton<DataManager>.Instance.GetPlate(itemId);
				Texture2D plateTexture2D = AssetManager.Instance().GetPlateTexture2D(plate.GetID());
				Sprite collectSprite4 = Sprite.Create(plateTexture2D, new Rect(0f, 0f, plateTexture2D.width, plateTexture2D.height), new Vector2(0.5f, 0.5f));
				_collectionWindow.SetNamePlate(collectSprite4, plate.name.str);
				rewardDetail = _collectionWindow.GetComponent<RewardDetail>();
				_rewardKind = RewardKind.Collection;
				break;
			}
			case 5:
			{
				IconData icon = Singleton<DataManager>.Instance.GetIcon(itemId);
				Texture2D iconTexture2D = AssetManager.Instance().GetIconTexture2D(monitorIndex, icon.GetID());
				Sprite collectSprite3 = Sprite.Create(iconTexture2D, new Rect(0f, 0f, iconTexture2D.width, iconTexture2D.height), new Vector2(0.5f, 0.5f));
				_collectionWindow.SetIcon(collectSprite3, icon.name.str);
				rewardDetail = _collectionWindow.GetComponent<RewardDetail>();
				_rewardKind = RewardKind.Collection;
				break;
			}
			case 6:
			{
				FrameData frame = Singleton<DataManager>.Instance.GetFrame(itemId);
				Texture2D frameTexture2D = AssetManager.Instance().GetFrameTexture2D(frame.GetID());
				Sprite collectSprite2 = Sprite.Create(frameTexture2D, new Rect(0f, 0f, frameTexture2D.width, frameTexture2D.height), new Vector2(0.5f, 0.5f));
				_collectionWindow.SetFrame(collectSprite2, frame.name.str);
				rewardDetail = _collectionWindow.GetComponent<RewardDetail>();
				_rewardKind = RewardKind.Collection;
				break;
			}
			case 7:
			{
				TicketData ticket = Singleton<DataManager>.Instance.GetTicket(itemId);
				Sprite sprite = null;
				if (ticket != null)
				{
					sprite = Resources.Load<Sprite>("Common/Sprites/Ticket/" + ticket.filename);
					_collectionWindow.SetIcon(sprite, ticket.detail);
				}
				_collectionWindow.SetInfo(CommonMessageID.TicketDiscardInfo.GetName());
				rewardDetail = _collectionWindow.GetComponent<RewardDetail>();
				_rewardKind = RewardKind.Collection;
				break;
			}
			}
			if (rewardDetail != null)
			{
				rewardDetail.Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
			}
		}

		public void Progress_FadeIn()
		{
			StartCoroutine(Progress_FadeInCoroutine());
		}

		public IEnumerator Progress_FadeInCoroutine()
		{
			if (_isProgressResult)
			{
				_progressResultMain.SetActive(value: true);
			}
			_progressResultAnim.Play("In");
			SoundManager.PlaySE(Cue.SE_RESULT_TAISEN_WINDOW, monitorIndex);
			yield return new WaitForSeconds(0.4f);
			SoundManager.PlaySE(Cue.SE_RESULT_TAISEN_SP_01, monitorIndex);
			yield return new WaitForSeconds(0.1f);
			SoundManager.PlaySE(Cue.SE_RESULT_TAISEN_SP_01, monitorIndex);
		}

		public void Result_FadeIn()
		{
			StartCoroutine(Result_FadeInCoroutine());
		}

		public IEnumerator Result_FadeInCoroutine()
		{
			_finishResultMain.SetActive(value: true);
			_finishResultAnim.Play("In");
			SoundManager.PlaySE(Cue.SE_RESULT_TAISEN_WINDOW, monitorIndex);
			yield return new WaitForSeconds(1.63f);
			PlayRankingSE();
		}

		private void PlayRankingSE()
		{
			if (_rank == 1)
			{
				SoundManager.PlaySE(Cue.SE_RESULT_TAISEN_RANKING_01, monitorIndex);
			}
			else if (_rank <= 10)
			{
				SoundManager.PlaySE(Cue.SE_RESULT_TAISEN_RANKING_02, monitorIndex);
			}
			else
			{
				SoundManager.PlaySE(Cue.SE_RESULT_TAISEN_RANKING_03, monitorIndex);
			}
		}

		public void PointCountUp()
		{
			StartCoroutine(PointCountUpCoroutine());
		}

		public IEnumerator PointCountUpCoroutine()
		{
			if (_beforePoint != _afterPoint)
			{
				SoundManager.PlayLoopSE(Cue.SE_RESULT_TAISEN_SP_COUNTUP, monitorIndex);
			}
			for (int count = 0; count < 10; count++)
			{
				int num = (int)((float)_beforePoint + (float)(_afterPoint - _beforePoint) * (float)count / 10f);
				int num2 = ((num != 0) ? ((int)Math.Log10(num)) : 0);
				for (int i = 0; i < _progressTotalPoint.Length; i++)
				{
					if (num2 == i)
					{
						_progressTotalPoint[i].ChangeText(num.ToString());
						_progressTotalPoint[i].gameObject.SetActive(value: true);
					}
					else
					{
						_progressTotalPoint[i].gameObject.SetActive(value: false);
					}
				}
				yield return new WaitForSeconds(0.05f);
			}
			FixTotalPoint();
		}

		private void FixTotalPoint()
		{
			int num = ((_afterPoint != 0) ? ((int)Math.Log10(_afterPoint)) : 0);
			for (int i = 0; i < _progressTotalPoint.Length; i++)
			{
				if (num == i)
				{
					_progressTotalPoint[i].ChangeText(_afterPoint.ToString());
					_progressTotalPoint[i].gameObject.SetActive(value: true);
				}
				else
				{
					_progressTotalPoint[i].gameObject.SetActive(value: false);
				}
			}
			SoundManager.StopLoopSe(monitorIndex);
			SoundManager.PlaySE(Cue.SE_RESULT_TAISEN_SP_02, monitorIndex);
		}

		public void RewardFadeIn()
		{
			switch (_rewardKind)
			{
			case RewardKind.Collection:
				_collectionWindow.gameObject.SetActive(value: true);
				_collectionWindow.Play2(null);
				SoundManager.PlaySE(Cue.JINGLE_MAP_GET_02, monitorIndex);
				break;
			case RewardKind.Music:
				_musicWindow.gameObject.SetActive(value: true);
				_musicWindow.Play2(null);
				SoundManager.PlaySE(Cue.JINGLE_MAP_GET, monitorIndex);
				break;
			}
			_blurObject.SetActive(value: true);
		}

		public void RewardFadeOut()
		{
			switch (_rewardKind)
			{
			case RewardKind.Collection:
				_collectionWindow.Skip();
				break;
			case RewardKind.Music:
				_musicWindow.Skip();
				break;
			}
			_blurObject.SetActive(value: false);
		}

		public void PointRewardFadeIn()
		{
			if (_nextRewardPoint == 0)
			{
				_pointGetRewardObj.SetActive(value: true);
			}
			else
			{
				_pointNextRewardObj.SetActive(value: true);
			}
			_progressResultAnim.Play("In_INF");
			SoundManager.PlaySE(Cue.SE_MAP_RESULT_NEXT_INFO, base.MonitorIndex);
		}

		public void RankRewardFadeIn()
		{
			if (_rank <= 100)
			{
				_rankRewardObj.SetActive(value: true);
				SoundManager.PlaySE(Cue.SE_STAMP_GET, base.MonitorIndex);
			}
			_finishResultAnim.Play("In_INF");
		}

		public void FadeOut()
		{
			_progressResultAnim.Play("Out");
			_finishResultAnim.Play("Out");
		}

		public void Skip()
		{
			if (_isProgressResult)
			{
				_progressResultMain.SetActive(value: true);
			}
			_progressResultAnim.Play("In_INF");
			StopAllCoroutines();
			FixTotalPoint();
		}

		private void UpdateButtonAnimation()
		{
			if (isPlayerActive)
			{
				_buttonController.ViewUpdate(GameManager.GetGameMSecAdd());
			}
		}

		public void SetButtonIn()
		{
			_buttonController.SetVisible(true, default(int));
		}

		public void SetButtonOK()
		{
			_buttonController.ChangeButtonType(InputManager.ButtonSetting.Button04, ButtonControllerBase.FlatButtonType.Ok);
			_buttonController.SetVisible(true, default(int));
		}

		public void SetButtonSkip()
		{
			_buttonController.SetAnimationActive(0);
		}

		public void SetButtonOut()
		{
			_buttonController.SetVisible(false, default(int));
		}
	}
}
