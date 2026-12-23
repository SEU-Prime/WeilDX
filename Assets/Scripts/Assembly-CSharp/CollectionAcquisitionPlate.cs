using DB;
using TMPro;
using UI;
using UnityEngine;

public class CollectionAcquisitionPlate : MonoBehaviour
{
	[SerializeField]
	private MultipleImage _titleImage;

	[SerializeField]
	private TextMeshProUGUI _acquitionTitleText;

	[SerializeField]
	private TextMeshProUGUI _numText;

	public void Prepare(CollectionProcess.SubSequence sequence, int num = 0)
	{
		_titleImage.ChangeSprite((int)sequence);
		ChangeAcquisitionTitle((int)sequence);
		_numText.text = num.ToString();
	}

	private void ChangeAcquisitionTitle(int index)
	{
		_acquitionTitleText.text = ((index == 0) ? CommonMessageID.CollectionTotalNum.GetName() : CommonMessageID.CollectionNum.GetName());
	}
}
