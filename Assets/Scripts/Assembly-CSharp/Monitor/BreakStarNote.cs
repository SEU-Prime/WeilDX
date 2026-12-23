using System;
using System.Collections.Generic;
using DB;
using MAI2.Util;
using Manager;
using Process;
using UnityEngine;

namespace Monitor
{
	public class BreakStarNote : BreakNote
	{
		protected bool MultiSlide;

		public float StarRotateSpeed { get; set; }

		public SpriteRenderer GetSpriteRender()
		{
			return SpriteRender;
		}

		protected override void SetEach(bool eachFlag)
		{
			EachFlag = eachFlag;
		}

		public void SetMulti(bool multiFlag, bool eachFlag)
		{
			SpriteRender.sprite = (multiFlag ? GameNoteImageContainer.BreakDoubleStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.SlideDesign] : GameNoteImageContainer.BreakStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.SlideDesign]);
			EffectSprite.sprite = (multiFlag ? GameNoteImageContainer.BreakDoubleStarEff[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.SlideDesign] : GameNoteImageContainer.BreakStarEff[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.SlideDesign]);
			SpriteRenderEx.sprite = (multiFlag ? GameNoteImageContainer.ExBreakDoubleStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.SlideDesign] : GameNoteImageContainer.ExBreakStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.SlideDesign]);
			SpriteRenderEx.color = CommonScriptable.GetNotesEffectSetting().BreakColor;
			if (GuideObj != null)
			{
				GuideObj.SetColor(NoteGuide.Color.Break);
			}
			MultiSlide = multiFlag;
			EachFlag = eachFlag;
		}

		public void SetSlideStar(int sortingOrder)
		{
			SpriteRender.sprite = GameNoteImageContainer.BreakStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.SlideDesign];
			EffectSprite.sprite = GameNoteImageContainer.BreakStarEff[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.SlideDesign];
			SpriteRender.sortingOrder = sortingOrder;
			EffectSprite.sortingOrder = sortingOrder + 1;
		}

		protected override void Awake()
		{
			base.Awake();
			SpriteRenderEx = ExObj.GetComponent<SpriteRenderer>();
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
			SetMulti(note.child.Count >= 2, EachFlag);
			SpriteRenderEx.sprite = (MultiSlide ? GameNoteImageContainer.ExBreakDoubleStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.SlideDesign] : GameNoteImageContainer.ExBreakStar[(int)Singleton<GamePlayManager>.Instance.GetGameScore(MonitorIndex).UserOption.SlideDesign]);
			ExObj.SetActive(base.ExNote);
			JudgeType = (base.ExNote ? NoteJudge.EJudgeType.ExTap : NoteJudge.EJudgeType.Break);
		}

		private void Start()
		{
			NoteKind = NotesTypeID.Def.BreakStar;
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

		public void ExecuteSlideBreakEffect()
		{
			EffectSprite.color = new Color(1f, 1f, 1f, Mathf.Sin(GameManager.GetGameFrame() * 0.19999501f) * 0.5f * SpriteRender.color.a);
		}
	}
}
