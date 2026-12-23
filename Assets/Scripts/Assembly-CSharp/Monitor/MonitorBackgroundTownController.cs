using UnityEngine;

namespace Monitor
{
	public class MonitorBackgroundTownController : MonoBehaviour
	{
		[SerializeField]
		private BGController _bgPrefab;

		[SerializeField]
		private BGController _festaBGPrefab;

		[SerializeField]
		private GameObject _mainCanvas;

		[SerializeField]
		private GameObject _subCanvas;

		private GameObject _bgObject;

		private Animator _bgAnim;

		private Animator _bpmAnim;

		public void Awake()
		{
		}

		public virtual void Initialize()
		{
			SetType(0);
		}

		public void SetType(int id)
		{
			if (_bgAnim != null)
			{
				_ = _bgAnim.gameObject.activeSelf;
			}
		}

		public void SetDisp(bool dispflag)
		{
			_bgObject.SetActive(dispflag);
			if (dispflag && _bgAnim != null)
			{
				_bgAnim.Play("Loop");
			}
		}

		public void SetMainDisp(bool dispflag)
		{
			_mainCanvas.SetActive(dispflag);
			if (dispflag && _bgAnim != null)
			{
				_bgAnim.Play("Loop");
			}
		}

		public void SetAnimeBPM(int bpm)
		{
			if (!(_bpmAnim == null))
			{
				float speed = (float)bpm / 60f;
				_bpmAnim.speed = speed;
				_bpmAnim.Play("loop", 0, 0f);
			}
		}

		public void SetFestaBGActive(bool isFestaActive)
		{
			BGController bGController = _bgPrefab;
			if (isFestaActive)
			{
				bGController = _festaBGPrefab;
			}
			if (_bgObject != null)
			{
				Object.Destroy(_bgObject);
			}
			_bgObject = Object.Instantiate(bGController.gameObject, _mainCanvas.transform);
			BGController component = _bgObject.GetComponent<BGController>();
			component.Initialize();
			_bgAnim = _bgObject.GetComponent<Animator>();
			_bpmAnim = component.GetBPMAnim();
			Initialize();
		}
	}
}
