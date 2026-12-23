using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NaviCharaDebugView : MonoBehaviour
{
	[SerializeField]
	private Transform _naviCharaRoot;

	[SerializeField]
	private TMP_Dropdown _naviCharaDropdown;

	[SerializeField]
	private Button _naviCharaButton;

	[SerializeField]
	private TMP_Dropdown _animationDropdown;

	[SerializeField]
	private Button _animationButton;

	[SerializeField]
	private Toggle _isClearToggle;

	private AssetManager _assetManager;

	private Animator[] _naviCharaAnimator;

	private void Awake()
	{
		_assetManager = new AssetManager(this);
		AssetManager.SetInstance(_assetManager);
	}

	private void Start()
	{
		Button.ButtonClickedEvent buttonClickedEvent = new Button.ButtonClickedEvent();
		buttonClickedEvent.AddListener(UpdateNaviChara);
		_naviCharaButton.onClick = buttonClickedEvent;
		Button.ButtonClickedEvent buttonClickedEvent2 = new Button.ButtonClickedEvent();
		buttonClickedEvent2.AddListener(PlayAnimation);
		_animationButton.onClick = buttonClickedEvent2;
		string[] files = Directory.GetFiles("", "*");
		List<TMP_Dropdown.OptionData> list = new List<TMP_Dropdown.OptionData>();
		for (int i = 0; i < files.Length; i++)
		{
			string fileName = Path.GetFileName(files[i]);
			string extension = Path.GetExtension(fileName);
			if (!(extension == ".meta") && !(extension == ".manifest"))
			{
				list.Add(new TMP_Dropdown.OptionData(fileName));
			}
		}
		_naviCharaDropdown.AddOptions(list);
	}

	public void UpdateNaviChara()
	{
		foreach (Transform item in _naviCharaRoot)
		{
			Object.Destroy(item.gameObject);
		}
		string text = _naviCharaDropdown.captionText.text;
		if (!(text == "---"))
		{
			string s = Regex.Replace(text, "[^0-9]", "");
			NavigationCharacter component = Object.Instantiate(_assetManager.GetNaviCharaPrefab(int.Parse(s)), _naviCharaRoot).GetComponent<NavigationCharacter>();
			_naviCharaAnimator = component.NaviAnimator;
			component.Play(NavigationAnime.Default, 0f);
			_animationDropdown.ClearOptions();
			AnimationClip[] animationClips = _naviCharaAnimator[0].runtimeAnimatorController.animationClips;
			List<TMP_Dropdown.OptionData> list = new List<TMP_Dropdown.OptionData>();
			for (int i = 0; i < animationClips.Length; i++)
			{
				string text2 = animationClips[i].name;
				list.Add(new TMP_Dropdown.OptionData(text2));
			}
			_animationDropdown.AddOptions(list);
		}
	}

	public void PlayAnimation()
	{
		string text = _animationDropdown.captionText.text;
		if (!(text == "---"))
		{
			bool isOn = _isClearToggle.isOn;
			for (int i = 0; i < _naviCharaAnimator.Length; i++)
			{
				_naviCharaAnimator[i].SetBool("IsClear", isOn);
				_naviCharaAnimator[i].Play(text);
			}
		}
	}
}
