using System.Collections.Generic;
using MAI2.Util;
using Mai2.Mai2Cue;
using Manager;
using Manager.MaiStudio;
using Monitor.LoginBonus;
using Net.VO.Mai2;
using UI;
using UnityEngine;

namespace Monitor.GetPresent
{
	public class GetPresentMonitor : MonitorBase
	{
		public enum DispState
		{
			In,
			DispWait,
			Out,
			EndWait,
			End
		}

		[Header("報酬獲得ウィンドウ")]
		[SerializeField]
		[Header("楽曲")]
		private InstantiateGenerator _musicGetGenerator;

		[SerializeField]
		[Header("チケット")]
		private InstantiateGenerator _ticketGetGenerator;

		[SerializeField]
		[Header("キャラクター")]
		private InstantiateGenerator _characterGetGenerator;

		[SerializeField]
		[Header("ネームプレート・フレーム・アイコン")]
		private InstantiateGenerator _collectionGetGenerator;

		[SerializeField]
		[Header("ナビキャラ")]
		private InstantiateGenerator _naviCharaGetGenerator;

		private EventWindowBase _windowController;

		private ItemKind nowInfoItemKind;

		[SerializeField]
		[Header("獲得ウィンドウの親")]
		private GameObject _windowRoot;

		[SerializeField]
		private GetPresentButtonController _buttonController;

		private AssetManager assetManager;

		private long InputLockTime;

		private const long SkipLockTime = 1000L;

		private const long NextWaitTime = 8000L;

		private DispState state = DispState.End;

		private List<int> infoList = new List<int>();

		private int infoIndex;

		public override void Initialize(int monIndex, bool active)
		{
			base.Initialize(monIndex, active);
		}

		public void SetAssetManager(AssetManager manager)
		{
			assetManager = manager;
		}

		public override void ViewUpdate()
		{
			InputLockTime += GameManager.GetGameMSecAdd();
			switch (state)
			{
			case DispState.In:
				state = DispState.DispWait;
				SetPresent(infoList[infoIndex]);
				InputLockTime = 0L;
				break;
			case DispState.DispWait:
				if ((InputLockTime > 1000 && InputManager.GetButtonDown(base.MonitorIndex, InputManager.ButtonSetting.Button04)) || InputLockTime > 8000)
				{
					_windowController.Skip();
					GetWindowCallback(base.MonitorIndex);
				}
				break;
			case DispState.Out:
				infoIndex++;
				if (infoIndex >= infoList.Count)
				{
					state = DispState.EndWait;
					_buttonController.SetVisible(false, 3);
				}
				else
				{
					state = DispState.In;
				}
				break;
			case DispState.EndWait:
				state = DispState.End;
				break;
			}
			_buttonController.ViewUpdate(GameManager.GetGameMSecAdd());
		}

		public bool IsState(DispState _state)
		{
			return state == _state;
		}

		public void SetInfoList(List<int> list)
		{
			infoList = list;
			if (infoList.Count == 0)
			{
				state = DispState.EndWait;
				return;
			}
			state = DispState.In;
			infoIndex = 0;
			_buttonController.Initialize(base.MonitorIndex);
			_buttonController.SetVisible(true, 3);
		}

		private void GetWindowCallback(int playerIndex)
		{
			state = DispState.Out;
			_buttonController.SetAnimationActive(3);
		}

		private void SetPresent(int item)
		{
			ItemKind itemType = (ItemKind)0;
			int itemId = 0;
			if (Singleton<DataManager>.Instance.ConvertPresentID2Item(item, out itemId, out itemType))
			{
				switch (itemType)
				{
				case ItemKind.Music:
				{
					Texture2D jacketTexture2D = assetManager.GetJacketTexture2D(itemId);
					Sprite sprite3 = Sprite.Create(jacketTexture2D, new Rect(0f, 0f, jacketTexture2D.width, jacketTexture2D.height), new Vector2(0.5f, 0.5f));
					string text3 = Singleton<DataManager>.Instance.GetMusic(itemId)?.name.str;
					PlayGetMusic(sprite3, text3);
					break;
				}
				case ItemKind.Ticket:
				{
					Sprite sprite6 = Resources.Load<Sprite>(Singleton<TicketManager>.Instance.GetGetWindowFileName(itemId));
					string ticketName = Singleton<TicketManager>.Instance.GetTicketName(itemId);
					PlayGetTicket(sprite6, ticketName);
					break;
				}
				case ItemKind.Character:
				{
					Texture2D characterTexture2D = assetManager.GetCharacterTexture2D(itemId);
					Sprite sprite4 = Sprite.Create(characterTexture2D, new Rect(0f, 0f, characterTexture2D.width, characterTexture2D.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
					string text4 = Singleton<DataManager>.Instance.GetChara(itemId)?.name.str;
					PlayGetCharacter(sprite4, text4);
					break;
				}
				case ItemKind.Icon:
				{
					Texture2D iconTexture2D = assetManager.GetIconTexture2D(monitorIndex, itemId);
					Sprite sprite7 = Sprite.Create(iconTexture2D, new Rect(0f, 0f, iconTexture2D.width, iconTexture2D.height), new Vector2(0.5f, 0.5f));
					string text6 = Singleton<DataManager>.Instance.GetIcon(itemId)?.name.str;
					PlayGetIcon(sprite7, text6);
					break;
				}
				case ItemKind.Plate:
				{
					Texture2D plateTexture2D = assetManager.GetPlateTexture2D(itemId);
					Sprite sprite2 = Sprite.Create(plateTexture2D, new Rect(0f, 0f, plateTexture2D.width, plateTexture2D.height), new Vector2(0.5f, 0.5f));
					string text2 = Singleton<DataManager>.Instance.GetPlate(itemId)?.name.str;
					PlayGetPlate(sprite2, text2);
					break;
				}
				case ItemKind.Frame:
				{
					Texture2D frameTexture2D = assetManager.GetFrameTexture2D(itemId);
					Sprite sprite5 = Sprite.Create(frameTexture2D, new Rect(0f, 0f, frameTexture2D.width, frameTexture2D.height), new Vector2(0.5f, 0.5f));
					string text5 = Singleton<DataManager>.Instance.GetFrame(itemId)?.name.str;
					PlayGetFrame(sprite5, text5);
					break;
				}
				case ItemKind.Title:
				{
					Sprite sprite = Resources.Load<Sprite>("Common/Sprites/Thumb/UI_CMN_Usertitle_Thumb");
					string text = Singleton<DataManager>.Instance.GetTitle(itemId)?.name.str;
					PlayGetTitle(sprite, text);
					break;
				}
				case ItemKind.Partner:
				{
					PartnerData partner = Singleton<DataManager>.Instance.GetPartner(itemId);
					PlayGetPartner(partner.naviChara.id, partner.name);
					break;
				}
				case ItemKind.Present:
				case ItemKind.MusicMas:
				case ItemKind.MusicRem:
				case ItemKind.MusicSrg:
					break;
				}
			}
		}

		private void PlayGetMusic(Sprite sprite, string name)
		{
			Object.Destroy(_windowController);
			_windowController = _musicGetGenerator.Instantiate<EventWindowBase>();
			((MusicWindow)_windowController).gameObject.SetActive(value: true);
			((MusicWindow)_windowController).Set(sprite, name);
			((MusicWindow)_windowController).Play(null);
			SoundManager.PlaySE(Cue.SE_INFO_NORMAL, monitorIndex);
		}

		private void PlayGetTicket(Sprite sprite, string name)
		{
			Object.Destroy(_windowController);
			_windowController = _ticketGetGenerator.Instantiate<EventWindowBase>();
			((GetTicketWindow)_windowController).gameObject.SetActive(value: true);
			((GetTicketWindow)_windowController).SetTicket(sprite, name);
			((GetTicketWindow)_windowController).Play(null);
			SoundManager.PlaySE(Cue.JINGLE_CHARA_GET, monitorIndex);
		}

		private void PlayGetCharacter(Sprite sprite, string name)
		{
			Object.Destroy(_windowController);
			_windowController = _characterGetGenerator.Instantiate<EventWindowBase>();
			((CharaWindow)_windowController).gameObject.SetActive(value: true);
			((CharaWindow)_windowController).Set(sprite, name);
			((CharaWindow)_windowController).Play(null);
		}

		private void PlayGetIcon(Sprite sprite, string name)
		{
			Object.Destroy(_windowController);
			_windowController = _collectionGetGenerator.Instantiate<EventWindowBase>();
			_windowController.GetComponent<RewardDetail>().Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
			((CollectionWindow)_windowController).gameObject.SetActive(value: true);
			((CollectionWindow)_windowController).SetIcon(sprite, name);
			((CollectionWindow)_windowController).Play(null);
			SoundManager.PlaySE(Cue.JINGLE_MAP_GET_02, monitorIndex);
		}

		private void PlayGetPlate(Sprite sprite, string name)
		{
			Object.Destroy(_windowController);
			_windowController = _collectionGetGenerator.Instantiate<EventWindowBase>();
			_windowController.GetComponent<RewardDetail>().Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
			((CollectionWindow)_windowController).gameObject.SetActive(value: true);
			((CollectionWindow)_windowController).SetNamePlate(sprite, name);
			((CollectionWindow)_windowController).Play(null);
			SoundManager.PlaySE(Cue.JINGLE_MAP_GET_02, monitorIndex);
		}

		private void PlayGetFrame(Sprite sprite, string name)
		{
			Object.Destroy(_windowController);
			_windowController = _collectionGetGenerator.Instantiate<EventWindowBase>();
			_windowController.GetComponent<RewardDetail>().Initialize(LoginBonusMonitor.CollectionInfoType.CollectionGet);
			((CollectionWindow)_windowController).gameObject.SetActive(value: true);
			((CollectionWindow)_windowController).SetFrame(sprite, name);
			((CollectionWindow)_windowController).Play(null);
			SoundManager.PlaySE(Cue.JINGLE_MAP_GET_02, monitorIndex);
		}

		private void PlayGetTitle(Sprite sprite, string name)
		{
			PlayGetIcon(sprite, name);
		}

		private void PlayGetPartner(int _naviCharaId, StringID partnerName)
		{
			Object.Destroy(_windowController);
			_windowController = _naviCharaGetGenerator.Instantiate<EventWindowBase>();
			ShopPartnerGetWindow shopPartnerGetWindow = (ShopPartnerGetWindow)_windowController;
			if (shopPartnerGetWindow != null)
			{
				shopPartnerGetWindow.gameObject.SetActive(value: true);
				shopPartnerGetWindow.Initalize(_naviCharaId, partnerName.id, partnerName.str, monitorIndex);
				shopPartnerGetWindow.ChangeState(ShopPartnerGetWindow.State.FadeInEnter);
				shopPartnerGetWindow.Play(null);
			}
		}
	}
}
