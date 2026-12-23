using UnityEngine;

namespace Monitor.MusicSelect.OtherParts
{
	public class UtageDecoBG : MonoBehaviour
	{
		public enum Anim
		{
			Idle,
			In,
			Loop,
			InSelect,
			OutSelect,
			OutBack,
			Out,
			Disabled
		}

		[SerializeField]
		private Animator _BGAnim;

		[SerializeField]
		private UtageEqualizerController _utageEqualizerController;

		[SerializeField]
		private CustomTextScroll _scrollText;

		[SerializeField]
		private CustomIndicator _indicator;

		public int _equalizerLength => _utageEqualizerController._unitLength;

		public void SetAnim(Anim _anim)
		{
			switch (_anim)
			{
			case Anim.Idle:
				_BGAnim.Play("Idle");
				break;
			case Anim.In:
				_BGAnim.Play("In");
				break;
			case Anim.Loop:
				_BGAnim.Play("Loop");
				break;
			case Anim.InSelect:
				_BGAnim.Play("In_Select");
				break;
			case Anim.OutSelect:
				_BGAnim.Play("Out_Select");
				break;
			case Anim.OutBack:
				_BGAnim.Play("Out_Back");
				break;
			case Anim.Out:
				_BGAnim.Play("Out");
				break;
			case Anim.Disabled:
				_BGAnim.Play("Disabled");
				break;
			}
		}

		public void SetVolume(int index, float normalizedValue)
		{
			_utageEqualizerController.SetVolume(index, normalizedValue);
		}

		public void ResetVolume()
		{
			_utageEqualizerController.ResetVolume();
		}

		public void SetScrollMessage(string message)
		{
			if (_scrollText != null)
			{
				_scrollText.SetData(message);
				_scrollText.ResetPosition();
			}
		}

		public void UpdateScroll()
		{
			if (_scrollText != null)
			{
				_scrollText.ViewUpdate();
			}
		}

		public void PrepareIndicator(int collectionIndex, int collectionNum)
		{
			if (_indicator != null)
			{
				_indicator.Preapre(collectionIndex + 1, collectionNum);
			}
		}

		public void UpdateIndicator(int index)
		{
			if (_indicator != null && _indicator.gameObject.activeSelf)
			{
				_indicator.ViewUpdate(index, index + 1);
			}
		}

		public void SetVisibleIndicator(bool isActive)
		{
			if (_indicator != null)
			{
				_indicator.SetVisible(isActive);
			}
		}

		public void SetActiveIndicator(bool isActive)
		{
			if (_indicator != null)
			{
				_indicator.gameObject.SetActive(isActive);
			}
		}
	}
}
