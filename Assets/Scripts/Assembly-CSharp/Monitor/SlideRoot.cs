using System;
using System.Collections.Generic;
using DB;
using MAI2.Util;
using Manager;
using Monitor.Game;
using Process;
using UnityEngine;

namespace Monitor
{
	public class SlideRoot : MonoBehaviour
	{
		private struct HitAreaParam
		{
			public SlideManager.HitArea hitArea;

			public int button;

			public HitAreaParam(SlideManager.HitArea area, int btn)
			{
				hitArea = area;
				button = btn;
			}
		}

		[SerializeField]
		private GameObject _arrowPrefub;

		[SerializeField]
		private GameObject _breakArrowPrefub;

		[SerializeField]
		protected GameObject _starPrefub;

		[SerializeField]
		protected GameObject _breakStarPrefub;

		protected int NoteIndex;

		protected int SlideIndex;

		protected const float NoteIndexZposDiff = 0.0001f;

		private readonly List<GameObject> _arrowList = new List<GameObject>();

		private readonly List<GameObject> _breakArrowList = new List<GameObject>();

		private GameObject _starNote;

		private GameObject _breakStarNote;

		private GameObject _baseStarNote;

		protected SlideJudge JudgeObj;

		protected const float StarScale = 1.5f;

		protected int MonitorIndex;

		protected readonly List<SpriteRenderer> _spriteRenders = new List<SpriteRenderer>();

		protected readonly List<BreakSlide> _breakSpriteRenders = new List<BreakSlide>();

		protected SpriteRenderer SpriteRender;

		protected BreakStarNote BreakSpriteRender;

		protected SpriteRenderer BaseSpriteRender;

		protected bool PlaySlideSe;

		protected bool EndFlag;

		protected bool DispJudge;

		protected bool EachFlag;

		protected bool BreakFlag;

		protected bool UpdateAlphaFlag;

		protected NoteJudge.EJudgeType JudgeType = NoteJudge.EJudgeType.SlideOut;

		protected float DefaultMsec;

		protected float AppearMsec;

		protected float StarLaunchMsec;

		protected float StarArriveMsec;

		protected float TailMsec;

		protected float StartMsec;

		protected NoteJudge.ETiming JudgeResult;

		protected float JudgeTimingDiffMsec;

		private List<List<Vector4>> _slideVecListList;

		private List<SlideManager.HitArea> _hitAreaList;

		private List<SlideManager.HitArea> _subHitAreaList;

		private int _hitIndex;

		private bool _hitIn;

		private int _hitSubIndex;

		protected bool ShotJudgeSound;

		protected float lastWaitTime;

		protected float lastWaitTimeForJudge;

		protected NoteData NoteData;

		protected SlideType SlideType;

		protected SlideType EndSlideType;

		protected NotesTypeID NotesType;

		protected NotesManager NoteMng;

		private int _dispLaneNum;

		protected int _baseArrowSortingOrder;

		private const int SHOW_SLIDE_MAX = 50;

		private const bool _SLIDE_START_GURAD_ = true;

		private const bool _SLIDE_TOUCH_GURAD_ = true;

		public Transform ParentTransform { get; set; }

		public int ButtonId { get; set; }

		public int EndButtonId { get; set; }

		public int MonitorId
		{
			get
			{
				return MonitorIndex;
			}
			set
			{
				MonitorIndex = value;
			}
		}

		protected float GetLaneZPosition()
		{
			return -3f + (float)NoteIndex * 0.0001f;
		}

		protected float GetStarZPosition()
		{
			return -4f + (float)NoteIndex * 0.0001f;
		}

		protected float GetJudgeZPosition()
		{
			return -4f;
		}

		public List<GameObject> GetArrowObjList()
		{
			return _arrowList;
		}

		public bool IsEnd()
		{
			return EndFlag;
		}

		public NoteJudge.ETiming GetJudgeResult()
		{
			return JudgeResult;
		}

		public float GetJudgeStartMsec()
		{
			return NoteJudge.GetNoteCheckStart(JudgeType);
		}

		public float GetJudgeEndMsec()
		{
			return NoteJudge.GetNoteCheckEnd(JudgeType);
		}

		protected bool IsNoteCheckTimeStart(float judgeTimingFrame)
		{
			return NotesManager.GetCurrentMsec() - judgeTimingFrame * 16.666666f >= StarLaunchMsec + GetJudgeStartMsec();
		}

		protected bool IsNoteCheckTimeStartIgnoreJudgeWait()
		{
			return NotesManager.GetCurrentMsec() + NoteJudge.JudgeAdjustMs >= AppearMsec;
		}

		protected void ReserveSlideTouchSe()
		{
			if (BreakFlag)
			{
				Singleton<GameSingleCueCtrl>.Instance.ReserveBreakSlideTouchSe(MonitorIndex);
			}
			else
			{
				Singleton<GameSingleCueCtrl>.Instance.ReserveSlideTouchSe(MonitorIndex);
			}
		}

		protected void ReserveSlideSe()
		{
			if (NotesType.isBreak())
			{
				Singleton<GameSingleCueCtrl>.Instance.ReserveBreakSlideSe(MonitorIndex, NoteJudge.ConvertJudge(GetJudgeResult()));
			}
		}

		private void Awake()
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(_starPrefub);
			gameObject.transform.SetParent(base.transform);
			_starNote = gameObject;
			SpriteRender = gameObject.GetComponent<SpriteRenderer>();
			GameObject gameObject2 = UnityEngine.Object.Instantiate(_breakStarPrefub);
			gameObject2.transform.SetParent(base.transform);
			_breakStarNote = gameObject2;
			BreakSpriteRender = gameObject2.GetComponent<BreakStarNote>();
			_hitAreaList = new List<SlideManager.HitArea>();
			_subHitAreaList = new List<SlideManager.HitArea>();
			_slideVecListList = new List<List<Vector4>>();
		}

		public void SetJudgeObject(SlideJudge slideJudge)
		{
			JudgeObj = slideJudge;
		}

		public virtual void SetEach(bool eachFlag)
		{
			if (!BreakFlag)
			{
				foreach (SpriteRenderer spriteRender in _spriteRenders)
				{
					spriteRender.sprite = (eachFlag ? GameNoteImageContainer.EachSlide[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.SlideDesign] : GameNoteImageContainer.NormalSlide[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.SlideDesign]);
				}
			}
			else
			{
				foreach (BreakSlide breakSpriteRender in _breakSpriteRenders)
				{
					breakSpriteRender.SetSprite(MonitorIndex, NoteIndex);
				}
			}
			SpriteRender.sprite = (BreakFlag ? GameNoteImageContainer.BreakStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.SlideDesign] : (eachFlag ? GameNoteImageContainer.EachStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.SlideDesign] : GameNoteImageContainer.NormalStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.SlideDesign, (int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.StarType]));
			BreakSpriteRender.MonitorId = MonitorId;
			EachFlag = eachFlag;
		}

		public virtual void SetBaseArrowSortingOrder(int baseArrowSortingOrder)
		{
			_baseArrowSortingOrder = baseArrowSortingOrder;
		}

		public virtual void Initialize(NoteData note)
		{
			NoteMng = NotesManager.Instance(MonitorId);
			NoteData = note;
			SlideType = note.slideData.type;
			EndSlideType = SlideType;
			NotesType = note.type;
			AppearMsec = note.time.msec;
			ButtonId = note.startButtonPos;
			NoteIndex = note.indexNote;
			SlideIndex = note.indexSlide;
			TailMsec = note.end.msec;
			EndButtonId = note.slideData.targetNote;
			BreakFlag = note.type.isBreak();
			UpdateAlphaFlag = true;
			SetEach(note.isEach);
			JudgeResult = NoteJudge.ETiming.End;
			JudgeTimingDiffMsec = 0f;
			EndFlag = false;
			DispJudge = false;
			PlaySlideSe = false;
			ShotJudgeSound = false;
			DefaultMsec = (float)((double)GameManager.GetNoteSpeedForBeat((int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.GetNoteSpeed) * 4.0);
			StartMsec = AppearMsec - DefaultMsec * 2f;
			StarLaunchMsec = note.slideData.shoot.time.msec;
			StarArriveMsec = note.slideData.arrive.time.msec;
			_slideVecListList.Clear();
			_hitAreaList.Clear();
			_subHitAreaList.Clear();
			_slideVecListList.Add(Singleton<SlideManager>.Instance.GetSlidePath(note.slideData.type, note.startButtonPos, note.slideData.targetNote, ButtonId));
			Singleton<SlideManager>.Instance.GetSlidePath(note.slideData.type, note.startButtonPos, note.slideData.targetNote, ButtonId);
			foreach (SlideManager.HitArea item in Singleton<SlideManager>.Instance.GetSlideHitArea(note.slideData.type, note.startButtonPos, note.slideData.targetNote, ButtonId))
			{
				_hitAreaList.Add(item);
				_subHitAreaList.Add(null);
			}
			_hitIndex = 0;
			_hitSubIndex = 0;
			_hitIn = false;
			base.transform.localRotation = Quaternion.Euler(0f, 0f, -45f * (float)ButtonId);
			List<NoteData> list = note.child;
			List<SlideType> list2 = new List<SlideType>();
			float num = Singleton<SlideManager>.Instance.GetSlideLength(note.slideData.type, note.startButtonPos, note.slideData.targetNote);
			list2.Clear();
			while (list != null)
			{
				List<NoteData> list3 = list;
				list = null;
				foreach (NoteData item2 in list3)
				{
					if (item2.type.getEnum() != NotesTypeID.Def.ConnectSlide)
					{
						continue;
					}
					list2.Add(item2.slideData.type);
					StarArriveMsec = item2.slideData.arrive.time.msec;
					_slideVecListList.Add(Singleton<SlideManager>.Instance.GetSlidePath(item2.slideData.type, item2.startButtonPos, item2.slideData.targetNote, ButtonId));
					num += Singleton<SlideManager>.Instance.GetSlideLength(item2.slideData.type, item2.startButtonPos, item2.slideData.targetNote);
					List<SlideManager.HitArea> slideHitArea = Singleton<SlideManager>.Instance.GetSlideHitArea(item2.slideData.type, item2.startButtonPos, item2.slideData.targetNote, ButtonId);
					bool flag = true;
					foreach (SlideManager.HitArea item3 in slideHitArea)
					{
						if (flag)
						{
							_subHitAreaList[_subHitAreaList.Count - 1] = item3;
							flag = false;
						}
						else
						{
							_hitAreaList.Add(item3);
							_subHitAreaList.Add(null);
						}
					}
					if (item2.child != null)
					{
						list = item2.child;
					}
					TailMsec = item2.end.msec;
					EndButtonId = item2.slideData.targetNote;
					EndSlideType = item2.slideData.type;
					break;
				}
			}
			float value = Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.SlideSize.GetValue();
			_dispLaneNum = 0;
			int count = _slideVecListList.Count;
			int num2 = 0;
			foreach (List<Vector4> slideVecList in _slideVecListList)
			{
				num2++;
				_dispLaneNum += slideVecList.Count - 3;
				if (num2 != count)
				{
					_dispLaneNum++;
				}
				else if (slideVecList[slideVecList.Count - 2].z + 23.556f < slideVecList[slideVecList.Count - 1].z)
				{
					_dispLaneNum++;
				}
			}
			for (int i = 0; i < GetActiveArrowNum(); i++)
			{
				if (_dispLaneNum > i)
				{
					Vector4 arrowData = GetArrowData(i);
					if (!BreakFlag)
					{
						_arrowList[i].SetActive(value: true);
						_arrowList[i].transform.localPosition = new Vector3(arrowData.x, arrowData.y, 0f);
						_arrowList[i].transform.localRotation = Quaternion.Euler(0f, 0f, arrowData.w);
						_arrowList[i].transform.localScale = new Vector3(1f, value, 1f);
						_spriteRenders[i].color = new Color(1f, 1f, 1f, 1f);
						_spriteRenders[i].sortingOrder = -(SlideIndex + _baseArrowSortingOrder + i);
					}
					else
					{
						_breakArrowList[i].SetActive(value: true);
						_breakArrowList[i].transform.localPosition = new Vector3(arrowData.x, arrowData.y, 0f);
						_breakArrowList[i].transform.localRotation = Quaternion.Euler(0f, 0f, arrowData.w);
						_breakArrowList[i].transform.localScale = new Vector3(1f, value, 1f);
						_breakSpriteRenders[i].SpriteRender.color = new Color(1f, 1f, 1f, 1f);
						_breakSpriteRenders[i].SetSortingOrder(-(SlideIndex + _baseArrowSortingOrder + i));
					}
				}
				else if (!BreakFlag)
				{
					_spriteRenders[i].color = GetUnVisibleColor();
					_arrowList[i].SetActive(value: false);
					_arrowList[i].transform.SetParent(ParentTransform, worldPositionStays: false);
					_arrowList.RemoveAt(i);
					i--;
				}
				else
				{
					_breakSpriteRenders[i].SpriteRender.color = GetUnVisibleColor();
					_breakArrowList[i].SetActive(value: false);
					_breakArrowList[i].transform.SetParent(ParentTransform, worldPositionStays: false);
					_breakArrowList.RemoveAt(i);
					i--;
				}
			}
			if (!BreakFlag)
			{
				BaseSpriteRender = SpriteRender;
				BaseSpriteRender.color = new Color(1f, 1f, 1f, 0f);
				BaseSpriteRender.sortingOrder = 32001 - SlideIndex * 10;
				BreakSpriteRender.GetSpriteRender().color = new Color(1f, 1f, 1f, 0f);
				BreakSpriteRender.GetSpriteRender().sortingOrder = 32001 - (SlideIndex * 10 - 1);
				_baseStarNote = _starNote;
				_breakStarNote.SetActive(value: false);
			}
			else
			{
				BreakSpriteRender.SetSlideStar(32001 - SlideIndex * 10);
				BaseSpriteRender = BreakSpriteRender.GetSpriteRender();
				BaseSpriteRender.color = new Color(1f, 1f, 1f, 0f);
				BaseSpriteRender.sortingOrder = 32001 - SlideIndex * 10;
				SpriteRender.color = new Color(1f, 1f, 1f, 0f);
				SpriteRender.sortingOrder = 32001 - (SlideIndex * 10 - 1);
				_baseStarNote = _breakStarNote;
				_starNote.SetActive(value: false);
			}
			_baseStarNote.SetActive(value: true);
			_baseStarNote.transform.localScale = new Vector3(0.75f, 0.75f, 1f);
			_baseStarNote.transform.localPosition = new Vector3(_slideVecListList[0][0].x, _slideVecListList[0][0].y, GetStarZPosition());
			_baseStarNote.transform.localScale = new Vector3(value, value, 1f);
			if (null != JudgeObj)
			{
				Vector4 arrowData2 = GetArrowData(GetSlideArrowNum());
				JudgeObj.transform.localPosition = new Vector3((float)((double)arrowData2.x * Math.Cos(Math.PI / 180.0 * (double)(-45f * (float)ButtonId)) - (double)arrowData2.y * Math.Sin(Math.PI / 180.0 * (double)(-45f * (float)ButtonId))), (float)((double)arrowData2.x * Math.Sin(Math.PI / 180.0 * (double)(-45f * (float)ButtonId)) + (double)arrowData2.y * Math.Cos(Math.PI / 180.0 * (double)(-45f * (float)ButtonId))), GetJudgeZPosition());
				JudgeObj.transform.localRotation = Quaternion.Euler(0f, 0f, arrowData2.w + 180f + -45f * (float)ButtonId);
				if (EndSlideType == SlideType.Slide_Circle_L)
				{
					JudgeObj.SetJudgeType(SlideJudge.SlideJudgeType.Circle);
					JudgeObj.transform.Rotate(0f, 0f, 158f);
					JudgeObj.Flip(flip: true);
				}
				else if (EndSlideType == SlideType.Slide_Circle_R)
				{
					JudgeObj.SetJudgeType(SlideJudge.SlideJudgeType.Circle);
					JudgeObj.transform.Rotate(0f, 0f, 25f);
					JudgeObj.Flip(flip: false);
				}
				else
				{
					JudgeObj.SetJudgeType(SlideJudge.SlideJudgeType.Normal);
					int endButtonId = EndButtonId;
					if ((uint)endButtonId <= 3u)
					{
						JudgeObj.Flip(flip: false);
					}
					else
					{
						JudgeObj.Flip(flip: true);
						JudgeObj.transform.Rotate(0f, 0f, 180f);
					}
				}
			}
			float num3 = StarArriveMsec - StarLaunchMsec;
			SlideManager.HitArea hitArea = _hitAreaList[_hitAreaList.Count - 1];
			lastWaitTime = num3 * (float)(hitArea.PushDistance / totalDistance());
			lastWaitTimeForJudge = lastWaitTime;
		}

		public void Execute()
		{
			if (base.gameObject.activeSelf)
			{
				if (!EndFlag)
				{
					UpdateAlpha();
					MoveStarLane();
					UpdateBreakEffect();
				}
				NoteCheck();
			}
		}

		protected virtual void UpdateAlpha()
		{
			if (!UpdateAlphaFlag)
			{
				return;
			}
			float currentMsec = NotesManager.GetCurrentMsec();
			float num = (AppearMsec - StartMsec) / 21f * (float)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.SlideSpeed;
			float num2 = StartMsec + num;
			float num3 = AppearMsec - currentMsec;
			Color color = new Color(1f, 1f, 1f, 1f);
			if (IsNoteCheckTimeStartIgnoreJudgeWait())
			{
				color.a = 1f;
				UpdateAlphaFlag = false;
			}
			else if (num2 <= currentMsec && currentMsec < AppearMsec)
			{
				float num4 = 0f;
				if (AppearMsec - num2 < 200f)
				{
					num4 = 0.5f * (1f - num3 / (currentMsec - num2));
				}
				else
				{
					num4 = 0.5f * ((currentMsec - num2) / 200f);
					if (num4 > 0.5f)
					{
						num4 = 0.5f;
					}
				}
				color.a = num4;
			}
			else
			{
				color.a = 0f;
			}
			for (int i = 0; i < _dispLaneNum; i++)
			{
				if (!BreakFlag)
				{
					_spriteRenders[i].color = color;
				}
				else
				{
					_breakSpriteRenders[i].SpriteRender.color = color;
				}
			}
		}

		protected virtual void MoveStarLane()
		{
			float currentMsec = NotesManager.GetCurrentMsec();
			float value = Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.SlideSize.GetValue();
			if (AppearMsec >= currentMsec)
			{
				BaseSpriteRender.color = new Color(1f, 1f, 1f, 0f);
				_baseStarNote.transform.localScale = new Vector3(0.75f * value, 0.75f * value, 1f);
			}
			else if (StarLaunchMsec >= currentMsec)
			{
				float num = currentMsec - AppearMsec;
				float num2 = StarLaunchMsec - AppearMsec;
				float num3 = num / num2;
				float a = 1f * num3;
				float num4 = (0.5f + 1f * num3) * value;
				Vector4 vector = _slideVecListList[0][0];
				BaseSpriteRender.color = new Color(1f, 1f, 1f, a);
				_baseStarNote.transform.localScale = new Vector3(num4, num4, 1f);
				_baseStarNote.transform.transform.localRotation = Quaternion.Euler(0f, 0f, vector.w + 90f);
			}
			else
			{
				if (!(StarLaunchMsec < currentMsec))
				{
					return;
				}
				float num5 = currentMsec - StarLaunchMsec;
				float num6 = StarArriveMsec - StarLaunchMsec;
				float num7 = num5 / num6;
				if (num7 >= 0f && num7 <= 1f)
				{
					float num8 = 0f;
					foreach (List<Vector4> slideVecList in _slideVecListList)
					{
						num8 += slideVecList[slideVecList.Count - 1].z * num7;
					}
					float t = 0f;
					Vector4 a2 = _slideVecListList[0][0];
					Vector4 b = _slideVecListList[0][0];
					float num9 = num8;
					bool flag = false;
					foreach (List<Vector4> slideVecList2 in _slideVecListList)
					{
						for (int i = 0; i < slideVecList2.Count - 1; i++)
						{
							if (slideVecList2[i].z <= num9 && num9 <= slideVecList2[i + 1].z)
							{
								float num10 = slideVecList2[i + 1].z - slideVecList2[i].z;
								float num11 = num9 - slideVecList2[i].z;
								a2 = slideVecList2[i];
								b = slideVecList2[i + 1];
								t = num11 / num10;
								flag = true;
								break;
							}
						}
						if (flag)
						{
							break;
						}
						num9 -= slideVecList2[slideVecList2.Count - 1].z;
					}
					Vector4 vector2 = Vector4.LerpUnclamped(a2, b, t);
					float num12 = Mathf.LerpAngle(a2.w, b.w, t);
					BaseSpriteRender.color = new Color(1f, 1f, 1f, 1f);
					_baseStarNote.transform.localScale = new Vector3(1.5f * value, 1.5f * value, 1f);
					_baseStarNote.transform.localPosition = new Vector3(vector2.x, vector2.y, GetStarZPosition());
					_baseStarNote.transform.transform.localRotation = Quaternion.Euler(0f, 0f, num12 + 90f);
				}
				else if (num7 > 1f)
				{
					Vector4 vector3 = _slideVecListList[_slideVecListList.Count - 1][_slideVecListList[_slideVecListList.Count - 1].Count - 1];
					BaseSpriteRender.color = new Color(1f, 1f, 1f, 1f);
					_baseStarNote.transform.localScale = new Vector3(1.5f * value, 1.5f * value, 1f);
					_baseStarNote.transform.localPosition = new Vector3(vector3.x, vector3.y, GetStarZPosition());
					_baseStarNote.transform.transform.localRotation = Quaternion.Euler(0f, 0f, vector3.w + 90f);
				}
			}
		}

		protected virtual void NoteCheck()
		{
			float currentMsec = NotesManager.GetCurrentMsec();
			if (IsNoteCheckTimeStartIgnoreJudgeWait() && _hitIndex < _hitAreaList.Count)
			{
				if (!GameManager.IsAutoPlay())
				{
					bool flag = false;
					bool flag2 = false;
					do
					{
						flag = CheckSlideTouch(_hitIndex, _hitIn);
						if (!flag && NextCheck())
						{
							int num = _hitIndex + 1;
							if (num < _hitAreaList.Count)
							{
								flag = CheckSlideTouch(num, In: false);
							}
						}
						if (flag)
						{
							double deleteArrowDistance = GetDeleteArrowDistance();
							int num2 = (int)((double)(_dispLaneNum + 1) * deleteArrowDistance);
							for (int i = 0; i < GetSlideArrowNum() && num2 > i; i++)
							{
								if (!BreakFlag)
								{
									_spriteRenders[i].color = GetUnVisibleColor();
								}
								else
								{
									_breakSpriteRenders[i].SpriteRender.color = GetUnVisibleColor();
								}
							}
							if (!PlaySlideSe)
							{
								PlaySlideSe = true;
								ReserveSlideTouchSe();
							}
						}
						else if (!flag2)
						{
							flag2 = true;
						}
						if (_hitIndex >= _hitAreaList.Count)
						{
							flag = false;
						}
					}
					while (flag);
				}
				else if (GameManager.AutoJudge() != NoteJudge.ETiming.TooLate)
				{
					float num3 = currentMsec - StarLaunchMsec;
					float num4 = StarArriveMsec - StarLaunchMsec - lastWaitTime;
					float num5 = num3 / num4;
					_hitIndex = (int)((float)_hitAreaList.Count * num5);
					if (_hitIndex >= _hitAreaList.Count)
					{
						_hitIndex = _hitAreaList.Count - 1;
					}
					if (_hitIndex < 0)
					{
						_hitIndex = 0;
					}
					double deleteArrowDistance2 = GetDeleteArrowDistance();
					int num6 = (int)((double)_dispLaneNum * deleteArrowDistance2);
					for (int j = 0; j < GetSlideArrowNum() && num6 > j; j++)
					{
						if (!BreakFlag)
						{
							_spriteRenders[j].color = GetUnVisibleColor();
						}
						else
						{
							_breakSpriteRenders[j].SpriteRender.color = GetUnVisibleColor();
						}
						if (!PlaySlideSe)
						{
							PlaySlideSe = true;
							ReserveSlideTouchSe();
						}
					}
					if (num5 >= 1f)
					{
						_hitIndex = _hitAreaList.Count;
					}
				}
			}
			if (_hitIndex >= _hitAreaList.Count)
			{
				Judge();
			}
			if (GetJudgeResult() == NoteJudge.ETiming.End && !JudgeToolate())
			{
				return;
			}
			if (lastWaitTime <= 0f || GetJudgeResult() == NoteJudge.ETiming.TooLate)
			{
				if (GetJudgeResult() == NoteJudge.ETiming.TooLate && _hitIndex >= _hitAreaList.Count - 1)
				{
					JudgeResult = NoteJudge.ETiming.LateGood;
				}
				PlayJudgeSe();
				EndFlag = true;
				_baseStarNote.SetActive(value: false);
				for (int num7 = GetActiveArrowNum() - 1; num7 >= 0; num7--)
				{
					if (!BreakFlag)
					{
						_arrowList[num7].SetActive(value: false);
						_arrowList[num7].transform.SetParent(ParentTransform, worldPositionStays: false);
						_arrowList.RemoveAt(num7);
					}
					else
					{
						_breakArrowList[num7].SetActive(value: false);
						_breakArrowList[num7].transform.SetParent(ParentTransform, worldPositionStays: false);
						_breakArrowList.RemoveAt(num7);
					}
				}
				JudgeObj.Initialize(JudgeResult, JudgeTimingDiffMsec, NotesType.isBreak() || NotesType.isExBreak());
				DispJudge = true;
				base.gameObject.SetActive(value: false);
				base.transform.SetParent(ParentTransform, worldPositionStays: false);
				SetPlayResult();
			}
			lastWaitTime -= GameManager.GetGameMSecAdd();
		}

		protected virtual double GetDeleteArrowDistance()
		{
			double num = 0.0;
			double num2 = 0.0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			for (int i = 0; i < _subHitAreaList.Count; i++)
			{
				int num6 = (_hitIn ? _hitIndex : (_hitIndex - 1));
				if (i <= num6)
				{
					if (_subHitAreaList[i] != null)
					{
						num3++;
						num4 = i;
					}
				}
				else if (_subHitAreaList[i] != null)
				{
					num5 = i;
					break;
				}
			}
			if (num5 == 0)
			{
				num5 = _hitAreaList.Count - 1;
			}
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			for (int j = 0; j < _slideVecListList.Count; j++)
			{
				if (j < num3)
				{
					num7 += _slideVecListList[j].Count;
				}
				else if (j == num3)
				{
					num8 += _slideVecListList[j].Count;
				}
				num9 += _slideVecListList[j].Count;
			}
			float num10 = ((num9 != 0) ? ((float)num7 / (float)num9) : 0f);
			float num11 = ((num9 != 0) ? ((float)num8 / (float)num9) : 0f);
			for (int k = num4; k <= num5; k++)
			{
				double pushDistance = _hitAreaList[k].PushDistance;
				double releaseDistance = _hitAreaList[k].ReleaseDistance;
				if (k == num4 && _subHitAreaList[k] != null)
				{
					pushDistance = _subHitAreaList[k].PushDistance;
					releaseDistance = _subHitAreaList[k].ReleaseDistance;
				}
				if (_hitIndex > k)
				{
					int num12 = _hitIndex - 1;
					num += pushDistance;
					if (_hitIn || num12 > k)
					{
						num += releaseDistance;
					}
				}
				num2 += pushDistance;
				num2 += releaseDistance;
			}
			if (num2 == 0.0)
			{
				return 0.0;
			}
			return (double)num10 + (double)num11 * (num / num2);
		}

		protected virtual double totalDistance()
		{
			double num = 0.0;
			for (int i = 0; i < _hitAreaList.Count; i++)
			{
				num += _hitAreaList[i].PushDistance;
				num += _hitAreaList[i].ReleaseDistance;
			}
			return num;
		}

		protected bool CheckSlideTouch(int index, bool In)
		{
			bool result = false;
			if (!In)
			{
				int num = 0;
				foreach (InputManager.TouchPanelArea hitPoint in _hitAreaList[index].HitPoints)
				{
					if (InputManager.ConvertTouchPanelRotatePush(MonitorIndex, hitPoint, ButtonId))
					{
						_hitIndex = index;
						_hitSubIndex = num;
						result = true;
						_hitIn = true;
						if (index == _hitAreaList.Count - 1)
						{
							_hitIndex = index + 1;
						}
						break;
					}
					num++;
				}
			}
			else if (!InputManager.ConvertTouchPanelRotatePush(MonitorIndex, _hitAreaList[index].HitPoints[_hitSubIndex], ButtonId))
			{
				_hitIndex = index + 1;
				_hitSubIndex = 0;
				result = true;
				_hitIn = false;
			}
			return result;
		}

		protected virtual void SetPlayResult()
		{
			NoteScore.EScoreType kind = (NotesType.isBreak() ? NoteScore.EScoreType.Break : NoteScore.EScoreType.Slide);
			Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).SetResult(NoteIndex, kind, GetJudgeResult());
		}

		public virtual void SetForcePlayResult(int monitorId, NoteData note, NoteJudge.ETiming timing)
		{
			NoteScore.EScoreType kind = (note.type.isBreak() ? NoteScore.EScoreType.Break : NoteScore.EScoreType.Slide);
			Singleton<GamePlayManager>.Instance.GetGameScore(monitorId).SetResult(note.indexNote, kind, timing);
		}

		protected bool Judge()
		{
			if (IsNoteCheckTimeStart(Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.GetJudgeTimingFrame()))
			{
				JudgeTimingDiffMsec = NotesManager.GetCurrentMsec() - TailMsec + lastWaitTime;
				JudgeResult = (GameManager.IsAutoPlay() ? GameManager.AutoJudge() : NoteJudge.GetSlideJudgeTiming(ref JudgeTimingDiffMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.GetJudgeTimingFrame(), JudgeType, lastWaitTimeForJudge));
				if (JudgeResult != NoteJudge.ETiming.End)
				{
					if (JudgeResult == NoteJudge.ETiming.TooFast)
					{
						JudgeResult = NoteJudge.ETiming.FastGood;
					}
					return true;
				}
				return false;
			}
			return false;
		}

		protected bool JudgeToolate()
		{
			if (GetJudgeResult() == NoteJudge.ETiming.TooLate)
			{
				return true;
			}
			if (GetJudgeResult() != NoteJudge.ETiming.End)
			{
				return false;
			}
			float _fMsec = NotesManager.GetCurrentMsec() - TailMsec;
			if (NoteJudge.GetSlideJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(MonitorId).UserOption.GetJudgeTimingFrame(), JudgeType, lastWaitTime) == NoteJudge.ETiming.TooLate)
			{
				JudgeResult = NoteJudge.ETiming.TooLate;
				JudgeTimingDiffMsec = _fMsec;
			}
			return GetJudgeResult() == NoteJudge.ETiming.TooLate;
		}

		protected virtual void UpdateBreakEffect()
		{
			foreach (BreakSlide breakSpriteRender in _breakSpriteRenders)
			{
				breakSpriteRender.UpdateBreakEffect();
			}
			BreakSpriteRender.ExecuteSlideBreakEffect();
		}

		protected void PlayJudgeSe()
		{
			ReserveSlideSe();
			ShotJudgeSound = true;
		}

		private bool NextCheck()
		{
			bool flag = false;
			if (IsExtraSlideForNextCheck())
			{
				return IsExtraSlideCheck();
			}
			return IsUnderThreePointSlideCheck();
		}

		private bool IsUnderThreePointSlideCheck()
		{
			bool result = false;
			if (_hitAreaList.Count > 3)
			{
				result = true;
			}
			else if (_hitAreaList.Count <= 3 && _hitAreaList.Count - 1 != _hitIndex + 1)
			{
				result = true;
			}
			else if (_hitAreaList.Count <= 3 && _hitAreaList.Count - 1 == _hitIndex + 1 && _hitIn)
			{
				result = true;
			}
			return result;
		}

		private bool IsExtraSlideForNextCheck()
		{
			bool flag = false;
			SlideType slideType = SlideType;
			if ((uint)(slideType - 11) <= 1u)
			{
				return true;
			}
			return false;
		}

		private bool IsExtraSlideCheck()
		{
			bool flag = false;
			int slideTypeLength = Singleton<SlideManager>.Instance.GetSlideTypeLength(SlideType, ButtonId, EndButtonId);
			SlideType slideType = SlideType;
			if ((uint)(slideType - 11) <= 1u)
			{
				switch (slideTypeLength)
				{
				case 1:
				case 2:
				case 3:
					return ExtraHitAreaCheck(1);
				case 4:
					if (!ExtraHitAreaCheck(1) || !ExtraHitAreaCheck(3))
					{
						return false;
					}
					return true;
				default:
					return true;
				}
			}
			return true;
		}

		private bool ExtraHitAreaCheck(int hitCount)
		{
			if (_hitIndex == hitCount)
			{
				return _hitIn;
			}
			return true;
		}

		private int GetSlideArrowNum()
		{
			return GetSlideArrowNum(NoteData);
		}

		public virtual int GetSlideArrowNum(NoteData note)
		{
			int num = 0;
			List<Vector4> slidePath = Singleton<SlideManager>.Instance.GetSlidePath(note.slideData.type, note.startButtonPos, note.slideData.targetNote, ButtonId);
			List<NoteData> list = note.child;
			if (slidePath != null)
			{
				num = ((list != null && list.Count != 0) ? (num + (slidePath.Count - 2)) : ((!(slidePath[slidePath.Count - 2].z + 23.556f < slidePath[slidePath.Count - 1].z)) ? (num + (slidePath.Count - 3)) : (num + (slidePath.Count - 2))));
			}
			while (list != null)
			{
				List<NoteData> list2 = list;
				list = null;
				foreach (NoteData item in list2)
				{
					if (item.type.getEnum() == NotesTypeID.Def.ConnectSlide)
					{
						List<Vector4> slidePath2 = Singleton<SlideManager>.Instance.GetSlidePath(item.slideData.type, item.startButtonPos, item.slideData.targetNote, ButtonId);
						if (item.child != null)
						{
							list = item.child;
						}
						if (slidePath2 != null)
						{
							num = ((list != null && list.Count != 0) ? (num + (slidePath2.Count - 2)) : ((!(slidePath2[slidePath2.Count - 2].z + 23.556f < slidePath2[slidePath2.Count - 1].z)) ? (num + (slidePath2.Count - 3)) : (num + (slidePath2.Count - 2))));
						}
					}
				}
			}
			return num;
		}

		private Vector4 GetArrowData(int index)
		{
			int num = index;
			int count = _slideVecListList.Count;
			int num2 = 0;
			foreach (List<Vector4> slideVecList in _slideVecListList)
			{
				num2++;
				if (num2 != count)
				{
					if (num < slideVecList.Count - 2)
					{
						return slideVecList[num + 1];
					}
					num -= slideVecList.Count - 2;
				}
				else if (slideVecList[slideVecList.Count - 2].z + 23.556f < slideVecList[slideVecList.Count - 1].z)
				{
					if (num <= slideVecList.Count - 2)
					{
						return slideVecList[num + 1];
					}
				}
				else if (num <= slideVecList.Count - 3)
				{
					return slideVecList[num + 1];
				}
			}
			return _slideVecListList[0][0];
		}

		public void ResetArrowObject()
		{
			for (int num = _arrowList.Count - 1; num >= 0; num--)
			{
				_arrowList[num].SetActive(value: false);
				_arrowList[num].transform.SetParent(ParentTransform, worldPositionStays: false);
				_arrowList.RemoveAt(num);
			}
			for (int num2 = _breakArrowList.Count - 1; num2 >= 0; num2--)
			{
				_breakArrowList[num2].SetActive(value: false);
				_breakArrowList[num2].transform.SetParent(ParentTransform, worldPositionStays: false);
				_breakArrowList.RemoveAt(num2);
			}
			_spriteRenders.Clear();
			_breakSpriteRenders.Clear();
		}

		public void SetArrowObject(GameObject arrowobj)
		{
			arrowobj.transform.SetParent(base.transform);
			arrowobj.gameObject.SetActive(value: true);
			_arrowList.Add(arrowobj);
			_spriteRenders.Add(arrowobj.GetComponent<SpriteRenderer>());
		}

		public void SetBreakArrowObject(GameObject breakArrowobj)
		{
			breakArrowobj.transform.SetParent(base.transform);
			breakArrowobj.gameObject.SetActive(value: true);
			_breakArrowList.Add(breakArrowobj);
			_breakSpriteRenders.Add(breakArrowobj.GetComponent<BreakSlide>());
		}

		private int GetActiveArrowNum()
		{
			if (!BreakFlag)
			{
				return _arrowList.Count;
			}
			return _breakArrowList.Count;
		}

		private Color GetUnVisibleColor()
		{
			return new Color(1f, 1f, 1f, 0f);
		}

		private Color GetVisibleColor()
		{
			return new Color(1f, 1f, 1f, 1f);
		}
	}
}
