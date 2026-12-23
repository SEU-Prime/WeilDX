using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugDesignImageInfoSimple : MonoBehaviour
{
	private RawImage _image;

	private TextMeshProUGUI _fileNameText;

	private TextMeshProUGUI _imageSizeText;

	private TextMeshProUGUI _fileSizeText;

	private void Awake()
	{
		_image = base.transform.Find("Sprite/RawImage")?.GetComponent<RawImage>();
		_fileNameText = base.transform.Find("DataInfo/File Name")?.GetComponent<TextMeshProUGUI>();
		_imageSizeText = base.transform.Find("DataInfo/Pict Size")?.GetComponent<TextMeshProUGUI>();
		_fileSizeText = base.transform.Find("DataInfo/Volume Of Data")?.GetComponent<TextMeshProUGUI>();
	}

	public void SetData(Texture2D tex, string fileName, string fileSize, string imageSize)
	{
		if (tex != null)
		{
			if (_image != null)
			{
				_image.gameObject.SetActive(value: true);
				_image.texture = tex;
			}
			_fileNameText?.SetText(fileName);
			_imageSizeText?.SetText(imageSize);
			_fileSizeText?.SetText(fileSize);
		}
		else
		{
			if (_image != null)
			{
				_image.gameObject.SetActive(value: false);
			}
			_fileNameText?.SetText("");
			_imageSizeText?.SetText("");
			_fileSizeText?.SetText("");
		}
	}
}
