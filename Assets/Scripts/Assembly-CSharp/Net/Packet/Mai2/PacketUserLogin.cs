using System;
using AMDaemon;
using AMDaemon.Allnet;
using MAI2;
using MAI2.Util;
using Manager;
using Net.VO;
using Net.VO.Mai2;

namespace Net.Packet.Mai2
{
	public class PacketUserLogin : Packet
	{
		private readonly Action<UserLoginResponseVO> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketUserLogin(ulong userId, string acsessCode, bool isContinue, int genericFlag, Action<UserLoginResponseVO> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			NetQuery<UserLoginRequestVO, UserLoginResponseVO> netQuery = new NetQuery<UserLoginRequestVO, UserLoginResponseVO>("UserLoginApi", userId);
			netQuery.Request.userId = userId;
			netQuery.Request.accessCode = acsessCode;
			netQuery.Request.regionId = Auth.RegionCode;
			netQuery.Request.placeId = (int)Auth.LocationId;
			netQuery.Request.clientId = AMDaemon.System.KeychipId.ShortValue;
			netQuery.Request.dateTime = new DateTimeOffset(Auth.AuthTime).ToUnixTimeSeconds();
			netQuery.Request.loginDateTime = new DateTimeOffset(MAI2.DateTime.Now).ToUnixTimeSeconds();
			netQuery.Request.isContinue = isContinue;
			netQuery.Request.genericFlag = genericFlag;
			netQuery.Request.token = Singleton<OperationManager>.Instance.GetToken(userId);
			Create(netQuery, NetConfig.TimeOutInMSecLong);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserLoginRequestVO, UserLoginResponseVO> netQuery = base.Query as NetQuery<UserLoginRequestVO, UserLoginResponseVO>;
				netQuery.Response.loginDateTime = netQuery.Request.loginDateTime;
				_onDone(netQuery.Response);
				break;
			}
			case PacketState.Error:
				_onError?.Invoke(base.Status);
				SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.AddErrorNum(BackupNetworkInformationRecord.ErrorKind.PacketUserLogin);
				break;
			}
			return base.State;
		}
	}
}
