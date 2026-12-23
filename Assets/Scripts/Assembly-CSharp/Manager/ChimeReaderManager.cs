using System.Collections.Generic;
using AMDaemon;
using ChimeLib.NET;
using MAI2.Util;
using MAI2System;
using UnityEngine;

namespace Manager
{
	public class ChimeReaderManager
	{
		public enum Result
		{
			None,
			NewChime,
			Done,
			Error
		}

		private enum State
		{
			First,
			Idle,
			DBAlive,
			Start,
			Polling,
			Confirm,
			Result,
			Cancel,
			Cancelling,
			Done
		}

		[SerializeField]
		private string GameID = "MAID";

		[SerializeField]
		private string KeychipID = "";

		private ChimeDevice _chimeDevice;

		[SerializeField]
		private string TitleKey = "";

		private bool _readFlag;

		private bool _enableFlag;

		private ChimeUnit _unit;

		private ChimeResult _readResult;

		private ChimeId _aimeId;

		private string _token;

		private ChimeErrorInfo _errorInfo;

		private int _isAccepted;

		private Result _result;
		private bool _simulation;
		private float _simTimer;

		private State currentState;

		public bool EnableFlag => _enableFlag;

		public WebCamTexture GetTexture()
		{
			return CameraManager.GetTexture(CameraManager.CameraTypeEnum.Chime);
		}

		public bool IsPlaying()
		{
			if (CameraManager.IsAvailableChimeCamera)
			{
				WebCamTexture texture = GetTexture();
				if (texture != null)
				{
					return texture.isPlaying;
				}
			}
			return false;
		}

		public void Play()
		{
			if (CameraManager.IsAvailableChimeCamera)
			{
				WebCamTexture texture = GetTexture();
				if (texture != null)
				{
					texture.Play();
				}
			}
		}

		public void PlayOnly()
		{
			if (CameraManager.IsAvailableChimeCamera)
			{
				WebCamTexture texture = GetTexture();
				if (texture != null)
				{
					texture.Play();
					texture.Pause();
				}
			}
		}

		public void Pause()
		{
			if (CameraManager.IsAvailableChimeCamera)
			{
				WebCamTexture texture = GetTexture();
				if (texture != null)
				{
					texture.Pause();
				}
			}
		}

		public void Stop()
		{
			if (CameraManager.IsAvailableChimeCamera)
			{
				WebCamTexture texture = GetTexture();
				if (texture != null)
				{
					texture.Pause();
				}
			}
		}

		public Result GetResult()
		{
			return _result;
		}

		public ChimeErrorCategory GetErrorCategory()
		{
			if (_errorInfo != null)
			{
				return _errorInfo.GetCategory();
			}
			return ChimeErrorCategory.None;
		}

		public string GetAccessCode()
		{
			return "";
		}

		public string GetOfflineIdString()
		{
			return "";
		}

		public ChimeId GetAimeId()
		{
			return _aimeId;
		}

		public string GetToken()
		{
			return _token;
		}

		public string GetSegaIdAuthKey()
		{
			return "";
		}

		public void StartDBAliveCheck()
		{
			#if UNITY_ANDROID || UNITY_IOS
			if (_simulation) return;
#endif
			Chime.Instance.StartDBAliveCheckStart();
			currentState = State.DBAlive;
		}

		public void EnableRead(bool flag)
		{
			#if UNITY_ANDROID || UNITY_IOS
			_enableFlag = flag;
			_readFlag = false;
			_readResult = null;
			_result = Result.None;
			_errorInfo = null;
			_unit = null;
			_aimeId = ChimeId.Zero();
			_token = "";
			_isAccepted = 0;
			currentState = State.First;
			_simTimer = 0f;
			return;
#endif
			Chime instance = Chime.Instance;
			if (instance.GetUnitCount() > 0)
			{
				instance.GetUnit().Cancel();
			}
			_readFlag = false;
			_enableFlag = flag;
			_readResult = null;
			_result = Result.None;
			_errorInfo = null;
			_unit = null;
			_aimeId = ChimeId.Zero();
			_token = "";
			_isAccepted = 0;
			currentState = State.First;
		}

		public void Initialize()
		{
			#if UNITY_ANDROID || UNITY_IOS
			_simulation = true;
			_simTimer = 0f;
			currentState = State.Idle;
			return;
#endif
			Chime.Create();
			List<ChimeErrorMessage> errorMessageTable = new List<ChimeErrorMessage>
			{
				new ChimeErrorMessage
				{
					id = ChimeErrorId.ReaderSetupFail,
					message = "失败扫描仪初始化"
				},
				new ChimeErrorMessage
				{
					id = ChimeErrorId.ReaderAccessFail,
					message = "失败扫描仪初始化"
				},
				new ChimeErrorMessage
				{
					id = ChimeErrorId.ReaderIncompatible,
					message = "扫描的ID不是\"舞萌DX\"的"
				},
				new ChimeErrorMessage
				{
					id = ChimeErrorId.DBResolveFail,
					message = "服务器访问错误"
				},
				new ChimeErrorMessage
				{
					id = ChimeErrorId.DBAccessTimeout,
					message = "服务器访问错误"
				},
				new ChimeErrorMessage
				{
					id = ChimeErrorId.DBAccessFail,
					message = "服务器访问错误"
				},
				new ChimeErrorMessage
				{
					id = ChimeErrorId.AimeIdInvalid,
					message = "扫描无效的ID"
				},
				new ChimeErrorMessage
				{
					id = ChimeErrorId.NoBoardInfo,
					message = "失败提取QR扫描仪"
				}
			};
			Chime.Instance.SetErrorMessageTable(errorMessageTable);
			Init();
		}

		public void Init()
		{
			KeychipID = AMDaemon.System.KeychipId.ShortValue;
			TitleKey = AMDaemon.System.GameId;
			WebCamTexture webCamTexture = null;
			webCamTexture = CameraManager.GetTexture(CameraManager.CameraTypeEnum.Chime);
			_chimeDevice = new ChimeDevice(webCamTexture);
			Chime.Instance.Init(GameID, KeychipID, _chimeDevice, TitleKey);
			Chime.Instance.SetDBAliveConnectPermission(flag: true);
			currentState = State.First;
		}

		public void Execute()
		{
			#if UNITY_ANDROID || UNITY_IOS
			if (_simulation)
			{
				if (_enableFlag && _result == Result.None)
				{
					_simTimer += Time.unscaledDeltaTime;
					if (_simTimer >= 0.5f)
					{
						_aimeId = ChimeId.Make(10000000u);
						_token = "";
						_result = Result.Done;
					}
				}
				return;
			}
#endif
			Chime instance = Chime.Instance;
			instance.Execute();
			switch (currentState)
			{
			case State.First:
				if (Core.IsReady && instance.GetUnitCount() > 0)
				{
					_unit = instance.GetUnit();
					_readResult = null;
					_aimeId = ChimeId.Zero();
					_token = "";
					_errorInfo = null;
					_isAccepted = 0;
					currentState = State.Idle;
					ChimeErrorInfo errorInfo = _unit.GetErrorInfo();
					if (_unit.HasError() && errorInfo.GetCategory() == ChimeErrorCategory.Fatal)
					{
						Singleton<OperationManager>.Instance.IsAliveAimeReader = false;
					}
				}
				break;
			case State.Idle:
				if (_enableFlag && _unit.Start(ChimeCommand.Scan))
				{
					currentState = State.Polling;
					_readFlag = true;
				}
				break;
			case State.DBAlive:
				if (!instance.IsDBAliveCheckBusy())
				{
					currentState = State.First;
				}
				break;
			case State.Polling:
				if (_unit.IsBusy())
				{
					_unit.HasConfirm();
				}
				else
				{
					currentState = State.Result;
				}
				break;
			case State.Confirm:
				if (_isAccepted == 1)
				{
					_isAccepted = 0;
					_unit.AcceptConfirm();
					currentState = State.Polling;
				}
				else if (_isAccepted == 2)
				{
					currentState = State.Cancel;
				}
				break;
			case State.Cancel:
				if (_unit.Cancel())
				{
					currentState = State.Cancelling;
				}
				else
				{
					currentState = State.Polling;
				}
				break;
			case State.Cancelling:
				if (!_unit.IsBusy())
				{
					_result = Result.Error;
					currentState = State.First;
				}
				break;
			case State.Result:
				if (_unit.HasError())
				{
					_errorInfo = _unit.GetErrorInfo();
					if (_errorInfo.GetCategory() != ChimeErrorCategory.Warning)
					{
						_errorInfo.GetCategory();
						_ = 2;
					}
					_result = Result.Error;
				}
				if (_unit.HasResult())
				{
					_readResult = _unit.GetResult();
					_aimeId = _readResult.GetChimeId();
					_token = _readResult.GetToken();
					if (!_aimeId.IsValid())
					{
						_result = Result.Error;
					}
					else
					{
						_result = Result.Done;
					}
				}
				currentState = State.Done;
				break;
			case State.Start:
			case State.Done:
				break;
			}
		}

		private void OnDestroy()
		{
			EnableRead(flag: false);
			#if UNITY_ANDROID || UNITY_IOS
			if (_simulation) return;
#endif
			Chime.Destroy();
		}

		public bool AdvCheck()
		{
			#if UNITY_ANDROID || UNITY_IOS
			if (_simulation) return _enableFlag;
#endif
			if (_readResult != null || currentState == State.Confirm)
			{
				return true;
			}
			return false;
		}

		public bool AnyRead()
		{
			#if UNITY_ANDROID || UNITY_IOS
			if (_simulation) return _enableFlag && _result != Result.None;
#endif
			if (_unit != null && _unit.GetResult().Valid() && _enableFlag && _readFlag && (_unit.GetResult().GetChimeId().IsValid() || (_unit.HasError() && currentState != 0 && currentState != State.Idle)))
			{
				return true;
			}
			if (Singleton<SystemConfig>.Instance.config.IsDummyChime)
			{
				return true;
			}
			return false;
		}

		public void Confirm(bool flag)
		{
			if (flag)
			{
				_isAccepted = 1;
			}
			else
			{
				_isAccepted = 2;
			}
		}

		public bool IsPollingState()
		{
			return currentState == State.Polling;
		}

		public void BeginPlay()
		{
			#if UNITY_ANDROID || UNITY_IOS
			if (_simulation) return;
#endif
			Chime.Instance.BeginPlay();
		}

		public void EndPlay()
		{
			#if UNITY_ANDROID || UNITY_IOS
			if (_simulation) return;
#endif
			Chime.Instance.EndPlay();
		}
	}
}
