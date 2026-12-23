using System;
using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using MAI2.Util;
using Manager;
using Net.VO.Mai2;
using UnityEngine;

namespace Net.Packet
{
	public abstract class Packet
	{
		protected WebExceptionStatus WebExceptionStatus;

		protected NetHttpClient Client;

		protected int RetryCount;

		protected float Time;

		protected string BaseUrl;

		protected int Timeout;

		protected int MaxRetry;

		protected int MaxRecreate;

		protected int RetryCountAtStart;

		protected int RecreateCount;

		private Stopwatch sw = new Stopwatch();

		protected static string ObfuscateParam = null; // Not distributed.

		public PacketState State { get; protected set; }

		public PacketStatus Status { get; protected set; }

		public int HttpStatus { get; protected set; } = -1;


		public WebExceptionStatus WebException => WebExceptionStatus;

		public string ErrorString { get; protected set; } = string.Empty;


		public INetQuery Query { get; protected set; }

		public static string ToString(PacketStatus status)
		{
			return status switch
			{
				PacketStatus.Ok => "成功", 
				PacketStatus.ErrorCreate => "ソケット生成エラー", 
				PacketStatus.ErrorEcodeRequest => "要求メッセージエンコードエラー", 
				PacketStatus.ErrorDecodeResponse => "応答メッセージデコードエラー", 
				PacketStatus.ErrorTimeout => "タイムアウト", 
				PacketStatus.ErrorConnection => "接続エラー", 
				PacketStatus.ErrorInternal => "内部システムエラー", 
				PacketStatus.ErrorHttpStatus => "HTTPエラー", 
				_ => string.Empty, 
			};
		}

		public abstract PacketState Proc();

		protected string GetServerUrl()
		{
			return Singleton<OperationManager>.Instance.GetBaseUri();
		}

		protected void ResetRetryCountAtStart()
		{
			RetryCountAtStart = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.GetErrorNum(BackupNetworkInformationRecord.ErrorKind.Packet_Retry);
		}

		protected bool IsRetryCountOverAtDownload()
		{
			return SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.GetErrorNum(BackupNetworkInformationRecord.ErrorKind.Packet_Retry) - RetryCountAtStart >= NetConfig.RetryCountToErrorWithSamePacket;
		}

		protected void AddUserDataDownloadError()
		{
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.UserDataDownloadError);
		}

		protected bool IsRetryCountOverAtUpload()
		{
			return SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.GetErrorNum(BackupNetworkInformationRecord.ErrorKind.Packet_Retry) - RetryCountAtStart >= NetConfig.RetryCountToSkipWithUpload;
		}

		private bool IsPingPacket()
		{
			return Query.Api.StartsWith("Ping");
		}

		protected bool Create(INetQuery query, int timeout = -1, int maxRetry = -1, int maxRecreate = -1)
		{
			if (!Singleton<OperationManager>.Instance.IsCollectDelayInfoDisable())
			{
				sw.Reset();
				sw.Start();
			}
			Timeout = ((timeout != -1) ? timeout : NetConfig.TimeOutInMSec);
			MaxRetry = ((maxRetry != -1) ? maxRetry : NetConfig.MaxRetry);
			MaxRecreate = ((maxRecreate != -1) ? maxRecreate : NetConfig.MaxRecreate);
			BaseUrl = GetServerUrl();
			Query = query;
			Client = NetHttpClient.Create(BaseUrl + Obfuscator(query.Api));
			RetryCount = 0;
			RecreateCount = 0;
			Time = 0f;
			if (Client != null)
			{
				Client.TimeOutInMSec = Timeout;
				State = PacketState.Ready;
				Status = PacketStatus.Ok;
				ProcImpl();
				return true;
			}
			if (RecreateCount < MaxRecreate)
			{
				RecreateCount++;
				State = PacketState.RetryWait;
				Status = PacketStatus.ErrorCreate;
				ProcImpl();
			}
			else
			{
				State = PacketState.Error;
				Status = PacketStatus.ErrorCreate;
			}
			if (!IsPingPacket())
			{
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.E07);
			}
			return false;
		}

		protected bool Reset()
		{
			Client = NetHttpClient.Create(BaseUrl + Obfuscator(Query.Api));
			Time = 0f;
			if (Client != null)
			{
				Client.TimeOutInMSec = Timeout;
				State = PacketState.Ready;
				Status = PacketStatus.Ok;
				if (!Singleton<OperationManager>.Instance.IsCollectDelayInfoDisable())
				{
					sw.Reset();
					sw.Start();
				}
				ProcImpl();
				return true;
			}
			if (RecreateCount < MaxRecreate)
			{
				RecreateCount++;
				State = PacketState.RetryWait;
				Status = PacketStatus.Ok;
				ProcImpl();
			}
			else
			{
				State = PacketState.Error;
				Status = PacketStatus.ErrorCreate;
			}
			if (!IsPingPacket())
			{
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.E07);
			}
			return false;
		}

		protected PacketState ProcImpl()
		{
			PacketState state = State;
			switch (State)
			{
			case PacketState.Ready:
				try
				{
					string request = Query.GetRequest();
					if (!IsPingPacket())
					{
						Client.AddHeader("number", GameManager.PingMsec.ToString());
						if (Query.UserId != 0L)
						{
							Client.AddCookie(Query.UserId);
						}
					}
					if (!Client.Request(Encoding.UTF8.GetBytes(request), NetPacketUtil.GetUserAgent(Query)))
					{
						ProcResult();
					}
					else
					{
						State = PacketState.Process;
					}
				}
				catch (Exception)
				{
					if (!IsPingPacket())
					{
						SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.E08);
					}
					if (RetryCount < MaxRetry)
					{
						RetryCount++;
						State = PacketState.RetryWait;
						Status = PacketStatus.ErrorEcodeRequest;
					}
					else
					{
						State = PacketState.Error;
						Status = PacketStatus.ErrorEcodeRequest;
					}
				}
				break;
			case PacketState.Process:
				switch (Client.State)
				{
				case 4:
				{
					if (Query.Api.StartsWith("UserLogin"))
					{
						try
						{
							CookieContainer cookieContainer = new CookieContainer();
							cookieContainer.Add(Client.GetCookie());
							Singleton<OperationManager>.Instance.SetCookie(Query.UserId, cookieContainer);
						}
						catch (Exception)
						{
						}
					}
					byte[] array = Client.GetResponse().ToArray();
					if (!Singleton<OperationManager>.Instance.IsCollectDelayInfoDisable())
					{
						sw.Stop();
						try
						{
							string value = Query.Api.Remove(Query.Api.Length - 9);
							ApiKind apiKind = (ApiKind)Enum.Parse(typeof(ApiKind), value);
							UserData userDataByID = Singleton<UserDataManager>.Instance.GetUserDataByID(Query.UserId);
							if (userDataByID != null)
							{
								DelayLog netDelayLog = userDataByID.NetDelayLog;
								if (apiKind <= ApiKind.GetUserKaleidxScopeApi)
								{
									netDelayLog.dlRequests++;
									netDelayLog.dlRetry += RetryCount;
								}
								netDelayLog.request[(int)apiKind].count++;
								netDelayLog.request[(int)apiKind].size += array.Length;
								netDelayLog.request[(int)apiKind].msec += (int)sw.ElapsedMilliseconds;
								netDelayLog.request[(int)apiKind].retry += RetryCount;
							}
						}
						catch
						{
						}
					}
					string @string = Encoding.UTF8.GetString(array);
					try
					{
						if (Query.SetResponse(@string))
						{
							State = PacketState.Done;
							Status = PacketStatus.Ok;
						}
						else
						{
							if (!IsPingPacket())
							{
								SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.E09);
							}
							if (RetryCount < MaxRetry)
							{
								RetryCount++;
								State = PacketState.RetryWait;
								Status = PacketStatus.ErrorDecodeResponse;
							}
							else
							{
								State = PacketState.Error;
								Status = PacketStatus.ErrorDecodeResponse;
							}
						}
					}
					catch
					{
						State = PacketState.Error;
						Status = PacketStatus.ErrorDecodeResponse;
						if (!IsPingPacket())
						{
							SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.E14);
						}
					}
					Clear();
					break;
				}
				case 5:
					ProcResult();
					break;
				}
				break;
			case PacketState.RetryWait:
				Time += UnityEngine.Time.deltaTime;
				if (NetConfig.RetryWaitInSec <= Time)
				{
					Reset();
				}
				break;
			}
			if (state != State && (State == PacketState.Done || State == PacketState.Error))
			{
				Singleton<OperationManager>.Instance.OnPacketFinish(Status);
			}
			return State;
		}

		protected void Clear()
		{
			if (Client != null)
			{
				HttpStatus = Client.HttpStatus;
				WebExceptionStatus = Client.WebException;
				ErrorString = Client.Error;
				Client.Dispose();
				Client = null;
			}
		}

		protected void ProcResult()
		{
			Clear();
			if (IsPingPacket())
			{
				State = PacketState.Done;
				Status = PacketStatus.Ok;
				return;
			}
			switch (WebExceptionStatus)
			{
			case WebExceptionStatus.Success:
				if (HttpStatus == 200)
				{
					State = PacketState.Done;
					Status = PacketStatus.Ok;
				}
				else
				{
					State = PacketState.Error;
					Status = PacketStatus.ErrorHttpStatus;
				}
				return;
			case WebExceptionStatus.NameResolutionFailure:
			case WebExceptionStatus.ConnectFailure:
			case WebExceptionStatus.ReceiveFailure:
			case WebExceptionStatus.SendFailure:
				Status = PacketStatus.ErrorConnection;
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorConnection);
				break;
			case WebExceptionStatus.PipelineFailure:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.RequestCanceled:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.ProtocolError:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				switch (HttpStatus)
				{
				case 400:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E00);
					break;
				case 403:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E01);
					break;
				case 404:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E02);
					break;
				case 405:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E03);
					break;
				case 406:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E04);
					break;
				case 408:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E05);
					break;
				case 429:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E06);
					break;
				case 451:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E07);
					break;
				case 500:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E08);
					break;
				case 501:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E09);
					break;
				case 502:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E10);
					break;
				case 503:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E11);
					break;
				case 504:
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E12);
					break;
				default:
					if (HttpStatus >= 400 && HttpStatus <= 499)
					{
						SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E13);
					}
					else if (HttpStatus >= 500 && HttpStatus <= 599)
					{
						SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E14);
					}
					else
					{
						SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddError2Num(BackupNetworkInformationRecord.Error2Kind.E15);
					}
					break;
				}
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.ConnectionClosed:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.TrustFailure:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.SecureChannelFailure:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.ServerProtocolViolation:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.KeepAliveFailure:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.Pending:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.Timeout:
				Status = PacketStatus.ErrorTimeout;
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorTimeout);
				break;
			case WebExceptionStatus.ProxyNameResolutionFailure:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.UnknownError:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.MessageLengthLimitExceeded:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.CacheEntryNotFound:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.RequestProhibitedByCachePolicy:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			case WebExceptionStatus.RequestProhibitedByProxy:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			default:
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketStatus_ErrorInternal);
				Status = PacketStatus.ErrorInternal;
				break;
			}
			if (RetryCount < MaxRetry)
			{
				RetryCount++;
				if (!IsPingPacket())
				{
					SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.Packet_Retry);
				}
				State = PacketState.RetryWait;
			}
			else
			{
				State = PacketState.Error;
			}
		}

		public static string Obfuscator(string srcStr)
		{
			using MD5 mD = MD5.Create();
			byte[] array = mD.ComputeHash(Encoding.UTF8.GetBytes(srcStr + ObfuscateParam));
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array2 = array;
			foreach (byte b in array2)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString();
		}
	}
}
