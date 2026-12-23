using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

public class RandomMojibakeText : MonoBehaviour
{
	private TextMeshProUGUI _titleText;

	private CustomTextScroll _titleTextScroll;

	private WaitForSeconds _delay;

	private Encoding shiftJisEncoding;

	private int _textByteCount;

	private StringBuilder _builder;

	public void initialize(CustomTextScroll customText, int textByteCount = 20, bool isRandomAnim = true)
	{
		StopAllCoroutines();
		_titleTextScroll = customText;
		_textByteCount = textByteCount;
		_delay = new WaitForSeconds(0.08f);
		_titleTextScroll.SetData(GetRandomMojibakeText());
		if (isRandomAnim)
		{
			StartCoroutine(UpdateText());
		}
	}

	public void initialize(TextMeshProUGUI text, int textByteCount = 20, bool isRandomAnim = true)
	{
		StopAllCoroutines();
		_titleText = text;
		_textByteCount = textByteCount;
		_delay = new WaitForSeconds(0.08f);
		_titleText.SetText(GetRandomMojibakeText());
		if (isRandomAnim)
		{
			StartCoroutine(UpdateText());
		}
	}

	private IEnumerator UpdateText()
	{
		while (true)
		{
			yield return _delay;
			if (_titleTextScroll != null)
			{
				_titleTextScroll.SetData(GetRandomMojibakeText());
				_titleTextScroll.ResetPosition();
				continue;
			}
			if (_titleText != null)
			{
				_titleText.SetText(GetRandomMojibakeText());
				continue;
			}
			break;
		}
	}

	public string GetRandomMojibakeText()
	{
		if (shiftJisEncoding == null)
		{
			shiftJisEncoding = Encoding.GetEncoding("Shift-JIS");
		}
		if (_builder == null)
		{
			_builder = new StringBuilder();
		}
		_builder.Clear();
		for (int i = 0; i < 15; i++)
		{
			int index = Random.Range(0, "あいうえおかきくけこさしすせそたちつてとなにぬねのはひふへほまみむめもやゆよん".Length);
			_builder.Append("あいうえおかきくけこさしすせそたちつてとなにぬねのはひふへほまみむめもやゆよん"[index]);
		}
		string s = _builder.ToString();
		byte[] bytes = Encoding.Default.GetBytes(s);
		return shiftJisEncoding.GetString(bytes, 0, _textByteCount);
	}
}
