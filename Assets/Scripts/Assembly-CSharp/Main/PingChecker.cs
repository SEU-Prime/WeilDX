using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AMDaemon;
using AMDaemon.Allnet;
using MAI2;
using MAI2.Util;
using Manager;
using Net.Packet;
using Net.Packet.Helper;
using Net.Packet.Mai2;

namespace Main
{
	public class PingChecker
	{
		public enum State
		{
			Idle,
			Start,
			Ping,
			PingStartWait,
			PingWait,
			Result
		}

		private bool terminateThread;

		private readonly Mode<PingChecker, State> _mode;

		private int hour = -1;

		private short mmdd;

		private bool measuring;

		private bool next;

		private const int countMax = 20;

		private List<int> msec = new List<int>(20);

		private int lossCount;

		private System.DateTime lastTime = MAI2.DateTime.Now;

		private const int pingInterval = 10;

		private const int pingStartWait = 500;

		private const int pingTimeout = 5000;

		private BackupNetworkInformationRecord.PingResult pingResult;

		private Stopwatch swWait = new Stopwatch();

		private Stopwatch swTimeout = new Stopwatch();

		public void TerminateThread()
		{
			terminateThread = true;
		}

		public async Task StartThread()
		{
			try
			{
				while (!terminateThread && !Singleton<OperationManager>.Instance.IsPingCheckDisable())
				{
					_mode.update();
					await Task.Delay(16);
				}
			}
			catch
			{
			}
			terminateThread = false;
			_mode.set(State.Idle);
		}

		public PingChecker()
		{
			_mode = new Mode<PingChecker, State>(this);
		}

		public void Initialize()
		{
			terminateThread = false;
			measuring = false;
			next = false;
			pingResult.Clear();
		}

		private void Idle_Init()
		{
			Initialize();
		}

		private void Idle_Proc()
		{
			if (Core.IsReady && GameManager.IsInitializeEnd)
			{
				_mode.set(State.Start);
			}
		}

		private void Start_Proc()
		{
			if (!Auth.IsGood || !GameManager.CanCheckNetwork)
			{
				return;
			}
			System.DateTime now = MAI2.DateTime.Now;
			int num = now.Hour;
			if (num >= 24 || num == hour)
			{
				return;
			}
			int num2 = now.Minute * 60 + now.Second;
			int num3 = Auth.AuthTime.Minute % 20 * 60 + Auth.AuthTime.Second;
			if (num2 >= num3)
			{
				hour = num;
				mmdd = (short)(now.Month * 100 + now.Day);
				BackupNetworkInformationRecord.PingResult pingReslut = SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.GetPingReslut(hour);
				if (pingReslut.date != mmdd)
				{
					_mode.set(State.Ping);
				}
				else
				{
					GameManager.PingMsec = pingReslut.ping;
				}
			}
		}

		private void Ping_Proc()
		{
			CheckInTest();
			if (Singleton<OperationManager>.Instance.NetIconStatus != 0 && GameManager.CanCheckNetwork && (MAI2.DateTime.Now - lastTime).TotalSeconds > 10.0)
			{
				if (!measuring)
				{
					measuring = true;
					msec.Clear();
					lossCount = 0;
				}
				_mode.set(State.PingStartWait);
			}
		}

		private void PingStartWait_Init()
		{
			swWait.Reset();
			swWait.Start();
		}

		private void PingStartWait_Proc()
		{
			CheckInTest();
			if (swWait.ElapsedMilliseconds > 500)
			{
				swWait.Stop();
				PacketHelper.StartPacket(new PacketPing(PingSuccess, PingError));
				_mode.set(State.PingWait);
			}
		}

		private void PingWait_Init()
		{
			swTimeout.Reset();
			swTimeout.Start();
		}

		private void PingWait_Proc()
		{
			CheckInTest();
			if (swTimeout.ElapsedMilliseconds > 5000)
			{
				swTimeout.Stop();
				_mode.set(State.Idle);
			}
			if (next)
			{
				next = false;
				if (msec.Count < 20)
				{
					_mode.set(State.Ping);
				}
				else
				{
					_mode.set(State.Result);
				}
			}
		}

		private void Result_Init()
		{
			pingResult.date = mmdd;
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.Backup.networkInformation.SetPingResult(hour, pingResult);
			measuring = false;
			pingResult.Clear();
			_mode.set(State.Start);
		}

		private void CheckInTest()
		{
			if (Sequence.IsTest)
			{
				if (swWait.IsRunning)
				{
					swWait.Stop();
				}
				if (swTimeout.IsRunning)
				{
					swTimeout.Stop();
				}
				_mode.set(State.Idle);
			}
		}

		private void PingSuccess(int pingMsec)
		{
			msec.Add(pingMsec);
			GameManager.PingMsec = pingMsec;
			PingNext();
		}

		private void PingError(PacketStatus err)
		{
			msec.Add(0);
			lossCount++;
			PingNext();
		}

		private void PingNext()
		{
			lastTime = MAI2.DateTime.Now;
			if (msec.Count != 0)
			{
				pingResult.loss = (short)(100 * lossCount / msec.Count);
				pingResult.max = (short)msec.Max();
				if (msec.Count > 3)
				{
					List<int> list = new List<int>(msec);
					list.Sort();
					list.RemoveAt(list.Count - 1);
					list.RemoveAt(0);
					pingResult.ping = (short)list.Average();
				}
				else
				{
					pingResult.ping = (short)msec.Average();
				}
			}
			next = true;
		}

		[Conditional("MYLOG")]
		private void MyLog(object message)
		{
		}
	}
}
