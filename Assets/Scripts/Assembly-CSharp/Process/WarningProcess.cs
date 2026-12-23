using System;
using System.IO;
using AMDaemon;
using MAI2System;
using Manager;
using Monitor;
using UnityEngine;

namespace Process
{
	public class WarningProcess : ProcessBase
	{
		public enum WarningSequence
		{
			Wait,
			Warning,
			Release
		}

		private WarningSequence state;

		private GameObject leftInstance;

		private GameObject rightInstance;

		private WarningMonitor[] monitors;

		private static bool OnceDisp;

		public WarningProcess(ProcessDataContainer dataContainer)
			: base(dataContainer)
		{
		}

		public override void OnAddProcess()
		{
		}

		public override void OnStart()
		{
			EndWarning();
			return;
if (!SystemInfo.deviceName.Contains("ACA"))
			{
				AMDaemon.Error.Set(912);
				GameManager.IsGotoSystemError = true;
			}
			else if (!SystemInfo.graphicsDeviceName.Contains("GeForce GTX"))
			{
				AMDaemon.Error.Set(912);
				GameManager.IsGotoSystemError = true;
			}
			else if (!SystemInfo.processorType.Contains("Core(TM) i3-8100"))
			{
				AMDaemon.Error.Set(912);
				GameManager.IsGotoSystemError = true;
			}
			else if (-1 == Directory.GetCurrentDirectory().IndexOf("x:", StringComparison.OrdinalIgnoreCase))
			{
				AMDaemon.Error.Set(912);
				GameManager.IsGotoSystemError = true;
			}
			else if (-1 == MAI2System.Path.ErrorLogPath.IndexOf("Y:", StringComparison.OrdinalIgnoreCase))
			{
				AMDaemon.Error.Set(912);
				GameManager.IsGotoSystemError = true;
			}
			if (OnceDisp)
			{
				EndWarning();
				return;
			}
			OnceDisp = true;
			GameObject prefs = Resources.Load<GameObject>("Process/Warning/WarningProcess");
			leftInstance = CreateInstanceAndSetParent(prefs, container.LeftMonitor);
			rightInstance = CreateInstanceAndSetParent(prefs, container.RightMonitor);
			monitors = new WarningMonitor[2]
			{
				leftInstance.GetComponent<WarningMonitor>(),
				rightInstance.GetComponent<WarningMonitor>()
			};
			for (int i = 0; i < monitors.Length; i++)
			{
				monitors[i].Initialize(i, active: true);
			}
			container.processManager.NotificationFadeIn();
		}

		public override void OnUpdate()
		{
			switch (state)
			{
			case WarningSequence.Wait:
			{
				if (AMDaemon.System.RegionCode != RegionCode.Japan)
				{
					EndWarning();
					break;
				}
				for (int j = 0; j < monitors.Length; j++)
				{
					monitors[j].SetLogoObjectActive(active: true);
					monitors[j].PlayLogo();
					state = WarningSequence.Warning;
				}
				break;
			}
			case WarningSequence.Warning:
				if (monitors[0].IsLogoAnimationEnd())
				{
					for (int i = 0; i < monitors.Length; i++)
					{
						monitors[i].SetLogoObjectActive(active: false);
					}
					EndWarning();
				}
				break;
			case WarningSequence.Release:
				break;
			}
		}

		public override void OnLateUpdate()
		{
		}

		public override void OnRelease()
		{
			if ((bool)leftInstance)
			{
				UnityEngine.Object.Destroy(leftInstance);
			}
			if ((bool)rightInstance)
			{
				UnityEngine.Object.Destroy(rightInstance);
			}
		}

		private void EndWarning()
		{
			state = WarningSequence.Release;
			container.processManager.AddProcess(new CommonProcess(container), 10);
			container.processManager.AddProcess(new AdvertiseProcess(container), 49);
			container.processManager.ReleaseProcess(this);
		}
	}
}
