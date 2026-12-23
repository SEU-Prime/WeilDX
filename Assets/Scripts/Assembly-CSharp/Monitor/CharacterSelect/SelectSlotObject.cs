using UI;
using UnityEngine;

namespace Monitor.CharacterSelect
{
	public class SelectSlotObject : MonoBehaviour
	{
		[SerializeField]
		private OdoSpriteTexts _distanceText;

		[SerializeField]
		[Header("タッチメッセージオブジェクト")]
		private GameObject _touchObject;

		[SerializeField]
		[Header("キャラクター")]
		private InstantiateGenerator _character;

		[SerializeField]
		private MultipleImage _weakPointImage;

		[SerializeField]
		private ImageColorGroup _colorGroup;

		[SerializeField]
		[Header("エフェクト")]
		private InstantiateGenerator _emotionIcon;

		[SerializeField]
		[Header("ActiveRing")]
		private GameObject _activeRing;

		[SerializeField]
		private GameObject _leaderMarkObj;

		private Animator _animator;

		private EffIconEmotionController _effIconEmotionController;

		private bool _isPlayingLoop;

		public CharaParts InstanceCharaParts { get; private set; }

		public void Initialize()
		{
			_animator = GetComponent<Animator>();
			InstanceCharaParts = _character.Instantiate<CharaParts>();
			_effIconEmotionController = _emotionIcon.Instantiate<EffIconEmotionController>();
			_effIconEmotionController.Initalize();
			SetBlank();
			_isPlayingLoop = true;
		}

		public void ViewUpdate(float normalizeTime)
		{
			if (_isPlayingLoop)
			{
				_animator.SetFloat("NormalizedTime", normalizeTime);
			}
		}

		public void Play()
		{
			_animator.Play(Animator.StringToHash("In"));
		}

		public void SetBlank()
		{
			_touchObject.SetActive(value: false);
			_effIconEmotionController.gameObject.SetActive(value: false);
			InstanceCharaParts.SetBlank();
		}

		public void SetActiveNewcomerMode(bool isActive)
		{
			_animator.SetLayerWeight(1, isActive ? 1f : 0f);
			_touchObject.SetActive(isActive);
		}

		public void SetVisibleTouchMessageObject(bool isVisible)
		{
			_touchObject.SetActive(isVisible);
		}

		public void SetForteWeak(int distance, WeakPoint targetPoint, bool infinityMap, bool reincarnated)
		{
			EffIconEmotionController.AnimState animState = EffIconEmotionController.AnimState.Down;
			_distanceText.SetDistance(distance);
			switch (targetPoint)
			{
			case WeakPoint.Weak:
				animState = EffIconEmotionController.AnimState.Down;
				_weakPointImage.ChangeSprite(1);
				_colorGroup.SetColor(1);
				break;
			case WeakPoint.Forte:
			case WeakPoint.Leader:
				animState = EffIconEmotionController.AnimState.Up;
				_weakPointImage.ChangeSprite(0);
				_colorGroup.SetColor(0);
				if (infinityMap && reincarnated)
				{
					animState = EffIconEmotionController.AnimState.SuperUp;
					_weakPointImage.ChangeSprite(2);
					_colorGroup.SetColor(2);
				}
				break;
			}
			if (!_effIconEmotionController.gameObject.activeSelf)
			{
				_effIconEmotionController.gameObject.SetActive(value: true);
			}
			_effIconEmotionController.PlayAnimation(animState);
			if (_leaderMarkObj != null)
			{
				_leaderMarkObj.SetActive(targetPoint == WeakPoint.Leader);
			}
		}

		public void PlayJoinParty()
		{
			_animator.Play(Animator.StringToHash("ActiveRing"));
			InstanceCharaParts.SetVisibleDecorate(isVisible: true);
		}

		public void SetActiveRing(bool isActive)
		{
			_isPlayingLoop = isActive;
			_activeRing.SetActive(isActive);
		}
	}
}
