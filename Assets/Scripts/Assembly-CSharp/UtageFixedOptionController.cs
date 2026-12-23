using System.Collections.ObjectModel;
using DB;
using Manager.MaiStudio;
using Manager.UserDatas;
using TMPro;
using UnityEngine;

public class UtageFixedOptionController : MonoBehaviour
{
	[SerializeField]
	private UtageFixedOptionUnitController[] _fixedOptionUnits;

	[SerializeField]
	[Header("DBテキスト")]
	private TextMeshProUGUI _titleText;

	private void Awake()
	{
		_titleText.text = CommonMessageID.UtageOptionTitle.GetName();
	}

	public void SetData(ReadOnlyCollection<FixedOption> fixedOptions)
	{
		for (int i = 0; i < _fixedOptionUnits.Length; i++)
		{
			if (i >= fixedOptions.Count)
			{
				if (_fixedOptionUnits[i].gameObject.activeSelf)
				{
					_fixedOptionUnits[i].gameObject.SetActive(value: false);
				}
				continue;
			}
			if (fixedOptions[i]._fixedOptionName == "None")
			{
				if (_fixedOptionUnits[i].gameObject.activeSelf)
				{
					_fixedOptionUnits[i].gameObject.SetActive(value: false);
				}
				continue;
			}
			string outOptionName = "";
			string outValueName = "";
			UserOption.GetOptionNameAndValueByEnumName(fixedOptions[i]._fixedOptionName, fixedOptions[i]._fixedOptionValue, out outOptionName, out outValueName);
			if (!_fixedOptionUnits[i].gameObject.activeSelf)
			{
				_fixedOptionUnits[i].gameObject.SetActive(value: true);
			}
			_fixedOptionUnits[i].SetData(outOptionName, outValueName);
		}
	}
}
