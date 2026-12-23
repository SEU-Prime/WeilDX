using UI;
using UnityEngine;

namespace Monitor.CharacterSelect
{
	public class CharacterSelectSubItemObject : MonoBehaviour
	{
		[SerializeField]
		private GameObject _setBaseObject;

		[SerializeField]
		private GameObject _setTitleIObject;

		[SerializeField]
		private MultipleImage _weakPointImage;

		[SerializeField]
		private InstantiateGenerator _characterGenerator;

		private CharaParts _charaParts;

		public void Initialize()
		{
			_charaParts = _characterGenerator.Instantiate<CharaParts>();
			_charaParts.SetBlank();
		}

		public void SetInformation(bool isParty, WeakPoint weak, bool infinityMap, bool reincarnated)
		{
			_setBaseObject.SetActive(isParty);
			_setTitleIObject.SetActive(isParty);
			switch (weak)
			{
			case WeakPoint.Weak:
				_weakPointImage?.ChangeSprite(1);
				break;
			case WeakPoint.Forte:
			case WeakPoint.Leader:
				_weakPointImage?.ChangeSprite(0);
				if (infinityMap && reincarnated)
				{
					_weakPointImage?.ChangeSprite(2);
				}
				break;
			}
		}

		public void SetData(int level, float amount, int awakeNum, Sprite face, uint reincarnationNum)
		{
			_charaParts.SetParts(face, amount, level, awakeNum, reincarnationNum);
			_charaParts.PlayJoinParty(OnPlayJoinPartyNext);
		}

		private void OnPlayJoinPartyNext()
		{
			_charaParts.SetVisibleDecorate(isVisible: true);
		}
	}
}
