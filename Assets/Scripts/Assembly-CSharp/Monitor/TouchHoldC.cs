using MAI2.Util;
using Manager;
using Monitor.Game;
using Process;
using UnityEngine;

namespace Monitor
{
	public class TouchHoldC : TouchNoteC
	{
		[SerializeField]
		protected SpriteRenderer HoldGaugeObject;

		protected double HoldReleaseTime;

		protected double HoldReleaseCorrectTime;

		protected NoteJudge.ETiming JudgeHeadResult;

		private const int PushOldFrameNum = 4;

		private readonly bool[] PushList = new bool[4];

		protected Material GaugeMaterial;

		protected bool TriggerOn;

		protected bool BodyOn;

		protected bool HeadJudged;

		protected bool IsChainTouchHold;

		protected int indexTouchGroup;

		protected TouchChainList chainList;

		protected const string ShaderAmountStr = "_Amount";

		protected bool LastHoldState;

		protected bool AllJudged;

		public bool GetHeadJudged => HeadJudged;

		public bool GetTriggerOn => TriggerOn;

		public NoteJudge.ETiming GetJudgeHeadResult()
		{
			return JudgeHeadResult;
		}

		protected override bool IsNoteCheckTimeHoldHeadIgnoreJudgeWait()
		{
			return NotesManager.GetCurrentMsec() >= AppearMsec + NoteJudge.JudgeTouchHoldHeadFrame;
		}

		protected override bool IsNoteCheckTimeHoldTailIgnoreJudgeWait()
		{
			return NotesManager.GetCurrentMsec() <= TailMsec - NoteJudge.JudgeTouchHoldTailFrame;
		}

		protected override bool IsJudgeNote()
		{
			return base.transform.parent.childCount - 3 == base.transform.GetSiblingIndex();
		}

		protected override float GetBaseZPosition()
		{
			return -8f + (float)NoteIndex * 0.0001f;
		}

		protected override void SetEach(bool eachFlag)
		{
			if (eachFlag)
			{
				SpriteRender.sprite = GameNoteImageContainer.EachTouchPoint;
			}
			else
			{
				SpriteRender.sprite = GameNoteImageContainer.NormalTouchPoint;
			}
			EachFlag = eachFlag;
		}

		protected void HoldOn(bool on)
		{
			HoldGaugeObject.sprite = (on ? GameNoteImageContainer.TouchHoldGuide : GameNoteImageContainer.TouchHoldGuideOff);
		}

		protected override void Awake()
		{
			base.Awake();
			GaugeMaterial = HoldGaugeObject.GetComponent<SpriteRenderer>().material;
		}

		public override void Initialize(NoteData note)
		{
			base.Initialize(note);
			indexTouchGroup = note.indexTouchGroup;
			NotesReader reader = NoteMng.getReader();
			chainList = null;
			if (indexTouchGroup >= 0)
			{
				chainList = reader.GetTouchHoldChainList()[indexTouchGroup];
			}
			HoldGaugeObject.sortingOrder = -(NoteIndex + 1);
			StartPos = GameCtrl.TouchStartPos((int)TouchArea);
			EndPos = GameCtrl.TouchStartPos((int)TouchArea);
			NoteObj.transform.localPosition = new Vector3(0f, StartPos, GetBaseZPosition());
			JudgeType = NoteJudge.EJudgeType.Touch;
			JudgeHeadResult = NoteJudge.ETiming.End;
			HoldReleaseTime = 0.0;
			HoldReleaseCorrectTime = 0.0;
			TriggerOn = false;
			BodyOn = false;
			HeadJudged = false;
			IsChainTouchHold = false;
			LastHoldState = true;
			HoldGaugeObject.sprite = GameNoteImageContainer.TouchHoldGuide;
			AllJudged = false;
			if (GaugeMaterial.HasProperty("_Amount"))
			{
				GaugeMaterial.SetFloat("_Amount", 0f);
			}
			for (int i = 0; i < 4; i++)
			{
				PushList[i] = false;
			}
		}

		private void Start()
		{
			NoteKind = NotesTypeID.Def.TouchHold;
		}

		public override void Execute()
		{
			if (!EndFlag)
			{
				GetNoteYPosition();
				float holdAmount = GetHoldAmount();
				if (GaugeMaterial.HasProperty("_Amount"))
				{
					GaugeMaterial.SetFloat("_Amount", holdAmount);
				}
			}
			NoteCheck();
		}

		protected override void NoteCheck()
		{
			float currentMsec = NotesManager.GetCurrentMsec();
			bool loopDisable = currentMsec >= TailMsec;
			if (!IsNoteCheckTimeStart(Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.GetJudgeTimingFrame()))
			{
				return;
			}
			SetAutoPlayJudge();
			if (!GameManager.IsAutoPlay() && IsHoldTriggerDown())
			{
				TriggerOn = true;
				if (IsJudgeNote() && GetJudgeHeadResult() == NoteJudge.ETiming.End && !IsUsedThisFrameArea())
				{
					JudgeHoldHead();
					JudgeEffectObject.InitializeHold(GetJudgeHeadResult());
					ReserveTouchHoldLoopSe(NoteJudge.ConvertJudge(GetJudgeHeadResult()), loopDisable);
					HeadJudged = true;
					BodyOn = true;
					if (indexTouchGroup >= 0 && chainList.EndCount < chainList.Count)
					{
						chainList.EndCount++;
					}
				}
			}
			if (JudgeToolate() && !HeadJudged)
			{
				HeadJudged = true;
			}
			if (GameManager.IsAutoPlay() && GetJudgeHeadResult() != NoteJudge.ETiming.End && !HeadJudged)
			{
				HeadJudged = true;
				TriggerOn = true;
				BodyOn = true;
				JudgeEffectObject.InitializeHold(GetJudgeHeadResult());
				ReserveTouchHoldLoopSe(NoteJudge.ConvertJudge(GetJudgeHeadResult()), loopDisable);
			}
			for (int num = 3; num > 0; num--)
			{
				PushList[num] = PushList[num - 1];
			}
			bool flag = false;
			bool flag2 = IsHoldTriggerPush();
			if (flag2 || IsChainTouchHold)
			{
				flag = true;
			}
			if (HeadJudged)
			{
				TriggerOn = flag2;
			}
			if (GameManager.IsAutoPlay())
			{
				flag = true;
			}
			PushList[0] = flag;
			if (IsNoteCheckTimeHoldHeadIgnoreJudgeWait() && IsNoteCheckTimeHoldTailIgnoreJudgeWait())
			{
				bool flag3 = false;
				if (HeadJudged)
				{
					if (flag)
					{
						flag3 = true;
						HoldReleaseCorrectTime = 0.0;
					}
					else
					{
						bool flag4 = false;
						for (int i = 1; i < 3; i++)
						{
							if (PushList[i])
							{
								flag4 = true;
							}
						}
						if (flag4)
						{
							HoldReleaseCorrectTime += GameManager.GetGameMSecAddD();
							flag3 = true;
						}
					}
				}
				if (!flag3)
				{
					HoldReleaseTime += GameManager.GetGameMSecAddD();
					if (PushList[3])
					{
						HoldReleaseTime += HoldReleaseCorrectTime;
					}
					HoldReleaseCorrectTime = 0.0;
				}
				if (flag3 && !LastHoldState)
				{
					ReserveTouchHoldLoopSe(NoteJudge.ConvertJudge(GetJudgeHeadResult()), loopDisable);
					JudgeEffectObject.InitializeHold(GetJudgeHeadResult());
					if (indexTouchGroup >= 0 && chainList.EndCount < chainList.Count)
					{
						chainList.EndCount++;
					}
				}
				else if (!flag3 && LastHoldState)
				{
					SoundManager.StopGameSingleSe(base.MonitorId, SoundManager.PlayerID.TouchHoldLoop);
					JudgeEffectObject.StopHoldPlay();
					if (indexTouchGroup >= 0 && chainList.EndCount > 0)
					{
						chainList.EndCount--;
					}
				}
				LastHoldState = flag3;
				if (flag3)
				{
					BodyOn = true;
				}
				HoldOn(LastHoldState);
			}
			if (currentMsec >= TailMsec && HeadJudged)
			{
				EndNote();
			}
		}

		private bool IsHoldTriggerDown()
		{
			bool result = false;
			if (TouchArea == TouchSensorType.B)
			{
				result = InputManager.InGameTouchPanelArea_B_Down(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId);
			}
			else if (TouchArea == TouchSensorType.E)
			{
				result = InputManager.InGameTouchPanelArea_E_Down(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId);
			}
			else if (TouchArea == TouchSensorType.A)
			{
				result = InputManager.InGameTouchPanelAreaDown(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId);
			}
			else if (TouchArea == TouchSensorType.D)
			{
				result = InputManager.InGameTouchPanelArea_D_Down(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId);
			}
			else if (TouchArea == TouchSensorType.C)
			{
				result = InputManager.InGameTouchPanelArea_C_Down(base.MonitorId);
			}
			return result;
		}

		private bool IsHoldTriggerPush()
		{
			bool result = false;
			if (TouchArea == TouchSensorType.B)
			{
				result = InputManager.InGameTouchPanelArea_B_Push(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId);
			}
			else if (TouchArea == TouchSensorType.E)
			{
				result = InputManager.InGameTouchPanelArea_E_Push(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId);
			}
			else if (TouchArea == TouchSensorType.A)
			{
				result = InputManager.InGameTouchPanelAreaPush(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId);
			}
			else if (TouchArea == TouchSensorType.D)
			{
				result = InputManager.InGameTouchPanelArea_D_Push(base.MonitorId, (InputManager.ButtonSetting)base.ButtonId);
			}
			else if (TouchArea == TouchSensorType.C)
			{
				result = InputManager.InGameTouchPanelArea_C_Push(base.MonitorId);
			}
			return result;
		}

		private bool IsUsedThisFrameArea()
		{
			bool result = false;
			if (TouchArea == TouchSensorType.B)
			{
				result = InputManager.IsUsedThisFrame(base.MonitorId, (InputManager.TouchPanelArea)(base.ButtonId + 8));
			}
			else if (TouchArea == TouchSensorType.E)
			{
				result = InputManager.IsUsedThisFrame(base.MonitorId, (InputManager.TouchPanelArea)(base.ButtonId + 26));
			}
			else if (TouchArea == TouchSensorType.A)
			{
				result = InputManager.IsUsedThisFrame(base.MonitorId, (InputManager.TouchPanelArea)(base.ButtonId + 0));
			}
			else if (TouchArea == TouchSensorType.D)
			{
				result = InputManager.IsUsedThisFrame(base.MonitorId, (InputManager.TouchPanelArea)(base.ButtonId + 18));
			}
			else if (TouchArea == TouchSensorType.C)
			{
				result = InputManager.IsUsedThisFrame(base.MonitorId, (InputManager.TouchPanelArea)(base.ButtonId + 16));
			}
			return result;
		}

		protected float GetHoldAmount()
		{
			float currentMsec = NotesManager.GetCurrentMsec();
			NoteStat = NoteStatus.Move;
			if (AppearMsec >= currentMsec)
			{
				return 0f;
			}
			NoteStat = NoteStatus.Move;
			float num = (currentMsec - AppearMsec) / (TailMsec - AppearMsec);
			if (num > 1f)
			{
				num = 1f;
			}
			return num;
		}

		protected override void SetPlayResult()
		{
			Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).SetResult(NoteIndex, NoteScore.EScoreType.Hold, GetJudgeResult());
		}

		public override void SetForcePlayResult(int monitorId, NoteData note, NoteJudge.ETiming timing)
		{
			Singleton<GamePlayManager>.Instance.GetGameScore(monitorId).SetResult(note.indexNote, NoteScore.EScoreType.Hold, timing);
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
					SetUsedThisFrame();
					return true;
				}
				return false;
			}
			return false;
		}

		private void SetUsedThisFrame()
		{
			if (TouchArea == TouchSensorType.B)
			{
				InputManager.SetUsedThisFrame(base.MonitorId, (InputManager.TouchPanelArea)(base.ButtonId + 8));
			}
			else if (TouchArea == TouchSensorType.E)
			{
				InputManager.SetUsedThisFrame(base.MonitorId, (InputManager.TouchPanelArea)(base.ButtonId + 26));
			}
			else if (TouchArea == TouchSensorType.A)
			{
				InputManager.SetUsedThisFrame(base.MonitorId, (InputManager.TouchPanelArea)(base.ButtonId + 0));
			}
			else if (TouchArea == TouchSensorType.D)
			{
				InputManager.SetUsedThisFrame(base.MonitorId, (InputManager.TouchPanelArea)(base.ButtonId + 18));
			}
			else if (TouchArea == TouchSensorType.C)
			{
				InputManager.SetUsedThisFrame(base.MonitorId, InputManager.TouchPanelArea.C1);
				InputManager.SetUsedThisFrame(base.MonitorId, InputManager.TouchPanelArea.C2);
			}
		}

		protected void JudgeTotalResult()
		{
			if (GameManager.IsAutoPlay())
			{
				JudgeResult = GameManager.AutoJudge();
			}
			else
			{
				JudgeResult = NoteJudge.JudgeHoldTotal(TailMsec - AppearMsec, (float)HoldReleaseTime, JudgeHeadResult, BodyOn, isTouchHold: true);
			}
		}

		protected virtual void PlayJudgeHeadSe()
		{
			if (base.ExNote)
			{
				ReserveExJudgeSe(NoteJudge.ConvertJudge(GetJudgeHeadResult()));
			}
			else
			{
				ReserveTapJudgeSe(NoteJudge.ConvertJudge(GetJudgeHeadResult()));
			}
		}

		protected override void SetAutoPlayJudge()
		{
			if (NotesManager.GetCurrentMsec() > AppearMsec - 4.1666665f && GameManager.IsAutoPlay() && !HeadJudged)
			{
				bool loopDisable = NotesManager.GetCurrentMsec() >= TailMsec;
				JudgeHeadResult = GameManager.AutoJudge();
				PlayJudgeHeadSe();
				ReserveTouchHoldLoopSe(NoteJudge.ConvertJudge(GetJudgeHeadResult()), loopDisable);
			}
		}

		protected override void EndNote()
		{
			EndFlag = true;
			JudgeTotalResult();
			JudgeEffectObject.FinishHold(GetJudgeResult());
			JudgeGradeObject.Initialize(GetJudgeResult(), JudgeTimingDiffMsec, NoteJudge.EJudgeType.Touch);
			PlayJudgeSe();
			SetPlayResult();
			SoundManager.StopGameSingleSe(base.MonitorId, SoundManager.PlayerID.TouchHoldLoop);
			TriggerOn = false;
			TouchResreveObject.DeathNote();
			base.gameObject.SetActive(value: false);
			base.transform.SetParent(base.ParentTransform, worldPositionStays: false);
			if (NeedGuide)
			{
				GuideObj.ReturnToBase();
			}
		}

		public void SetTouchHoldChainPlayResult(bool isActive)
		{
			IsChainTouchHold = isActive;
			if (IsChainTouchHold && !HeadJudged)
			{
				bool loopDisable = NotesManager.GetCurrentMsec() >= TailMsec;
				if (IsJudgeNote() && GetJudgeHeadResult() == NoteJudge.ETiming.End && !IsUsedThisFrameArea())
				{
					JudgeHoldHead();
					JudgeEffectObject.InitializeHold(GetJudgeHeadResult());
					ReserveTouchHoldLoopSe(NoteJudge.ConvertJudge(GetJudgeHeadResult()), loopDisable);
					HeadJudged = true;
					BodyOn = true;
				}
			}
		}
	}
}
