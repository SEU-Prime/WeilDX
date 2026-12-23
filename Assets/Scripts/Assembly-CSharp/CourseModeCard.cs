using DB;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Util;

public class CourseModeCard : MonoBehaviour
{
	[SerializeField]
	private Image _image;

	[SerializeField]
	private GameObject _daniBG;

	[SerializeField]
	private GameObject _sinDaniBG;

	[SerializeField]
	private GameObject _randomBG;

	[SerializeField]
	private Animator _anim;

	[SerializeField]
	[Header("DBテキスト")]
	private TextMeshProUGUI[] _modeText;

	[SerializeField]
	[Header("背景色関連")]
	private ImageColorGroup _backgroundColorGroup;

	public void Prepare(Sprite sprite, int mode)
	{
		if (_image != null)
		{
			_image.sprite = sprite;
		}
		if (_daniBG != null && _sinDaniBG != null && _sinDaniBG != null)
		{
			switch (mode)
			{
			case 1:
				_daniBG.SetActive(value: true);
				_sinDaniBG.SetActive(value: false);
				_randomBG.SetActive(value: false);
				break;
			case 2:
				_daniBG.SetActive(value: false);
				_sinDaniBG.SetActive(value: true);
				_randomBG.SetActive(value: false);
				break;
			case 3:
				_daniBG.SetActive(value: false);
				_sinDaniBG.SetActive(value: false);
				_randomBG.SetActive(value: true);
				break;
			}
		}
		if (_modeText != null && _modeText.Length == 3)
		{
			if (base.name.Equals("UI_DNM_CategoryBase_Main(Clone)"))
			{
				_modeText[0].text = CommonMessageID.CourseModeDani.GetName();
				_modeText[1].text = CommonMessageID.CourseModeShinDani.GetName();
				_modeText[2].text = CommonMessageID.CourseModeRandom.GetName();
			}
			else if (base.name.Equals("UI_DNM_Tab_MiniBase(Clone)"))
			{
				Safe.ReadonlySortedDictionary<int, CourseModeData> courseModes = Singleton<DataManager>.Instance.GetCourseModes();
				_modeText[0].text = courseModes[1].name.str;
				_modeText[1].text = courseModes[2].name.str;
				_modeText[2].text = courseModes[3].name.str;
			}
		}
		int color = 0;
		switch (mode)
		{
		case 1:
			color = 0;
			break;
		case 2:
			color = 1;
			break;
		case 3:
			color = 2;
			break;
		}
		if (_backgroundColorGroup != null)
		{
			_backgroundColorGroup.SetColor(color);
		}
	}

	public void SetPlayAnim(string animName)
	{
		if (_anim != null)
		{
			_anim.Play(animName);
		}
	}

	public void Prepare(CourseModeCardData data)
	{
		Prepare(data._sprite, data._courseMode);
	}
}
