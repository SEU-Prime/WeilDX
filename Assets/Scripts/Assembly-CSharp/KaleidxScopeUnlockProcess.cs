using System.Collections.Generic;
using MAI2.Util;
using Manager;
using Manager.MaiStudio;
using Process;
using UnityEngine;

public class KaleidxScopeUnlockProcess : ProcessBase
{
	private KaleidxScopeUnlockState stateMachine = new KaleidxScopeUnlockState();

	private List<KaleidxScopeUnlockMonitor> monitorList = new List<KaleidxScopeUnlockMonitor>();

	private bool changedProcess;

	public KaleidxScopeUnlockProcess(ProcessDataContainer dataContainer)
		: base(dataContainer)
	{
	}

	public override void OnAddProcess()
	{
	}

	public override void OnStart()
	{
		GameObject prefs = Resources.Load<GameObject>("Process/KaleidxScope/KaleidCourseClearProcess");
		for (int i = 0; i < 2; i++)
		{
			UserData userData = Singleton<UserDataManager>.Instance.GetUserData(i);
			KaleidxScopeUnlockMonitor component = CreateInstanceAndSetParent(prefs, (i == 0) ? container.LeftMonitor : container.RightMonitor).GetComponent<KaleidxScopeUnlockMonitor>();
			component.Initialize(i, userData.IsEntry);
			monitorList.Add(component);
		}
		stateMachine.manualUpdate = true;
		stateMachine.Initalize(monitorList, container);
	}

	public override void OnUpdate()
	{
		stateMachine.ManualUpdate();
	}

	public override void OnLateUpdate()
	{
		if (!stateMachine.moveToNextProcess || changedProcess)
		{
			return;
		}
		changedProcess = true;
		if (Singleton<KaleidxScopeManager>.Instance.IsEqualsGateType(GateTypeID.LastBoss))
		{
			Singleton<KaleidxScopeManager>.Instance.SetIsExTrack(isExTrack: true);
			Singleton<KaleidxScopeManager>.Instance.SetIsSpecialMusicTrack(enable: false);
			GameManager.MusicTrackNumber++;
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20031));
			for (int i = 0; i < 2; i++)
			{
				GameManager.BackupUserOption();
				Singleton<KaleidxScopeManager>.Instance.OverWriteUserOption(i);
				GameManager.SelectMusicID[i] = 11821;
				if (GameManager.SelectDifficultyID[i] >= 4)
				{
					GameManager.SelectDifficultyID[i] = 3;
				}
				if (Singleton<UserDataManager>.Instance.GetUserData(i).IsEntry)
				{
					int num = GameManager.SelectMusicID[i];
					int num2 = GameManager.SelectDifficultyID[i];
					MusicData music = Singleton<DataManager>.Instance.GetMusic(num);
					Notes notes = null;
					MusicDifficultyID musicDifficultyID = (MusicDifficultyID)num2;
					MessageMusicData messageMusicData = new MessageMusicData(level: (((uint)musicDifficultyID > 4u) ? Singleton<DataManager>.Instance.GetMusic(num).notesData[0] : Singleton<DataManager>.Instance.GetMusic(num).notesData[num2]).musicLevelID, jacket: container.assetManager.GetJacketTexture2D(music.jacketFile), name: music.name.str, utageKanji: music.utageKanjiName, utagePlayStyle: music.utagePlayStyle, musicId: music.GetID(), difficulty: num2, kind: GameManager.GetScoreKind(num), longMusic: music.longMusic >= 1);
					container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 20002, i, messageMusicData));
				}
			}
			container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new GameProcess(container)), 50);
		}
		else
		{
			container.processManager.AddProcess(new KaleidxScopeFadeProcess(container, this, new PhotoEditProcess(container)), 50);
		}
	}

	public override void OnRelease()
	{
		for (int i = 0; i < 2; i++)
		{
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50004, i, true));
			container.processManager.SendMessage(new Message(ProcessType.CommonProcess, 50006, i, false));
		}
		foreach (KaleidxScopeUnlockMonitor monitor in monitorList)
		{
			Object.Destroy(monitor.gameObject);
		}
		monitorList.Clear();
	}
}
