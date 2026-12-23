using DB;
using TMPro;
using UI;
using UnityEngine;

public class Trial2pInfo : MonoBehaviour
{
	[SerializeField]
	[Header("DBテキスト")]
	private TextMeshProUGUI _infoText;

	[SerializeField]
	private TextMeshProUGUI _chara02Text;

	[SerializeField]
	private TextMeshProUGUI _chara03Text;

	[SerializeField]
	private MultipleImage _baseLineImage;

	[SerializeField]
	private MultipleImage _titleImage;

	private Animator _anim;

	private bool _isView;

	public void Initialize()
	{
		base.gameObject.SetActive(value: false);
		_anim = base.gameObject.GetComponent<Animator>();
		_infoText.text = CommonMessageID.TrialInfo.GetName();
		_chara02Text.text = CommonMessageID.TrialMessage02.GetName();
		_chara03Text.text = CommonMessageID.TrialMessage01.GetName();
	}

	public void FadeIn(int index)
	{
		_baseLineImage.ChangeSprite(index);
		_titleImage.ChangeSprite(index);
		if (!_isView)
		{
			base.gameObject.SetActive(value: true);
			_anim.Play("In");
			_isView = true;
		}
	}

	public void FadeOut()
	{
		if (_isView)
		{
			_anim.Play("Out");
			_isView = false;
		}
	}
}
