using DB;
using TMPro;
using UI;
using UnityEngine;

public class RandomCard : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup _canvasGroup;

	[SerializeField]
	private MultipleImage _titleImage;

	[SerializeField]
	private TextMeshProUGUI _detailText;

	public void Initialize(CollectionData data)
	{
		CollectionRandomDetailID collectionRandomDetailID = (CollectionRandomDetailID)(data.ID - 2);
		_titleImage.ChangeSprite((int)collectionRandomDetailID);
		_detailText.transform.parent.gameObject.SetActive(value: false);
		_detailText.SetText(collectionRandomDetailID.GetName());
	}

	public void SetActive(bool isActive)
	{
		_canvasGroup.alpha = (isActive ? 1 : 0);
	}
}
