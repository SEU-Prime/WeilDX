using TMPro;
using UnityEngine;

namespace Monitor.DesignDebugView
{
	public class DesignDebugViewMonitor : MonitorBase
	{
		[SerializeField]
		private DebugDesignImageInfoSimple[] _mainView;

		[SerializeField]
		private DebugDesignImageInfoSimple[] _subView;

		[SerializeField]
		private DebugDesignImageInfoWithS[] _multiView;

		[SerializeField]
		private DebugDesignButtonSimple[] _changeButton;

		[SerializeField]
		private TextMeshProUGUI _nowCount;

		[SerializeField]
		private TextMeshProUGUI _totalCount;

		public override void Initialize(int monIndex, bool active)
		{
			base.Initialize(monIndex, active);
			DebugDesignImageInfoSimple[] mainView = _mainView;
			for (int i = 0; i < mainView.Length; i++)
			{
				mainView[i]?.gameObject.SetActive(value: false);
			}
			if (_mainView.Length != 0)
			{
				_mainView[0]?.gameObject.SetActive(value: true);
			}
			mainView = _subView;
			for (int i = 0; i < mainView.Length; i++)
			{
				mainView[i]?.gameObject.SetActive(value: false);
			}
			if (_subView.Length != 0)
			{
				_subView[0]?.gameObject.SetActive(value: true);
			}
			DebugDesignImageInfoWithS[] multiView = _multiView;
			for (int i = 0; i < multiView.Length; i++)
			{
				multiView[i]?.gameObject.SetActive(value: false);
			}
			if (_multiView.Length != 0)
			{
				_multiView[0]?.gameObject.SetActive(value: true);
			}
			int num = 0;
			DebugDesignButtonSimple[] changeButton = _changeButton;
			for (int i = 0; i < changeButton.Length; i++)
			{
				changeButton[i]?.SetListenerIndex(num);
				num++;
			}
		}

		public override void ViewUpdate()
		{
		}

		public void SetData(int categoryIndex, Texture2D tex, string fileName, string fileSize, string imageSize)
		{
			if (categoryIndex < _mainView.Length)
			{
				_mainView[categoryIndex]?.SetData(tex, fileName, fileSize, imageSize);
			}
			if (categoryIndex < _multiView.Length)
			{
				_multiView[categoryIndex]?.SetData(tex, fileName, fileSize, imageSize);
			}
		}

		public void SetDataSub(int categoryIndex, Texture2D tex, string fileName, string fileSize, string imageSize)
		{
			if (categoryIndex < _subView.Length)
			{
				_subView[categoryIndex]?.SetData(tex, fileName, fileSize, imageSize);
			}
			if (categoryIndex < _multiView.Length)
			{
				_multiView[categoryIndex]?.SetDataSub(tex, fileName, fileSize, imageSize);
			}
		}

		public void SetView(int index)
		{
			_mainView[index]?.gameObject.SetActive(value: true);
			_subView[index]?.gameObject.SetActive(value: true);
			_multiView[index]?.gameObject.SetActive(value: true);
		}

		public void SetHide(int index)
		{
			_mainView[index]?.gameObject.SetActive(value: false);
			_subView[index]?.gameObject.SetActive(value: false);
			_multiView[index]?.gameObject.SetActive(value: false);
		}

		public void SetCount(int nowCount, int totalCount)
		{
			_nowCount.SetText(nowCount.ToString());
			_totalCount.SetText(totalCount.ToString());
		}

		public int GetChangeButton()
		{
			int result = -1;
			DebugDesignButtonSimple[] changeButton = _changeButton;
			for (int i = 0; i < changeButton.Length; i++)
			{
				int pushIndex = changeButton[i].getPushIndex();
				if (pushIndex != -1)
				{
					result = pushIndex;
				}
			}
			return result;
		}

		public void SetButtonColor(int noChangeIndex)
		{
			DebugDesignButtonSimple[] changeButton = _changeButton;
			for (int i = 0; i < changeButton.Length; i++)
			{
				changeButton[i].SetNormalColor(noChangeIndex);
			}
		}
	}
}
