using System.Collections.Generic;
using DB;
using MAI2.Util;
using MAI2System;
using Mai2.Mai2Cue;
using Manager;
using Manager.UserDatas;
using UnityEngine;

namespace Monitor.Game
{
	public class GameCtrl : MonoBehaviour
	{
		[SerializeField]
		[Header("ノーツなどの親")]
		private GameObject _NoteRoot;

		protected bool _debugSkipNow;

		private const int ButtonNum = 8;

		private const int CenterNum = 1;

		private const int TapMaxNum = 64;

		private const int HoldMaxNum = 64;

		private const int BreakHoldMaxNum = 64;

		private const int StarMaxNum = 64;

		private const int BreakMaxNum = 64;

		private const int BreakStarMaxNum = 64;

		private const int TouchBMaxNum = 64;

		private const int TouchCMaxNum = 8;

		private const int SlideMaxNum = 24;

		private const int FanSlideMaxNum = 4;

		private const int SlideArrowMaxNum = 640;

		private const int SlideJudgeNum = 16;

		private const int GuideMaxNum = 128;

		private const int BarGuideMaxNum = 12;

		private static float _noteStartPos;

		private static float _noteEndPos;

		private static readonly float[] TouchStartPosY = new float[5];

		private int _slideJudgeIndex;

		[SerializeField]
		[Header("ランチャーオブジェクト群")]
		private GameObject _noteLauncherLayer;

		[SerializeField]
		private GameObject _touchBLauncherLayer;

		[SerializeField]
		private GameObject _touchELauncherLayer;

		[SerializeField]
		private GameObject _touchALauncherLayer;

		[SerializeField]
		private GameObject _touchDLauncherLayer;

		[SerializeField]
		private GameObject _touchCLauncherLayer;

		[SerializeField]
		private GameObject _barGuideLayer;

		[SerializeField]
		private GameObject _slideLaneLayer;

		[SerializeField]
		private GameObject _trackSkipLaneLayer;

		[SerializeField]
		[Header("オブジェクトプール群")]
		private GameObject _NotePool;

		private GameObject _tapListParent;

		private GameObject _holdListParent;

		private GameObject _breakHoldListParent;

		private GameObject _starListParent;

		private GameObject _breakStarListParent;

		private GameObject _breakListParent;

		private GameObject _touchListParent;

		private GameObject _touchCTapListParent;

		private GameObject _touchHoldListParent;

		private GameObject _touchCHoldListParent;

		private GameObject _barGuideListParent;

		private GameObject _slideListParent;

		private GameObject _fanSlideListParent;

		private GameObject _guideListParent;

		private GameObject _slideJudgeListParent;

		[SerializeField]
		[Header("ムービーマスク")]
		private GameObject _movieMaskObj;

		private SpriteRenderer _movieMaskSprite;

		private float _movieMaskAlpha;

		[SerializeField]
		private SpriteRenderer _movieSprite;

		[SerializeField]
		private GameObject _tapCEffectObject;

		[SerializeField]
		private GameObject _guideEndPointObj;

		[SerializeField]
		[Header("テクスチャプリローダー")]
		private GameSpritePreLoader _TexturePreLoader;

		private double debugTimer;

		private long preCount;

		private long diffCount;

		private List<GameObject> _launcherObjectList;

		private List<GameObject> _touchBLauncherObjectList;

		private List<GameObject> _touchELauncherObjectList;

		private List<GameObject> _touchALauncherObjectList;

		private List<GameObject> _touchDLauncherObjectList;

		private List<GameObject> _touchCLauncherObjectList;

		private List<GameObject> _slideLauncherObjectList;

		private List<TapNote> _tapObjectList;

		private List<HoldNote> _holdObjectList;

		private List<BreakHoldNote> _breakHoldObjectList;

		private List<StarNote> _starObjectList;

		private List<BreakStarNote> _breakStarObjectList;

		private List<BreakNote> _breakObjectList;

		private List<TouchNoteB> _touchBObjectList;

		private List<TouchNoteC> _touchCTapObjectList;

		private List<TouchHoldC> _touchBHoldObjectList;

		private List<TouchHoldC> _touchCHoldObjectList;

		private List<SlideRoot> _slideObjectList;

		private List<SlideFan> _fanSlideObjectList;

		private List<NoteGuide> _guideObjectList;

		private List<SpriteRenderer> _arrowObjectList;

		private List<BreakSlide> _breakArrowObjectList;

		private List<BarGuide> _barGuideObjectList;

		private List<TouchEffect> _touchEffectObjectList;

		private List<JudgeGrade> _judgeGradeObjectList;

		private List<JudgeTouchGrade> _judgeGradeTouchBObjectList;

		private List<TouchEffect> _touchEffectBObjectList;

		private List<TouchReserve> _touchReserveBObjectList;

		private List<JudgeTouchGrade> _judgeGradeTouchEObjectList;

		private List<TouchEffect> _touchEffectEObjectList;

		private List<TouchReserve> _touchReserveEObjectList;

		private List<JudgeTouchGrade> _judgeGradeTouchAObjectList;

		private List<TouchEffect> _touchEffectAObjectList;

		private List<TouchReserve> _touchReserveAObjectList;

		private List<JudgeTouchGrade> _judgeGradeTouchDObjectList;

		private List<TouchEffect> _touchEffectDObjectList;

		private List<TouchReserve> _touchReserveDObjectList;

		private List<JudgeTouchGrade> _judgeGradeTouchCObjectList;

		private List<TouchEffect> _touchEffectCObjectList;

		private List<TouchReserve> _touchReserveCObjectList;

		private List<SlideJudge> _judgeSlideObjectList;

		private TapCEffect _tapCEffectObj;

		private TrackSkip _trackSkipObject;

		private QuickRetry _quickRetry;

		private List<NoteBase> _activeNoteList = new List<NoteBase>(192);

		private List<SlideRoot> _activeSlideList = new List<SlideRoot>(28);

		private List<SpriteRenderer> _activeArrowList = new List<SpriteRenderer>(640);

		private List<BreakSlide> _activeBreakArrowList = new List<BreakSlide>(640);

		private const string _noteStartName = "NoteStart";

		private const string _noteEndName = "NoteEnd";

		private int SlideArrowSortingOrderNum;

		protected float _barTime;

		protected int monitorIndex;

		protected int preLoadedFrame;

		protected const int PreLoadWaitFrame = 10;

		private NotesManager NoteMng;

		private GameMonitor.GameModeEnum GameMode;

		private bool isActive;

		private List<TouchReserve.ReserveData> _targetIndexs = new List<TouchReserve.ReserveData>();

		private float guideSpeed4BeatTap;

		private float guideSpeed4BeatTouch;

		private float apperMsecTap;

		private float apperMsecTouch;

		public int MonitorIndex => monitorIndex;

		public static float NoteStartPos()
		{
			return _noteStartPos;
		}

		public static float NoteEndPos()
		{
			return _noteEndPos;
		}

		public static float TouchStartPos(int touchArea)
		{
			return TouchStartPosY[touchArea];
		}

		private GameCtrl()
		{
			_noteLauncherLayer = null;
			_touchELauncherLayer = null;
			_barGuideLayer = null;
			_slideLaneLayer = null;
			NoteMng = null;
			isActive = false;
			SlideArrowSortingOrderNum = 0;
		}

		public void SetNoteManager(NotesManager noteMng)
		{
			NoteMng = noteMng;
		}

		public void Initialize(int monIndex, GameMonitor.GameModeEnum gameMode)
		{
			monitorIndex = monIndex;
			GameMode = gameMode;
			preLoadedFrame = 0;
			if (Singleton<UserDataManager>.Instance.GetUserData(monIndex).IsEntry || GameMode == GameMonitor.GameModeEnum.Advertise)
			{
				isActive = true;
				CreateNoteLuncher();
				CreateNotePool();
				Singleton<GameSingleCueCtrl>.Instance.Initialize(monIndex);
				UserOption userOption = Singleton<GamePlayManager>.Instance.GetGameScore(monIndex).UserOption;
				_guideEndPointObj.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Process/Game/Sprites/Outline/Outline_" + $"{(int)userOption.OutlineDesign:D2}");
				_movieMaskAlpha = userOption.GetBgBrightness();
				if (GameMode == GameMonitor.GameModeEnum.Advertise)
				{
					_movieMaskAlpha = OptionMoviebrightnessID.Bright_3.GetValue();
				}
				else
				{
					_movieMaskAlpha = userOption.GetBgBrightness();
				}
				if (!GameManager.IsNoteCheckMode)
				{
					_tapCEffectObj.PreLoad();
					foreach (TouchEffect touchEffectObject in _touchEffectObjectList)
					{
						touchEffectObject.PreLoad();
					}
					foreach (TouchEffect touchEffectBObject in _touchEffectBObjectList)
					{
						touchEffectBObject.PreLoad();
					}
					foreach (TouchEffect touchEffectEObject in _touchEffectEObjectList)
					{
						touchEffectEObject.PreLoad();
					}
					foreach (TouchEffect touchEffectAObject in _touchEffectAObjectList)
					{
						touchEffectAObject.PreLoad();
					}
					foreach (TouchEffect touchEffectDObject in _touchEffectDObjectList)
					{
						touchEffectDObject.PreLoad();
					}
					foreach (TouchEffect touchEffectCObject in _touchEffectCObjectList)
					{
						touchEffectCObject.PreLoad();
					}
					foreach (JudgeGrade judgeGradeObject in _judgeGradeObjectList)
					{
						judgeGradeObject.PreLoad();
					}
					foreach (JudgeTouchGrade judgeGradeTouchBObject in _judgeGradeTouchBObjectList)
					{
						judgeGradeTouchBObject.PreLoad();
					}
					foreach (JudgeTouchGrade judgeGradeTouchEObject in _judgeGradeTouchEObjectList)
					{
						judgeGradeTouchEObject.PreLoad();
					}
					foreach (JudgeTouchGrade judgeGradeTouchAObject in _judgeGradeTouchAObjectList)
					{
						judgeGradeTouchAObject.PreLoad();
					}
					foreach (JudgeTouchGrade judgeGradeTouchDObject in _judgeGradeTouchDObjectList)
					{
						judgeGradeTouchDObject.PreLoad();
					}
					foreach (JudgeTouchGrade judgeGradeTouchCObject in _judgeGradeTouchCObjectList)
					{
						judgeGradeTouchCObject.PreLoad();
					}
					foreach (SlideJudge judgeSlideObject in _judgeSlideObjectList)
					{
						judgeSlideObject.PreLoad();
					}
				}
				guideSpeed4BeatTap = GameManager.GetNoteSpeedForBeat((int)userOption.GetNoteSpeed);
				guideSpeed4BeatTouch = GameManager.GetTouchSpeedForBeat((int)userOption.GetTouchSpeed);
				apperMsecTap = guideSpeed4BeatTap * 8f;
				apperMsecTouch = guideSpeed4BeatTouch * 5f;
			}
			else
			{
				isActive = false;
				_guideEndPointObj.GetComponent<SpriteRenderer>().color = new Color(0f, 0f, 0f, 0f);
			}
			_movieMaskSprite = _movieMaskObj.GetComponent<SpriteRenderer>();
			_movieMaskSprite.color = new Color(0f, 0f, 0f, 1f);
			if (monIndex == 0 && !GameManager.IsNoteCheckMode)
			{
				Object.Instantiate(_TexturePreLoader, base.transform);
			}
			SlideArrowSortingOrderNum = 0;
			NoteJudge.Initialize();
		}

		public bool IsReady()
		{
			preLoadedFrame++;
			if (preLoadedFrame > 10)
			{
				_tapCEffectObj.Stop();
				foreach (TouchEffect touchEffectObject in _touchEffectObjectList)
				{
					touchEffectObject.StopAll();
				}
				foreach (TouchEffect touchEffectBObject in _touchEffectBObjectList)
				{
					touchEffectBObject.StopAll();
				}
				foreach (TouchEffect touchEffectEObject in _touchEffectEObjectList)
				{
					touchEffectEObject.StopAll();
				}
				foreach (TouchEffect touchEffectAObject in _touchEffectAObjectList)
				{
					touchEffectAObject.StopAll();
				}
				foreach (TouchEffect touchEffectDObject in _touchEffectDObjectList)
				{
					touchEffectDObject.StopAll();
				}
				foreach (TouchEffect touchEffectCObject in _touchEffectCObjectList)
				{
					touchEffectCObject.StopAll();
				}
				foreach (JudgeGrade judgeGradeObject in _judgeGradeObjectList)
				{
					judgeGradeObject.PreLoadStop();
				}
				foreach (JudgeTouchGrade judgeGradeTouchBObject in _judgeGradeTouchBObjectList)
				{
					judgeGradeTouchBObject.PreLoadStop();
				}
				foreach (JudgeTouchGrade judgeGradeTouchEObject in _judgeGradeTouchEObjectList)
				{
					judgeGradeTouchEObject.PreLoadStop();
				}
				foreach (JudgeTouchGrade judgeGradeTouchAObject in _judgeGradeTouchAObjectList)
				{
					judgeGradeTouchAObject.PreLoadStop();
				}
				foreach (JudgeTouchGrade judgeGradeTouchDObject in _judgeGradeTouchDObjectList)
				{
					judgeGradeTouchDObject.PreLoadStop();
				}
				foreach (JudgeTouchGrade judgeGradeTouchCObject in _judgeGradeTouchCObjectList)
				{
					judgeGradeTouchCObject.PreLoadStop();
				}
				foreach (SlideJudge judgeSlideObject in _judgeSlideObjectList)
				{
					judgeSlideObject.PreLoadStop();
				}
				return true;
			}
			return false;
		}

		public void SetMovieSize(uint height, uint width)
		{
			_movieSprite.size = new Vector2(width, height);
		}

		public void UpdateMovie()
		{
			float currentMsec = NotesManager.GetCurrentMsec();
			if ((double)currentMsec <= 500.0)
			{
				_movieMaskSprite.color = new Color(0f, 0f, 0f, Mathf.Lerp(1f, _movieMaskAlpha, currentMsec / 500f));
			}
			else
			{
				_movieMaskSprite.color = new Color(0f, 0f, 0f, _movieMaskAlpha);
			}
		}

		public bool UpdateCtrl()
		{
			bool result = false;
			if (!_NoteRoot.activeSelf)
			{
				return result;
			}
			GameScoreList gameScore = Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex);
			UserOption userOption = gameScore.UserOption;
			if (!gameScore.IsTrackSkip)
			{
				float num = 0f;
				foreach (NoteData note in NoteMng.getReader().GetNoteList())
				{
					if (note == null)
					{
						continue;
					}
					if (!note.type.isAllSlide())
					{
						if (NotesManager.GetCurrentMsec() - 33f > note.time.msec && !note.playAnsSoundHead)
						{
							Singleton<GameSingleCueCtrl>.Instance.ReserveAnswerSe(MonitorIndex);
							note.playAnsSoundHead = true;
						}
						if (note.type.isHold() && NotesManager.GetCurrentMsec() - 33f > note.end.msec && !note.playAnsSoundTail)
						{
							Singleton<GameSingleCueCtrl>.Instance.ReserveAnswerSe(MonitorIndex);
							note.playAnsSoundTail = true;
						}
					}
					if (note.isUsed)
					{
						continue;
					}
					switch (note.type.getEnum())
					{
					case NotesTypeID.Def.Begin:
					case NotesTypeID.Def.Break:
					case NotesTypeID.Def.ExTap:
					case NotesTypeID.Def.Hold:
					case NotesTypeID.Def.ExHold:
					case NotesTypeID.Def.Star:
					case NotesTypeID.Def.BreakStar:
					case NotesTypeID.Def.ExStar:
					case NotesTypeID.Def.ExBreakTap:
					case NotesTypeID.Def.BreakHold:
					case NotesTypeID.Def.ExBreakHold:
					case NotesTypeID.Def.ExBreakStar:
						num = apperMsecTap;
						break;
					case NotesTypeID.Def.TouchTap:
					case NotesTypeID.Def.TouchHold:
						num = apperMsecTouch;
						break;
					case NotesTypeID.Def.Slide:
					case NotesTypeID.Def.BreakSlide:
					case NotesTypeID.Def.ExSlide:
					case NotesTypeID.Def.ExBreakSlide:
					case NotesTypeID.Def.ConnectSlide:
						num = apperMsecTap;
						break;
					}
					if (!(NotesManager.GetCurrentMsec() >= note.time.msec - num))
					{
						continue;
					}
					if (_debugSkipNow)
					{
						if (NotesManager.GetCurrentMsec() <= note.end.msec + 150f)
						{
							if (!RegistNote(note))
							{
								break;
							}
							note.isUsed = true;
						}
						else
						{
							SkipRegistNote(note);
							note.isUsed = true;
						}
					}
					else
					{
						if (!RegistNote(note))
						{
							break;
						}
						note.isUsed = true;
					}
				}
				_debugSkipNow = false;
			}
			else
			{
				foreach (NoteData note2 in NoteMng.getReader().GetNoteList())
				{
					if (note2 != null && !note2.isUsed)
					{
						note2.isUsed = SkipRegistNote(note2);
					}
				}
			}
			if (userOption.BarDisp == OptionDispbarlineID.On)
			{
				BarData barNextData = NoteMng.getReader().getBarNextData(BarType.GAMEBAR, _barTime);
				if (barNextData != null)
				{
					float num2 = guideSpeed4BeatTap * 5.3333335f;
					if (NotesManager.GetCurrentMsec() + num2 >= barNextData.time.msec)
					{
						RegistBarGuide(barNextData);
						_barTime = barNextData.time.msec;
					}
				}
			}
			for (int i = 0; i < 8; i++)
			{
				if ((InputManager.InGameButtonDown(MonitorIndex, (InputManager.ButtonSetting)i) || InputManager.InGameTouchPanelAreaDown(MonitorIndex, (InputManager.ButtonSetting)i)) && userOption.TouchEffect != 0)
				{
					_touchEffectObjectList[i].Initialize();
				}
				if (InputManager.InGameTouchPanelArea_B_Down(MonitorIndex, (InputManager.ButtonSetting)i) && userOption.TouchEffect == OptionToucheffectID.On)
				{
					_touchEffectBObjectList[i].Initialize();
				}
				if (InputManager.InGameTouchPanelArea_E_Down(MonitorIndex, (InputManager.ButtonSetting)i) && userOption.TouchEffect == OptionToucheffectID.On)
				{
					_touchEffectEObjectList[i].Initialize();
				}
			}
			if (InputManager.InGameTouchPanelArea_C_Down(MonitorIndex) && userOption.TouchEffect == OptionToucheffectID.On)
			{
				_touchEffectCObjectList[0].Initialize();
			}
			ClickDataList clickSeList = NoteMng.getReader().GetCompositioin()._clickSeList;
			bool flag = false;
			if (NoteMng.IsPlaying())
			{
				foreach (ClickData item in clickSeList)
				{
					if (NotesManager.GetCurrentMsec() >= item.time.msec && !item.Played)
					{
						item.Played = true;
						if (!_debugSkipNow && !flag)
						{
							flag = true;
							SoundManager.PlayGameSE(Cue.SE_GAME_CLICK, MonitorIndex, 1f);
						}
					}
				}
			}
			SpecialEffectDataList effectList = NoteMng.getReader().GetCompositioin()._effectList;
			if (!Singleton<SystemConfig>.Instance.config.IsFumenCheck && effectList.Count > 0)
			{
				bool flag2 = false;
				if (NoteMng.IsPlaying())
				{
					for (int j = 0; j < effectList.Count; j++)
					{
						SpecialEffectData specialEffectData = effectList[j];
						if (NotesManager.GetCurrentMsec() >= specialEffectData.time.msec && !gameScore.IsTrackSkip && !specialEffectData.Played)
						{
							specialEffectData.Played = true;
							if (!_debugSkipNow && !flag2)
							{
								flag2 = true;
								Singleton<SpecialEffectManager>.Instance.SetActiveEffect((SpecialEffectManager.EffectType)specialEffectData.effectID, monitorIndex, isActive: true);
							}
						}
					}
				}
			}
			if (GameManager.IsAutoPlay())
			{
				for (int k = 0; k < 35; k++)
				{
					InputManager.SetUsedThisFrame(monitorIndex, (InputManager.TouchPanelArea)k);
				}
			}
			UpdateNotes();
			if (isActive)
			{
				Singleton<GameSingleCueCtrl>.Instance.PlayJudgeSe(monitorIndex);
			}
			if (!Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).IsAllJudged())
			{
				result = true;
			}
			return result;
		}

		public void UpdateNotes()
		{
			NoteDataList noteList = NoteMng.getReader().GetNoteList();
			List<TouchChainList> touchChainList = NoteMng.getReader().GetTouchChainList();
			List<TouchChainList> touchHoldChainList = NoteMng.getReader().GetTouchHoldChainList();
			for (int i = 0; i < _activeNoteList.Count; i++)
			{
				_activeNoteList[i].Execute();
				if (!_activeNoteList[i].gameObject.activeSelf)
				{
					_activeNoteList.RemoveAt(i);
					i--;
				}
			}
			for (int j = 0; j < _activeSlideList.Count; j++)
			{
				_activeSlideList[j].Execute();
				if (!_activeSlideList[j].gameObject.activeSelf)
				{
					_activeSlideList.RemoveAt(j);
					j--;
				}
			}
			for (int k = 0; k < _activeArrowList.Count; k++)
			{
				if (!_activeArrowList[k].gameObject.activeSelf)
				{
					_activeArrowList.RemoveAt(k);
					k--;
				}
			}
			for (int l = 0; l < _activeBreakArrowList.Count; l++)
			{
				if (!_activeBreakArrowList[l].gameObject.activeSelf)
				{
					_activeBreakArrowList.RemoveAt(l);
					l--;
				}
			}
			foreach (TouchNoteB touchBObject in _touchBObjectList)
			{
				if (!touchBObject.gameObject.activeSelf)
				{
					continue;
				}
				int noteIndex = touchBObject.GetNoteIndex();
				NoteData noteData = noteList[noteIndex];
				if (!noteData.isJudged && noteData.indexTouchGroup != -1)
				{
					TouchChainList touchChainList2 = touchChainList[noteData.indexTouchGroup];
					if (touchChainList2.IsChainJudge())
					{
						touchBObject.SetChainPlayResult(monitorIndex, noteData, touchChainList2.ChainJudge);
					}
				}
			}
			foreach (TouchNoteC touchCTapObject in _touchCTapObjectList)
			{
				if (!touchCTapObject.gameObject.activeSelf)
				{
					continue;
				}
				int noteIndex2 = touchCTapObject.GetNoteIndex();
				NoteData noteData2 = noteList[noteIndex2];
				if (!noteData2.isJudged && noteData2.indexTouchGroup != -1)
				{
					TouchChainList touchChainList3 = touchChainList[noteData2.indexTouchGroup];
					if (touchChainList3.IsChainJudge())
					{
						touchCTapObject.SetChainPlayResult(monitorIndex, noteData2, touchChainList3.ChainJudge);
					}
				}
			}
			foreach (TouchHoldC touchBHoldObject in _touchBHoldObjectList)
			{
				if (touchBHoldObject.gameObject.activeSelf)
				{
					int noteIndex3 = touchBHoldObject.GetNoteIndex();
					NoteData noteData3 = noteList[noteIndex3];
					if (!noteData3.isJudged && noteData3.indexTouchGroup != -1 && !touchBHoldObject.GetTriggerOn)
					{
						TouchChainList touchChainList4 = touchHoldChainList[noteData3.indexTouchGroup];
						bool touchHoldChainPlayResult = (touchBHoldObject.GetHeadJudged ? touchChainList4.IsTouchHoldChainJudge() : touchChainList4.IsChainJudge());
						touchBHoldObject.SetTouchHoldChainPlayResult(touchHoldChainPlayResult);
					}
				}
			}
			foreach (TouchHoldC touchCHoldObject in _touchCHoldObjectList)
			{
				if (touchCHoldObject.gameObject.activeSelf)
				{
					int noteIndex4 = touchCHoldObject.GetNoteIndex();
					NoteData noteData4 = noteList[noteIndex4];
					if (!noteData4.isJudged && noteData4.indexTouchGroup != -1 && !touchCHoldObject.GetTriggerOn)
					{
						TouchChainList touchChainList5 = touchHoldChainList[noteData4.indexTouchGroup];
						bool touchHoldChainPlayResult2 = (touchCHoldObject.GetHeadJudged ? touchChainList5.IsTouchHoldChainJudge() : touchChainList5.IsChainJudge());
						touchCHoldObject.SetTouchHoldChainPlayResult(touchHoldChainPlayResult2);
					}
				}
			}
			foreach (JudgeGrade judgeGradeObject in _judgeGradeObjectList)
			{
				if (judgeGradeObject.gameObject.activeSelf)
				{
					judgeGradeObject.Execute();
				}
			}
			foreach (SlideJudge judgeSlideObject in _judgeSlideObjectList)
			{
				if (judgeSlideObject.gameObject.activeSelf)
				{
					judgeSlideObject.Execute();
				}
			}
			foreach (JudgeTouchGrade judgeGradeTouchBObject in _judgeGradeTouchBObjectList)
			{
				if (judgeGradeTouchBObject.gameObject.activeSelf)
				{
					judgeGradeTouchBObject.Execute();
				}
			}
			foreach (JudgeTouchGrade judgeGradeTouchEObject in _judgeGradeTouchEObjectList)
			{
				if (judgeGradeTouchEObject.gameObject.activeSelf)
				{
					judgeGradeTouchEObject.Execute();
				}
			}
			foreach (JudgeTouchGrade judgeGradeTouchAObject in _judgeGradeTouchAObjectList)
			{
				if (judgeGradeTouchAObject.gameObject.activeSelf)
				{
					judgeGradeTouchAObject.Execute();
				}
			}
			foreach (JudgeTouchGrade judgeGradeTouchDObject in _judgeGradeTouchDObjectList)
			{
				if (judgeGradeTouchDObject.gameObject.activeSelf)
				{
					judgeGradeTouchDObject.Execute();
				}
			}
			foreach (JudgeTouchGrade judgeGradeTouchCObject in _judgeGradeTouchCObjectList)
			{
				if (judgeGradeTouchCObject.gameObject.activeSelf)
				{
					judgeGradeTouchCObject.Execute();
				}
			}
			foreach (BarGuide barGuideObject in _barGuideObjectList)
			{
				if (barGuideObject.gameObject.activeSelf)
				{
					barGuideObject.Execute();
				}
			}
			foreach (TouchEffect touchEffectObject in _touchEffectObjectList)
			{
				if (touchEffectObject.gameObject.activeSelf)
				{
					touchEffectObject.Execute();
				}
			}
			foreach (TouchEffect touchEffectBObject in _touchEffectBObjectList)
			{
				if (touchEffectBObject.gameObject.activeSelf)
				{
					touchEffectBObject.Execute();
				}
			}
			foreach (TouchEffect touchEffectEObject in _touchEffectEObjectList)
			{
				if (touchEffectEObject.gameObject.activeSelf)
				{
					touchEffectEObject.Execute();
				}
			}
			foreach (TouchEffect touchEffectAObject in _touchEffectAObjectList)
			{
				if (touchEffectAObject.gameObject.activeSelf)
				{
					touchEffectAObject.Execute();
				}
			}
			foreach (TouchEffect touchEffectDObject in _touchEffectDObjectList)
			{
				if (touchEffectDObject.gameObject.activeSelf)
				{
					touchEffectDObject.Execute();
				}
			}
			foreach (TouchEffect touchEffectCObject in _touchEffectCObjectList)
			{
				if (touchEffectCObject.gameObject.activeSelf)
				{
					touchEffectCObject.Execute();
				}
			}
			foreach (NoteGuide guideObject in _guideObjectList)
			{
				if (!guideObject.gameObject.activeSelf || -1 == guideObject.EachIndex)
				{
					continue;
				}
				foreach (NoteData item in noteList)
				{
					if (item.isJudged && item.indexEach == guideObject.EachIndex)
					{
						guideObject.HideEachGuide();
					}
				}
			}
			if (_tapCEffectObj.gameObject.activeSelf)
			{
				_tapCEffectObj.Execute();
			}
			if (null != _trackSkipObject && _quickRetry != null)
			{
				int num = _trackSkipObject.GetPushPhase();
				if (_quickRetry.GetPushPhase() < 0)
				{
					_trackSkipObject.Execute();
				}
				else
				{
					_trackSkipObject.ResetPhase();
					num = -1;
				}
				if (num < 0)
				{
					_quickRetry.Execute();
				}
				else
				{
					_quickRetry.ResetPhase();
				}
			}
		}

		public void ForceAchivement(int achivement, int dxscore)
		{
			ForceNoteCollect();
			ResetClickFlag();
			Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).SetForceAchivement(achivement, dxscore);
		}

		public void ForceAchivementLowAP()
		{
			ForceNoteCollect();
			ResetClickFlag();
			Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).SetForceAchivementLowAP();
		}

		public void ForceAchivement1Miss()
		{
			ForceNoteCollect();
			ResetClickFlag();
			Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).SetForceAchivement1Miss();
		}

		public void CreateNoteLuncher()
		{
			_launcherObjectList = new List<GameObject>(8);
			_touchBLauncherObjectList = new List<GameObject>(8);
			_touchELauncherObjectList = new List<GameObject>(8);
			_touchCLauncherObjectList = new List<GameObject>(1);
			_touchALauncherObjectList = new List<GameObject>(8);
			_touchDLauncherObjectList = new List<GameObject>(8);
			_slideLauncherObjectList = new List<GameObject>(1);
			_touchEffectObjectList = new List<TouchEffect>(8);
			_touchEffectBObjectList = new List<TouchEffect>(8);
			_touchEffectEObjectList = new List<TouchEffect>(8);
			_touchEffectAObjectList = new List<TouchEffect>(8);
			_touchEffectDObjectList = new List<TouchEffect>(8);
			_touchEffectCObjectList = new List<TouchEffect>(1);
			_judgeGradeObjectList = new List<JudgeGrade>(8);
			_judgeGradeTouchBObjectList = new List<JudgeTouchGrade>(8);
			_touchReserveBObjectList = new List<TouchReserve>(8);
			_judgeGradeTouchEObjectList = new List<JudgeTouchGrade>(8);
			_touchReserveEObjectList = new List<TouchReserve>(8);
			_judgeGradeTouchAObjectList = new List<JudgeTouchGrade>(8);
			_touchReserveAObjectList = new List<TouchReserve>(8);
			_judgeGradeTouchDObjectList = new List<JudgeTouchGrade>(8);
			_touchReserveDObjectList = new List<TouchReserve>(8);
			_judgeGradeTouchCObjectList = new List<JudgeTouchGrade>(1);
			_touchReserveCObjectList = new List<TouchReserve>(1);
			_judgeSlideObjectList = new List<SlideJudge>(16);
			UserOption userOption = Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).UserOption;
			if (GameManager.IsRhythmTestMusicID(monitorIndex))
			{
				userOption.DispJudge = OptionDispjudgeID.Type2A;
			}
			for (int i = 0; i < 8; i++)
			{
				float z = -22.5f + -45f * (float)i;
				float z2 = -45f * (float)i;
				GameObject gameObject = Object.Instantiate(GameNotePrefabContainer.NoteLauncher, _noteLauncherLayer.transform);
				gameObject.transform.rotation = Quaternion.Euler(0f, 0f, z);
				if (GameMode == GameMonitor.GameModeEnum.Tutorial)
				{
					gameObject.gameObject.transform.Find("NoteStart").gameObject.SetActive(value: true);
				}
				_launcherObjectList.Add(gameObject);
				GameObject gameObject2 = Object.Instantiate(GameNotePrefabContainer.TouchBLauncher, _touchBLauncherLayer.transform);
				gameObject2.transform.rotation = Quaternion.Euler(0f, 0f, z);
				_touchBLauncherObjectList.Add(gameObject2);
				GameObject gameObject3 = Object.Instantiate(GameNotePrefabContainer.TouchELauncher, _touchELauncherLayer.transform);
				gameObject3.transform.rotation = Quaternion.Euler(0f, 0f, z2);
				_touchELauncherObjectList.Add(gameObject3);
				GameObject gameObject4 = Object.Instantiate(GameNotePrefabContainer.TouchALauncher, _touchALauncherLayer.transform);
				gameObject4.transform.rotation = Quaternion.Euler(0f, 0f, z);
				_touchALauncherObjectList.Add(gameObject4);
				GameObject gameObject5 = Object.Instantiate(GameNotePrefabContainer.TouchDLauncher, _touchDLauncherLayer.transform);
				gameObject5.transform.rotation = Quaternion.Euler(0f, 0f, z2);
				_touchDLauncherObjectList.Add(gameObject5);
				GameObject gameObject6 = gameObject.gameObject.transform.Find("NoteEnd").gameObject;
				TouchEffect touchEffect = Object.Instantiate(GameNotePrefabContainer.TouchEffect, gameObject6.transform);
				touchEffect.SetUpParticle(monitorIndex);
				_touchEffectObjectList.Add(touchEffect);
				JudgeGrade judgeGrade = Object.Instantiate(GameNotePrefabContainer.JudgeGrade, gameObject6.transform);
				judgeGrade.gameObject.SetActive(value: false);
				judgeGrade.SetLedSetting(i, monitorIndex);
				judgeGrade.SetOption(userOption.DispJudge, (int)userOption.DispJudgePos);
				_judgeGradeObjectList.Add(judgeGrade);
			}
			_tapCEffectObj = _tapCEffectObject.GetComponent<TapCEffect>();
			_tapCEffectObj.SetUpParticle(monitorIndex);
			for (int j = 0; j < 8; j++)
			{
				float z3 = -67.5f + -45f * (float)j;
				GameObject gameObject7 = _touchBLauncherObjectList[j].gameObject.transform.Find("NoteEnd").gameObject;
				TouchEffect touchEffect2 = Object.Instantiate(GameNotePrefabContainer.TouchEffect, gameObject7.transform);
				touchEffect2.SetUpParticle(monitorIndex);
				_touchEffectBObjectList.Add(touchEffect2);
				JudgeTouchGrade judgeTouchGrade = Object.Instantiate(GameNotePrefabContainer.TouchJudgeGrade, gameObject7.transform);
				judgeTouchGrade.gameObject.SetActive(value: false);
				judgeTouchGrade.SetOption(userOption.DispJudge, (int)userOption.DispJudgeTouchPos);
				_judgeGradeTouchBObjectList.Add(judgeTouchGrade);
				TouchReserve touchReserve = Object.Instantiate(GameNotePrefabContainer.TouchReserve, gameObject7.transform);
				touchReserve.transform.localRotation = Quaternion.Euler(0f, 0f, z3);
				touchReserve.Initialize(monitorIndex);
				_touchReserveBObjectList.Add(touchReserve);
			}
			for (int k = 0; k < 8; k++)
			{
				float z4 = -90f + -45f * (float)k;
				GameObject gameObject8 = _touchELauncherObjectList[k].gameObject.transform.Find("NoteEnd").gameObject;
				TouchEffect touchEffect3 = Object.Instantiate(GameNotePrefabContainer.TouchEffect, gameObject8.transform);
				touchEffect3.SetUpParticle(monitorIndex);
				_touchEffectEObjectList.Add(touchEffect3);
				JudgeTouchGrade judgeTouchGrade2 = Object.Instantiate(GameNotePrefabContainer.TouchJudgeGrade, gameObject8.transform);
				judgeTouchGrade2.gameObject.SetActive(value: false);
				judgeTouchGrade2.SetOption(userOption.DispJudge, (int)userOption.DispJudgeTouchPos);
				_judgeGradeTouchEObjectList.Add(judgeTouchGrade2);
				TouchReserve touchReserve2 = Object.Instantiate(GameNotePrefabContainer.TouchReserve, gameObject8.transform);
				touchReserve2.transform.localRotation = Quaternion.Euler(0f, 0f, z4);
				touchReserve2.Initialize(monitorIndex);
				_touchReserveEObjectList.Add(touchReserve2);
			}
			for (int l = 0; l < 8; l++)
			{
				float z5 = -67.5f + -45f * (float)l;
				GameObject gameObject9 = _touchALauncherObjectList[l].gameObject.transform.Find("NoteEnd").gameObject;
				TouchEffect touchEffect4 = Object.Instantiate(GameNotePrefabContainer.TouchEffect, gameObject9.transform);
				touchEffect4.SetUpParticle(monitorIndex);
				_touchEffectAObjectList.Add(touchEffect4);
				JudgeTouchGrade judgeTouchGrade3 = Object.Instantiate(GameNotePrefabContainer.TouchJudgeGrade, gameObject9.transform);
				judgeTouchGrade3.gameObject.SetActive(value: false);
				judgeTouchGrade3.SetOption(userOption.DispJudge, (int)userOption.DispJudgeTouchPos);
				_judgeGradeTouchAObjectList.Add(judgeTouchGrade3);
				TouchReserve touchReserve3 = Object.Instantiate(GameNotePrefabContainer.TouchReserve, gameObject9.transform);
				touchReserve3.transform.localRotation = Quaternion.Euler(0f, 0f, z5);
				touchReserve3.Initialize(monitorIndex);
				_touchReserveAObjectList.Add(touchReserve3);
			}
			for (int m = 0; m < 8; m++)
			{
				float z6 = -90f + -45f * (float)m;
				GameObject gameObject10 = _touchDLauncherObjectList[m].gameObject.transform.Find("NoteEnd").gameObject;
				TouchEffect touchEffect5 = Object.Instantiate(GameNotePrefabContainer.TouchEffect, gameObject10.transform);
				touchEffect5.SetUpParticle(monitorIndex);
				_touchEffectDObjectList.Add(touchEffect5);
				JudgeTouchGrade judgeTouchGrade4 = Object.Instantiate(GameNotePrefabContainer.TouchJudgeGrade, gameObject10.transform);
				judgeTouchGrade4.gameObject.SetActive(value: false);
				judgeTouchGrade4.SetOption(userOption.DispJudge, (int)userOption.DispJudgeTouchPos);
				_judgeGradeTouchDObjectList.Add(judgeTouchGrade4);
				TouchReserve touchReserve4 = Object.Instantiate(GameNotePrefabContainer.TouchReserve, gameObject10.transform);
				touchReserve4.transform.localRotation = Quaternion.Euler(0f, 0f, z6);
				touchReserve4.Initialize(monitorIndex);
				_touchReserveDObjectList.Add(touchReserve4);
			}
			for (int n = 0; n < 1; n++)
			{
				GameObject gameObject11 = Object.Instantiate(GameNotePrefabContainer.TouchCLauncher, _touchCLauncherLayer.transform);
				GameObject gameObject12 = gameObject11.gameObject.transform.Find("NoteEnd").gameObject;
				_touchCLauncherObjectList.Add(gameObject11);
				TouchEffect touchEffect6 = Object.Instantiate(GameNotePrefabContainer.TouchEffect, gameObject12.transform);
				touchEffect6.SetUpParticle(monitorIndex);
				_touchEffectCObjectList.Add(touchEffect6);
				JudgeTouchGrade judgeTouchGrade5 = Object.Instantiate(GameNotePrefabContainer.TouchJudgeGrade, gameObject12.transform);
				judgeTouchGrade5.gameObject.SetActive(value: false);
				judgeTouchGrade5.SetOption(userOption.DispJudge, (int)userOption.DispJudgeTouchPos);
				_judgeGradeTouchCObjectList.Add(judgeTouchGrade5);
				TouchReserve touchReserve5 = Object.Instantiate(GameNotePrefabContainer.TouchReserve, gameObject12.transform);
				touchReserve5.Initialize(monitorIndex);
				_touchReserveCObjectList.Add(touchReserve5);
			}
			for (int num = 0; num < 1; num++)
			{
				GameObject item = Object.Instantiate(GameNotePrefabContainer.SlideLauncher, _slideLaneLayer.transform);
				_slideLauncherObjectList.Add(item);
			}
			if (null != _trackSkipLaneLayer)
			{
				UserData userData = Singleton<UserDataManager>.Instance.GetUserData(monitorIndex);
				int difficulty = Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).SessionInfo.difficulty;
				int musicId = Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).SessionInfo.musicId;
				int myBest = 0;
				int rivalBest = 0;
				UserScore value = null;
				userData.ScoreDic[difficulty].TryGetValue(musicId, out value);
				if (value != null)
				{
					myBest = (int)value.achivement;
				}
				for (int num2 = 0; num2 < userData.SelectMusicRivalScoreDataList.Count; num2++)
				{
					UserRivalScoreData userRivalScoreData = userData.SelectMusicRivalScoreDataList[num2];
					if (!userRivalScoreData.isMyScore && !userRivalScoreData.isDummy && userRivalScoreData.isView && userRivalScoreData.Achievement > 0)
					{
						rivalBest = userRivalScoreData.Achievement;
						break;
					}
				}
				_trackSkipObject = Object.Instantiate(GameNotePrefabContainer.TrackSkip, _trackSkipLaneLayer.transform);
				_trackSkipObject.Initialize(monitorIndex, myBest, rivalBest);
				_quickRetry = new QuickRetry();
				_quickRetry.Initialize(monitorIndex);
			}
			_noteStartPos = _launcherObjectList[0].transform.Find("NoteStart").transform.localPosition.y;
			_noteEndPos = _launcherObjectList[0].transform.Find("NoteEnd").transform.localPosition.y;
			TouchStartPosY[0] = _touchBLauncherObjectList[0].transform.Find("NoteStart").transform.localPosition.y;
			TouchStartPosY[1] = 0f;
			TouchStartPosY[2] = _touchELauncherObjectList[0].transform.Find("NoteStart").transform.localPosition.y;
			TouchStartPosY[3] = _touchALauncherObjectList[0].transform.Find("NoteStart").transform.localPosition.y;
			TouchStartPosY[4] = _touchDLauncherObjectList[0].transform.Find("NoteStart").transform.localPosition.y;
			_tapObjectList = new List<TapNote>(64);
			_holdObjectList = new List<HoldNote>(64);
			_breakHoldObjectList = new List<BreakHoldNote>(64);
			_starObjectList = new List<StarNote>(64);
			_breakObjectList = new List<BreakNote>(64);
			_breakStarObjectList = new List<BreakStarNote>(64);
			_barGuideObjectList = new List<BarGuide>(12);
			_touchBObjectList = new List<TouchNoteB>(64);
			_touchCTapObjectList = new List<TouchNoteC>(8);
			_touchBHoldObjectList = new List<TouchHoldC>(64);
			_touchCHoldObjectList = new List<TouchHoldC>(8);
			_slideObjectList = new List<SlideRoot>(24);
			_guideObjectList = new List<NoteGuide>(128);
			_fanSlideObjectList = new List<SlideFan>(4);
			_arrowObjectList = new List<SpriteRenderer>(640);
			_breakArrowObjectList = new List<BreakSlide>(640);
		}

		public void CreateNotePool()
		{
			_tapListParent = new GameObject("TapPool");
			_tapListParent.transform.parent = _NotePool.transform;
			_holdListParent = new GameObject("HoldPool");
			_holdListParent.transform.parent = _NotePool.transform;
			_breakHoldListParent = new GameObject("BreakHoldPool");
			_breakHoldListParent.transform.parent = _NotePool.transform;
			_starListParent = new GameObject("StarPool");
			_starListParent.transform.parent = _NotePool.transform;
			_breakStarListParent = new GameObject("BreakStarPool");
			_breakStarListParent.transform.parent = _NotePool.transform;
			_breakListParent = new GameObject("BreakPool");
			_breakListParent.transform.parent = _NotePool.transform;
			_touchListParent = new GameObject("TouchPool");
			_touchListParent.transform.parent = _NotePool.transform;
			_touchCTapListParent = new GameObject("TouchCPool");
			_touchCTapListParent.transform.parent = _NotePool.transform;
			_touchHoldListParent = new GameObject("TouchHoldPool");
			_touchHoldListParent.transform.parent = _NotePool.transform;
			_touchCHoldListParent = new GameObject("TouchCHoldPool");
			_touchCHoldListParent.transform.parent = _NotePool.transform;
			_barGuideListParent = new GameObject("BarGuidePool");
			_barGuideListParent.transform.parent = _NotePool.transform;
			_slideListParent = new GameObject("SlidePool");
			_slideListParent.transform.parent = _NotePool.transform;
			_fanSlideListParent = new GameObject("SlideFanPool");
			_fanSlideListParent.transform.parent = _NotePool.transform;
			_guideListParent = new GameObject("NoteGuidePool");
			_guideListParent.transform.parent = _NotePool.transform;
			_slideJudgeListParent = new GameObject("SlideJudgePool");
			_slideJudgeListParent.transform.parent = _NotePool.transform;
			for (int i = 0; i < 64; i++)
			{
				TapNote tapNote = Object.Instantiate(GameNotePrefabContainer.Tap, _tapListParent.transform);
				tapNote.gameObject.SetActive(value: false);
				tapNote.ParentTransform = _tapListParent.transform;
				_tapObjectList.Add(tapNote);
			}
			for (int j = 0; j < 64; j++)
			{
				HoldNote holdNote = Object.Instantiate(GameNotePrefabContainer.Hold, _holdListParent.transform);
				holdNote.gameObject.SetActive(value: false);
				holdNote.ParentTransform = _holdListParent.transform;
				_holdObjectList.Add(holdNote);
			}
			for (int k = 0; k < 64; k++)
			{
				BreakHoldNote breakHoldNote = Object.Instantiate(GameNotePrefabContainer.BreakHold, _breakHoldListParent.transform);
				breakHoldNote.gameObject.SetActive(value: false);
				breakHoldNote.ParentTransform = _holdListParent.transform;
				_breakHoldObjectList.Add(breakHoldNote);
			}
			for (int l = 0; l < 64; l++)
			{
				StarNote starNote = Object.Instantiate(GameNotePrefabContainer.Star, _starListParent.transform);
				starNote.gameObject.SetActive(value: false);
				starNote.ParentTransform = _starListParent.transform;
				_starObjectList.Add(starNote);
			}
			for (int m = 0; m < 64; m++)
			{
				BreakStarNote breakStarNote = Object.Instantiate(GameNotePrefabContainer.BreakStar, _breakStarListParent.transform);
				breakStarNote.gameObject.SetActive(value: false);
				breakStarNote.ParentTransform = _breakStarListParent.transform;
				_breakStarObjectList.Add(breakStarNote);
			}
			for (int n = 0; n < 64; n++)
			{
				BreakNote breakNote = Object.Instantiate(GameNotePrefabContainer.Break, _breakListParent.transform);
				breakNote.gameObject.SetActive(value: false);
				breakNote.ParentTransform = _breakListParent.transform;
				_breakObjectList.Add(breakNote);
			}
			for (int num = 0; num < 64; num++)
			{
				TouchNoteB touchNoteB = Object.Instantiate(GameNotePrefabContainer.TouchTapB, _touchListParent.transform);
				touchNoteB.gameObject.SetActive(value: false);
				touchNoteB.ParentTransform = _touchListParent.transform;
				_touchBObjectList.Add(touchNoteB);
			}
			for (int num2 = 0; num2 < 64; num2++)
			{
				TouchHoldC touchHoldC = Object.Instantiate(GameNotePrefabContainer.TouchHoldC, _touchHoldListParent.transform);
				touchHoldC.gameObject.SetActive(value: false);
				touchHoldC.ParentTransform = _touchHoldListParent.transform;
				_touchBHoldObjectList.Add(touchHoldC);
			}
			for (int num3 = 0; num3 < 8; num3++)
			{
				TouchNoteC touchNoteC = Object.Instantiate(GameNotePrefabContainer.TouchTapC, _touchCTapListParent.transform);
				touchNoteC.gameObject.SetActive(value: false);
				touchNoteC.ParentTransform = _touchCTapListParent.transform;
				_touchCTapObjectList.Add(touchNoteC);
			}
			for (int num4 = 0; num4 < 8; num4++)
			{
				TouchHoldC touchHoldC2 = Object.Instantiate(GameNotePrefabContainer.TouchHoldC, _touchCHoldListParent.transform);
				touchHoldC2.gameObject.SetActive(value: false);
				touchHoldC2.ParentTransform = _touchCHoldListParent.transform;
				_touchCHoldObjectList.Add(touchHoldC2);
			}
			for (int num5 = 0; num5 < 24; num5++)
			{
				SlideRoot slideRoot = Object.Instantiate(GameNotePrefabContainer.Slide, _slideListParent.transform);
				slideRoot.gameObject.SetActive(value: false);
				slideRoot.ParentTransform = _slideListParent.transform;
				_slideObjectList.Add(slideRoot);
			}
			for (int num6 = 0; num6 < 4; num6++)
			{
				SlideFan slideFan = Object.Instantiate(GameNotePrefabContainer.SlideFan, _fanSlideListParent.transform);
				slideFan.gameObject.SetActive(value: false);
				slideFan.ParentTransform = _fanSlideListParent.transform;
				_fanSlideObjectList.Add(slideFan);
			}
			for (int num7 = 0; num7 < 16; num7++)
			{
				SlideJudge slideJudge = Object.Instantiate(GameNotePrefabContainer.SlideJudge, _slideJudgeListParent.transform);
				slideJudge.gameObject.SetActive(value: false);
				slideJudge.ParentTransform = _slideJudgeListParent.transform;
				slideJudge.SetOption(Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.DispJudge);
				_judgeSlideObjectList.Add(slideJudge);
			}
			for (int num8 = 0; num8 < 640; num8++)
			{
				SpriteRenderer spriteRenderer = Object.Instantiate(GameNotePrefabContainer.Arrow, _slideListParent.transform);
				spriteRenderer.gameObject.SetActive(value: false);
				_arrowObjectList.Add(spriteRenderer);
			}
			for (int num9 = 0; num9 < 640; num9++)
			{
				BreakSlide breakSlide = Object.Instantiate(GameNotePrefabContainer.BreakArrow, _slideListParent.transform);
				breakSlide.gameObject.SetActive(value: false);
				_breakArrowObjectList.Add(breakSlide);
			}
			for (int num10 = 0; num10 < 128; num10++)
			{
				NoteGuide noteGuide = Object.Instantiate(GameNotePrefabContainer.Guide, _guideListParent.transform);
				noteGuide.gameObject.SetActive(value: false);
				noteGuide.ParentTransform = _guideListParent.transform;
				_guideObjectList.Add(noteGuide);
			}
			for (int num11 = 0; num11 < 12; num11++)
			{
				BarGuide barGuide = Object.Instantiate(GameNotePrefabContainer.BarGuide, _barGuideListParent.transform);
				barGuide.gameObject.SetActive(value: false);
				barGuide.ParentTransform = _barGuideListParent.transform;
				_barGuideObjectList.Add(barGuide);
			}
		}

		public bool RegistBarGuide(BarData barData)
		{
			float msec = barData.time.msec;
			foreach (BarGuide barGuideObject in _barGuideObjectList)
			{
				if (!barGuideObject.gameObject.activeSelf)
				{
					barGuideObject.transform.SetParent(_barGuideLayer.transform, worldPositionStays: false);
					barGuideObject.transform.SetAsFirstSibling();
					barGuideObject.gameObject.SetActive(value: true);
					barGuideObject.MonitorId = MonitorIndex;
					barGuideObject.Initialize(msec);
					return true;
				}
			}
			return false;
		}

		public bool SkipRegistNote(NoteData note)
		{
			float _fMsec = NotesManager.GetCurrentMsec() - note.end.msec;
			if (_fMsec < 0f)
			{
				return false;
			}
			NoteJudge.ETiming eTiming = NoteJudge.ETiming.TooLate;
			if (note.type.getEnum() == NotesTypeID.Def.Begin)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.Tap) == eTiming)
				{
					_tapObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.ExTap)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.ExTap) == eTiming)
				{
					_tapObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.Hold || note.type.getEnum() == NotesTypeID.Def.ExHold)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.HoldOut) == eTiming)
				{
					_holdObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.BreakHold || note.type.getEnum() == NotesTypeID.Def.ExBreakHold)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.HoldOut) == eTiming)
				{
					_breakHoldObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.Star)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.Tap) == eTiming)
				{
					_starObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.ExStar)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.ExTap) == eTiming)
				{
					_starObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.BreakStar)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.Break) == eTiming)
				{
					_breakStarObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.ExBreakStar)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.ExTap) == eTiming)
				{
					_breakStarObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.Break)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.Break) == eTiming)
				{
					_breakObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.ExBreakTap)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.ExTap) == eTiming)
				{
					_breakObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.Slide || note.type.getEnum() == NotesTypeID.Def.ExSlide || note.type.getEnum() == NotesTypeID.Def.BreakSlide || note.type.getEnum() == NotesTypeID.Def.ExBreakSlide)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.SlideOut) == eTiming)
				{
					if (note.slideData.type == SlideType.Slide_Fan)
					{
						_fanSlideObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					}
					else
					{
						_slideObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					}
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.TouchTap)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.Touch) == eTiming)
				{
					if (note.startButtonPos <= 7)
					{
						_touchBObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					}
					else
					{
						_touchCTapObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					}
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.TouchHold)
			{
				if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.GetJudgeTimingFrame(), NoteJudge.EJudgeType.HoldOut) == eTiming)
				{
					if (note.startButtonPos <= 7)
					{
						_touchBHoldObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					}
					else
					{
						_touchCHoldObjectList[0].SetForcePlayResult(MonitorIndex, note, eTiming);
					}
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.ConnectSlide)
			{
				return true;
			}
			return false;
		}

		public bool RegistNote(NoteData note)
		{
			int startButtonPos = note.startButtonPos;
			if (note.type.getEnum() == NotesTypeID.Def.Begin || note.type.getEnum() == NotesTypeID.Def.ExTap)
			{
				foreach (TapNote tapObject in _tapObjectList)
				{
					if (tapObject.gameObject.activeSelf)
					{
						continue;
					}
					tapObject.transform.SetParent(_launcherObjectList[startButtonPos].transform, worldPositionStays: false);
					tapObject.transform.SetAsFirstSibling();
					tapObject.gameObject.SetActive(value: true);
					tapObject.MonitorId = MonitorIndex;
					foreach (NoteGuide guideObject in _guideObjectList)
					{
						if (!guideObject.gameObject.activeSelf)
						{
							tapObject.SetGuideObject(guideObject);
							break;
						}
					}
					tapObject.ExNote = note.type.getEnum() == NotesTypeID.Def.ExTap;
					tapObject.Initialize(note);
					tapObject.SetJudgeObject(_judgeGradeObjectList[startButtonPos], _touchEffectObjectList[startButtonPos]);
					_activeNoteList.Add(tapObject);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.Hold || note.type.getEnum() == NotesTypeID.Def.ExHold)
			{
				foreach (HoldNote holdObject in _holdObjectList)
				{
					if (holdObject.gameObject.activeSelf)
					{
						continue;
					}
					holdObject.transform.SetParent(_launcherObjectList[startButtonPos].transform, worldPositionStays: false);
					holdObject.transform.SetAsFirstSibling();
					holdObject.gameObject.SetActive(value: true);
					holdObject.MonitorId = MonitorIndex;
					foreach (NoteGuide guideObject2 in _guideObjectList)
					{
						if (!guideObject2.gameObject.activeSelf)
						{
							holdObject.SetGuideObject(guideObject2);
							break;
						}
					}
					holdObject.ExNote = note.type.getEnum() == NotesTypeID.Def.ExHold;
					holdObject.Initialize(note);
					holdObject.SetJudgeObject(_judgeGradeObjectList[startButtonPos], _touchEffectObjectList[startButtonPos]);
					_activeNoteList.Add(holdObject);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.BreakHold || note.type.getEnum() == NotesTypeID.Def.ExBreakHold)
			{
				foreach (BreakHoldNote breakHoldObject in _breakHoldObjectList)
				{
					if (breakHoldObject.gameObject.activeSelf)
					{
						continue;
					}
					breakHoldObject.transform.SetParent(_launcherObjectList[startButtonPos].transform, worldPositionStays: false);
					breakHoldObject.transform.SetAsFirstSibling();
					breakHoldObject.gameObject.SetActive(value: true);
					breakHoldObject.MonitorId = MonitorIndex;
					foreach (NoteGuide guideObject3 in _guideObjectList)
					{
						if (!guideObject3.gameObject.activeSelf)
						{
							breakHoldObject.SetGuideObject(guideObject3);
							break;
						}
					}
					breakHoldObject.ExNote = note.type.getEnum() == NotesTypeID.Def.ExBreakHold;
					breakHoldObject.Initialize(note);
					breakHoldObject.SetJudgeObject(_judgeGradeObjectList[startButtonPos], _touchEffectObjectList[startButtonPos]);
					_activeNoteList.Add(breakHoldObject);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.Star || note.type.getEnum() == NotesTypeID.Def.ExStar)
			{
				foreach (StarNote starObject in _starObjectList)
				{
					if (starObject.gameObject.activeSelf)
					{
						continue;
					}
					starObject.transform.SetParent(_launcherObjectList[startButtonPos].transform, worldPositionStays: false);
					starObject.transform.SetAsFirstSibling();
					starObject.gameObject.SetActive(value: true);
					starObject.MonitorId = MonitorIndex;
					foreach (NoteGuide guideObject4 in _guideObjectList)
					{
						if (!guideObject4.gameObject.activeSelf)
						{
							starObject.SetGuideObject(guideObject4);
							break;
						}
					}
					starObject.ExNote = note.type.getEnum() == NotesTypeID.Def.ExStar;
					starObject.Initialize(note);
					starObject.SetJudgeObject(_judgeGradeObjectList[startButtonPos], _touchEffectObjectList[startButtonPos]);
					_activeNoteList.Add(starObject);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.BreakStar || note.type.getEnum() == NotesTypeID.Def.ExBreakStar)
			{
				foreach (BreakStarNote breakStarObject in _breakStarObjectList)
				{
					if (breakStarObject.gameObject.activeSelf)
					{
						continue;
					}
					breakStarObject.transform.SetParent(_launcherObjectList[startButtonPos].transform, worldPositionStays: false);
					breakStarObject.transform.SetAsFirstSibling();
					breakStarObject.gameObject.SetActive(value: true);
					breakStarObject.MonitorId = MonitorIndex;
					foreach (NoteGuide guideObject5 in _guideObjectList)
					{
						if (!guideObject5.gameObject.activeSelf)
						{
							breakStarObject.SetGuideObject(guideObject5);
							break;
						}
					}
					breakStarObject.ExNote = note.type.getEnum() == NotesTypeID.Def.ExBreakStar;
					breakStarObject.Initialize(note);
					breakStarObject.SetJudgeObject(_judgeGradeObjectList[startButtonPos], _touchEffectObjectList[startButtonPos]);
					_activeNoteList.Add(breakStarObject);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.Break || note.type.getEnum() == NotesTypeID.Def.ExBreakTap)
			{
				foreach (BreakNote breakObject in _breakObjectList)
				{
					if (breakObject.gameObject.activeSelf)
					{
						continue;
					}
					breakObject.transform.SetParent(_launcherObjectList[startButtonPos].transform, worldPositionStays: false);
					breakObject.transform.SetAsFirstSibling();
					breakObject.gameObject.SetActive(value: true);
					breakObject.MonitorId = MonitorIndex;
					foreach (NoteGuide guideObject6 in _guideObjectList)
					{
						if (!guideObject6.gameObject.activeSelf)
						{
							breakObject.SetGuideObject(guideObject6);
							break;
						}
					}
					breakObject.ExNote = note.type.getEnum() == NotesTypeID.Def.ExBreakTap;
					breakObject.Initialize(note);
					breakObject.SetJudgeObject(_judgeGradeObjectList[startButtonPos], _touchEffectObjectList[startButtonPos]);
					_activeNoteList.Add(breakObject);
					return true;
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.Slide || note.type.getEnum() == NotesTypeID.Def.ExSlide || note.type.getEnum() == NotesTypeID.Def.BreakSlide || note.type.getEnum() == NotesTypeID.Def.ExBreakSlide)
			{
				if (note.slideData.type == SlideType.Slide_Fan)
				{
					foreach (SlideFan fanSlideObject in _fanSlideObjectList)
					{
						if (!fanSlideObject.gameObject.activeSelf)
						{
							fanSlideObject.transform.SetParent(_slideLauncherObjectList[0].transform, worldPositionStays: false);
							fanSlideObject.transform.SetAsFirstSibling();
							fanSlideObject.gameObject.SetActive(value: true);
							fanSlideObject.MonitorId = MonitorIndex;
							fanSlideObject.ButtonId = note.startButtonPos;
							_judgeSlideObjectList[_slideJudgeIndex].transform.SetParent(_slideLauncherObjectList[0].transform, worldPositionStays: false);
							fanSlideObject.SetJudgeObject(_judgeSlideObjectList[_slideJudgeIndex]);
							_slideJudgeIndex = (_slideJudgeIndex + 1) % _judgeSlideObjectList.Count;
							int slideArrowNum = fanSlideObject.GetSlideArrowNum(note);
							fanSlideObject.SetBaseArrowSortingOrder(SlideArrowSortingOrderNum);
							SlideArrowSortingOrderNum += slideArrowNum;
							fanSlideObject.Initialize(note);
							_activeSlideList.Add(fanSlideObject);
							return true;
						}
					}
				}
				else
				{
					foreach (SlideRoot slideObject in _slideObjectList)
					{
						if (slideObject.gameObject.activeSelf)
						{
							continue;
						}
						slideObject.transform.SetParent(_slideLauncherObjectList[0].transform, worldPositionStays: false);
						slideObject.transform.SetAsFirstSibling();
						slideObject.gameObject.SetActive(value: true);
						slideObject.MonitorId = MonitorIndex;
						slideObject.ButtonId = note.startButtonPos;
						_judgeSlideObjectList[_slideJudgeIndex].transform.SetParent(_slideLauncherObjectList[0].transform, worldPositionStays: false);
						slideObject.SetJudgeObject(_judgeSlideObjectList[_slideJudgeIndex]);
						_slideJudgeIndex = (_slideJudgeIndex + 1) % _judgeSlideObjectList.Count;
						slideObject.ResetArrowObject();
						int slideArrowNum2 = slideObject.GetSlideArrowNum(note);
						int num = 0;
						if (note.type.getEnum() == NotesTypeID.Def.Slide)
						{
							foreach (SpriteRenderer arrowObject in _arrowObjectList)
							{
								if (!arrowObject.gameObject.activeSelf)
								{
									slideObject.SetArrowObject(arrowObject.gameObject);
									_activeArrowList.Add(arrowObject);
									num++;
									if (num >= slideArrowNum2)
									{
										break;
									}
								}
							}
						}
						else if (note.type.getEnum() == NotesTypeID.Def.BreakSlide)
						{
							foreach (BreakSlide breakArrowObject in _breakArrowObjectList)
							{
								if (!breakArrowObject.gameObject.activeSelf)
								{
									slideObject.SetBreakArrowObject(breakArrowObject.gameObject);
									_activeBreakArrowList.Add(breakArrowObject);
									num++;
									if (num >= slideArrowNum2)
									{
										break;
									}
								}
							}
						}
						slideObject.SetBaseArrowSortingOrder(SlideArrowSortingOrderNum);
						SlideArrowSortingOrderNum += slideArrowNum2;
						slideObject.Initialize(note);
						_activeSlideList.Add(slideObject);
						return true;
					}
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.TouchTap)
			{
				if (note.touchArea == TouchSensorType.B)
				{
					foreach (TouchNoteB touchBObject in _touchBObjectList)
					{
						if (!touchBObject.gameObject.activeSelf)
						{
							touchBObject.transform.SetParent(_touchBLauncherObjectList[startButtonPos].transform, worldPositionStays: false);
							touchBObject.transform.SetAsFirstSibling();
							touchBObject.gameObject.SetActive(value: true);
							touchBObject.MonitorId = MonitorIndex;
							touchBObject.ExNote = false;
							touchBObject.Initialize(note);
							touchBObject.SetJudgeObject(_judgeGradeTouchBObjectList[startButtonPos], _touchEffectBObjectList[startButtonPos]);
							touchBObject.SetEffectObject(_tapCEffectObj);
							touchBObject.SetReserveObject(_touchReserveBObjectList[startButtonPos]);
							_touchReserveBObjectList[startButtonPos].gameObject.SetActive(value: true);
							GetTouchReserve(note, ref _targetIndexs);
							_touchReserveBObjectList[startButtonPos].SetReserveCount(_targetIndexs);
							_activeNoteList.Add(touchBObject);
							return true;
						}
					}
				}
				else if (note.touchArea == TouchSensorType.E)
				{
					foreach (TouchNoteB touchBObject2 in _touchBObjectList)
					{
						if (!touchBObject2.gameObject.activeSelf)
						{
							touchBObject2.transform.SetParent(_touchELauncherObjectList[startButtonPos].transform, worldPositionStays: false);
							touchBObject2.transform.SetAsFirstSibling();
							touchBObject2.gameObject.SetActive(value: true);
							touchBObject2.MonitorId = MonitorIndex;
							touchBObject2.ExNote = false;
							touchBObject2.Initialize(note);
							touchBObject2.SetJudgeObject(_judgeGradeTouchEObjectList[startButtonPos], _touchEffectEObjectList[startButtonPos]);
							touchBObject2.SetEffectObject(_tapCEffectObj);
							touchBObject2.SetReserveObject(_touchReserveEObjectList[startButtonPos]);
							_touchReserveEObjectList[startButtonPos].gameObject.SetActive(value: true);
							GetTouchReserve(note, ref _targetIndexs);
							_touchReserveEObjectList[startButtonPos].SetReserveCount(_targetIndexs);
							_activeNoteList.Add(touchBObject2);
							return true;
						}
					}
				}
				else if (note.touchArea == TouchSensorType.A)
				{
					foreach (TouchNoteB touchBObject3 in _touchBObjectList)
					{
						if (!touchBObject3.gameObject.activeSelf)
						{
							touchBObject3.transform.SetParent(_touchALauncherObjectList[startButtonPos].transform, worldPositionStays: false);
							touchBObject3.transform.SetAsFirstSibling();
							touchBObject3.gameObject.SetActive(value: true);
							touchBObject3.MonitorId = MonitorIndex;
							touchBObject3.ExNote = false;
							touchBObject3.Initialize(note);
							touchBObject3.SetJudgeObject(_judgeGradeTouchAObjectList[startButtonPos], _touchEffectAObjectList[startButtonPos]);
							touchBObject3.SetEffectObject(_tapCEffectObj);
							touchBObject3.SetReserveObject(_touchReserveAObjectList[startButtonPos]);
							_touchReserveAObjectList[startButtonPos].gameObject.SetActive(value: true);
							GetTouchReserve(note, ref _targetIndexs);
							_touchReserveAObjectList[startButtonPos].SetReserveCount(_targetIndexs);
							_activeNoteList.Add(touchBObject3);
							return true;
						}
					}
				}
				else if (note.touchArea == TouchSensorType.D)
				{
					foreach (TouchNoteB touchBObject4 in _touchBObjectList)
					{
						if (!touchBObject4.gameObject.activeSelf)
						{
							touchBObject4.transform.SetParent(_touchDLauncherObjectList[startButtonPos].transform, worldPositionStays: false);
							touchBObject4.transform.SetAsFirstSibling();
							touchBObject4.gameObject.SetActive(value: true);
							touchBObject4.MonitorId = MonitorIndex;
							touchBObject4.ExNote = false;
							touchBObject4.Initialize(note);
							touchBObject4.SetJudgeObject(_judgeGradeTouchDObjectList[startButtonPos], _touchEffectDObjectList[startButtonPos]);
							touchBObject4.SetEffectObject(_tapCEffectObj);
							touchBObject4.SetReserveObject(_touchReserveDObjectList[startButtonPos]);
							_touchReserveDObjectList[startButtonPos].gameObject.SetActive(value: true);
							GetTouchReserve(note, ref _targetIndexs);
							_touchReserveDObjectList[startButtonPos].SetReserveCount(_targetIndexs);
							_activeNoteList.Add(touchBObject4);
							return true;
						}
					}
				}
				else if (note.touchArea == TouchSensorType.C)
				{
					foreach (TouchNoteC touchCTapObject in _touchCTapObjectList)
					{
						if (!touchCTapObject.gameObject.activeSelf)
						{
							touchCTapObject.transform.SetParent(_touchCLauncherObjectList[0].transform, worldPositionStays: false);
							touchCTapObject.transform.SetAsFirstSibling();
							touchCTapObject.gameObject.SetActive(value: true);
							touchCTapObject.MonitorId = MonitorIndex;
							touchCTapObject.ExNote = false;
							touchCTapObject.Initialize(note);
							touchCTapObject.SetJudgeObject(_judgeGradeTouchCObjectList[0], _touchEffectCObjectList[0]);
							touchCTapObject.SetEffectObject(_tapCEffectObj);
							touchCTapObject.SetReserveObject(_touchReserveCObjectList[startButtonPos]);
							_touchReserveCObjectList[startButtonPos].gameObject.SetActive(value: true);
							GetTouchReserve(note, ref _targetIndexs);
							_touchReserveCObjectList[startButtonPos].SetReserveCount(_targetIndexs);
							_activeNoteList.Add(touchCTapObject);
							return true;
						}
					}
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.TouchHold)
			{
				List<TouchChainList> touchHoldChainList = NoteMng.getReader().GetTouchHoldChainList();
				if (note.touchArea == TouchSensorType.B)
				{
					foreach (TouchHoldC touchBHoldObject in _touchBHoldObjectList)
					{
						if (!touchBHoldObject.gameObject.activeSelf)
						{
							touchBHoldObject.transform.SetParent(_touchBLauncherObjectList[startButtonPos].transform, worldPositionStays: false);
							touchBHoldObject.transform.SetAsFirstSibling();
							touchBHoldObject.gameObject.SetActive(value: true);
							touchBHoldObject.MonitorId = MonitorIndex;
							touchBHoldObject.ExNote = false;
							touchBHoldObject.Initialize(note);
							touchBHoldObject.SetJudgeObject(_judgeGradeTouchBObjectList[startButtonPos], _touchEffectBObjectList[startButtonPos]);
							touchBHoldObject.SetEffectObject(_tapCEffectObj);
							touchBHoldObject.SetReserveObject(_touchReserveBObjectList[startButtonPos]);
							if (note.indexTouchGroup >= 0)
							{
								touchHoldChainList[note.indexTouchGroup].touchHoldList.Add(touchBHoldObject);
							}
							_touchReserveBObjectList[startButtonPos].gameObject.SetActive(value: true);
							GetTouchReserve(note, ref _targetIndexs);
							_touchReserveBObjectList[startButtonPos].SetReserveCount(_targetIndexs);
							_activeNoteList.Add(touchBHoldObject);
							return true;
						}
					}
				}
				else if (note.touchArea == TouchSensorType.E)
				{
					foreach (TouchHoldC touchBHoldObject2 in _touchBHoldObjectList)
					{
						if (!touchBHoldObject2.gameObject.activeSelf)
						{
							touchBHoldObject2.transform.SetParent(_touchELauncherObjectList[startButtonPos].transform, worldPositionStays: false);
							touchBHoldObject2.transform.SetAsFirstSibling();
							touchBHoldObject2.gameObject.SetActive(value: true);
							touchBHoldObject2.MonitorId = MonitorIndex;
							touchBHoldObject2.ExNote = false;
							touchBHoldObject2.Initialize(note);
							touchBHoldObject2.SetJudgeObject(_judgeGradeTouchEObjectList[startButtonPos], _touchEffectEObjectList[startButtonPos]);
							touchBHoldObject2.SetEffectObject(_tapCEffectObj);
							touchBHoldObject2.SetReserveObject(_touchReserveEObjectList[startButtonPos]);
							if (note.indexTouchGroup >= 0)
							{
								touchHoldChainList[note.indexTouchGroup].touchHoldList.Add(touchBHoldObject2);
							}
							_touchReserveEObjectList[startButtonPos].gameObject.SetActive(value: true);
							GetTouchReserve(note, ref _targetIndexs);
							_touchReserveEObjectList[startButtonPos].SetReserveCount(_targetIndexs);
							_activeNoteList.Add(touchBHoldObject2);
							return true;
						}
					}
				}
				else if (note.touchArea == TouchSensorType.A)
				{
					foreach (TouchHoldC touchBHoldObject3 in _touchBHoldObjectList)
					{
						if (!touchBHoldObject3.gameObject.activeSelf)
						{
							touchBHoldObject3.transform.SetParent(_touchALauncherObjectList[startButtonPos].transform, worldPositionStays: false);
							touchBHoldObject3.transform.SetAsFirstSibling();
							touchBHoldObject3.gameObject.SetActive(value: true);
							touchBHoldObject3.MonitorId = MonitorIndex;
							touchBHoldObject3.ExNote = false;
							touchBHoldObject3.Initialize(note);
							touchBHoldObject3.SetJudgeObject(_judgeGradeTouchAObjectList[startButtonPos], _touchEffectAObjectList[startButtonPos]);
							touchBHoldObject3.SetEffectObject(_tapCEffectObj);
							touchBHoldObject3.SetReserveObject(_touchReserveAObjectList[startButtonPos]);
							if (note.indexTouchGroup >= 0)
							{
								touchHoldChainList[note.indexTouchGroup].touchHoldList.Add(touchBHoldObject3);
							}
							_touchReserveAObjectList[startButtonPos].gameObject.SetActive(value: true);
							GetTouchReserve(note, ref _targetIndexs);
							_touchReserveAObjectList[startButtonPos].SetReserveCount(_targetIndexs);
							_activeNoteList.Add(touchBHoldObject3);
							return true;
						}
					}
				}
				else if (note.touchArea == TouchSensorType.D)
				{
					foreach (TouchHoldC touchBHoldObject4 in _touchBHoldObjectList)
					{
						if (!touchBHoldObject4.gameObject.activeSelf)
						{
							touchBHoldObject4.transform.SetParent(_touchDLauncherObjectList[startButtonPos].transform, worldPositionStays: false);
							touchBHoldObject4.transform.SetAsFirstSibling();
							touchBHoldObject4.gameObject.SetActive(value: true);
							touchBHoldObject4.MonitorId = MonitorIndex;
							touchBHoldObject4.ExNote = false;
							touchBHoldObject4.Initialize(note);
							touchBHoldObject4.SetJudgeObject(_judgeGradeTouchDObjectList[startButtonPos], _touchEffectDObjectList[startButtonPos]);
							touchBHoldObject4.SetEffectObject(_tapCEffectObj);
							touchBHoldObject4.SetReserveObject(_touchReserveDObjectList[startButtonPos]);
							if (note.indexTouchGroup >= 0)
							{
								touchHoldChainList[note.indexTouchGroup].touchHoldList.Add(touchBHoldObject4);
							}
							_touchReserveDObjectList[startButtonPos].gameObject.SetActive(value: true);
							GetTouchReserve(note, ref _targetIndexs);
							_touchReserveDObjectList[startButtonPos].SetReserveCount(_targetIndexs);
							_activeNoteList.Add(touchBHoldObject4);
							return true;
						}
					}
				}
				else if (note.touchArea == TouchSensorType.C)
				{
					foreach (TouchHoldC touchCHoldObject in _touchCHoldObjectList)
					{
						if (!touchCHoldObject.gameObject.activeSelf)
						{
							touchCHoldObject.transform.SetParent(_touchCLauncherObjectList[0].transform, worldPositionStays: false);
							touchCHoldObject.transform.SetAsFirstSibling();
							touchCHoldObject.gameObject.SetActive(value: true);
							touchCHoldObject.MonitorId = MonitorIndex;
							touchCHoldObject.ExNote = false;
							touchCHoldObject.Initialize(note);
							touchCHoldObject.SetJudgeObject(_judgeGradeTouchCObjectList[startButtonPos], _touchEffectCObjectList[startButtonPos]);
							touchCHoldObject.SetEffectObject(_tapCEffectObj);
							touchCHoldObject.SetReserveObject(_touchReserveCObjectList[startButtonPos]);
							if (note.indexTouchGroup >= 0)
							{
								touchHoldChainList[note.indexTouchGroup].touchHoldList.Add(touchCHoldObject);
							}
							_touchReserveCObjectList[startButtonPos].gameObject.SetActive(value: true);
							GetTouchReserve(note, ref _targetIndexs);
							_touchReserveCObjectList[startButtonPos].SetReserveCount(_targetIndexs);
							_activeNoteList.Add(touchCHoldObject);
							return true;
						}
					}
				}
			}
			else if (note.type.getEnum() == NotesTypeID.Def.ConnectSlide)
			{
				return true;
			}
			return false;
		}

		public void SetDebugSkipFlame()
		{
			_debugSkipNow = true;
		}

		public void ForceNoteCollect()
		{
			foreach (TapNote tapObject in _tapObjectList)
			{
				tapObject.gameObject.SetActive(value: false);
				tapObject.transform.SetParent(_tapListParent.transform, worldPositionStays: false);
			}
			foreach (HoldNote holdObject in _holdObjectList)
			{
				holdObject.gameObject.SetActive(value: false);
				holdObject.transform.SetParent(_holdListParent.transform, worldPositionStays: false);
			}
			foreach (BreakHoldNote breakHoldObject in _breakHoldObjectList)
			{
				breakHoldObject.gameObject.SetActive(value: false);
				breakHoldObject.transform.SetParent(_breakHoldListParent.transform, worldPositionStays: false);
			}
			foreach (StarNote starObject in _starObjectList)
			{
				starObject.gameObject.SetActive(value: false);
				starObject.transform.SetParent(_starListParent.transform, worldPositionStays: false);
			}
			foreach (BreakNote breakObject in _breakObjectList)
			{
				breakObject.gameObject.SetActive(value: false);
				breakObject.transform.SetParent(_breakListParent.transform, worldPositionStays: false);
			}
			foreach (BreakStarNote breakStarObject in _breakStarObjectList)
			{
				breakStarObject.gameObject.SetActive(value: false);
				breakStarObject.transform.SetParent(_breakStarListParent.transform, worldPositionStays: false);
			}
			foreach (TouchNoteB touchBObject in _touchBObjectList)
			{
				touchBObject.gameObject.SetActive(value: false);
				touchBObject.transform.SetParent(_touchListParent.transform, worldPositionStays: false);
			}
			foreach (TouchHoldC touchBHoldObject in _touchBHoldObjectList)
			{
				touchBHoldObject.gameObject.SetActive(value: false);
				touchBHoldObject.transform.SetParent(_touchHoldListParent.transform, worldPositionStays: false);
			}
			foreach (TouchNoteC touchCTapObject in _touchCTapObjectList)
			{
				touchCTapObject.gameObject.SetActive(value: false);
				touchCTapObject.transform.SetParent(_touchCTapListParent.transform, worldPositionStays: false);
			}
			foreach (TouchHoldC touchCHoldObject in _touchCHoldObjectList)
			{
				touchCHoldObject.gameObject.SetActive(value: false);
				touchCHoldObject.transform.SetParent(_touchCHoldListParent.transform, worldPositionStays: false);
			}
			foreach (TouchReserve touchReserveBObject in _touchReserveBObjectList)
			{
				touchReserveBObject.gameObject.SetActive(value: false);
				touchReserveBObject.Initialize(monitorIndex);
			}
			foreach (TouchReserve touchReserveEObject in _touchReserveEObjectList)
			{
				touchReserveEObject.gameObject.SetActive(value: false);
				touchReserveEObject.Initialize(monitorIndex);
			}
			foreach (TouchReserve touchReserveAObject in _touchReserveAObjectList)
			{
				touchReserveAObject.gameObject.SetActive(value: false);
				touchReserveAObject.Initialize(monitorIndex);
			}
			foreach (TouchReserve touchReserveDObject in _touchReserveDObjectList)
			{
				touchReserveDObject.gameObject.SetActive(value: false);
				touchReserveDObject.Initialize(monitorIndex);
			}
			foreach (TouchReserve touchReserveCObject in _touchReserveCObjectList)
			{
				touchReserveCObject.gameObject.SetActive(value: false);
				touchReserveCObject.Initialize(monitorIndex);
			}
			foreach (SlideRoot slideObject in _slideObjectList)
			{
				slideObject.ResetArrowObject();
				slideObject.gameObject.SetActive(value: false);
				slideObject.transform.SetParent(_slideListParent.transform, worldPositionStays: false);
			}
			foreach (SlideFan fanSlideObject in _fanSlideObjectList)
			{
				fanSlideObject.gameObject.SetActive(value: false);
				fanSlideObject.transform.SetParent(_fanSlideListParent.transform, worldPositionStays: false);
			}
			foreach (SpriteRenderer arrowObject in _arrowObjectList)
			{
				arrowObject.gameObject.SetActive(value: false);
				arrowObject.transform.SetParent(_slideListParent.transform, worldPositionStays: false);
			}
			foreach (BreakSlide breakArrowObject in _breakArrowObjectList)
			{
				breakArrowObject.gameObject.SetActive(value: false);
				breakArrowObject.transform.SetParent(_slideListParent.transform, worldPositionStays: false);
			}
			foreach (SlideJudge judgeSlideObject in _judgeSlideObjectList)
			{
				judgeSlideObject.gameObject.SetActive(value: false);
				judgeSlideObject.transform.SetParent(_slideJudgeListParent.transform, worldPositionStays: false);
			}
			foreach (BarGuide barGuideObject in _barGuideObjectList)
			{
				barGuideObject.gameObject.SetActive(value: false);
				barGuideObject.transform.SetParent(_barGuideListParent.transform, worldPositionStays: false);
			}
			foreach (NoteGuide guideObject in _guideObjectList)
			{
				guideObject.gameObject.SetActive(value: false);
				guideObject.transform.SetParent(_guideListParent.transform, worldPositionStays: false);
			}
			foreach (TouchEffect touchEffectObject in _touchEffectObjectList)
			{
				touchEffectObject.gameObject.SetActive(value: false);
				touchEffectObject.StopAll();
			}
			foreach (TouchEffect touchEffectBObject in _touchEffectBObjectList)
			{
				touchEffectBObject.gameObject.SetActive(value: false);
				touchEffectBObject.StopAll();
			}
			foreach (TouchEffect touchEffectEObject in _touchEffectEObjectList)
			{
				touchEffectEObject.gameObject.SetActive(value: false);
				touchEffectEObject.StopAll();
			}
			foreach (TouchEffect touchEffectAObject in _touchEffectAObjectList)
			{
				touchEffectAObject.gameObject.SetActive(value: false);
				touchEffectAObject.StopAll();
			}
			foreach (TouchEffect touchEffectDObject in _touchEffectDObjectList)
			{
				touchEffectDObject.gameObject.SetActive(value: false);
				touchEffectDObject.StopAll();
			}
			foreach (TouchEffect touchEffectCObject in _touchEffectCObjectList)
			{
				touchEffectCObject.gameObject.SetActive(value: false);
				touchEffectCObject.StopAll();
			}
			foreach (NoteData note in NoteMng.getReader().GetNoteList())
			{
				if (note != null)
				{
					note.isUsed = false;
					note.isJudged = false;
					note.playAnsSoundHead = false;
					note.playAnsSoundTail = false;
				}
			}
			foreach (TouchChainList touchChain in NoteMng.getReader().GetTouchChainList())
			{
				if (touchChain != null)
				{
					touchChain.EndCount = 0;
					touchChain.ChainJudge = NoteJudge.ETiming.TooLate;
				}
			}
			foreach (TouchChainList touchHoldChain in NoteMng.getReader().GetTouchHoldChainList())
			{
				if (touchHoldChain != null)
				{
					touchHoldChain.EndCount = 0;
					touchHoldChain.ChainJudge = NoteJudge.ETiming.TooLate;
				}
			}
			_activeArrowList.Clear();
			_activeBreakArrowList.Clear();
			SlideArrowSortingOrderNum = 0;
			SoundManager.StopGameSingleSe(MonitorIndex, SoundManager.PlayerID.TouchHoldLoop);
		}

		public void ResetClickFlag()
		{
			foreach (ClickData clickSe in NoteMng.getReader().GetCompositioin()._clickSeList)
			{
				clickSe.Played = false;
			}
		}

		private void GetTouchReserve(NoteData target, ref List<TouchReserve.ReserveData> touchNoteIndexs)
		{
			touchNoteIndexs.Clear();
			float num = guideSpeed4BeatTouch * 4f;
			foreach (NoteData note in NoteMng.getReader().GetNoteList())
			{
				if (note != null && !note.isUsed && note.touchArea == target.touchArea && note.startButtonPos == target.startButtonPos && target != note)
				{
					if (!(target.time.msec <= note.time.msec) || !(target.time.msec + num >= note.time.msec))
					{
						break;
					}
					touchNoteIndexs.Add(new TouchReserve.ReserveData(note.indexNote, note.isEach));
				}
			}
		}

		public void SetActiveNotesField(bool flg)
		{
			_NoteRoot.SetActive(flg);
		}

		public int GetPushPhase()
		{
			return _trackSkipObject.GetPushPhase();
		}

		public int GetPushPhaseRetry()
		{
			return _quickRetry.GetPushPhase();
		}

		public void ResetOptionSpeed()
		{
			guideSpeed4BeatTap = GameManager.GetNoteSpeedForBeat((int)Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).UserOption.GetNoteSpeed);
			guideSpeed4BeatTouch = GameManager.GetTouchSpeedForBeat((int)Singleton<GamePlayManager>.Instance.GetGameScore(monitorIndex).UserOption.GetTouchSpeed);
			apperMsecTap = guideSpeed4BeatTap * 8f;
			apperMsecTouch = guideSpeed4BeatTouch * 5f;
		}

		public void SetMovieMaterial(Material material)
		{
			// CRI video may use planar YUV rather than a Unity main texture.
			if (material == null || (!material.HasProperty("_TextureY") &&
				(!material.HasProperty("_MainTex") || material.mainTexture == null)))
			{
				_movieSprite.enabled = false;
				if (_movieMaskSprite != null) _movieMaskSprite.enabled = false;
				return;
			}
			_movieSprite.enabled = true;
			if (_movieMaskSprite != null) _movieMaskSprite.enabled = true;
			_movieSprite.sharedMaterial = material;
		}
	}
}
