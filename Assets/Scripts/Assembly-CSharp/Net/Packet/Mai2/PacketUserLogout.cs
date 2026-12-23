using System;
using AMDaemon;
using AMDaemon.Allnet;
using MAI2.Util;
using Manager;
using Net.VO;
using Net.VO.Mai2;
using UnityEngine;

namespace Net.Packet.Mai2
{
	public class PacketUserLogout : Packet
	{
		private readonly Action<UserLogoutResponseVO> _onDone;

		private readonly Action<PacketStatus> _onError;

		public PacketUserLogout(int index, ulong userId, LogoutType logoutType, string acsessCode, Action<UserLogoutResponseVO> onDone, Action<PacketStatus> onError = null)
		{
			_onDone = onDone;
			_onError = onError;
			if (!Singleton<OperationManager>.Instance.IsCollectDelayInfoDisable() && logoutType == LogoutType.Logout)
			{
				NetQuery<UserLogoutRequest2VO, UserLogoutResponseVO> netQuery = new NetQuery<UserLogoutRequest2VO, UserLogoutResponseVO>("UserLogoutApi", userId);
				netQuery.Request.userId = userId;
				netQuery.Request.accessCode = acsessCode;
				netQuery.Request.regionId = Auth.RegionCode;
				netQuery.Request.placeId = (int)Auth.LocationId;
				netQuery.Request.clientId = AMDaemon.System.KeychipId.ShortValue;
				netQuery.Request.loginDateTime = Singleton<NetDataManager>.Instance.GetLoginVO(index).loginDateTime;
				netQuery.Request.type = (int)logoutType;
				netQuery.Request.token = Singleton<OperationManager>.Instance.GetToken(userId);
				UserData userDataByID = Singleton<UserDataManager>.Instance.GetUserDataByID(userId);
				if (userDataByID != null)
				{
					DelayLog netDelayLog = userDataByID.NetDelayLog;
					int num = 23;
					for (int i = 0; i <= num; i++)
					{
						netDelayLog.loginMsec += netDelayLog.request[i].msec;
						netDelayLog.dlSize += netDelayLog.request[i].size;
					}
					RequestAPI requestAPI = netDelayLog.request[13];
					if (requestAPI.count > 2)
					{
						netDelayLog.reductionMusic = requestAPI.msec * (requestAPI.count - 1) / requestAPI.count;
					}
					RequestAPI requestAPI2 = netDelayLog.request[2];
					if (requestAPI2.count > 12)
					{
						netDelayLog.reductionItem = requestAPI2.msec * (requestAPI2.count - 12) / requestAPI2.count;
					}
					netQuery.Request.delayLog = userDataByID.NetDelayLog;
					Create(netQuery);
					return;
				}
			}
			NetQuery<UserLogoutRequestVO, UserLogoutResponseVO> netQuery2 = new NetQuery<UserLogoutRequestVO, UserLogoutResponseVO>("UserLogoutApi", userId);
			netQuery2.Request.userId = userId;
			netQuery2.Request.accessCode = acsessCode;
			netQuery2.Request.regionId = Auth.RegionCode;
			netQuery2.Request.placeId = (int)Auth.LocationId;
			netQuery2.Request.clientId = AMDaemon.System.KeychipId.ShortValue;
			netQuery2.Request.loginDateTime = Singleton<NetDataManager>.Instance.GetLoginVO(index).loginDateTime;
			netQuery2.Request.type = (int)logoutType;
			netQuery2.Request.token = Singleton<OperationManager>.Instance.GetToken(userId);
			Create(netQuery2);
		}

		public override PacketState Proc()
		{
			switch (ProcImpl())
			{
			case PacketState.Done:
			{
				NetQuery<UserLogoutRequestVO, UserLogoutResponseVO> netQuery = base.Query as NetQuery<UserLogoutRequestVO, UserLogoutResponseVO>;
				NetQuery<UserLogoutRequest2VO, UserLogoutResponseVO> netQuery2 = base.Query as NetQuery<UserLogoutRequest2VO, UserLogoutResponseVO>;
				if (netQuery != null)
				{
					_onDone(netQuery.Response);
					break;
				}
				if (netQuery2 != null)
				{
					_onDone(netQuery2.Response);
					break;
				}
				UnityEngine.Debug.LogError("query is null.");
				_onError?.Invoke(base.Status);
				break;
			}
			case PacketState.Error:
				_onError?.Invoke(base.Status);
				break;
			}
			return base.State;
		}
	}
}
