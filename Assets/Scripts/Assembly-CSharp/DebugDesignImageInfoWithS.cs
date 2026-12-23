using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugDesignImageInfoWithS : MonoBehaviour
{
	private RawImage _mainImage;

	private TextMeshProUGUI _fileNameText;

	private TextMeshProUGUI _imageSizeText;

	private TextMeshProUGUI _fileSizeText;

	private RawImage _subImage;

	private TextMeshProUGUI _fileNameTextSub;

	private TextMeshProUGUI _imageSizeTextSub;

	private TextMeshProUGUI _fileSizeTextSub;

	private void Awake()
	{
		_mainImage = base.transform.Find("Sprite_Normal/RawImage")?.GetComponent<RawImage>();
		_fileNameText = base.transform.Find("DataInfo_Normal/File Name")?.GetComponent<TextMeshProUGUI>();
		_imageSizeText = base.transform.Find("DataInfo_Normal/Pict Size")?.GetComponent<TextMeshProUGUI>();
		_fileSizeText = base.transform.Find("DataInfo_Normal/Volume Of Data")?.GetComponent<TextMeshProUGUI>();
		_subImage = base.transform.Find("Sprite_S/RawImage_S")?.GetComponent<RawImage>();
		_fileNameTextSub = base.transform.Find("DataInfo_S/File Name")?.GetComponent<TextMeshProUGUI>();
		_imageSizeTextSub = base.transform.Find("DataInfo_S/Pict Size")?.GetComponent<TextMeshProUGUI>();
		_fileSizeTextSub = base.transform.Find("DataInfo_S/Volume Of Data")?.GetComponent<TextMeshProUGUI>();
	}

	public void SetData(Texture2D tex, string fileName, string fileSize, string imageSize)
	{
		if (tex != null)
		{
			if (_mainImage != null)
			{
				_mainImage?.gameObject.SetActive(value: true);
				_mainImage.texture = tex;
			}
			_fileNameText?.SetText(fileName);
			_imageSizeText?.SetText(imageSize);
			_fileSizeText?.SetText(fileSize);
		}
		else
		{
			if (_mainImage != null)
			{
				_mainImage.gameObject.SetActive(value: false);
			}
			_fileNameText?.SetText("");
			_imageSizeText?.SetText("");
			_fileSizeText?.SetText("");
		}
	}

	public void SetDataSub(Texture2D tex, string fileName, string fileSize, string imageSize)
	{
		if (tex != null)
		{
			if (_subImage != null)
			{
				_subImage.gameObject.SetActive(value: true);
				_subImage.texture = tex;
			}
			_fileNameTextSub?.SetText(fileName);
			_imageSizeTextSub?.SetText(imageSize);
			_fileSizeTextSub?.SetText(fileSize);
		}
		else
		{
			if (_subImage != null)
			{
				_subImage.gameObject.SetActive(value: false);
			}
			_fileNameTextSub?.SetText("");
			_imageSizeTextSub?.SetText("");
			_fileSizeTextSub?.SetText("");
		}
	}
}
