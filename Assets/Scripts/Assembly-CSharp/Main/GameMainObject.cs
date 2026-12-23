using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using AMDaemon;
using MAI2.Util;
using MAI2System;
using Manager;
using Manager.Party.Party;
using Net;
using Net.VO.Mai2;
using PartyLink;
using UnityEngine;
using UnityEngine.Analytics;

namespace Main
{
	[ProjectPrefs("ScreenHeight", "", "Screen", typeof(int))]
	[ProjectPrefs("ScreenWidth", "", "Screen", typeof(int))]
	public class GameMainObject : MonoBehaviour
	{
		public const string SCREEN_WIDTH_KEY = "ScreenWidth";

		public const string SCREEN_HEGITH_KEY = "ScreenHeight";

		[SerializeField]
		private Transform leftMonitor;

		[SerializeField]
		private Transform rightMonitor;

		[SerializeField]
		private GameObject _prefabCriWareLibraryInitializer;

		private Transform _criParent;

		private GameMain main;

		private GUIStyle debugStyle;

		private double prevTime;

		private int frameCounter;

		private int minMsec = 1000;

		private int maxMsec;

		private volatile bool isQuit;

		private bool _isinitialize;

		#if UNITY_ANDROID || UNITY_IOS
        private static void datasec_preload() { }
#else
        [DllImport("PreLoad")]
        private static extern void datasec_preload();
#endif

		private void Awake()
		{
			datasec_preload();
			UnityEngine.Debug.unityLogger.logEnabled = true;

			Application.runInBackground = true;
			if (Object.FindObjectOfType<SDGBSimulationControls>() == null) { GameObject sim = new GameObject("SDGBSimulationControls"); Object.DontDestroyOnLoad(sim); sim.AddComponent<SDGBSimulationControls>(); }
			Singleton<SystemConfig>.Instance.initialize();
			UnityEngine.Debug.Log("[SDGBDEBUG] StreamingRoot=" + PlatformPaths.StreamingAssets + " complete=" + PlatformPaths.IsComplete(PlatformPaths.StreamingAssets));
			if (!Singleton<MAI2System.SystemConfig>.Instance.config.IsAutoPlay) { Process.Entry.TryAime.TestAimeId = 10000000u; } else { Process.Entry.TryAime.TestAimeId = 0u; }
			InitializeCriGameObject();
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.Initialize();
			SingletonStateMachine<AmManager, AmManager.EState>.Instance.InitializeForSimulation();
			Time.fixedDeltaTime = 1f / 60f;
			QualitySettings.maxQueuedFrames = 0;
			Analytics.enabled = false;
			Analytics.deviceStatsEnabled = false;
			Camera.main.backgroundColor = Color.black;
            if (Camera.main.orthographic && !Camera.main.TryGetComponent<CabinetViewport>(out _))
                Camera.main.gameObject.AddComponent<CabinetViewport>();
			if (!Singleton<SystemConfig>.Instance.config.IsDummyTouchPanel)
			{
				Cursor.visible = false;
			}
			main = new GameMain();
			debugStyle = new GUIStyle();
			debugStyle.normal.textColor = Color.black;
			debugStyle.fontSize = 16;
			CommonPrefab.CreatePrefab();
			CommonScriptable.CreateScriptable();
			ButtonControllerBase.LoadDefaultResources();
			GameManager.Initialize();
			Singleton<DLMusicScoreManager>.Instance.Initialize();
			Singleton<NetDataManager>.Instance.Initialize();
			Singleton<SeManager>.Instance.Initialize();
			AnimDefine.Initialize();
			Packet.createAes();
			Setting.createManager(new Setting.Parameter());
			Advertise.createManager(new Advertise.Parameter());
			DeliveryChecker.createManager(new DeliveryChecker.InitParam());
			Setting.get().initialize();
			DeliveryChecker.get().initialize();
			Manager.Party.Party.Party.CreateManager(new PartyLink.Party.InitParam());
			Core.ExceptionHook = DaemonException;
		}

		private void DaemonException(DaemonException ex)
		{
		}

		private void Start()
		{
			if (main != null)
			{
				main.Initialize();
			}
		}

		private void Update()
		{

			if (!_isinitialize && (Core.IsReady || SingletonStateMachine<AmManager, AmManager.EState>.Instance.IsReady))
			{
				main.LateInitialize(this, leftMonitor, rightMonitor);
				_isinitialize = true;
			}
			frameCounter++;
			prevTime += GameManager.GetGameMSecAddD();
			double gameMSecAddD = GameManager.GetGameMSecAddD();
			if ((double)minMsec > gameMSecAddD || minMsec == 0)
			{
				minMsec = (int)gameMSecAddD;
			}
			if ((double)maxMsec < gameMSecAddD)
			{
				maxMsec = (int)gameMSecAddD;
			}
			if (prevTime >= 1000.0)
			{
				frameCounter = 0;
				prevTime = 0.0;
				minMsec = 0;
				maxMsec = 0;
			}
			if (main == null)
			{
				return;
			}
			if (!isQuit)
			{
				Core.Execute();
			}
			GameManager.UpdateGameTimer();
			main.Update();
			if (GameManager.IsException)
			{
				isQuit = true;
				Application.Quit();
			}
			else if (DebugInput.GetKeyDown(KeyCode.Escape) || GameManager.IsGotoSystemTest)
			{
				isQuit = true;
				Core.Kill(NextProcess.SystemTest);
				Application.Quit();
			}
			else if (GameManager.IsGotoReboot)
			{
				isQuit = true;
				if (Singleton<OperationManager>.Instance.IsAutoRebootNeeded() || Singleton<OperationManager>.Instance.IsSegaBootNeeded())
				{
					Core.Reboot();
					return;
				}
				Core.Kill(NextProcess.SegaBoot);
				Application.Quit();
			}
			else if (GameManager.IsGotoSystemError)
			{
				isQuit = true;
				Core.Kill(NextProcess.SegaBootError);
				Application.Quit();
			}
		}

		private void LateUpdate()
		{
			if (main != null)
			{
				main.LateUpdate();
			}
		}

		private void OnApplicationQuit()
		{
			isQuit = true;
			if (main != null)
			{
				main.OnApplicationQuit();
			}
			DeliveryChecker.get()?.terminate();
			Setting.get()?.terminate();
			DeliveryChecker.destroyManager();
			Advertise.destroyManager();
			Setting.destroyManager();
			Packet.destroyAes();
			Manager.Party.Party.Party.DestroyManager();
			CommonPrefab.DestroyPrefab();
			CommonScriptable.DestroyScriptable();
			if (null != _criParent)
			{
				SoundManager.StopAll();
				SoundManager.Terminate();
				Object.Destroy(_criParent);
				_criParent = null;
			}
			NetPacketUtil.ForcedUserLogout(LogoutType.Quit);
		}

		public static IEnumerator takeScreenShot(string finename, bool waitNextFrame)
		{
			if (waitNextFrame)
			{
				yield return null;
			}
			yield return new WaitForEndOfFrame();
			string text = Application.dataPath + "/../ScreenShot/";
			string filename = text + finename;
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			ScreenCapture.CaptureScreenshot(filename);
		}

		public static IEnumerator takeScreenShotPerfectPixel(string finename, bool waitNextFrame)
		{
			if (waitNextFrame)
			{
				yield return null;
			}
			yield return new WaitForEndOfFrame();
			string text = Application.dataPath + "/../ScreenShot/";
			string path = text + finename;
			RenderTexture temporary = RenderTexture.GetTemporary(2160, 1920, 24);
			Camera.main.targetTexture = temporary;
			Camera.main.Render();
			RenderTexture.active = temporary;
			int num = 0;
			int num2 = 0;
			int num3 = 2160;
			int num4 = 1920;
			int width = 2160;
			int height = 1920;
			if (DebugInput.GetKey(KeyCode.LeftShift))
			{
				num = 0;
				num2 = 0;
				num3 = 1080;
				num4 = 1920;
				width = 1080;
				height = 1920;
			}
			else if (DebugInput.GetKey(KeyCode.RightShift))
			{
				num = 1080;
				num2 = 0;
				num3 = 2160;
				num4 = 1920;
				width = 1080;
				height = 1920;
			}
			else if (DebugInput.GetKey(KeyCode.LeftArrow))
			{
				num = 0;
				num2 = 840;
				num3 = 1080;
				num4 = 1080;
				width = 1080;
				height = 1080;
			}
			else if (DebugInput.GetKey(KeyCode.RightArrow))
			{
				num = 1080;
				num2 = 840;
				num3 = 2160;
				num4 = 1080;
				width = 1080;
				height = 1080;
			}
			else if (DebugInput.GetKey(KeyCode.UpArrow))
			{
				num = 0;
				num2 = 0;
				num3 = 1080;
				num4 = 450;
				width = 1080;
				height = 450;
			}
			else if (DebugInput.GetKey(KeyCode.DownArrow))
			{
				num = 1080;
				num2 = 0;
				num3 = 2160;
				num4 = 450;
				width = 1080;
				height = 450;
			}
			Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGB24, mipChain: false);
			texture2D.ReadPixels(new Rect(num, num2, num3, num4), 0, 0);
			texture2D.Apply();
			Camera.main.targetTexture = null;
			RenderTexture.active = null;
			byte[] bytes = texture2D.EncodeToPNG();
			try
			{
				Object.Destroy(texture2D);
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				File.WriteAllBytes(path, bytes);
			}
			catch
			{
			}
			RenderTexture.ReleaseTemporary(temporary);
		}

		private void InitializeCriGameObject()
		{
			GameObject gameObject = new GameObject("CRIWARE");
			Object.DontDestroyOnLoad(gameObject);
			_criParent = gameObject.transform;
			WasapiExclusive.Intialize();
			Object.Instantiate(_prefabCriWareLibraryInitializer, _criParent);
		}
	}
}
