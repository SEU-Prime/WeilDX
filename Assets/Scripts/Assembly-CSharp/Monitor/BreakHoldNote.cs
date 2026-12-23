using DB;
using MAI2.Util;
using Manager;
using Monitor.Game;
using Process;
using UnityEngine;

namespace Monitor
{
	public class BreakHoldNote : NoteBase
	{
		[SerializeField]
		protected GameObject EndPointObj;

		protected SpriteRenderer EndPointSprite;

		[SerializeField]
		protected SpriteRenderer EffectSprite;

		[SerializeField]
		protected SpriteRenderer BreakEffectSprite;

		protected NoteJudge.ETiming JudgeHeadResult;

		private const int PushOldFrameNum = 4;

		private readonly bool[] PushList = new bool[4];

		protected const float DefaultHeight = 140f;

		protected double HoldReleaseTime;

		protected double HoldReleaseCorrectTime;

		protected bool TrigetOn;

		protected bool BodyOn;

		protected bool HeadJudged;

		protected bool EachOn;

		protected bool LastHoldState;

		protected bool AllJudged;

		protected bool HoldBodyOnFlg;

		public NoteJudge.ETiming GetJudgeHeadResult()
		{
			return JudgeHeadResult;
		}

		protected override void SetEach(bool eachFlag)
		{
			EachOn = eachFlag;
			SpriteRender.sprite = GameNoteImageContainer.BreakHold[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.HoldDesign];
			EffectSprite.sprite = GameNoteImageContainer.BreakHoldOn[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.HoldDesign];
			BreakEffectSprite.sprite = GameNoteImageContainer.BreakHoldEff[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.HoldDesign];
			EndPointSprite.sprite = GameNoteImageContainer.BreakHoldEnd;
			if (GuideObj != null)
			{
				GuideObj.SetColor(NoteGuide.Color.Break);
			}
			SpriteRenderEx.color = CommonScriptable.GetNotesEffectSetting().BreakColor;
			SpriteRender.size = new Vector2(SpriteRender.size.x, 140f);
		}

		protected override void SetBeat(NoteData.BeatType beatType)
		{
			switch (beatType)
			{
			case NoteData.BeatType.BeatType04:
				SpriteRenderDebug.color = CommonScriptable.GetNotesEffectSetting().Beat04Color;
				break;
			case NoteData.BeatType.BeatType08:
				SpriteRenderDebug.color = CommonScriptable.GetNotesEffectSetting().Beat08Color;
				break;
			case NoteData.BeatType.BeatType16:
				SpriteRenderDebug.color = CommonScriptable.GetNotesEffectSetting().Beat16Color;
				break;
			case NoteData.BeatType.BeatType24:
				SpriteRenderDebug.color = CommonScriptable.GetNotesEffectSetting().Beat24Color;
				break;
			case NoteData.BeatType.BeatTypeOther:
				SpriteRenderDebug.color = CommonScriptable.GetNotesEffectSetting().BeatOtherColor;
				break;
			}
		}

		protected void HoldOn(bool on)
		{
			SpriteRender.sprite = (on ? GameNoteImageContainer.BreakHoldOn[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.HoldDesign] : GameNoteImageContainer.BreakHoldOff[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.HoldDesign]);
			HoldBodyOnFlg = on;
		}

		protected override void Awake()
		{
			base.Awake();
			GuideStop = true;
			EndPointSprite = EndPointObj.GetComponent<SpriteRenderer>();
			SpriteRenderEx = ExObj.GetComponent<SpriteRenderer>();
			if (DebugObj != null)
			{
				SpriteRenderDebug = DebugObj.GetComponent<SpriteRenderer>();
			}
		}

		public override void Initialize(NoteData note)
		{
			base.Initialize(note);
			EndPointObj.SetActive(value: false);
			EndPointObj.transform.localPosition = new Vector3(0f, StartPos, GetBaseZPosition());
			EndPointSprite.sortingOrder = -(NoteIndex * 10);
			EffectSprite.sortingOrder = -(NoteIndex * 10) + 1;
			BreakEffectSprite.sortingOrder = -(NoteIndex * 10) + 2;
			JudgeHeadResult = NoteJudge.ETiming.End;
			HoldReleaseTime = 0.0;
			HoldReleaseCorrectTime = 0.0;
			TrigetOn = false;
			BodyOn = false;
			HeadJudged = false;
			LastHoldState = true;
			AllJudged = false;
			SpriteRender.size = new Vector2(SpriteRender.size.x, 140f);
			SpriteRenderEx.sprite = GameNoteImageContainer.ExBreakHold[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.HoldDesign];
			ExObj.SetActive(base.ExNote);
			JudgeType = (base.ExNote ? NoteJudge.EJudgeType.ExTap : NoteJudge.EJudgeType.Break);
			HoldBodyOnFlg = false;
			for (int i = 0; i < 4; i++)
			{
				PushList[i] = false;
			}
		}

		private void Start()
		{
			NoteKind = NotesTypeID.Def.BreakHold;
		}

		public override void Execute()
		{
			if (!EndFlag)
			{
				float num = GetNoteYPosition();
				if (num >= EndPos)
				{
					num = EndPos;
				}
				if (GetNoteStatus() == NoteStatus.Scale)
				{
					SpriteRender.size = new Vector2(SpriteRender.size.x, 140f);
					NoteObj.transform.localPosition = new Vector3(0f, num, GetBaseZPosition());
					EndPointObj.transform.localPosition = new Vector3(0f, num, GetBaseZPosition());
				}
				else
				{
					float num2 = TailMsec - GetMaiBugAdjustMSec();
					if (num2 - DefaultMsec <= NotesManager.GetCurrentMsec())
					{
						if (!EndPointObj.activeSelf)
						{
							EndPointObj.SetActive(value: true);
						}
						if (TailMsec > NotesManager.GetCurrentMsec())
						{
							if (num2 < NotesManager.GetCurrentMsec())
							{
								num2 = NotesManager.GetCurrentMsec();
							}
							float num3 = num2 - NotesManager.GetCurrentMsec();
							float num4 = 1f * (1f - num3 / DefaultMsec);
							float num5 = (EndPos - StartPos) * num4;
							float num6 = num - StartPos - num5;
							SpriteRender.size = new Vector2(SpriteRender.size.x, num6 + 140f);
							NoteObj.transform.localPosition = ((AppearMsec > NotesManager.GetCurrentMsec()) ? new Vector3(0f, num - num6 / 2f, GetBaseZPosition()) : new Vector3(0f, EndPos - num6 / 2f, GetBaseZPosition()));
							NoteObj.transform.localPosition = new Vector3(0f, num - num6 / 2f, GetBaseZPosition());
							EndPointObj.transform.localPosition = new Vector3(0f, num - num6, GetBaseZPosition());
						}
						else
						{
							NoteObj.transform.localPosition = new Vector3(0f, EndPos, GetBaseZPosition());
							SpriteRender.size = new Vector2(SpriteRender.size.x, 140f);
						}
					}
					else
					{
						float num6 = num - StartPos;
						SpriteRender.size = new Vector2(SpriteRender.size.x, num6 + 140f);
						NoteObj.transform.localPosition = new Vector3(0f, num - num6 / 2f, GetBaseZPosition());
						EndPointObj.transform.localPosition = new Vector3(0f, num - num6, GetBaseZPosition());
					}
				}
				SpriteRenderEx.size = SpriteRender.size;
				EffectSprite.size = SpriteRender.size;
				BreakEffectSprite.size = SpriteRender.size;
			}
			NoteCheck();
		}

		protected override void NoteCheck()
		{
			float currentMsec = NotesManager.GetCurrentMsec();
			if (IsNoteCheckTimeStart(Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.GetJudgeTimingFrame()))
			{
				SetAutoPlayJudge();
				if ((!GameManager.IsAutoPlay() && InputManager.InGameButtonDown(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId)) || InputManager.InGameTouchPanelAreaDown(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId))
				{
					TrigetOn = true;
					if (IsJudgeNote() && GetJudgeHeadResult() == NoteJudge.ETiming.End && !InputManager.IsUsedThisFrame(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId))
					{
						JudgeHoldHead();
						JudgeEffectObject.InitializeHold(GetJudgeHeadResult());
						HeadJudged = true;
						BodyOn = true;
					}
				}
				if (JudgeToolate() && !HeadJudged)
				{
					HeadJudged = true;
				}
				if (GameManager.IsAutoPlay() && GetJudgeHeadResult() != NoteJudge.ETiming.End && !HeadJudged)
				{
					HeadJudged = true;
					TrigetOn = true;
					BodyOn = true;
					JudgeEffectObject.InitializeHold(GetJudgeHeadResult());
				}
			}
			for (int num = 3; num > 0; num--)
			{
				PushList[num] = PushList[num - 1];
			}
			bool flag = false;
			if ((!GameManager.IsAutoPlay() && InputManager.GetButtonPush(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId)) || InputManager.GetTouchPanelAreaPush(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId))
			{
				flag = true;
			}
			if (GameManager.IsAutoPlay() && GetJudgeHeadResult() != NoteJudge.ETiming.TooLate)
			{
				flag = true;
			}
			else if (GameManager.IsAutoPlay() && GetJudgeHeadResult() == NoteJudge.ETiming.TooLate)
			{
				flag = false;
			}
			PushList[0] = flag;
			if (IsNoteCheckTimeHoldHeadIgnoreJudgeWait() && IsNoteCheckTimeHoldTailIgnoreJudgeWait())
			{
				bool flag2 = false;
				if (HeadJudged)
				{
					if (flag)
					{
						flag2 = true;
						HoldReleaseCorrectTime = 0.0;
					}
					else
					{
						bool flag3 = false;
						for (int i = 1; i < 3; i++)
						{
							if (PushList[i])
							{
								flag3 = true;
							}
						}
						if (flag3)
						{
							HoldReleaseCorrectTime += GameManager.GetGameMSecAddD();
							flag2 = true;
						}
					}
				}
				if (!flag2)
				{
					HoldReleaseTime += GameManager.GetGameMSecAddD();
					if (PushList[3])
					{
						HoldReleaseTime += HoldReleaseCorrectTime;
					}
					HoldReleaseCorrectTime = 0.0;
				}
				if (flag2 && !LastHoldState)
				{
					JudgeEffectObject.InitializeHold(GetJudgeHeadResult());
				}
				else if (!flag2 && LastHoldState)
				{
					JudgeEffectObject.StopHoldPlay();
				}
				LastHoldState = flag2;
				if (flag2)
				{
					BodyOn = true;
				}
				HoldOn(LastHoldState);
			}
			if (currentMsec >= TailMsec && HeadJudged)
			{
				EndNote();
				return;
			}
			float num2 = StartMsec + DefaultMsec - GetMaiBugAdjustMSec();
			float num3 = ((num2 <= NotesManager.GetCurrentMsec()) ? 1f : (1f - (num2 - NotesManager.GetCurrentMsec()) / DefaultMsec));
			if ((double)num3 < 0.0)
			{
				num3 = 0f;
			}
			NoteObj.transform.localScale = new Vector3(num3 * Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.NoteSize.GetValue(), num3, 0f);
			EndPointObj.transform.localScale = new Vector3(num3, num3, 1f);
		}

		protected override void NoteCheck_old()
		{
			float currentMsec = NotesManager.GetCurrentMsec();
			if (IsNoteCheckTimeStart(Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.GetJudgeTimingFrame()))
			{
				SetAutoPlayJudge();
				if ((!GameManager.IsAutoPlay() && InputManager.InGameButtonDown(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId)) || InputManager.InGameTouchPanelAreaDown(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId))
				{
					TrigetOn = true;
					if (IsJudgeNote() && GetJudgeHeadResult() == NoteJudge.ETiming.End && !InputManager.IsUsedThisFrame(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId))
					{
						JudgeHoldHead();
						JudgeEffectObject.InitializeHold(GetJudgeHeadResult());
						HeadJudged = true;
						BodyOn = true;
					}
				}
				if (JudgeToolate() && !HeadJudged)
				{
					HeadJudged = true;
				}
				if (GameManager.IsAutoPlay() && GetJudgeHeadResult() != NoteJudge.ETiming.End && !HeadJudged)
				{
					HeadJudged = true;
					TrigetOn = true;
					BodyOn = true;
					JudgeEffectObject.InitializeHold(GetJudgeHeadResult());
				}
			}
			if (IsNoteCheckTimeHoldHeadIgnoreJudgeWait() && IsNoteCheckTimeHoldTailIgnoreJudgeWait())
			{
				bool flag = false;
				if (HeadJudged && ((!GameManager.IsAutoPlay() && InputManager.GetButtonPush(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId)) || InputManager.GetTouchPanelAreaPush(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId)))
				{
					flag = true;
				}
				if (GameManager.IsAutoPlay() && GetJudgeHeadResult() != NoteJudge.ETiming.TooLate)
				{
					flag = true;
				}
				else if (GameManager.IsAutoPlay() && GetJudgeHeadResult() == NoteJudge.ETiming.TooLate)
				{
					flag = false;
				}
				if (!flag)
				{
					HoldReleaseTime += GameManager.GetGameMSecAddD();
				}
				if (flag && !LastHoldState)
				{
					JudgeEffectObject.InitializeHold(GetJudgeHeadResult());
				}
				else if (!flag && LastHoldState)
				{
					JudgeEffectObject.StopHoldPlay();
				}
				LastHoldState = flag;
				if (flag)
				{
					BodyOn = true;
				}
				HoldOn(LastHoldState);
			}
			if (currentMsec >= TailMsec && HeadJudged)
			{
				EndNote();
				return;
			}
			float num = StartMsec + DefaultMsec;
			float num2 = ((num <= NotesManager.GetCurrentMsec()) ? 1f : (1f - (num - NotesManager.GetCurrentMsec()) / DefaultMsec));
			if ((double)num2 < 0.0)
			{
				num2 = 0f;
			}
			NoteObj.transform.localScale = new Vector3(num2 * Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.NoteSize.GetValue(), num2, 0f);
			EndPointObj.transform.localScale = new Vector3(num2, num2, 1f);
		}

		protected override void SetPlayResult()
		{
			Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).SetResult(NoteIndex, NoteScore.EScoreType.Break, GetJudgeResult());
		}

		public override void SetForcePlayResult(int monitorId, NoteData note, NoteJudge.ETiming timing)
		{
			Singleton<GamePlayManager>.Instance.GetGameScore(monitorId).SetResult(note.indexNote, NoteScore.EScoreType.Break, timing);
		}

		protected override void SetAutoPlayJudge()
		{
			if (NotesManager.GetCurrentMsec() > AppearMsec - 4.1666665f && GameManager.IsAutoPlay() && !HeadJudged)
			{
				JudgeHeadResult = GameManager.AutoJudge();
				PlayJudgeHeadSe();
			}
		}

		protected override bool JudgeToolate()
		{
			if (GetJudgeHeadResult() == NoteJudge.ETiming.TooLate)
			{
				return true;
			}
			if (GetJudgeHeadResult() != NoteJudge.ETiming.End)
			{
				return false;
			}
			float _fMsec = NotesManager.GetCurrentMsec() - AppearMsec;
			if (NoteJudge.GetJudgeTiming(ref _fMsec, Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.GetJudgeTimingFrame(), JudgeType) == NoteJudge.ETiming.TooLate)
			{
				JudgeHeadResult = NoteJudge.ETiming.TooLate;
				JudgeTimingDiffMsec = _fMsec;
			}
			return GetJudgeHeadResult() == NoteJudge.ETiming.TooLate;
		}

		protected bool JudgeHoldHead()
		{
			if (IsNoteCheckTimeStart(Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.GetJudgeTimingFrame()))
			{
				JudgeTimingDiffMsec = NotesManager.GetCurrentMsec() - AppearMsec;
				JudgeHeadResult = NoteJudge.GetJudgeTiming(ref JudgeTimingDiffMsec, Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.GetJudgeTimingFrame(), JudgeType);
				if (GetJudgeHeadResult() != NoteJudge.ETiming.End)
				{
					PlayJudgeHeadSe();
					if (GetJudgeResult() != NoteJudge.ETiming.TooLate)
					{
						InputManager.SetUsedThisFrame(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId);
					}
					return true;
				}
				return false;
			}
			return false;
		}

		protected void JudgeTotalResult()
		{
			if (GameManager.IsAutoPlay())
			{
				JudgeResult = GameManager.AutoJudge();
			}
			else
			{
				JudgeResult = NoteJudge.JudgeHoldTotal(TailMsec - AppearMsec, (float)HoldReleaseTime, JudgeHeadResult, BodyOn, isTouchHold: false);
			}
		}

		protected void PlayJudgeHeadSe()
		{
			if (base.ExNote)
			{
				ReserveExJudgeSe(NoteJudge.ConvertJudge(GetJudgeHeadResult()));
			}
			else
			{
				ReserveBreakJudgeSe(NoteJudge.ConvertJudge(GetJudgeHeadResult()));
			}
		}

		protected override void EndNote()
		{
			EndFlag = true;
			JudgeTotalResult();
			JudgeEffectObject.FinishHold(GetJudgeResult());
			JudgeGradeObject.InitializeBreak(GetJudgeResult(), 0f, NoteJudge.EJudgeType.Break);
			JudgeEffectObject.InitializeBreak(GetJudgeResult());
			PlayJudgeSe();
			SetPlayResult();
			base.gameObject.SetActive(value: false);
			base.transform.SetParent(base.ParentTransform, worldPositionStays: false);
			if (NeedGuide)
			{
				GuideObj.ReturnToBase();
			}
		}

		protected override void PlayJudgeSe()
		{
			if (!ShotJudgeSound)
			{
				ReserveTapJudgeSe(NoteJudge.ConvertJudge(GetJudgeResult()));
			}
			ShotJudgeSound = true;
		}

		protected override void ReserveTapJudgeSe(NoteJudge.JudgeBox judge)
		{
			Singleton<GameSingleCueCtrl>.Instance.ReserveTapJudgeSe(MonitorIndex, judge);
		}

		protected void ReserveBreakJudgeSe(NoteJudge.JudgeBox judge)
		{
			Singleton<GameSingleCueCtrl>.Instance.ReserveBreakJudgeSe(MonitorIndex, judge);
		}

		protected override void ReserveExJudgeSe(NoteJudge.JudgeBox judge)
		{
			Singleton<GameSingleCueCtrl>.Instance.ReserveBreakJudgeSe(MonitorIndex, judge);
		}

		protected override float GetNoteYPosition()
		{
			if (HoldBodyOnFlg)
			{
				EffectSprite.color = new Color(1f, 1f, 1f, Mathf.Sin(GameManager.GetGameFrame() * 0.4f) * 0.25f + 0.25f);
			}
			else
			{
				EffectSprite.color = new Color(1f, 1f, 1f, 0f);
			}
			if (IsNoteCheckTimeHoldHeadIgnoreJudgeWait())
			{
				BreakEffectSprite.color = new Color(1f, 1f, 1f, 0f);
			}
			else
			{
				BreakEffectSprite.color = new Color(1f, 1f, 1f, Mathf.Sin(GameManager.GetGameFrame() * 0.19999501f) * 0.5f);
			}
			return base.GetNoteYPosition();
		}
	}
}
