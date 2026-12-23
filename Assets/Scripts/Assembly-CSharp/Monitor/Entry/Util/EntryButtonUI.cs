using Fx;
using Manager;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor.Entry.Util
{
	public class EntryButtonUI : CommonButtonObject
	{
		private Image _image;

		public bool _isActive;

		public Animator Animator => ButtonAnimator;

		public InputManager.ButtonSetting ButtonSetting => ButtonIndex;

		public LedColors LedColor => _ledColor;

		private void Awake()
		{
			ButtonAnimator = GetComponent<Animator>();
			_image = GetComponentInChildren<Image>();
			ParticleControler = base.transform.parent.GetComponentInChildren<FX_Controler>();
			EffectTransform = base.transform;
			_isActive = false;
		}

		public override void SetActiveButton(bool isActive)
		{
			if (!(ButtonAnimator != null))
			{
				return;
			}
			if (isActive)
			{
				ButtonAnimator.Play("In");
				_isActive = true;
				return;
			}
			if (_isActive)
			{
				ButtonAnimator.SetTrigger("Out");
			}
			_isActive = false;
		}

		public void SetImageColor(Color color)
		{
			_image.color = color;
		}
	}
}
