using System.Collections.Generic;
using DB;
using IO;
using MAI2.Util;
using Mai2.Mai2Cue;
using Mai2.Voice_000001;
using Mai2.Voice_Partner_000001;
using Manager;
using Manager.MaiStudio;
using Manager.UserDatas;
using Mecha;
using UnityEngine;
using UnityEngine.Playables;
using Util;

namespace Monitor.Game
{
	public class GameResultEffectCtrl : MonoBehaviour
	{
		private enum ResultType
		{
			None,
			FullCombo,
			AllPerfect,
			PerfectChallenge,
			KaleidxScopeClear
		}

		[SerializeField]
		[Header("FullCombo")]
		private GameObject _fullComboPrefub;

		private GameObject _fullComboObj;

		private GameObject _fullComboPlusObj;

		private GameObject _fullComboCHNObj;

		[SerializeField]
		[Header("AllPerfect")]
		private GameObject _allPerfectPrefub;

		private GameObject _allPerfectObj;

		private GameObject _allPerfectPlusObj;

		private GameObject _allPerfectCHNObj;

		[SerializeField]
		[Header("FullSync")]
		private GameObject _fullSyncPrefub;

		private GameObject _fullSyncObj;

		private GameObject _fullSyncPlusObj;

		private GameObject _fullSyncCHNObj;

		[SerializeField]
		[Header("FullSyncDX")]
		private GameObject _fullsyncDxPrefub;

		private GameObject _fullsyncDxObj;

		private GameObject _fullsyncDxPlusObj;

		private GameObject _fullsyncDxCHNObj;

		[SerializeField]
		[Header("ChallengeClear")]
		private GameObject _challengeClearPrefub;

		private GameObject _challengeClearObj;

		private GameObject _challengeClearCHNObj;

		[SerializeField]
		[Header("KaleidxScopeClear")]
		private GameObject _kaleidxScopeClearPrefab;

		[SerializeField]
		[Header("KaleidxScopeClear_02")]
		private GameObject _kaleidxScopeClear_02Prefab;

		[SerializeField]
		[Header("KaleidxScopeClear_03")]
		private GameObject _kaleidxScopeClear_03Prefab;

		private GameObject _kaleidxScopeClearObj;

		private KaleidxScopeClearController _kaleidxScopeClearController;

		private GameObject _kaleidxScopeClearCHNObj;

		private GameObject _kaleidxScopeClearJPNObj;

		[SerializeField]
		[Header("ゲーム中達成率")]
		private GameObject _gameAchiveObj;

		[SerializeField]
		[Header("フルコンボ系Root")]
		private GameObject _fcApRootObj;

		[SerializeField]
		[Header("フルシンク系Root")]
		private GameObject _fullSyncRootObj;

		[SerializeField]
		[Header("パフェチャレRoot")]
		private GameObject _challengeRootObj;

		[SerializeField]
		[Header("カレイドスコープRoot")]
		private GameObject _kaleidxScopeRootObj;

		private const string FcApPlusObjectName = "null_PLUS";

		private const string SyncPlusObjectName = "PLUS";

		private const string ChnObjectName = "null_CHN";

		private const string ClearObjectName = "null_Clear";

		private const string ChnClearObjectName = "null_CHN_Clear";

		private bool _playDirector;

		private PlayableDirector _director;

		private int _monitorIndex;

		private int _frameCount;

		private ResultType _resutType;

		private Color32[] _colorTbl = new Color32[8]
		{
			new Color32(byte.MaxValue, 0, 0, byte.MaxValue),
			new Color32(byte.MaxValue, 150, 0, byte.MaxValue),
			new Color32(byte.MaxValue, byte.MaxValue, 0, byte.MaxValue),
			new Color32(0, 135, 0, byte.MaxValue),
			new Color32(0, 41, byte.MaxValue, byte.MaxValue),
			new Color32(0, 100, 190, byte.MaxValue),
			new Color32(150, 0, 190, byte.MaxValue),
			new Color32(byte.MaxValue, 0, 150, byte.MaxValue)
		};

		public void Initialize(int monIndex)
		{
			_monitorIndex = monIndex;
			_playDirector = false;
			_director = base.gameObject.GetComponent<PlayableDirector>();
			_frameCount = 0;
			_resutType = ResultType.None;
			_fullComboObj = Object.Instantiate(_fullComboPrefub, _fcApRootObj.transform);
			_fullComboObj.SetActive(value: false);
			_fullComboPlusObj = Utility.findChildRecursive(_fullComboObj.transform, "null_PLUS").gameObject;
			_fullComboCHNObj = Utility.findChildRecursive(_fullComboObj.transform, "null_CHN")?.gameObject;
			_allPerfectObj = Object.Instantiate(_allPerfectPrefub, _fcApRootObj.transform);
			_allPerfectObj.SetActive(value: false);
			_allPerfectPlusObj = Utility.findChildRecursive(_allPerfectObj.transform, "null_PLUS").gameObject;
			_allPerfectCHNObj = Utility.findChildRecursive(_allPerfectObj.transform, "null_CHN")?.gameObject;
			_fullSyncObj = Object.Instantiate(_fullSyncPrefub, _fullSyncRootObj.transform);
			_fullSyncObj.SetActive(value: false);
			_fullSyncPlusObj = Utility.findChildRecursive(_fullSyncObj.transform, "PLUS").gameObject;
			_fullSyncCHNObj = Utility.findChildRecursive(_fullSyncObj.transform, "null_CHN")?.gameObject;
			_fullsyncDxObj = Object.Instantiate(_fullsyncDxPrefub, _fullSyncRootObj.transform);
			_fullsyncDxObj.SetActive(value: false);
			_fullsyncDxPlusObj = Utility.findChildRecursive(_fullsyncDxObj.transform, "PLUS").gameObject;
			_fullsyncDxCHNObj = Utility.findChildRecursive(_fullsyncDxObj.transform, "null_CHN")?.gameObject;
			_challengeClearObj = Object.Instantiate(_challengeClearPrefub, _challengeRootObj.transform);
			_challengeClearObj.SetActive(value: false);
			_challengeClearCHNObj = Utility.findChildRecursive(_challengeClearObj.transform, "null_CHN")?.gameObject;
			if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.Hope))
			{
				_kaleidxScopeClearObj = Object.Instantiate(_kaleidxScopeClear_02Prefab, _kaleidxScopeRootObj.transform);
			}
			else if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss))
			{
				_kaleidxScopeClearObj = Object.Instantiate(_kaleidxScopeClear_03Prefab, _kaleidxScopeRootObj.transform);
			}
			else
			{
				_kaleidxScopeClearObj = Object.Instantiate(_kaleidxScopeClearPrefab, _kaleidxScopeRootObj.transform);
			}
			_kaleidxScopeClearObj.SetActive(value: false);
			_kaleidxScopeClearController = _kaleidxScopeClearObj.GetComponent<KaleidxScopeClearController>();
			_kaleidxScopeClearJPNObj = Utility.findChildRecursive(_kaleidxScopeClearObj.transform, "null_Clear")?.gameObject;
			_kaleidxScopeClearCHNObj = Utility.findChildRecursive(_kaleidxScopeClearObj.transform, "null_CHN_Clear")?.gameObject;
			_fullComboCHNObj?.SetActive(value: true);
			_allPerfectCHNObj?.SetActive(value: true);
			_fullSyncCHNObj?.SetActive(value: true);
			_fullsyncDxCHNObj?.SetActive(value: true);
			_challengeClearCHNObj?.SetActive(value: true);
			_kaleidxScopeClearCHNObj?.SetActive(value: true);
			_kaleidxScopeClearJPNObj?.SetActive(value: false);
		}

		public void Execute()
		{
			if (_resutType != ResultType.PerfectChallenge && _resutType != ResultType.KaleidxScopeClear)
			{
				return;
			}
			if (_frameCount >= 57 && _frameCount < 140)
			{
				if ((_frameCount - 57) % 12 < 6)
				{
					for (int i = 0; i < 8; i++)
					{
						MechaManager.LedIf[_monitorIndex].SetColorButton((byte)i, _colorTbl[i]);
					}
				}
				else
				{
					for (int j = 0; j < 8; j++)
					{
						MechaManager.LedIf[_monitorIndex].SetColorButton((byte)j, Color.black);
					}
				}
			}
			else if (_frameCount >= 140)
			{
				int num = _frameCount - 140;
				int num2 = num / 6;
				int num3 = num % 6;
				if (num3 == 0)
				{
					for (int k = 0; k < 8; k++)
					{
						int num4 = (k + num2) % 8;
						MechaManager.LedIf[_monitorIndex].SetColorButton((byte)num4, _colorTbl[k]);
					}
				}
				else
				{
					for (int l = 0; l < 8; l++)
					{
						int num5 = (l + num2) % 8;
						int num6 = l - 1;
						if (num6 < 0)
						{
							num6 = 7;
						}
						Color32 color = default(Color32);
						color.r = (byte)(_colorTbl[l].r + (_colorTbl[num6].r - _colorTbl[l].r) / 6 * num3);
						color.g = (byte)(_colorTbl[l].g + (_colorTbl[num6].g - _colorTbl[l].g) / 6 * num3);
						color.b = (byte)(_colorTbl[l].b + (_colorTbl[num6].b - _colorTbl[l].b) / 6 * num3);
						color.a = byte.MaxValue;
						MechaManager.LedIf[_monitorIndex].SetColorButton((byte)num5, color);
					}
				}
			}
			_frameCount++;
		}

		public bool IsEnd()
		{
			if (!_playDirector)
			{
				return true;
			}
			return _director.time >= _director.duration;
		}

		public bool Play()
		{
			int num = -1;
			int num2 = -1;
			int num3 = -1;
			bool flag = false;
			bool flag2 = false;
			if (GameManager.IsKaleidxScopeMode)
			{
				List<UserKaleidxScope> userKaleidxScopeList = Singleton<UserDataManager>.Instance.GetUserData(_monitorIndex).userKaleidxScopeList;
				int gateId = Singleton<KaleidxScopeManager>.Instance.gateId;
				UserKaleidxScope userKaleidxScope = userKaleidxScopeList.Find((UserKaleidxScope a) => a.gateId == gateId);
				if (userKaleidxScope != null && userKaleidxScope.isGateFound && userKaleidxScope.isKeyFound)
				{
					flag2 = true;
				}
			}
			if (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsChallenge && !Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsLifeZero)
			{
				num3 = 388;
				num2 = 275;
				_challengeClearObj.SetActive(value: true);
				flag = true;
				_resutType = ResultType.PerfectChallenge;
			}
			else if (Singleton<KaleidxScopeManager>.Instance.IsLastTrack() && Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsKaleidxScope && !Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).IsLifeZero && flag2)
			{
				num3 = 493;
				num2 = 276;
				int gateId2 = Singleton<KaleidxScopeManager>.Instance.gateId;
				KaleidxScopeClearController.SpriteType spriteType = ConvertGateIdToSpriteType(gateId2);
				_kaleidxScopeClearController.SetSpriteType(spriteType);
				_kaleidxScopeClearObj.SetActive(value: true);
				flag = true;
				_resutType = ResultType.KaleidxScopeClear;
			}
			else
			{
				switch (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).ComboType)
				{
				case PlayComboflagID.Silver:
					num3 = 74;
					num = 62;
					_fullComboObj.SetActive(value: true);
					_fullComboPlusObj.SetActive(value: false);
					flag = true;
					_resutType = ResultType.FullCombo;
					break;
				case PlayComboflagID.Gold:
					num3 = 74;
					num = 11;
					_fullComboObj.SetActive(value: true);
					_fullComboPlusObj.SetActive(value: true);
					flag = true;
					_resutType = ResultType.FullCombo;
					break;
				case PlayComboflagID.AllPerfect:
					num3 = 89;
					num = 63;
					_allPerfectObj.SetActive(value: true);
					_allPerfectPlusObj.SetActive(value: false);
					flag = true;
					_resutType = ResultType.AllPerfect;
					break;
				case PlayComboflagID.AllPerfectPlus:
					num3 = 89;
					num = 12;
					_allPerfectObj.SetActive(value: true);
					_allPerfectPlusObj.SetActive(value: true);
					flag = true;
					_resutType = ResultType.AllPerfect;
					break;
				}
				switch (Singleton<GamePlayManager>.Instance.GetGameScore(_monitorIndex).SyncType)
				{
				case PlaySyncflagID.ChainLow:
					num3 = 84;
					num = 13;
					_fullSyncObj.SetActive(value: true);
					_fullSyncPlusObj.SetActive(value: false);
					flag = true;
					break;
				case PlaySyncflagID.ChainHi:
					num3 = 84;
					num = 14;
					_fullSyncObj.SetActive(value: true);
					_fullSyncPlusObj.SetActive(value: true);
					flag = true;
					break;
				case PlaySyncflagID.SyncLow:
					num3 = 86;
					num = 15;
					_fullsyncDxObj.SetActive(value: true);
					_fullsyncDxPlusObj.SetActive(value: false);
					flag = true;
					break;
				case PlaySyncflagID.SyncHi:
					num3 = 86;
					num = 16;
					_fullsyncDxObj.SetActive(value: true);
					_fullsyncDxPlusObj.SetActive(value: true);
					flag = true;
					break;
				}
			}
			if (flag)
			{
				if (_gameAchiveObj != null)
				{
					_gameAchiveObj.SetActive(value: false);
				}
				_director.Play();
				_playDirector = true;
			}
			if (_resutType == ResultType.FullCombo || _resutType == ResultType.AllPerfect)
			{
				Color32 item = new Color32(0, byte.MaxValue, 0, byte.MaxValue);
				long fadeTime = 500L;
				if (_resutType == ResultType.AllPerfect)
				{
					item = new Color32(byte.MaxValue, 50, 0, byte.MaxValue);
					fadeTime = 300L;
				}
				List<Jvs.LedPwmFadeParam> list = new List<Jvs.LedPwmFadeParam>();
				List<Color32> list2 = new List<Color32>
				{
					Color.black,
					item
				};
				for (int i = 0; i < list2.Count; i++)
				{
					list.Add(new Jvs.LedPwmFadeParam
					{
						StartFadeColor = list2[i],
						EndFadeColor = list2[(i + 1) % list2.Count],
						FadeTime = fadeTime,
						NextIndex = (i + 1) % list2.Count
					});
				}
				int num4 = MechaManager.LedIf.Length;
				int num5 = 0;
				int num6 = 0;
				int num7 = num4;
				switch (_monitorIndex)
				{
				case 0:
					num6 = 0;
					num7 = num4 / 2;
					break;
				case 1:
					num6 = num4 / 2;
					num7 = num4;
					break;
				}
				num7--;
				if (num7 < 0)
				{
					num7 = 0;
				}
				Bd15070_4IF[] ledIf = MechaManager.LedIf;
				foreach (Bd15070_4IF bd15070_4IF in ledIf)
				{
					if (num5 >= num6 && num5 <= num7)
					{
						bd15070_4IF.SetColorMultiAutoFade(list);
					}
					num5++;
				}
			}
			if (-1 != num3)
			{
				SoundManager.PlaySE((Mai2.Mai2Cue.Cue)num3, _monitorIndex);
			}
			if (-1 != num2)
			{
				SoundManager.PlayVoice((Mai2.Voice_000001.Cue)num2, _monitorIndex);
			}
			if (-1 != num)
			{
				SoundManager.PlayPartnerVoice((Mai2.Voice_Partner_000001.Cue)num, _monitorIndex);
			}
			return _playDirector;
		}

		private KaleidxScopeClearController.SpriteType ConvertGateIdToSpriteType(int gateId)
		{
			KaleidxScopeClearController.SpriteType result = KaleidxScopeClearController.SpriteType.Kaleidx_01;
			KaleidxScopeGateData kaleidxScopeGate = Singleton<DataManager>.Instance.GetKaleidxScopeGate(gateId);
			if (kaleidxScopeGate != null)
			{
				result = (KaleidxScopeClearController.SpriteType)kaleidxScopeGate.designDataId;
			}
			return result;
		}
	}
}
