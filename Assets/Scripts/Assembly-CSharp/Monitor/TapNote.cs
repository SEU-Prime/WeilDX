using MAI2.Util;
using Manager;
using Process;
using UnityEngine;

namespace Monitor
{
	public class TapNote : NoteBase
	{
		protected override void SetEach(bool eachFlag)
		{
			if (eachFlag)
			{
				SpriteRender.sprite = GameNoteImageContainer.EachTap[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.TapDesign];
				if (GuideObj != null)
				{
					GuideObj.SetColor(NoteGuide.Color.Each);
				}
				SpriteRenderEx.color = CommonScriptable.GetNotesEffectSetting().EachColor;
			}
			else
			{
				SpriteRender.sprite = GameNoteImageContainer.NormalTap[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.TapDesign];
				if (GuideObj != null)
				{
					GuideObj.SetColor(NoteGuide.Color.Normal);
				}
				SpriteRenderEx.color = CommonScriptable.GetNotesEffectSetting().TapColor;
			}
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
			NoteKind = NotesTypeID.Def.Begin;
			base.Initialize(note);
			SpriteRenderEx.sprite = GameNoteImageContainer.ExTap[(int)Singleton<GamePlayManager>.Instance.GetGameScore(base.MonitorId).UserOption.TapDesign];
			ExObj.SetActive(base.ExNote);
			JudgeType = (base.ExNote ? NoteJudge.EJudgeType.ExTap : NoteJudge.EJudgeType.Tap);
		}

		public override void Execute()
		{
			if (!EndFlag)
			{
				NoteObj.transform.localPosition = new Vector3(0f, GetNoteYPosition(), GetBaseZPosition());
			}
			NoteCheck();
		}
	}
}
