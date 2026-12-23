using System;
using DB;
using TMPro;
using UI;
using UI.DaisyChainList;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor.MusicSelect.ChainList
{
	public class GenreChainCardObject : ChainObject
	{
		public enum CategoryKind
		{
			Default,
			FriendBattle,
			Utage
		}

		public enum DispType
		{
			ClearNum,
			MusicNum,
			None
		}

		public enum GenreCardPattern
		{
			Default,
			Extend
		}

		[SerializeField]
		[Header("表示パターンアニメ")]
		private Animator _showPatternAnim;

		[SerializeField]
		[Header("コンプアニメ")]
		private Animator _rainbowAnim;

		[SerializeField]
		private Animator _goldAnim;

		[SerializeField]
		private Animator _silverAnim;

		[SerializeField]
		[Header("クリア数＆楽曲数")]
		private GameObject _clearBase;

		[SerializeField]
		private TextMeshProUGUI _clearNum;

		[SerializeField]
		private TextMeshProUGUI _totalNum;

		[SerializeField]
		[Header("楽曲数のみ")]
		private GameObject _musicNumBase;

		[SerializeField]
		private TextMeshProUGUI _musicNum;

		[SerializeField]
		[Header("曲セレのタブ画像")]
		private Image _selectTabImage;

		[SerializeField]
		[Header("各種メダル")]
		private Image _fcapIcon;

		[SerializeField]
		private Image _completeIcon;

		[SerializeField]
		private Image _rankIcon;

		[SerializeField]
		private Image _fcapIconUtage;

		[SerializeField]
		private Image _completeIconUtage;

		[SerializeField]
		private Image _rankIconUtage;

		[SerializeField]
		[Header("ミニカード")]
		private GenreChainCardObject _miniCard;

		[SerializeField]
		private GameObject _mainGenreObject;

		[SerializeField]
		private CanvasGroup _miniCardGroup;

		[SerializeField]
		private CanvasGroup _mainCardGroup;

		[SerializeField]
		[Header("グループ")]
		private GameObject _categoryBase;

		[SerializeField]
		private GameObject _friendBattle;

		[SerializeField]
		private GameObject _utage;

		[SerializeField]
		[Header("宴専用")]
		private MultipleImage _utageMultipleImage;

		[SerializeField]
		private TextMeshProUGUI _utageInfoText;

		[SerializeField]
		[Header("シーズンナンバー")]
		private SpriteCounter _seasonNo;

		[SerializeField]
		private SpriteCounter _seasonNoShadow;

		[SerializeField]
		[Header("シーズン期間")]
		private TextMeshProUGUI _seasonTime;

		[SerializeField]
		[Header("シーズンポイントBase")]
		private GameObject _seasonPointBase;

		[SerializeField]
		[Header("合計シーズンポイント")]
		private SpriteCounter[] _totalPoint;

		[SerializeField]
		[Header("報酬テキスト")]
		private TextMeshProUGUI _rewardText;

		[SerializeField]
		[Header("DBテキスト")]
		private TextMeshProUGUI _textSeason;

		[SerializeField]
		private TextMeshProUGUI _textSeasonPointTitle;

		[SerializeField]
		private TextMeshProUGUI _textSeasonMini;

		[SerializeField]
		private TextMeshProUGUI _textMusicList01;

		[SerializeField]
		private TextMeshProUGUI _textMusicList02;

		[SerializeField]
		[Header("説明文")]
		private TextMeshProUGUI _subTitleText;

		private GenreCardPattern _type;

		public int categoryID { get; set; }

		public int TotalMusicNum { get; set; }

		public void SetCardPattern(GenreCardPattern type)
		{
			_type = type;
			switch (type)
			{
			case GenreCardPattern.Default:
				_showPatternAnim.Play("Type_01");
				break;
			case GenreCardPattern.Extend:
				_showPatternAnim.Play("Type_02");
				break;
			}
		}

		public void SetRankNum(int clearNum, int sNum, int spNum, int ssNum, int sspNum, int sssNum, int ssspNum, bool isExtra)
		{
			string text = clearNum.ToString();
			_totalNum.text = TotalMusicNum.ToString();
			_musicNum.text = TotalMusicNum.ToString();
			if (_clearNum != null)
			{
				_clearNum.text = text;
			}
			bool flag = sNum == TotalMusicNum;
			bool flag2 = ssNum == TotalMusicNum;
			bool flag3 = sssNum == TotalMusicNum;
			if (isExtra)
			{
				_rainbowAnim.gameObject.SetActive(value: false);
				_goldAnim.gameObject.SetActive(value: false);
				_silverAnim.gameObject.SetActive(value: false);
			}
			else if (flag3)
			{
				_rainbowAnim.gameObject.SetActive(value: true);
				_goldAnim.gameObject.SetActive(value: false);
				_silverAnim.gameObject.SetActive(value: false);
			}
			else if (flag2)
			{
				_rainbowAnim.gameObject.SetActive(value: false);
				_goldAnim.gameObject.SetActive(value: true);
				_silverAnim.gameObject.SetActive(value: false);
			}
			else if (flag)
			{
				_rainbowAnim.gameObject.SetActive(value: false);
				_goldAnim.gameObject.SetActive(value: false);
				_silverAnim.gameObject.SetActive(value: true);
			}
			else
			{
				_rainbowAnim.gameObject.SetActive(value: false);
				_goldAnim.gameObject.SetActive(value: false);
				_silverAnim.gameObject.SetActive(value: false);
			}
			switch (_type)
			{
			case GenreCardPattern.Default:
				if (_rainbowAnim.gameObject.activeSelf)
				{
					_rainbowAnim.Play("Color_Rainbow");
				}
				if (_goldAnim.gameObject.activeSelf)
				{
					_goldAnim.Play("Color_Gold");
				}
				if (_silverAnim.gameObject.activeSelf)
				{
					_silverAnim.Play("Color_Silver");
				}
				break;
			case GenreCardPattern.Extend:
				if (_rainbowAnim.gameObject.activeSelf)
				{
					_rainbowAnim.Play("Color_Rainbow02");
				}
				if (_goldAnim.gameObject.activeSelf)
				{
					_goldAnim.Play("Color_Gold02");
				}
				if (_silverAnim.gameObject.activeSelf)
				{
					_silverAnim.Play("Color_Silver02");
				}
				break;
			}
			if (_miniCard != null)
			{
				_miniCard.TotalMusicNum = TotalMusicNum;
				_miniCard.SetRankNum(clearNum, sNum, spNum, ssNum, sspNum, sssNum, ssspNum, isExtra);
			}
			_textMusicList01.text = CommonMessageID.GenreChainCardClearTracks.GetName();
			_textMusicList02.text = CommonMessageID.GenreChainCardTracks.GetName();
		}

		public void SetIconJacket(Sprite fcapIcon, Sprite compIcon, Sprite rankIcon)
		{
			SetSpriteImage(_fcapIcon, fcapIcon);
			SetSpriteImage(_completeIcon, compIcon);
			SetSpriteImage(_rankIcon, rankIcon);
			SetSpriteImage(_fcapIconUtage, fcapIcon);
			SetSpriteImage(_completeIconUtage, compIcon);
			SetSpriteImage(_rankIconUtage, rankIcon);
			if (_miniCard != null)
			{
				_miniCard.SetIconJacket(fcapIcon, compIcon, rankIcon);
			}
		}

		public void SetJacket(Sprite jacket)
		{
			_selectTabImage.sprite = jacket;
			if (_miniCard != null)
			{
				_miniCard.SetJacket(jacket);
			}
		}

		public void IsVisible(bool isVisible)
		{
			base.gameObject.SetActive(isVisible);
		}

		private void SetSpriteImage(Image image, Sprite sprite)
		{
			if (sprite != null)
			{
				image.gameObject.SetActive(value: true);
				image.sprite = sprite;
			}
			else
			{
				image.gameObject.SetActive(value: false);
			}
		}

		public override void ViewUpdate(float syncTimer)
		{
			base.ViewUpdate(syncTimer);
		}

		public void ChangeSize(bool isMainActive)
		{
			if (_miniCard != null)
			{
				if (_miniCardGroup != null)
				{
					_miniCardGroup.alpha = ((!isMainActive) ? 1 : 0);
				}
				if (_mainCardGroup != null)
				{
					_mainCardGroup.alpha = (isMainActive ? 1 : 0);
				}
			}
		}

		public void ChangeKind(CategoryKind kind)
		{
			switch (kind)
			{
			case CategoryKind.Default:
				if (_categoryBase != null)
				{
					_categoryBase.SetActive(value: true);
				}
				if (_friendBattle != null)
				{
					_friendBattle.SetActive(value: false);
				}
				if (_utage != null)
				{
					_utage.SetActive(value: false);
				}
				break;
			case CategoryKind.FriendBattle:
				if (_categoryBase != null)
				{
					_categoryBase.SetActive(value: false);
				}
				if (_friendBattle != null)
				{
					_friendBattle.SetActive(value: true);
				}
				if (_utage != null)
				{
					_utage.SetActive(value: false);
				}
				break;
			case CategoryKind.Utage:
				if (_categoryBase != null)
				{
					_categoryBase.SetActive(value: false);
				}
				if (_friendBattle != null)
				{
					_friendBattle.SetActive(value: false);
				}
				if (_utage != null)
				{
					_utage.SetActive(value: true);
				}
				break;
			}
			if (_miniCard != null)
			{
				_miniCard.ChangeKind(kind);
			}
		}

		public void SetDispType(DispType type)
		{
			switch (type)
			{
			case DispType.ClearNum:
				_clearBase.SetActive(value: true);
				_musicNumBase.SetActive(value: false);
				break;
			case DispType.MusicNum:
				_clearBase.SetActive(value: false);
				_musicNumBase.SetActive(value: true);
				break;
			case DispType.None:
				_clearBase.SetActive(value: false);
				_musicNumBase.SetActive(value: false);
				break;
			}
			if (_miniCard != null)
			{
				_miniCard.SetDispType(type);
			}
		}

		public void SetSubText(string text)
		{
			_subTitleText.text = text;
		}

		public void SetSeasonData(int seasonNo, string seasonTimeText, int point, string rewardText)
		{
			if (_seasonNo != null)
			{
				_seasonNo.ChangeText(seasonNo.ToString().PadLeft(2));
			}
			if (_seasonNoShadow != null)
			{
				_seasonNoShadow.ChangeText(seasonNo.ToString().PadLeft(2));
			}
			if (_seasonTime != null)
			{
				_seasonTime.text = seasonTimeText;
			}
			if (_rewardText != null)
			{
				_rewardText.text = rewardText;
			}
			if (_totalPoint.Length != 0)
			{
				int num = ((point > 0) ? ((int)Math.Log10(point)) : 0);
				for (int i = 0; i < _totalPoint.Length; i++)
				{
					if (num == i)
					{
						_totalPoint[i].ChangeText(point.ToString());
						_totalPoint[i].gameObject.SetActive(value: true);
					}
					else
					{
						_totalPoint[i].gameObject.SetActive(value: false);
					}
				}
			}
			if (_miniCard != null)
			{
				_miniCard.SetSeasonData(seasonNo, seasonTimeText, point, rewardText);
			}
			if (_seasonPointBase != null)
			{
				_seasonPointBase.SetActive(point > 0);
			}
		}

		public void SetUtageUnlockInfo(bool unlock)
		{
			int num = 0;
			if (!unlock)
			{
				num = 1;
			}
			if (_utageMultipleImage != null)
			{
				_utageMultipleImage.ChangeSprite(num);
			}
			SetUtageInfoText(num);
			if (_miniCard != null)
			{
				_miniCard.SetUtageUnlockInfo(unlock);
			}
		}

		private void SetUtageInfoText(int index)
		{
			if (!(_utageInfoText == null))
			{
				switch (index)
				{
				case 0:
					_utageInfoText.text = CommonMessageID.UtageUnlockedInfo.GetName();
					break;
				case 1:
					_utageInfoText.text = CommonMessageID.UtageLockedInfo.GetName();
					break;
				}
			}
		}

		public void ReplaceDBText()
		{
			_textSeason.text = CommonMessageID.FriendSeason.GetName();
			_textSeasonPointTitle.text = CommonMessageID.FriendSeasonTotalSeasonPoint.GetName();
			_textSeasonMini.text = CommonMessageID.FriendSeason.GetName();
		}

		public override void OnCenterIn()
		{
			ChangeSize(isMainActive: true);
		}

		public override void OnCenterOut()
		{
			ChangeSize(isMainActive: false);
		}

		public override void ResetChain()
		{
			_rainbowAnim.gameObject.SetActive(value: false);
			_goldAnim.gameObject.SetActive(value: false);
			_silverAnim.gameObject.SetActive(value: false);
			if (_mainCardGroup != null)
			{
				_mainCardGroup.alpha = 0f;
			}
			if (_miniCard != null)
			{
				_miniCard.ResetChain();
			}
		}
	}
}
