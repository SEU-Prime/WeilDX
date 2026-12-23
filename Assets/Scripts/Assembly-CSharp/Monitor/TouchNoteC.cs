using Manager;
using UnityEngine;

namespace Monitor
{
	public class TouchNoteC : TouchNoteB
	{
		protected override bool IsJudgeNote()
		{
			return true;
		}

		protected override float GetBaseZPosition()
		{
			return -8f + (float)NoteIndex * 0.0001f;
		}

		public override void Initialize(NoteData note)
		{
			base.Initialize(note);
			StartPos = 0f;
			EndPos = 0f;
			NoteObj.transform.localPosition = new Vector3(0f, StartPos, GetBaseZPosition());
		}

		private void Start()
		{
			NoteKind = NotesTypeID.Def.TouchTap;
		}
	}
}
