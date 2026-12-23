using IO;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Manager;
using Manager.MaiStudio;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor
{
	public class UnlockMonitor : MonitorBase
	{
		[SerializeField]
		public Animator _anim;

		[SerializeField]
		public RawImage _jacket;

		private bool IsUnlockMaster;

		private bool IsUnlockReMaster;

		private AssetManager _assetManager;

		[SerializeField]
		private UnlockButtonController _buttonController;

		private bool IsSkipEnable;

		private bool IsForceEnd;

		public override void Initialize(int monIndex, bool isActive)
		{
			base.Initialize(monIndex, isActive);
			if (IsActive())
			{
				MechaManager.LedIf[monIndex].ButtonLedReset();
			}
			IsUnlockMaster = false;
			IsUnlockReMaster = false;
			IsSkipEnable = false;
			IsForceEnd = false;
			if (!isActive || !UnlockCheck())
			{
				Main.gameObject.SetActive(value: false);
				Sub.gameObject.SetActive(value: false);
			}
			else
			{
				_buttonController.Initialize(monIndex);
				_buttonController.SetVisible(false, 3);
			}
		}

		public void SetAssetManager(AssetManager asset)
		{
			_assetManager = asset;
		}

		public bool IsUnlock()
		{
			return IsUnlockMaster | IsUnlockReMaster;
		}

		private bool UnlockCheck()
		{
			if (!isPlayerActive || GameManager.IsEventMode)
			{
				return false;
			}
			GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex);
			int musicId = gameScore.SessionInfo.musicId;
			int difficulty = gameScore.SessionInfo.difficulty;
			bool flag = Singleton<NotesListManager>.Instance.HasMasterScore(musicId, monitorIndex);
			bool flag2 = Singleton<NotesListManager>.Instance.HasReMasterScore(musicId, monitorIndex);
			bool flag3 = difficulty >= 2;
			bool flag4 = GameManager.ConvAchiveDecimalToInt(gameScore.GetAchivement()) >= MusicClearrankID.Rank_S.GetAchvement();
			IsUnlockMaster = !flag && flag3 && flag4;
			IsUnlockReMaster = !flag2 && flag3 && flag4;
			if (!Singleton<NotesListManager>.Instance.GetNotesList()[musicId].IsEnable[3])
			{
				IsUnlockMaster = false;
			}
			else if (IsUnlockMaster)
			{
				Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).MusicUnlockMasterList.Add(musicId);
			}
			if (!Singleton<NotesListManager>.Instance.GetNotesList()[musicId].IsEnable[4] || Singleton<DataManager>.Instance.GetMusics()[musicId].subLockType != 0)
			{
				IsUnlockReMaster = false;
			}
			else if (IsUnlockReMaster)
			{
				Singleton<UserDataManager>.Instance.GetUserData(monitorIndex).MusicUnlockReMasterList.Add(musicId);
			}
			if (IsUnlockMaster && IsUnlockReMaster)
			{
				_anim.Play("Master_ReMaster");
			}
			else if (IsUnlockMaster)
			{
				_anim.Play("Master");
			}
			else if (IsUnlockReMaster)
			{
				_anim.Play("ReMaster");
			}
			if (IsUnlock())
			{
				MusicData music = Singleton<DataManager>.Instance.GetMusic(musicId);
				_jacket.texture = _assetManager.GetJacketTexture2D(music.jacketFile);
				SoundManager.PlaySE(Mai2.Mai2Cue.Cue.SE_MASTER_OPEN, monitorIndex);
				SoundManager.PlayVoice(Mai2.Voice_000001.Cue.VO_000133, monitorIndex);
			}
			if (!IsUnlockMaster)
			{
				return IsUnlockReMaster;
			}
			return true;
		}

		public bool IsPlaying()
		{
			if (!isPlayerActive || !IsUnlock() || IsForceEnd)
			{
				return false;
			}
			return _anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f;
		}

		public bool IsEnableSkip()
		{
			if (IsSkipEnable)
			{
				return IsPlaying();
			}
			return false;
		}

		public void SkipAnime()
		{
			_buttonController.SetAnimationActive(3);
			_buttonController.SetVisible(false, 3);
			IsForceEnd = true;
		}

		public override void ViewUpdate()
		{
			_buttonController.ViewUpdate(GameManager.GetGameMSecAdd());
			if (IsPlaying() && !IsSkipEnable && _anim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.333f)
			{
				_buttonController.SetVisible(true, 3);
				IsSkipEnable = true;
			}
		}
	}
}
