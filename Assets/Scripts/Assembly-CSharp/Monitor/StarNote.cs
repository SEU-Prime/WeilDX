using System;
using System.Collections.Generic;
using DB;
using MAI2.Util;
using Manager;
using Process;
using UnityEngine;

namespace Monitor
{
	public class StarNote : NoteBase
	{
		protected bool MultiSlide;

		public float StarRotateSpeed { get; set; }

		protected override void SetEach(bool eachFlag)
		{
		}

		public void SetEach(bool eachFlag, bool multiSlide)
		{
			if (eachFlag)
			{
				SpriteRender.sprite = (multiSlide ? GameNoteImageContainer.EachDoubleStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.SlideDesign] : GameNoteImageContainer.EachStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.SlideDesign]);
				if (GuideObj != null)
				{
					GuideObj.SetColor(NoteGuide.Color.Each);
				}
				SpriteRenderEx.color = CommonScriptable.GetNotesEffectSetting().EachColor;
			}
			else
			{
				if (multiSlide)
				{
					SpriteRender.sprite = GameNoteImageContainer.NormalDoubleStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.SlideDesign, (int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.StarType];
				}
				else
				{
					SpriteRender.sprite = GameNoteImageContainer.NormalStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.SlideDesign, (int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.StarType];
				}
				OptionStartypeID starType = Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.StarType;
				if (starType == OptionStartypeID.Blue || starType != OptionStartypeID.Pink)
				{
					SpriteRenderEx.color = CommonScriptable.GetNotesEffectSetting().StarColor;
				}
				else
				{
					SpriteRenderEx.color = CommonScriptable.GetNotesEffectSetting().TapColor;
				}
				if (GuideObj != null)
				{
					GuideObj.SetColor(NoteGuide.Color.Slide);
				}
			}
			MultiSlide = multiSlide;
			EachFlag = eachFlag;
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

		protected override void Awake()
		{
			base.Awake();
			SpriteRenderEx = ExObj.GetComponent<SpriteRenderer>();
			if (DebugObj != null)
			{
				SpriteRenderDebug = DebugObj.GetComponent<SpriteRenderer>();
			}
		}

		public override void Initialize(NoteData note)
		{
			base.Initialize(note);
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			List<NoteData> list = note.child;
			while (list != null)
			{
				List<NoteData> list2 = list;
				list = null;
				using List<NoteData>.Enumerator enumerator = list2.GetEnumerator();
				if (enumerator.MoveNext())
				{
					NoteData current = enumerator.Current;
					num2 += Singleton<SlideManager>.Instance.GetSlideLength(current.slideData.type, current.startButtonPos, current.slideData.targetNote) / (float)Math.PI;
					num3 += current.slideData.arrive.time.msec - current.slideData.shoot.time.msec;
					if (current.child != null)
					{
						list = current.child;
					}
				}
			}
			num = num2 / num3 * 15f;
			if (num >= 18f)
			{
				num = 18f;
			}
			StarRotateSpeed = -1f * num;
			if (Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.StarRotate == OptionStarrotateID.Off || float.IsNaN(StarRotateSpeed))
			{
				StarRotateSpeed = 0f;
			}
			SetEach(note.isEach, note.child.Count >= 2);
			SpriteRenderEx.sprite = (MultiSlide ? GameNoteImageContainer.ExDoubleStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.SlideDesign] : GameNoteImageContainer.ExStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.SlideDesign]);
			ExObj.SetActive(base.ExNote);
			JudgeType = (base.ExNote ? NoteJudge.EJudgeType.ExTap : NoteJudge.EJudgeType.Tap);
		}

		private void Start()
		{
			NoteKind = NotesTypeID.Def.Star;
		}

		public override void Execute()
		{
			if (!EndFlag)
			{
				NoteObj.transform.localPosition = new Vector3(0f, GetNoteYPosition(), GetBaseZPosition());
				NoteObj.transform.Rotate(0f, 0f, StarRotateSpeed * GameManager.GetGameFrameAdd());
			}
			NoteCheck();
		}
	}
}
