using UnityEngine;

namespace Monitor.MusicSelect.OtherParts
{
	public class GhostJumpInfo : MonoBehaviour
	{
		public enum Anim
		{
			Idle,
			In,
			Loop
		}

		[SerializeField]
		private Animator _BGAnim;

		private Anim _anim;

		private bool _isReturn;

		public void Initialize()
		{
		}

		public void SetAnim(Anim anim, bool isReturn)
		{
			_anim = anim;
			_isReturn = isReturn;
			if (!isReturn)
			{
				switch (anim)
				{
				case Anim.Idle:
					_BGAnim.Play("Idle");
					break;
				case Anim.In:
					_BGAnim.Play("In_Info01");
					break;
				case Anim.Loop:
					_BGAnim.Play("Loop_Info01");
					break;
				}
				_BGAnim.Update(0f);
			}
			else
			{
				switch (anim)
				{
				case Anim.Idle:
					_BGAnim.Play("Idle");
					break;
				case Anim.In:
					_BGAnim.Play("In_Info02");
					break;
				case Anim.Loop:
					_BGAnim.Play("Loop_Info02");
					break;
				}
				_BGAnim.Update(0f);
			}
		}

		private void Update()
		{
			if (_anim == Anim.In && _BGAnim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
			{
				SetAnim(Anim.Loop, _isReturn);
			}
		}
	}
}
