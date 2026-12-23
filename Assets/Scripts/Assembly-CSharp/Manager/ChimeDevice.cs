using System;
using System.Collections.Generic;
using System.Linq;
using ChimeLib.NET;
using UnityEngine;
using ZXing;
using ZXing.Common;
using ZXing.Multi.QrCode;

namespace Manager
{
	public class ChimeDevice : UsbCameraDevice
	{
		private QRCodeMultiReader _reader;

		private WebCamTexture _texture;

		private Color32[] _colors = new Color32[CameraManager.QrCameraParam.Height * CameraManager.QrCameraParam.Width];

		private Color32LuminanceSource _sourceCameraID = new Color32LuminanceSource(CameraManager.QrCameraParam.Width, CameraManager.QrCameraParam.Height);

		private int _counter;

		private static readonly Dictionary<DecodeHintType, object> DecodeHints = new Dictionary<DecodeHintType, object>
		{
			{
				DecodeHintType.TRY_HARDER,
				true
			},
			{
				DecodeHintType.POSSIBLE_FORMATS,
				new object[1] { BarcodeFormat.QR_CODE }
			},
			{
				DecodeHintType.CHARACTER_SET,
				"ISO-8859-1"
			}
		};

		public ChimeDevice(WebCamTexture texture)
		{
			_reader = new QRCodeMultiReader();
			_texture = texture;
		}

		public bool HasError()
		{
			return _texture == null;
		}

		public bool IsReady()
		{
			return _texture != null;
		}

		public void BeginScan()
		{
			if (_texture != null)
			{
				_texture.Play();
				_counter = 0;
			}
		}

		public void EndScan()
		{
			if (_texture != null)
			{
				_texture.Pause();
				_counter = 0;
			}
		}

		public void CancelScan()
		{
			EndScan();
		}

		public string[] GetDecodeStrings()
		{
			string[] result = null;
			try
			{
				if (_texture == null || !_texture.isPlaying)
				{
					return null;
				}
				if (_counter++ <= 3)
				{
					return null;
				}
				_texture.GetPixels32(_colors);
				_sourceCameraID.SetPixels(_colors);
				BinaryBitmap image = new BinaryBitmap(new HybridBinarizer(_sourceCameraID));
				result = _reader.decodeMultiple(image, DecodeHints)?.Select((Result x) => x.Text).ToArray();
			}
			catch (Exception)
			{
			}
			return result;
		}
	}
}
