using Monitor.MapResult.Parts;
using Process;
using TMPro;
using UI;
using UnityEngine;

namespace Monitor.CharacterSelect
{
	public class CharacterStateObject : MonoBehaviour
	{
		private const string TypeB = "Loop_Color_B";

		[SerializeField]
		[Header("距離表示")]
		private OdoSpriteText _distanceCounter;

		[SerializeField]
		private TextMeshProUGUI _nameText;

		[SerializeField]
		[Header("得意苦手表示")]
		private MultipleImage _arrowImage;

		[SerializeField]
		private GameObject _weakPointObject;

		[SerializeField]
		private MultipleImage _weakPointImage;

		[SerializeField]
		[Header("EmotionIcon")]
		private InstantiateGenerator _emotionIconGenerator;

		[SerializeField]
		[Header("NewObject")]
		private InstantiateGenerator _newObjectGenerator;

		[SerializeField]
		private InstantiateGenerator _characterGenerator;

		[SerializeField]
		[Header("数字色")]
		private ImageColorGroup _colorGroup;

		[SerializeField]
		[Header("ブランク表示")]
		private GameObject _blankObject;

		private CharaParts _charaParts;

		private EffIconEmotionController _effIconEmotionController;

		public void Initialize()
		{
			_effIconEmotionController = _emotionIconGenerator.Instantiate<EffIconEmotionController>();
			_effIconEmotionController?.Initalize();
			_charaParts = _characterGenerator.Instantiate<CharaParts>();
		}

		public void SetParts(Sprite face)
		{
			if (_charaParts != null)
			{
				_charaParts.SetCharacter(face);
				_charaParts.SetRebornVisable(visable: false);
				_charaParts.PlayJoinParty();
				if (_blankObject != null)
				{
					_blankObject.SetActive(value: false);
				}
			}
		}

		public void SetData(string charaName, int distance, WeakPoint weakPoint, CharacterSelectProces.ArrowDirection arrow, bool infinityMap, bool reincarnated)
		{
			_nameText.text = charaName;
			if (_arrowImage != null && !_arrowImage.gameObject.activeSelf)
			{
				_arrowImage.gameObject.SetActive(value: true);
			}
			if (_distanceCounter != null && !_distanceCounter.gameObject.activeSelf)
			{
				_distanceCounter.gameObject.SetActive(value: true);
			}
			_distanceCounter?.SetOdoText(distance);
			SetArrowDirection(arrow);
			if (_weakPointObject != null && !_weakPointObject.gameObject.activeSelf)
			{
				_weakPointObject?.gameObject.SetActive(value: true);
			}
			if (_blankObject != null)
			{
				_blankObject.SetActive(value: false);
			}
			EffIconEmotionController.AnimState animState = EffIconEmotionController.AnimState.Down;
			switch (weakPoint)
			{
			case WeakPoint.Weak:
				animState = EffIconEmotionController.AnimState.Down;
				_weakPointImage?.ChangeSprite(1);
				_colorGroup.SetColor(1);
				break;
			case WeakPoint.Forte:
			case WeakPoint.Leader:
				animState = EffIconEmotionController.AnimState.Up;
				_weakPointImage?.ChangeSprite(0);
				_colorGroup.SetColor(0);
				if (infinityMap && reincarnated)
				{
					animState = EffIconEmotionController.AnimState.SuperUp;
					_weakPointImage?.ChangeSprite(2);
					_colorGroup.SetColor(2);
				}
				break;
			}
			_effIconEmotionController?.PlayAnimation(animState);
		}

		public void SetArrowDirection(CharacterSelectProces.ArrowDirection arrow)
		{
			_arrowImage?.ChangeSprite((int)arrow);
		}

		public void SetBlank()
		{
			if (_charaParts != null)
			{
				_charaParts.SetBlank();
			}
			if (_blankObject != null)
			{
				_blankObject.SetActive(value: true);
			}
			_nameText.text = "‐‐‐";
			if (_arrowImage != null)
			{
				_arrowImage.gameObject.SetActive(value: false);
			}
			if (_weakPointObject != null)
			{
				_weakPointObject.gameObject.SetActive(value: false);
			}
			_distanceCounter?.SetOdoText(0);
			_distanceCounter?.gameObject.SetActive(value: false);
		}
	}
}
