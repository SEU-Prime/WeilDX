using System;
using System.Diagnostics;
using ChimeLib.NET;
using DB;
using MAI2.Util;
using MAI2System;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Util;

namespace Monitor.TestMode.SubSequence
{
	public class TestModePageCameraTest : TestModePage
	{
		private enum State
		{
			Start,
			Initialize,
			Proc,
			Finish
		}

		private enum Status
		{
			NA,
			None,
			BAD,
			Warn,
			WarnBad,
			OK
		}

		private enum CardType
		{
			NA,
			Unknown,
			Normal,
			End
		}

		private struct Unit
		{
			public int _index;

			public Status _cameraStatus;

			public Status _readStatus;

			public CardType _readResult;
		}

		public const float InitTime = 20f;

		private State _state;

		protected Stopwatch Timer = new Stopwatch();

		private bool _isTimeOut;

		private int _counter;

		private readonly RawImage[] _camIDImages = new RawImage[2];

		private TextMeshProUGUI _textProgress;

		private readonly TextMeshProUGUI[] _textCameraStatus = new TextMeshProUGUI[2];

		private readonly TextMeshProUGUI[] _textCameraIDs = new TextMeshProUGUI[2];

		private readonly TextMeshProUGUI[] _textStatus = new TextMeshProUGUI[2];

		private Unit[] _units = new Unit[2];

		private const string NoneString = "";

		private const string InvalidString = "-----";

		private const string InvalidUnknown = "未知";

		private const string ScanningString = "扫描";

		protected override void OnCreate()
		{
			base.OnCreate();
			Transform transform = base.transform;
			_camIDImages[0] = transform.Find("ImageLeft").GetComponent<RawImage>();
			Vector3 localScale = _camIDImages[0].transform.localScale;
			localScale.x = 0f - Mathf.Abs(localScale.x);
			_camIDImages[0].transform.localScale = localScale;
			_camIDImages[1] = transform.Find("ImagePhoto").GetComponent<RawImage>();
			_textProgress = transform.Find("LabelCameraView").Find("Progress").GetComponent<TextMeshProUGUI>();
			Transform transform2 = transform.Find("LabelCameraStatus");
			_textCameraStatus[0] = transform2.Find("Status0").GetComponent<TextMeshProUGUI>();
			_textCameraStatus[1] = transform2.Find("Status2").GetComponent<TextMeshProUGUI>();
			Transform transform3 = transform.Find("LabelCodeReader");
			_textCameraIDs[0] = transform3.Find("ID0").GetComponent<TextMeshProUGUI>();
			_textCameraIDs[1] = transform3.Find("ID2").GetComponent<TextMeshProUGUI>();
			Transform transform4 = transform.Find("LabelStatus");
			_textStatus[0] = transform4.Find("Status0").GetComponent<TextMeshProUGUI>();
			_textStatus[1] = transform4.Find("Status2").GetComponent<TextMeshProUGUI>();
			for (int i = 0; i < 2; i++)
			{
				_textCameraStatus[i].text = string.Empty;
				_textCameraIDs[i].text = "-----";
				_textStatus[i].text = "-----";
				_units[i]._index = i;
			}
			_state = State.Start;
			_textProgress.text = string.Empty;
			Timer.Restart();
		}

		protected override void OnUpdate()
		{
			switch (_state)
			{
			case State.Start:
				ProcInit();
				break;
			case State.Initialize:
				_textProgress.text = (Utility.isBlinkDisp(Timer) ? TestmodeCameraID.CameraInit.GetName() : string.Empty);
				if (CameraManager.IsReady)
				{
					ProcInitializeEnd();
				}
				break;
			case State.Proc:
				UpdateCameraStatus();
				UpdateText();
				break;
			case State.Finish:
				break;
			}
		}

		protected override void Destroy()
		{
			for (int i = 0; i < 2; i++)
			{
				_camIDImages[i].texture = null;
			}
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.AimeReader.EnableRead(flag: false);
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.AimeReader.Stop();
			WebCamManager.Stop();
		}

		private void ProcInit()
		{
			_textProgress.text = string.Empty;
			_state = State.Initialize;
			CameraManager.Initialize(this);
			WebCamManager.Reset();
			WebCamManager.Initialize(this);
		}

		private void ProcInitializeEnd()
		{
			SetCameraTextures();
			_textProgress.text = string.Empty;
			_state = State.Proc;
			WebCamManager.Play();
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.AimeReader.Init();
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.AimeReader.Play();
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.AimeReader.EnableRead(flag: true);
			_counter = 0;
		}

		private void SetCameraTextures()
		{
			for (int i = 0; i < 2; i++)
			{
				_camIDImages[i].texture = CameraManager.GetTexture((CameraManager.CameraTypeEnum)i);
			}
		}

		private void UpdateCameraStatus()
		{
			if (!CameraManager.IsAvailableChimeCamera)
			{
				_units[0]._cameraStatus = Status.BAD;
				_units[0]._readStatus = Status.NA;
				_units[0]._readResult = CardType.NA;
			}
			else
			{
				_units[0]._cameraStatus = Status.OK;
				if (Chime.Instance.IsDBAlive())
				{
					if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.AimeReader.IsPollingState())
					{
						_units[0]._readStatus = Status.None;
					}
					else if (SingletonStateMachine<AmManager, AmManager.EState>.Instance.AimeReader.GetAimeId().IsValid())
					{
						_units[0]._readStatus = Status.OK;
					}
					else
					{
						_units[0]._readStatus = Status.BAD;
					}
				}
				else
				{
					_units[0]._readStatus = Status.NA;
				}
				_units[0]._readResult = CardType.NA;
			}
			if (!WebCamManager.IsAvailableCamera())
			{
				_units[1]._cameraStatus = Status.BAD;
				_units[1]._readStatus = Status.NA;
				_units[1]._readResult = CardType.NA;
			}
			else
			{
				_units[1]._cameraStatus = Status.OK;
				_units[1]._readStatus = Status.NA;
				_units[1]._readResult = CardType.NA;
			}
		}

		private void UpdateText()
		{
			for (int i = 0; i < 2; i++)
			{
				if (Status.OK == _units[i]._cameraStatus || Status.Warn == _units[i]._cameraStatus)
				{
					_textCameraStatus[i].text = ((_units[i]._cameraStatus == Status.OK) ? ConstParameter.TestString_Good : ConstParameter.TestString_Warn);
					switch (_units[i]._index)
					{
					case 0:
						_textCameraIDs[i].text = TestmodeCameraID.LeftCamera.GetName();
						break;
					case 1:
						_textCameraIDs[i].text = TestmodeCameraID.PhotoCamera.GetName();
						break;
					default:
						_textCameraIDs[i].text = "未知";
						break;
					}
				}
				else if (Status.WarnBad == _units[i]._cameraStatus)
				{
					_textCameraStatus[i].text = ConstParameter.TestString_Warn;
					_textCameraIDs[i].text = "未知";
				}
				else
				{
					_textCameraStatus[i].text = ConstParameter.TestString_Bad;
					_textCameraIDs[i].text = "未知";
				}
				switch (_units[i]._readStatus)
				{
				case Status.NA:
					if (i == 1)
					{
						_textStatus[i].text = "";
					}
					else if (_counter++ <= 5)
					{
						_textStatus[i].text = "-----";
					}
					else
					{
						_textStatus[i].text = ConstParameter.TestString_NA;
					}
					break;
				case Status.None:
					if (i == 1)
					{
						_textStatus[i].text = "-----";
					}
					else if (_counter++ <= 5)
					{
						_textStatus[i].text = "-----";
					}
					else
					{
						_textStatus[i].text = (Utility.isBlinkDisp(Timer) ? "扫描" : "");
					}
					break;
				case Status.BAD:
					_textStatus[i].text = ConstParameter.TestString_Bad;
					break;
				default:
					_textStatus[i].text = ConstParameter.TestString_Good;
					break;
				}
			}
		}

		protected override string GetLabelString(int index)
		{
			return ((TestmodeCameraID)Enum.Parse(typeof(TestmodeCameraID), GetLabelName(index))).GetName();
		}

		protected override string GetTitleString(int index)
		{
			return ((TestmodeCameraID)Enum.Parse(typeof(TestmodeCameraID), GetTitleName(index))).GetName();
		}
	}
}
