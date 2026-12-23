using System;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;

public class OutputProfiler : MonoBehaviour
{
	private const int PROFILER_MAX_FRAME = 18000;

	private int _profilingFrame;

	private void Awake()
	{
		Profiler.logFile = GetLogFilePath();
		Profiler.enableBinaryLog = true;
		Profiler.enabled = true;
	}

	private string GetLogFilePath()
	{
		UnityEngine.Debug.Log(Application.dataPath);
		return string.Format("output_{0}_{1}_{2}_{3}_{4}_{5}.log", DateTime.Now.Year, DateTime.Now.Month.ToString("00"), DateTime.Now.Day.ToString("00"), DateTime.Now.Hour.ToString("00"), DateTime.Now.Minute.ToString("00"), DateTime.Now.Second.ToString("00"));
	}

	private void MoveProfilerFile(string filePath)
	{
		if (!Directory.Exists(Application.dataPath + "/../ProfilerLog"))
		{
			Directory.CreateDirectory(Application.dataPath + "/../ProfilerLog");
		}
		File.Move(Application.dataPath + "/../" + filePath, Application.dataPath + "/../ProfilerLog/" + filePath);
	}

	private void Update()
	{
		_profilingFrame++;
		if (_profilingFrame >= 18000)
		{
			string logFile = Profiler.logFile;
			_profilingFrame = 0;
			Profiler.logFile = "";
			Profiler.enabled = false;
			MoveProfilerFile(logFile);
			Profiler.logFile = GetLogFilePath();
			Profiler.enableBinaryLog = true;
			Profiler.enabled = true;
		}
	}

	private void OnApplicationQuit()
	{
		string logFile = Profiler.logFile;
		Profiler.logFile = "";
		Profiler.enabled = false;
		MoveProfilerFile(logFile);
	}
}
