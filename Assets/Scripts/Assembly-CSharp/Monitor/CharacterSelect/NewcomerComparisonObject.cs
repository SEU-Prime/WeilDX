using Process;
using UI;
using UnityEngine;

namespace Monitor.CharacterSelect
{
	public class NewcomerComparisonObject : MonoBehaviour
	{
		[SerializeField]
		private Animator _changeArrowAnimator;

		[SerializeField]
		private Animator _newcomerAnimator;

		[SerializeField]
		private InstantiateGenerator _selectCharaGenerator;

		[SerializeField]
		private InstantiateGenerator _newcomerCharaGenerator;

		[SerializeField]
		private InstantiateGenerator _selectStateGenerator;

		[SerializeField]
		private InstantiateGenerator _newcomerStateGenerator;

		private CharaParts _selectParts;

		private CharaParts _newcomerParts;

		private CharacterStateObject _selectState;

		private CharacterStateObject _newcomerState;

		public void Initialize()
		{
			_selectParts = _selectCharaGenerator.Instantiate<CharaParts>();
			_newcomerParts = _newcomerCharaGenerator.Instantiate<CharaParts>();
			_selectState = _selectStateGenerator.Instantiate<CharacterStateObject>();
			_newcomerState = _newcomerStateGenerator.Instantiate<CharacterStateObject>();
			_selectState.Initialize();
			_newcomerState.Initialize();
			_changeArrowAnimator.Play(Animator.StringToHash("Loop_Color_Y"));
			_newcomerAnimator.Play(Animator.StringToHash("Loop"));
		}

		public void SetSelectParts(int level, float amount, int awakeNum, Sprite face, uint reincarnationNum)
		{
			_selectParts.SetParts(face, amount, level, awakeNum, reincarnationNum);
			_selectParts.SetVisibleDecorate(isVisible: false);
		}

		public void SetSelectData(string charaName, int distance, WeakPoint weak, bool infinityMap, bool reincarnated)
		{
			_selectState.SetData(charaName, distance, weak, CharacterSelectProces.ArrowDirection.Stay, infinityMap, reincarnated);
		}

		public void SetSelectBlank()
		{
			_selectParts.SetBlank();
			_selectState.SetBlank();
		}

		public void SetNewcomerParts(int level, float amount, int awakeNum, Sprite face, uint reincarnationNum)
		{
			_newcomerParts.SetParts(face, amount, level, awakeNum, reincarnationNum);
			_newcomerParts.SetVisibleDecorate(isVisible: false);
		}

		public void SetNewcomerData(string charaName, int distance, WeakPoint weak, CharacterSelectProces.ArrowDirection arrow)
		{
			_newcomerState.SetData(charaName, distance, weak, arrow, infinityMap: false, reincarnated: false);
		}

		public void SetNewcomerComparisonArrow(CharacterSelectProces.ArrowDirection arrow)
		{
			_newcomerState.SetArrowDirection(arrow);
		}
	}
}
