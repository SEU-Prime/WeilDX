using System.Collections.Generic;
using System.IO;
using CriMana;
using MAI2.Util;
using UnityEngine;

namespace Manager
{
	public class MovieController : MonoBehaviour
	{
		private List<MovieMaterialMai2> _moviePlayers = new List<MovieMaterialMai2>();

		[SerializeField]
		private Material MovieMaterial;

		private bool _runFlag;

		private const double MovieFps = 33.333333333333336;

		private double _movieFps = 33.333333333333336;

		private void Awake()
		{
		}

		public void OnDestroy()
		{
			_moviePlayers.Clear();
			_moviePlayers = null;
			MovieMaterial = null;
		}

		public void CreateMoviePlayer(int maxNum)
		{
			foreach (MovieMaterialMai2 moviePlayer in _moviePlayers)
			{
				moviePlayer.player.Stop();
			}
			_moviePlayers.Clear();
			for (int i = 0; i < maxNum; i++)
			{
				_moviePlayers.Add(base.gameObject.AddComponent<MovieMaterialMai2>());
				Material material = new Material(MovieMaterial);
				_moviePlayers[i].material = material;
				_moviePlayers[i].loop = false;
			}
		}

		public void SetMusicMovie(int moviePlayerIndex, int movieId)
		{
			if (moviePlayerIndex < _moviePlayers.Count)
			{
				_moviePlayers[moviePlayerIndex].player.SetFile(null, CreateMusicMoviePath(movieId));
				_moviePlayers[moviePlayerIndex].player.SetAudioTrack(Player.AudioTrack.Off);
				_moviePlayers[moviePlayerIndex].player.SetVolume(0f);
				_moviePlayers[moviePlayerIndex].player.PrepareForRendering();
			}
		}

		public void SetMovieFile(int moviePlayerIndex, string movieName)
		{
			if (moviePlayerIndex < _moviePlayers.Count)
			{
				_moviePlayers[moviePlayerIndex].player.SetFile(null, CreateMoviePath(movieName));
				_moviePlayers[moviePlayerIndex].player.SetAudioTrack(Player.AudioTrack.Off);
				_moviePlayers[moviePlayerIndex].player.SetVolume(0f);
				_moviePlayers[moviePlayerIndex].player.PrepareForRendering();
			}
		}

		public void SetSpecialMovieFile(int moviePlayerIndex, string movieName)
		{
			if (moviePlayerIndex < _moviePlayers.Count)
			{
				_moviePlayers[moviePlayerIndex].player.SetFile(null, CreateMoviePath(movieName));
				_moviePlayers[moviePlayerIndex].player.SetAudioTrack(Player.AudioTrack.Auto);
				_moviePlayers[moviePlayerIndex].player.SetVolume(1f);
				_moviePlayers[moviePlayerIndex].player.PrepareForRendering();
			}
		}

		public bool SetCommercialMovieFile(int moviePlayerIndex, string movieName)
		{
			if (moviePlayerIndex >= _moviePlayers.Count)
			{
				return false;
			}
			if (File.Exists(movieName) && _moviePlayers[moviePlayerIndex].player.SetFile(null, movieName))
			{
				_moviePlayers[moviePlayerIndex].player.SetAudioTrack(Player.AudioTrack.Off);
				_moviePlayers[moviePlayerIndex].player.SetVolume(0f);
				_moviePlayers[moviePlayerIndex].player.PrepareForRendering();
				return true;
			}
			return false;
		}

		public bool IsMoviePrepare(int moviePlayerIndex)
		{
			if (moviePlayerIndex >= _moviePlayers.Count)
			{
				return false;
			}
			return _moviePlayers[moviePlayerIndex].player.status == Player.Status.ReadyForRendering;
		}

		public bool IsMoviePlaying(int moviePlayerIndex)
		{
			if (moviePlayerIndex >= _moviePlayers.Count)
			{
				return false;
			}
			return _moviePlayers[moviePlayerIndex].player.status == Player.Status.Playing;
		}

		public uint GetMovieHeight(int moviePlayerIndex)
		{
			if (moviePlayerIndex >= _moviePlayers.Count)
			{
				return 0u;
			}
			return _moviePlayers[moviePlayerIndex].player.movieInfo.dispHeight;
		}

		public uint GetMovieWidth(int moviePlayerIndex)
		{
			if (moviePlayerIndex >= _moviePlayers.Count)
			{
				return 0u;
			}
			return _moviePlayers[moviePlayerIndex].player.movieInfo.dispWidth;
		}

		public void Play(int moviePlayerIndex, int frame = 2)
		{
			if (moviePlayerIndex < _moviePlayers.Count)
			{
				FrameInfo frameInfo = _moviePlayers[moviePlayerIndex].player.frameInfo;
				double num = 30.0;
				if (frameInfo != null)
				{
					num = (double)frameInfo.tunit / 1000.0;
				}
				_movieFps = 1000.0 / num;
				_runFlag = false;
				_moviePlayers[moviePlayerIndex].player.SetSeekPosition(frame);
				_moviePlayers[moviePlayerIndex].player.Start();
				_moviePlayers[moviePlayerIndex].ForceUpdate();
			}
		}

		public void Pause(int moviePlayerIndex, bool pauseFlag)
		{
			if (moviePlayerIndex < _moviePlayers.Count)
			{
				_runFlag = pauseFlag;
				_moviePlayers[moviePlayerIndex].player.Pause(_runFlag);
			}
		}

		public ulong GetTime(int moviePlayerIndex)
		{
			if (moviePlayerIndex >= _moviePlayers.Count)
			{
				return 0uL;
			}
			FrameInfo frameInfo = _moviePlayers[moviePlayerIndex].player.frameInfo;
			if (frameInfo == null)
			{
				return 0uL;
			}
			return frameInfo.time * 1000 / frameInfo.tunit;
		}

		public void SetSeekFrame(int moviePlayerIndex, double msec)
		{
			if (moviePlayerIndex < _moviePlayers.Count)
			{
				int seekPosition = (int)(msec / _movieFps);
				_moviePlayers[moviePlayerIndex].player.Stop();
				while (_moviePlayers[moviePlayerIndex].player.status != 0)
				{
					_moviePlayers[moviePlayerIndex].player.Update();
				}
				_moviePlayers[moviePlayerIndex].player.SetSeekPosition(seekPosition);
				_moviePlayers[moviePlayerIndex].player.Pause(sw: true);
				_moviePlayers[moviePlayerIndex].player.Start();
			}
		}

		public void Stop(int moviePlayerIndex)
		{
			if (moviePlayerIndex < _moviePlayers.Count)
			{
				_runFlag = false;
				_moviePlayers[moviePlayerIndex].player.Stop();
			}
		}

		public bool IsEnd(int moviePlayerIndex)
		{
			if (moviePlayerIndex >= _moviePlayers.Count)
			{
				return false;
			}
			return _moviePlayers[moviePlayerIndex].player.status == Player.Status.PlayEnd;
		}

		private string CreateMusicMoviePath(int musicId)
		{
			return CreateMoviePath($"{musicId:000000}");
		}

		private string CreateMoviePath(string movieName)
		{
			string text = string.Format(Singleton<OptionDataManager>.Instance.GetMovieDataPath(movieName) + ".dat");
			if (!File.Exists(text))
			{
				text = PlatformPaths.StreamingAssets + "/A000/MovieData/dummy.dat";
			}
			return text;
		}

		public void SetLoop(int moviePlayerIndex, bool loop)
		{
			if (moviePlayerIndex < _moviePlayers.Count)
			{
				_moviePlayers[moviePlayerIndex].loop = loop;
			}
		}

		public Material GetMaterial(int moviePlayerIndex)
		{
			if (moviePlayerIndex >= _moviePlayers.Count)
			{
				return null;
			}
			return _moviePlayers[moviePlayerIndex].material;
		}
	}
}
