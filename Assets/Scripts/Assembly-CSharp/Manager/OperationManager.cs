using System;
using System.Collections.Generic;
using System.Net;
using AMDaemon;
using AMDaemon.Allnet;
using ChimeLib.NET;
using IO;
using MAI2.Util;
using Manager.Operation;
using Net;
using Net.Packet;
using Net.VO.Mai2;
using UnityEngine;

namespace Manager
{
	public class OperationManager : Singleton<OperationManager>
	{
		public enum NetStatus
		{
			Offline,
			LimitedOnline,
			Online
		}

		public enum State
		{
			CheckAuth,
			Download,
			Upload,
			Idle
		}

		private readonly Mode<OperationManager, State> _mode;

		private readonly OperationData _downloadData;

		private readonly OperationData _operationData;

		private readonly DataUploader _dataUploader;

		private readonly DataDownloaderMai2 _dataDownloader;

		private readonly Dictionary<ulong, CookieContainer> _cookie;

		private readonly Dictionary<ulong, string> _token;

		private readonly MaintenanceTimer _maintenanceTimer;

		private readonly SegaBootTimer _segaBootTimer;

		private readonly ClosingTimer _closingTimer;

		private CoinBlocker.Mode _coinBlockerMode;

		private bool _coinBlockerFlag;

		private bool _isUnitTest;

		public bool IsAliveAimeReader = true;

		public bool AutomaticDownload
		{
			set
			{
				_dataDownloader.AutomaticDownload = value;
			}
		}

		public bool IsAuthGood { get; private set; }

		public bool IsAliveAime
		{
			get
			{
				if (IsAliveAimeReader)
				{
					return IsAliveAimeServer;
				}
				return false;
			}
		}

		public bool IsAliveAimeServer => Chime.Instance != null && Chime.Instance.IsDBAlive();

		public bool IsAliveServer => _dataDownloader.IsOnline;

		public bool IsHttpConnection { get; private set; }

		public bool WasDownloadSuccessOnce => _dataDownloader.WasDownloadSuccessOnce;

		public NetStatus NetIconStatus
		{
			get
			{
				if (!IsAliveServer || !IsAliveAime || !WasDownloadSuccessOnce)
				{
					return NetStatus.Offline;
				}
				return NetStatus.Online;
			}
		}

		public string MovieServerUri { get; set; }

		public ShopInfomation ShopData { get; }

		public OperationManager()
		{
			IsAuthGood = false;
			_mode = new Mode<OperationManager, State>(this);
			_downloadData = new OperationData();
			_operationData = new OperationData();
			_dataUploader = new DataUploader();
			_dataDownloader = new DataDownloaderMai2();
			ShopData = new ShopInfomation();
			_cookie = new Dictionary<ulong, CookieContainer>();
			_token = new Dictionary<ulong, string>();
			_maintenanceTimer = new MaintenanceTimer();
			_closingTimer = new ClosingTimer();
			_segaBootTimer = new SegaBootTimer();
		}

		public void Initialize(bool isUnitTest = false)
		{
			_mode.set(State.CheckAuth);
			_isUnitTest = isUnitTest;
			if (!_isUnitTest)
			{
				_maintenanceTimer.Initialize();
				_closingTimer.Initialize();
			}
		}

		public void Terminate()
		{
			if (!_isUnitTest)
			{
				_maintenanceTimer.Terminate();
				_closingTimer.Terminate();
			}
		}

		public void Execute()
		{
			_mode.update();
			_dataUploader.Execute();
			_dataDownloader.Execute();
			if (!_isUnitTest)
			{
				_maintenanceTimer.Execute();
				_closingTimer.Execute();
				MonitorTimersState();
			}
			_segaBootTimer.Execute();
		}

		public void OnPacketFinish(PacketStatus status)
		{
			if (status == PacketStatus.ErrorDecodeResponse || status == PacketStatus.Ok)
			{
				_dataDownloader?.NotifyOnline();
			}
			else
			{
				_dataDownloader?.NotifyOffline();
			}
		}

		public void StartTest()
		{
			if (IsAuthGood)
			{
				_dataDownloader?.Start(isNetworkTest: true);
			}
		}

		public void UpdateGamePeriod()
		{
			if (_downloadData.IsUpdate)
			{
				_operationData.GameSetting = _downloadData.GameSetting;
				_operationData.GameRankings = _downloadData.GameRankings;
				_operationData.GameEvents = _downloadData.GameEvents;
				_operationData.GameTournamentInfos = _downloadData.GameTournamentInfos;
				_operationData.GameCharges = _downloadData.GameCharges;
				_operationData.GameNgMusicIds = _downloadData.GameNgMusicIds;
				_operationData.GameWeeklyData = _downloadData.GameWeeklyData;
				_operationData.GameKaleidxScopes = _downloadData.GameKaleidxScopes;
				_operationData.GameFestaResponseResult = _downloadData.GameFestaResponseResult;
				_operationData.PlaceCircleResponseResult = _downloadData.PlaceCircleResponseResult;
				UnityEngine.Debug.LogWarning("NetConfig <- GameSetting");
				NetConfig.TimeOutInMSec = ((_operationData.GameSetting.packetTimeout != 0) ? _operationData.GameSetting.packetTimeout : 10000);
				NetConfig.TimeOutInMSecLong = ((_operationData.GameSetting.packetTimeoutLong != 0) ? _operationData.GameSetting.packetTimeoutLong : 60000);
				NetConfig.MaxRetry = ((_operationData.GameSetting.packetRetryCount != 0) ? _operationData.GameSetting.packetRetryCount : 3);
				NetConfig.TimeOutMSecToErrorWithDownload = ((_operationData.GameSetting.userDataDlErrTimeout != 0) ? _operationData.GameSetting.userDataDlErrTimeout : 180000);
				NetConfig.RetryCountToErrorWithDownload = ((_operationData.GameSetting.userDataDlErrRetryCount != 0) ? _operationData.GameSetting.userDataDlErrRetryCount : 5000);
				NetConfig.RetryCountToErrorWithSamePacket = ((_operationData.GameSetting.userDataDlErrSamePacketRetryCount != 0) ? _operationData.GameSetting.userDataDlErrSamePacketRetryCount : 1000);
				NetConfig.TimeOutMSecToSkipWithUpload = ((_operationData.GameSetting.userDataUpSkipTimeout != 0) ? _operationData.GameSetting.userDataUpSkipTimeout : 60000);
				NetConfig.RetryCountToSkipWithUpload = ((_operationData.GameSetting.userDataUpSkipRetryCount != 0) ? _operationData.GameSetting.userDataUpSkipRetryCount : 1000);
				NetConfig.MaxRecreate = ((_operationData.GameSetting.packetRecreateCount != 0) ? _operationData.GameSetting.packetRecreateCount : 0);
				_downloadData.IsUpdate = false;
			}
		}

		public void DownloadMusicScore()
		{
			if (IsAuthGood)
			{
				_dataDownloader.DownloadMusicScore();
			}
		}

		private void CheckAuth_Proc()
		{
			if (Core.IsReady && Auth.IsGood)
			{
				IsAuthGood = true;
				if (Auth.GameServerUri.Substring(0, 5).Equals("http:"))
				{
					IsHttpConnection = true;
				}
				else
				{
					IsHttpConnection = false;
				}
				_operationData.ServerUri = Auth.GameServerUri;
				ShopData.ShopName = Auth.LocationName;
				ShopData.ShopNickName = string.Join("", Auth.LocationNicknames);
				ShopData.RegionCode = Auth.RegionCode;
				ShopData.LocationId = Auth.LocationId;
				ShopData.CountryCode = Auth.CountryCode;
				if (ShopData.LocationId == 0)
				{
					UnityEngine.Debug.LogError("認証OKだが、店舗IDが0なのでオフライン扱い(IsAuthGood=false)にします");
					IsAuthGood = false;
				}
				else
				{
					_mode.set((!_isUnitTest) ? State.Download : State.Idle);
				}
			}
		}

		private void Download_Init()
		{
			_dataDownloader.Start(isNetworkTest: false);
		}

		private void Download_Proc()
		{
			if (CheckUpdateDownloadData())
			{
				_mode.set(State.Upload);
			}
		}

		private void Upload_Init()
		{
			if (!_dataUploader.Start())
			{
				_mode.set(State.Idle);
			}
		}

		private void Upload_Proc()
		{
			if (_dataUploader.IsFinished)
			{
				_mode.set(State.Idle);
			}
		}

		private void Idle_Proc()
		{
			CheckUpdateDownloadData();
		}

		private bool CheckUpdateDownloadData()
		{
			if (_dataDownloader == null)
			{
				return false;
			}
			if (_dataDownloader.OperationData == null)
			{
				return false;
			}
			if (_dataDownloader.OperationData.GameSetting.rebootStartTime == null)
			{
				return false;
			}
			if (_dataDownloader.OperationData.GameSetting.rebootEndTime == null)
			{
				return false;
			}
			if (!_dataDownloader.OperationData.IsUpdate)
			{
				return false;
			}
			_dataDownloader.OperationData.IsUpdate = false;
			_downloadData.IsDumpUpload = _dataDownloader.OperationData.IsDumpUpload;
			_downloadData.IsAou = _dataDownloader.OperationData.IsAou;
			_downloadData.GameSetting = _dataDownloader.OperationData.GameSetting;
			_downloadData.GameRankings = _dataDownloader.OperationData.GameRankings;
			_downloadData.GameEvents = _dataDownloader.OperationData.GameEvents;
			_downloadData.GameTournamentInfos = _dataDownloader.OperationData.GameTournamentInfos;
			_downloadData.GameCharges = _dataDownloader.OperationData.GameCharges;
			_downloadData.GameNgMusicIds = _dataDownloader.OperationData.GameNgMusicIds;
			_downloadData.GameWeeklyData = _dataDownloader.OperationData.GameWeeklyData;
			_downloadData.GameKaleidxScopes = _dataDownloader.OperationData.GameKaleidxScopes;
			_downloadData.GameFestaResponseResult = _dataDownloader.OperationData.GameFestaResponseResult;
			_downloadData.PlaceCircleResponseResult = _dataDownloader.OperationData.PlaceCircleResponseResult;
			_downloadData.IsUpdate = true;
			_operationData.IsDumpUpload = _downloadData.IsDumpUpload;
			_operationData.IsAou = _downloadData.IsAou;
			_operationData.RebootInterval = _downloadData.GameSetting.rebootInterval;
			_segaBootTimer.SetRebootInterval(_operationData.RebootInterval);
			_operationData.GameSetting.pingDisable = _downloadData.GameSetting.pingDisable;
			try
			{
				_maintenanceTimer.SetMaintenanceTime(DateTime.Parse(_downloadData.GameSetting.rebootStartTime), DateTime.Parse(_downloadData.GameSetting.rebootEndTime));
			}
			catch
			{
				return false;
			}
			return true;
		}

		private void MonitorTimersState()
		{
			if (MechaManager.CoinBlocker != null)
			{
				MechaManager.CoinBlocker.mode = _coinBlockerMode;
				MechaManager.CoinBlocker.isBlockedInTestMode = _coinBlockerFlag;
			}
		}

		public string GetBaseUri()
		{
			return _operationData.ServerUri + MovieServerUri;
		}

		public bool IsBusy()
		{
			return _dataDownloader?.IsBusy ?? false;
		}

		public int GetRebootInterval()
		{
			return _operationData.RebootInterval;
		}

		public void ResetCookie()
		{
			_cookie.Clear();
		}

		public void SetCookie(ulong userId, CookieContainer container)
		{
			if (_cookie.ContainsKey(userId))
			{
				_cookie.Remove(userId);
			}
			_cookie.Add(userId, container);
		}

		public CookieContainer GetCookie(ulong userId)
		{
			if (_cookie.TryGetValue(userId, out var value))
			{
				return value;
			}
			return null;
		}

		public void ResetToken()
		{
			_token.Clear();
		}

		public void SetToken(ulong userId, string token)
		{
			if (_token.ContainsKey(userId))
			{
				_token.Remove(userId);
			}
			_token.Add(userId, token);
		}

		public string GetToken(ulong userId)
		{
			if (_token.TryGetValue(userId, out var value))
			{
				return value;
			}
			return "";
		}

		public GameRanking[] GetMusicRankingList()
		{
			return _operationData.GameRankings;
		}

		public GameEvent[] GetEventDataList()
		{
			return _operationData.GameEvents;
		}

		public GameTournamentInfo[] GetGameTournamentInfoDataList()
		{
			return _operationData.GameTournamentInfos;
		}

		public GameCharge[] GetGameChargeDataList()
		{
			return _operationData.GameCharges;
		}

		public bool IsGameNgMusicId(int musicId)
		{
			for (int i = 0; i < _operationData.GameNgMusicIds.Length; i++)
			{
				if (_operationData.GameNgMusicIds[i] == musicId)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsPingCheckDisable()
		{
			return _operationData.GameSetting.pingDisable;
		}

		public bool IsCollectDelayInfoDisable()
		{
			return _operationData.GameSetting.collectDelayInfoDisable;
		}

		public bool IsNameEntryDisable()
		{
			if (!_operationData.GameSetting.nameEntryDisable)
			{
				return NetIconStatus == NetStatus.Offline;
			}
			return true;
		}

		public bool IsIconPhotoDisable()
		{
			if (!_operationData.GameSetting.iconPhotoDisable)
			{
				return NetIconStatus == NetStatus.Offline;
			}
			return true;
		}

		public bool IsUploadPhotoDisable()
		{
			if (!_operationData.GameSetting.uploadPhotoDisable)
			{
				return NetIconStatus == NetStatus.Offline;
			}
			return true;
		}

		public bool IsUnderServerMaintenance()
		{
			return _maintenanceTimer?.IsUnderServerMaintenance() ?? false;
		}

		public int GetServerMaintenanceSec()
		{
			return _maintenanceTimer?.GetServerMaintenanceSec() ?? 86400;
		}

		public int GetAutoRebootSec()
		{
			return _maintenanceTimer?.GetAutoRebootSec() ?? 86400;
		}

		public bool IsAutoRebootNeeded()
		{
			return _maintenanceTimer?.IsAutoRebootNeeded() ?? false;
		}

		public bool IsSegaBootNeeded()
		{
			return _segaBootTimer?.IsSegaBootNeeded() ?? false;
		}

		public bool IsRebootNeeded()
		{
			if (IsAutoRebootNeeded() || IsSegaBootNeeded())
			{
				return true;
			}
			if (!AMDaemon.System.IsDevelop && (NetDelivery.IsExitNeeded || LanInstall.IsExitNeeded))
			{
				return true;
			}
			return false;
		}

		public bool IsLoginDisable()
		{
			if (false)
			{
				return true;
			}
			return false;
		}

		public bool IsAimeLoginDisable()
		{
			if (IsLoginDisable() || !IsAuthGood || !IsAliveAime || !IsAliveServer)
			{
				return true;
			}
			return false;
		}

		public bool IsAimeOffline()
		{
			if (!IsAuthGood || !IsAliveAime || !IsAliveServer)
			{
				return true;
			}
			return false;
		}

		public int GetClosingRemainingMinutes()
		{
			return Mathf.Min(_maintenanceTimer.GetRemainingMinutes(), _closingTimer.GetRemainingMinutes());
		}

		public bool IsShowClosingRemainingMinutes()
		{
			if (!_maintenanceTimer.IsShowRemainingMinutes())
			{
				return _closingTimer.IsShowRemainingMinutes();
			}
			return true;
		}

		public bool IsClosed()
		{
			if (!_maintenanceTimer.IsClosed())
			{
				return _closingTimer.IsClosed();
			}
			return true;
		}

		public bool IsCoinAcceptable()
		{
			if (_maintenanceTimer.IsCoinAcceptable() && _closingTimer.IsCoinAcceptable())
			{
				return _segaBootTimer.IsCoinAcceptable();
			}
			return false;
		}

		public int GetSegaBootRemainingMinutes()
		{
			return _segaBootTimer.GetRemainingMinutes();
		}

		public bool IsShowSegaBootRemainingMinutes()
		{
			return _segaBootTimer.IsShowRemainingMinutes();
		}

		public void SetCoinBlockerMode(CoinBlocker.Mode mode, bool flag = false)
		{
			_coinBlockerMode = mode;
			_coinBlockerFlag = flag;
		}

		public GameWeeklyData GetGameWeeklyData()
		{
			return _operationData.GameWeeklyData;
		}

		public int GetWeeklyMissionCategory()
		{
			return _operationData.GameWeeklyData.missionCategory;
		}

		public GameKaleidxScope[] GetGameKaleidxScopes()
		{
			return _operationData.GameKaleidxScopes;
		}

		public GameFestaResponseData GetGameFesta()
		{
			return _operationData.GameFestaResponseResult;
		}

		public PlaceCircleResponseData GetPlaceCircle()
		{
			return _operationData.PlaceCircleResponseResult;
		}
	}
}
