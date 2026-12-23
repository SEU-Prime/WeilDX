using Monitor.MapResult.Parts;
using Process;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Monitor.CharacterSelect
{
	public class CharacterSelectCenterItemObject : MonoBehaviour
	{
		[SerializeField]
		private Image _charaImage;

		[SerializeField]
		private MultipleImage _baseImage;

		[SerializeField]
		private MultipleImage _frameImage;

		[SerializeField]
		private MultipleImage _levelBaseImage;

		[SerializeField]
		private OdoSpriteText _levelSpriteText;

		[SerializeField]
		private GameObject _setFrameObject;

		[SerializeField]
		[Header("CharaStateObject")]
		private InstantiateGenerator _charaStetGenerator;

		[SerializeField]
		[Header("StarObject")]
		private InstantiateGenerator _starObjectGenerator;

		[SerializeField]
		[Header("新規加入処理中央")]
		private InstantiateGenerator _characterGenerator;

		[SerializeField]
		[Header("新規加入モード時Animator")]
		private Animator _newcomerAinmator;

		[SerializeField]
		private GameObject _rebornStarObj;

		[SerializeField]
		private TextMeshProUGUI _rebornStarNumText;

		private CharacterStateObject _characterState;

		private AwakeIconController _awakeIconController;

		private CharaParts _charaParts;

		private StateAnimController _stateController;

		public void Initialize()
		{
			_characterState = _charaStetGenerator.Instantiate<CharacterStateObject>();
			_awakeIconController = _starObjectGenerator.Instantiate<AwakeIconController>();
			_charaParts = _characterGenerator.Instantiate<CharaParts>();
			_characterState.Initialize();
			if (_newcomerAinmator != null)
			{
				_stateController = _newcomerAinmator.GetBehaviour<StateAnimController>();
			}
		}

		public void SetInformation(bool isParty, string charaName, int distance, WeakPoint weakPoint, CharacterSelectProces.ArrowDirection arrow, bool infinityMap, bool reincarnated)
		{
			if (_setFrameObject != null)
			{
				_setFrameObject.SetActive(isParty);
			}
			_characterState.SetData(charaName, distance, weakPoint, arrow, infinityMap, reincarnated);
		}

		public void SetData(int level, float amount, int awakeNum, Sprite backBase, Sprite face, uint reincarnationNum)
		{
			if (_levelSpriteText != null)
			{
				_levelSpriteText.SetOdoText(level);
			}
			if (_baseImage != null)
			{
				_baseImage.ChangeSprite(awakeNum);
			}
			if (_charaImage != null)
			{
				_charaImage.sprite = face;
			}
			if (_frameImage != null)
			{
				_frameImage.ChangeSprite(awakeNum);
			}
			if (_levelBaseImage != null)
			{
				_levelBaseImage.ChangeSprite(awakeNum);
			}
			_awakeIconController?.gameObject.SetActive(value: true);
			_awakeIconController?.Prepare(amount, awakeNum);
			_charaParts?.SetParts(face, amount, level, awakeNum, reincarnationNum);
			_charaParts?.PlayJoinParty(OnPlayJoinPartyNext);
			SetReincarnation(reincarnationNum);
			if (_newcomerAinmator != null)
			{
				int num = Animator.StringToHash("Base Layer.In");
				_newcomerAinmator?.Play(num, 0, 0f);
				_stateController.SetExitParts(delegate
				{
					_newcomerAinmator?.Play(Animator.StringToHash("Loop"), 0, 0f);
				}, num);
			}
		}

		public void OnCenterIn()
		{
			_awakeIconController?.OnCenterIn();
		}

		public void OnCenterOut()
		{
			_awakeIconController?.OnCenterOut();
		}

		private void OnPlayJoinPartyNext()
		{
			_charaParts?.SetVisibleDecorate(isVisible: false);
		}

		public void SetVisibleDecorate(bool isVisible)
		{
			_charaParts?.SetVisibleDecorate(isVisible);
			_awakeIconController?.gameObject.SetActive(value: false);
		}

		private void SetReincarnation(uint reincarnationNum)
		{
			if (_rebornStarObj != null)
			{
				_rebornStarObj.SetActive(reincarnationNum != 0);
			}
			if (_rebornStarNumText != null)
			{
				_rebornStarNumText.SetText(reincarnationNum.ToString());
			}
		}
	}
}
